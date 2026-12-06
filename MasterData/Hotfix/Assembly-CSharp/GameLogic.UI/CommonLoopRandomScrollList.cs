using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class CommonLoopRandomScrollList : MonoBehaviour
{
	public CommonItemRefersh refreshFunc;

	public Transform uiComponent;

	public UIPanel uiPanel;

	public UIWidget uiWidget;

	public EListDragDir dragDir;

	private float rowSpace = 10f;

	public float rowOffset;

	private float columnSpace = 10f;

	public float columnOffset;

	public List<Transform> componentPool = new List<Transform>();

	private List<float> lengthList = new List<float>();

	private List<float> posList = new List<float>();

	private int _firstSign;

	private int _lastSign;

	private float _lastest;

	private bool _init;

	private float _viewSizeX = 10f;

	private float _viewSizeY = 10f;

	private int _count;

	public int _showCount;

	private int _index;

	private int _lastIndex;

	private Transform _transPanel;

	private UIScrollView _uiScrollView;

	private Vector3 _initPos;

	private Vector3 _initWidgetPos;

	private Vector2 _initOffset;

	public int Count
	{
		get
		{
			return _count;
		}
		set
		{
			_count = value;
		}
	}

	private void Awake()
	{
		Init();
	}

	public void Init()
	{
		uiWidget = GLMisc.GetChild(transform, "AddTo")?.GetComponent<UIWidget>();
		_uiScrollView = uiPanel.GetComponent<UIScrollView>();
		_viewSizeX = uiPanel.GetViewSize().x;
		_viewSizeY = uiPanel.GetViewSize().y;
		_initPos = uiPanel.gameObject.transform.localPosition;
		_initWidgetPos = uiWidget.gameObject.transform.localPosition;
		_initOffset = uiPanel.clipOffset;
		UIWidget component = uiComponent.transform.GetComponent<UIWidget>();
		if (component != null)
		{
			rowSpace = component.height;
			columnSpace = component.width;
		}
		_transPanel = uiPanel.gameObject.transform;
		_showCount = GetComponentNeedCount();
		InitComponent();
		Reset();
		_init = true;
	}

	public void Reset()
	{
		ResetPanel();
		_index = 0;
		_lastIndex = _index - 1 + componentPool.Count - 1;
		_firstSign = 0;
		_lastSign = componentPool.Count - 1;
		_lastest = 0f;
	}

	private void OnDestroy()
	{
		componentPool.Clear();
	}

	private void Update()
	{
		if (!_init || lengthList.Count == 0 || dragDir != EListDragDir.Vertical)
		{
			return;
		}
		float num = _transPanel.localPosition.y - _lastest;
		if (num >= 0f)
		{
			if (_index >= 0)
			{
				float num2 = lengthList.get_Item(_index);
				if (num > num2)
				{
					_lastest += lengthList.get_Item(_index);
					_index++;
					_lastIndex++;
					UpdateComponent(EMoveDir.Up);
				}
			}
		}
		else if (_index > 0 && _index < lengthList.Count)
		{
			float num3 = lengthList.get_Item(_index - 1);
			if (0f - num >= num3 / 2f)
			{
				_lastest -= num3;
				_index--;
				_lastIndex--;
				UpdateComponent(EMoveDir.Down);
			}
		}
	}

	private int GetMoveItemCount(float delta)
	{
		int num = 0;
		if (dragDir == EListDragDir.Vertical)
		{
			int num2 = _index;
			if (delta > 0f)
			{
				while (delta > 0f && num2 < lengthList.Count)
				{
					float num3 = lengthList.get_Item(num2);
					if (!(delta > num3))
					{
						break;
					}
					delta -= num3;
					num++;
					num2++;
				}
			}
			else
			{
				float num4 = 0f - delta + 50f;
				num = 0;
				while (num4 > 0f && num2 > 0 && num2 < lengthList.Count)
				{
					float num5 = lengthList.get_Item(num2 - 1);
					if (!(num4 >= num5))
					{
						break;
					}
					num4 -= num5;
					num++;
					num2--;
				}
			}
		}
		return num;
	}

	public void InitPosList(List<float> _list)
	{
		lengthList.Clear();
		foreach (float item in _list)
		{
			lengthList.Add(item);
		}
		float num = rowOffset;
		posList.Clear();
		for (int i = 0; i < lengthList.Count; i++)
		{
			if (dragDir == EListDragDir.Vertical)
			{
				posList.Add(num);
				float num2 = lengthList.get_Item(i);
				num -= num2 + rowOffset;
			}
		}
	}

	public void RefreshList(int dataCount, List<float> _list, bool isLast = false)
	{
		InitPosList(_list);
		_count = ((dataCount >= 0) ? dataCount : _count);
		float num = GetMaxScrollPos();
		if (isLast && num > 0f)
		{
			if (dragDir != EListDragDir.Vertical)
			{
				return;
			}
			transform.localPosition = new Vector3(0f, num, 0f);
			uiPanel.clipOffset = new Vector2(0f, 0f - num);
			_index = 0;
			for (int i = 0; i < lengthList.Count; i++)
			{
				num -= lengthList.get_Item(i);
				if (!(num >= 0f))
				{
					break;
				}
				_index++;
			}
			_lastest = 0f - posList.get_Item(_index);
			_firstSign = 0;
			_lastSign = _showCount - 1;
			_lastIndex = _index - 1 + _showCount - 1;
			RefreshItem(_firstSign, _index - 1, _showCount);
		}
		else
		{
			_firstSign = 0;
			_lastIndex = _index - 1 + _showCount - 1;
			_lastSign = _showCount - 1;
			RefreshItem(_firstSign, _index - 1, _showCount);
		}
	}

	public void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			RefreshOneItem(startComponent + i, startData + i);
		}
	}

	public void RefreshOneItem(int itemIndex, int dataIndex)
	{
		if (itemIndex < 0 || itemIndex >= _showCount)
		{
			return;
		}
		Transform transform = componentPool.get_Item(itemIndex);
		if (dataIndex >= 0 && dataIndex < _count)
		{
			transform.localPosition = new Vector3(0f, posList.get_Item(dataIndex), 0f);
			transform.GetComponent<UIWidget>().height = (int)lengthList.get_Item(dataIndex);
			if (refreshFunc != null)
			{
				refreshFunc(dataIndex, transform.transform);
			}
			GLMisc.SetActive(transform, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(transform, in_enable: false);
		}
	}

	public void AddOneItemAtLast(float height, bool noScroll = false)
	{
		_count++;
		lengthList.Add(height);
		if (posList.Count > 0)
		{
			float num = posList.get_Item(posList.Count - 1);
			posList.Add(num - height);
		}
		else
		{
			posList.Add(0f);
		}
		if (noScroll)
		{
			return;
		}
		float num2 = GetMaxScrollPos() + height;
		float num3 = lengthList.get_Item(_index);
		if (num2 > num3 && num2 != height)
		{
			_lastest += lengthList.get_Item(_index);
			_index++;
			_lastIndex++;
			if (_count < _showCount)
			{
				RefreshOneItem(_count, _count - 1);
			}
			else
			{
				RefreshOneItem(_lastSign, _count - 1);
			}
			RefreshOneItem(_firstSign, _lastIndex);
			PointFirstSignToLast();
		}
		else
		{
			RefreshOneItem(_count, _count - 1);
		}
		ScrollToEnd();
	}

	public void ScrollToEnd(SpringPanel.OnFinished onFinished = null)
	{
		if (dragDir == EListDragDir.Vertical)
		{
			float maxScrollPos = GetMaxScrollPos();
			SpringPanel springPanel = SpringPanel.Begin(gameObject, new Vector3(0f, maxScrollPos, 0f), 8f);
			if (onFinished != null)
			{
				springPanel.onFinished = onFinished;
			}
		}
	}

	public float GetMaxScrollPos()
	{
		if (dragDir == EListDragDir.Vertical)
		{
			float num = 0f;
			if (posList.Count > 0)
			{
				num = 0f - posList.get_Item(posList.Count - 1) + lengthList.get_Item(lengthList.Count - 1);
			}
			return Mathf.Max(0f, num - _viewSizeY);
		}
		return 0f;
	}

	private void InitComponent()
	{
		for (int i = 0; i < _showCount; i++)
		{
			AddComponent();
		}
	}

	private void UpdateComponent(EMoveDir dir)
	{
		switch (dir)
		{
		case EMoveDir.Up:
			RefreshOneItem(_firstSign, _lastIndex);
			PointFirstSignToLast();
			break;
		case EMoveDir.Down:
			RefreshOneItem(_lastSign, _index);
			PointFirstSignToLast(isrevert: true);
			break;
		}
	}

	private int GetComponentNeedCount()
	{
		int num = 1;
		if (dragDir == EListDragDir.Vertical)
		{
			return (int)Mathf.Ceil(uiPanel.height / rowSpace) + 1 + 2;
		}
		return (int)Mathf.Ceil(uiPanel.width / columnSpace) + 1 + 2;
	}

	private void PointFirstSignToLast(bool isrevert = false)
	{
		if (isrevert)
		{
			_firstSign = _lastSign;
			if (_lastSign > 0)
			{
				_lastSign--;
			}
			else
			{
				_lastSign = componentPool.Count - 1;
			}
		}
		else
		{
			_lastSign = _firstSign;
			if (_firstSign < componentPool.Count - 1)
			{
				_firstSign++;
			}
			else
			{
				_firstSign = 0;
			}
		}
	}

	private void ResetPanel()
	{
		_transPanel.localPosition = _initPos;
		uiPanel.clipOffset = _initOffset;
		uiWidget.gameObject.transform.localPosition = _initWidgetPos;
	}

	private void AddComponent()
	{
		GameObject gameObject = Object.Instantiate(uiComponent.gameObject, uiWidget.gameObject.transform);
		Misc.SetLayer(gameObject, uiWidget.gameObject.layer);
		componentPool.Add(gameObject.transform);
	}
}
