namespace CopyWithValidation.ViewModels.Tests;

public class MainViewModelTests
{
    [Fact]
    public void StatusText_NewViewModel_IsReady()
    {
        var viewModel = new MainViewModel();

        Assert.Equal("Ready", viewModel.StatusText);
    }

    [Fact]
    public void StatusText_NewValue_ReturnsNewValue()
    {
        var viewModel = new MainViewModel();

        viewModel.StatusText = "Copying...";

        Assert.Equal("Copying...", viewModel.StatusText);
    }

    [Fact]
    public void StatusText_NewValue_RaisesPropertyChangedOnceWithItsName()
    {
        var viewModel = new MainViewModel();
        var raised = new List<string?>();
        viewModel.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

        viewModel.StatusText = "Copying...";

        var name = Assert.Single(raised);
        Assert.Equal(nameof(MainViewModel.StatusText), name);
    }

    [Fact]
    public void StatusText_SameValue_DoesNotRaisePropertyChanged()
    {
        var viewModel = new MainViewModel();
        var raised = new List<string?>();
        viewModel.PropertyChanged += (sender, e) => raised.Add(e.PropertyName);

        viewModel.StatusText = "Ready";

        Assert.Empty(raised);
    }
}