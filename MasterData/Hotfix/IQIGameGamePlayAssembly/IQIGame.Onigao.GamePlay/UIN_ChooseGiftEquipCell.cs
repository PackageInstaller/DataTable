using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ChooseGiftEquipCell : UIBaseNode
{
	protected class UIB_UIN_ChooseGiftEquipCell
	{
		public GameObject cell { get; protected set; }

		public ExText textName { get; protected set; }

		public GameObject select { get; protected set; }

		public GameObject cancelSelect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("cell", out var value);
			cell = value;
			__binding.TryGetVariableValue<ExText>("textName", out var value2);
			textName = value2;
			__binding.TryGetVariableValue<GameObject>("select", out var value3);
			select = value3;
			__binding.TryGetVariableValue<GameObject>("cancelSelect", out var value4);
			cancelSelect = value4;
		}
	}

	private UIN_CommonEquip item;

	private int itemCid;

	protected UIB_UIN_ChooseGiftEquipCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ChooseGiftEquipCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		item = InitChildNode<UIN_CommonEquip>(ui.cell);
		ui.select.SetActive(value: false);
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

	public void Show(int itemCid, int itemNum)
	{
		if (!item.ShowTemplate(itemCid, itemNum))
		{
			Hide();
			return;
		}
		Show();
		this.itemCid = itemCid;
		ShowName();
	}

	private void ShowName()
	{
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		ui.textName.text = cfgItem.Name;
	}
}
