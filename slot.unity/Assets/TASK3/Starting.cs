using AxGrid;
using AxGrid.FSM;

namespace TASK3
{
    [State("Starting")]
    public class Starting : FSMState
    {
        [Enter]
        private void EnterThis()
        {
            Model.Set("BtnStartEnable", false);
            Model.Set("BtnStopEnable", false);
            Settings.Model.Set("IsSlotRunning", true);
            Log.Debug($"{Parent.CurrentStateName} ENTER");
        }

        [One(3f)]
        private void ChangeToRunning()
        {
            Parent.Change("Running");
        }

        [Exit]
        private void ExitThis()
        {
            Log.Debug($"{Parent.CurrentStateName} EXIT");
        }
    }
}