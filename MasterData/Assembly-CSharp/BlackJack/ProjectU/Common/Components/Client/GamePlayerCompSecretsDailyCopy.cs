using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSecretsDailyCopy : GamePlayerCompSecretsDailyCopyBase, IGamePlayerCompSecretsDailyCopy, IGamePlayerCompSecretsDailyCopyBase, IGamePlayerComp, IGamePlayerSecretsDailyCopyBase, IGamePlayerSecretsDailyCopy, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	public GamePlayerCompSecretsDailyCopy(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public void _0024XAD(SecretsCopyType p1, int p2, int p3 = 0)
	{
		_0024zFc(p1, p2, p3);
	}

	public void _0024yAD(SecretsCopyType p1, int p2, int p3, BattleRecord p4, bool p5, List<int> p6, List<int> p7, List<BagItem> p8, List<BagItem> p9, List<BagItem> p10, out SecretsDailyCopyFinishedInterfaceInfo p11, int p12)
	{
		bool p13 = p3 > 0;
		IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
		BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024QUd();
		BattleType p14 = m_compBattleBase._0024kKd();
		p11 = new SecretsDailyCopyFinishedInterfaceInfo();
		p11.CopyType = p1;
		p11.SectionId = p2;
		p11.IsSweep = false;
		p11.IsWin = p5;
		p11.GainBoxes.AddRange(p7);
		p11.GainAchievements.AddRange(p6);
		p11.ArrestWarrantInfo = new ArrestWarrantInterfaceInfo();
		if (p8 != null)
		{
			p11.CompletedRewards.AddRange(p8);
		}
		if (p9 != null)
		{
			p11.DailyRewards.AddRange(p9);
		}
		if (p10 != null)
		{
			p11.NoviceSpeedRewards.AddRange(p10);
		}
		if (p4 == null || p4.m_battleState <= 4)
		{
			return;
		}
		int num = 0;
		if (p1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(p2);
			if (configDataArrestWarrantLevelInfo != null)
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				foreach (int attackerKillEnemy in battleResultStatInfo.m_attackerKillEnemyList)
				{
					if (dictionary.ContainsKey(attackerKillEnemy))
					{
						dictionary.get_Item(attackerKillEnemy)++;
					}
					else
					{
						dictionary.Add(attackerKillEnemy, 1);
					}
				}
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					int charId = item.Key;
					ConfigDataBanditInfo configDataBanditInfo = configDataArrestWarrantLevelInfo.m_banditInfos.Find((ConfigDataBanditInfo configDataBanditInfo2) => configDataBanditInfo2.CharId == charId);
					if (configDataBanditInfo != null)
					{
						num += configDataBanditInfo.Gold * item.Value;
						p11.ArrestWarrantInfo.KillBanditsList.Add(configDataBanditInfo.ID, item.Value);
					}
				}
			}
		}
		else
		{
			num = _0024fzD(p1, p2).m_addGold;
		}
		p11.Gold = num;
		string key = m_compBasicCtxBase._0024qkD();
		List<int> value = null;
		List<int> p15 = null;
		if ((battleResultStatInfo != null) & p5)
		{
			battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
			p15 = battleResultStatInfo.m_attackerKillEnemyList;
		}
		if (value != null && p12 != 0)
		{
			value.Remove(p12);
		}
		_0024ume(p1, p2, p5, value, p15, p7, p6, p8: false, p9: false, p10: false, p13, battleResultStatInfo.m_battleTurnCount);
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (p8 != null && p8.Count > 0)
		{
			gamePlayerCompBag._0024Rud(p8);
		}
		if (p9 != null && p9.Count > 0)
		{
			gamePlayerCompBag._0024Rud(p9);
		}
		if (p10 != null)
		{
			gamePlayerCompBag._0024Rud(p10);
		}
		if (p5 && battleResultStatInfo != null)
		{
			gamePlayerCompBattle._0024Eld(p14, p4, battleResultStatInfo._0024Sfb());
		}
	}

	public void _0024YAD(SecretsCopyType p1, int p2, bool p3, List<BagItem> p4, List<BagItem> p5, List<BagItem> p6, out SecretsDailyCopyFinishedInterfaceInfo p7)
	{
		p7 = new SecretsDailyCopyFinishedInterfaceInfo();
		p7.CopyType = p1;
		p7.SectionId = p2;
		p7.IsSweep = false;
		p7.IsWin = true;
		if (p4 != null)
		{
			p7.CompletedRewards.AddRange(p4);
		}
		if (p5 != null)
		{
			p7.DailyRewards.AddRange(p5);
		}
		if (p6 != null)
		{
			p7.NoviceSpeedRewards.AddRange(p6);
		}
		_0024ume(p1, p2, p3: true, new List<int>(), null, null, null, p8: true, p3, p10: false, p11: false);
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (p4 != null && p4.Count > 0)
		{
			gamePlayerCompBag._0024Rud(p4);
		}
		if (p5 != null && p5.Count > 0)
		{
			gamePlayerCompBag._0024Rud(p5);
		}
		if (p6 != null)
		{
			gamePlayerCompBag._0024Rud(p6);
		}
	}

	public void _0024zAD(int p1, int p2)
	{
		_0024agc(p1, p2);
	}

	public bool _0024STd(BattleType p1, List<int> p2)
	{
		return false;
	}

	public bool _0024tTd(BattleType p1)
	{
		return SecretsCopyTypeExtensions._0024Tlb(p1) == SecretsCopyType.SecretsCopyType_None;
	}

	public void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4)
	{
		if ((uint)(p1 - 6) <= 1u || p1 == BattleType.BattleType_ExpInstance)
		{
			p3 = true;
			int p5 = m_compBattleBase._0024KKd(0);
			SecretsCopyType p6 = SecretsCopyTypeExtensions._0024ulb(TeamHelper._0024YMb(p1));
			_0024ume(p6, p5, p2, p4, null, null, null, p8: false, p9: false, p10: true, p11: false);
		}
	}

	public bool _0024uTd(BattleType p1, int p2)
	{
		return true;
	}
}
