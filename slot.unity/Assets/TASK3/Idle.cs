using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;

namespace TASK3
{
    [State("Idle")]
    public class Idle : FSMState
    {
        [Enter]
        private void EnterThis()
        {
            Model?.Set("BtnStartEnable", true);
            Model?.Set("BtnStopEnable", false);
            Model?.Set("IsSlotRunning", false);
            Log.Debug($"{Parent.CurrentStateName} ENTER");
        }

        [Bind("OnBtn")]
        private void OnBtn(string btnName)
        {
            if (btnName == "Start")
                Parent?.Change("Starting");
        }

        [Exit]
        private void ExitThis()
        {
            Log.Debug($"{Parent?.CurrentStateName} EXIT");
        }
    }
}