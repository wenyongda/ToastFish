using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Forms;
using System.Windows.Input;
using ToastFish.Model.Download;
using ToastFish.Model.Mp3;
using ToastFish.Model.PushControl;
using ToastFish.ViewModel;

namespace ToastFish.ViewModel
{
    public class ToastFishModel : ObservableRecipient
    {
        public ToastFishModel()      
        {
            Push = new RelayCommand(PushTest);
        }
        public NotifyIcon notifyIcon;
        public ICommand Push { get; set; }

        private void PushTest()
        {
            //PushWords.Recitation(173);
        }
    }
}
