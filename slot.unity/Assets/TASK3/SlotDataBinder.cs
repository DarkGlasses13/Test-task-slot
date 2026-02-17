using System.Collections.Generic;
using AxGrid;
using AxGrid.Base;
using UnityEngine;

namespace TASK3
{
    public class SlotDataBinder : Binder
    {
        [Header("Refs")]
        [SerializeField] private GameObject _itemPrefab;
        [SerializeField] private RectTransform _itemsRoot;
        [Header("Pool")]
        [SerializeField, Min(5)] private int _poolSize = 7;
        [SerializeField] private float _stepMultiplier = 1.2f;
        [SerializeField] private float _itemStepOverride = 0f;
        [Header("Motion")]
        [SerializeField] private float _maxSpeed = 2200f;
        [SerializeField] private float _accel = 2400f;
        [SerializeField] private float _decel = 2600f;
        [SerializeField] private float _snapSpeed = 900f;
        [SerializeField] private float _eps = 0.5f;
        private readonly List<RectTransform> _items = new();
        private float _itemStep;
        private float _speed;
        private float _reelOffset;
        private bool _isRunningTarget;
        private bool _isStopping;
        private bool _isSnapping;

        [OnStart]
        private void StartThis()
        {
            if (_itemPrefab == null || _itemsRoot == null)
            {
                Log.Error("SlotDataBinder: assign _itemPrefab and _itemsRoot");
                enabled = false;
                return;
            }

            _itemStep = ResolveItemStep();
            BuildPoolCentered();
            ApplyLayout();

            Model.EventManager.AddAction("OnIsSlotRunningChanged", OnIsSlotRunningChanged);
            OnIsSlotRunningChanged();
        }

        [OnUpdate]
        private void UpdateThis()
        {
            float dt = Time.deltaTime;

            if (_isRunningTarget)
            {
                _speed = Mathf.MoveTowards(_speed, _maxSpeed, _accel * dt);
            }
            else
            {
                _speed = Mathf.MoveTowards(_speed, 0f, _decel * dt);
            }

            if (_speed > 0.001f)
            {
                MoveDown(_speed * dt);
                return;
            }

            if (_isStopping)
            {
                _isSnapping = true;

                float remainForward = _itemStep - _reelOffset;
                if (remainForward <= _eps || _reelOffset <= _eps)
                {
                    _reelOffset = 0f;
                    ApplyLayout();

                    _isStopping = false;
                    _isSnapping = false;

                    Settings.Fsm?.Invoke("ReelStopComplete");
                    return;
                }

                float delta = Mathf.Min(_snapSpeed * dt, remainForward);
                MoveDown(delta);
            }
        }

        private float ResolveItemStep()
        {
            if (_itemStepOverride > 0f)
                return _itemStepOverride;

            var prefabRt = _itemPrefab.GetComponent<RectTransform>();
            
            if (prefabRt == null)
                return 120f;

            float h = prefabRt.rect.height;
            
            if (h <= 0f) 
                h = 100f;

            return h * Mathf.Max(0.1f, _stepMultiplier);
        }

        private void BuildPoolCentered()
        {
            for (int i = _itemsRoot.childCount - 1; i >= 0; i--)
                Destroy(_itemsRoot.GetChild(i).gameObject);

            _items.Clear();

            int mid = _poolSize / 2;

            for (int i = 0; i < _poolSize; i++)
            {
                var go = Instantiate(_itemPrefab, _itemsRoot);
                var rt = go.transform as RectTransform;
                
                if (rt == null) 
                    continue;

                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);

                float y = (mid - i) * _itemStep;
                rt.anchoredPosition = new Vector2(0f, y);
                _items.Add(rt);
            }
        }

        private void OnIsSlotRunningChanged()
        {
            _isRunningTarget = Model.GetBool("IsSlotRunning", false);

            if (_isRunningTarget)
            {
                _isStopping = false;
                _isSnapping = false;
            }
            else
            {
                _isStopping = true;
            }
        }

        private void MoveDown(float delta)
        {
            _reelOffset += delta;

            while (_reelOffset >= _itemStep)
            {
                _reelOffset -= _itemStep;
                var last = _items[_items.Count - 1];
                _items.RemoveAt(_items.Count - 1);
                _items.Insert(0, last);
                // TODO: refresh sprite/content on moved item (last)
            }

            ApplyLayout();
        }

        private void ApplyLayout()
        {
            int mid = _items.Count / 2;

            for (int i = 0; i < _items.Count; i++)
            {
                float baseY = (mid - i) * _itemStep;
                _items[i].anchoredPosition = new Vector2(0f, baseY - _reelOffset);
            }
        }

        [OnDestroy]
        private void DestroyThis()
        {
            Model.EventManager.RemoveAction("OnIsSlotRunningChanged", OnIsSlotRunningChanged);
        }
    }
}