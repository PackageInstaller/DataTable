using System;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleDetailEquipItem : UIBaseNode
{
	protected class UIB_UIN_BattleDetailEquipItem
	{
		public ExToggle uIN_BattleDetailEquipItem { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExToggle>("uIN_BattleDetailEquipItem", out var value);
			uIN_BattleDetailEquipItem = value;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value2);
			commonItem = value2;
		}
	}

	private UIN_OneItem _item;

	private ItemEquipmentData _equip;

	private ExToggleGroup _group;

	private Action<ItemEquipmentData> _onSelected;

	protected UIB_UIN_BattleDetailEquipItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public ExToggle toggle => ui.uIN_BattleDetailEquipItem;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleDetailEquipItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_item = InitChildNode<UIN_OneItem>(ui.commonItem);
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

	public void Initialize(ItemEquipmentData equipItem, Action<ItemEquipmentData> onSelected, ExToggleGroup group)
	{
		_equip = equipItem;
		_onSelected = onSelected;
		ui.uIN_BattleDetailEquipItem.onValueChanged.RemoveListener(OnSelect);
		ui.uIN_BattleDetailEquipItem.onValueChanged.AddListener(OnSelect);
		_group = group;
		if ((bool)_group)
		{
			ui.uIN_BattleDetailEquipItem.group = group;
			group.RegisterToggle(ui.uIN_BattleDetailEquipItem);
		}
		_item.ShowEquip(_equip);
	}

	private void OnSelect(bool active)
	{
		if (active)
		{
			_onSelected?.Invoke(_equip);
		}
	}
}
