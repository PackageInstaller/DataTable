using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCliqueChallenge : GamePlayerCompCliqueChallengeBase, IGamePlayerCompCliqueChallenge, IGamePlayerCompCliqueChallengeBase, IGamePlayerComp, IGamePlayerCliqueChallengeBase, IGamePlayerCliqueChallenge
{
	private IGamePlayerCompBag _0024ebb;

	public GamePlayerCompCliqueChallenge(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024ebb = _0024kPB()._0024ikD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override void _0024oqd(int _1, int _1, out bool _1, out List<BagItem> _1)
	{
		base._0024oqd(_1, _1, out _1, out _1);
		bool flag = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1)?.IsAccumulateTimes ?? false;
		m_cliqueChallenge.AfterSweep(flag);
	}

	public void _0024Oqd(int _1, bool _1)
	{
		_0024cpB(_1, _1);
	}

	public void _0024pqd(int _1, bool _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out CliqueChallengeBattleFinishInterfaceInfo _1)
	{
		IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
		BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024Kpd();
		BattleType battleType = m_compBattleBase._0024gfd();
		_1 = new CliqueChallengeBattleFinishInterfaceInfo();
		_1.LevelId = _1;
		_1.FirstPass = _1;
		_1.IsWin = _1;
		_1.GainAchievements.AddRange(_1);
		if (_1 != null)
		{
			_1.CompletedRewards.AddRange(_1);
		}
		if (_1 != null && _1.m_battleState > 4)
		{
			string text = m_compBasicCtxBase._0024PeD();
			List<int> value = null;
			if ((battleResultStatInfo != null) & _1)
			{
				battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(text, out value);
			}
			int num = battleResultStatInfo?.m_battleTurnCount ?? 0;
			List<int> list = new List<int>();
			if (battleResultStatInfo != null)
			{
				list.AddRange(battleResultStatInfo._0024kEb(text));
			}
			_0024CpB(_1, _1, _1, _1, num, list);
			if (_1 != null && _1.Count > 0)
			{
				(m_compBagBase as IGamePlayerCompBag)._0024LOd(_1);
			}
			if (_1 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024aFd(battleType, _1, battleResultStatInfo._0024lEb());
			}
		}
	}

	public void _0024Pqd(CliqueChallengeEventInfo _1)
	{
		_0024dpB(_1);
	}

	public void _0024qqd(List<CliqueChallengeEventInfo> _1)
	{
		_0024DpB(_1);
	}

	public void _0024Qqd(List<CliqueChallengeCliqueType> _1, int _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			(m_compBagBase as IGamePlayerCompBag)._0024LOd(_1);
		}
		_0024JpB(_1, _1);
	}

	public void _0024rqd(List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			(m_compBagBase as IGamePlayerCompBag)._0024LOd(_1);
		}
		_0024jpB();
	}

	public CliqueChallengeEventInfo _0024Rqd(int _1)
	{
		return m_cliqueChallenge.GetCliqueChallengeEventInfo(_1);
	}

	public CliqueChallenge _0024sqd()
	{
		return m_cliqueChallenge;
	}

	public int _0024Sqd()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
	}

	public int _0024tqd()
	{
		if (m_compFuncOpenBase._0024LpD(GameFunctionType.GameFunctionType_FuSangShu))
		{
			return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount) + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes) + _0024BJD();
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount2) + m_compResourceBase._0024JuD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes) + _0024BJD();
	}

	public CliqueChallengeCollectLimitOpenInfo _0024Tqd(CliqueChallengeCliqueType _1)
	{
		return m_dc._0024DPe(_1);
	}

	public void _0024uqd(int _1, List<BagItem> _1)
	{
		_0024ebb._0024LOd(_1, GameFunctionType.GameFunctionType_CliqueChallenge);
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024YjD();
		if (configDataCliqueChallengeSMatchInfo != null)
		{
			m_dc._0024BPe(configDataCliqueChallengeSMatchInfo.ActivityId, _1);
		}
	}

	public void _0024Uqd(int _1, int _1, List<BagItem> _1)
	{
		_0024ebb._0024LOd(_1, GameFunctionType.GameFunctionType_CliqueChallenge);
		ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo = _0024AJD().Find((ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo2) => configDataCliqueChallengeSMatchChallengeInfo2.ID == _1);
		if (configDataCliqueChallengeSMatchChallengeInfo != null)
		{
			m_dc._0024CPe(configDataCliqueChallengeSMatchChallengeInfo.ActivityId, _1, _1);
		}
	}
}
