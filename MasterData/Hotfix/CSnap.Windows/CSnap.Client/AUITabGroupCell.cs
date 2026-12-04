using System.Collections;
using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class AUITabGroupCell : AUIItemView
{
	[SerializeField]
	protected UIButton btn;

	private int _cellIndex;

	private UIListView _ownerListView;

	private bool _isSelected;

	protected int _index = -1;

	protected bool isSelect;

	public int CellIndex
	{
		get
		{
			return _cellIndex;
		}
		set
		{
			_cellIndex = value;
		}
	}

	public UIListView OwnerListView
	{
		get
		{
			return _ownerListView;
		}
		set
		{
			_ownerListView = value;
		}
	}

	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			_isSelected = value;
			UpdateSelectedState();
		}
	}

	public UIButton Btn => btn;

	public int Index => _index;

	public virtual void InitCell()
	{
		if (btn == null)
		{
			btn = GetComponent<UIButton>();
		}
		btn?.onClick.AddListener(OnButtonClick);
		OnInitCell();
	}

	public virtual void ReleaseCell()
	{
		btn?.onClick.RemoveListener(OnButtonClick);
		OnReleaseCell();
	}

	protected virtual void OnButtonClick()
	{
		if (_ownerListView != null)
		{
			_ownerListView.SelectCell(_cellIndex);
		}
	}

	public virtual void UpdateSelectedState()
	{
		if (btn != null)
		{
			btn.interactable = !_isSelected;
		}
		OnSelected(_isSelected);
	}

	public virtual void RefreshCell(IList dataList, int index)
	{
		OnRefreshCell(dataList, index);
	}

	public virtual void OnInitCell()
	{
	}

	public virtual void OnReleaseCell()
	{
	}

	public virtual void OnRefreshCell(IList dataList, int index)
	{
	}

	public virtual void OnSelected(bool isSelect)
	{
	}
}
