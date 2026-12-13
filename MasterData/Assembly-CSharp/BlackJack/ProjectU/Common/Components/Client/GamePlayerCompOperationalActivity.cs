using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompOperationalActivity(IGamePlayerCompOwner _1) : GamePlayerCompOperationalActivityBase(_1), IGamePlayerCompOperationalActivity, IGamePlayerCompOperationalActivityBase, IGamePlayerComp, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGamePlayerOperationalActivity
{
	private IGamePlayerCompBasicCtx _0024XDb;

	private IGamePlayerCompResource _0024yDb;

	private WebInfoShowControl _0024YDb = new WebInfoShowControl();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024XDb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		_0024yDb = _0024fQB()._0024ypD<IGamePlayerCompResource>("Resource");
		return true;
	}

	public bool _0024syd(OperationalActivityInfoBase _1, out ILBOperationalActivityBase _1)
	{
		return _0024VDc(_1, out _1);
	}

	public bool _0024Syd(ProOperationalActivityBasInfo _1, out ILBOperationalActivityBase _1)
	{
		_1 = _0024vYD(_1.InstanceId);
		if (_1 == null)
		{
			return false;
		}
		m_dcBase._0024kdE(_1._0024PIe(), new DateTime(_1.OperationShowTime));
		m_dcBase._0024KdE(_1._0024PIe(), new DateTime(_1.OperationStartTime));
		m_dcBase._0024ldE(_1._0024PIe(), new DateTime(_1.OperationEndTime));
		m_dcBase._0024LdE(_1._0024PIe(), new DateTime(_1.GainRewardEndTime));
		m_dcBase._0024gDE(_1.ActivityId, _1.IsGMTLock);
		m_dcBase._0024udE(_1._0024PIe(), _1.IsOpen);
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (_1._0024UIe(dateTime))
		{
			_0024sDc(_1._0024PIe());
		}
		return true;
	}

	public void _0024tyd()
	{
		_0024tDc();
	}

	public void _0024Tyd(int _1)
	{
		_0024TDc(_1);
	}

	public void _0024uyd(int _1, int _1)
	{
		ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase = _0024eDc(_1);
		ConfigDataFateTurntableLotteryCostInfo configDataFateTurntableLotteryCostInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024aje() + 1);
		_0024XDb._0024eID(configDataFateTurntableLotteryCostInfo.CurrencyType, -configDataFateTurntableLotteryCostInfo.Cost, GameFunctionType.GameFunctionType_OperationalActivity);
		m_dcBase._0024OdE(iLBTurntableOperationalActivityBase._0024PIe(), _1);
		m_dcBase._0024odE(iLBTurntableOperationalActivityBase._0024PIe());
	}

	public void _0024Uyd(ulong _1, RechargeBenefitLinkInfo _1)
	{
		m_dcBase._0024pdE(_1, _1);
	}

	public void _0024vyd(ulong _1)
	{
		m_dcBase._0024PdE(_1);
	}

	public void _0024Vyd(WebInfoShowControl _1)
	{
		_0024YDb = _1;
	}

	public WebInfoShowControl _0024wyd()
	{
		return _0024YDb;
	}

	public void _0024Wyd(ulong _1)
	{
		m_dcBase._0024qdE(_1);
	}

	public void _0024xyd(ulong _1, int _1)
	{
		BackFlowOperationalActivityInfo info = m_dcBase._0024idE(_1) as BackFlowOperationalActivityInfo;
		if (info == null || info.BackFlowInfo == null)
		{
			return;
		}
		bool flag = false;
		ConfigDataBackFlowActivity value = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataBackFlowActivity()
			where keyValuePair.Value.BackFlowID == info.ActivityId && keyValuePair.Value.ActivityType == BackFlowType.BackFlowType_Sign
			select keyValuePair).FirstOrDefault().Value;
		if (value != null && info.BackFlowInfo.ExtRewardClaim != null && _1 <= info.BackFlowInfo.ExtRewardClaim.Count && _1 > 0)
		{
			ActivityParam activityParam = value.OperationalActivityParms.get_Item(_1 - 1);
			if (activityParam != null && activityParam.P2 > 0 && activityParam.P2 == 1 && _0024yDb._0024bZD(MonthCardEffectType.MonthCardEffectType_BackFlowSignRewardMultiple) > 0)
			{
				flag = true;
			}
		}
		m_dcBase._0024SdE(_1, _1, flag);
	}

	public void _0024Xyd(ulong _1, int _1)
	{
		m_dcBase._0024tdE(_1, _1);
	}

	public void _0024yyd()
	{
		_0024aec();
	}

	public void _0024Yyd(int _1)
	{
		_0024Aec(_1);
	}

	public void _0024zyd(int _1)
	{
		_0024bec(_1);
	}

	public void _0024Zyd(int _1)
	{
		_0024SDc(_1);
	}

	public void _0024aYd(ulong _1, int _1)
	{
		_0024dec(_1, _1);
	}

	public void _0024AYd(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1)
	{
		int num = 0;
		if (!(_0024vYD(_1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			DebugUtility._0024rdb("LBAccumulateSelectCardOperationalActivityBase is null.");
			return;
		}
		if (_1 == AccumulateSelectCardReceiveRewardType.MilestoneNodeReward)
		{
			AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = iLBAccumulateSelectCardOperationalActivityBase._0024DIe(_1);
			for (int i = 0; i < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.Count; i++)
			{
				AccumulateSelectCardReward accumulateSelectCardReward = accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(i);
				if (iLBAccumulateSelectCardOperationalActivityBase._0024dIe(accumulateSelectCardMilestoneInfo.ConfigData.RelatedPhaseIdGet()).PhaseSelectCardCount >= accumulateSelectCardReward.SelectCount && i > accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex)
				{
					num = i;
				}
			}
		}
		_0024ZDc(_1, _1, _1, num);
	}

	public bool _0024bYd(ulong _1)
	{
		if (!(_0024vYD(_1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			return true;
		}
		return iLBAccumulateSelectCardOperationalActivityBase._0024BIe();
	}

	public int _0024BYd(ulong _1)
	{
		if (!(_0024vYD(_1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			return 0;
		}
		return iLBAccumulateSelectCardOperationalActivityBase._0024eIe();
	}

	public void _0024cYd(ulong _1)
	{
		_0024zDc(_1);
	}
}
