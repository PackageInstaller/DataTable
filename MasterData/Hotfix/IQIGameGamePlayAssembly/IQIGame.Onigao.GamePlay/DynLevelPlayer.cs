using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;

namespace IQIGame.Onigao.GamePlay;

public class DynLevelPlayer : IConditionPlayerPropFetcher
{
	private BattleSettlementData _latestBattleSettlementData;

	public bool isPreparEnterBattle;

	private LevelPlayRegionController regionCtrl => Singleton<LevelPlayModule>.Instance.levelPlay.regionCtrl;

	public long id { get; private set; }

	public string name { get; private set; }

	public int level { get; private set; }

	public int avatar { get; private set; }

	public int avatarFrame { get; private set; }

	public BetterList<long, DynLevelHero> formationHeroes { get; protected set; } = new BetterList<long, DynLevelHero>();

	public virtual long leaderHeroId { get; set; }

	public int regionId { get; protected set; }

	public int followerId { get; private set; }

	public bool isQuickBarDisabled { get; private set; }

	public int manualTrackingEntity { get; set; }

	public LevelBuffHolder buffHolder { get; protected set; }

	public BetterList<int, LevelBuffData> buffs => buffHolder.buffs;

	public int FetchConditionProp(ConditionBlackboard blackboard, ConditionCurPlayerPropType type, IReadOnlyList<int> curValueParams)
	{
		DynLevelPlayer dynLevelPlayer = (DynLevelPlayer)blackboard.curPlayer;
		switch (type)
		{
		case ConditionCurPlayerPropType.IsEntityFollowHero:
		{
			int num = curValueParams.get_Item(0);
			if (num <= 0)
			{
				if (dynLevelPlayer.followerId == 0)
				{
					return 0;
				}
				return 1;
			}
			int num2 = dynLevelPlayer.followerId;
			if (num2 != 0 && regionCtrl.entityCtrl.entitys.TryGetValue(num2, out var value))
			{
				if (value.GetDynLevelEntity().mcid != num)
				{
					return 0;
				}
				return 1;
			}
			return 0;
		}
		case ConditionCurPlayerPropType.HaveBuff:
		{
			int buffCid = curValueParams.get_Item(0);
			if (!dynLevelPlayer.buffHolder.ContainsBuff(buffCid))
			{
				return 0;
			}
			return 1;
		}
		default:
			return Singleton<GamePlayerCondFetcher>.Instance.FetchConditionProp(blackboard, type, curValueParams);
		}
	}

	protected DynLevelPlayer()
	{
	}

	protected virtual void CreateHerosByPOD(List<LevelHeroPOD> Heroes, long LeaderHeroId)
	{
		formationHeroes.Clear();
		foreach (LevelHeroPOD Hero in Heroes)
		{
			DynLevelHero value = DynLevelHero.CreateByPOD(Hero);
			formationHeroes.Add(Hero.id, value);
		}
		leaderHeroId = LeaderHeroId;
	}

	public static DynLevelPlayer CreateByPOD(LevelPlayerPOD pod, int regionCid)
	{
		DynLevelPlayer dynLevelPlayer = new DynLevelPlayer();
		dynLevelPlayer.id = pod.id;
		dynLevelPlayer.name = pod.name;
		dynLevelPlayer.level = pod.level;
		dynLevelPlayer.avatar = pod.avatar;
		dynLevelPlayer.avatarFrame = pod.avatarFrame;
		dynLevelPlayer.CreateHerosByPOD(pod.formationHeroes, pod.leaderHeroId);
		dynLevelPlayer.regionId = regionCid;
		dynLevelPlayer.followerId = pod.followerId;
		dynLevelPlayer.isQuickBarDisabled = pod.isQuickBarDisabled;
		dynLevelPlayer.buffHolder = new LevelBuffHolder(LevelBuffHostType.Player, dynLevelPlayer.id);
		dynLevelPlayer.buffHolder.Init(pod.buffs);
		return dynLevelPlayer;
	}

	public static DynLevelPlayer CreateByPOD(LevelOtherPlayerPOD pod, int regionCid)
	{
		DynLevelPlayer dynLevelPlayer = new DynLevelPlayer();
		dynLevelPlayer.id = pod.id;
		dynLevelPlayer.name = pod.name;
		dynLevelPlayer.level = pod.level;
		dynLevelPlayer.avatar = pod.avatar;
		dynLevelPlayer.avatarFrame = pod.avatarFrame;
		dynLevelPlayer.CreateHerosByPOD(pod.formationHeroes, pod.leaderHeroId);
		dynLevelPlayer.regionId = regionCid;
		return dynLevelPlayer;
	}

	public void UpdateLeaderHero(LevelHeroPOD leaderHeroPOD)
	{
		leaderHeroId = leaderHeroPOD.id;
		GetLeaderHero().InitByPOD(leaderHeroPOD);
	}

	public DynLevelHero GetLeaderHero()
	{
		formationHeroes.TryGetValue(leaderHeroId, out var value);
		return value;
	}

	public void ChangeFollower(int id)
	{
		followerId = id;
	}

	public void AddBattleSettlementData(BattleSettlementData data)
	{
		_latestBattleSettlementData = data;
	}

	public void UpdateHeroAttrBattleChange(List<BattleStatisticsUnitPOD> units)
	{
		foreach (BattleStatisticsUnitPOD unit in units)
		{
			foreach (DynLevelHero formationHero in formationHeroes)
			{
				if (formationHero.cid == unit.cid)
				{
					formationHero.RefreshHpSp(unit.hp, unit.sp);
					break;
				}
			}
		}
		MsgDispatcher.Broadcast(MsgEventType.Level_UpdateHeroHpSp);
	}

	public BattleSettlementData ObtainBattleSettlementData()
	{
		BattleSettlementData latestBattleSettlementData = _latestBattleSettlementData;
		_latestBattleSettlementData = null;
		return latestBattleSettlementData;
	}

	public void OnRevive()
	{
		foreach (DynLevelHero formationHero in formationHeroes)
		{
			formationHero.OnRevive();
		}
	}

	public void UpdateFormationHeroes(List<LevelHeroPOD> heroes, long leaderHeroId, bool isFormationChange)
	{
		Dictionary<long, DynLevelHero> dictionary = DictionaryPool<long, DynLevelHero>.Get();
		foreach (DynLevelHero formationHero in formationHeroes)
		{
			dictionary.Add(formationHero.id, formationHero);
		}
		if (isFormationChange)
		{
			formationHeroes.Clear();
			foreach (LevelHeroPOD hero in heroes)
			{
				if (dictionary.TryGetValue(hero.id, out var value))
				{
					value.InitByPOD(hero);
				}
				else
				{
					value = DynLevelHero.CreateByPOD(hero);
				}
				formationHeroes.Add(hero.id, value);
			}
		}
		else
		{
			foreach (LevelHeroPOD hero2 in heroes)
			{
				if (dictionary.TryGetValue(hero2.id, out var value2))
				{
					value2.InitByPOD(hero2);
				}
			}
		}
		DictionaryPool<long, DynLevelHero>.Put(dictionary);
		this.leaderHeroId = leaderHeroId;
	}
}
