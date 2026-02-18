using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;

namespace TASK3
{
    [State("Boot")]
    public class Boot : FSMState
    {
        [Enter]
        private void EnterThis()
        {
            Model?.Set("BtnStartEnable", false);
            Model?.Set("BtnStopEnable", false);
            Model?.Set("IsSlotRunning", false);
            Model?.Set("IsViewInitialized", false);
            Log.Debug($"{Parent.CurrentStateName} ENTER");
        }

        [Bind("ViewInitialized")]
        private void OnViewInitialized() => Parent?.Change("Idle");

        [Exit]
        private void ExitThis()
        {
            Log.Debug($"{Parent?.CurrentStateName} EXIT");
        }
    }
}