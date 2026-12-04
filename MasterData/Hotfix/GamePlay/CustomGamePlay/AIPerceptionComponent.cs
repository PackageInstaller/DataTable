using System;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class AIPerceptionComponent : BaseComponent
{
	[HideInInspector]
	public Dictionary<FAISenseSourceId, AIPerceptionInfo> GameObjectPerceptionInfoContainer = new Dictionary<FAISenseSourceId, AIPerceptionInfo>();

	public HashSet<FAISenseSourceId> WaitForgetSourceIds = new HashSet<FAISenseSourceId>();

	[HideInInspector]
	public Action<AIPerceptionComponent, AIPerceptionUpdateInfo> OnSourcePerceptionInfoUpdatedDelegate;

	public VersionList<AISenseConfig> SensesConfig = new VersionList<AISenseConfig>();

	public bool ForgetTargetWhenNoStimulusForTarget;

	public List<AIStimulusToProcess> StimulusToProcess = new List<AIStimulusToProcess>();

	public float ProcessStimuliInterval;

	public GenericTeamId TeamId;

	public bool HaveStimulusToProcess;

	public float LastUpdateTime;

	public Dictionary<PerceptionSourceType, float> MaxExpirationAge { get; set; } = new Dictionary<PerceptionSourceType, float>();

	public void MarkExpired()
	{
		HaveStimulusToProcess = true;
	}

	public override void OnReset()
	{
		HaveStimulusToProcess = false;
		StimulusToProcess.Clear();
		GameObjectPerceptionInfoContainer.Clear();
		WaitForgetSourceIds.Clear();
		MaxExpirationAge.Clear();
		OnSourcePerceptionInfoUpdatedDelegate = null;
		ForgetTargetWhenNoStimulusForTarget = true;
		ProcessStimuliInterval = 0f;
		LastUpdateTime = 0f;
		TeamId = default;
		SensesConfig?.Clear();
	}
}
