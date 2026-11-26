using Lens.Framework;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeMontagePoseState : RuntimeStatePlayable
{
	private PlayableDataCenter m_blackBoard;

	private RuntimeMontagePose m_Pose;

	private RuntimeMontagePose m_CachePose;

	private RuntimeMontage m_MainState;

	private NewInternalStatusType m_Status;

	public double m_FadeOutTick;

	private int m_Version;

	private float m_weight;

	public override string stateName { get; }

	public override int version { get; }

	public override bool isRunning { get; }

	public override bool isPlayableRunning { get; }

	public override bool isLooping { get; }

	public override float length { get; }

	public override float weight { get; }

	public override double normalizedTime { get; }

	public override double time { get; }

	public override double prevTime { get; }

	public override float speed { get; }

	public override State state { get; }

	public override PlayableStatus playableStatus { get; }

	public override RuntimeMotion runtimeMotion { get; }

	public static RuntimeMontagePoseState New(PlayableDataCenter blackBoard)
	{
		RuntimeMontagePoseState runtimeMontagePoseState = ClassManager.Get<RuntimeMontagePoseState>();
		runtimeMontagePoseState.Initialize(blackBoard);
		return runtimeMontagePoseState;
	}

	public void Initialize(PlayableDataCenter blackBoard)
	{
		m_blackBoard = blackBoard;
		m_Version = 0;
	}

	public void Initialize(RuntimeMontage mainMontageState, RuntimeStatePlayable fromState, RuntimeStatePlayable toState)
	{
		if (mainMontageState != null)
		{
			RuntimeMontagePose pose = ((m_Pose == null) ? ((RuntimeMontagePose)RuntimeMontagePoseA.Get(fromState, toState)) : ((RuntimeMontagePose)RuntimeMontagePoseB.Get(toState, m_Pose)));
			m_MainState = mainMontageState;
			m_Pose = pose;
			m_Status = NewInternalStatusType.PrepEnter;
			m_Version++;
		}
	}

	public override void OnEnter(float enterTime)
	{
	}

	public override void OnExit(float fadeOutDuration)
	{
		if (isRunning)
		{
			m_FadeOutTick = fadeOutDuration;
			m_Status = ((fadeOutDuration > 0f) ? NewInternalStatusType.PrepExit : NewInternalStatusType.Exit);
			if (m_Status == NewInternalStatusType.Exit)
			{
				Exit();
			}
		}
	}

	private void Exit()
	{
		m_CachePose = m_Pose;
		m_Version++;
		m_Pose = null;
		m_CachePose.OnExit();
	}

	public override void OnUpdate(float deltaTime, float weight)
	{
		if (!isRunning)
		{
			return;
		}
		if (m_Status == NewInternalStatusType.PrepExit && (m_FadeOutTick -= deltaTime) <= 0.0)
		{
			m_Status = NewInternalStatusType.Exit;
			Exit();
			return;
		}
		SetWeight(weight);
		if (m_Status == NewInternalStatusType.PrepEnter)
		{
			m_Status = NewInternalStatusType.Enter;
		}
	}

	public override void SetWeight(float weight)
	{
		m_weight = weight;
		m_Pose?.SetWeight(weight);
	}

	public override void SetSpeed(float speed)
	{
	}

	public override void SetTime(double speed)
	{
	}

	public override Playable RebuildPlayable(PlayableGraph graph)
	{
		return default;
	}

	public override Playable GetPlayable()
	{
		return default;
	}

	public override void UpdatePlayable()
	{
	}

	public override void DisconnectPlayable()
	{
	}

	public override void DisconnectAllPlayable()
	{
	}

	public override void DestroyAllPlayable()
	{
	}

	public override Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		if (m_Pose != null)
		{
			return m_Pose.GetCurrentDeltaPosition(deltaTime, needIdentity);
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (m_Pose != null)
		{
			return m_Pose.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity);
		}
		return Vector3.zero;
	}

	public override Vector3 GetDeltaPosition(float time, float deltaTime, bool needIdentity)
	{
		if (m_Pose != null)
		{
			return m_Pose.GetDeltaPosition(time, deltaTime, needIdentity);
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		if (m_Pose != null)
		{
			return m_Pose.GetCurrentDeltaVelocity(deltaTime, needIdentity);
		}
		return Vector3.zero;
	}

	public override Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		if (m_Pose != null)
		{
			return m_Pose.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity);
		}
		return Vector3.zero;
	}

	public override Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		if (m_Pose != null)
		{
			return m_Pose.GetCurrentDeltaRotation(deltaTime);
		}
		return Quaternion.identity;
	}

	public override Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		if (m_Pose != null)
		{
			return m_Pose.GetCurrentDeltaRotation(offsetTime, deltaTime);
		}
		return Quaternion.identity;
	}

	public override float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed)
	{
		if (m_Pose != null)
		{
			return m_Pose.GetRootMotionAverageSpeed(ignoreWeight, ignoreAniSpeed);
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
}
