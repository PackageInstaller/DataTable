using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CostMoney : UIBaseNode
{
	protected class UIB_UIN_CostMoney
	{
		public ExImage icon { get; protected set; }

		public ExText textValue { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("textValue", out var value2);
			textValue = value2;
		}
	}

	private int itemCid = -1;

	private int numCost = -1;

	private bool isChangeCostColor = true;

	protected UIB_UIN_CostMoney ui { get; set; }

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	private bool isEnough => Singleton<ItemModule>.Instance.GetNum(itemCid) >= numCost;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CostMoney();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		ClearData();
	}

	protected override void OnDispose()
	{
		ClearData();
	}

	protected override void AddMsgListeners()
	{
		currMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnMsgOneItemChanged);
	}

	private void OnMsgOneItemChanged(ItemData itemData, ItemChangeType itemChangeType)
	{
		if (itemData.cid == itemCid)
		{
			ViewNum(numCost, isChangeCostColor);
		}
	}

	public void Show(int itemCid, int numCost = 1, bool isChangeCostColor = true)
	{
		CfgItem cfgItem = TableCenter.item.Get(itemCid);
		if (cfgItem == null)
		{
			Hide();
			return;
		}
		SetData(itemCid, numCost, isChangeCostColor);
		Show();
		ViewNum(numCost, isChangeCostColor);
		SetImageSprite(ui.icon, cfgItem.Icon_fullPath);
	}

	private void SetData(int itemCid, int numCost, bool isChangeCostColor)
	{
		this.itemCid = itemCid;
		this.numCost = numCost;
		this.isChangeCostColor = isChangeCostColor;
	}

	private void ClearData()
	{
		itemCid = -1;
		numCost = -1;
		isChangeCostColor = true;
	}

	private void ViewNum(int numCost, bool isChangeCostColor)
	{
		ui.textValue.text = APICommon.GetAssetBarItemNumText(numCost);
		ui.textValue.color = ((isEnough || !isChangeCostColor) ? Color.white : APICommon.ItemNotEnoughColor);
	}

	private bool IsEnough()
	{
		if (isActive)
		{
			return isEnough;
		}
		return true;
	}

	public bool CheckIsEnough(bool isTip = true)
	{
		bool flag = IsEnough();
		if (isTip && !flag)
		{
			CfgItem cfgItem = TableCenter.item.Get(itemCid);
			NoticeModule.ShowNoticeNoCall(20010, cfgItem.Name);
		}
		return flag;
	}
}
