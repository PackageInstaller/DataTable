using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CostItem : UIN_OneItem
{
	private int itemCid = -1;

	private int numCost = -1;

	private bool isShowHavingNum = true;

	private UIMsgDispatcher currMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		base.BeforeInit();
	}

	protected override void OnDispose()
	{
		ClearData();
		base.OnDispose();
	}

	protected override void AddMsgListeners()
	{
		currMsgDispatcher.AddListener<ItemData, ItemChangeType>(MsgEventType.OneItemChanged, OnMsgOneItemChanged);
	}

	private void OnMsgOneItemChanged(ItemData itemData, ItemChangeType itemChangeType)
	{
		if (itemData.cid == itemCid)
		{
			ViewNum(numCost);
		}
	}

	public new void Show(int itemCid, int numCost)
	{
		Show(itemCid, numCost, isShowHavingNum: true);
	}

	public void ShowCostAsCount(int itemCid, int numCost)
	{
		Show(itemCid, numCost, isShowHavingNum: false);
	}

	private void Show(int itemCid, int numCost, bool isShowHavingNum)
	{
		CfgItem cfg = TableCenter.item.Get(itemCid);
		if (Show(cfg))
		{
			SetData(itemCid, numCost, isShowHavingNum);
			ViewNum(this.numCost);
		}
	}

	private void SetData(int itemCid, int numCost, bool isShowHavingNum)
	{
		this.itemCid = itemCid;
		this.numCost = numCost;
		this.isShowHavingNum = isShowHavingNum;
	}

	private void ClearData()
	{
		itemCid = -1;
		numCost = -1;
		isShowHavingNum = true;
	}

	private void ViewNum(int numCost)
	{
		if (isShowHavingNum)
		{
			int num = Singleton<ItemModule>.Instance.GetNum(itemCid);
			SetCost(num, numCost, isActive: true);
			SetActiveCount(isActive: false);
		}
		else
		{
			SetCount(numCost, isActive: true);
		}
	}
}
