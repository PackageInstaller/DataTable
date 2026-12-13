using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompSecretsDailyCopy : GamePlayerCompSecretsDailyCopyBase, IGamePlayerCompSecretsDailyCopy, IGamePlayerCompSecretsDailyCopyBase, IGamePlayerComp, IGamePlayerSecretsDailyCopyBase, IGamePlayerSecretsDailyCopy, ICustomizedProviderClientForBattle, ICustomizedProviderForBattle
{
	public GamePlayerCompSecretsDailyCopy(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public void _0024Lvd(SecretsCopyType _1, int _1, int _1 = 0)
	{
		_0024LCc(_1, _1, _1);
	}

	public void _0024mvd(SecretsCopyType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1, int _1)
	{
		bool flag = _1 > 0;
		IGamePlayerCompBattle gamePlayerCompBattle = m_compBattleBase as IGamePlayerCompBattle;
		BattleResultStatInfo battleResultStatInfo = gamePlayerCompBattle._0024Kpd();
		BattleType battleType = m_compBattleBase._0024gfd();
		_1 = new SecretsDailyCopyFinishedInterfaceInfo();
		_1.CopyType = _1;
		_1.SectionId = _1;
		_1.IsSweep = false;
		_1.IsWin = _1;
		_1.GainBoxes.AddRange(_1);
		_1.GainAchievements.AddRange(_1);
		_1.ArrestWarrantInfo = new ArrestWarrantInterfaceInfo();
		if (_1 != null)
		{
			_1.CompletedRewards.AddRange(_1);
		}
		if (_1 != null)
		{
			_1.DailyRewards.AddRange(_1);
		}
		if (_1 != null)
		{
			_1.NoviceSpeedRewards.AddRange(_1);
		}
		if (_1 == null || _1.m_battleState <= 4)
		{
			return;
		}
		int num = 0;
		if (_1 == SecretsCopyType.SecretsCopyType_ArrestWarrant)
		{
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(_1);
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
						_1.ArrestWarrantInfo.KillBanditsList.Add(configDataBanditInfo.ID, item.Value);
					}
				}
			}
		}
		else
		{
			num = _0024LSD(_1, _1).m_addGold;
		}
		_1.Gold = num;
		string key = m_compBasicCtxBase._0024PeD();
		List<int> value = null;
		List<int> list = null;
		if ((battleResultStatInfo != null) & _1)
		{
			battleResultStatInfo.m_userId2FormationCharIds.TryGetValue(key, out value);
			list = battleResultStatInfo.m_attackerKillEnemyList;
		}
		if (value != null && _1 != 0)
		{
			value.Remove(_1);
		}
		_0024tEe(_1, _1, _1, value, list, _1, _1, _1: false, _1: false, _1: false, flag, battleResultStatInfo.m_battleTurnCount);
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (_1 != null && _1.Count > 0)
		{
			gamePlayerCompBag._0024LOd(_1);
		}
		if (_1 != null && _1.Count > 0)
		{
			gamePlayerCompBag._0024LOd(_1);
		}
		if (_1 != null)
		{
			gamePlayerCompBag._0024LOd(_1);
		}
		if (_1 && battleResultStatInfo != null)
		{
			gamePlayerCompBattle._0024aFd(battleType, _1, battleResultStatInfo._0024lEb());
		}
	}

	public void _0024Mvd(SecretsCopyType _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1)
	{
		_1 = new SecretsDailyCopyFinishedInterfaceInfo();
		_1.CopyType = _1;
		_1.SectionId = _1;
		_1.IsSweep = false;
		_1.IsWin = true;
		if (_1 != null)
		{
			_1.CompletedRewards.AddRange(_1);
		}
		if (_1 != null)
		{
			_1.DailyRewards.AddRange(_1);
		}
		if (_1 != null)
		{
			_1.NoviceSpeedRewards.AddRange(_1);
		}
		_0024tEe(_1, _1, true, new List<int>(), null, null, null, true, _1, false, false);
		IGamePlayerCompBag gamePlayerCompBag = m_compBagBase as IGamePlayerCompBag;
		if (_1 != null && _1.Count > 0)
		{
			gamePlayerCompBag._0024LOd(_1);
		}
		if (_1 != null && _1.Count > 0)
		{
			gamePlayerCompBag._0024LOd(_1);
		}
		if (_1 != null)
		{
			gamePlayerCompBag._0024LOd(_1);
		}
	}

	public void _0024nvd(int _1, int _1)
	{
		_0024MCc(_1, _1);
	}

	public bool _0024Mod(BattleType _1, List<int> _1)
	{
		return false;
	}

	public bool _0024nod(BattleType _1)
	{
		return SecretsCopyTypeExtensions._0024kKb(_1) == SecretsCopyType.SecretsCopyType_None;
	}

	public void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1)
	{
		if ((uint)(_1 - 6) <= 1u || _1 == BattleType.BattleType_ExpInstance)
		{
			_1 = true;
			int num = m_compBattleBase._0024Gfd(0);
			SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024KKb(TeamHelper._0024pmb(_1));
			_0024tEe(secretsCopyType, num, _1, _1, null, null, null, false, false, true, false);
		}
	}

	public bool _0024ood(BattleType _1, int _1)
	{
		return true;
	}
}
