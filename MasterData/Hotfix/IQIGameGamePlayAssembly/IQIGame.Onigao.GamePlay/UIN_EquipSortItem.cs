using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_EquipSortItem : UIBaseNode
{
	protected class UIB_UIN_EquipSortItem
	{
		public ExText text { get; protected set; }

		public GameObject selected { get; protected set; }

		public ExButton sortItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("text", out var value);
			text = value;
			__binding.TryGetVariableValue<GameObject>("selected", out var value2);
			selected = value2;
			__binding.TryGetVariableValue<ExButton>("sortItem", out var value3);
			sortItem = value3;
		}
	}

	private Action<UIEquipSortType> _onClick;

	private UIEquipSortType _curSortType;

	protected UIB_UIN_EquipSortItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_EquipSortItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.sortItem.onClick.AddListener(OnClicked);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnClicked()
	{
		_onClick?.Invoke(_curSortType);
	}

	public void Refresh(UIEquipSortType type, bool isSelected)
	{
		_curSortType = type;
		ui.text.text = APIUIEquip.GetSortName((int)type);
		ui.selected.SetActive(isSelected);
	}

	public void RegisterClicked(Action<UIEquipSortType> onClick)
	{
		_onClick = onClick;
	}
}
