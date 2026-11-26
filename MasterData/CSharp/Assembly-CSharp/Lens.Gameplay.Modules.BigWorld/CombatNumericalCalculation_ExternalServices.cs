using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Lens.Framework;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public class CombatNumericalCalculation_ExternalServices : IExternalServices
{
	public static int[] battlePropertyRatioFilters = new int[5] { 1, 3, 5, 201, 229 };

	public long NowMillisecond => (long)TimeUtility.NowMillisecond;

	public bool useDebugCMD => Macro.useDebugCMD;

	public bool IsHeroIgnoreHurt => EntityManager.IsHeroIgnoreHurt;

	public IReadOnlyList<int> battlePropertyRatioFilter => battlePropertyRatioFilters;

	public int RandomRange(IFormulaElement element, int min, int max)
	{
		return BuffService.RandomRange((BaseElement)element, 0, 10000);
	}

	public void InvokeTriggerElementHandle(ICombatNumericalUnit attacker, ICombatNumericalUnit source, ICombatNumericalUnit executor, int eventType, object elementConfig = null)
	{
		EntityHandle cncBindHandle = ((AliveEntity)attacker).CncBindHandle;
		EntityHandle cncBindHandle2 = ((AliveEntity)source).CncBindHandle;
		EntityHandle cncBindHandle3 = ((AliveEntity)executor).CncBindHandle;
		if (elementConfig is DamageElementBase damageElement)
		{
			SkillUtility.InvokeTriggerElement_DamageHandle(cncBindHandle, cncBindHandle2, cncBindHandle3, (EElementTriggerEventType)eventType, damageElement);
		}
		else
		{
			SkillUtility.InvokeTriggerElementHandle(cncBindHandle, cncBindHandle2, cncBindHandle3, (EElementTriggerEventType)eventType);
		}
	}

	public void SyncBreakData(ICombatNumericalUnit executor)
	{
		DamageService.SyncBreakData(((AliveEntity)executor).CncBindHandle);
	}

	public void RecordDamage(ICombatNumericalUnit source, ICombatNumericalUnit executor, float damage)
	{
		RecordManager.RecordDamage(((AliveEntity)source).CncBindHandle, ((AliveEntity)executor).CncBindHandle, damage);
	}

	public void RecordHeal(ICombatNumericalUnit source, ICombatNumericalUnit executor, float heal)
	{
		RecordManager.RecordHeal(((AliveEntity)source).CncBindHandle, ((AliveEntity)executor).CncBindHandle, heal);
	}

	public void DispatchEvent(int eventType, object args)
	{
		if (args is BaseTriggerParams triggerParams)
		{
			SmartTriggerManager.Trigger((ETriggerType)eventType, triggerParams);
		}
	}

	public void CustomMediaPackPlay(ICombatNumericalUnit entity, int battleEvent)
	{
		MediaPackUtility.CustomMediaPackPlay(((AliveEntity)entity).CncBindHandle, (EMediaPackBattleEvent)battleEvent);
	}

	public bool IsInKiBoDuel()
	{
		return KiboDuelAPI.IsInKiBoDuel();
	}

	public void FreePoolObject<T>(T obj) where T : class
	{
		ClassManager.Free(obj as IClass);
	}

	public bool IsDaddy(int entityId)
	{
		return DebugCmdManager.IsDaddy(entityId);
	}

	public ICombatNumericalUnit GetPlayer(int playerId)
	{
		return EntityManager.GetPlayer(playerId)?.GetEntity<AliveEntity>();
	}

	public ICombatNumericalUnit GetEntity(int entityId)
	{
		return EntityManager.GetEntity(entityId)?.GetEntity<AliveEntity>();
	}

	float IExternalServices.GetRogueCurrencyNum()
	{
		return GetRogueCurrencyNum();
	}

	public MyFloat GetRogueCurrencyNum()
	{
		return AzurWorld.rogueMgr?.rogueRuntimeData?.currencyData?.rogueCurrencyNum ?? ((int)MyFloat.Zero);
	}

	public bool IsRogueWorld()
	{
		return AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Rogue;
	}

	public void TransmitAttackHpChange(ICombatNumericalUnit attacker, ICombatNumericalUnit executor, float value)
	{
		AttackHPChangeArgs attackHPChangeArgs = ClassManager.Get<AttackHPChangeArgs>();
		attackHPChangeArgs.attackEntity = ((AliveEntity)attacker).data.entityId;
		attackHPChangeArgs.executorEntity = ((AliveEntity)executor).data.entityId;
		attackHPChangeArgs.value = value;
		((AliveEntity)executor).Transmit(ETransmitType.AttackHPChange, attackHPChangeArgs);
		ClassManager.Free(attackHPChangeArgs);
	}

	public void TransmitMonsterHpChange(ICombatNumericalUnit executor)
	{
		((AliveEntity)executor).Transmit(ETransmitType.MonsterHpChange, null);
	}

	public void LogDebug(string message)
	{
	}

	public void LogInfo(string message)
	{
	}

	public ICustomBattleVerifyInfo CreateVerifyInfo(ulong relatedIndex, int skillVerifyType, long sourceId, ulong opTime)
	{
		return new CustomBattleVerifyInfo
		{
			relatedIndex = relatedIndex,
			skillVerifyType = (SkillVerifyType)skillVerifyType,
			source_id = sourceId,
			opTime = opTime
		};
	}

	public IDPSRecordContext CreateDPSRecordContext()
	{
		return new CombatNumericalCalculation_DpsRecordContext(new DPSRecordManager.DpsRecordContext());
	}

	public IDamageRecord CreateDamageRecord()
	{
		return ClassManager.Get<DamageRecord>();
	}

	public ICombatNumericalUnit GetHeroOfPet(ICombatNumericalUnit data)
	{
		if (data.entityType != 11)
		{
			return null;
		}
		return (data as PetEntity)?.data?.heroEntity.entity as AliveEntity;
	}

	public bool IsBattleSimulator()
	{
		return WeakBreakSystem.UseLocalBreakLogic;
	}

	public bool ignoreLevelPressure()
	{
		if (Macro.IsBattleSimulator || Macro.IsKiboDuelSimulator || Macro.IsKiboRingSimulator)
		{
			return BattleSimulatorManager.instance.ignoreLevelPressure;
		}
		return ignoreiDungeonLevelPressure();
	}

	public bool ignoreiDungeonLevelPressure()
	{
		switch (AzurWorld.proxyCenter.curProxy.proxyType)
		{
		case EWorldType.MultiDungeon:
		{
			TDDungeon data4 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.MultipleDungeonMgr.GetDungeonID());
			if (data4 == null)
			{
				return false;
			}
			return data4.levelSuppressionEnabled != 1;
		}
		case EWorldType.Dungeon:
		{
			TDDungeon data3 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.DungeonMgr.DungeonID);
			if (data3 == null)
			{
				return false;
			}
			return data3.levelSuppressionEnabled != 1;
		}
		case EWorldType.Abyss:
		{
			TDDungeon data2 = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.abyssMgr.dungeonId);
			if (data2 == null)
			{
				return false;
			}
			return data2.levelSuppressionEnabled != 1;
		}
		case EWorldType.Rogue:
		{
			if (!AzurWorld.rogueMgr.isInRogue)
			{
				return false;
			}
			TDDungeon curRoomDungeonConfig = RogueUtil.GetCurRoomDungeonConfig();
			if (curRoomDungeonConfig == null)
			{
				return false;
			}
			return curRoomDungeonConfig.levelSuppressionEnabled != 1;
		}
		case EWorldType.CulTrial:
		{
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.culTrialMgr.dungeonId);
			if (data == null)
			{
				return false;
			}
			return data.levelSuppressionEnabled != 1;
		}
		default:
			return false;
		}
	}
}
