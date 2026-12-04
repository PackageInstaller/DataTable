using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_GachaPoolPanelItem : UIBaseNode
{
	protected class UIB_UIN_GachaPoolPanelItem
	{
		public GameObject commonItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value);
			commonItem = value;
		}
	}

	private UIN_OneItem _item { get; set; }

	protected UIB_UIN_GachaPoolPanelItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_GachaPoolPanelItem();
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

	public void Show(int gachaPoolRewardId)
	{
		CfgGachaPoolReward cfgGachaPoolReward = TableCenter.gachaPoolReward.Get(gachaPoolRewardId);
		_item.Show(cfgGachaPoolReward.RefreshReward.get_Item(0), cfgGachaPoolReward.RefreshReward.get_Item(1));
		Show();
	}
}
