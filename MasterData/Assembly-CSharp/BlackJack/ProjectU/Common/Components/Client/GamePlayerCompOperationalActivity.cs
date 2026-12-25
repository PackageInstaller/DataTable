using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompOperationalActivity(IGamePlayerCompOwner p1) : GamePlayerCompOperationalActivityBase(p1), IGamePlayerCompOperationalActivity, IGamePlayerCompOperationalActivityBase, IGamePlayerComp, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGamePlayerOperationalActivity
{
	private IGamePlayerCompBasicCtx _0024veb;

	private IGamePlayerCompResource _0024Veb;

	private WebInfoShowControl _0024web = new WebInfoShowControl();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024veb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		_0024Veb = _0024NrB()._0024aQD<IGamePlayerCompResource>("Resource");
		return true;
	}

	public bool _0024uzd(OperationalActivityInfoBase p1, out ILBOperationalActivityBase p2)
	{
		return _0024JEc(p1, out p2);
	}

	public bool _0024Uzd(ProOperationalActivityBasInfo p1, out ILBOperationalActivityBase p2)
	{
		p2 = _0024xZD(p1.InstanceId);
		if (p2 == null)
		{
			return false;
		}
		m_dcBase._0024AEE(p2._0024Eke(), new DateTime(p1.OperationShowTime));
		m_dcBase._0024bEE(p2._0024Eke(), new DateTime(p1.OperationStartTime));
		m_dcBase._0024BEE(p2._0024Eke(), new DateTime(p1.OperationEndTime));
		m_dcBase._0024cEE(p2._0024Eke(), new DateTime(p1.GainRewardEndTime));
		m_dcBase._0024WEE(p1.ActivityId, p1.IsGMTLock);
		m_dcBase._0024KEE(p2._0024Eke(), p1.IsOpen);
		DateTime p3 = m_compBasicCtxBase._0024PUd();
		if (p2._0024Jke(p3))
		{
			_0024gEc(p2._0024Eke());
		}
		return true;
	}

	public void _0024vzd()
	{
		_0024hEc();
	}

	public void _0024Vzd(int p1)
	{
		_0024HEc(p1);
	}

	public void _0024wzd(int p1, int p2)
	{
		ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase = _0024sec(p1);
		ConfigDataFateTurntableLotteryCostInfo configDataFateTurntableLotteryCostInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024pke() + 1);
		_0024veb._0024gJD(configDataFateTurntableLotteryCostInfo.CurrencyType, -configDataFateTurntableLotteryCostInfo.Cost, GameFunctionType.GameFunctionType_OperationalActivity);
		m_dcBase._0024fEE(iLBTurntableOperationalActivityBase._0024Eke(), p2);
		m_dcBase._0024EEE(iLBTurntableOperationalActivityBase._0024Eke());
	}

	public void _0024Wzd(ulong p1, RechargeBenefitLinkInfo p2)
	{
		m_dcBase._0024FEE(p1, p2);
	}

	public void _0024xzd(ulong p1)
	{
		m_dcBase._0024gEE(p1);
	}

	public void _0024Xzd(WebInfoShowControl p1)
	{
		_0024web = p1;
	}

	public WebInfoShowControl _0024yzd()
	{
		return _0024web;
	}

	public void _0024Yzd(ulong p1)
	{
		m_dcBase._0024GEE(p1);
	}

	public void _0024zzd(ulong p1, int p2)
	{
		BackFlowOperationalActivityInfo info = m_dcBase._0024YeE(p1) as BackFlowOperationalActivityInfo;
		if (info == null || info.BackFlowInfo == null)
		{
			return;
		}
		bool p3 = false;
		ConfigDataBackFlowActivity value = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity()
			where keyValuePair.Value.BackFlowID == info.ActivityId && keyValuePair.Value.ActivityType == BackFlowType.BackFlowType_Sign
			select keyValuePair).FirstOrDefault().Value;
		if (value != null && info.BackFlowInfo.ExtRewardClaim != null && p2 <= info.BackFlowInfo.ExtRewardClaim.Count && p2 > 0)
		{
			ActivityParam activityParam = value.OperationalActivityParms.get_Item(p2 - 1);
			if (activityParam != null && activityParam.P2 > 0 && activityParam.P2 == 1 && _0024Veb._0024dAe(MonthCardEffectType.MonthCardEffectType_BackFlowSignRewardMultiple) > 0)
			{
				p3 = true;
			}
		}
		m_dcBase._0024jEE(p1, p2, p3);
	}

	public void _0024Zzd(ulong p1, int p2)
	{
		m_dcBase._0024JEE(p1, p2);
	}

	public void _0024aZd()
	{
		_0024oEc();
	}

	public void _0024AZd(int p1)
	{
		_0024OEc(p1);
	}

	public void _0024bZd(int p1)
	{
		_0024pEc(p1);
	}

	public void _0024BZd(int p1)
	{
		_0024GEc(p1);
	}

	public void _0024cZd(ulong p1, int p2)
	{
		_0024rEc(p1, p2);
	}

	public void _0024CZd(ulong p1, int p2, AccumulateSelectCardReceiveRewardType p3)
	{
		int p4 = 0;
		if (!(_0024xZD(p1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			DebugUtility._0024WDb("LBAccumulateSelectCardOperationalActivityBase is null.");
			return;
		}
		if (p3 == AccumulateSelectCardReceiveRewardType.MilestoneNodeReward)
		{
			AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = iLBAccumulateSelectCardOperationalActivityBase._0024SJe(p2);
			for (int i = 0; i < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.Count; i++)
			{
				AccumulateSelectCardReward accumulateSelectCardReward = accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(i);
				if (iLBAccumulateSelectCardOperationalActivityBase._0024sJe(accumulateSelectCardMilestoneInfo.ConfigData.RelatedPhaseIdGet()).PhaseSelectCardCount >= accumulateSelectCardReward.SelectCount && i > accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex)
				{
					p4 = i;
				}
			}
		}
		_0024NEc(p1, p2, p3, p4);
	}

	public bool _0024dZd(ulong p1)
	{
		if (!(_0024xZD(p1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			return true;
		}
		return iLBAccumulateSelectCardOperationalActivityBase._0024QJe();
	}

	public int _0024DZd(ulong p1)
	{
		if (!(_0024xZD(p1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			return 0;
		}
		return iLBAccumulateSelectCardOperationalActivityBase._0024tJe();
	}

	public void _0024eZd(ulong p1)
	{
		_0024nEc(p1);
	}
}
