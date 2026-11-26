using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Condition;

public class CheckPlayerLevel : WorldCondBase
{
	private int m_PlayerLevel;

	protected override ECondType OnGetCondType()
	{
		return ECondType.CheckPlayerLevel;
	}

	protected override void OnInit(List<int> cond)
	{
		if (cond == null || cond.Count <= 1)
		{
			MJLog.LogError("ConditionManager.CheckPlayerLevel failed, args.count != 2");
			return;
		}
		m_PlayerLevel = cond.SafeGetDataSlient(1, 0);
		if (GetChangeCallback != null)
		{
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerLevelChange);
		}
	}

	private void OnEventPlayerLevelChange(EPlayerEvent id, VarList args = null)
	{
		if (OnCheckCond())
		{
			NotifyConditionChange();
		}
	}

	protected override bool OnCheckCond()
	{
		return AzurWorld.playerMgr.myPlayerData.baseInfoData.level >= m_PlayerLevel;
	}

	protected override void OnClear()
	{
		m_PlayerLevel = 0;
		if (GetChangeCallback != null)
		{
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ERefreshPlayerBaseDataEvent, OnEventPlayerLevelChange);
		}
	}

	protected override string OnShowMsg()
	{
		return TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetData((int)GetCondType()).descShow.value.Replace("{playerlevel}", m_PlayerLevel.ToString());
	}
}
