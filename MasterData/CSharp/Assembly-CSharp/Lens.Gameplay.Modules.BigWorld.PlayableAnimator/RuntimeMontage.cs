using Azur.Gameplay.Core.Asset;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeMontage : RuntimeStatePlayable
{
	private PlayableDataCenter m_blackBoard;

	public PlayableEventListHandler<MontageStatus> Event;

	private bool m_isLooping;

	private float m_length;

	private float m_weight;

	private double m_normalizedTime;

	private float m_speed;

	private int m_clipCount;

	private bool m_isUpdateTime;

	private float m_fadeOutTick;

	private double m_prevTime;

	private double m_time;

	private bool m_hasRootMotion;

	internal MontageStatus m_Status;

	private PlayableStatus m_playableStatus;

	private AssetOperation[] m_handles;

	private AnimationClip[] m_clips;

	private RootMotion m_rootMotion;

	private AnimationClipPlayable[] m_playables;

	private AnimationLayerMixerPlayable m_layerMixerPlayable;

	private MontageInternalPreExitEventArgs m_InternalPreExitEventArgs;

	internal bool autoExit;

	internal float exitTime;

	internal float exitDuration;

	private float m_dValue;

	public override string stateName { get; }

	public override int version { get; }

	public override bool isRunning
	{
		get
		{
			if (m_Status != MontageStatus.Exit)
			{
				return m_Status != MontageStatus.None;
			}
			return false;
		}
	}

	public override bool isPlayableRunning
	{
		get
		{
			if (m_playableStatus != PlayableStatus.Destroyed)
			{
				return m_playableStatus != PlayableStatus.None;
			}
			return false;
		}
	}

	public override bool isLooping => m_isLooping;

	public override float length => m_length;

	public override float weight => m_weight;

	public override double normalizedTime => m_normalizedTime;

	public override double time => m_time;

	public override double prevTime { get; }

	public override float speed => m_speed;

	public override State state { get; }

	public override PlayableStatus playableStatus => m_playableStatus;

	public override RuntimeMotion runtimeMotion { get; }

	public static RuntimeMontage New(string[] clipPaths, PlayableDataCenter blackBoard, RootMotion rootMotion = null, bool autoExit = false, float exitNormalTime = 0f, float exitDuration = 0f)
	{
		RuntimeMontage runtimeMontage = ClassManager.Get<RuntimeMontage>();
		runtimeMontage.Initialize(clipPaths, blackBoard, rootMotion, autoExit, exitNormalTime, exitDuration);
		return runtimeMontage;
	}

	public static RuntimeMontage New(AnimationClip[] clips, PlayableDataCenter blackBoard, RootMotion rootMotion = null, bool autoExit = false, float exitNormalTime = 0f, float exitDuration = 0f)
	{
		RuntimeMontage runtimeMontage = ClassManager.Get<RuntimeMontage>();
		runtimeMontage.Initialize(clips, blackBoard, rootMotion, autoExit, exitNormalTime, exitDuration);
		return runtimeMontage;
	}

	internal void Initialize(string[] clipPaths, PlayableDataCenter blackBoard, RootMotion rootMotion, bool autoExit, float exitTime, float exitDuration)
	{
		m_blackBoard = blackBoard;
		m_clipCount = clipPaths.Length;
		m_hasRootMotion = rootMotion != null && rootMotion.duration > 0f;
		m_rootMotion = rootMotion;
		Event = new PlayableEventListHandler<MontageStatus>();
		this.autoExit = autoExit;
		m_speed = 1f;
		m_Status = MontageStatus.Init;
		m_InternalPreExitEventArgs = ClassManager.Get<MontageInternalPreExitEventArgs>();
		this.exitTime = exitTime;
		this.exitDuration = exitDuration;
		m_handles = new AssetOperation[m_clipCount];
		m_clips = new AnimationClip[m_clipCount];
		m_playables = new AnimationClipPlayable[m_clipCount];
		for (int i = 0; i < m_clipCount; i++)
		{
			m_handles[i] = AssetManager.Instance.LoadAssetSync<AnimationClip>(clipPaths[i], EAssetOperationModule.Battle);
			if (m_handles[i].Success)
			{
				m_clips[i] = m_handles[i].GetAsset<AnimationClip>();
			}
		}
		if (m_clips.Length != 0)
		{
			m_length = m_clips[0].length;
			m_isLooping = m_clips[0].isLooping;
		}
		else
		{
			m_length = 1f;
			m_isLooping = false;
		}
	}

	internal void Initialize(AnimationClip[] clips, PlayableDataCenter blackBoard, RootMotion rootMotion, bool autoExit, float exitTime, float exitDuration)
	{
		m_blackBoard = blackBoard;
		m_clipCount = clips.Length;
		m_hasRootMotion = rootMotion != null && rootMotion.duration > 0f;
		m_rootMotion = rootMotion;
		Event = new PlayableEventListHandler<MontageStatus>();
		this.autoExit = autoExit;
		m_speed = 1f;
		m_Status = MontageStatus.Init;
		m_InternalPreExitEventArgs = ClassManager.Get<MontageInternalPreExitEventArgs>();
		this.exitTime = exitTime;
		this.exitDuration = exitDuration;
		m_clips = new AnimationClip[m_clipCount];
		m_playables = new AnimationClipPlayable[m_clipCount];
		for (int i = 0; i < m_clipCount; i++)
		{
			m_clips[i] = clips[i];
		}
		if (m_clips.Length != 0)
		{
			m_length = m_clips[0].length;
			m_isLooping = m_clips[0].isLooping;
		}
		else
		{
			m_length = 1f;
			m_isLooping = false;
		}
	}

	public override void OnEnter(float enterTime)
	{
		m_time = (m_prevTime = enterTime * m_speed);
		m_Status = MontageStatus.PreEnter;
		if (m_playableStatus == PlayableStatus.NeedDestroy || m_playableStatus == PlayableStatus.Running)
		{
			m_playableStatus = PlayableStatus.Running;
		}
		else
		{
			m_playableStatus = PlayableStatus.Create;
		}
		Event.Invoke(m_Status);
	}

	public override void OnExit(float fadeOutDuration)
	{
		m_Status = MontageStatus.PreExit;
		m_fadeOutTick = fadeOutDuration;
		Event.Invoke(m_Status);
		if (fadeOutDuration == 0f)
		{
			OnExitComplete();
		}
	}

	private void OnExitComplete()
	{
		m_Status = MontageStatus.Exit;
		if (m_playableStatus == PlayableStatus.Create)
		{
			m_playableStatus = PlayableStatus.Destroyed;
		}
		else if (m_playableStatus == PlayableStatus.Running)
		{
			m_playableStatus = PlayableStatus.NeedDestroy;
		}
		Event.Invoke(m_Status);
		m_blackBoard.Transmit(PlayableEventType.MontageInternalExit, null);
	}

	public override void OnUpdate(float deltaTime, float weight)
	{
		if (m_Status == MontageStatus.PreEnter)
		{
			m_Status = MontageStatus.Enter;
			Event.Invoke(MontageStatus.Enter);
		}
		if (m_Status == MontageStatus.Enter)
		{
			m_Status = MontageStatus.Update;
		}
		SetTime(m_time + (double)(deltaTime * m_speed));
		if (m_Status == MontageStatus.PreExit && (m_fadeOutTick -= deltaTime) <= 0f)
		{
			Event.Invoke(m_Status);
			OnExitComplete();
			return;
		}
		SetWeight(weight);
		Event.Invoke(m_Status);
		if (autoExit && m_Status != MontageStatus.PreExit && m_Status != MontageStatus.Exit && m_time > (double)exitTime)
		{
			m_InternalPreExitEventArgs.montage = this;
			m_InternalPreExitEventArgs.exitDuration = exitDuration;
			m_blackBoard.Transmit(PlayableEventType.MontageInternalPreExit, m_InternalPreExitEventArgs);
			OnExit(exitDuration);
		}
	}

	public override void SetWeight(float weight)
	{
		m_weight = weight;
	}

	public override void SetSpeed(float speed)
	{
		m_speed = speed;
	}

	public void SetSpeedParameterName(string speedParameterName)
	{
		int hashCode = speedParameterName.GetHashCode();
		m_blackBoard.AddFloatChangeListener(hashCode, ChangeSpeedParameter);
		ChangeSpeedParameter(m_blackBoard.GetFloat(hashCode));
	}

	private void ChangeSpeedParameter(float value)
	{
		m_speed = value;
	}

	public override void SetTime(double time)
	{
		m_isUpdateTime = true;
		m_prevTime = m_time;
		m_time = time;
		if (isLooping)
		{
			m_normalizedTime = m_time % (double)m_length / (double)m_length;
		}
		else
		{
			m_normalizedTime = AnimatorControllerUtility.Clamp(m_time / (double)m_length, 0.0, 1.0);
		}
	}

	public override Playable RebuildPlayable(PlayableGraph graph)
	{
		m_playableStatus = PlayableStatus.Running;
		m_layerMixerPlayable = AnimationLayerMixerPlayable.Create(graph, m_clipCount);
		for (int i = 0; i < m_clipCount; i++)
		{
			m_playables[i] = AnimationClipPlayable.Create(graph, m_clips[i]);
			m_layerMixerPlayable.ConnectInput(i, m_playables[i], 0, 1f);
		}
		return m_layerMixerPlayable;
	}

	public override Playable GetPlayable()
	{
		return m_layerMixerPlayable;
	}

	public override void UpdatePlayable()
	{
		if (m_isUpdateTime)
		{
			for (int i = 0; i < m_clipCount; i++)
			{
				m_playables[i].SetTime(m_time);
			}
		}
	}

	public override void DisconnectPlayable()
	{
		DisconnectAllPlayable();
	}

	public override void DisconnectAllPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			for (int i = 0; i < m_clipCount; i++)
			{
				m_layerMixerPlayable.DisconnectInput(i);
			}
		}
	}

	public override void DestroyAllPlayable()
	{
		if (m_playableStatus == PlayableStatus.Running || m_playableStatus == PlayableStatus.NeedDestroy)
		{
			m_playableStatus = PlayableStatus.Destroyed;
			m_layerMixerPlayable.Destroy();
			for (int i = 0; i < m_clipCount; i++)
			{
				m_playables[i].Destroy();
			}
		}
	}

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		if (m_hasRootMotion)
		{
			return m_rootMotion.DeltaPosition((float)m_time, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (m_hasRootMotion)
		{
			return m_rootMotion.DeltaPosition((float)m_time + offsetTime, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Vector3 GetDeltaPosition(float currentTime, float deltaTime, bool needIdentity)
	{
		if (m_hasRootMotion)
		{
			return m_rootMotion.DeltaPosition(currentTime, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		if (m_hasRootMotion)
		{
			return m_rootMotion.DeltaVelocity((float)m_time, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (m_hasRootMotion)
		{
			return m_rootMotion.DeltaVelocity((float)m_time + offsetTime, deltaTime, needIdentity) * weight;
		}
		return Vector3.zero;
	}

	public override Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		if (m_hasRootMotion)
		{
			return Quaternion.Slerp(Quaternion.identity, m_rootMotion.DeltaRotation((float)m_time, deltaTime), weight);
		}
		return Quaternion.identity;
	}

	public override Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		if (m_hasRootMotion)
		{
			return Quaternion.Slerp(Quaternion.identity, m_rootMotion.DeltaRotation((float)m_time + offsetTime, deltaTime), weight);
		}
		return Quaternion.identity;
	}

	public override float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed)
	{
		if (m_hasRootMotion)
		{
			return m_rootMotion.averageSpeed * (ignoreWeight ? 1f : weight);
		}
		return 0f;
	}

	public override void StartReady()
	{
	}

	public override void StopReady()
	{
	}

	public override string DataStr()
	{
		return "";
	}

	public void Stop(float fadeOutDuration)
	{
		m_Status = MontageStatus.Stop;
		m_fadeOutTick = fadeOutDuration;
		m_InternalPreExitEventArgs.montage = this;
		m_InternalPreExitEventArgs.exitDuration = fadeOutDuration;
		m_blackBoard.Transmit(PlayableEventType.MontageInternalPreExit, m_InternalPreExitEventArgs);
	}

	public override void OnReset()
	{
		if (m_handles != null)
		{
			for (int i = 0; i < m_handles.Length; i++)
			{
				m_handles[i].Dispose();
			}
			m_handles = null;
		}
		m_blackBoard = null;
		m_clips = null;
		m_clipCount = 0;
		m_weight = 0f;
		m_time = 0.0;
		m_prevTime = 0.0;
		m_fadeOutTick = 0f;
		m_speed = 0f;
		m_Status = MontageStatus.None;
		m_playableStatus = PlayableStatus.None;
		ClassManager.Free(m_InternalPreExitEventArgs);
		m_InternalPreExitEventArgs = null;
		Event.Clear();
		Event = null;
	}
}
