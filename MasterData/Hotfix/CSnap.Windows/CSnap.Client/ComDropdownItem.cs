#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class ComDropdownItem : UIComponentBase
{
	public enum DropdownType
	{
		Top,
		Bottom,
		Auto
	}

	private struct OptionInfo
	{
		public int id;

		public string title;

		public int order;
	}

	public class OptionCell
	{
		public GameObject go;

		public UIToggleEx toggle;
	}

	public delegate void DelegateToggleChanged(int oldId, int newId);

	private MonoComDropdownItem _monoData;

	public UIPopMaskBlocker uiPopMaskBlocker;

	public DropdownType dropdownType;

	[Header("下拉框相对按钮的偏移")]
	public int offsetY;

	private bool _isExpand;

	private bool _Init;

	private bool _Apply;

	private RectTransform rect_list;

	private List<OptionInfo> _optionList = new List<OptionInfo>();

	private List<OptionCell> _optionCellList = new List<OptionCell>();

	public Func<int, bool> checkValueChangeValid;

	public DelegateToggleChanged onValueChanged;

	private int _toggleSelectIndex = -1;

	private UIDropDown.DropListEvent m_OnDropListChanged = new UIDropDown.DropListEvent();

	private uint _timerId;

	public UIDropDown.DropListEvent onDropListChanged
	{
		get
		{
			return m_OnDropListChanged;
		}
		set
		{
			m_OnDropListChanged = value;
		}
	}

	public void AddOptions(int id, ulong textId)
	{
		LocalizationManager.Instance.TryGetLanguage(textId, out var value);
		AddOptions(id, value);
	}

	public void AddOptions(int id, string text)
	{
		OptionInfo item = new OptionInfo
		{
			id = id,
			title = text,
			order = _optionList.Count
		};
		_optionList.Add(item);
	}

	public void Apply(int defIdx = 0)
	{
		_Apply = true;
		InitItem();
		if (_optionList.Count <= 0)
		{
			CSnapLogInstance.Error("没有添加任何元素，不可以apply");
			return;
		}
		_toggleSelectIndex = defIdx;
		RefreshList();
		if (_optionCellList.get_Item(_toggleSelectIndex) != null)
		{
			_optionCellList.get_Item(_toggleSelectIndex).toggle.SetIsOn(isOn: true);
		}
		SetExpand(isExpand: false, isForce: true);
		RefreshCurType();
		_Apply = false;
		onValueChanged?.Invoke(-1, _optionList.get_Item(_toggleSelectIndex).id);
	}

	public void SetIdOn(int id, bool withoutNotify = false)
	{
		if (_toggleSelectIndex >= 0 && _optionList.get_Item(_toggleSelectIndex).id == id)
		{
			onValueChanged?.Invoke(id, id);
			return;
		}
		for (int i = 0; i < _optionList.Count; i++)
		{
			if (_optionCellList.get_Item(i) != null && _optionList.get_Item(i).id == id)
			{
				_optionCellList.get_Item(i).toggle.SetIsOn(isOn: true);
			}
		}
		if (withoutNotify)
		{
			SetExpand(isExpand: false);
		}
	}

	public void Clear()
	{
		InitItem();
		_optionList.Clear();
		SetExpand(isExpand: false);
		onValueChanged = null;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		GetComponent<UIButton>().onClick.AddListener(OnClickBtn);
	}

	public override void OnClose()
	{
		base.OnClose();
		GetComponent<Button>().onClick.RemoveListener(OnClickBtn);
		Clear();
		ClearList();
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		onDropListChanged.RemoveAllListeners();
	}

	public void InitItem()
	{
		if (!_Init)
		{
			if (_monoData == null)
			{
				_monoData = GetComponent<MonoComDropdownItem>();
			}
			if (uiPopMaskBlocker == null)
			{
				uiPopMaskBlocker = GetComponent<UIPopMaskBlocker>();
			}
			rect_list = _monoData.listBox.transform as RectTransform;
			InitListBox();
			uiPopMaskBlocker.SetOnClickFunc(OnClickBtn);
		}
	}

	[ContextMenu("InitListBox")]
	private void InitListBox()
	{
		RectTransform rectTransform = _monoData.transOptions as RectTransform;
		switch (dropdownType)
		{
		case DropdownType.Top:
			rectTransform.anchoredPosition = new Vector2(0f, offsetY);
			rect_list.anchorMin = Vector2.zero;
			rect_list.anchorMax = Vector2.right;
			rect_list.pivot = Vector2.zero;
			rect_list.anchoredPosition = Vector2.zero;
			break;
		case DropdownType.Bottom:
		{
			float y = (transform as RectTransform).sizeDelta.y;
			rectTransform.anchoredPosition = new Vector2(0f, 0f - y - (float)offsetY);
			rect_list.anchorMin = Vector2.up;
			rect_list.anchorMax = Vector2.one;
			rect_list.pivot = Vector2.up;
			rect_list.anchoredPosition = Vector2.zero;
			break;
		}
		}
	}

	private void RefreshCurType()
	{
		OptionInfo optionInfo = _optionList.get_Item(_toggleSelectIndex);
		_monoData.txtTitle.SetText(optionInfo.title);
	}

	private void OnClickBtn()
	{
		SetExpand(!_isExpand);
		onDropListChanged?.Invoke(_isExpand);
	}

	private void SetExpand(bool isExpand, bool isForce = false)
	{
		if (!isForce && _isExpand == isExpand)
		{
			return;
		}
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_isExpand = isExpand;
		UIUtils.SetActive(_monoData.goArrow.gameObject, _isExpand);
		UIUtils.SetActive(_monoData.goUp.gameObject, !_isExpand);
		if (_isExpand)
		{
			uiPopMaskBlocker.CreateMaskBlocker();
			UIUtils.SetActive(_monoData.listBox.gameObject, flag: true);
			switch (dropdownType)
			{
			case DropdownType.Top:
				_monoData.listBox.GetComponent<Animation>().Play("Ani_Common_List_In_up");
				break;
			case DropdownType.Bottom:
				_monoData.listBox.GetComponent<Animation>().Play("Ani_Common_List_In_bottom");
				break;
			}
			return;
		}
		uiPopMaskBlocker.ClearMaskBlocker();
		_monoData.listBox.GetComponent<Animation>().Play("Ani_Common_List_Out");
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(() =>
		{
			if (_monoData.listBox.gameObject != null)
			{
				UIUtils.SetActive(_monoData.listBox.gameObject, flag: false);
			}
		}, 0.1f);
	}

	private void RefreshList()
	{
		ClearList();
		for (int i = 0; i < _optionList.Count; i++)
		{
			OptionInfo optionInfo = _optionList.get_Item(i);
			OptionCell cell = GetCell();
			cell.toggle.SetIsOnWithoutNotify(isOn: false);
			_optionCellList.Add(cell);
			cell.toggle.SetText(optionInfo.title);
			int j = i;
			cell.toggle.onValueChanged.AddListener((bool isOn) =>
			{
				if (isOn)
				{
					ToggleChanged(j);
				}
			});
		}
		GameObject itemByIndex = _monoData.listBox.GetItemByIndex(_toggleSelectIndex);
		if (itemByIndex != null)
		{
			itemByIndex.GetComponent<UIToggleEx>().SetIsOnWithoutNotify(isOn: true);
		}
	}

	private void ClearList()
	{
		for (int i = 0; i < _optionCellList.Count; i++)
		{
			_optionCellList.get_Item(i).toggle.onValueChanged.RemoveAllListeners();
		}
		_optionCellList.Clear();
		_monoData.listBox.IdleAll();
	}

	private void ToggleChanged(int index)
	{
		if (!_Apply)
		{
			OnClickBtn();
			if (checkValueChangeValid != null && !checkValueChangeValid(index))
			{
				RefreshList();
				return;
			}
			onValueChanged?.Invoke((_toggleSelectIndex < 0) ? (-1) : _optionList.get_Item(_toggleSelectIndex).id, _optionList.get_Item(index).id);
			_toggleSelectIndex = index;
			RefreshCurType();
		}
	}

	private OptionCell GetCell()
	{
		GameObject gameObject = _monoData.listBox.AddListItem();
		OptionCell optionCell = new OptionCell
		{
			go = gameObject
		};
		UIToggleEx component = gameObject.GetComponent<UIToggleEx>();
		component.onValueChanged.RemoveAllListeners();
		component.toggle.group = _monoData.listBox.transform.GetComponent<ToggleGroup>();
		optionCell.toggle = component;
		return optionCell;
	}
}
