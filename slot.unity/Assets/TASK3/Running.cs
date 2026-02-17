using AxGrid;
using AxGrid.FSM;
using AxGrid.Model;

namespace TASK3
{
    [State("Running")]
    public class Running :  FSMState
    {
        [Enter]
        private void EnterThis()
        {
            Log.Debug($"{Parent.CurrentStateName} ENTER");
        }

        [One(1f)]
        private void AllowStopAndRun()
        {
            Model?.Set("BtnStartEnable", false);
            Model?.Set("BtnStopEnable", true);
            Log.Debug($"{Parent?.CurrentStateName} Allow stop & run");
        }

        [Bind("OnBtn")]
        private void OnBtn(string btnName)
        {
            if (btnName == "Stop")
                Parent?.Change("Stopping");
        }

        [Exit]
        private void ExitThis()
        {
            Log.Debug($"{Parent?.CurrentStateName} EXIT");
        }
    }
}