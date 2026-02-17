using AxGrid;
using AxGrid.Base;
using AxGrid.FSM;
using UnityEngine;

namespace TASK3
{
    public class Main : MonoBehaviourExtBind
    {
        [OnStart]
        private void StartThis()
        {
            Log.Debug("Main start");
            Settings.Fsm = new FSM();
            Settings.Fsm.Add(new Boot());
            Settings.Fsm.Add(new Idle());
            Settings.Fsm.Add(new Starting());
            Settings.Fsm.Add(new Running());
            Settings.Fsm.Add(new Stopping());
            Settings.Fsm.Start("Boot");
        }

        [OnUpdate]
        private void UpdateThis()
        {
            Settings.Fsm.Update(Time.deltaTime);
        }
    }
}