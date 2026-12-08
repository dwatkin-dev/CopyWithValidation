using CopyWithValidation.Core.Common;
using CopyWithValidation.Core.Copying;
using CopyWithValidation.Core.Exceptions;
using CopyWithValidation.Core.Hashing;
using CopyWithValidation.ViewModels;
using Microsoft.Win32;
using System.Windows;

namespace CopyWithValidation.App;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    // Sets the FileCopier and its chosen FileHasher
    private readonly FileCopier _copier = new FileCopier(new FileHasher(bypassCache: true));

    private CancellationTokenSource? _cts;

    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
    }

    private void BrowseSourceButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog();
        if (dialog.ShowDialog() == true)
        {
            SourceTextBox.Text = dialog.FileName;
        }
    }

    private void BrowseDestinationButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog();
        if (dialog.ShowDialog() == true)
        {
            DestinationTextBox.Text = dialog.FolderName;
        }
    }

    private async void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        var source = SourceTextBox.Text;
        var destinationFolder = DestinationTextBox.Text;

        if (string.IsNullOrWhiteSpace(source))
        {
            _viewModel.StatusText = "Please choose a source file.";
            return;
        }
        if (string.IsNullOrWhiteSpace(destinationFolder))
        {
            _viewModel.StatusText = "Please choose a destination folder.";
            return;
        }

        var destinationFilePath = DestinationPath.Build(source, destinationFolder);

        var progress = new Progress<CopyProgress>(p =>
        {
            CopyProgressBar.Value = p.Percent;
            _viewModel.StatusText = $"{p.Phase}...";
        });

        EnableUI(false);
        _cts = new CancellationTokenSource();

        try
        {
            await _copier.CopyAndVerifyAsync(source, destinationFilePath, progress, _cts.Token);
            _viewModel.StatusText = "Copy verified.";
        }
        catch (AttributesNotCopiedException ex)
        {
            _viewModel.StatusText = $"Copy verified, but attributes couldn't be set on {ex.FilePath}: {ex.InnerException?.Message}";
        }
        catch (DestinationExistsException ex)
        {
            _viewModel.StatusText = $"Skipped: {ex.FilePath} already exists.";
        }
        catch (VerificationFailedException ex)
        {
            _viewModel.StatusText = $"Verification failed. Corrupt copy kept as {ex.CorruptFilePath}";
        }
        catch (OperationCanceledException)
        {
            _viewModel.StatusText = "Cancelled.";
        }
        catch (FileTooLargeForFileSystemException ex)
        {
            _viewModel.StatusText = $"The destination is {ex.FileSystem}, which can’t hold files over 4 GB. Use an NTFS or exFAT drive.";
        }
        catch (InsufficientSpaceException ex)
        {
            _viewModel.StatusText = $"Not enough space on the destination: free up {ByteSize.Format(ex.Required - ex.Available)}.";
        }
        catch (Exception ex)
        {
            _viewModel.StatusText = $"Error: {ex.Message}";
        }
        finally
        {
            EnableUI(true);
            _cts.Dispose();
            _cts = null;
        }
    }

    private void EnableUI(bool enable)
    {
        CopyButton.IsEnabled = enable;
        BrowseSourceButton.IsEnabled = enable;
        BrowseDestinationButton.IsEnabled = enable;
        CancelButton.IsEnabled = !enable;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        _cts?.Cancel();
    }
}