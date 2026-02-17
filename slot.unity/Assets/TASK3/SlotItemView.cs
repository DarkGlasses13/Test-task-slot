using UnityEngine;
using UnityEngine.UI;

namespace TASK3
{
    public class SlotItemView : MonoBehaviour
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private Sprite[] _icons;

        private int _currentIndex = -1;

        public void SetRandomIcon()
        {
            if (_icons == null || _icons.Length == 0 || _iconImage == null)
                return;

            int next = Random.Range(0, _icons.Length);

            if (_icons.Length > 1 && next == _currentIndex)
            {
                next = (next + 1) % _icons.Length;
            }

            _currentIndex = next;
            _iconImage.sprite = _icons[_currentIndex];
        }

        public void SetIconByIndex(int index)
        {
            if (_icons == null || _icons.Length == 0 || _iconImage == null) 
                return;

            index = Mathf.Clamp(index, 0, _icons.Length - 1);
            _currentIndex = index;
            _iconImage.sprite = _icons[_currentIndex];
        }
    }
}