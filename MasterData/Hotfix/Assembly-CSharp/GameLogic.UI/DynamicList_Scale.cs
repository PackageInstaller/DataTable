using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public abstract class DynamicList_Scale : MonoBehaviour
{
	public UIComponentBase uiComponent;

	public UIPanel uiPanel;

	public UIWidget uiWidget;

	public bool loop;

	public EListDragDir dragDir;

	[Range(1f, 10f)]
	public int row = 1;

	[Range(0f, 1000f)]
	public float rowSpace = 10f;

	public float rowOffset;

	[Range(1f, 10f)]
	public int column = 1;

	[Range(0f, 1000f)]
	public float columnSpace = 10f;

	public float columnOffset;

	public float MOVE_LENGTH;

	protected List<GameObject> componentPool = new List<GameObject>();

	private int _firstSign;

	private int _lastSign;

	private float _lastest;

	private bool _init;

	private float _viewSizeX = 10f;

	private float _viewSizeY = 10f;

	private int _count;

	private int _index = 1;

	private Transform _transPanel;

	private UIScrollView _uiScrollView;

	private Vector3 _initPos;

	private Vector3 _initWidgetPos;

	private Vector2 _initOffset;

	private bool _isStart = true;

	private bool _isEnd = true;

	private int _compCount;

	private int _selectIndex = -1;

	private GameObject _objSelect;

	public bool IsInit => _init;

	public int Count => _count;

	public abstract void InitList();

	protected abstract void RefreshItem(int startComponent, int startData, int count);

	private void Awake()
	{
		_viewSizeX = uiPanel.GetViewSize().x;
		_viewSizeY = uiPanel.GetViewSize().y;
		_initPos = uiPanel.gameObject.transform.localPosition;
		_initWidgetPos = uiWidget.gameObject.transform.localPosition;
		_initOffset = uiPanel.clipOffset;
		_uiScrollView = uiPanel.GetComponent<UIScrollView>();
	}

	private void OnDestroy()
	{
		componentPool.Clear();
	}

	private void Update()
	{
		if (!_init)
		{
			return;
		}
		if (dragDir == EListDragDir.Vertical)
		{
			float num = _transPanel.localPosition.y - _lastest;
			if (Mathf.Abs(num) >= rowSpace)
			{
				int num2 = (int)Mathf.Floor(Mathf.Abs(num) / rowSpace);
				for (int i = 0; i < num2; i++)
				{
					if (num > 0f)
					{
						if ((_index + row - 1) * column < _count || loop)
						{
							UpdateComponent(EMoveDir.Up);
							_index++;
							_lastest += rowSpace;
						}
					}
					else if (_index > 1 || loop)
					{
						UpdateComponent(EMoveDir.Down);
						_index--;
						_lastest -= rowSpace;
					}
				}
			}
		}
		else
		{
			float num3 = _transPanel.localPosition.x - _lastest;
			if (Mathf.Abs(num3) >= columnSpace)
			{
				int num4 = (int)Mathf.Floor(Mathf.Abs(num3) / columnSpace);
				for (int j = 0; j < num4; j++)
				{
					if (num3 <= 0f)
					{
						if ((_index + column - 1) * row < _count || loop)
						{
							UpdateComponent(EMoveDir.Left);
							_index++;
							_lastest -= columnSpace;
							ResetOtherItemPos();
						}
					}
					else if (_index > 1 || loop)
					{
						UpdateComponent(EMoveDir.Right);
						_index--;
						_lastest += columnSpace;
						ResetOtherItemPos();
					}
				}
			}
		}
		bool flag = true;
		bool flag2 = true;
		if (dragDir == EListDragDir.Vertical)
		{
			flag = 0f - uiPanel.clipOffset.y < rowSpace / 3f || loop;
			flag2 = rowSpace * ((float)_count / (float)column) - (0f - uiPanel.clipOffset.y + uiPanel.height) < rowSpace / 3f || loop;
		}
		else
		{
			flag = uiPanel.clipOffset.x < columnSpace / 3f || loop;
			flag2 = columnSpace * ((float)_count / (float)row) - (uiPanel.clipOffset.x + uiPanel.width) < columnSpace / 3f || loop;
		}
		if (flag != _isStart || flag2 != _isEnd)
		{
			_isStart = flag;
			_isEnd = flag2;
			SetMoreTip(_isStart, _isEnd);
		}
	}

	protected virtual void SetMoreTip(bool start, bool end)
	{
	}

	protected void InitList(int componentCount)
	{
		if (_init)
		{
			ResetList();
			return;
		}
		_transPanel = uiPanel.gameObject.transform;
		ResetPanel();
		_count = componentCount;
		int componentNeedCount = GetComponentNeedCount();
		InitComponent(componentNeedCount);
		_index = 0;
		_firstSign = 0;
		if (dragDir == EListDragDir.Vertical)
		{
			_lastSign = (int)Mathf.Ceil(componentPool.Count / column) - 1;
			_lastest = _transPanel.localPosition.y;
			RefreshItem(0, -column, componentNeedCount);
		}
		else
		{
			_lastSign = (int)Mathf.Ceil(componentPool.Count / row) - 1;
			_lastest = _transPanel.localPosition.x;
			RefreshItem(0, -row, componentNeedCount);
		}
		SetCompCount();
		SetMoreTip(_isStart, _isEnd);
		_init = true;
	}

	protected void ResetList(int dataCount = -1)
	{
		if (_init)
		{
			if (dataCount >= 0)
			{
				_count = dataCount;
			}
			ResetPanel();
			for (int i = 0; i < componentPool.Count; i++)
			{
				SetComponentPos(i);
			}
			_index = 0;
			_firstSign = 0;
			if (dragDir == EListDragDir.Vertical)
			{
				_lastSign = (int)Mathf.Ceil(componentPool.Count / column) - 1;
				_lastest = _transPanel.localPosition.y;
				RefreshItem(0, -column, componentPool.Count);
			}
			else
			{
				_lastSign = (int)Mathf.Ceil(componentPool.Count / row) - 1;
				_lastest = _transPanel.localPosition.x;
				RefreshItem(0, -row, componentPool.Count);
			}
			SetCompCount();
		}
	}

	public void SetSelectItem(GameObject obj)
	{
		_objSelect = obj;
		_selectIndex = GetDataIndex(_objSelect);
	}

	public void ResetOtherItemPos()
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			GameObject gameObject = componentPool.get_Item(i);
			int dataIndex = GetDataIndex(gameObject);
			Vector3 componentPos = GetComponentPos(dataIndex);
			if (_selectIndex > dataIndex)
			{
				componentPos.x -= MOVE_LENGTH;
			}
			else if (_selectIndex < dataIndex)
			{
				componentPos.x += MOVE_LENGTH;
			}
			gameObject.transform.localPosition = componentPos;
		}
	}

	protected int GetDataIndex(GameObject comp)
	{
		int num = componentPool.IndexOf(comp);
		if (num < 0)
		{
			return num;
		}
		if (dragDir == EListDragDir.Vertical)
		{
			int num2 = num / column;
			int num3 = num % column;
			return ((int)Mathf.Ceil((float)(_index - num2) / (float)row) * row + num2 - 1) * column + num3;
		}
		int num4 = num / row;
		int num5 = num % row;
		return ((int)Mathf.Ceil((float)(_index - num4) / (float)column) * column + num4 - 1) * row + num5;
	}

	protected void AutoMove(Vector3 direction)
	{
		if (!(_uiScrollView == null))
		{
			_uiScrollView.MoveRelative(direction);
		}
	}

	private void SetWidgetSize()
	{
		if (dragDir == EListDragDir.Vertical)
		{
			row = (int)Mathf.Ceil(uiPanel.height / rowSpace);
		}
		else
		{
			column = (int)Mathf.Ceil(uiPanel.width / columnSpace);
		}
		uiWidget.width = (int)Mathf.Ceil(columnSpace * (float)column);
		uiWidget.height = (int)Mathf.Ceil(rowSpace * (float)row);
	}

	private int GetComponentNeedCount()
	{
		if (dragDir == EListDragDir.Vertical)
		{
			row = (int)Mathf.Ceil(uiPanel.height / rowSpace) + 1 + 2;
		}
		else
		{
			column = (int)Mathf.Ceil(uiPanel.width / columnSpace) + 1 + 2;
		}
		return row * column;
	}

	private void InitComponent(int needCount)
	{
		for (int i = 0; i < needCount; i++)
		{
			AddComponent();
			SetComponentPos(i);
		}
	}

	private void UpdateComponent(EMoveDir dir)
	{
		switch (dir)
		{
		case EMoveDir.Up:
		{
			Vector3 localPosition3 = componentPool.get_Item(_lastSign * column).gameObject.transform.localPosition;
			for (int j = _firstSign * column; j < (_firstSign + 1) * column; j++)
			{
				Vector3 localPosition4 = componentPool.get_Item(j).gameObject.transform.localPosition;
				localPosition4.y = localPosition3.y - rowSpace;
				componentPool.get_Item(j).gameObject.transform.localPosition = localPosition4;
			}
			RefreshItem(_firstSign * column, (_index + row - 1) * column, column);
			_lastSign = _firstSign;
			if (_firstSign < (int)Mathf.Ceil(componentPool.Count / column) - 1)
			{
				_firstSign++;
			}
			else
			{
				_firstSign = 0;
			}
			break;
		}
		case EMoveDir.Down:
		{
			Vector3 localPosition7 = componentPool.get_Item(_firstSign * column).gameObject.transform.localPosition;
			for (int l = _lastSign * column; l < (_lastSign + 1) * column; l++)
			{
				Vector3 localPosition8 = componentPool.get_Item(l).gameObject.transform.localPosition;
				localPosition8.y = localPosition7.y + rowSpace;
				componentPool.get_Item(l).gameObject.transform.localPosition = localPosition8;
			}
			RefreshItem(_lastSign * column, (_index - 2) * column, column);
			_firstSign = _lastSign;
			if (_lastSign > 0)
			{
				_lastSign--;
			}
			else
			{
				_lastSign = (int)Mathf.Ceil(componentPool.Count / column) - 1;
			}
			break;
		}
		case EMoveDir.Left:
		{
			Vector3 localPosition5 = componentPool.get_Item(_lastSign * row).gameObject.transform.localPosition;
			for (int k = _firstSign * row; k < (_firstSign + 1) * row; k++)
			{
				Transform transform2 = componentPool.get_Item(k).gameObject.transform;
				Vector3 localPosition6 = transform2.localPosition;
				localPosition6.x = localPosition5.x + columnSpace;
				transform2.localPosition = localPosition6;
			}
			RefreshItem(_firstSign * row, (_index + column - 1) * row, row);
			_lastSign = _firstSign;
			if (_firstSign < (int)Mathf.Ceil(componentPool.Count / row) - 1)
			{
				_firstSign++;
			}
			else
			{
				_firstSign = 0;
			}
			break;
		}
		case EMoveDir.Right:
		{
			Vector3 localPosition = componentPool.get_Item(_firstSign * row).gameObject.transform.localPosition;
			for (int i = _lastSign * row; i < (_lastSign + 1) * row; i++)
			{
				Transform transform = componentPool.get_Item(i).gameObject.transform;
				Vector3 localPosition2 = transform.localPosition;
				localPosition2.x = localPosition.x - columnSpace;
				transform.localPosition = localPosition2;
			}
			RefreshItem(_lastSign * row, (_index - 2) * row, row);
			_firstSign = _lastSign;
			if (_lastSign > 0)
			{
				_lastSign--;
			}
			else
			{
				_lastSign = (int)Mathf.Ceil(componentPool.Count / row) - 1;
			}
			break;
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
		componentPool.Add(gameObject);
	}

	private void SetComponentPos(int index)
	{
		int num = 0;
		int num2 = 0;
		if (dragDir == EListDragDir.Vertical)
		{
			num = index / column;
			num2 = index % column;
			componentPool.get_Item(index).gameObject.transform.localPosition = new Vector3((float)num2 * columnSpace + columnOffset, (float)(num - 1) * (0f - rowSpace) + rowOffset, 0f);
		}
		else
		{
			num2 = index / row;
			num = index % row;
			componentPool.get_Item(index).gameObject.transform.localPosition = new Vector3((float)(num2 - 1) * columnSpace + columnOffset, (float)num * (0f - rowSpace) + rowOffset, 0f);
		}
	}

	private Vector3 GetComponentPos(int index)
	{
		Vector3 zero = Vector3.zero;
		int num = 0;
		int num2 = 0;
		if (dragDir == EListDragDir.Vertical)
		{
			num = index / column;
			num2 = index % column;
			zero = new Vector3((float)num2 * columnSpace + columnOffset, (float)(num - 1) * (0f - rowSpace) + rowOffset, 0f);
		}
		else
		{
			num2 = index / row;
			num = index % row;
			zero = new Vector3((float)(num2 - 1) * columnSpace + columnOffset, (float)num * (0f - rowSpace) + rowOffset, 0f);
		}
		return zero;
	}

	private void SetCompCount()
	{
		_compCount = 0;
		for (int i = 0; i < componentPool.Count; i++)
		{
			if (componentPool.get_Item(i) != null && GLMisc.GetActive(componentPool.get_Item(i)))
			{
				_compCount++;
			}
		}
	}
}
