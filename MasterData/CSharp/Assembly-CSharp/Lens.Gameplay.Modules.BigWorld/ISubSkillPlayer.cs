using System.Collections.Generic;
using System.Diagnostics;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Gameplay.Modules.BigWorld.Core.Enum;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Skill;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public abstract class ISubSkillPlayer : IClass
{
	protected Dictionary<int, ISkillBehavior> m_skillBehaviors = new Dictionary<int, ISkillBehavior>(120);

	protected Dictionary<int, IConfigSkillBehaviorData> m_skillBehaviorData = new Dictionary<int, IConfigSkillBehaviorData>(120);

	protected Dictionary<int, ISkillBehavior> m_postFrameTimeUpdateBehaviors = new Dictionary<int, ISkillBehavior>(36);

	protected Dictionary<int, ISkillBehavior> m_preFrameUpdateBehaviors = new Dictionary<int, ISkillBehavior>(36);

	protected Dictionary<int, ISkillBehavior> m_postFrameUpdateBehaviors = new Dictionary<int, ISkillBehavior>(60);

	protected Dictionary<int, ISkillBehavior> m_NoUpdateBehaviors = new Dictionary<int, ISkillBehavior>(50);

	protected List<ISkillBehavior> m_skillEventBehaviors = new List<ISkillBehavior>(30);

	protected Dictionary<int, List<ISkillBehavior>> m_frameBehaviorCache = new Dictionary<int, List<ISkillBehavior>>(120);

	protected List<ISkillBehavior> m_activePreFrameUpdateBehaviors = new List<ISkillBehavior>(16);

	protected List<ISkillBehavior> m_activePostFrameUpdateBehaviors = new List<ISkillBehavior>(16);

	protected List<ISkillBehavior> m_activePostFrameTimeUpdateBehaviors = new List<ISkillBehavior>(16);

	protected List<ISkillBehavior> m_skillLoopBehaviors = new List<ISkillBehavior>(16);

	protected List<ISkillBehavior> m_skillInterruptBehaviors = new List<ISkillBehavior>(16);

	protected int m_curFrame;

	protected int m_targetFrame;

	protected bool m_isMainPlayer;

	protected bool m_running;

	protected bool m_loop;

	protected bool m_stop;

	protected float m_currentFrameTime;

	protected EntityHandle m_entity;

	protected AliveData m_data;

	protected bool m_isHero;

	protected ConfigSkillPlayerData m_playerData;

	private SkillUseType m_skillUseType;

	protected float m_remainder;

	protected float m_skillRemainder;

	protected int parentSkillId;

	private List<TrackGroupSelectElement> m_trackGroupElements = new List<TrackGroupSelectElement>(5);

	public ConfigSkillPlayerData skillPlayerData => m_playerData;

	protected bool HasSwapCancelTrack { get; private set; }

	public int entityId => m_data?.entityId ?? 0;

	public EntityHandle detectTarget { get; protected set; }

	public Vector3 detectTargetPosition { get; protected set; }

	public int subSkillIndex { get; private set; }

	public bool interruptReplay { get; private set; }

	public CustomBattleVerifyInfo skillVerifyInfo { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	[Conditional("ENABLE_PROFILER")]
	protected void BeginUpdateSample()
	{
	}

	public void Initialize(EntityHandle entity, int _parentSkillId, ConfigSkillPlayerData data, int _subSkillIndex, SkillUseType skillUseType = SkillUseType.Normal)
	{
		m_playerData = data;
		subSkillIndex = _subSkillIndex;
		m_entity = entity;
		m_data = entity.entity.data as AliveData;
		m_skillUseType = skillUseType;
		parentSkillId = _parentSkillId;
		HasSwapCancelTrack = false;
		m_isHero = m_data.entityType == EEntityType.Hero;
		if (m_skillUseType == SkillUseType.Independent)
		{
			m_targetFrame = (m_entity?.GetEntity<AliveEntity>()?.data?.skillProperty?.targetFrame).GetValueOrDefault();
		}
		foreach (ConfigBehaviorlineTrackControlData item in data.skillTrackDatas.AsRealConfigArray<ConfigBehaviorlineTrackControlData>())
		{
			if (item == null)
			{
				MJLog.LogError("技能配置错误{0}", _parentSkillId);
			}
			else
			{
				if (item.mute || (item.multiplayerDisabled && AzurWorld.Instance.IsMulitPlayerOnlineMode))
				{
					continue;
				}
				foreach (ConfigBehaviorlineControlData item2 in item.behaviorlineControl)
				{
					foreach (IConfigSkillBehaviorData item3 in item2.behaviorList.AsInterfaceArray<IConfigSkillBehaviorData>())
					{
						AddSkillBehaviorClass(item3, item2.trackIndex);
					}
				}
			}
		}
	}

	protected void AddSkillBehaviorClass(IConfigSkillBehaviorData be, int trackIndex)
	{
		switch (m_skillUseType)
		{
		case SkillUseType.Normal:
			if (be.independentUse)
			{
				return;
			}
			break;
		case SkillUseType.Independent:
			if (!be.independentUse || m_data.skillProperty.IndependentGroup != be.independentSkillGroup)
			{
				return;
			}
			break;
		}
		if (!HasSwapCancelTrack && be is ConfigSpecialStateBehaviorData { specialStateType: SpecialStateBehaviorData.ESpecialStateBehaviorType.SwapCancel })
		{
			HasSwapCancelTrack = true;
		}
		ISkillBehavior skillBehavior = null;
		if (m_data.isMainControl)
		{
			skillBehavior = ClassManager.Get(be.runtimeType) as ISkillBehavior;
		}
		else if (be.runOnRemote && (be.targetExecutionEnvironment & TrackTargetExecutionEnvironment.RemoteClient) == TrackTargetExecutionEnvironment.RemoteClient)
		{
			skillBehavior = ((m_data.entityType != EEntityType.Monster || !(be is ConfigSkillTimelineData)) ? (ClassManager.Get(be.runtimeRemoteType ?? be.runtimeType) as ISkillBehavior) : (ClassManager.Get(be.runtimeType) as ISkillBehavior));
		}
		else if (!be.runOnRemote && m_data.entityType == EEntityType.Monster && be is ConfigInputIgnoreData)
		{
			skillBehavior = ClassManager.Get(be.runtimeType) as ISkillBehavior;
		}
		if (skillBehavior == null)
		{
			skillBehavior = ClassManager.Get(typeof(EmptyBehavior)) as ISkillBehavior;
		}
		skillBehavior.skillId = parentSkillId;
		skillBehavior.skillTrackId = trackIndex;
		skillBehavior.skillIndex = subSkillIndex;
		skillBehavior.behaviorIndex = be.behaviorIndex;
		skillBehavior.startFrame = be.startFrame;
		skillBehavior.targetExecutionEnvironment = be.targetExecutionEnvironment;
		skillBehavior.timelineGroupIndex = be.timelineGroupIndex;
		skillBehavior.isStart = false;
		skillBehavior.endFrame = be.startFrame + be.frameCount;
		skillBehavior.isMainControlBehavior = be.isMainControlBehavior;
		skillBehavior.subSkillPlayer = this;
		skillBehavior.Initialize(m_entity, ((IAzurConfig)be).AsConfigObject());
		if (skillBehavior is ISkillEvent)
		{
			m_skillEventBehaviors.Add(skillBehavior);
		}
		else if (skillBehavior is ReStartKeyFrameBehavior)
		{
			interruptReplay = true;
		}
		if (m_frameBehaviorCache.TryGetValue(skillBehavior.startFrame, out var value))
		{
			value.Add(skillBehavior);
		}
		else
		{
			value = ListPool<ISkillBehavior>.Get();
			value.Add(skillBehavior);
			m_frameBehaviorCache.Add(skillBehavior.startFrame, value);
		}
		if (skillBehavior is ISkillLoop)
		{
			m_skillLoopBehaviors.Add(skillBehavior);
		}
		if (skillBehavior.startFrame != skillBehavior.endFrame)
		{
			if (m_frameBehaviorCache.TryGetValue(skillBehavior.endFrame, out value))
			{
				value.Add(skillBehavior);
			}
			else
			{
				value = ListPool<ISkillBehavior>.Get();
				value.Add(skillBehavior);
				m_frameBehaviorCache.Add(skillBehavior.endFrame, value);
			}
		}
		switch (skillBehavior.behaviorUpdateMode)
		{
		case BehaviorUpdateMode.NoUpdate:
			m_NoUpdateBehaviors.Add(be.behaviorIndex, skillBehavior);
			break;
		case BehaviorUpdateMode.PreFrameUpdate:
			m_preFrameUpdateBehaviors.Add(be.behaviorIndex, skillBehavior);
			break;
		case BehaviorUpdateMode.PostFrameUpdate:
			m_postFrameUpdateBehaviors.Add(be.behaviorIndex, skillBehavior);
			break;
		case BehaviorUpdateMode.TimeUpdate:
			m_postFrameTimeUpdateBehaviors.Add(be.behaviorIndex, skillBehavior);
			break;
		}
		switch (m_skillUseType)
		{
		case SkillUseType.Normal:
			if (!be.independentUse)
			{
				m_skillBehaviors.Add(be.behaviorIndex, skillBehavior);
				m_skillBehaviorData.Add(be.behaviorIndex, be);
			}
			break;
		case SkillUseType.Independent:
			if (be.independentUse && m_data.skillProperty.IndependentGroup == be.independentSkillGroup)
			{
				m_skillBehaviors.Add(be.behaviorIndex, skillBehavior);
				m_skillBehaviorData.Add(be.behaviorIndex, be);
			}
			break;
		}
	}

	public Dictionary<int, ISkillBehavior> GetSkillPlayer()
	{
		return m_skillBehaviors;
	}

	public void Dispatch(ESkillEventType type, BaseSkillEventArgs args)
	{
		for (int i = 0; i < m_skillEventBehaviors.Count; i++)
		{
			ISkillBehavior skillBehavior = m_skillEventBehaviors.get_Item(i);
			if (skillBehavior.isStart && skillBehavior.endFrame >= m_curFrame)
			{
				((ISkillEvent)skillBehavior).OnEvent(type, args);
			}
		}
	}

	public virtual void Start(CustomBattleVerifyInfo verifyInfo)
	{
		m_running = true;
		m_activePreFrameUpdateBehaviors.Clear();
		m_activePostFrameUpdateBehaviors.Clear();
		m_activePostFrameTimeUpdateBehaviors.Clear();
		m_skillInterruptBehaviors.Clear();
		skillVerifyInfo = verifyInfo;
		m_data.skillSyncInfo.ClearForbiddenSkillGroup();
		if (TrackGroupHideCheck())
		{
			m_data.skillSyncInfo.SetForbiddenSkillGroup(m_playerData.TrackGroupHideData.TrackGroupHideMask);
		}
		detectTarget = m_data.lockTarget;
		if (detectTarget != null && detectTarget.IsValid())
		{
			detectTargetPosition = detectTarget.GetEntity<AliveEntity>().data.transform.position;
		}
		SkillStartBehaviors();
		ProcessTrackGroupSelectElements();
		RunBehaviorsAtFrame(m_curFrame, skillStart: true);
	}

	protected void SkillStartBehaviors()
	{
		foreach (ISkillBehavior value in m_skillBehaviors.Values)
		{
			if (value is ISkillStartEvent skillStartEvent)
			{
				skillStartEvent.SkillStart();
			}
		}
	}

	protected void RunBehaviorsAtFrame(int frame, bool skillStart)
	{
		using (new ProfilerScopeName("Skill.FrameBehaviors"))
		{
			if (frame == -1)
			{
				if (!m_frameBehaviorCache.TryGetValue(0, out var value))
				{
					return;
				}
				{
					foreach (ISkillBehavior item in value)
					{
						if (item is EventBridgeBehavior || item is TimelineBehaviorV2)
						{
							if (!m_running)
							{
								break;
							}
							bool flag = StartSingleBehavior(item);
							if (skillStart & flag)
							{
								item.Update(m_curFrame);
								item.UpdateTime(0f, m_curFrame);
							}
						}
					}
					return;
				}
			}
			if (!m_frameBehaviorCache.TryGetValue(frame, out var value2))
			{
				return;
			}
			foreach (ISkillBehavior item2 in value2)
			{
				if (item2 is ISkillLoop skillLoop && item2.endFrame == frame && item2.isStart)
				{
					skillLoop.WaitToLoop = skillLoop.CanLoop();
					if (skillLoop.WaitToLoop)
					{
						return;
					}
				}
			}
			foreach (ISkillBehavior item3 in value2)
			{
				if (item3.startFrame == frame && m_running)
				{
					bool flag2 = StartSingleBehavior(item3);
					if (skillStart & flag2)
					{
						item3.Update(m_curFrame);
						item3.UpdateTime(0f, m_curFrame);
					}
				}
				if (item3.startFrame == item3.endFrame)
				{
					item3.Update(frame);
				}
				if (item3.endFrame == frame && item3.isStart)
				{
					item3.End();
					item3.isStart = false;
					RemoveBehaviorFromActiveList(item3);
				}
			}
		}
	}

	protected void RemoveBehaviorFromActiveList(ISkillBehavior behavior)
	{
		switch (behavior.behaviorUpdateMode)
		{
		case BehaviorUpdateMode.PreFrameUpdate:
			SwapRemoveFromActiveList(m_activePreFrameUpdateBehaviors, behavior);
			break;
		case BehaviorUpdateMode.PostFrameUpdate:
			SwapRemoveFromActiveList(m_activePostFrameUpdateBehaviors, behavior);
			break;
		case BehaviorUpdateMode.TimeUpdate:
			SwapRemoveFromActiveList(m_activePostFrameTimeUpdateBehaviors, behavior);
			break;
		}
	}

	protected void SwapRemoveFromActiveList(List<ISkillBehavior> list, ISkillBehavior behavior)
	{
		int activeListIndex = behavior.activeListIndex;
		if (activeListIndex >= 0 && activeListIndex < list.Count && list.get_Item(activeListIndex) == behavior)
		{
			list.RemoveAt(activeListIndex);
			for (int i = activeListIndex; i < list.Count; i++)
			{
				list.get_Item(i).activeListIndex = i;
			}
			behavior.activeListIndex = -1;
		}
	}

	protected bool StartSingleBehavior(ISkillBehavior behavior)
	{
		if (behavior.isStart)
		{
			return false;
		}
		if (behavior.targetExecutionEnvironment == TrackTargetExecutionEnvironment.AIBanned)
		{
			HeroData obj = m_data as HeroData;
			if ((obj != null && obj.IsAIControl) || !m_data.isMainControl)
			{
				return false;
			}
		}
		if (EntityManager.GetPlayer((m_data as HeroData)?.playerId ?? 0)?.GetEntity<PlayerEntity>()?.data.replaying == true && behavior.targetExecutionEnvironment == TrackTargetExecutionEnvironment.LocalClient)
		{
			return false;
		}
		if (((uint)behavior.targetExecutionEnvironment & (uint)(1 << (int)m_data.playerNetworkState)) == 0)
		{
			return false;
		}
		if (!(behavior.subSkillPlayer is PassiveSubSkillPlayer) && m_data.skillSyncInfo.IsForbiddenSkillGroup(behavior.timelineGroupIndex))
		{
			return false;
		}
		if (behavior is TimelineBehaviorV2 && DebugCmdManager.blockTimelineCutin)
		{
			return false;
		}
		if (behavior is SkillTimelineBehavior && DebugCmdManager.blockSkillTimelineBehavior)
		{
			return false;
		}
		SkillProperty.Skill skill = m_data.skillProperty.GetSkill(behavior.skillId);
		if ((skill.config.skillLogicType != 6 || !(skill is SkillProperty.PassiveSkill)) && m_data.entityType != EEntityType.Independent)
		{
			m_data.skillSyncInfo.SetFrameCount(behavior.timelineGroupIndex, m_playerData);
		}
		EEntityBackgroundState backgroundState = m_data.GetBackgroundState();
		if ((behavior is TimelineBehaviorV2 || behavior is CameraBehavior || behavior is SkillTimelineBehavior) && backgroundState != EEntityBackgroundState.Controlling)
		{
			return false;
		}
		if (behavior.isMainControlBehavior && !m_isMainPlayer)
		{
			return false;
		}
		behavior.tempIndex = behavior.behaviorIndex;
		behavior.isStart = true;
		behavior.Start();
		if (behavior is ISkillInterrupt)
		{
			m_skillInterruptBehaviors.Add(behavior);
		}
		switch (behavior.behaviorUpdateMode)
		{
		case BehaviorUpdateMode.PreFrameUpdate:
			behavior.activeListIndex = m_activePreFrameUpdateBehaviors.Count;
			m_activePreFrameUpdateBehaviors.Add(behavior);
			break;
		case BehaviorUpdateMode.PostFrameUpdate:
			behavior.activeListIndex = m_activePostFrameUpdateBehaviors.Count;
			m_activePostFrameUpdateBehaviors.Add(behavior);
			break;
		case BehaviorUpdateMode.TimeUpdate:
			behavior.activeListIndex = m_activePostFrameTimeUpdateBehaviors.Count;
			m_activePostFrameTimeUpdateBehaviors.Add(behavior);
			break;
		}
		return true;
	}

	public abstract void Stop();

	public abstract void Update(float deltaTime);

	protected virtual void StopAllBehaviors()
	{
		foreach (KeyValuePair<int, ISkillBehavior> skillBehavior in m_skillBehaviors)
		{
			if (skillBehavior.Value.isStart)
			{
				skillBehavior.Value.End();
			}
			skillBehavior.Value.isStart = false;
		}
	}

	protected abstract bool LateUpdate();

	protected abstract void UpdateFrame(float time, float deltaTime);

	protected virtual void UpdateBehaviors(int k, ISkillBehavior behavior)
	{
		if (!behavior.isStart && behavior.startFrame == m_curFrame)
		{
			if (behavior.targetExecutionEnvironment == TrackTargetExecutionEnvironment.AIBanned)
			{
				HeroData obj = m_data as HeroData;
				if ((obj != null && obj.IsAIControl) || !m_data.isMainControl)
				{
					return;
				}
			}
			if (((uint)behavior.targetExecutionEnvironment & (uint)(1 << (int)m_data.playerNetworkState)) == 0)
			{
				return;
			}
			if (!m_data.skillSyncInfo.IsForbiddenSkillGroup(behavior.timelineGroupIndex))
			{
				if (m_data.entityType != EEntityType.Independent)
				{
					m_data.skillSyncInfo.SetFrameCount(behavior.timelineGroupIndex, m_playerData);
				}
				if (behavior.isMainControlBehavior)
				{
					if (m_isMainPlayer)
					{
						behavior.tempIndex = k;
						behavior.isStart = true;
						behavior.Start();
					}
				}
				else
				{
					behavior.tempIndex = k;
					behavior.isStart = true;
					behavior.Start();
				}
			}
		}
		if (behavior.isStart)
		{
			behavior.Update(m_curFrame);
		}
	}

	protected void UpdateActiveBehaviors(List<ISkillBehavior> activeBehaviors)
	{
		using (new ProfilerScopeName("skillUpdate.skillPlayer UpdateBehaviors"))
		{
			for (int i = 0; i < activeBehaviors.Count; i++)
			{
				ISkillBehavior skillBehavior = activeBehaviors.get_Item(i);
				if (skillBehavior.isStart)
				{
					using (new ProfilerScopeName(skillBehavior.behaviorName))
					{
						skillBehavior.Update(m_curFrame);
					}
				}
			}
		}
	}

	protected bool CheckInterrupt()
	{
		bool flag = false;
		for (int i = 0; i < m_skillInterruptBehaviors.Count; i++)
		{
			ISkillBehavior skillBehavior = m_skillInterruptBehaviors.get_Item(i);
			if (skillBehavior is ISkillInterrupt)
			{
				flag = ((ISkillInterrupt)skillBehavior).IsInterrupt();
			}
		}
		if (flag || m_stop)
		{
			StopAllBehaviors();
			m_stop = true;
		}
		if (!flag)
		{
			return !m_stop;
		}
		return false;
	}

	protected virtual void UpdateBehaviorsByTime(int k, ISkillBehavior behavior, float deltaTime)
	{
		using (new ProfilerScopeName("skillUpdate.skillPlayer UpdateBehaviorsByTime"))
		{
			if (behavior.isStart)
			{
				using (new ProfilerScopeName(behavior.behaviorName))
				{
					behavior.UpdateTime(deltaTime, m_curFrame);
					return;
				}
			}
		}
	}

	protected void UpdateActiveBehaviorsByTime(List<ISkillBehavior> activeBehaviors, float deltaTime)
	{
		for (int i = 0; i < activeBehaviors.Count; i++)
		{
			ISkillBehavior skillBehavior = activeBehaviors.get_Item(i);
			if (skillBehavior.isStart)
			{
				skillBehavior.UpdateTime(deltaTime, m_curFrame);
			}
		}
	}

	protected bool BehaviorIsEnd(ISkillBehavior behavior)
	{
		if (behavior.isStart)
		{
			return behavior.endFrame <= m_curFrame;
		}
		return false;
	}

	protected bool LateUpdateBehavior(ISkillBehavior behavior)
	{
		if (behavior.startFrame <= m_curFrame && behavior.endFrame >= m_curFrame && behavior.isStart && ((ISkillLoop)behavior).Break())
		{
			ToTargetFrame(behavior.endFrame - 1);
			return true;
		}
		if (behavior.isStart && behavior.endFrame <= m_curFrame)
		{
			if (behavior is ISkillLoop && ((ISkillLoop)behavior).WaitToLoop)
			{
				((ISkillLoop)behavior).WaitToLoop = false;
				int frame = ((ISkillLoop)behavior).Goto();
				ToTargetFrame(frame);
				behavior.Start();
				return true;
			}
			behavior.End();
			behavior.isStart = false;
		}
		return true;
	}

	protected void ToTargetFrame(int frame)
	{
		int frame2 = m_curFrame - frame;
		m_curFrame = frame;
		foreach (KeyValuePair<int, ISkillBehavior> skillBehavior in m_skillBehaviors)
		{
			ISkillBehavior value = skillBehavior.Value;
			if (value.isStart)
			{
				if (value is ISkillLoopListener skillLoopListener && value.endFrame > frame)
				{
					skillLoopListener.ResetTime(frame2);
				}
				if (value.endFrame <= m_curFrame)
				{
					value.End();
					value.isStart = false;
					RemoveBehaviorFromActiveList(value);
				}
			}
		}
	}

	private bool TrackGroupHideCheck()
	{
		if (m_playerData.TrackGroupHideData.TrackGroupHideMask == 0)
		{
			return false;
		}
		if (m_playerData.TrackGroupHideData.HideConditionMask != 0)
		{
			if ((m_playerData.TrackGroupHideData.HideConditionMask & 1) != 0 && BattleManager.IsInKiBoBattle())
			{
				return true;
			}
			if ((m_playerData.TrackGroupHideData.HideConditionMask & 2) != 0 && m_data.entityType == EEntityType.Mount)
			{
				return true;
			}
		}
		return false;
	}

	private void ProcessTrackGroupSelectElements()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity == null)
		{
			return;
		}
		TrackGroupSelectData? trackGroupSelectData = m_data.skillSyncInfo.GetTrackGroupSelectData();
		bool hasValue = trackGroupSelectData.HasValue;
		TrackGroupSelectData trackGroupSelectData2 = default;
		if (hasValue)
		{
			trackGroupSelectData2 = trackGroupSelectData.Value;
			m_data.skillSyncInfo.ClearTrackGroupSelectData();
		}
		ElementProperty elementProperty = entity.data.elementProperty;
		m_trackGroupElements.Clear();
		List<BaseElement> existElements = elementProperty.existElements;
		int num = int.MinValue;
		foreach (BaseElement item in existElements)
		{
			if (item is TrackGroupSelectElement trackGroupSelectElement && trackGroupSelectElement.IsMatch(parentSkillId, subSkillIndex))
			{
				m_trackGroupElements.Add(trackGroupSelectElement);
				if (trackGroupSelectElement.priority > num)
				{
					num = trackGroupSelectElement.priority;
				}
			}
		}
		if (hasValue && trackGroupSelectData2.skillId == parentSkillId && trackGroupSelectData2.subSkillIndex == subSkillIndex && trackGroupSelectData2.priority > num)
		{
			num = trackGroupSelectData2.priority;
		}
		if (m_trackGroupElements.Count == 0 && !trackGroupSelectData.HasValue)
		{
			return;
		}
		for (int num2 = m_trackGroupElements.Count - 1; num2 >= 0; num2--)
		{
			if (m_trackGroupElements.get_Item(num2).priority < num)
			{
				m_trackGroupElements.RemoveAt(num2);
			}
		}
		int num3 = 0;
		foreach (TrackGroupSelectElement trackGroupElement in m_trackGroupElements)
		{
			num3 |= trackGroupElement.whitelistTrackGroups;
		}
		if (hasValue && trackGroupSelectData2.skillId == parentSkillId && trackGroupSelectData2.subSkillIndex == subSkillIndex && trackGroupSelectData2.priority == num)
		{
			num3 |= trackGroupSelectData2.whitelistTrackGroups;
		}
		if (num3 != 0)
		{
			int index = ~num3;
			m_data.skillSyncInfo.SetForbiddenSkillGroup(index, locked: true);
		}
	}

	public void GetSkillClipMotion(List<string> clipNames)
	{
		foreach (KeyValuePair<int, ISkillBehavior> skillBehavior in m_skillBehaviors)
		{
			if (skillBehavior.Value is AnimationBehavior animationBehavior)
			{
				string animationName = animationBehavior.GetAnimationName();
				clipNames.Add(animationName);
			}
		}
	}

	public int GetCurrentFrame()
	{
		return m_curFrame;
	}

	public virtual void OnReset()
	{
		if (m_curFrame >= 0)
		{
			foreach (KeyValuePair<int, ISkillBehavior> skillBehavior in m_skillBehaviors)
			{
				if (skillBehavior.Value.isStart)
				{
					skillBehavior.Value.End();
				}
			}
		}
		interruptReplay = false;
		m_targetFrame = 0;
		m_isMainPlayer = false;
		m_curFrame = 0;
		m_playerData = default;
		m_isHero = false;
		m_loop = false;
		m_stop = false;
		foreach (KeyValuePair<int, ISkillBehavior> skillBehavior2 in m_skillBehaviors)
		{
			skillBehavior2.Value.isStart = false;
			ClassManager.Free(skillBehavior2.Value);
		}
		m_skillBehaviors.Clear();
		m_skillBehaviorData.Clear();
		HasSwapCancelTrack = false;
		m_postFrameTimeUpdateBehaviors.Clear();
		m_preFrameUpdateBehaviors.Clear();
		m_postFrameUpdateBehaviors.Clear();
		m_skillEventBehaviors.Clear();
		m_NoUpdateBehaviors.Clear();
		foreach (KeyValuePair<int, List<ISkillBehavior>> item in m_frameBehaviorCache)
		{
			ListPool<ISkillBehavior>.Release(item.Value);
			item.Value.Clear();
		}
		m_frameBehaviorCache.Clear();
		m_activePreFrameUpdateBehaviors.Clear();
		m_activePostFrameUpdateBehaviors.Clear();
		m_activePostFrameTimeUpdateBehaviors.Clear();
		m_skillLoopBehaviors.Clear();
		m_skillInterruptBehaviors.Clear();
		m_trackGroupElements.Clear();
		m_entity = null;
		m_data = null;
	}
}
