using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WMScrollGridGroup : HotBehaviour
{
	public delegate void CreateShowItemCallBack(int idx, Vector2 pos, ScrollRect scroll);

	public delegate void RefreshItemCallBack(int idx, int newIdx, Vector2 pos);

	public ScrollRect ScrollRectCtrl;

	public bool IsVertical;

	public bool AlignedInTheMiddle;

	public bool AlignedInTheRight;

	public Vector2 CellSize = new Vector2(160f, 180f);

	public Vector2 Spacing = new Vector2(80f, 81f);

	public Vector2 Padding;

	public Vector2 PaddingButtom;

	public bool Reposition;

	public float ItemWaitTime;

	private RectTransform _listRect;

	private Vector2 _listRectSize = Vector2.zero;

	private float _cellXAndSpaceX;

	private float _cellYAndSpaceY;

	private float _areaWidth;

	private float _areaHalfWidth;

	private float _areaHeight;

	private float _areaHalfHeight;

	private float _heightStartPos;

	private float _widthStartPos;

	private int _maxCount;

	private int _currentWidthCount;

	private int _currentHeightCount;

	private bool _defaultInertia;

	private int _showHeightCount;

	private int _showWidthCount;

	private int _curShowStartIndex;

	private int _curShowEndIndex;

	private int _screenShowCount;

	private CreateShowItemCallBack _showItem;

	private CreateShowItemCallBack _refreshItemPos;

	private RefreshItemCallBack _refreshItemIndex;

	private CallBackInt _refreshItem;

	private CallBackInt _hideItem;

	private bool _defaultHor;

	private bool _defaultVer;

	private Coroutine _coroutine;

	private Coroutine _resetCoroutine;

	private Vector2 _tempPos = Vector2.zero;

	private float _indent;

	public override void Update()
	{
		if (Reposition)
		{
			Reposition = false;
			RefreshPosition();
		}
	}

	private void Awake()
	{
		_defaultInertia = ScrollRectCtrl.inertia;
		_defaultHor = ScrollRectCtrl.horizontal;
		_defaultVer = ScrollRectCtrl.vertical;
	}

	public void Init(CreateShowItemCallBack showItem, CallBackInt hideItem, RefreshItemCallBack refreshItemIndex, CreateShowItemCallBack refreshItemPos, CallBackInt refreshItem = null)
	{
		_showItem = showItem;
		_hideItem = hideItem;
		_refreshItemIndex = refreshItemIndex;
		_refreshItemPos = refreshItemPos;
		_refreshItem = refreshItem;
		_listRect = transform as RectTransform;
		Vector2 size = ScrollRectCtrl.GetComponent<RectTransform>().rect.size;
		_areaWidth = size.x;
		_areaHalfWidth = _areaWidth * 0.5f;
		_areaHeight = size.y;
		_areaHalfHeight = _areaHeight * 0.5f;
		ScrollRectCtrl.onValueChanged.AddListener(OnValueChanged);
	}

	private void RefreshPosition()
	{
		RefreshShow(_maxCount, onlyReposition: true);
	}

	public void RefreshShow(int maxCount, bool onlyReposition = false, int showStartIndex = 0)
	{
		_maxCount = maxCount;
		_cellXAndSpaceX = CellSize.x + Spacing.x;
		_cellYAndSpaceY = CellSize.y + Spacing.y;
		_showWidthCount = 1;
		float num = Padding.x + CellSize.x;
		while (num + Spacing.x + CellSize.x <= _areaWidth)
		{
			num += Spacing.x + CellSize.x;
			_showWidthCount++;
		}
		num += Padding.x;
		_showHeightCount = 1;
		float num2 = CellSize.y + Padding.y;
		if (IsVertical)
		{
			while (num2 <= _areaHeight)
			{
				num2 += Spacing.y + CellSize.y;
				_showHeightCount++;
			}
			_showHeightCount++;
			_currentHeightCount = Mathf.CeilToInt((float)_maxCount / (float)_showWidthCount);
			float b = CellSize.y * (float)_currentHeightCount + Spacing.y * (float)(_currentHeightCount - 1) + 1f + Padding.y + PaddingButtom.y;
			_listRectSize.x = _areaWidth;
			_listRectSize.y = Mathf.Max(_areaHeight, b);
			_listRect.sizeDelta = new Vector2(_areaWidth * (1f - _listRect.anchorMax.x + _listRect.anchorMin.x), _listRectSize.y);
			_listRect.pivot = new Vector2(0.5f, 1f);
			Vector3 zero = Vector3.zero;
			_heightStartPos = _areaHalfHeight;
			zero.y = _heightStartPos;
			ScrollRectCtrl.inertia = false;
			_listRect.localPosition = zero;
			if (AlignedInTheMiddle)
			{
				_indent = (_areaWidth - num) / 2f;
			}
			else if (AlignedInTheRight)
			{
				_indent = _areaWidth - num;
			}
			else
			{
				_indent = 0f;
			}
		}
		else
		{
			while (num2 + Spacing.y + CellSize.y <= _areaHeight)
			{
				num2 += Spacing.y + CellSize.y;
				_showHeightCount++;
			}
			_currentWidthCount = Mathf.CeilToInt((float)_maxCount / (float)_showHeightCount);
			float b2 = CellSize.x * (float)_currentWidthCount + Spacing.x * (float)(_currentWidthCount - 1) + Padding.x * 2f;
			_listRectSize.x = Mathf.Max(_areaWidth, b2);
			_listRectSize.y = _areaHeight;
			_listRect.sizeDelta = new Vector2(_listRectSize.x, _areaHeight * (1f - _listRect.anchorMax.y + _listRect.anchorMin.y));
			_listRect.pivot = new Vector2(0f, 0.5f);
			Vector3 zero2 = Vector3.zero;
			_widthStartPos = _areaHalfWidth;
			zero2.x = _widthStartPos;
			ScrollRectCtrl.inertia = false;
			_listRect.localPosition = zero2;
		}
		if (_resetCoroutine != null)
		{
			StopCoroutine(_resetCoroutine);
		}
		_resetCoroutine = StartCoroutine(ResetScrollInertia());
		InitShowItem(onlyReposition, showStartIndex);
	}

	private IEnumerator ResetScrollInertia()
	{
		yield return 0;
		ScrollRectCtrl.inertia = _defaultInertia;
	}

	private void InitShowItem(bool onlyReposition, int showStartIndex)
	{
		if (!onlyReposition)
		{
			_screenShowCount = Mathf.Min(_showWidthCount * _showHeightCount, _maxCount);
			if (!IsVertical)
			{
				_screenShowCount += 3 * _showHeightCount;
				_listRect.localPosition = new Vector2(0f - GetIndexPos(showStartIndex).x - _areaHalfWidth + CellSize.x / 2f, _listRect.localPosition.y);
			}
			else
			{
				_listRect.localPosition = new Vector2(_listRect.localPosition.x, GetIndexPos(showStartIndex).y + _areaHalfHeight + CellSize.y / 2f + Padding.y);
			}
			int num = Mathf.Min(showStartIndex + _screenShowCount, _maxCount) - 1;
			for (int i = showStartIndex; i <= num; i++)
			{
				_showItem(i, GetIndexPos(i), ScrollRectCtrl);
			}
			_curShowStartIndex = showStartIndex;
			_curShowEndIndex = num;
			if (ItemWaitTime != 0f)
			{
				if (_coroutine != null)
				{
					StopCoroutine(_coroutine);
				}
				_coroutine = StartCoroutine(ItemShowDelay());
			}
		}
		else
		{
			for (int j = _curShowStartIndex; j < _curShowStartIndex + _screenShowCount; j++)
			{
				_refreshItemPos(j, GetIndexPos(j), ScrollRectCtrl);
			}
		}
	}

	private IEnumerator ItemShowDelay()
	{
		ScrollRectCtrl.horizontal = false;
		ScrollRectCtrl.vertical = false;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).gameObject.SetActive(value: false);
			try
			{
				transform.GetChild(i).gameObject.GetComponent<Animator>().enabled = false;
			}
			catch
			{
				Debug.LogWarning("Item未绑定Animator");
			}
		}
		for (int j = 0; j < transform.childCount; j++)
		{
			transform.GetChild(j).gameObject.SetActive(value: true);
			try
			{
				transform.GetChild(j).gameObject.GetComponent<Animator>().enabled = true;
			}
			catch
			{
				Debug.LogWarning("Item未绑定Animator");
			}
			yield return new WaitForSeconds(ItemWaitTime);
		}
		ScrollRectCtrl.horizontal = _defaultHor;
		ScrollRectCtrl.vertical = _defaultVer;
	}

	public void OnValueChanged(Vector2 vec)
	{
		if (IsVertical)
		{
			VerticalOnValueChanged(vec);
		}
		else
		{
			HorizontalOnValueChanged(vec);
		}
	}

	public void HorizontalOnValueChanged(Vector2 vec)
	{
		float num = _listRect.localPosition.x - _widthStartPos + _areaWidth;
		if (num >= 0f)
		{
			num = 0f;
		}
		int num2 = Mathf.FloorToInt(Mathf.Abs(num) / _cellXAndSpaceX);
		int num3 = _showHeightCount * num2 - 1;
		int a = num3 + _screenShowCount - 1;
		num3 = Mathf.Max(0, num3);
		if (num3 >= _maxCount || num3 == _curShowStartIndex)
		{
			return;
		}
		if (num3 > _curShowStartIndex)
		{
			for (int i = _curShowStartIndex; i < num3; i++)
			{
				_hideItem(i);
			}
			a = Mathf.Min(a, _maxCount - 1);
			int num4 = ((_curShowEndIndex < num3) ? num3 : (_curShowEndIndex + 1));
			for (int j = num4; j <= a; j++)
			{
				_showItem(j, GetIndexPos(j), ScrollRectCtrl);
			}
			_curShowStartIndex = num3;
			_curShowEndIndex = a;
		}
		else
		{
			a = Mathf.Min(a, _maxCount - 1);
			for (int k = a + 1; k <= _curShowEndIndex; k++)
			{
				_hideItem(k);
			}
			for (int l = num3; l < _curShowStartIndex; l++)
			{
				_showItem(l, GetIndexPos(l), ScrollRectCtrl);
			}
			_curShowStartIndex = num3;
			_curShowEndIndex = a;
		}
	}

	public void VerticalOnValueChanged(Vector2 vec)
	{
		float num = _listRect.localPosition.y - _heightStartPos;
		if (num < 0f)
		{
			num = 0f;
		}
		int num2 = Mathf.FloorToInt(Mathf.Abs(num) / _cellYAndSpaceY);
		int num3 = _showWidthCount * num2;
		if (num3 >= _maxCount || num3 == _curShowStartIndex)
		{
			return;
		}
		if (num3 > _curShowStartIndex)
		{
			for (int i = _curShowStartIndex; i < num3; i++)
			{
				_hideItem(i);
			}
			int num4 = num3 + _screenShowCount - 1;
			if (num4 >= _maxCount - 1)
			{
				num4 = _maxCount - 1;
			}
			for (int j = _curShowEndIndex + 1; j <= num4; j++)
			{
				_showItem(j, GetIndexPos(j), ScrollRectCtrl);
			}
			_curShowStartIndex = num3;
			_curShowEndIndex = num4;
		}
		else if (num3 < _curShowStartIndex)
		{
			int num5 = num3 + _screenShowCount - 1;
			if (num5 > _maxCount - 1)
			{
				num5 = _maxCount - 1;
			}
			for (int k = num5 + 1; k <= _curShowEndIndex; k++)
			{
				_hideItem(k);
			}
			for (int l = num3; l < _curShowStartIndex; l++)
			{
				_showItem(l, GetIndexPos(l), ScrollRectCtrl);
			}
			_curShowStartIndex = num3;
			_curShowEndIndex = num5;
		}
	}

	public void OnRemoveOneItem(int index)
	{
		if (index < _curShowStartIndex)
		{
			_hideItem(_curShowStartIndex);
		}
		else
		{
			if (index > _curShowEndIndex)
			{
				return;
			}
			_hideItem(index);
		}
		for (int i = index + 1; i <= _curShowEndIndex; i++)
		{
			_refreshItemIndex(i, i - 1, GetIndexPos(i - 1));
		}
		int num = _maxCount - 1;
		if (_curShowEndIndex < num)
		{
			_showItem(_curShowEndIndex, GetIndexPos(_curShowEndIndex), ScrollRectCtrl);
		}
		else
		{
			_curShowEndIndex--;
		}
		_maxCount--;
		if (IsVertical)
		{
			int num2 = Mathf.CeilToInt((float)_maxCount / (float)_showWidthCount);
			if (_currentHeightCount != num2)
			{
				float b = CellSize.y * (float)num2 + Spacing.x * (float)(num2 - 1);
				_listRectSize.y = Mathf.Max(_areaWidth, b);
				_listRect.sizeDelta = new Vector2(_areaWidth * (1f - _listRect.anchorMax.x + _listRect.anchorMin.x), _listRectSize.y);
				_currentHeightCount = num2;
				for (int j = _curShowStartIndex; j <= _curShowEndIndex; j++)
				{
					_refreshItemPos(j, GetIndexPos(j), ScrollRectCtrl);
				}
			}
			return;
		}
		int num3 = Mathf.CeilToInt((float)_maxCount / (float)_showHeightCount);
		if (_currentWidthCount != num3)
		{
			float b2 = CellSize.x * (float)num3 + Spacing.x * (float)(num3 - 1);
			_listRectSize.x = Mathf.Max(_areaWidth, b2);
			_listRect.sizeDelta = new Vector2(_listRectSize.x, _areaHeight * (1f - _listRect.anchorMax.y + _listRect.anchorMin.y));
			_currentWidthCount = num3;
			for (int k = _curShowStartIndex; k <= _curShowEndIndex; k++)
			{
				_refreshItemPos(k, GetIndexPos(k), ScrollRectCtrl);
			}
		}
	}

	public void TryOnAddOneItem(int index)
	{
		if (index <= _curShowEndIndex || _curShowEndIndex >= _maxCount - 1)
		{
			if (_curShowEndIndex < _maxCount - 1)
			{
				_hideItem(_curShowEndIndex);
			}
			else
			{
				_curShowEndIndex++;
			}
			for (int num = _curShowEndIndex - 1; num >= index; num--)
			{
				_refreshItemIndex(num, num + 1, GetIndexPos(num + 1));
			}
			_showItem(index, GetIndexPos(index), ScrollRectCtrl);
			_maxCount++;
			_screenShowCount = Mathf.Min(_showWidthCount * _showHeightCount, _maxCount);
			RefreshShow(_maxCount, onlyReposition: true);
		}
	}

	public void TryRefreshOneItem(int index)
	{
		if (index >= _curShowStartIndex && index <= _curShowEndIndex && _refreshItem != null)
		{
			_refreshItem(index);
		}
	}

	private Vector2 GetIndexPos1(int index)
	{
		int num = index / _showHeightCount;
		int num2 = index % _showHeightCount;
		_tempPos.x = 0.5f * CellSize.x + (float)num * (CellSize.x + Spacing.x);
		_tempPos.y = _areaHalfHeight - (0.5f + (float)num2) * (CellSize.y + Spacing.y);
		return _tempPos;
	}

	public Vector2 GetIndexPos(int index)
	{
		if (IsVertical)
		{
			float num = _indent + _listRectSize.x * -0.5f + Padding.x;
			float num2 = 0f - Padding.y;
			int num3 = index / _showWidthCount;
			int num4 = index % _showWidthCount;
			_tempPos.x = num + 0.5f * CellSize.x + (float)num4 * (CellSize.x + Spacing.x);
			_tempPos.y = num2 - 0.5f * CellSize.y - (float)num3 * (CellSize.y + Spacing.y);
			return _tempPos;
		}
		float num5 = _listRectSize.x * -0.5f + Padding.x + (0.5f - _listRect.pivot.x) * _listRectSize.x;
		float num6 = _listRectSize.y * 0.5f - Padding.y;
		int num7 = index / _showHeightCount;
		int num8 = index % _showHeightCount;
		_tempPos.x = num5 + 0.5f * CellSize.x + (float)num7 * (CellSize.x + Spacing.x);
		_tempPos.y = num6 - 0.5f * CellSize.y - (float)num8 * (CellSize.y + Spacing.y);
		return _tempPos;
	}
}
