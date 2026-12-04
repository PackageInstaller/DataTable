#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay.MessageService;
using Entitas;

namespace CustomGamePlay;

public class GameDamageEvent : GameEvent
{
	public float Damage;

	public float DamageHealth;

	public float DamageArmor;

	public EDamageWay DamageWay;

	public uint AttackerMonsterRoleID;

	public uint CasualtyMonsterRoleID;

	public EDamageEntityType CasualtyEntityType;

	public EDamageEntityType AttackerEntityType;

	public int DamageWayConfigId;

	public float Distance;

	public bool kill;

	public int FireIndex;

	public int FireTokenIndex;

	public bool IsWeakDamage;

	public BDSource BDSource;

	public Dictionary<uint, float> BDRaiseValue;

	private static Dictionary<uint, HashSet<int>> hitStatisDic = new Dictionary<uint, HashSet<int>>();

	private static Dictionary<uint, HashSet<int>> hitStatisDicNOBD = new Dictionary<uint, HashSet<int>>();

	private static Dictionary<uint, HashSet<int>> hitStatisDicIsWeak = new Dictionary<uint, HashSet<int>>();

	private int _bulletId = -1;

	public uint AttackerEntityID { get; set; }

	public uint CasualtyEntityID { get; set; }

	public uint HatredEntityID { get; set; }

	public int BulletId
	{
		set
		{
			_bulletId = value;
		}
	}

	public bool IsBulletIdValid()
	{
		return _bulletId != -1;
	}

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Damage;
	}

	public override void Reset()
	{
		CasualtyMonsterRoleID = 0u;
		AttackerMonsterRoleID = 0u;
		CasualtyEntityType = EDamageEntityType.None;
		AttackerEntityType = EDamageEntityType.None;
		AttackerEntityID = 0u;
		CasualtyEntityID = 0u;
		Damage = 0f;
		DamageWay = EDamageWay.None;
		FireIndex = 0;
		kill = false;
		IsWeakDamage = false;
		BDSource = default;
		_bulletId = -1;
		if (BDRaiseValue != null)
		{
			CollectionPool<Dictionary<uint, float>, KeyValuePair<uint, float>>.Release(BDRaiseValue);
			BDRaiseValue = null;
		}
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		DoDamageEvent(world, gameStaticsDetailComp, CasualtyEntityID, AttackerEntityID, Distance, Damage, DamageWay, DamageWayConfigId, kill, IsWeakDamage, EDamageEntityType.None, EDamageEntityType.None, BDSource);
	}

	public static void PostProcessDamage(World world, GameStaticsDetailComponent gameStaticsDetailComp, List<IGameEventHandler> damageEvents)
	{
		hitStatisDic.Clear();
		hitStatisDicNOBD.Clear();
		hitStatisDicIsWeak.Clear();
		for (int i = 0; i < damageEvents.Count; i++)
		{
			GameDamageEvent gameDamageEvent = damageEvents[i] as GameDamageEvent;
			gameDamageEvent.DoDamageEvent(world, gameStaticsDetailComp, gameDamageEvent.CasualtyEntityID, gameDamageEvent.AttackerEntityID, gameDamageEvent.Distance, gameDamageEvent.Damage, gameDamageEvent.DamageWay, gameDamageEvent.DamageWayConfigId, gameDamageEvent.kill, gameDamageEvent.IsWeakDamage, EDamageEntityType.None, EDamageEntityType.None, gameDamageEvent.BDSource);
			ProcessMonsterDamageInfo(world, gameStaticsDetailComp, gameDamageEvent);
			if (((EntityIdentity)gameDamageEvent.AttackerEntityID).EntityType != 12)
			{
				continue;
			}
			if (!hitStatisDic.TryGetValue(gameDamageEvent.AttackerEntityID, out HashSet<int> value))
			{
				value = new HashSet<int>();
				hitStatisDic.Add(gameDamageEvent.AttackerEntityID, value);
			}
			value.Add(gameDamageEvent.FireIndex);
			if (gameDamageEvent.DamageWay != EDamageWay.EntityBullet)
			{
				if (!hitStatisDicNOBD.TryGetValue(gameDamageEvent.AttackerEntityID, out HashSet<int> value2))
				{
					value2 = new HashSet<int>();
					hitStatisDicNOBD.Add(gameDamageEvent.AttackerEntityID, value2);
				}
				value2.Add(gameDamageEvent.FireIndex);
			}
			if (gameDamageEvent.IsWeakDamage)
			{
				if (!hitStatisDicIsWeak.TryGetValue(gameDamageEvent.AttackerEntityID, out HashSet<int> value3))
				{
					value3 = new HashSet<int>();
					hitStatisDicIsWeak.Add(gameDamageEvent.AttackerEntityID, value3);
				}
				value3.Add(gameDamageEvent.FireIndex);
			}
			switch (gameDamageEvent.DamageWay)
			{
			case EDamageWay.EntityBullet:
			{
				if (gameDamageEvent.DamageWayConfigId == 0)
				{
					Log.Error($"[BD][Statis] 伤害来源配置缺失， damageWay={gameDamageEvent.DamageWay}");
					break;
				}
				if (gameStaticsDetailComp.BulletStatisDetails.TryGetValue(gameDamageEvent._bulletId, out BulletStatisDetail value6))
				{
					value6.TotalDamageNum += gameDamageEvent.Damage;
					break;
				}
				BulletStatisDetail bulletStatisDetail = new BulletStatisDetail();
				bulletStatisDetail.BulletConfigId = gameDamageEvent._bulletId;
				bulletStatisDetail.TotalDamageNum = gameDamageEvent.Damage;
				gameStaticsDetailComp.BulletStatisDetails.Add(bulletStatisDetail.BulletConfigId, bulletStatisDetail);
				break;
			}
			case EDamageWay.EntityAoe:
			{
				if (gameDamageEvent.DamageWayConfigId == 0)
				{
					Log.Error($"[BD][Statis] 伤害来源配置缺失， damageWay={gameDamageEvent.DamageWay}");
					break;
				}
				if (gameStaticsDetailComp.AoeStatisDetails.TryGetValue(gameDamageEvent.DamageWayConfigId, out AoeStatisDetail value5))
				{
					value5.TotalDamageNum += gameDamageEvent.Damage;
					break;
				}
				AoeStatisDetail aoeStatisDetail = new AoeStatisDetail();
				aoeStatisDetail.AoeConfigId = gameDamageEvent.DamageWayConfigId;
				aoeStatisDetail.TotalDamageNum = gameDamageEvent.Damage;
				gameStaticsDetailComp.AoeStatisDetails.Add(gameDamageEvent.DamageWayConfigId, aoeStatisDetail);
				break;
			}
			case EDamageWay.PassiveSkill:
			{
				if (gameDamageEvent.DamageWayConfigId == 0)
				{
					Log.Error($"[BD][Statis] 伤害来源配置缺失， damageWay={gameDamageEvent.DamageWay}");
					break;
				}
				if (gameStaticsDetailComp.BDStatisDetails.TryGetValue(gameDamageEvent.DamageWayConfigId, out BDStatisDetail value4))
				{
					value4.TotalDamageNum += gameDamageEvent.Damage;
					break;
				}
				BDStatisDetail bDStatisDetail = new BDStatisDetail();
				bDStatisDetail.PassiveSkillConfigId = gameDamageEvent.DamageWayConfigId;
				bDStatisDetail.TotalDamageNum = gameDamageEvent.Damage;
				gameStaticsDetailComp.BDStatisDetails.Add(gameDamageEvent.DamageWayConfigId, bDStatisDetail);
				break;
			}
			}
		}
		if (damageEvents.Count > 0)
		{
			world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3253u, damageEvents);
		}
		foreach (KeyValuePair<uint, HashSet<int>> item in hitStatisDic)
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(item.Key);
			roleStatisDetail.StatisList[46] += item.Value.Count;
			roleStatisDetail.StatisList[49] = roleStatisDetail.StatisList[46] - roleStatisDetail.StatisList[47];
		}
		foreach (KeyValuePair<uint, HashSet<int>> item2 in hitStatisDicNOBD)
		{
			RoleStatisDetail roleStatisDetail2 = gameStaticsDetailComp.TryGetRoleStatisDetail(item2.Key);
			roleStatisDetail2.StatisList[47] += item2.Value.Count;
			roleStatisDetail2.StatisList[49] = roleStatisDetail2.StatisList[46] - roleStatisDetail2.StatisList[47];
		}
		foreach (KeyValuePair<uint, HashSet<int>> item3 in hitStatisDicIsWeak)
		{
			gameStaticsDetailComp.TryGetRoleStatisDetail(item3.Key).StatisList[48] += item3.Value.Count;
		}
		PostProcessRoleBulletDamage(world, gameStaticsDetailComp, damageEvents);
	}

	public static EntityTargetType GetEntityTargetType(World world, EntityIdentity entityIdentity)
	{
		if (entityIdentity.EntityType == 12)
		{
			return EntityTargetType.Role;
		}
		if (entityIdentity.EntityType == 5)
		{
			Entity entity = world.GetEntity(entityIdentity);
			if (entity != null && entity.HasTag(1018))
			{
				return EntityTargetType.Turret;
			}
			return EntityTargetType.Monster;
		}
		return EntityTargetType.Other;
	}

	public static void PostProcessRoleBulletDamage(World world, GameStaticsDetailComponent gameStaticsDetailComp, List<IGameEventHandler> damageEvents)
	{
		for (int i = 0; i < damageEvents.Count; i++)
		{
			GameDamageEvent gameDamageEvent = damageEvents[i] as GameDamageEvent;
			EntityIdentity entityIdentity = gameDamageEvent.AttackerEntityID;
			EntityIdentity entityIdentity2 = gameDamageEvent.CasualtyEntityID;
			if (entityIdentity.EntityType != 12 || !gameDamageEvent.IsBulletIdValid())
			{
				continue;
			}
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(entityIdentity);
			int bulletId = gameDamageEvent._bulletId;
			if (!roleStatisDetail.RoleBulletDataCollection.ContainsKey(bulletId))
			{
				roleStatisDetail.RoleBulletDataCollection.Add(bulletId, new BulletData());
			}
			BulletData bulletData = roleStatisDetail.RoleBulletDataCollection[bulletId];
			bulletData.DamageTargetTotalData.TotalHitTimes++;
			bulletData.DamageTargetTotalData.TotalWeaknessHitTimes += (gameDamageEvent.IsWeakDamage ? 1 : 0);
			bulletData.DamageTargetTotalData.TotalDamage += gameDamageEvent.Damage;
			bulletData.DamageTargetTotalData.TotalDistance += gameDamageEvent.Distance;
			bulletData.DamageTargetTotalData.TotalTimes++;
			EntityTargetType entityTargetType = GetEntityTargetType(world, entityIdentity2);
			if (entityTargetType < EntityTargetType.Other)
			{
				if (!bulletData.DamageTargetTypeDataDic.ContainsKey(entityTargetType))
				{
					bulletData.DamageTargetTypeDataDic.Add(entityTargetType, new BulletDamageTargetData());
				}
				BulletDamageTargetData bulletDamageTargetData = bulletData.DamageTargetTypeDataDic[entityTargetType];
				bulletDamageTargetData.TotalHitTimes++;
				bulletDamageTargetData.TotalWeaknessHitTimes += (gameDamageEvent.IsWeakDamage ? 1 : 0);
				bulletDamageTargetData.TotalDamage += gameDamageEvent.Damage;
				bulletDamageTargetData.TotalDistance += gameDamageEvent.Distance;
				bulletDamageTargetData.TotalTimes++;
			}
		}
	}

	private static void ProcessMonsterDamageInfo(World world, GameStaticsDetailComponent gameStaticsDetailComp, GameDamageEvent damageEvent)
	{
		if (((EntityIdentity)damageEvent.CasualtyEntityID).EntityType == 5)
		{
			MonsterStatisDetail monsterStatisDetail = gameStaticsDetailComp.TryGetMonsterStatisDetail(world, damageEvent.CasualtyEntityID);
			if (monsterStatisDetail != null)
			{
				monsterStatisDetail.StatisList[5]++;
				monsterStatisDetail.StatisList[4] += (int)damageEvent.Damage;
			}
		}
		if (((EntityIdentity)damageEvent.AttackerEntityID).EntityType == 5)
		{
			MonsterStatisDetail monsterStatisDetail2 = gameStaticsDetailComp.TryGetMonsterStatisDetail(world, damageEvent.AttackerEntityID);
			if (monsterStatisDetail2 != null)
			{
				monsterStatisDetail2.StatisList[1] += (int)damageEvent.Damage;
			}
		}
	}

	private void DoDamageEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp, uint casualtyEntityID, uint attackerEntityID, float distance, float damage, EDamageWay damageWay, int damageWayConfigId, bool isKill = false, bool IsWeakDamage = false, EDamageEntityType CasualtyEntityType = EDamageEntityType.None, EDamageEntityType AttackerEntityType = EDamageEntityType.None, BDSource BDSource = default(BDSource))
	{
		if (casualtyEntityID != 0)
		{
			if (((EntityIdentity)AttackerEntityID).EntityType == 12)
			{
				RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(AttackerEntityID);
				roleStatisDetail.StatisList[16]++;
				roleStatisDetail.StatisList[35] += (int)distance;
			}
			Entity entity = world.GetEntity(attackerEntityID);
			Entity entity2 = world.GetEntity(casualtyEntityID);
			uint attackRoleMonsterID = 0u;
			uint casualtyRoleMonsterID = 0u;
			EDamageEntityType eDamageEntityType = EDamageEntityType.None;
			EDamageEntityType eDamageEntityType2 = EDamageEntityType.None;
			if (entity != null)
			{
				attackRoleMonsterID = GamePlayStaticUtils.GetEntityRoleMonsterID(entity);
			}
			if (entity2 != null)
			{
				casualtyRoleMonsterID = GamePlayStaticUtils.GetEntityRoleMonsterID(entity2);
			}
			if (entity != null)
			{
				eDamageEntityType = GamePlayStaticUtils.GetEntityType(entity);
			}
			if (entity2 != null)
			{
				eDamageEntityType2 = GamePlayStaticUtils.GetEntityType(entity2);
			}
			AliveCounter aliveCounter = new AliveCounter();
			aliveCounter.AttackRoleMonsterID = attackRoleMonsterID;
			aliveCounter.CasualtyRoleMonsterID = casualtyRoleMonsterID;
			aliveCounter.AttackEntityID = attackerEntityID;
			aliveCounter.CasualtyEntityID = casualtyEntityID;
			aliveCounter.DamageEntityType = eDamageEntityType2;
			aliveCounter.AttackEntityType = eDamageEntityType;
			aliveCounter.CommandFrame = world.CommandFrame;
			aliveCounter.Counter = damage;
			aliveCounter.DamageWay = damageWay;
			aliveCounter.BDSource = BDSource;
			aliveCounter.HatredEntityID = HatredEntityID;
			aliveCounter.DamageHealth = DamageHealth;
			aliveCounter.DamageArmor = DamageArmor;
			AliveCounter aliveCounter2 = aliveCounter;
			if (isKill)
			{
				aliveCounter2.Param = 1L;
			}
			uint playerEntityIdByRoleId = GamePlayStaticUtils.GetPlayerEntityIdByRoleId(world, attackerEntityID);
			PlayerStatisDetail playerStatisDetail = gameStaticsDetailComp.TryGetPlayerStatisDetail(playerEntityIdByRoleId);
			playerStatisDetail?.AddBDKillTotalDamage(world, damage, this.BDSource, BDRaiseValue, playerEntityIdByRoleId, this);
			if (BDSource.SourceType == EBDSourceType.Ability)
			{
				playerStatisDetail?.AddAbilityDamage(world, aliveCounter2);
			}
			else if (BDSource.SourceType == EBDSourceType.PassiveGroup)
			{
				playerStatisDetail?.AddBDDamage(world, aliveCounter2);
			}
			AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(casualtyEntityID);
			aliveHurtCountInfo.RecordFirstDamageTime(world);
			if (eDamageEntityType == EDamageEntityType.Role && eDamageEntityType2 == EDamageEntityType.Role && damageWay == EDamageWay.RayBullet && entity != null && !entity.HasTag(61))
			{
				entity2.GetComponent<RoleAvatarStateComponent, Game>().LastestRayDamageByRoleFrame = world.CommandFrame;
			}
			aliveHurtCountInfo.RecordDamageData(aliveHurtCountInfo.lifeCount, aliveCounter2);
			AliveHurtCountInfo aliveHurtCountInfo2 = gameStaticsDetailComp.TryGetAliveHurtCountInfo(attackerEntityID);
			aliveHurtCountInfo2.RecordTotalDamageData(aliveHurtCountInfo2.lifeCount, aliveCounter2);
			aliveHurtCountInfo2.RecordWeaponDamageData(aliveHurtCountInfo2.lifeCount, aliveCounter2);
			aliveHurtCountInfo2.RecordActiveSkillDamageData(aliveHurtCountInfo2.lifeCount, aliveCounter2);
			aliveHurtCountInfo2.RecordPassiveSkillDamageData(aliveHurtCountInfo2.lifeCount, aliveCounter2);
			aliveHurtCountInfo2.RecordAttackData(aliveHurtCountInfo2.lifeCount, aliveCounter2);
		}
	}
}
