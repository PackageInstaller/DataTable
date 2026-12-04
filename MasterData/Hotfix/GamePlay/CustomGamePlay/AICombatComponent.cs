using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using cfg.AI;

namespace CustomGamePlay;

[Game]
[Replication(EReplicationComponentType.AutonomousState, EReplicationCondition.AlwaysRep, true)]
public class AICombatComponent : BaseComponent
{
	public delegate void OnCombatStateUpdateDelegate();

	public delegate void OnCombatStateUpdateInfoDelegate(AICombatSate oldState, AICombatSate newState);

	[DontSerialize]
	public FAIGaugeConfig GaugeConfig = new FAIGaugeConfig();

	public bool EnableGauge = true;

	public bool ShouldInvestigationWhenIdle = true;

	[SerializeAsHalf]
	public float ReadyGauge = 10f;

	[SerializeAsHalf]
	public float CombatGauge = 20f;

	[SerializeAsHalf]
	public float MinGauge;

	[SerializeAsHalf]
	public float MaxGauge = 100f;

	[SerializeAsHalf]
	public float IncreaseGaugeRate = 50f;

	[SerializeAsHalf]
	public float FastIncreaseGaugeRate = 50f;

	[SerializeAsHalf]
	public float DecreaseGaugeRate;

	[SerializeAsHalf]
	public float LoseSenseMaintainGaugeDuration = 3f;

	[SerializeAsHalf]
	public float EnterCombatIncreaseGauge = 10f;

	[SerializeAsHalf]
	public float EnterCombatGuardDistance = 65500f;

	[DontSerialize]
	public bool IsListeningSenseInfo;

	[DontSerialize]
	public List<AISenseSourceInfo> SenseSourceList = new List<AISenseSourceInfo>();

	[DontSerialize]
	public List<AISenseSourceInfo> SightSenseSourceList = new List<AISenseSourceInfo>();

	[DontSerialize]
	public OnCombatStateUpdateDelegate? UpdateReady;

	[DontSerialize]
	public OnCombatStateUpdateDelegate? UpdateCombat;

	[DontSerialize]
	public OnCombatStateUpdateInfoDelegate? OnExitCombat;

	[DontSerialize]
	public OnCombatStateUpdateInfoDelegate? OnEnterCombat;

	[DontSerialize]
	public OnCombatStateUpdateInfoDelegate? OnEnterCombatGuard;

	[DontSerialize]
	public OnCombatStateUpdateDelegate? UpdateIdle;

	[DontSerialize]
	public OnCombatStateUpdateDelegate? UpdateCombatGuard;

	[DontSerialize]
	public OnCombatStateUpdateInfoDelegate? OnCombatStateChange;

	[DontSerialize]
	public float RemainingKeepGaugeDuration;

	[DontSerialize]
	public Vector3 CacheWaypointPosition;

	[DontSerialize]
	public AICombatSate DesiredCombatState;

	[DontSerialize]
	public AICombatSate PreCombatState;

	[DontSerialize]
	public AIGaugeState GaugeState;

	[DontSerialize]
	public AIHatredConfig HatredConfig;

	[DontSerialize]
	public int TauntMultiplier;

	[DontSerialize]
	public bool CurrentRoleTargetDirty = true;

	[DontSerialize]
	public ESelectRoleDirtyType SelectRoleDirtyType;

	public override void OnReset()
	{
		SenseSourceList.Clear();
		SightSenseSourceList.Clear();
		UpdateReady = null;
		UpdateCombat = null;
		OnExitCombat = null;
		UpdateIdle = null;
		UpdateCombatGuard = null;
		OnEnterCombatGuard = null;
		OnEnterCombat = null;
		OnCombatStateChange = null;
		RemainingKeepGaugeDuration = 0f;
		PreCombatState = AICombatSate.None;
		GaugeState = AIGaugeState.None;
		DesiredCombatState = AICombatSate.None;
		IsListeningSenseInfo = false;
		SelectRoleDirtyType = ESelectRoleDirtyType.EDefault;
		CurrentRoleTargetDirty = true;
		HatredConfig = null;
		TauntMultiplier = 0;
		GaugeConfig = new FAIGaugeConfig();
		ApplyGaugeConfigToFields();
	}

	public void ApplyGaugeConfigToFields()
	{
		ShouldInvestigationWhenIdle = GaugeConfig.ShouldInvestigationWhenIdle;
		EnterCombatIncreaseGauge = GaugeConfig.EnterCombatIncreaseGauge;
		EnableGauge = GaugeConfig.EnableGauge;
		ReadyGauge = GaugeConfig.ReadyGauge;
		CombatGauge = GaugeConfig.CombatGauge;
		MinGauge = GaugeConfig.MinGauge;
		MaxGauge = GaugeConfig.MaxGauge;
		IncreaseGaugeRate = GaugeConfig.IncreaseGaugeRate;
		FastIncreaseGaugeRate = GaugeConfig.FastIncreaseGaugeRate;
		DecreaseGaugeRate = GaugeConfig.DecreaseGaugeRate;
		LoseSenseMaintainGaugeDuration = GaugeConfig.LoseSenseMaintainGaugeDuration;
		EnterCombatGuardDistance = GaugeConfig.EnterCombatGuardDistance;
	}

	public void UpdateGaugeConfigFromFields()
	{
		GaugeConfig.ShouldInvestigationWhenIdle = ShouldInvestigationWhenIdle;
		GaugeConfig.EnterCombatIncreaseGauge = EnterCombatIncreaseGauge;
		GaugeConfig.EnableGauge = EnableGauge;
		GaugeConfig.ReadyGauge = ReadyGauge;
		GaugeConfig.CombatGauge = CombatGauge;
		GaugeConfig.MinGauge = MinGauge;
		GaugeConfig.MaxGauge = MaxGauge;
		GaugeConfig.IncreaseGaugeRate = IncreaseGaugeRate;
		GaugeConfig.FastIncreaseGaugeRate = FastIncreaseGaugeRate;
		GaugeConfig.DecreaseGaugeRate = DecreaseGaugeRate;
		GaugeConfig.LoseSenseMaintainGaugeDuration = LoseSenseMaintainGaugeDuration;
		GaugeConfig.EnterCombatGuardDistance = EnterCombatGuardDistance;
	}
}
