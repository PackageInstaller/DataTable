using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Helper;
using Unity.Mathematics;
using UnityEngine;

namespace GameLogic.UI;

public class NewCommonLoopScrollList : MonoBehaviour
{
	private static readonly string GENERAL_TABULATION = "UI_General_Tabulation";

	private static readonly float DELAY_TIME = 0.05f;

	private static readonly float START_TIME = 0.1f;

	public CommonItemRefersh refreshFunc;

	public Transform uiComponent;

	public UIPanel uiPanel;

	public UIWidget uiWidget;

	public EListDragDir dragDir;

	public int row = 1;

	private float rowSpace = 10f;

	public float rowOffset;

	public int column = 1;

	private float columnSpace = 10f;

	public float columnOffset;

	public bool useAnim;

	private List<Transform> componentPool = new List<Transform>();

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

	public Transform trans_arrowStart;

	public Transform trans_arrowEnd;

	private Transform trans_selectItem;

	private int _compCount;

	private bool isInitParams;

	private bool _isDelayShowAnim;

	public float RowSpace => rowSpace;

	public float ColumnSpace => columnSpace;

	public bool IsInit => _init;

	public int Count => _count;

	private string LoopScrollListName => gameObject.GetInstanceID().ToString();

	private void Awake()
	{
		isInitParams = false;
		InitParams();
	}

	private void InitParams()
	{
		if (!isInitParams)
		{
			_transPanel = uiPanel.gameObject.transform;
			_viewSizeX = uiPanel.GetViewSize().x;
			_viewSizeY = uiPanel.GetViewSize().y;
			_initPos = uiPanel.gameObject.transform.localPosition;
			_initWidgetPos = uiWidget.gameObject.transform.localPosition;
			_initOffset = uiPanel.clipOffset;
			_uiScrollView = uiPanel.GetComponent<UIScrollView>();
			InitChildItem();
			InitViewSize();
			isInitParams = true;
		}
	}

	private void InitViewSize()
	{
		int num = MonoSingleton<UIMgr>.Get().GetScreenSize().y - 1920;
		_viewSizeY += num;
	}

	public void InitChildItem()
	{
		UIWidget component = uiComponent.GetComponent<UIWidget>();
		if (component != null)
		{
			rowSpace = component.height;
			columnSpace = component.width;
		}
		GLMisc.SetActive(uiComponent, in_enable: false);
		if (useAnim)
		{
			uiComponent.gameObject.SafeAddComponent<Animation>().AddClip(GLMisc.LoadUIAnimation(GENERAL_TABULATION), GENERAL_TABULATION);
		}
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
						UpdateComponent(EMoveDir.Up);
						_index++;
						_lastest += rowSpace;
					}
					else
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
						UpdateComponent(EMoveDir.Left);
						_index++;
						_lastest -= columnSpace;
					}
					else
					{
						UpdateComponent(EMoveDir.Right);
						_index--;
						_lastest += columnSpace;
					}
				}
			}
		}
		bool flag = true;
		bool flag2 = true;
		if (dragDir == EListDragDir.Vertical)
		{
			flag = 0f - uiPanel.clipOffset.y < rowSpace / 3f;
			flag2 = rowSpace * ((float)_count / (float)column) - (0f - uiPanel.clipOffset.y + uiPanel.height) < rowSpace / 3f;
		}
		else
		{
			flag = uiPanel.clipOffset.x < columnSpace / 3f;
			flag2 = columnSpace * ((float)_count / (float)row) - (uiPanel.clipOffset.x + uiPanel.width) < columnSpace / 3f;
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
		GLMisc.SetActive(trans_arrowStart, !start);
		GLMisc.SetActive(trans_arrowEnd, !end);
	}

	private void CheckArrowNeedHide()
	{
		if (_count == 0)
		{
			GLMisc.SetActive(trans_arrowStart, in_enable: false);
			GLMisc.SetActive(trans_arrowEnd, in_enable: false);
		}
	}

	public void RefreshItem(int startComponent, int startData, int count)
	{
		for (int i = 0; i < count; i++)
		{
			Transform mo_trans = componentPool.get_Item(startComponent + i);
			if (startData + i >= 0 && startData + i < Count)
			{
				GLMisc.SetActive(mo_trans, in_enable: true);
				if (refreshFunc != null)
				{
					refreshFunc(startData + i, mo_trans);
				}
			}
			else
			{
				GLMisc.SetActive(mo_trans, in_enable: false);
			}
		}
	}

	public void PlayShowAnim(int startComponent, int startData, int count)
	{
		if (!useAnim)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			int num = startData + i;
			if (num >= _count)
			{
				break;
			}
			Transform trans = componentPool.get_Item(startComponent + i);
			PlayItemShowAnim(trans, START_TIME + (float)num * DELAY_TIME);
		}
	}

	private void LateUpdate()
	{
		if (_isDelayShowAnim)
		{
			DelayShowAnim();
			_isDelayShowAnim = false;
		}
	}

	public void PlayShowAnim(float delayTime = 0.02f)
	{
		if (useAnim)
		{
			_isDelayShowAnim = true;
		}
	}

	private void DelayShowAnim()
	{
		GameTimer.Clear(LoopScrollListName, ignoreAction: true);
		List<VecInt2> list = new List<VecInt2>();
		for (int i = 0; i < componentPool.Count; i++)
		{
			int dataIndex = GetDataIndex(componentPool.get_Item(i));
			list.Add(new VecInt2(dataIndex, i));
		}
		list.Sort((VecInt2 x, VecInt2 y) => x.x.CompareTo(y.x));
		for (int num = 0; num < list.Count; num++)
		{
			PlayItemShowAnim(componentPool.get_Item(list.get_Item(num).y), (float)num * DELAY_TIME);
		}
	}

	private void PlayItemShowAnim(Transform trans, float delayTime)
	{
		if (trans == null)
		{
			return;
		}
		UIWidget component = trans.GetComponent<UIWidget>();
		if (component == null)
		{
			return;
		}
		component.alpha = 0f;
		Animation anim = trans.GetComponent<Animation>();
		if (anim == null)
		{
			return;
		}
		GameTimer.Create(LoopScrollListName, delayTime, null, () =>
		{
			if (!(anim == null))
			{
				anim.Play(GENERAL_TABULATION);
			}
		});
	}

	public void RefreshAtIndex(int _dataIndex)
	{
		foreach (Transform item in componentPool)
		{
			if (GetDataIndex(item) == _dataIndex && refreshFunc != null)
			{
				refreshFunc(_dataIndex, item.transform);
			}
		}
	}

	public Transform GetTransformByDataIndex(int _dataIndex)
	{
		foreach (Transform item in componentPool)
		{
			if (GetDataIndex(item) == _dataIndex)
			{
				return item.transform;
			}
		}
		return null;
	}

	public void InitList(int componentCount, bool resetPanel = true)
	{
		if (_init)
		{
			ResetList(componentCount, resetPanel);
			return;
		}
		_count = componentCount;
		int componentNeedCount = GetComponentNeedCount();
		CheckArrowNeedHide();
		InitComponent(componentNeedCount);
		_index = 0;
		_firstSign = 0;
		if (dragDir == EListDragDir.Vertical)
		{
			_lastSign = (int)Mathf.Ceil(componentPool.Count / column) - 1;
			_lastest = _transPanel.localPosition.y;
			RefreshItem(0, -column, componentNeedCount);
			PlayShowAnim(0, -column, componentNeedCount);
		}
		else
		{
			_lastSign = (int)Mathf.Ceil(componentPool.Count / row) - 1;
			_lastest = _transPanel.localPosition.x;
			RefreshItem(0, -row, componentNeedCount);
			PlayShowAnim(0, -column, componentNeedCount);
		}
		SetCompCount();
		_init = true;
	}

	public void RefreshList(int _dataCount, bool resetPanel = true)
	{
		InitParams();
		if (IsInit)
		{
			ResetList(_dataCount, resetPanel);
		}
		else
		{
			InitList(_dataCount, resetPanel);
		}
	}

	public void ResetList(int dataCount = -1, bool resetPanel = true)
	{
		if (!_init)
		{
			return;
		}
		if (dataCount >= 0)
		{
			_count = dataCount;
		}
		StopSpringPanel();
		CheckArrowNeedHide();
		if (resetPanel)
		{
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
				PlayShowAnim(0, -column, componentPool.Count);
			}
			else
			{
				_lastSign = (int)Mathf.Ceil(componentPool.Count / row) - 1;
				_lastest = _transPanel.localPosition.x;
				PlayShowAnim(0, -row, componentPool.Count);
			}
		}
		for (int j = 0; j < componentPool.Count; j++)
		{
			int dataIndex = GetDataIndex(componentPool.get_Item(j));
			RefreshItem(j, dataIndex, 1);
		}
		SetCompCount();
	}

	public int GetDataIndex(Transform comp)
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

	public void AutoMove(Vector3 direction)
	{
		if (!(_uiScrollView == null))
		{
			_uiScrollView.MoveRelative(direction);
		}
	}

	public void AutoMove(int index)
	{
		if (!(_uiScrollView == null))
		{
			Vector3 componentPos = GetComponentPos(index);
			Vector3 maxScrollVector = GetMaxScrollVector();
			if (dragDir == EListDragDir.Vertical)
			{
				componentPos.y = math.clamp(componentPos.y, 0f, maxScrollVector.y);
			}
			else
			{
				componentPos.x = 0f - math.clamp(componentPos.x, 0f, maxScrollVector.x);
			}
			_uiScrollView.MoveRelative(componentPos);
		}
	}

	public void MoveItems(Transform startTrans, Vector3 direction, EventDelegate.Callback finishAction = null)
	{
		for (int i = 0; i < componentPool.Count; i++)
		{
			Transform transform = componentPool.get_Item(i);
			Vector3 localPosition = transform.localPosition;
			if (dragDir == EListDragDir.Vertical)
			{
				if (transform.localPosition.y <= startTrans.localPosition.y)
				{
					TweenPosition tweenPosition = TweenPosition.Begin(transform.gameObject, 0.1f, localPosition + direction);
					if (tweenPosition != null && finishAction != null)
					{
						tweenPosition.onFinished.Add(new EventDelegate(finishAction));
					}
				}
			}
			else if (transform.localPosition.x <= startTrans.localPosition.x)
			{
				TweenPosition tweenPosition2 = TweenPosition.Begin(transform.gameObject, 0.1f, localPosition + direction);
				if (tweenPosition2 != null && finishAction != null)
				{
					tweenPosition2.onFinished.Add(new EventDelegate(finishAction));
				}
			}
		}
	}

	public void SetSelectItem(Transform trans)
	{
		GLMisc.SetActive(trans_selectItem, in_enable: false);
		trans_selectItem = trans;
		GLMisc.SetActive(trans_selectItem, in_enable: true);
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
			row = (int)Mathf.Ceil(_viewSizeY / rowSpace) + 3;
		}
		else
		{
			column = (int)Mathf.Ceil(_viewSizeX / columnSpace) + 3;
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
			Vector3 localPosition3 = componentPool.get_Item(_lastSign * column).localPosition;
			for (int j = _firstSign * column; j < (_firstSign + 1) * column; j++)
			{
				Vector3 localPosition4 = componentPool.get_Item(j).localPosition;
				localPosition4.y = localPosition3.y - rowSpace;
				componentPool.get_Item(j).localPosition = localPosition4;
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
			Vector3 localPosition7 = componentPool.get_Item(_firstSign * column).localPosition;
			for (int l = _lastSign * column; l < (_lastSign + 1) * column; l++)
			{
				Vector3 localPosition8 = componentPool.get_Item(l).localPosition;
				localPosition8.y = localPosition7.y + rowSpace;
				componentPool.get_Item(l).localPosition = localPosition8;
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
			Vector3 localPosition5 = componentPool.get_Item(_lastSign * row).localPosition;
			for (int k = _firstSign * row; k < (_firstSign + 1) * row; k++)
			{
				Transform transform2 = componentPool.get_Item(k);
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
			Vector3 localPosition = componentPool.get_Item(_firstSign * row).localPosition;
			for (int i = _lastSign * row; i < (_lastSign + 1) * row; i++)
			{
				Transform transform = componentPool.get_Item(i);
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
		uiWidget.transform.localPosition = _initWidgetPos;
	}

	private void StopSpringPanel()
	{
		SpringPanel.Stop(gameObject);
	}

	private void AddComponent()
	{
		UIComponentBase component = uiComponent.GetComponent<UIComponentBase>();
		if (component != null)
		{
			UIComponentBase uIComponent = GLMisc.GetUIComponent<UIComponentBase>(component.GetType().Name, uiWidget.transform);
			if (uIComponent != null)
			{
				Misc.SetLayer(uIComponent.gameObject, uiWidget.gameObject.layer);
				componentPool.Add(uIComponent.transform);
			}
		}
		else
		{
			GameObject gameObject = Object.Instantiate(uiComponent.gameObject, uiWidget.transform);
			Misc.SetLayer(gameObject, uiWidget.gameObject.layer);
			componentPool.Add(gameObject.transform);
		}
	}

	private void SetComponentPos(int index)
	{
		int num = 0;
		int num2 = 0;
		if (dragDir == EListDragDir.Vertical)
		{
			num = index / column;
			num2 = index % column;
			componentPool.get_Item(index).localPosition = new Vector3((float)num2 * columnSpace + columnOffset, (float)(num - 1) * (0f - rowSpace) + rowOffset, 0f);
		}
		else
		{
			num2 = index / row;
			num = index % row;
			componentPool.get_Item(index).localPosition = new Vector3((float)(num2 - 1) * columnSpace + columnOffset, (float)num * (0f - rowSpace) + rowOffset, 0f);
		}
	}

	private Vector3 GetComponentPos(int index)
	{
		int num = 0;
		if (dragDir == EListDragDir.Vertical)
		{
			num = index / column;
			return new Vector3((float)(index % column) * columnSpace + columnOffset, (float)(num - 1) * rowSpace + rowOffset, 0f);
		}
		int num2 = index / row;
		return new Vector3(y: (float)(index % row) * rowSpace + rowOffset, x: (float)(num2 - 1) * columnSpace + columnOffset, z: 0f);
	}

	private Vector3 GetMaxScrollVector()
	{
		Vector3 componentPos = GetComponentPos(_count);
		if (dragDir == EListDragDir.Vertical)
		{
			componentPos.y -= _viewSizeY;
			componentPos.y += rowSpace;
		}
		else
		{
			componentPos.x -= _viewSizeX;
			componentPos.x += columnSpace;
		}
		return componentPos;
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
