using System.Collections.Generic;
using cfg.common;

namespace CSnap.Client;

public struct ActRankData
{
	public int actId;

	public ActivityRankControl actRankCtrCfg;

	public ActRankRewardData actRankRewardData;

	public RankRule rankRuleCfg;

	public ActRankData(int actId)
	{
		this.actId = actId;
		actRankCtrCfg = null;
		actRankRewardData = default;
		actRankRewardData.Init();
		rankRuleCfg = null;
		List<ActivityRankControl> dataList = PbConfigManager.GetTables().TbActivityRankControl.DataList;
		actRankCtrCfg = dataList.Find((ActivityRankControl cfg) => cfg.ActivityId == actId);
		if (actRankCtrCfg != null)
		{
			actRankRewardData.CreateRankRewardData(actRankCtrCfg.Id);
			rankRuleCfg = PbConfigManager.GetTables().TbRankRule.Get(actRankCtrCfg.RankId);
		}
	}

	public void Dispose()
	{
		actRankRewardData.Dispose();
	}
}
