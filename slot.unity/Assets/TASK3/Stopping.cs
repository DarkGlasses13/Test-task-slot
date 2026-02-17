using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;

namespace TASK3
{
    [State("Stopping")]
    public class Stopping : FSMState
    {
        [Enter]
        private void EnterThis()
        {
            Log.Debug($"{Parent?.CurrentStateName} ENTER");
            Model?.Set("BtnStartEnable", false);
            Model?.Set("BtnStopEnable", false);
            Settings.Model?.Set("IsSlotRunning", false);
            Model?.EventManager?.Invoke("IsSlotRunningChanged");
        }

        [Bind("ViewStopedCompletely")]
        private void OnViewStoppedCompletely() => Parent?.Change("Idle");

        [Exit]
        private void ExitThis()
        {
            Log.Debug($"{Parent?.CurrentStateName} EXIT");
        }
    }
}