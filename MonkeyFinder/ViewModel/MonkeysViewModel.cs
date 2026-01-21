using MonkeyFinder.Services;

namespace MonkeyFinder.ViewModel;

public partial class MonkeysViewModel : BaseViewModel
{
    MonkeyService monkeyService;
    public ObservableCollection<Monkey> Monkeys { get; } = new();

    //public Command GetMonkeysCommand { get; }

    public MonkeysViewModel(MonkeyService monkeyService)
    {
        Title = "Monkey Finder";
        this.monkeyService = monkeyService;
        //GetMonkeysCommand = new Command(async () => await GetMonkeysAsync());
        
    }

    [RelayCommand]
    async Task GetMonkeysAsync()
    {
        if (!IsBusy)
        {
            try
            {
                IsBusy = true;
                var monkeys = await monkeyService.GetMonkeysAsync();
                Monkeys.Clear();

                if (monkeys != null && monkeys.Count > 0) foreach (var monkey in monkeys) Monkeys.Add(monkey);

                Console.WriteLine(Monkeys);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                await Shell.Current.DisplayAlertAsync("Error!", "Unable to display Monkeys" + ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}