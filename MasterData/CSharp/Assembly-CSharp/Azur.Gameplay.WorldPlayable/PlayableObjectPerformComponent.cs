using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.WorldPlayable;

public class PlayableObjectPerformComponent : PlayableObjectComponent
{
	private abstract class PerformExecutor
	{
		public abstract void SetData(PlayableObjectPerformComponent puzzlePerformNode, EntityHandle entityHandle, string timelineName);

		public abstract void Play(float ratio, float speed);

		public abstract void Jump(float ratio, float speed);

		public abstract void Stop();

		public abstract void Dispose();
	}

	private class TimelineExecutor : PerformExecutor
	{
		private PlayableObjectPerformComponent m_Owner;

		private string m_TimelineName;

		private WorldTimelineHandler m_CurrentTimelineHandler;

		private EntityHandle m_PerformEntity;

		public override void SetData(PlayableObjectPerformComponent puzzlePerformNode, EntityHandle entityHandle, string timelineName)
		{
			m_Owner = puzzlePerformNode;
			m_TimelineName = timelineName;
			m_PerformEntity = entityHandle;
			WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
			if (entity != null)
			{
				if (!entity.worldData.TimelineBehavior)
				{
					entity.AddSystem(ClassManager.Get<WorldTimelineSystem>());
				}
				if (m_CurrentTimelineHandler != null)
				{
					RecycleTimelineHandler();
				}
				m_CurrentTimelineHandler = entity.worldData.TimelineBehavior.GetTimelineHandler(m_TimelineName);
				if (m_CurrentTimelineHandler == null)
				{
					MJLog.LogError("{0}未找到{1}的Timeline", entity, m_TimelineName);
					return;
				}
				m_CurrentTimelineHandler.CancleTimelineEvent();
				m_CurrentTimelineHandler.OnTimelineEvent += OnTimelineEventCall;
				m_CurrentTimelineHandler.OnTimelineFinish += OnTimelineFinish;
			}
		}

		public override void Play(float ratio, float speed)
		{
			m_PerformEntity.GetEntity<WorldEntity>().MarkManualSystemDirty<WorldTimelineSystem>(resetTime: true);
			m_CurrentTimelineHandler?.SetTimeByRatio(ratio);
			m_CurrentTimelineHandler?.SetSpeed(speed);
			m_CurrentTimelineHandler?.Play();
		}

		public override void Jump(float ratio, float speed)
		{
			m_PerformEntity.GetEntity<WorldEntity>().MarkManualSystemDirty<WorldTimelineSystem>(resetTime: true);
			m_CurrentTimelineHandler?.Stop();
			m_CurrentTimelineHandler?.SetTimeByRatio(ratio);
			m_CurrentTimelineHandler?.SetSpeed(speed);
			RecycleTimelineHandler();
		}

		public override void Stop()
		{
			m_CurrentTimelineHandler?.Stop();
		}

		public override void Dispose()
		{
			RecycleTimelineHandler();
			m_Owner = null;
			m_TimelineName = null;
			m_PerformEntity = null;
		}

		private void RecycleTimelineHandler()
		{
			if (m_CurrentTimelineHandler != null)
			{
				m_CurrentTimelineHandler.OnTimelineEvent -= OnTimelineEventCall;
				m_CurrentTimelineHandler.OnTimelineFinish -= OnTimelineFinish;
				m_CurrentTimelineHandler = null;
			}
		}

		private void OnTimelineEventCall(string eventName)
		{
			m_Owner.OnEventTrigger(eventName);
		}

		private void OnTimelineFinish()
		{
			RecycleTimelineHandler();
			m_Owner.OnFinish();
		}
	}

	private class ItemPlayerExecutor : PerformExecutor
	{
		private PlayableObjectPerformComponent m_Owner;

		private string m_TimelineName;

		private IItemPlayer m_CurrentItemPlayer;

		private string m_CurrentItemPlayerStateName;

		public override void SetData(PlayableObjectPerformComponent performComp, EntityHandle entityHandle, string timeLineName)
		{
			m_Owner = performComp;
			m_TimelineName = timeLineName;
			WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
			if (entity == null || !entity.worldData.WorldItemContrl)
			{
				return;
			}
			if (m_CurrentItemPlayer != null)
			{
				if (m_CurrentItemPlayerStateName == m_TimelineName)
				{
					return;
				}
				RecycleItemPlayer();
			}
			m_CurrentItemPlayer = entity.worldData.WorldItemContrl.GetItemPlayer("");
			if (!m_CurrentItemPlayer.HasState(m_TimelineName))
			{
				MJLog.LogError("{0}未找到{1}的Timeline", entityHandle, m_TimelineName);
				return;
			}
			m_CurrentItemPlayer.ClearItemPlayerEvent(m_TimelineName);
			m_CurrentItemPlayerStateName = m_TimelineName;
			m_CurrentItemPlayer.RegisterItemPlayerEvent(m_TimelineName, EWorldItemPlayerEventType.PlayEnd, OnItemPlayerStateFinish);
			m_CurrentItemPlayer.RegisterItemPlayerEvent(m_TimelineName, EWorldItemPlayerEventType.EventStart, OnItemPlayerEventCall);
		}

		public override void Play(float ratio, float speed)
		{
			m_CurrentItemPlayer?.SetTimeByRatio(m_CurrentItemPlayerStateName, ratio);
			m_CurrentItemPlayer?.SetSpeed(speed);
			m_CurrentItemPlayer?.Play(m_CurrentItemPlayerStateName);
		}

		public override void Jump(float ratio, float speed)
		{
			m_CurrentItemPlayer?.SetTimeByRatio(m_CurrentItemPlayerStateName, ratio);
			m_CurrentItemPlayer?.SetSpeed(speed);
			m_CurrentItemPlayer?.Stop(m_CurrentItemPlayerStateName);
			RecycleItemPlayer();
		}

		public override void Stop()
		{
			m_CurrentItemPlayer?.StopAll();
		}

		public override void Dispose()
		{
			RecycleItemPlayer();
			m_Owner = null;
			m_TimelineName = null;
		}

		private void RecycleItemPlayer()
		{
			if (m_CurrentItemPlayer != null)
			{
				m_CurrentItemPlayer.ClearItemPlayerEvent(m_CurrentItemPlayerStateName);
				m_CurrentItemPlayer = null;
				m_CurrentItemPlayerStateName = null;
			}
		}

		private void OnItemPlayerEventCall(EWorldItemPlayerEventType eventType, VarList varList)
		{
			string eventName = varList.GetString(0);
			m_Owner.OnEventTrigger(eventName);
		}

		private void OnItemPlayerStateFinish(EWorldItemPlayerEventType eventType, VarList varList)
		{
			RecycleItemPlayer();
			m_Owner.OnFinish();
		}
	}

	private EntityHandle m_PerformEntity;

	private PerformExecutor m_PerformExecutor;

	private Action m_OnFinishAct;

	private Action<string> m_OnEventTriggerAct;

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		m_PerformExecutor?.Dispose();
		m_PerformExecutor = null;
		m_PerformEntity = null;
		m_OnFinishAct = null;
		m_OnEventTriggerAct = null;
	}

	public void SetData(string timelineName, EntityHandle entityHandle = null, Action onFinishAct = null, Action<string> onEventTriggerAct = null)
	{
		if (m_PerformExecutor == null)
		{
			m_PerformExecutor = new TimelineExecutor();
		}
		if (entityHandle != null)
		{
			m_PerformEntity = entityHandle;
		}
		else
		{
			iPlayableObject.TryGetWorldEntity(out m_PerformEntity);
		}
		m_OnFinishAct = onFinishAct;
		m_OnEventTriggerAct = onEventTriggerAct;
		m_PerformExecutor.SetData(this, m_PerformEntity, timelineName);
	}

	public void OnStartInput(float startNormalizedTime)
	{
		if (m_PerformEntity.GetEntity<AliveEntity>().model is ItemModelControl itemModelControl)
		{
			itemModelControl.EnableScreenVFX();
		}
		float ratio = Mathf.Clamp01(startNormalizedTime);
		m_PerformExecutor.Play(ratio, 1f);
	}

	public void OnEndInput()
	{
		if (m_PerformEntity.GetEntity<AliveEntity>().model is ItemModelControl itemModelControl)
		{
			itemModelControl.DisableScreenVFX();
		}
		m_PerformExecutor.Jump(1f, 1f);
	}

	public void OnJumpStartInput()
	{
		if (m_PerformEntity.GetEntity<AliveEntity>().model is ItemModelControl itemModelControl)
		{
			itemModelControl.DisableScreenVFX();
		}
		m_PerformExecutor.Jump(0f, 1f);
	}

	public void OnReversePlayInput(float startNormalizedTime)
	{
		float num = Mathf.Clamp01(startNormalizedTime);
		num = 1f - num;
		m_PerformExecutor.Play(num, -1f);
	}

	public void OnStopInput()
	{
		m_PerformExecutor?.Stop();
	}

	private void OnEventTrigger(string eventName)
	{
		m_OnEventTriggerAct?.Invoke(eventName);
	}

	private void OnFinish()
	{
		m_OnFinishAct?.Invoke();
	}
}
