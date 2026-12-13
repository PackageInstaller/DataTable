using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompOperationalActivity(IGamePlayerCompOwner _1) : GamePlayerCompOperationalActivityBase(_1), IGamePlayerCompOperationalActivity, IGamePlayerCompOperationalActivityBase, IGamePlayerComp, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGamePlayerOperationalActivity
{
	private IGamePlayerCompBasicCtx _0024bcb;

	private IGamePlayerCompResource _0024Bcb;

	private WebInfoShowControl _0024ccb = new WebInfoShowControl();

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024bcb = m_compBasicCtxBase as IGamePlayerCompBasicCtx;
		_0024Bcb = _0024kPB()._0024ikD<IGamePlayerCompResource>("Resource");
		return true;
	}

	public bool _0024iTd(OperationalActivityInfoBase _1, out ILBOperationalActivityBase _1)
	{
		return _0024wbc(_1, out _1);
	}

	public bool _0024ITd(ProOperationalActivityBasInfo _1, out ILBOperationalActivityBase _1)
	{
		_1 = _0024DTD(_1.InstanceId);
		if (_1 == null)
		{
			return false;
		}
		m_dcBase._0024BWe(_1._0024DCe(), new DateTime(_1.OperationShowTime));
		m_dcBase._0024cWe(_1._0024DCe(), new DateTime(_1.OperationStartTime));
		m_dcBase._0024CWe(_1._0024DCe(), new DateTime(_1.OperationEndTime));
		m_dcBase._0024dWe(_1._0024DCe(), new DateTime(_1.GainRewardEndTime));
		m_dcBase._0024XWe(_1.ActivityId, _1.IsGMTLock);
		m_dcBase._0024LWe(_1._0024DCe(), _1.IsOpen);
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (_1._0024ICe(dateTime))
		{
			_0024Sbc(_1._0024DCe());
		}
		return true;
	}

	public void _0024jTd()
	{
		_0024Tbc();
	}

	public void _0024JTd(int _1)
	{
		_0024ubc(_1);
	}

	public void _0024kTd(int _1, int _1)
	{
		ILBTurntableOperationalActivityBase iLBTurntableOperationalActivityBase = _0024Ebc(_1);
		ConfigDataFateTurntableLotteryCostInfo configDataFateTurntableLotteryCostInfo = ConfigDataLoader.Instance.GetConfigDataFateTurntableLotteryCostInfo(iLBTurntableOperationalActivityBase._0024oCe() + 1);
		_0024bcb._0024FDD(configDataFateTurntableLotteryCostInfo.CurrencyType, -configDataFateTurntableLotteryCostInfo.Cost, GameFunctionType.GameFunctionType_OperationalActivity);
		m_dcBase._0024gWe(iLBTurntableOperationalActivityBase._0024DCe(), _1);
		m_dcBase._0024FWe(iLBTurntableOperationalActivityBase._0024DCe());
	}

	public void _0024KTd(ulong _1, RechargeBenefitLinkInfo _1)
	{
		m_dcBase._0024GWe(_1, _1);
	}

	public void _0024lTd(ulong _1)
	{
		m_dcBase._0024hWe(_1);
	}

	public void _0024LTd(WebInfoShowControl _1)
	{
		_0024ccb = _1;
	}

	public WebInfoShowControl _0024mTd()
	{
		return _0024ccb;
	}

	public void _0024MTd(ulong _1)
	{
		m_dcBase._0024HWe(_1);
	}

	public void _0024nTd(ulong _1, int _1)
	{
		BackFlowOperationalActivityInfo info = m_dcBase._0024Zwe(_1) as BackFlowOperationalActivityInfo;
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
			if (activityParam != null && activityParam.P2 > 0 && activityParam.P2 == 1 && _0024Bcb._0024JuD(MonthCardEffectType.MonthCardEffectType_BackFlowSignRewardMultiple) > 0)
			{
				flag = true;
			}
		}
		m_dcBase._0024kWe(_1, _1, flag);
	}

	public void _0024NTd(ulong _1, int _1)
	{
		m_dcBase._0024KWe(_1, _1);
	}

	public void _0024oTd()
	{
		_0024ABc();
	}

	public void _0024OTd(int _1)
	{
		_0024bBc(_1);
	}

	public void _0024pTd(int _1)
	{
		_0024BBc(_1);
	}

	public void _0024PTd(int _1)
	{
		_0024tbc(_1);
	}

	public void _0024qTd(ulong _1, int _1)
	{
		_0024DBc(_1, _1);
	}

	public void _0024QTd(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1)
	{
		int num = 0;
		if (!(_0024DTD(_1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			DebugUtility._0024Pdb("LBAccumulateSelectCardOperationalActivityBase is null.");
			return;
		}
		if (_1 == AccumulateSelectCardReceiveRewardType.MilestoneNodeReward)
		{
			AccumulateSelectCardMilestoneInfo accumulateSelectCardMilestoneInfo = iLBAccumulateSelectCardOperationalActivityBase._0024Rce(_1);
			for (int i = 0; i < accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.Count; i++)
			{
				AccumulateSelectCardReward accumulateSelectCardReward = accumulateSelectCardMilestoneInfo.ConfigData.SelectCardRewards.get_Item(i);
				if (iLBAccumulateSelectCardOperationalActivityBase._0024rce(accumulateSelectCardMilestoneInfo.ConfigData.RelatedPhaseIdGet()).PhaseSelectCardCount >= accumulateSelectCardReward.SelectCount && i > accumulateSelectCardMilestoneInfo.ClaimedTopRewardIndex)
				{
					num = i;
				}
			}
		}
		_0024aBc(_1, _1, _1, num);
	}

	public bool _0024rTd(ulong _1)
	{
		if (!(_0024DTD(_1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			return true;
		}
		return iLBAccumulateSelectCardOperationalActivityBase._0024Pce();
	}

	public int _0024RTd(ulong _1)
	{
		if (!(_0024DTD(_1) is ILBAccumulateSelectCardOperationalActivityBase iLBAccumulateSelectCardOperationalActivityBase))
		{
			return 0;
		}
		return iLBAccumulateSelectCardOperationalActivityBase._0024sce();
	}

	public void _0024sTd(ulong _1)
	{
		_0024Zbc(_1);
	}
}
