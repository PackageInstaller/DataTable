using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld.AnimatorStateTimeLine;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AnimatorTimelineSystem : ISystem, IClass, IUpdate, ITransmit
{
	private enum EBlendWeightState
	{
		None,
		Normal
	}

	private EntityHandle m_entity;

	private AliveData m_data;

	public Dictionary<string, Dictionary<int, AnimatorTimelineRunner>> timelineRunners = new Dictionary<string, Dictionary<int, AnimatorTimelineRunner>>();

	public List<(string, StateNotifyType)> stateNotifyTuples = new List<(string, StateNotifyType)>();

	public AnimatorTimelineRunner currentTimelineRunner;

	public AnimatorTimelineRunner previousTimelineRunner;

	private Dictionary<string, int> m_stateToTimelinePathHashDict = new Dictionary<string, int>();

	private Dictionary<int, string> m_timelinePathHashDict = new Dictionary<int, string>();

	private int m_evaluateFrame = -1;

	private readonly AnimatorTimelineAudioGroupRuntimeContextSet m_audioGroupRuntimeContexts = new AnimatorTimelineAudioGroupRuntimeContextSet();

	private string m_activeAudioGroupId = "";

	private AnimatorTimelineAudioGroupScope m_activeAudioGroupScope;

	private string m_activeStateName = "";

	private int m_stateGeneration;

	private int m_activeStateGeneration;

	private string m_pendingExitStateName = "";

	private int m_pendingExitStateGeneration = -1;

	private float m_durtion;

	private float m_targetWeight;

	private EBlendWeightState m_blendWeightState;

	private float m_curClothBlendTime;

	private float m_curentBlendWeight;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool staticLateUpdateCondition { get; }

	public bool staticBeforeUpdateCondition => false;

	public string className { get; set; } = "AnimatorTimelineSystem";

	public bool isUpdateFrameAble { get; } = true;

	public void OnReset()
	{
		UpdateActiveAudioGroup(null);
		EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Remove(OnControllingEntitySwitch);
		m_data?.animator?.stateNotify.Remove(OnAnimationEvent);
		foreach (Dictionary<int, AnimatorTimelineRunner> value in timelineRunners.Values)
		{
			foreach (AnimatorTimelineRunner value2 in value.Values)
			{
				ClassManager.Free(value2);
			}
		}
		m_stateToTimelinePathHashDict.Clear();
		m_timelinePathHashDict.Clear();
		timelineRunners.Clear();
		previousTimelineRunner = null;
		currentTimelineRunner = null;
		stateNotifyTuples.Clear();
		m_evaluateFrame = -1;
		m_audioGroupRuntimeContexts.Reset();
		m_activeAudioGroupId = "";
		m_activeAudioGroupScope = AnimatorTimelineAudioGroupScope.Global;
		m_activeStateName = "";
		m_stateGeneration = 0;
		m_activeStateGeneration = 0;
		m_pendingExitStateName = "";
		m_pendingExitStateGeneration = -1;
		m_data = null;
		m_entity = null;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = m_entity.GetEntity<AliveEntity>().data;
		m_audioGroupRuntimeContexts.Initialize(null, null, m_data.configId);
		m_data.animator.stateNotify.Add(OnAnimationEvent);
		EntityManager.MainPlayer?.GetEntity<PlayerEntity>()?.handler.onControllingEntitySwitch.Add(OnControllingEntitySwitch);
		if (string.IsNullOrEmpty(m_data.animatorTimelinePreloadPath))
		{
			return;
		}
		AnimatorStateTimeLineConfigPreloadData animatorStateTimeLineConfigPreloadData = CommonManager<AnimatorStateTimeLineConfigPreloadData>.Get(m_data.animatorTimelinePreloadPath);
		if (animatorStateTimeLineConfigPreloadData == null)
		{
			Debug.LogError("AnimatorTimelineSystem::Initialize: config[" + m_data.animatorTimelinePreloadPath + "] is null");
			return;
		}
		if (animatorStateTimeLineConfigPreloadData.timelinePaths != null)
		{
			for (int i = 0; i < animatorStateTimeLineConfigPreloadData.timelinePaths.Count; i++)
			{
				AnimatorStateTimeLineConfigPreloadData.TimelinePath timelinePath = animatorStateTimeLineConfigPreloadData.timelinePaths.get_Item(i);
				m_stateToTimelinePathHashDict.Add(timelinePath.stateName, timelinePath.timelinePath.GetHashCode());
				m_timelinePathHashDict.Add(timelinePath.timelinePath.GetHashCode(), timelinePath.timelinePath);
			}
		}
		m_audioGroupRuntimeContexts.Initialize(animatorStateTimeLineConfigPreloadData.entityAudioGroups, animatorStateTimeLineConfigPreloadData.configAudioGroups, m_data.configId);
	}

	private void OnControllingEntitySwitch(EntityHandle lastEntity, EntityHandle nextEntity)
	{
		if (m_data == null || m_data.animator == null || m_data.entityType != EEntityType.Hero)
		{
			return;
		}
		if (m_entity == lastEntity)
		{
			UpdateActiveAudioGroup(null);
			m_activeStateName = "";
			foreach (Dictionary<int, AnimatorTimelineRunner> value in timelineRunners.Values)
			{
				foreach (AnimatorTimelineRunner value2 in value.Values)
				{
					value2.Stop();
				}
			}
			previousTimelineRunner = null;
			currentTimelineRunner = null;
		}
		else if (m_entity == nextEntity)
		{
			Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = m_data.animator.GetCurrentAnimatorStateInfo(0);
			if (!string.IsNullOrEmpty(currentAnimatorStateInfo.name))
			{
				OnStateEnter(currentAnimatorStateInfo.name);
			}
		}
	}

	private void OnAnimationEvent(int layer, StateNotifyType _stateNotifyType, string _stateName)
	{
		if (layer == 0 && (!(m_entity.entity is HeroEntity) || (m_entity.entity as HeroEntity).data.IsAIControl || m_entity == EntityManager.ControllingHeroEntity) && (!(m_entity.entity is PetEntity petEntity) || petEntity.data.IsPresent()))
		{
			switch (_stateNotifyType)
			{
			case StateNotifyType.Enter:
				stateNotifyTuples.Add((_stateName, _stateNotifyType));
				break;
			case StateNotifyType.PrepExit:
				stateNotifyTuples.Add((_stateName, _stateNotifyType));
				break;
			case StateNotifyType.Exit:
				stateNotifyTuples.Add((_stateName, _stateNotifyType));
				break;
			}
		}
	}

	private void OnStateEnter(string stateName)
	{
		m_activeStateName = stateName ?? "";
		m_activeStateGeneration = ++m_stateGeneration;
		AnimatorTimelineRunner animatorTimelineRunner = null;
		if (m_stateToTimelinePathHashDict.TryGetValue(stateName, out var value))
		{
			m_timelinePathHashDict.TryGetValue(value, out var value2);
			if (string.IsNullOrEmpty(value2))
			{
				return;
			}
			AnimatorStateTimeLineData animatorStateTimeLineData = AnimatorTimelineManager.Get(value);
			if (animatorStateTimeLineData == null)
			{
				AnimatorTimelineManager.SwitchAsyncToSync(value2, value);
				animatorStateTimeLineData = AnimatorTimelineManager.Get(value);
			}
			if (animatorStateTimeLineData == null)
			{
				return;
			}
			animatorTimelineRunner = StartRunner(animatorStateTimeLineData);
		}
		if (animatorTimelineRunner == null)
		{
			UpdateActiveAudioGroup(null);
		}
	}

	private void OnStatePreExit(string stateName)
	{
		if (!timelineRunners.TryGetValue(stateName, out var value))
		{
			return;
		}
		foreach (AnimatorTimelineRunner value2 in value.Values)
		{
			if (value2.Running)
			{
				value2.PreStop();
			}
		}
	}

	private void OnStateExit(string stateName)
	{
		if (timelineRunners.TryGetValue(stateName, out var value))
		{
			foreach (AnimatorTimelineRunner value2 in value.Values)
			{
				if (value2.Running)
				{
					value2.Stop();
				}
			}
		}
		if (m_activeStateName == stateName)
		{
			m_pendingExitStateName = stateName;
			m_pendingExitStateGeneration = m_activeStateGeneration;
		}
	}

	private AnimatorTimelineRunner StartRunner(AnimatorStateTimeLineData data)
	{
		int num = m_data.animator.GetOverrideTypeId();
		if (timelineRunners.TryGetValue(data.stateName, out var value))
		{
			if (!value.TryGetValue(num, out currentTimelineRunner) && !value.TryGetValue(0, out currentTimelineRunner))
			{
				RuntimeAnimatorTimelineData timelineDataByOvId = data.GetTimelineDataByOvId(num);
				if (timelineDataByOvId == null)
				{
					timelineDataByOvId = data.GetTimelineDataByOvId(0);
					num = 0;
				}
				if (timelineDataByOvId == null)
				{
					return null;
				}
				currentTimelineRunner = ClassManager.Get<AnimatorTimelineRunner>();
				currentTimelineRunner.Initialize(m_entity, timelineDataByOvId, data.stateName, m_audioGroupRuntimeContexts);
				value.Add(num, currentTimelineRunner);
			}
		}
		else
		{
			RuntimeAnimatorTimelineData timelineDataByOvId2 = data.GetTimelineDataByOvId(num);
			if (timelineDataByOvId2 == null)
			{
				timelineDataByOvId2 = data.GetTimelineDataByOvId(0);
				num = 0;
			}
			if (timelineDataByOvId2 == null)
			{
				return null;
			}
			currentTimelineRunner = ClassManager.Get<AnimatorTimelineRunner>();
			currentTimelineRunner.Initialize(m_entity, timelineDataByOvId2, data.stateName, m_audioGroupRuntimeContexts);
			timelineRunners.Add(data.stateName, new Dictionary<int, AnimatorTimelineRunner> { { num, currentTimelineRunner } });
		}
		UpdateActiveAudioGroup(currentTimelineRunner);
		if (Time.frameCount != m_evaluateFrame)
		{
			currentTimelineRunner.Start();
		}
		return currentTimelineRunner;
	}

	private void UpdateActiveAudioGroup(AnimatorTimelineRunner startedRunner)
	{
		string text = startedRunner?.audioGroupId ?? "";
		AnimatorTimelineAudioGroupScope animatorTimelineAudioGroupScope = startedRunner?.audioGroupScope ?? AnimatorTimelineAudioGroupScope.Global;
		bool flag = !string.IsNullOrEmpty(m_activeAudioGroupId);
		bool flag2 = !string.IsNullOrEmpty(text);
		if ((flag || flag2) && (!(flag & flag2) || m_activeAudioGroupScope != animatorTimelineAudioGroupScope || !(m_activeAudioGroupId == text)))
		{
			if (flag)
			{
				m_audioGroupRuntimeContexts.LeaveGroup(m_entity, m_activeAudioGroupScope, m_activeAudioGroupId);
			}
			m_activeAudioGroupId = text;
			m_activeAudioGroupScope = animatorTimelineAudioGroupScope;
			if (flag2)
			{
				m_audioGroupRuntimeContexts.EnterGroup(m_entity, m_activeAudioGroupScope, m_activeAudioGroupId);
			}
		}
	}

	private void FinalizePendingStateExit()
	{
		if (m_pendingExitStateGeneration == m_activeStateGeneration && m_pendingExitStateName == m_activeStateName)
		{
			UpdateActiveAudioGroup(null);
			m_activeStateName = "";
		}
		m_pendingExitStateName = "";
		m_pendingExitStateGeneration = -1;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_entity.GetEntity<AliveEntity>().data.controlProperty.background || (m_entity.entity is PetEntity petEntity && !petEntity.data.IsPresent()))
		{
			return;
		}
		UpdateMagicClothBlendWeight(deltaTime);
		foreach (var stateNotifyTuple in stateNotifyTuples)
		{
			switch (stateNotifyTuple.Item2)
			{
			case StateNotifyType.Enter:
				OnStateEnter(stateNotifyTuple.Item1);
				break;
			case StateNotifyType.PrepExit:
				OnStatePreExit(stateNotifyTuple.Item1);
				break;
			case StateNotifyType.Exit:
				OnStateExit(stateNotifyTuple.Item1);
				break;
			}
		}
		FinalizePendingStateExit();
		stateNotifyTuples.Clear();
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo previousAnimatorStateInfo = m_data.animator.GetPreviousAnimatorStateInfo(0);
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = m_data.animator.GetCurrentAnimatorStateInfo(0);
		int overrideTypeId = m_data.animator.GetOverrideTypeId();
		if (!string.IsNullOrEmpty(previousAnimatorStateInfo.name) && previousAnimatorStateInfo.name != currentAnimatorStateInfo.name && timelineRunners.TryGetValue(previousAnimatorStateInfo.name, out var value))
		{
			if (value.TryGetValue(overrideTypeId, out previousTimelineRunner))
			{
				UpdateTimeline(previousTimelineRunner, previousAnimatorStateInfo);
			}
			else if (value.TryGetValue(0, out previousTimelineRunner))
			{
				UpdateTimeline(previousTimelineRunner, previousAnimatorStateInfo);
			}
		}
		if (!string.IsNullOrEmpty(currentAnimatorStateInfo.name) && timelineRunners.TryGetValue(currentAnimatorStateInfo.name, out value))
		{
			if (value.TryGetValue(overrideTypeId, out currentTimelineRunner))
			{
				UpdateTimeline(currentTimelineRunner, currentAnimatorStateInfo);
			}
			else if (value.TryGetValue(0, out currentTimelineRunner))
			{
				UpdateTimeline(currentTimelineRunner, currentAnimatorStateInfo);
			}
		}
	}

	private static void UpdateTimeline(AnimatorTimelineRunner animatorTimelineRunner, Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo animatorStateInfo)
	{
		if (animatorTimelineRunner.Running)
		{
			animatorTimelineRunner.Update(animatorStateInfo);
		}
	}

	public void OnLateUpdate()
	{
	}

	void ITransmit.OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.AnimatorTimelineEvaluate:
		{
			AnimatorTimelineEvaluateArgs animatorTimelineEvaluateArgs = args as AnimatorTimelineEvaluateArgs;
			Evaluate(animatorTimelineEvaluateArgs.deltaTime);
			break;
		}
		case ETransmitType.PetExitFinish:
			foreach (Dictionary<int, AnimatorTimelineRunner> value in timelineRunners.Values)
			{
				foreach (AnimatorTimelineRunner value2 in value.Values)
				{
					value2.Stop();
				}
			}
			previousTimelineRunner = null;
			currentTimelineRunner = null;
			break;
		case ETransmitType.PetEnterFinish:
			OnStateEnter(m_data.animator.GetCurrentAnimatorStateInfo(0).name);
			break;
		case ETransmitType.ChangeMagicClothBlendWeight:
		{
			ChangeMagicClothArgs changeMagicClothArgs = args as ChangeMagicClothArgs;
			SetMagicClothBlendWeight(changeMagicClothArgs.weight, changeMagicClothArgs.blendTime, changeMagicClothArgs.clothTypeWeights);
			break;
		}
		case ETransmitType.ChangeModelActiveState:
			if (currentTimelineRunner != null)
			{
				currentTimelineRunner.OnModelActiveChange();
			}
			if (previousTimelineRunner != null)
			{
				previousTimelineRunner.OnModelActiveChange();
			}
			break;
		}
	}

	private void SetMagicClothBlendWeight(float targetWeight, float durtion, float[] clothTypeWeights)
	{
		m_targetWeight = targetWeight;
		m_durtion = durtion / 1000f;
		m_blendWeightState = EBlendWeightState.Normal;
		m_curClothBlendTime = 0f;
		BiologyAvatar biologyAvatar = m_entity.GetEntity<AliveEntity>().model.Get<BiologyAvatar>();
		m_curentBlendWeight = biologyAvatar.magicaCloth2.blendWeight;
		biologyAvatar.magicaCloth2.SetTypeWeights(clothTypeWeights);
	}

	private void UpdateMagicClothBlendWeight(float deltaTime)
	{
		if (m_blendWeightState != EBlendWeightState.None)
		{
			m_curClothBlendTime += deltaTime;
			float blendWeight = Mathf.Lerp(m_curentBlendWeight, m_targetWeight, m_curClothBlendTime / m_durtion);
			m_entity.GetEntity<AliveEntity>().model.Get<BiologyAvatar>().magicaCloth2.blendWeight = blendWeight;
			if (m_curClothBlendTime > m_durtion)
			{
				m_blendWeightState = EBlendWeightState.None;
			}
		}
	}

	private void Evaluate(float dt = 0f)
	{
		m_data.animator.Evaluate(dt);
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo previousAnimatorStateInfo = m_data.animator.GetPreviousAnimatorStateInfo(0);
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = m_data.animator.GetCurrentAnimatorStateInfo(0);
		AnimatorTimelineRunner animatorTimelineRunner;
		if (!string.IsNullOrEmpty(currentAnimatorStateInfo.name))
		{
			animatorTimelineRunner = currentTimelineRunner;
			if (animatorTimelineRunner == null || !animatorTimelineRunner.Running || !(currentTimelineRunner.stateName == currentAnimatorStateInfo.name))
			{
				OnStateEnter(currentAnimatorStateInfo.name);
				m_evaluateFrame = Time.frameCount;
			}
		}
		animatorTimelineRunner = previousTimelineRunner;
		if (animatorTimelineRunner != null && animatorTimelineRunner.Running && previousAnimatorStateInfo.name != currentAnimatorStateInfo.name && previousTimelineRunner != currentTimelineRunner)
		{
			previousTimelineRunner.Evaluate(previousAnimatorStateInfo);
		}
		animatorTimelineRunner = currentTimelineRunner;
		if (animatorTimelineRunner != null && animatorTimelineRunner.Running)
		{
			currentTimelineRunner.Evaluate(currentAnimatorStateInfo);
		}
	}
}
