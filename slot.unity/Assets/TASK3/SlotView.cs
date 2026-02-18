using System;
using System.Collections.Generic;
using UnityEngine;

namespace TASK3
{
    public class SlotView : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private SlotItemView _itemPrefab;
        [SerializeField] private RectTransform _itemsRoot;
        [SerializeField] private ParticleSystem _selectorConfettiVFX;
        [SerializeField] private ParticleSystem _selectorSparksVFX;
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

        public event Action Stopped;
        private readonly List<SlotItemView> _items = new();
        private float _itemStep;
        private float _speed;
        private float _reelOffset;
        private bool _initialized;
        private bool _targetRunning;
        private bool _stopping;

        public void Init()
        {
            if (_initialized) 
                return;

            if (_itemPrefab == null || _itemsRoot == null)
            {
                Debug.LogError("SlotView: assign itemPrefab/itemsRoot");
                enabled = false;
                return;
            }

            _itemStep = ResolveItemStep();
            BuildPoolCentered();
            ApplyLayout();
            _initialized = true;
        }

        [ContextMenu("Start")]
        public void StartRoll()
        {
            if (!_initialized)
                Init();
            
            _targetRunning = true;
            _stopping = false;
            _selectorSparksVFX?.Play();
        }

        [ContextMenu("Stop")]
        public void StopRoll()
        {
            _selectorConfettiVFX?.gameObject.SetActive(false);
            
            if (!_initialized) 
                Init();
            
            _targetRunning = false;
            _stopping = true;
        }

        private void Update()
        {
            if (!_initialized || _items.Count == 0) 
                return;

            float deltaTime = Time.deltaTime;

            _speed = _targetRunning
                ? Mathf.MoveTowards(_speed, _maxSpeed, _accel * deltaTime)
                : Mathf.MoveTowards(_speed, 0f, _decel * deltaTime);

            if (_speed > 0.001f)
            {
                MoveDown(_speed * deltaTime);
                return;
            }

            if (_stopping)
            {
                float remainForward = _itemStep - _reelOffset;
                
                if (remainForward <= _eps || _reelOffset <= _eps)
                {
                    _selectorSparksVFX?.Stop();
                    _reelOffset = 0f;
                    ApplyLayout();
                    _stopping = false;
                    Stopped?.Invoke();
                    _selectorConfettiVFX?.gameObject.SetActive(true);
                    return;
                }

                float delta = Mathf.Min(_snapSpeed * deltaTime, remainForward);
                MoveDown(delta);
            }
        }

        private float ResolveItemStep()
        {
            if (_itemStepOverride > 0f) 
                return _itemStepOverride;

            var rt = _itemPrefab.GetComponent<RectTransform>();
            
            if (rt == null) 
                return 120f;

            float h = rt.rect.height;
            
            if (h <= 0f) 
                h = 100f;

            return h * Mathf.Max(0.1f, _stepMultiplier);
        }

        private void BuildPoolCentered()
        {
            for (int i = _itemsRoot.childCount - 1; i >= 0; i--)
            {
                Destroy(_itemsRoot.GetChild(i).gameObject);
            }

            _items.Clear();
            int mid = _poolSize / 2;
            
            for (int i = 0; i < _poolSize; i++)
            {
                var item = Instantiate(_itemPrefab, _itemsRoot);
                var rt = item.transform as RectTransform;
                
                if (rt == null) 
                    continue;

                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0f, (mid - i) * _itemStep);
                item.SetRandomIcon();
                _items.Add(item);
            }
        }

        private void MoveDown(float delta)
        {
            _reelOffset += delta;

            while (_reelOffset >= _itemStep)
            {
                _reelOffset -= _itemStep;
                var last = _items[^1];
                _items.RemoveAt(_items.Count - 1);
                _items.Insert(0, last);
                last.SetRandomIcon();
            }

            ApplyLayout();
        }

        private void ApplyLayout()
        {
            int mid = _items.Count / 2;
            
            for (int i = 0; i < _items.Count; i++)
            {
                var rt = (RectTransform)_items[i].transform;
                float baseY = (mid - i) * _itemStep;
                rt.anchoredPosition = new Vector2(0f, baseY - _reelOffset);
            }
        }
    }
}