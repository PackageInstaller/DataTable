using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public abstract class RuntimeMontagePose
{
	public float weight { get; protected set; }

	public abstract bool ContainState(RuntimeStatePlayable state);

	public abstract void SetWeight(float weight);

	public abstract void OnExit();

	public abstract Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity);

	public abstract Vector3 GetDeltaPosition(float time, float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity);

	public abstract Quaternion GetCurrentDeltaRotation(float deltaTime);

	public abstract Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime);

	public abstract float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreAniSpeed);

	public abstract string DataStr();
}
