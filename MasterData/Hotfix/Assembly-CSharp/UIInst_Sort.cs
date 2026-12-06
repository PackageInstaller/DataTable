using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UIInst_Sort : MonoBehaviour
{
	public UI2DSprite sprite_btnBg;

	public Transform trans_sortPanel;

	public UILabel label_sortType;

	public Transform trans_grid;

	public Transform trans_item;

	public UIGrid grid;

	public UI2DSprite sprite_panelBg;

	public UI2DSprite sprite_arrow;

	private List<int> _sortTypeList;

	private List<string> _sortNameList;

	private List<UIInst_SortButton> _sortButtonList = new List<UIInst_SortButton>();

	private int _type;

	private Action<int, SortOrder> _action;

	private bool _isOpen;

	private SortOrder _order = SortOrder.Ascend;

	public void Init(List<SortType> list, List<string> nameList, Action<SortType, SortOrder> action = null, SortOrder order = SortOrder.Ascend, int initSortTypeIndex = 0)
	{
		List<int> list2 = new List<int>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add((int)list.get_Item(i));
		}
		Action<int, SortOrder> action2 = (int sortType, SortOrder sortOrder) =>
		{
			action?.Invoke((SortType)sortType, sortOrder);
		};
		Init(list2, nameList, action2, order, initSortTypeIndex);
	}

	public void Init(List<CharacterAttribKey> list, List<string> nameList, Action<CharacterAttribKey, SortOrder> action = null, SortOrder order = SortOrder.Ascend, int initSortTypeIndex = 0)
	{
		List<int> list2 = new List<int>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add((int)list.get_Item(i));
		}
		Action<int, SortOrder> action2 = (int attrKey, SortOrder sortOrder) =>
		{
			action?.Invoke((CharacterAttribKey)attrKey, sortOrder);
		};
		Init(list2, nameList, action2, order, initSortTypeIndex);
	}

	public void Init(List<int> list, List<string> nameList, Action<int, SortOrder> action, SortOrder order, int initSortTypeIndex)
	{
		_sortTypeList = list;
		_sortNameList = nameList;
		_sortButtonList.Clear();
		if (_sortTypeList != null && _sortNameList != null)
		{
			_action = action;
			_isOpen = false;
			_type = _sortTypeList.get_Item(initSortTypeIndex);
			_order = order;
			InitButtonList();
			SetCurrSortText();
			InitSortArrow();
			OpenSortPanel();
			Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchEnd>(CallBack_OnClick);
		}
	}

	private void Destroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchEnd>(CallBack_OnClick);
	}

	private void InitButtonList()
	{
		trans_item.gameObject.name = "0";
		trans_item.parent = trans_grid;
		GLMisc.HideAllChild(trans_grid);
		for (int i = 0; i < _sortTypeList.Count; i++)
		{
			int index = i;
			UIInst_SortButton component = GLMisc.GetChildWithClone(trans_grid, i.ToString(), trans_item).GetComponent<UIInst_SortButton>();
			if (component != null)
			{
				int type = _sortTypeList.get_Item(index);
				component.InitData(type, this);
				component.SetButtonText(_sortNameList.get_Item(i));
				_sortButtonList.Add(component);
			}
		}
		sprite_panelBg.height = 62 + _sortTypeList.Count * 100;
		grid.Reposition();
	}

	private void InitSortArrow()
	{
		if (_order == SortOrder.Descend)
		{
			sprite_arrow.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
		}
		else
		{
			sprite_arrow.transform.localEulerAngles = new Vector3(0f, 0f, 180f);
		}
	}

	public void SetSortType(int type)
	{
		_type = type;
		_isOpen = !_isOpen;
		_action?.Invoke(_type, _order);
		SetCurrSortText();
		OpenSortPanel();
	}

	public void SetSortOrder()
	{
		_order = ((_order == SortOrder.Descend) ? SortOrder.Ascend : SortOrder.Descend);
		_action?.Invoke(_type, _order);
	}

	public void CallBack_OnClick(Touch touch)
	{
		if (_isOpen && CheckIsTouchOutArea(touch))
		{
			CallBack_ClickSortBtn();
		}
	}

	public void CallBack_ClickSortBtn()
	{
		_isOpen = !_isOpen;
		OpenSortPanel();
	}

	public void CallBack_ClickSortOrder()
	{
		SetSortOrder();
		InitSortArrow();
	}

	private void SetCurrSortText()
	{
		int num = _sortTypeList.IndexOf(_type);
		if (num < _sortNameList.Count)
		{
			GLMisc.SetText(label_sortType, _sortNameList.get_Item(num));
		}
	}

	private void OpenSortPanel()
	{
		GLMisc.SetActive(trans_sortPanel, _isOpen);
		if (_isOpen)
		{
			sprite_btnBg.alpha = 1f;
		}
		else
		{
			sprite_btnBg.alpha = 230f / 255f;
		}
		SetSelectBtn();
	}

	private void SetSelectBtn()
	{
		for (int i = 0; i < _sortButtonList.Count; i++)
		{
			_sortButtonList.get_Item(i).RefreshSelect(_sortTypeList.get_Item(i) == _type);
		}
	}

	private bool CheckIsTouchOutArea(Touch touch)
	{
		Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
		if (uICamera != null)
		{
			Vector2 position = touch.position;
			Vector3 screenPositionFromWorldPosition = GLMisc.GetScreenPositionFromWorldPosition(uICamera, sprite_panelBg.transform.position);
			int num = sprite_panelBg.width / 2;
			int height = sprite_panelBg.height;
			if (!(position.x < screenPositionFromWorldPosition.x - (float)num) && !(position.x > screenPositionFromWorldPosition.x + (float)num) && !(position.y < screenPositionFromWorldPosition.y - (float)height))
			{
				return position.y > screenPositionFromWorldPosition.y + 50f;
			}
			return true;
		}
		return false;
	}
}
