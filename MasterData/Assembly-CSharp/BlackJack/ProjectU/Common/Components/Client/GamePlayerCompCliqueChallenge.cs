using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCliqueChallenge : GamePlayerCompCliqueChallengeBase, IGamePlayerCompCliqueChallenge, IGamePlayerCompCliqueChallengeBase, IGamePlayerComp, IGamePlayerCliqueChallengeBase, IGamePlayerCliqueChallenge
{
	private IGamePlayerCompBag _0024ZCb;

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
		_0024ZCb = _0024fQB()._0024ypD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override void _0024sUd(int _1, int _1, out bool _1, out List<BagItem> _1)
	{
		base._0024sUd(_1, _1, out _1, out _1);
		bool flag = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(_1)?.IsAccumulateTimes ?? false;
		m_cliqueChallenge.AfterSweep(flag);
	}

	public void _0024SUd(int _1, bool _1)
	{
		_0024xPB(_1, _1);
	}

	public void _0024tUd(int _1, bool _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out CliqueChallengeBattleFinishInterfaceInfo _1)
	{
		IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
		BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024OTd();
		BattleType battleType = m_compBattleBase._0024iJd();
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
			string text = m_compBasicCtxBase._0024ojD();
			List<int> value = null;
			if ((battleResultStatInfo != null) & _1)
			{
				battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(text, out value);
			}
			int num = battleResultStatInfo?.m_battleTurnCount ?? 0;
			List<int> list = new List<int>();
			if (battleResultStatInfo != null)
			{
				list.AddRange(battleResultStatInfo._0024LEb(text));
			}
			_0024XPB(_1, _1, _1, _1, num, list);
			if (_1 != null && _1.Count > 0)
			{
				(m_compBagBase as IGamePlayerCompBag)._0024Ptd(_1);
			}
			if (_1 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024Ckd(battleType, _1, battleResultStatInfo._0024MEb());
			}
		}
	}

	public void _0024TUd(CliqueChallengeEventInfo _1)
	{
		_0024yPB(_1);
	}

	public void _0024uUd(List<CliqueChallengeEventInfo> _1)
	{
		_0024YPB(_1);
	}

	public void _0024UUd(List<CliqueChallengeCliqueType> _1, int _1, List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			(m_compBagBase as IGamePlayerCompBag)._0024Ptd(_1);
		}
		_0024EqB(_1, _1);
	}

	public void _0024vUd(List<BagItem> _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			(m_compBagBase as IGamePlayerCompBag)._0024Ptd(_1);
		}
		_0024eqB();
	}

	public CliqueChallengeEventInfo _0024VUd(int _1)
	{
		return m_cliqueChallenge.GetCliqueChallengeEventInfo(_1);
	}

	public CliqueChallenge _0024wUd()
	{
		return m_cliqueChallenge;
	}

	public int _0024WUd()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
	}

	public int _0024xUd()
	{
		if (m_compFuncOpenBase._0024BUD(GameFunctionType.GameFunctionType_FuSangShu))
		{
			return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount) + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes) + _0024ROD();
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount2) + m_compResourceBase._0024bZD(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes) + _0024ROD();
	}

	public CliqueChallengeCollectLimitOpenInfo _0024XUd(CliqueChallengeCliqueType _1)
	{
		return m_dc._0024XVe(_1);
	}

	public void _0024yUd(int _1, List<BagItem> _1)
	{
		_0024ZCb._0024Ptd(_1, GameFunctionType.GameFunctionType_CliqueChallenge);
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024OOD();
		if (configDataCliqueChallengeSMatchInfo != null)
		{
			m_dc._0024VVe(configDataCliqueChallengeSMatchInfo.ActivityId, _1);
		}
	}

	public void _0024YUd(int _1, int _1, List<BagItem> _1)
	{
		_0024ZCb._0024Ptd(_1, GameFunctionType.GameFunctionType_CliqueChallenge);
		ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo = _0024QOD().Find((ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo2) => configDataCliqueChallengeSMatchChallengeInfo2.ID == _1);
		if (configDataCliqueChallengeSMatchChallengeInfo != null)
		{
			m_dc._0024WVe(configDataCliqueChallengeSMatchChallengeInfo.ActivityId, _1, _1);
		}
	}
}
