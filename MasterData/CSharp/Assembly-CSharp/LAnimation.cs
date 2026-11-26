using System;
using System.Collections.Generic;
using Lens.Framework.UI.Events;
using UnityEngine;

[RequireComponent(typeof(Animation))]
[AddComponentMenu("LUI/LAnimation", 10)]
[DefaultExecutionOrder(10)]
public class LAnimation : MonoBehaviour
{
	public struct PlayTask
	{
		public int id;

		public string stateName;

		public float speed;

		public static PlayTask Null => default;

		public PlayTask(int id, string stateName, float speed)
		{
			this.id = id;
			this.stateName = stateName;
			this.speed = speed;
		}

		public override int GetHashCode()
		{
			return id;
		}

		public bool IsValid()
		{
			if (id != 0)
			{
				return !string.IsNullOrEmpty(stateName);
			}
			return false;
		}
	}

	[Serializable]
	public class AnimationEventString : UnityEvent2<string>
	{
	}

	[Serializable]
	public class AnimationEventInt : UnityEvent2<int>
	{
	}

	public bool setToAnimationBeginningWhenStart = true;

	public bool setToAnimationEndingWhenStart;

	private bool m_setToAnimationBeginningDone;

	public bool setToAnimationEndingWhenDisabled;

	[Tooltip("启用相位对齐，可以让不同物体的同个动画播放节奏一致")]
	public bool enablePhaseAlignment;

	[SerializeField]
	private AnimationEventString m_onAnimEvent = new AnimationEventString();

	[SerializeField]
	private AnimationEventString m_onEnd = new AnimationEventString();

	[SerializeField]
	private AnimationEventInt m_onEndTaskId = new AnimationEventInt();

	private int m_playTaskNewId = 1;

	private Queue<PlayTask> m_playTaskQueue = new Queue<PlayTask>();

	private PlayTask m_currentPlayTask;

	private float m_currentPlayTaskNormalizedTime;

	private Animation m_animation;

	[SerializeField]
	public bool ignoreTimeScale;

	private AnimationState m_CurrentState;

	private float m_ProgressTime;

	private float m_LastRealTime;

	private bool m_IsCustomPlaying;

	private PlayTask m_customPlayTask = PlayTask.Null;

	public string playAnimation
	{
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				if ((bool)m_animation)
				{
					m_animation.Stop();
				}
				m_currentPlayTask = PlayTask.Null;
				m_playTaskQueue.Clear();
				AddPlayTask(value);
				if (isActiveAndEnabled && (bool)m_animation)
				{
					TickTaskQueue();
				}
			}
		}
	}

	public string playQueueAnimation
	{
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				AddPlayTask(value);
				if (isActiveAndEnabled && (bool)m_animation)
				{
					TickTaskQueue();
				}
			}
		}
	}

	public bool stop
	{
		set
		{
			Stop();
		}
	}

	public AnimationEventString onAnimEvent
	{
		get
		{
			return m_onAnimEvent;
		}
		set
		{
			m_onAnimEvent = value;
		}
	}

	public AnimationEventString onEnd
	{
		get
		{
			return m_onEnd;
		}
		set
		{
			m_onEnd = value;
		}
	}

	public AnimationEventInt onEndTaskId
	{
		get
		{
			return m_onEndTaskId;
		}
		set
		{
			m_onEndTaskId = value;
		}
	}

	public Animation Animation => m_animation;

	private void Awake()
	{
		m_animation = GetComponent<Animation>();
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
		if (ignoreTimeScale)
		{
			if ((bool)m_animation && (!m_animation.isPlaying || m_animation.playAutomatically))
			{
				AnimationClip clip = m_animation.clip;
				if ((bool)clip)
				{
					string text = clip.name;
					m_animation.Play(text);
					CustomPlay(text);
				}
			}
			return;
		}
		if (m_currentPlayTask.IsValid())
		{
			AnimationState animationState = m_animation.get_Item(m_currentPlayTask.stateName);
			if (enablePhaseAlignment)
			{
				float length = animationState.clip.length;
				animationState.normalizedTime = GetAlignedNormalizedTime(length);
			}
			else if (!float.IsInfinity(m_currentPlayTaskNormalizedTime) && !float.IsNaN(m_currentPlayTaskNormalizedTime))
			{
				animationState.normalizedTime = m_currentPlayTaskNormalizedTime;
			}
			animationState.enabled = true;
			return;
		}
		if (setToAnimationBeginningWhenStart)
		{
			if (!m_setToAnimationBeginningDone || ((bool)m_animation && m_animation.playAutomatically))
			{
				m_setToAnimationBeginningDone = true;
				SetToAnimationBeginning();
			}
		}
		else if (setToAnimationEndingWhenStart && m_animation != null)
		{
			SetToAnimationEnding();
		}
		if (enablePhaseAlignment && m_animation.playAutomatically && (bool)m_animation.clip)
		{
			string text2 = m_animation.clip.name;
			AnimationState animationState2 = m_animation.get_Item(text2);
			float length2 = animationState2.clip.length;
			animationState2.normalizedTime = GetAlignedNormalizedTime(length2);
			animationState2.enabled = true;
			animationState2.weight = 1f;
		}
	}

	private void OnDisable()
	{
		if (setToAnimationEndingWhenDisabled)
		{
			SetToAnimationEnding();
		}
	}

	private void OnDestroy()
	{
		m_onAnimEvent?.RemoveAllListeners();
		m_onEnd?.RemoveAllListeners();
		m_onEndTaskId?.RemoveAllListeners();
	}

	private static float GetAlignedNormalizedTime(float clipLength)
	{
		if (!(clipLength > 0f))
		{
			return 0f;
		}
		return (float)(Time.timeAsDouble % (double)clipLength / (double)clipLength);
	}

	private void Update()
	{
		if (ignoreTimeScale)
		{
			TickCustomAnimation();
		}
		else
		{
			TickTaskQueue();
		}
	}

	private void SetToAnimationBeginning()
	{
		if (!m_animation)
		{
			return;
		}
		bool isPlaying = m_animation.isPlaying;
		if (isPlaying && !m_animation.playAutomatically)
		{
			return;
		}
		AnimationClip clip = m_animation.clip;
		if (!clip)
		{
			return;
		}
		string animation = clip.name;
		AnimationState animationState = m_animation.get_Item(animation);
		if (!(animationState == null))
		{
			m_animation.Play(animation);
			if (m_animation.playAutomatically)
			{
				animationState.weight = 1f;
			}
			animationState.time = 0f;
			m_animation.Sample();
			if (!isPlaying && !m_animation.playAutomatically)
			{
				m_animation.Stop();
				animationState.weight = 0f;
			}
		}
	}

	private void SetToAnimationEnding()
	{
		if (!m_animation)
		{
			return;
		}
		foreach (object item in m_animation)
		{
			if (item is AnimationState { weight: >0f } animationState)
			{
				animationState.enabled = true;
				float length = animationState.length;
				animationState.time = length;
			}
		}
		m_animation.Sample();
		m_animation.Stop();
	}

	public void SampleAnimation(string name)
	{
		if ((bool)m_animation)
		{
			AnimationState animationState = m_animation.get_Item(name);
			if (!(animationState == null))
			{
				animationState.time = 0f;
				m_animation.Sample();
			}
		}
	}

	public int AddPlayTask(string stateName, float speed = 1f)
	{
		if (string.IsNullOrEmpty(stateName))
		{
			Debug.LogError("Invalid stateName");
			return 0;
		}
		PlayTask playTask = new PlayTask
		{
			id = m_playTaskNewId++,
			stateName = stateName,
			speed = speed
		};
		m_playTaskQueue.Enqueue(playTask);
		return playTask.id;
	}

	[ContextMenu("StopCurrent")]
	public void StopCurrent()
	{
		if (m_currentPlayTask.IsValid())
		{
			AnimationState animationState = m_animation.get_Item(m_currentPlayTask.stateName);
			if ((bool)animationState)
			{
				animationState.normalizedTime = 1f;
				m_animation.Sample();
			}
			m_animation.Stop();
			m_currentPlayTask = PlayTask.Null;
		}
	}

	[ContextMenu("Stop")]
	public void Stop()
	{
		StopCurrent();
		m_playTaskQueue.Clear();
		m_IsCustomPlaying = false;
		m_customPlayTask = PlayTask.Null;
	}

	public void TickTaskQueue()
	{
		if (m_currentPlayTask.IsValid())
		{
			string stateName = m_currentPlayTask.stateName;
			if (m_animation.IsPlaying(stateName))
			{
				AnimationState animationState = m_animation.get_Item(stateName);
				if ((bool)animationState)
				{
					m_currentPlayTaskNormalizedTime = animationState.normalizedTime;
				}
			}
			else
			{
				m_onEnd.Invoke(stateName);
				m_onEndTaskId.Invoke(m_currentPlayTask.id);
				m_currentPlayTask = PlayTask.Null;
				TickTaskQueue();
			}
		}
		else
		{
			if (m_playTaskQueue.Count <= 0)
			{
				return;
			}
			m_currentPlayTask = m_playTaskQueue.Dequeue();
			AnimationState animationState2 = m_animation.get_Item(m_currentPlayTask.stateName);
			if ((bool)animationState2)
			{
				animationState2.speed = m_currentPlayTask.speed;
				if (enablePhaseAlignment)
				{
					float length = animationState2.clip.length;
					animationState2.normalizedTime = GetAlignedNormalizedTime(length);
				}
				else
				{
					animationState2.normalizedTime = 0f;
				}
				m_currentPlayTaskNormalizedTime = animationState2.normalizedTime;
				m_animation.Play(m_currentPlayTask.stateName);
			}
			else
			{
				Debug.LogError("Failed to find state '" + m_currentPlayTask.stateName + "' in animation");
			}
		}
	}

	public void OnAnimationEvent(string eventName)
	{
		m_onAnimEvent.Invoke(eventName);
	}

	public void TickCustomAnimation()
	{
		if (!ignoreTimeScale)
		{
			return;
		}
		if (!m_IsCustomPlaying || !m_customPlayTask.IsValid())
		{
			if (m_playTaskQueue.Count <= 0)
			{
				return;
			}
			PlayTask task = m_playTaskQueue.Dequeue();
			StartCustomPlayTask(task);
		}
		if (m_CurrentState == null)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - m_LastRealTime;
		m_LastRealTime = realtimeSinceStartup;
		float num2 = (m_customPlayTask.IsValid() ? m_customPlayTask.speed : 1f);
		m_ProgressTime += num * num2;
		float length = m_CurrentState.length;
		if (length <= 0f)
		{
			return;
		}
		float normalizedTime = m_ProgressTime / length;
		m_CurrentState.normalizedTime = normalizedTime;
		m_animation.Sample();
		bool flag = false;
		switch (m_CurrentState.wrapMode)
		{
		case WrapMode.Loop:
			if (m_ProgressTime >= length)
			{
				m_ProgressTime %= length;
			}
			break;
		case WrapMode.PingPong:
			if (m_ProgressTime >= length)
			{
				m_ProgressTime %= length;
			}
			break;
		case WrapMode.ClampForever:
			if (m_ProgressTime >= length)
			{
				m_ProgressTime = length;
				flag = true;
			}
			break;
		default:
			if (m_ProgressTime >= length)
			{
				m_ProgressTime = length;
				flag = true;
			}
			break;
		}
		if (flag)
		{
			if (m_customPlayTask.IsValid())
			{
				m_onEnd.Invoke(m_customPlayTask.stateName);
				m_onEndTaskId.Invoke(m_customPlayTask.id);
			}
			m_customPlayTask = PlayTask.Null;
			m_IsCustomPlaying = false;
			if (m_playTaskQueue.Count > 0)
			{
				PlayTask task2 = m_playTaskQueue.Dequeue();
				StartCustomPlayTask(task2);
			}
			else
			{
				Stop();
			}
		}
	}

	public void CustomPlay(string clipName, float speed = 1f)
	{
		if (!(m_animation == null) && !(m_animation.get_Item(clipName) == null))
		{
			PlayTask task = new PlayTask
			{
				id = m_playTaskNewId++,
				stateName = clipName,
				speed = speed
			};
			StartCustomPlayTask(task);
		}
	}

	private void StartCustomPlayTask(PlayTask task)
	{
		m_customPlayTask = task;
		m_CurrentState = m_animation.get_Item(task.stateName);
		if (m_CurrentState == null)
		{
			Debug.LogError("Failed to find state '" + task.stateName + "' in animation");
			m_customPlayTask = PlayTask.Null;
			m_IsCustomPlaying = false;
		}
		else
		{
			m_animation.Play(task.stateName);
			m_ProgressTime = 0f;
			m_LastRealTime = Time.realtimeSinceStartup;
			m_IsCustomPlaying = true;
			m_CurrentState.speed = task.speed;
		}
	}
}
