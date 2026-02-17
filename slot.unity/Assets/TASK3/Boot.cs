using AxGrid;
using AxGrid.FSM;

namespace TASK3
{
    [State("Boot")]
    public class Boot : FSMState
    {
        [Enter]
        private void EnterThis()
        {
            Settings.Model.Set("IsSlotRunning", false);
            Parent.Change("Idle");
            Log.Debug($"{Parent.CurrentStateName} ENTER");
        }

        [Exit]
        private void ExitThis()
        {
            Log.Debug($"{Parent.CurrentStateName} EXIT");
        }
    }
}