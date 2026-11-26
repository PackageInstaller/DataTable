using System.Collections.Generic;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public abstract class RuntimeMotion : IClass
{
	protected static List<string> s_matchClipNamesList = new List<string>();

	protected static List<PoseMatching.BlendCandidate> s_blendCandidateList = new List<PoseMatching.BlendCandidate>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected PlayableDataCenter blackBoard { get; set; }

	protected RuntimeAnimatorController runtimeAnimatorController { get; set; }

	public abstract bool isLooping { get; }

	public abstract float length { get; }

	public abstract float weight { get; }

	public abstract double normalizedTime { get; }

	public abstract double time { get; }

	public abstract float speed { get; }

	public abstract PlayableStatus playableStatus { get; }

	public abstract Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity);

	public abstract Vector3 GetDeltaPosition(float currentTime, float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity);

	public abstract Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity);

	public abstract Quaternion GetCurrentDeltaRotation(float deltaTime);

	public abstract Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime);

	public virtual Quaternion GetAccumulatedRootRotation()
	{
		return Quaternion.identity;
	}

	public abstract float GetRootMotionAverageSpeed(bool ignoreWeight);

	public abstract List<string> GetMatchClipNames();

	public abstract void Initialize(Motion motion, RuntimeAnimatorController controller);

	public abstract void OnPrepEnter(float weight, double enterTime);

	public abstract void OnEnter();

	public abstract void OnPrepExit();

	public abstract void OnExit();

	public abstract void SetTime(double time);

	public abstract void SetNormalizeTime(double normalizeTime);

	public abstract void SetWeight(float weight);

	public abstract void SetSpeed(float speed);

	public abstract void StartReady();

	public abstract void StopReady();

	public abstract void ChangeOverrideTypeId(int overrideTypeId);

	public virtual void OnReset()
	{
		blackBoard = null;
		runtimeAnimatorController = null;
	}

	public abstract void DestroyAllPlayable();

	public abstract void DisconnectPlayable();

	public abstract void DisconnectAllPlayable();

	public abstract Playable GetPlayable();

	public abstract Playable RebuildPlayable(PlayableGraph graph);

	public abstract void UpdatePlayable();
}
