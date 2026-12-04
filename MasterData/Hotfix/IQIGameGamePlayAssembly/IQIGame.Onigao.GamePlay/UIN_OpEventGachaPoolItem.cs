using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OpEventGachaPoolItem : UIBaseNode
{
	protected class UIB_UIN_OpEventGachaPoolItem
	{
		public GameObject commonItem { get; protected set; }

		public GameObject tag_GachaPool { get; protected set; }

		public GameObject tag_Got { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value);
			commonItem = value;
			__binding.TryGetVariableValue<GameObject>("tag_GachaPool", out var value2);
			tag_GachaPool = value2;
			__binding.TryGetVariableValue<GameObject>("tag_Got", out var value3);
			tag_Got = value3;
		}
	}

	private int _gachaPoolRewardId { get; set; }

	private int _operationEventId { get; set; }

	private UIN_OneItem _item { get; set; }

	protected UIB_UIN_OpEventGachaPoolItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_OpEventGachaPoolItem();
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

	public void Show(int gachaPoolRewardId, int operationEventID, bool isSelected)
	{
		_gachaPoolRewardId = gachaPoolRewardId;
		_operationEventId = operationEventID;
		RefreshRewardItem();
		RefreshComplete();
		SetSelected(isSelected);
		Show();
	}

	private void RefreshRewardItem()
	{
		bool flag = Singleton<OpEventGachaPoolModule>.Instance.IsRefresh(_operationEventId);
		CfgGachaPoolReward cfgGachaPoolReward = TableCenter.gachaPoolReward.Get(_gachaPoolRewardId);
		if (flag)
		{
			_item.Show(cfgGachaPoolReward.RefreshReward.get_Item(0), cfgGachaPoolReward.RefreshReward.get_Item(1));
		}
		else
		{
			_item.Show(cfgGachaPoolReward.Reward.get_Item(0), cfgGachaPoolReward.Reward.get_Item(1));
		}
	}

	private void RefreshComplete()
	{
		bool active = Singleton<OpEventGachaPoolModule>.Instance.IsComplete(_operationEventId, _gachaPoolRewardId);
		ui.tag_Got.SetActive(active);
	}

	private void SetSelected(bool isSelected)
	{
		ui.tag_GachaPool.SetActive(isSelected);
	}
}
