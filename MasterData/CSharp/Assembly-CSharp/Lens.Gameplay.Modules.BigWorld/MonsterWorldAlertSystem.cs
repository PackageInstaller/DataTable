using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.WorldAbility;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class MonsterWorldAlertSystem : AlertSystem, IDead
{
	private enum ESpecialReactionRemoveReason
	{
		None,
		SystemReset,
		InvalidHeroHandle,
		MissingHeroEntity,
		NotMounted,
		InvalidMonsterHandle,
		MissingMonsterEntity,
		InBattle,
		WaitingAppear,
		CapturedByEEP,
		TooFarFromBorn,
		OutsideRemoveDistance,
		OutsideAddDistance
	}

	private bool m_IsInEnterBattleRange;

	private EAlertType m_nowEnemyState;

	private EAlertType m_antesEnemyState;

	private EVoiceRangeType m_alertVoiceRange;

	private EVoiceRangeType m_nowVoiceRange;

	private int? m_CachedVoiceGroupId;

	private object m_BoxedVoiceGroupId;

	private EntityHandle m_MonsterEntity;

	private bool m_HasFindBattle;

	private bool m_HasSpecialReaction;

	private bool m_IsInSpecialReaction;

	private const float SpecialReactionAddDistance = 10f;

	private const float SpecialReactionAddDistanceSqr = 100f;

	private const float SpecialReactionRemoveDistance = 50f;

	private const float SpecialReactionRemoveDistanceSqr = 2500f;

	private const float SpecialReactionMaxBornDistance = 50f;

	private const float SpecialReactionMaxBornDistanceSqr = 2500f;

	private bool m_hasReactionBehavior;

	private bool m_HasSignalBehavior;

	private bool m_HasWeakReactionBehavior;

	private float m_WeakReactionBehaviorCd;

	private float m_WeakReactionBehaviorRadius = -1f;

	private float m_LastWeakReactionBehaviorTime = -1f;

	private readonly Predicate<FightSetInfo> m_IsAlertDisabledPredicate;

	private readonly IEventDispatcher<EWorldEvent>.Listener m_OnPageOpenOrClose;

	private List<int> alertExpression;

	private EAlertType hadSetExpressionAlertType;

	private bool needAlertChangeExpression => alertExpression != null;

	public MonsterWorldAlertSystem()
	{
		m_IsAlertDisabledPredicate = IsAlertDisabledForAlert;
		m_OnPageOpenOrClose = OnPageOpenOrClose;
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_EntityType = EAlertEntityType.Monster;
		m_MonsterEntity = entity;
		await base.Initialize(entity);
		InitAlertExpression();
		m_IsBlockBattle = WorldAdapter.IsBlockBattleByUI();
		if (m_WorldProperty != null)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPrePageOpen, m_OnPageOpenOrClose);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnInteractPageClose, m_OnPageOpenOrClose);
		}
	}

	protected void OnPageOpenOrClose(EWorldEvent ev, VarList args)
	{
		m_IsBlockBattle = WorldAdapter.IsBlockBattleByUI();
		if (m_IsBlockBattle)
		{
			ResetAlertData();
		}
	}

	public override void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		base.OnTransmit(type, args);
		switch (type)
		{
		case ETransmitType.TriggerSignalBehavior:
			if (args is TriggerSignalBehaviorArgs triggerSignalBehaviorArgs)
			{
				TryTriggerSignalBehavior(triggerSignalBehaviorArgs.sourceId);
			}
			else
			{
				TryTriggerSignalBehavior();
			}
			break;
		case ETransmitType.SetWeakReactionParam:
			if (args is SetWeakReactionParamArgs setWeakReactionParamArgs)
			{
				SetWeakReactionBehaviorParam(setWeakReactionParamArgs.cd, setWeakReactionParamArgs.radius);
			}
			break;
		case ETransmitType.MarkEnterWeakReaction:
			MarkEnterWeakReactionBehavior();
			break;
		}
	}

	protected override void UpdateAlertState()
	{
		UpdateAlertValue();
		UpdateVoiceChecker();
		UpdateEnterBattleRange();
		UpdateFindBattle();
		UpdateSpecialReaction();
		UpdateForWeakReactionBehavior();
	}

	protected override void OnAlertTypeChanged(EAlertType curAlertType)
	{
		m_nowEnemyState = curAlertType;
		m_EntityData.gameplayTagContainer.RemoveTag("LogicState.Alert");
		switch (curAlertType)
		{
		case EAlertType.Weak:
			m_EntityData.alertData.forbidDelLeftTime = m_WorldProperty.GetFloatProperty("alertValueKeepTime");
			m_EntityData.gameplayTagContainer.AddTag("LogicState.Alert.Weak");
			break;
		case EAlertType.Strong:
			m_EntityData.alertData.forbidDelLeftTime = m_WorldProperty.GetFloatProperty("alertValueKeepTime");
			m_EntityData.gameplayTagContainer.AddTag("LogicState.Alert.Strong");
			if (IsEnterBattleAlertStateType())
			{
				(m_MonsterEntity?.GetEntity<MonsterEntity>().data.BelongGroup)?.TryEnterBattleWithAround();
			}
			break;
		}
		m_EntityData.alertData.alertType = curAlertType;
		UpdateAlertExpression(curAlertType);
	}

	public override void OnReset()
	{
		if (m_WorldProperty != null)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPrePageOpen, m_OnPageOpenOrClose);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnInteractPageClose, m_OnPageOpenOrClose);
		}
		m_HasSpecialReaction = false;
		SetSpecialReactionState(isInSpecialReaction: false, ESpecialReactionRemoveReason.SystemReset);
		SetEnterBattleRangeState(isInRange: false);
		m_HasSignalBehavior = false;
		m_HasWeakReactionBehavior = false;
		m_WeakReactionBehaviorCd = 0f;
		m_WeakReactionBehaviorRadius = -1f;
		m_LastWeakReactionBehaviorTime = -1f;
		m_CachedVoiceGroupId = null;
		m_BoxedVoiceGroupId = null;
		base.OnReset();
	}

	void IDead.OnDead()
	{
		ResetVoiceData();
	}

	protected override void InitChecker()
	{
		if (m_MonsterEntity.IsValid() && m_MonsterEntity.GetEntity<MonsterEntity>().data.BelongGroup != null)
		{
			TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(m_MonsterEntity.GetEntity<MonsterEntity>().data.BelongGroup.GroupID);
			if (data != null && data.domainRange > 0)
			{
				CircleRangeChecker circleRangeChecker = ClassManager.Get<CircleRangeChecker>();
				circleRangeChecker.Init(data.domainRange);
				m_Checkers.Add(EAlertCheckerType.EnterBattleRangeChecker, circleRangeChecker);
			}
		}
		if (m_WorldProperty != null)
		{
			SectorRangeChecker sectorRangeChecker = ClassManager.Get<SectorRangeChecker>();
			sectorRangeChecker.Init(m_WorldProperty.GetFloatProperty("weakAlertRadius"), m_WorldProperty.GetFloatProperty("weakAlertAngle"), m_WorldProperty.GetFloatProperty("weakAlertHeight") * 2f);
			m_Checkers.Add(EAlertCheckerType.WeakAlertChecker, sectorRangeChecker);
			SectorRangeChecker sectorRangeChecker2 = ClassManager.Get<SectorRangeChecker>();
			sectorRangeChecker2.Init(m_WorldProperty.GetFloatProperty("strongAlertRadius"), m_WorldProperty.GetFloatProperty("strongAlertAngle"), m_WorldProperty.GetFloatProperty("strongAlertHeight") * 2f);
			m_Checkers.Add(EAlertCheckerType.StrongAlertChecker, sectorRangeChecker2);
			CircleRangeChecker circleRangeChecker2 = ClassManager.Get<CircleRangeChecker>();
			circleRangeChecker2.Init(AliveVoiceManager.GetVoiceEsencialParam(AliveVoiceManager.VoiceType.EVoiceStrongEnemy));
			m_Checkers.Add(EAlertCheckerType.CircleRangeChecker, circleRangeChecker2);
			CircleRangeChecker circleRangeChecker3 = ClassManager.Get<CircleRangeChecker>();
			circleRangeChecker3.Init(m_WorldProperty.GetFloatProperty("escapeRadius"));
			m_Checkers.Add(EAlertCheckerType.FindBattleRangeChecker, circleRangeChecker3);
			if (m_WeakReactionBehaviorRadius >= 0f)
			{
				AddOrReplaceExtraWeakReactionChecker(m_WeakReactionBehaviorRadius);
			}
			m_hasReactionBehavior = m_EntityData.HasWorldAiSubTree(102);
			m_HasSignalBehavior = m_EntityData.HasWorldAiSubTree(104);
			m_HasWeakReactionBehavior = m_EntityData.HasWorldAiSubTree(105);
		}
	}

	protected override void ResetAlertData()
	{
		base.ResetAlertData();
		UpdateAlertExpression(m_EntityData.alertData.alertType);
	}

	private void UpdateAlertValue()
	{
		MonsterEntity entity = m_MonsterEntity.GetEntity<MonsterEntity>();
		if (entity.IsInBattle)
		{
			ResetAlertData();
		}
		else if (entity.data.BelongGroup != null && (entity.data.BelongGroup.CurrentEnemyState == EWorldEnemyState.LosePatience || entity.data.BelongGroup.CurrentEnemyState == EWorldEnemyState.LeavingBattle))
		{
			ResetAlertData();
		}
		else if (!IsEnterBattleAlertStateType() && entity.data.gameplayTagContainer.HasTag("Ecology"))
		{
			ResetAlertData();
		}
		else
		{
			if (m_WorldProperty == null || m_WorldProperty.GetFloatProperty("weakAlertRadius") <= 0f || (!AzurWorld.Instance.IsMulitPlayerOnlineMode && AzurWorld.playerMgr.myPlayerData.IsUnbelievable()))
			{
				return;
			}
			EAlertRefreshType alertRefreshType = EAlertRefreshType.None;
			if (m_EntityData.gameplayTagContainer.HasTag("State.Alert.BackStart"))
			{
				alertRefreshType = EAlertRefreshType.BackStart;
			}
			else
			{
				Vector3 position = entity.transform.position;
				ECampType campType = entity.data.campType;
				if (BattleRelationUtil.HasAroundOpposite(position, m_WorldProperty.GetFloatProperty("strongAlertRadius"), 8f, campType, m_IsAlertDisabledPredicate))
				{
					alertRefreshType = EAlertRefreshType.StrongAlert;
				}
				else if (BattleRelationUtil.HasAroundOpposite(position, m_WorldProperty.GetFloatProperty("weakAlertRadius"), 8f, campType, m_IsAlertDisabledPredicate))
				{
					alertRefreshType = EAlertRefreshType.WeakAlert;
				}
			}
			RefreshAlertType(alertRefreshType, m_PassTime);
		}
	}

	private void UpdateFindBattle()
	{
		if (m_MonsterEntity.GetEntity<MonsterEntity>().GetMonsterScene() == EEntityScene.Battle)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return;
		}
		Vector3 position = controllingEntity.entity.transform.position;
		bool flag = EntityManager.MainPlayer.GetEntity<PlayerEntity>().IsInBattleSwitchState() && IsInRange(EAlertCheckerType.FindBattleRangeChecker, position) && IsBattleEscape();
		if (flag != m_HasFindBattle)
		{
			m_HasFindBattle = flag;
			if (flag)
			{
				TagAbilityManager.AddTagAbilityToEntity(m_MonsterEntity, "monsterEventEscape", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology);
			}
			else
			{
				TagAbilityManager.RemoveTagAbilityFromEntity(m_MonsterEntity, "monsterEventEscape", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology);
			}
		}
	}

	private void UpdateSpecialReaction()
	{
		if (CheckHasSpecialReaction())
		{
			Vector3 reasonOffset;
			if (!TryGetMountedHero(out var heroEntity, out var removeReason))
			{
				SetSpecialReactionState(isInSpecialReaction: false, removeReason);
			}
			else if (!ShouldBeInSpecialReaction(heroEntity, out removeReason, out reasonOffset))
			{
				SetSpecialReactionState(isInSpecialReaction: false, removeReason, reasonOffset);
			}
			else
			{
				SetSpecialReactionState(isInSpecialReaction: true);
			}
		}
	}

	private bool CheckHasSpecialReaction()
	{
		if (m_HasSpecialReaction)
		{
			return true;
		}
		WorldEntity entity = m_MonsterEntity.GetEntity<WorldEntity>();
		if (entity == null)
		{
			return false;
		}
		if (!AzurWorld.GraphOwnerMgr.GetExposedParameterValue<int>(entity.worldData.CurrentFsmRID, "SpecialReactionTree", out var value) || value == 0)
		{
			return false;
		}
		m_HasSpecialReaction = true;
		return true;
	}

	private bool TryGetMountedHero(out HeroEntity heroEntity, out ESpecialReactionRemoveReason removeReason)
	{
		heroEntity = null;
		removeReason = ESpecialReactionRemoveReason.None;
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			removeReason = ESpecialReactionRemoveReason.InvalidHeroHandle;
			return false;
		}
		heroEntity = controllingHeroEntity.GetEntity<HeroEntity>();
		if (heroEntity == null)
		{
			removeReason = ESpecialReactionRemoveReason.MissingHeroEntity;
			return false;
		}
		EntityHandle mountPetEntity = heroEntity.data.mountPetEntity;
		if (mountPetEntity == null || !mountPetEntity.IsValid())
		{
			removeReason = ESpecialReactionRemoveReason.NotMounted;
			return false;
		}
		return true;
	}

	private bool ShouldBeInSpecialReaction(HeroEntity heroEntity, out ESpecialReactionRemoveReason removeReason, out Vector3 reasonOffset)
	{
		removeReason = ESpecialReactionRemoveReason.None;
		reasonOffset = default;
		if (m_MonsterEntity == null || !m_MonsterEntity.IsValid())
		{
			removeReason = ESpecialReactionRemoveReason.InvalidMonsterHandle;
			return false;
		}
		MonsterEntity entity = m_MonsterEntity.GetEntity<MonsterEntity>();
		if (entity == null)
		{
			removeReason = ESpecialReactionRemoveReason.MissingMonsterEntity;
			return false;
		}
		if (entity.GetMonsterScene() == EEntityScene.Battle)
		{
			removeReason = ESpecialReactionRemoveReason.InBattle;
			return false;
		}
		if (entity.IsWaitingAppear())
		{
			removeReason = ESpecialReactionRemoveReason.WaitingAppear;
			return false;
		}
		if (entity.IsCapturedByEEP())
		{
			removeReason = ESpecialReactionRemoveReason.CapturedByEEP;
			return false;
		}
		Vector3 position = entity.transform.position;
		Vector3 bornPos = entity.data.bornPos;
		Vector3 vector = position - bornPos;
		if (vector.sqrMagnitude >= 2500f)
		{
			removeReason = ESpecialReactionRemoveReason.TooFarFromBorn;
			reasonOffset = vector;
			return false;
		}
		Vector3 vector2 = heroEntity.data.transform.position - position;
		if (m_IsInSpecialReaction)
		{
			if (vector2.sqrMagnitude >= 2500f)
			{
				removeReason = ESpecialReactionRemoveReason.OutsideRemoveDistance;
				reasonOffset = vector2;
				return false;
			}
			return true;
		}
		if (vector2.sqrMagnitude >= 100f)
		{
			removeReason = ESpecialReactionRemoveReason.OutsideAddDistance;
			reasonOffset = vector2;
			return false;
		}
		return true;
	}

	private static string FormatSpecialReactionRemoveReason(ESpecialReactionRemoveReason reason, Vector3 offset)
	{
		return reason switch
		{
			ESpecialReactionRemoveReason.SystemReset => "系统重置", 
			ESpecialReactionRemoveReason.InvalidHeroHandle => "主控Hero无效", 
			ESpecialReactionRemoveReason.MissingHeroEntity => "主控Hero实体为空", 
			ESpecialReactionRemoveReason.NotMounted => "主角不处于乘骑状态", 
			ESpecialReactionRemoveReason.InvalidMonsterHandle => "怪物实体无效", 
			ESpecialReactionRemoveReason.MissingMonsterEntity => "怪物实体为空", 
			ESpecialReactionRemoveReason.InBattle => "怪物处于战斗场景", 
			ESpecialReactionRemoveReason.WaitingAppear => "怪物处于等待登场或登场过程中", 
			ESpecialReactionRemoveReason.CapturedByEEP => "怪物被EEP生态事件捕获", 
			ESpecialReactionRemoveReason.TooFarFromBorn => ZString.Format("怪物与出生点大于等于{0}m，distance：{1:F2}", 50f, offset.magnitude), 
			ESpecialReactionRemoveReason.OutsideRemoveDistance => ZString.Format("主角与怪物距离大于等于{0}m，distance：{1:F2}", 50f, offset.magnitude), 
			ESpecialReactionRemoveReason.OutsideAddDistance => ZString.Format("主角与怪物距离大于等于{0}m，distance：{1:F2}", 10f, offset.magnitude), 
			_ => string.Empty, 
		};
	}

	private void SetSpecialReactionState(bool isInSpecialReaction, ESpecialReactionRemoveReason removeReason = ESpecialReactionRemoveReason.None, Vector3 reasonOffset = default(Vector3))
	{
		if (isInSpecialReaction == m_IsInSpecialReaction || m_MonsterEntity == null || !m_MonsterEntity.IsValid())
		{
			return;
		}
		MonsterEntity entity = m_MonsterEntity.GetEntity<MonsterEntity>();
		if (entity == null)
		{
			return;
		}
		if (isInSpecialReaction)
		{
			if (!AzurWorld.kiboFollowManager.TryReserveFollowerSlot(entity.data.entityId))
			{
				return;
			}
			TagAbilityManager.AddTagAbilityToEntity(m_MonsterEntity, "monsterSpecialReaction", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology);
		}
		else
		{
			TagAbilityManager.RemoveTagAbilityFromEntity(m_MonsterEntity, "monsterSpecialReaction", ModuleToEntityTagAbilityChange.ETagAbilityChangeModule.Ecology);
			AzurWorld.kiboFollowManager.RemovePendingFollower(entity.data.entityId);
		}
		m_IsInSpecialReaction = isInSpecialReaction;
	}

	private void UpdateVoiceChecker()
	{
		MonsterData data = m_MonsterEntity.GetEntity<MonsterEntity>().data;
		if (m_nowEnemyState != m_antesEnemyState)
		{
			m_antesEnemyState = m_nowEnemyState;
			if (m_nowEnemyState == EAlertType.Strong)
			{
				EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceFoundbyEnemy);
			}
		}
		if (data == null || (data.monsterType != EMonsterType.BOSS && data.monsterType != EMonsterType.Normal))
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null)
		{
			return;
		}
		Vector3 position = controllingEntity.entity.transform.position;
		if (IsInRange(EAlertCheckerType.CircleRangeChecker, position))
		{
			m_nowVoiceRange = EVoiceRangeType.InRange;
		}
		else
		{
			m_nowVoiceRange = EVoiceRangeType.OutRange;
		}
		if (m_nowVoiceRange != m_alertVoiceRange)
		{
			m_alertVoiceRange = m_nowVoiceRange;
			if (data.monsterType == EMonsterType.BOSS)
			{
				EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceStrongEnemy, VarList.Get() < (m_nowVoiceRange == EVoiceRangeType.InRange) < data.entityId);
			}
			else if (data.monsterType == EMonsterType.Normal)
			{
				EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceNormalEnemy, VarList.Get() < (m_nowVoiceRange == EVoiceRangeType.InRange) < data.entityId < GetBoxedVoiceGroupId(data.BelongGroup?.GroupID));
			}
		}
	}

	private object GetBoxedVoiceGroupId(int? groupId)
	{
		if (m_CachedVoiceGroupId != groupId)
		{
			m_CachedVoiceGroupId = groupId;
			m_BoxedVoiceGroupId = groupId;
		}
		return m_BoxedVoiceGroupId;
	}

	private void ResetVoiceData()
	{
		MonsterData data = m_MonsterEntity.GetEntity<MonsterEntity>().data;
		if (data.monsterType == EMonsterType.BOSS)
		{
			EventAdapter<AliveVoiceManager.VoiceType>.instance.Dispatch(AliveVoiceManager.VoiceType.EVoiceStrongEnemy, VarList.Get() < value: false < data.entityId);
		}
	}

	private bool IsAlertDisabledForAlert(FightSetInfo info)
	{
		if (info.BattleRelationSetType != EBattleRelationSetType.Player)
		{
			return false;
		}
		return (AzurWorld.playerMgr.playerDataCenter.GetPlayerData((uint)info.UUID)?.playerEntity?.GetEntity<PlayerEntity>()?.data.controllingEntity?.GetEntity<AliveEntity>())?.data.aiProperty.isAlertDisabled ?? false;
	}

	private void TryTriggerSignalBehavior(int sourceId = 0)
	{
		if (ChechEnterSignalBehavior())
		{
			MonsterEntity entity = m_MonsterEntity.GetEntity<MonsterEntity>();
			if (entity != null)
			{
				m_EntityData.alertData.alertSourceId = sourceId;
				entity.data.gameplayTagContainer.AddTag("State.Alert.Signal");
			}
		}
	}

	private bool ChechEnterSignalBehavior()
	{
		if (!m_HasSignalBehavior)
		{
			return false;
		}
		MonsterEntity entity = m_MonsterEntity.GetEntity<MonsterEntity>();
		if (entity == null)
		{
			return false;
		}
		if ((m_hasReactionBehavior && entity.data.gameplayTagContainer.HasTag("LogicState.Alert.Strong")) || entity.data.gameplayTagContainer.HasTag("State.Alert.BackStart") || entity.data.gameplayTagContainer.HasTag("State.Alert.Escape") || entity.data.gameplayTagContainer.HasTag("State.Alert.Signal"))
		{
			return false;
		}
		return true;
	}

	private void UpdateForWeakReactionBehavior()
	{
		if (CheckEnterWeakReactionBehavior())
		{
			m_MonsterEntity.GetEntity<MonsterEntity>()?.data.gameplayTagContainer.AddTag("State.Alert.WeakReaction");
		}
	}

	private void SetWeakReactionBehaviorParam(float cd, float radius)
	{
		m_WeakReactionBehaviorCd = cd;
		m_WeakReactionBehaviorRadius = radius;
		if (m_WorldProperty != null)
		{
			AddOrReplaceExtraWeakReactionChecker(radius);
		}
	}

	private void AddOrReplaceExtraWeakReactionChecker(float radius)
	{
		SectorRangeChecker sectorRangeChecker = ClassManager.Get<SectorRangeChecker>();
		sectorRangeChecker.Init(radius, MathF.PI * 2f, m_WorldProperty.GetFloatProperty("weakAlertHeight") * 2f);
		if (m_Checkers.ContainsKey(EAlertCheckerType.ExtraWeakReactionRangeChecker))
		{
			ClassManager.Free(m_Checkers.get_Item(EAlertCheckerType.ExtraWeakReactionRangeChecker));
			m_Checkers.set_Item(EAlertCheckerType.ExtraWeakReactionRangeChecker, (BaseRangeChecker)sectorRangeChecker);
		}
		else
		{
			m_Checkers.Add(EAlertCheckerType.ExtraWeakReactionRangeChecker, sectorRangeChecker);
		}
	}

	private void MarkEnterWeakReactionBehavior()
	{
		m_LastWeakReactionBehaviorTime = TimeManager.globalTime;
	}

	private bool CheckEnterWeakReactionBehavior()
	{
		if (!m_HasWeakReactionBehavior)
		{
			return false;
		}
		if (m_LastWeakReactionBehaviorTime > 0f && TimeManager.globalTime < m_LastWeakReactionBehaviorTime + m_WeakReactionBehaviorCd)
		{
			return false;
		}
		MonsterEntity entity = m_MonsterEntity.GetEntity<MonsterEntity>();
		if (entity == null)
		{
			return false;
		}
		if ((m_hasReactionBehavior && entity.data.gameplayTagContainer.HasTag("LogicState.Alert.Strong")) || entity.data.gameplayTagContainer.HasTag("State.Alert.BackStart") || entity.data.gameplayTagContainer.HasTag("State.Alert.Escape") || entity.data.gameplayTagContainer.HasTag("State.Alert.Signal") || entity.data.gameplayTagContainer.HasTag("State.Alert.WeakReaction"))
		{
			return false;
		}
		Entity entity2 = EntityManager.ControllingEntity?.entity;
		if (entity2 == null)
		{
			return false;
		}
		Vector3 position = entity2.transform.position;
		if (!IsInRange(EAlertCheckerType.WeakAlertChecker, position) && !IsInRange(EAlertCheckerType.ExtraWeakReactionRangeChecker, position))
		{
			return false;
		}
		if (WeakReactionStateMachineCheck(entity))
		{
			return true;
		}
		return false;
	}

	private static bool WeakReactionStateMachineCheck(AliveEntity aliveEntity)
	{
		string currentStateName = aliveEntity.data.animator.GetCurrentStateName(0);
		if (!(currentStateName == "Idle") && !(currentStateName == "Run_World") && !currentStateName.Contains("Walk"))
		{
			switch (currentStateName)
			{
			case "Idle_Air":
			case "Run_Air_World":
			case "Idle_Water":
			case "Run_Water_World":
				break;
			default:
				return false;
			}
		}
		return true;
	}

	private void UpdateEnterBattleRange()
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.IsValid() && !AzurWorld.playerMgr.myPlayerData.IsUnbelievable())
		{
			MonsterEntity entity = m_MonsterEntity.GetEntity<MonsterEntity>();
			EEntityScene monsterScene = entity.GetMonsterScene();
			if (monsterScene == EEntityScene.Battle || monsterScene == EEntityScene.BattlePerform)
			{
				SetEnterBattleRangeState(isInRange: false);
				return;
			}
			if (!entity.data.controlProperty.show)
			{
				SetEnterBattleRangeState(isInRange: false);
				return;
			}
			Vector3 position = controllingEntity.entity.transform.position;
			bool enterBattleRangeState = IsInRange(EAlertCheckerType.EnterBattleRangeChecker, position);
			SetEnterBattleRangeState(enterBattleRangeState);
		}
	}

	public void ResetEnterBattleRangeState()
	{
		SetEnterBattleRangeState(isInRange: false);
	}

	private void SetEnterBattleRangeState(bool isInRange)
	{
		if (isInRange != m_IsInEnterBattleRange)
		{
			m_IsInEnterBattleRange = isInRange;
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.MonsterInEnterBattleRangeChange, VarList.Get() < isInRange < m_MonsterEntity.entity.data.entityId < GetShowRangeEnemyId());
		}
	}

	private int GetShowRangeEnemyId()
	{
		Entity entity = m_MonsterEntity?.entity;
		if (entity == null || !entity.IsValid())
		{
			return 0;
		}
		EnemyGroupUnit enemyGroupUnit = (entity as MonsterEntity)?.data?.BelongUnit?.BelongGroup;
		if (enemyGroupUnit != null)
		{
			TDWorldEnemyGroup data = TDBaseTable<TDWorldEnemyGroupTable, TDWorldEnemyGroup, int>.GetData(enemyGroupUnit.GroupID);
			if (data != null && data.enemyList != null && data.enemyList.Count > 1)
			{
				TDEnemyPack data2 = TDBaseTable<TDEnemyPackTable, TDEnemyPack, int>.GetData(data.enemyList.get_Item(0));
				if (data2 != null)
				{
					return data2.enemyId;
				}
			}
		}
		return entity.data.configId;
	}

	private void InitAlertExpression()
	{
		if (m_MonsterEntity.GetEntity<AliveEntity>()?.data is MonsterData { config: { alertExpression: not null }, config: var config2 } monsterData && config2.alertExpression.Count > 0)
		{
			alertExpression = monsterData.config.alertExpression;
			UpdateAlertExpression(monsterData.alertData.alertType);
		}
	}

	private void UpdateAlertExpression(EAlertType alertType)
	{
		if (!needAlertChangeExpression || hadSetExpressionAlertType == alertType)
		{
			return;
		}
		KiboExpression kiboExpression = (m_MonsterEntity.entity as AliveEntity)?.model.Get<KiboExpression>();
		if (!(kiboExpression == null))
		{
			int count = alertExpression.Count;
			if (alertType <= EAlertType.None)
			{
				kiboExpression.RemoveEyeAndMouthLayer(KiboExpression.EEmoteLayer.Alert);
			}
			else
			{
				int index = alertExpression.get_Item(Mathf.Min((int)(alertType - 1), count - 1));
				kiboExpression.SetEyeAndMouth(index, KiboExpression.EEmoteLayer.Alert);
			}
			hadSetExpressionAlertType = alertType;
		}
	}
}
