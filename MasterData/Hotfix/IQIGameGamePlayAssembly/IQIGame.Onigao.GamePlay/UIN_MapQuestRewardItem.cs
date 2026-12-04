using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapQuestRewardItem : UIBaseNode
{
	protected class UIB_UIN_MapQuestRewardItem
	{
		public GameObject commonItem { get; protected set; }

		public ExText textNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value);
			commonItem = value;
			__binding.TryGetVariableValue<ExText>("textNum", out var value2);
			textNum = value2;
		}
	}

	private UIN_OneItem _itemCell;

	protected UIB_UIN_MapQuestRewardItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapQuestRewardItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_itemCell = InitChildNode<UIN_OneItem>(ui.commonItem);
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
		CfgItem withoutError = TableCenter.item.GetWithoutError(itemCid);
		_itemCell.Show(withoutError);
		ui.textNum.text = itemNum.ToString();
	}
}
