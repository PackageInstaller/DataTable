using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompCliqueChallenge : GamePlayerCompCliqueChallengeBase, IGamePlayerCompCliqueChallenge, IGamePlayerCompCliqueChallengeBase, IGamePlayerComp, IGamePlayerCliqueChallengeBase, IGamePlayerCliqueChallenge
{
	private IGamePlayerCompBag _0024xdb;

	public GamePlayerCompCliqueChallenge(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024xdb = _0024NrB()._0024aQD<IGamePlayerCompBag>("Bag");
		return true;
	}

	public override void _0024uVd(int p1, int p2, out bool p3, out List<BagItem> p4)
	{
		base._0024uVd(p1, p2, out p3, out p4);
		bool p5 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeCliqueInfo(p1)?.IsAccumulateTimes ?? false;
		m_cliqueChallenge.AfterSweep(p5);
	}

	public void _0024UVd(int p1, bool p2)
	{
		_0024FQB(p1, p2);
	}

	public void _0024vVd(int p1, bool p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, out CliqueChallengeBattleFinishInterfaceInfo p7)
	{
		IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
		BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024QUd();
		BattleType p8 = m_compBattleBase._0024kKd();
		p7 = new CliqueChallengeBattleFinishInterfaceInfo();
		p7.LevelId = p1;
		p7.FirstPass = p2;
		p7.IsWin = p4;
		p7.GainAchievements.AddRange(p5);
		if (p6 != null)
		{
			p7.CompletedRewards.AddRange(p6);
		}
		if (p3 != null && p3.m_battleState > 4)
		{
			string text = m_compBasicCtxBase._0024qkD();
			List<int> value = null;
			if ((battleResultStatInfo != null) & p4)
			{
				battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(text, out value);
			}
			int p9 = battleResultStatInfo?.m_battleTurnCount ?? 0;
			List<int> list = new List<int>();
			if (battleResultStatInfo != null)
			{
				list.AddRange(battleResultStatInfo._0024Rfb(text));
			}
			_0024gQB(p1, p4, p2, p5, p9, list);
			if (p6 != null && p6.Count > 0)
			{
				(m_compBagBase as IGamePlayerCompBag)._0024Rud(p6);
			}
			if (p4 && battleResultStatInfo != null)
			{
				gamePlayerCompBattle._0024Eld(p8, p3, battleResultStatInfo._0024Sfb());
			}
		}
	}

	public void _0024VVd(CliqueChallengeEventInfo p1)
	{
		_0024GQB(p1);
	}

	public void _0024wVd(List<CliqueChallengeEventInfo> p1)
	{
		_0024hQB(p1);
	}

	public void _0024WVd(List<CliqueChallengeCliqueType> p1, int p2, List<BagItem> p3)
	{
		if (p3 != null && p3.Count > 0)
		{
			(m_compBagBase as IGamePlayerCompBag)._0024Rud(p3);
		}
		_0024nQB(p1, p2);
	}

	public void _0024xVd(List<BagItem> p1)
	{
		if (p1 != null && p1.Count > 0)
		{
			(m_compBagBase as IGamePlayerCompBag)._0024Rud(p1);
		}
		_0024MQB();
	}

	public CliqueChallengeEventInfo _0024XVd(int p1)
	{
		return m_cliqueChallenge.GetCliqueChallengeEventInfo(p1);
	}

	public CliqueChallenge _0024yVd()
	{
		return m_cliqueChallenge;
	}

	public int _0024YVd()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeSweepTimesDailyRecoverCount) + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeSweepDailyRecoverTimes);
	}

	public int _0024zVd()
	{
		if (m_compFuncOpenBase._0024DVD(GameFunctionType.GameFunctionType_FuSangShu))
		{
			return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount) + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes) + _0024TPD();
		}
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CliqueChallengeCollectTimesDailyRecoverCount2) + m_compResourceBase._0024dAe(MonthCardEffectType.MonthCardEffectType_CliqueChallengeCollectDailyRecoverTimes) + _0024TPD();
	}

	public CliqueChallengeCollectLimitOpenInfo _0024ZVd(CliqueChallengeCliqueType p1)
	{
		return m_dc._0024Mxe(p1);
	}

	public void _0024awd(int p1, List<BagItem> p2)
	{
		_0024xdb._0024Rud(p2, GameFunctionType.GameFunctionType_CliqueChallenge);
		ConfigDataCliqueChallengeSMatchInfo configDataCliqueChallengeSMatchInfo = _0024QPD();
		if (configDataCliqueChallengeSMatchInfo != null)
		{
			m_dc._0024Kxe(configDataCliqueChallengeSMatchInfo.ActivityId, p1);
		}
	}

	public void _0024Awd(int p1, int p2, List<BagItem> p3)
	{
		_0024xdb._0024Rud(p3, GameFunctionType.GameFunctionType_CliqueChallenge);
		ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo = _0024SPD().Find((ConfigDataCliqueChallengeSMatchChallengeInfo configDataCliqueChallengeSMatchChallengeInfo2) => configDataCliqueChallengeSMatchChallengeInfo2.ID == p1);
		if (configDataCliqueChallengeSMatchChallengeInfo != null)
		{
			m_dc._0024Lxe(configDataCliqueChallengeSMatchChallengeInfo.ActivityId, p1, p2);
		}
	}
}
