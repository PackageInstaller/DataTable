using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DateTimeScrollPicker : MonoBehaviour
{
	public enum PickerType
	{
		Date,
		Time
	}

	public enum PickerSubType
	{
		Year,
		Month,
		Day,
		Hour,
		Minute
	}

	private class NumItem
	{
		private GameObject _gameObject;

		public int num { get; private set; }

		public NumItem(GameObject gameObject, int num)
		{
			_gameObject = gameObject;
			this.num = num;
			_gameObject.GetComponent<Text>().text = num.ToString();
		}

		public void Dispose()
		{
			UnityEngine.Object.Destroy(_gameObject);
			_gameObject = null;
		}

		public void SetActive(bool value)
		{
			_gameObject.SetActive(value);
		}
	}

	private class NumItemPool
	{
		private GameObject _prefab;

		private int _size;

		private Transform _parent;

		private Dictionary<int, NumItem> _pool = new Dictionary<int, NumItem>();

		public NumItemPool(GameObject prefab, int size, Transform parent)
		{
			_prefab = prefab;
			_size = size;
			_parent = parent;
		}

		public NumItem Obtain(int num)
		{
			NumItem value = null;
			if (_pool.TryGetValue(num, out value))
			{
				_pool.Remove(num);
			}
			else
			{
				value = new NumItem(UnityEngine.Object.Instantiate(_prefab, _parent), num);
			}
			value.SetActive(value: true);
			return value;
		}

		public void Release(NumItem item)
		{
			if (item.num <= _size)
			{
				_pool.Add(item.num, item);
				item.SetActive(value: false);
			}
			else
			{
				item.Dispose();
			}
		}
	}

	public PickerSubType type;

	public GameObject pickerItem;

	public List<string> monthTexts;

	public int currentItem;

	private static readonly List<int> s_daysInMonth = new List<int>
	{
		31, 28, 31, 30, 31, 30, 31, 31, 30, 31,
		30, 31
	};

	private ScrollRect _scrollViewRect;

	private RectTransform _scrollContent;

	private VerticalLayoutGroup _verticalLayoutGroup;

	private float _itemHeight;

	private float _itemVerticalSpace;

	private bool _targeted;

	private float _targetingSpeed;

	private float _targetingForce = 2f;

	private int _scrollMagnitude = 20;

	private List<NumItem> _dynNumItems = new List<NumItem>();

	private NumItemPool _dayItemPool;

	private DateTimeGeneralController _generalController;

	private bool _inited;

	private int startYear
	{
		get
		{
			if (!(_generalController == null))
			{
				return _generalController.startYear;
			}
			return DateTime.Now.Year;
		}
	}

	private int endYear
	{
		get
		{
			if (!(_generalController == null))
			{
				return _generalController.endYear;
			}
			return DateTime.Now.Year;
		}
	}

	public bool rollingConfirmed => _targeted;

	private void Awake()
	{
		if (!_inited)
		{
			_scrollViewRect = GetComponent<ScrollRect>();
			_scrollContent = _scrollViewRect.content;
			_verticalLayoutGroup = _scrollContent.GetComponent<VerticalLayoutGroup>();
			_generalController = GetComponentInParent<DateTimeGeneralController>();
			_itemHeight = (pickerItem.transform as RectTransform).rect.height;
			_itemVerticalSpace = _itemHeight + _verticalLayoutGroup.spacing;
			float height = (_scrollViewRect.transform as RectTransform).rect.height;
			float num = height / _itemHeight;
			if (Math.Floor(num) != (double)num || (int)num % 2 != 1)
			{
				Debug.LogError("日期滚动区域高度错误：必须是pickerItem高度的奇数倍");
				return;
			}
			RectOffset padding = _verticalLayoutGroup.padding;
			padding.top = ((int)height - (int)_itemHeight) / 2;
			padding.bottom = padding.top;
		}
	}

	private void Start()
	{
		if (!_inited)
		{
			_targeted = false;
			_inited = true;
			SetScrollViewInitialValues();
		}
	}

	private void Update()
	{
		if (_scrollContent.transform.childCount <= 0)
		{
			return;
		}
		currentItem = Mathf.RoundToInt(_scrollContent.anchoredPosition.y / _itemVerticalSpace);
		if (_scrollViewRect.velocity.magnitude < (float)_scrollMagnitude && !_targeted)
		{
			_scrollViewRect.velocity = Vector2.zero;
			_targetingSpeed += _targetingForce * Time.deltaTime;
			_scrollContent.anchoredPosition = new Vector2(_scrollContent.anchoredPosition.x, Mathf.MoveTowards(_scrollContent.anchoredPosition.y, (float)currentItem * _itemVerticalSpace, _targetingSpeed));
			if (_scrollContent.anchoredPosition.y == (float)currentItem * _itemVerticalSpace)
			{
				_targeted = true;
				if (type == PickerSubType.Year && _generalController?.monthScroll != null)
				{
					_generalController.dayScroll?.UpdateDayList(_generalController.monthScroll.currentItem, startYear + currentItem);
				}
				else if (type == PickerSubType.Month && _generalController != null)
				{
					_generalController.dayScroll?.UpdateDayList(currentItem, _generalController.SelectedYear);
				}
			}
		}
		if (_scrollViewRect.velocity.magnitude > (float)_scrollMagnitude)
		{
			_targeted = false;
			_targetingSpeed = 0f;
		}
	}

	public void SetInitialTargetedItem(int setItem)
	{
		if (!_inited)
		{
			Awake();
			Start();
		}
		if (setItem < 0)
		{
			setItem = 0;
		}
		_scrollViewRect.velocity = Vector2.zero;
		_targetingSpeed = 0f;
		_targeted = false;
		currentItem = setItem;
		_scrollContent.anchoredPosition = new Vector2(_scrollContent.anchoredPosition.x, (float)currentItem * _itemVerticalSpace);
	}

	private void SetScrollViewInitialValues()
	{
		switch (type)
		{
		case PickerSubType.Year:
		{
			int num = ((endYear == -1) ? DateTime.Now.Year : endYear);
			for (int l = startYear; l <= num; l++)
			{
				GameObject gameObject4 = UnityEngine.Object.Instantiate(pickerItem, _scrollContent.transform);
				gameObject4.name = l.ToString();
				gameObject4.GetComponent<Text>().text = l.ToString();
			}
			break;
		}
		case PickerSubType.Month:
		{
			for (int j = 0; j < 12; j++)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(pickerItem, _scrollContent.transform);
				string text2 = (gameObject2.name = ((monthTexts == null || monthTexts.Count == 0) ? (j + 1).ToString() : monthTexts.get_Item(j)));
				gameObject2.GetComponent<Text>().text = text2;
			}
			break;
		}
		case PickerSubType.Day:
			UpdateDayList(0, startYear);
			break;
		case PickerSubType.Hour:
		{
			for (int k = 0; k < 24; k++)
			{
				GameObject gameObject3 = UnityEngine.Object.Instantiate(pickerItem, _scrollContent.transform);
				string text4 = (gameObject3.name = GetTimeNumStr(k));
				gameObject3.GetComponent<Text>().text = text4;
			}
			break;
		}
		case PickerSubType.Minute:
		{
			for (int i = 0; i < 60; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(pickerItem, _scrollContent.transform);
				string text = (gameObject.name = GetTimeNumStr(i));
				gameObject.GetComponent<Text>().text = text;
			}
			break;
		}
		}
	}

	private string GetTimeNumStr(int num)
	{
		if (num < 10)
		{
			return "0" + num;
		}
		return num.ToString();
	}

	internal void UpdateDayList(int month, int year)
	{
		if (!_inited)
		{
			Awake();
			Start();
		}
		foreach (NumItem dynNumItem in _dynNumItems)
		{
			ReleaseItem(dynNumItem);
		}
		_dynNumItems.Clear();
		int maxDay = GetMaxDay(month, year);
		for (int i = 1; i <= maxDay; i++)
		{
			NumItem item = ObtainItem(i);
			_dynNumItems.Add(item);
		}
		if (currentItem >= maxDay)
		{
			SetInitialTargetedItem(maxDay - 1);
		}
	}

	public static int GetMaxDay(int month, int year)
	{
		int result = s_daysInMonth.get_Item(month);
		if (month == 1 && DateTime.IsLeapYear(year))
		{
			result = 29;
		}
		return result;
	}

	private NumItem ObtainItem(int num)
	{
		if (_dayItemPool == null)
		{
			_dayItemPool = new NumItemPool(pickerItem, 31, _scrollContent.transform);
		}
		return _dayItemPool.Obtain(num);
	}

	private void ReleaseItem(NumItem item)
	{
		_dayItemPool?.Release(item);
	}
}
