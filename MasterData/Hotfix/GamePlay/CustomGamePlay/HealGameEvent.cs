using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CustomGamePlay.MessageService;

namespace CustomGamePlay;

public class HealGameEvent : GameEvent
{
	public uint CasterEntityId;

	public uint TargetEntityId;

	public float HealArmorNum;

	public float HealHealthNum;

	public float RealHealArmorNum;

	public float RealHealHpNum;

	public uint OriginalSenderId;

	public BDSource BDSource;

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.Heal;
	}

	public static void PostProcessHeal(World world, GameStaticsDetailComponent gameStaticsDetailComp, List<IGameEventHandler> healEvents)
	{
		foreach (IGameEventHandler healEvent in healEvents)
		{
			(healEvent as HealGameEvent).ProcessEvent(world, gameStaticsDetailComp);
		}
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		if (RealHealArmorNum != 0f || RealHealHpNum != 0f)
		{
			if (PawnUtil.IsEntityRole(CasterEntityId))
			{
				StatHeal_Role(world, gameStaticsDetailComp);
			}
			else if (PawnUtil.IsEntityMonster(CasterEntityId))
			{
				MonsterStatisDetail monsterStatisDetail = gameStaticsDetailComp.TryGetMonsterStatisDetail(world, CasterEntityId);
				monsterStatisDetail.StatisList[7] += (int)(RealHealArmorNum + RealHealHpNum);
				monsterStatisDetail.StatisList[8]++;
			}
			if (PawnUtil.IsEntityRole(TargetEntityId))
			{
				StatBeHealed_Role(world, gameStaticsDetailComp);
			}
			if (PawnUtil.IsEntityRole(CasterEntityId) && PawnUtil.IsEntityRole(TargetEntityId) && RealHealHpNum > 0f)
			{
				world.GetService<IMessageSystem>("MessageService")?.DoBroadCast(3254u, CasterEntityId, TargetEntityId, RealHealArmorNum, RealHealHpNum);
			}
			if (OriginalSenderId != TargetEntityId && PawnUtil.IsEntityRole(OriginalSenderId) && PawnUtil.IsEntityRole(TargetEntityId))
			{
				HealCounter healCounter = new HealCounter();
				healCounter.CasterEntityId = CasterEntityId;
				healCounter.TargetEntityId = TargetEntityId;
				healCounter.OriginalSenderId = OriginalSenderId;
				healCounter.HealArmorNum = HealArmorNum;
				healCounter.HealHealthNum = HealHealthNum;
				healCounter.RealHealArmorNum = RealHealArmorNum;
				healCounter.RealHealHpNum = RealHealHpNum;
				healCounter.CommandFrame = world.CommandFrame;
				HealCounter counter = healCounter;
				AliveHurtCountInfo aliveHurtCountInfo = gameStaticsDetailComp.TryGetAliveHurtCountInfo(TargetEntityId);
				aliveHurtCountInfo.RecordBeHealData(aliveHurtCountInfo.lifeCount, counter);
			}
		}
	}

	private void StatHeal_Role(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(CasterEntityId);
		roleStatisDetail.StatisList[30] += (int)(RealHealArmorNum + RealHealHpNum);
		roleStatisDetail.StatisList[31]++;
		if (CasterEntityId != TargetEntityId && PawnUtil.IsEntityRole(TargetEntityId) && TeamUtils.IsTeamMate(world.GetEntity(CasterEntityId), world.GetEntity(TargetEntityId)))
		{
			roleStatisDetail.StatisList[65] += (int)(RealHealArmorNum + RealHealHpNum);
		}
		if (CasterEntityId == TargetEntityId)
		{
			roleStatisDetail.StatisList[66] += (int)(RealHealArmorNum + RealHealHpNum);
		}
		if (BDSource.IsAbility())
		{
			roleStatisDetail.StatisList[67] += (int)(RealHealArmorNum + RealHealHpNum);
		}
		if (BDSource.IsFromStore())
		{
			roleStatisDetail.StatisList[68] += (int)(RealHealArmorNum + RealHealHpNum);
		}
	}

	private void StatBeHealed_Role(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(TargetEntityId);
		roleStatisDetail.StatisList[28] += (int)(RealHealArmorNum + RealHealHpNum);
		roleStatisDetail.StatisList[29]++;
		roleStatisDetail.StatisList[51] += (int)RealHealArmorNum;
		if (BDSource.IsFromInteract() && Enumerable.Contains(ConstantDefine.HealPackPassiveGroupIDs, BDSource.BDSourceId))
		{
			roleStatisDetail.StatisList[69] += (int)(RealHealArmorNum + RealHealHpNum);
		}
		if (BDSource.IsAbility())
		{
			roleStatisDetail.StatisList[70] += (int)(RealHealArmorNum + RealHealHpNum);
		}
		if (BDSource.IsFromStore())
		{
			roleStatisDetail.StatisList[71] += (int)(RealHealArmorNum + RealHealHpNum);
		}
		if (BDSource.IsFromInteract() && Enumerable.Contains(ConstantDefine.SafeAreaPassiveGroupIDs, BDSource.BDSourceId))
		{
			roleStatisDetail.StatisList[72] += (int)(RealHealArmorNum + RealHealHpNum);
		}
	}

	public override void Reset()
	{
		CasterEntityId = 0u;
		TargetEntityId = 0u;
		OriginalSenderId = 0u;
		HealArmorNum = 0f;
		HealHealthNum = 0f;
		RealHealArmorNum = 0f;
		RealHealHpNum = 0f;
	}
}
