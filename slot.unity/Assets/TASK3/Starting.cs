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
            Model?.Set("BtnStartEnable", false);
            Model?.Set("BtnStopEnable", false);
            Model?.Set("IsSlotRunning", true);
            Model?.EventManager?.Invoke("IsSlotRunningChanged");
            Log.Debug($"{Parent.CurrentStateName} ENTER");
        }

        [One(1f)]
        private void ChangeToRunning() => Parent.Change("Running");

        [Exit]
        private void ExitThis()
        {
            Log.Debug($"{Parent.CurrentStateName} EXIT");
        }
    }
}