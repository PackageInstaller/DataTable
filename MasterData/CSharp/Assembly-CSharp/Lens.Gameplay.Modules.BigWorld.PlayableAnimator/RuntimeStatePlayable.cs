using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public abstract class RuntimeStatePlayable : RuntimeState
{
	internal enum NewInternalStatusType
	{
		Exit,
		PrepExit,
		Enter,
		PrepEnter,
		Update
	}

	public new abstract int version { get; }

	public abstract bool isRunning { get; }

	public abstract bool isPlayableRunning { get; }

	public abstract bool isLooping { get; }

	public abstract float length { get; }

	public abstract float weight { get; }

	public abstract double normalizedTime { get; }

	public abstract double time { get; }

	public abstract double prevTime { get; }

	public abstract float speed { get; }

	public abstract State state { get; }

	public abstract PlayableStatus playableStatus { get; }

	public abstract RuntimeMotion runtimeMotion { get; }

	public abstract void OnEnter(float enterTime);

	public abstract void OnExit(float fadeOutDuration);

	public abstract void OnUpdate(float deltaTime, float weight);

	public abstract void SetWeight(float weight);

	public abstract void SetSpeed(float speed);

	public abstract void SetTime(double speed);

	public abstract Playable RebuildPlayable(PlayableGraph graph);

	public abstract Playable GetPlayable();

	public abstract void UpdatePlayable();

	public abstract void DisconnectPlayable();

	public abstract void DisconnectAllPlayable();

	public abstract void DestroyAllPlayable();

	public abstract Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity);

	public abstract Vector3 GetDeltaPosition(float time, float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity);

	public abstract Quaternion GetCurrentDeltaRotation(float deltaTime);

	public abstract Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime);

	public virtual Quaternion GetAccumulatedRootRotation()
	{
		return Quaternion.identity;
	}

	public abstract float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed);

	public new abstract void StartReady();

	public new abstract void StopReady();

	public abstract string DataStr();
}
