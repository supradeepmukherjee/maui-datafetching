namespace MonkeyFinder.ViewModel;

//[INotifyPropertyChanged]
public partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    bool isBusy;

    [ObservableProperty]
    string title;

    public BaseViewModel()
    {

    }

    //public bool IsBusy
    //{
    //    get => isBusy;
    //    set
    //    {
    //        if (isBusy != value)
    //        {
    //            isBusy = value;
    //            OnPropertyChanged();
    //            OnPropertyChanged(nameof(IsNotBusy));
    //        }
    //    }
    //}

    //public string Title
    //{
    //    get => title;
    //    set
    //    {
    //        if (title != value)
    //        {
    //            title = value;
    //            OnPropertyChanged(nameof(title));
    //        }
    //    }
    //}

    public bool IsNotBusy => !IsBusy;

    //public event PropertyChangedEventHandler PropertyChanged;

    //public void OnPropertyChanged([CallerMemberName] string propertyName = null)
    //{
    //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    //}
}