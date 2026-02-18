using AxGrid;
using AxGrid.Base;
using UnityEngine;

namespace TASK3
{
    [RequireComponent(typeof(SlotView))]
    public class SlotDataBinder : Binder
    {
        private SlotView _view;

        [OnStart]
        private void StartThis()
        {
            Log.Debug("SlotDataBinder: start");

            if (TryGetComponent(out _view) == false)
            {
                Log.Error("SlotDataBinder: assign view");
                enabled = false;
                return;
            }
        }

        [OnUpdate]
        private void UpdateThis()
        {
            if (Settings.Fsm?.CurrentStateName == "Boot" && Model.GetBool("IsViewInitializedStarted") == false)
            {
                Model?.Set("IsViewInitializedStarted", true);
                _view.Init();
                _view.Stopped += OnViewStopped;
                Model?.EventManager.AddAction("IsSlotRunningChanged", OnIsSlotRunningChanged);
                Log.Debug("SlotDataBinder: view initialized completedly");
                Settings.Fsm?.Invoke("ViewInitialized");
            }
        }

        private void OnIsSlotRunningChanged()
        {
            if (Model.GetBool("IsSlotRunning"))
            {
                _view.StartRoll();
            }
            else 
                _view.StopRoll();
        }

        private void OnViewStopped() => Settings.Fsm?.Invoke("ViewStopedCompletely");

        [OnDestroy]
        private void DestroyThis()
        {
            if (_view != null) 
                _view.Stopped -= OnViewStopped;
            
            Model.EventManager.RemoveAction("IsSlotRunningChanged", OnIsSlotRunningChanged);
        }
    }
}