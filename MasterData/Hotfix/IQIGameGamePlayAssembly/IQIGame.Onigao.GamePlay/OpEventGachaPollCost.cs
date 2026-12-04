using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public struct OpEventGachaPollCost
{
	public int ItemId { get; set; }

	public int num { get; set; }

	public OpEventGachaPollCost(int itemId, int cont)
	{
		ItemId = itemId;
		num = cont;
	}

	public bool CheckIsEnough()
	{
		if (ItemId <= 0)
		{
			return true;
		}
		if (Singleton<ItemModule>.Instance.GetNum(ItemId) < num)
		{
			CfgItem cfgItem = TableCenter.item.Get(ItemId);
			NoticeModule.ShowNoticeNoCall(20010, cfgItem.Name);
			return false;
		}
		return true;
	}
}
