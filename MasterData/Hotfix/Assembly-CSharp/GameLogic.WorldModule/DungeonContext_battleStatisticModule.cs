using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.WorldModule;

public class DungeonContext_battleStatisticModule : IDisposable
{
	private DungeonContext _dungeonContext;

	private List<DungeonContext_battleStatisticListener> _listListener = new List<DungeonContext_battleStatisticListener>();

	public DungeonContext_battleStatisticModule(DungeonContext in_lc)
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_BattleStatistic__createStatistic>(callBack_createStatistic);
		_dungeonContext = in_lc;
		int userID = Singleton<PlayerManager>.Get().Master.UserID;
		callBack_createStatistic(EnumBattleStatisticListenerType.Combo, userID);
		callBack_createStatistic(EnumBattleStatisticListenerType.CombatRank, userID);
		callBack_createStatistic(EnumBattleStatisticListenerType.BeHit, userID);
		callBack_createStatistic(EnumBattleStatisticListenerType.DungeonReportInto, -1);
		callBack_createStatistic(EnumBattleStatisticListenerType.KillEnemy, userID);
		callBack_createStatistic(EnumBattleStatisticListenerType.UseOugiSkill, userID);
		callBack_createStatistic(EnumBattleStatisticListenerType.AbyssWave, -1);
		callBack_createStatistic(EnumBattleStatisticListenerType.ElementReaction, userID);
		callBack_createStatistic(EnumBattleStatisticListenerType.MonsterCrate, userID);
		callBack_createStatistic(EnumBattleStatisticListenerType.DodgeSeconds, -1);
		callBack_createStatistic(EnumBattleStatisticListenerType.XRankSeconds, -1);
		callBack_createStatistic(EnumBattleStatisticListenerType.Heal, -1);
		callBack_createStatistic(EnumBattleStatisticListenerType.BeHarm, -1);
		callBack_createStatistic(EnumBattleStatisticListenerType.BreakLioOugi, 0);
		if (_dungeonContext != null && _dungeonContext.DungeonGameData != null && _dungeonContext.DungeonGameData.subType == 17)
		{
			callBack_createStatistic(EnumBattleStatisticListenerType.KillRotateActivityEnemy, 0);
		}
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_BattleStatistic__createStatistic>(callBack_createStatistic);
		for (int i = 0; i < _listListener.Count; i++)
		{
			_listListener.get_Item(i).Dispose();
		}
	}

	public void UpdateMe()
	{
		for (int i = 0; i < _listListener.Count; i++)
		{
			_listListener.get_Item(i).UpdateMe();
		}
	}

	public int GetValue(EnumBattleStatisticListenerType in_type)
	{
		int result = 0;
		for (int i = 0; i < _listListener.Count; i++)
		{
			if (_listListener.get_Item(i).StatisticType == in_type)
			{
				result = _listListener.get_Item(i).GetValue();
				break;
			}
		}
		return result;
	}

	public int GetValue(EnumBattleStatisticListenerType in_type, int in_addParam)
	{
		int result = 0;
		for (int i = 0; i < _listListener.Count; i++)
		{
			if (_listListener.get_Item(i).StatisticType == in_type)
			{
				if (in_type != EnumBattleStatisticListenerType.Combo && in_type != EnumBattleStatisticListenerType.BeHit && in_type != EnumBattleStatisticListenerType.CombatRank)
				{
					result = _listListener.get_Item(i).GetValue();
					break;
				}
				if (in_addParam == _listListener.get_Item(i).BaseData)
				{
					result = _listListener.get_Item(i).GetValue();
					break;
				}
			}
		}
		return result;
	}

	public string GetDungeonReportJsonStr()
	{
		for (int i = 0; i < _listListener.Count; i++)
		{
			if (_listListener.get_Item(i).StatisticType == EnumBattleStatisticListenerType.DungeonReportInto)
			{
				DungeonContext_battleStatisticListener__dungeonReportInfo dungeonContext_battleStatisticListener__dungeonReportInfo = (DungeonContext_battleStatisticListener__dungeonReportInfo)_listListener.get_Item(i);
				if (dungeonContext_battleStatisticListener__dungeonReportInfo != null)
				{
					return dungeonContext_battleStatisticListener__dungeonReportInfo.GetReportJsonStr();
				}
			}
		}
		return string.Empty;
	}

	public DungeonContext_battleStatisticListener GetListener(EnumBattleStatisticListenerType in_type)
	{
		DungeonContext_battleStatisticListener result = null;
		for (int i = 0; i < _listListener.Count; i++)
		{
			if (_listListener.get_Item(i).StatisticType == in_type)
			{
				result = _listListener.get_Item(i);
				break;
			}
		}
		return result;
	}

	public DungeonContext_battleStatisticListener GetListener(EnumBattleStatisticListenerType in_type, int in_addParam)
	{
		DungeonContext_battleStatisticListener result = null;
		for (int i = 0; i < _listListener.Count; i++)
		{
			if (_listListener.get_Item(i).StatisticType == in_type && _listListener.get_Item(i).BaseData == in_addParam)
			{
				result = _listListener.get_Item(i);
				break;
			}
		}
		return result;
	}

	private void callBack_createStatistic(EnumBattleStatisticListenerType in_type, int in_addedParam)
	{
		for (int i = 0; i < _listListener.Count; i++)
		{
			if (_listListener.get_Item(i).StatisticType == in_type && ((in_type != EnumBattleStatisticListenerType.Combo && in_type != EnumBattleStatisticListenerType.BeHit && in_type != EnumBattleStatisticListenerType.Harm) || _listListener.get_Item(i).BaseData == in_addedParam))
			{
				return;
			}
		}
		DungeonContext_battleStatisticListener dungeonContext_battleStatisticListener = null;
		switch (in_type)
		{
		case EnumBattleStatisticListenerType.Parry:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__parry();
			break;
		case EnumBattleStatisticListenerType.TeamDead:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__teamDead();
			break;
		case EnumBattleStatisticListenerType.BeHit:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__beHit();
			break;
		case EnumBattleStatisticListenerType.Combo:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__combo();
			break;
		case EnumBattleStatisticListenerType.DamageInSec:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__damageInSec();
			break;
		case EnumBattleStatisticListenerType.BePunchBack:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__bePunchBack();
			break;
		case EnumBattleStatisticListenerType.UseOugiSkill:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__useOugiSkill();
			break;
		case EnumBattleStatisticListenerType.BeHitByTrap:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__beHitByTrap();
			break;
		case EnumBattleStatisticListenerType.HitWithFly:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__hitWithFly();
			break;
		case EnumBattleStatisticListenerType.KillEnemyInSec:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__killEnemyInSec();
			break;
		case EnumBattleStatisticListenerType.BreakArmor:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__breakArmor();
			break;
		case EnumBattleStatisticListenerType.UseQte:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__useQte();
			break;
		case EnumBattleStatisticListenerType.SafeTime:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__safeTime();
			break;
		case EnumBattleStatisticListenerType.DungeonReportInto:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__dungeonReportInfo();
			break;
		case EnumBattleStatisticListenerType.Harm:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__harm();
			break;
		case EnumBattleStatisticListenerType.CombatRank:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__combatRank();
			break;
		case EnumBattleStatisticListenerType.KillEnemy:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__killEnemy();
			break;
		case EnumBattleStatisticListenerType.AbyssWave:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__abyssWave();
			break;
		case EnumBattleStatisticListenerType.ElementReaction:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__elementReaction();
			break;
		case EnumBattleStatisticListenerType.MonsterCrate:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__monsterCreate();
			break;
		case EnumBattleStatisticListenerType.DodgeSeconds:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__dodgeSeconds();
			break;
		case EnumBattleStatisticListenerType.XRankSeconds:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__xRankSeconds();
			break;
		case EnumBattleStatisticListenerType.Heal:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__heal();
			break;
		case EnumBattleStatisticListenerType.BeHarm:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__beHarm();
			break;
		case EnumBattleStatisticListenerType.BreakLioOugi:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__BreakLioOugi();
			break;
		case EnumBattleStatisticListenerType.KillRotateActivityEnemy:
			dungeonContext_battleStatisticListener = new DungeonContext_battleStatisticListener__killRotateActivityEnemy();
			break;
		}
		if (dungeonContext_battleStatisticListener != null)
		{
			dungeonContext_battleStatisticListener.LC = _dungeonContext;
			dungeonContext_battleStatisticListener.StatisticType = in_type;
			dungeonContext_battleStatisticListener.Init(in_addedParam);
			_listListener.Add(dungeonContext_battleStatisticListener);
		}
	}
}
