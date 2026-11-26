using Gameplay.Utility;
using Lens.Framework;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeAnimatorMode : IPlayableTransmit, IClass
{
	private enum BlendStatus
	{
		None,
		ToMontageBlend,
		ToControllerBlend
	}

	internal PlayableDataCenter blackBoard;

	internal RuntimeAnimatorController runtimeAnimatorController;

	internal RuntimeMontageMixer runtimMontageMixer;

	private AnimationMixerPlayable m_modeMixer;

	private float m_blendTime;

	private float m_blendTick;

	private BlendStatus m_currentBlendStatus;

	private const string RunBattle = "Run";

	private const string WalkBattle = "Walk";

	private const string RunWorld = "Run_World";

	private const string Engage = "Engage";

	private const string EngageF = "EngageF";

	private const string EngageB = "EngageB";

	public bool isUpdateWeight;

	private static ProfilerMarker PlayableAnimator_RebuildPlayable = new ProfilerMarker("PlayableAnimator_RebuildPlayable");

	private static ProfilerMarker PlayableAnimator_RuntimeAnimatorMode_UpdatePlayable = new ProfilerMarker("PlayableAnimator_RuntimeAnimatorMode_UpdatePlayable");

	private static ProfilerMarker PlayableAnimator_Evaluate = new ProfilerMarker("PlayableAnimator_Evaluate");

	private static ProfilerMarker RuntimeAnimatorMode_Rebind = new ProfilerMarker("RuntimeAnimatorMode_Rebind");

	public uint objIndex { get; set; }

	public int version { get; set; }

	public static RuntimeAnimatorMode New(PlayableDataCenter blackBoard)
	{
		RuntimeAnimatorMode runtimeAnimatorMode = ClassManager.Get<RuntimeAnimatorMode>();
		runtimeAnimatorMode.Initialize(blackBoard);
		return runtimeAnimatorMode;
	}

	public void Initialize(PlayableDataCenter blackBoard)
	{
		this.blackBoard = blackBoard;
		this.blackBoard.AddListener(PlayableEventType.MontageInternalPreExit, this);
		this.blackBoard.AddListener(PlayableEventType.MontageInternalEnter, this);
	}

	public void InitAnimator()
	{
		InitAnimatorParamHash();
		InitAnimatorController();
		InitAnimatorMontage();
		RebuildPlayable();
	}

	public void InitAnimatorParamHash()
	{
		AnimParamHash.SpeedRate = AnimParamHash.ToHash("SpeedRate");
		AnimParamHash.InputDirectionMagnitude = AnimParamHash.ToHash("InputDirectionMagnitude");
		AnimParamHash.RunTimeProperty = AnimParamHash.ToHash("RunTimeProperty");
		AnimParamHash.InputDir_X = AnimParamHash.ToHash("InputDir_X");
		AnimParamHash.InputDir_Y = AnimParamHash.ToHash("InputDir_Y");
		AnimParamHash.LookAt_X = AnimParamHash.ToHash("LookAt_X");
		AnimParamHash.LookAt_Y = AnimParamHash.ToHash("LookAt_Y");
		AnimParamHash.MoveDirZ = AnimParamHash.ToHash("MoveDirZ");
		AnimParamHash.MoveDirX = AnimParamHash.ToHash("MoveDirX");
		AnimParamHash.LocomotionX = AnimParamHash.ToHash("LocomotionX");
		AnimParamHash.LocomotionZ = AnimParamHash.ToHash("LocomotionZ");
		AnimParamHash.StraightAngle = AnimParamHash.ToHash("StraightAngle");
		AnimParamHash.HorizontalAxis = AnimParamHash.ToHash("HorizontalAxis");
		AnimParamHash.VerticalAxis = AnimParamHash.ToHash("VerticalAxis");
		AnimParamHash.RunSpeedRate = AnimParamHash.ToHash("RunSpeedRate");
		AnimParamHash.RiderSpeedRate = AnimParamHash.ToHash("RiderSpeedRate");
		AnimParamHash.HitProperty = AnimParamHash.ToHash("HitProperty");
		AnimParamHash.MoveDirection = AnimParamHash.ToHash("MoveDirection");
		AnimParamHash.LiftAngle = AnimParamHash.ToHash("LiftAngle");
		AnimParamHash.SlopAngle = AnimParamHash.ToHash("slopAngle");
		AnimParamHash.RotationRate = AnimParamHash.ToHash("RotationRate");
		AnimParamHash.InputDirEase_X = AnimParamHash.ToHash("InputDirEase_X");
		AnimParamHash.InputDirEase_Y = AnimParamHash.ToHash("InputDirEase_Y");
		AnimParamHash.LastUpVelocity = AnimParamHash.ToHash("LastUpVelocity");
		AnimParamHash.OnMount = AnimParamHash.ToHash("OnMount");
		AnimParamHash.LookAt = AnimParamHash.ToHash("LookAt");
		AnimParamHash.InputDir_XWithSpeedRate = AnimParamHash.ToHash("InputDir_XWithSpeedRate");
		AnimParamHash.InputDir_YWithSpeedRate = AnimParamHash.ToHash("InputDir_YWithSpeedRate");
		AnimParamHash.OnGround = AnimParamHash.ToHash("OnGround");
		AnimParamHash.CanMove = AnimParamHash.ToHash("CanMove");
		AnimParamHash.IsDead = AnimParamHash.ToHash("isDead");
		AnimParamHash.InBattle = AnimParamHash.ToHash("InBattle");
		AnimParamHash.Running = AnimParamHash.ToHash("Running");
		AnimParamHash.FastRunning = AnimParamHash.ToHash("FastRunning");
		AnimParamHash.CanGround = AnimParamHash.ToHash("CanGround");
		AnimParamHash.CanWaterSurface = AnimParamHash.ToHash("CanWaterSurface");
		AnimParamHash.CanAir = AnimParamHash.ToHash("CanAir");
		AnimParamHash.Breaking = AnimParamHash.ToHash("Breaking");
		AnimParamHash.Walk = AnimParamHash.ToHash("walk");
		AnimParamHash.Swim = AnimParamHash.ToHash("Swim");
		AnimParamHash.Turn = AnimParamHash.ToHash("Turn");
		AnimParamHash.Sprinting = AnimParamHash.ToHash("Sprinting");
		AnimParamHash.TankMode = AnimParamHash.ToHash("TankMode");
		AnimParamHash.Fondle = AnimParamHash.ToHash("Fondle");
		AnimParamHash.IgnoreMoveSlide = AnimParamHash.ToHash("IgnoreMoveSlide");
		AnimParamHash.Downing = AnimParamHash.ToHash("Downing");
		AnimParamHash.FastRun = AnimParamHash.ToHash("FastRun");
		AnimParamHash.Run = AnimParamHash.ToHash("Run");
		AnimParamHash.Flying = AnimParamHash.ToHash("Flying");
		AnimParamHash.Glide = AnimParamHash.ToHash("Glide");
		AnimParamHash.HookFly = AnimParamHash.ToHash("HookFly");
		AnimParamHash.Caress = AnimParamHash.ToHash("Caress");
		AnimParamHash.OverHurt = AnimParamHash.ToHash("OverHurt");
		AnimParamHash.Dismount = AnimParamHash.ToHash("Dismount");
		AnimParamHash.ObstacleCrossing = AnimParamHash.ToHash("ObstacleCrossing");
		AnimParamHash.ObstacleCrossingHighGround = AnimParamHash.ToHash("ObstacleCrossingHighGround");
		AnimParamHash.Fall = AnimParamHash.ToHash("Fall");
		AnimParamHash.FallHigh = AnimParamHash.ToHash("FallHigh");
		AnimParamHash.FastRunFall = AnimParamHash.ToHash("FastRunFall");
		AnimParamHash.Rescue = AnimParamHash.ToHash("Rescue");
		AnimParamHash.Fall_W = AnimParamHash.ToHash("Fall_W");
		AnimParamHash.Invite = AnimParamHash.ToHash("invite");
		AnimParamHash.IsKiboCatchAim = AnimParamHash.ToHash("IsKiboCatchAim");
		AnimParamHash.KiboCatchAimFall = AnimParamHash.ToHash("KiboCatchAimFall");
		AnimParamHash.CurrentMoveType = AnimParamHash.ToHash("CurrentMoveType");
		AnimParamHash.MoveStateEnum = AnimParamHash.ToHash("MoveStateEnum");
		AnimParamHash.LagTime = AnimParamHash.ToHash("LagTime");
		AnimParamHash.SkillLagTime = AnimParamHash.ToHash("SkillLagTime");
		AnimParamHash.LandOnType = AnimParamHash.ToHash("LandOnType");
		AnimParamHash.SocialActionId = AnimParamHash.ToHash("SocialActionId");
		AnimParamHash.WorldAct = AnimParamHash.ToHash("WorldAct");
		AnimParamHash.CaressPosIndex = AnimParamHash.ToHash("CaressPosIndex");
		AnimParamHash.CaressIndex = AnimParamHash.ToHash("CaressIndex");
		AnimParamHash.FlyVerticalDir = AnimParamHash.ToHash("FlyVerticalDir");
	}

	public void InitAnimatorController()
	{
		runtimeAnimatorController = RuntimeAnimatorController.New(blackBoard);
		if (blackBoard.defaultAnimatorController != null)
		{
			runtimeAnimatorController.SetDefaultAnimatorController();
			runtimeAnimatorController.OnStart();
			blackBoard.hasRunBattle = blackBoard.defaultAnimatorController.HasStateSpeed("Run");
			blackBoard.hasWalkBattle = blackBoard.defaultAnimatorController.HasStateSpeed("Walk");
			blackBoard.hasRunWorld = blackBoard.defaultAnimatorController.HasStateSpeed("Run_World");
			blackBoard.hasEngage = blackBoard.defaultAnimatorController.HasStateSpeed("Engage");
			blackBoard.hasEngageF = blackBoard.defaultAnimatorController.HasStateSpeed("EngageF");
			blackBoard.hasEngageB = blackBoard.defaultAnimatorController.HasStateSpeed("EngageB");
		}
	}

	public void InitAnimatorMontage()
	{
		runtimMontageMixer = RuntimeMontageMixer.New(blackBoard);
	}

	public void SetDefaultAnimatorController()
	{
		if (blackBoard.defaultAnimatorController != null)
		{
			runtimeAnimatorController.SetDefaultAnimatorController();
			runtimeAnimatorController.OnStart();
			blackBoard.hasRunBattle = blackBoard.defaultAnimatorController.HasStateSpeed("Run");
			blackBoard.hasWalkBattle = blackBoard.defaultAnimatorController.HasStateSpeed("Walk");
			blackBoard.hasRunWorld = blackBoard.defaultAnimatorController.HasStateSpeed("Run_World");
			blackBoard.hasEngage = blackBoard.defaultAnimatorController.HasStateSpeed("Engage");
			blackBoard.hasEngageF = blackBoard.defaultAnimatorController.HasStateSpeed("EngageF");
			blackBoard.hasEngageB = blackBoard.defaultAnimatorController.HasStateSpeed("EngageB");
			RebuildPlayable();
		}
	}

	public void ClearAnimatorController()
	{
		runtimeAnimatorController.DisconnectAllPlayable();
		runtimeAnimatorController.DestroyAllPlayable();
		runtimeAnimatorController.ClearRuntimeAnimatorController();
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_currentBlendStatus == BlendStatus.ToMontageBlend)
		{
			m_blendTick += deltaTime;
			if (m_blendTick >= m_blendTime)
			{
				m_blendTick = m_blendTime;
				m_currentBlendStatus = BlendStatus.None;
				runtimMontageMixer.weight = 1f;
				runtimeAnimatorController.weight = 0f;
				isUpdateWeight = true;
			}
			else
			{
				runtimMontageMixer.weight = Mathf.Clamp01(m_blendTick / m_blendTime);
				runtimeAnimatorController.weight = 1f - runtimMontageMixer.weight;
				isUpdateWeight = true;
			}
		}
		else if (m_currentBlendStatus == BlendStatus.ToControllerBlend)
		{
			m_blendTick -= deltaTime;
			if (m_blendTick <= 0f)
			{
				m_blendTick = 0f;
				m_currentBlendStatus = BlendStatus.None;
				runtimMontageMixer.weight = 0f;
				runtimeAnimatorController.weight = 1f;
				isUpdateWeight = true;
			}
			else
			{
				runtimMontageMixer.weight = Mathf.Clamp01(m_blendTick / m_blendTime);
				runtimeAnimatorController.weight = 1f - runtimMontageMixer.weight;
				isUpdateWeight = true;
			}
		}
		if (runtimeAnimatorController.running)
		{
			runtimeAnimatorController.OnUpdate(deltaTime);
		}
		if (runtimMontageMixer.running)
		{
			runtimMontageMixer.OnUpdate(deltaTime);
		}
	}

	public void ClearAnimator()
	{
		if (runtimeAnimatorController != null)
		{
			runtimeAnimatorController.DisconnectAllPlayable();
			runtimeAnimatorController.DestroyAllPlayable();
		}
		if (runtimMontageMixer != null)
		{
			runtimMontageMixer.DisconnectAllPlayable();
			runtimMontageMixer.DestroyAllPlayable();
		}
		m_modeMixer.Destroy();
	}

	internal Playable RebuildPlayable()
	{
		using (new ProfilerScope(PlayableAnimator_RebuildPlayable))
		{
			if (blackBoard.graph.IsValid())
			{
				blackBoard.graph.DestroyOutput(blackBoard.output);
				blackBoard.graph.Destroy();
			}
			blackBoard.animator.Rebind();
			blackBoard.graph = PlayableGraph.Create(blackBoard.graphName);
			blackBoard.graph.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			m_modeMixer = AnimationMixerPlayable.Create(blackBoard.graph, 2);
			m_modeMixer.ConnectInput(0, runtimeAnimatorController.RebuildPlayable(blackBoard.graph), 0, 1f);
			m_modeMixer.ConnectInput(1, runtimMontageMixer.RebuildPlayable(blackBoard.graph), 0, 0f);
			m_modeMixer.SetSpeed(0.0);
			blackBoard.output = AnimationPlayableOutput.Create(blackBoard.graph, blackBoard.graphName, blackBoard.animator);
			blackBoard.output.SetSourcePlayable(m_modeMixer);
			if (blackBoard.enable)
			{
				blackBoard.graph.Play();
				blackBoard.graph.Evaluate();
			}
			return m_modeMixer;
		}
	}

	internal void UpdatePlayable(bool isEvaluate)
	{
		using (new ProfilerScope(PlayableAnimator_RuntimeAnimatorMode_UpdatePlayable))
		{
			if (isUpdateWeight)
			{
				m_modeMixer.SetInputWeight(0, runtimeAnimatorController.weight);
				m_modeMixer.SetInputWeight(1, runtimMontageMixer.weight);
			}
			if (runtimeAnimatorController.running)
			{
				runtimeAnimatorController.UpdatePlayable(blackBoard.graph);
			}
			if (runtimMontageMixer.playableRunning)
			{
				runtimMontageMixer.UpdatePlayable(blackBoard.graph);
			}
			if (isEvaluate && blackBoard.graph.IsValid())
			{
				Evaluate();
			}
		}
	}

	public void OnReborn()
	{
		runtimeAnimatorController.OnReborn(blackBoard.defaultAnimatorController);
		runtimMontageMixer.OnReborn();
	}

	public void DestroyAllAnimationClipPlayable()
	{
		if (blackBoard.graph.IsValid() && blackBoard.output.IsOutputValid())
		{
			blackBoard.graph.DestroyOutput(blackBoard.output);
		}
	}

	public void Evaluate()
	{
		using (new ProfilerScope(PlayableAnimator_Evaluate))
		{
			blackBoard.graph.Evaluate();
		}
	}

	public Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		return runtimeAnimatorController.GetCurrentDeltaPosition(deltaTime, needIdentity) * runtimeAnimatorController.weight + runtimMontageMixer.GetCurrentDeltaPosition(deltaTime, needIdentity) * runtimMontageMixer.weight;
	}

	public Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		return runtimeAnimatorController.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity) * runtimeAnimatorController.weight + runtimMontageMixer.GetCurrentDeltaPosition(deltaTime, needIdentity) * runtimMontageMixer.weight;
	}

	public Vector3 GetDeltaPosition(float currentTime, float deltaTime, bool needIdentity)
	{
		return runtimeAnimatorController.GetDeltaPosition(currentTime, deltaTime, needIdentity) * runtimeAnimatorController.weight + runtimMontageMixer.GetDeltaPosition(currentTime, deltaTime, needIdentity) * runtimMontageMixer.weight;
	}

	public Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		return runtimeAnimatorController.GetCurrentDeltaVelocity(deltaTime, needIdentity) * runtimeAnimatorController.weight + runtimMontageMixer.GetCurrentDeltaVelocity(deltaTime, needIdentity) * runtimMontageMixer.weight;
	}

	public Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		return runtimeAnimatorController.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity) * runtimeAnimatorController.weight + runtimMontageMixer.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity) * runtimMontageMixer.weight;
	}

	public Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		return Quaternion.Lerp(Quaternion.identity, runtimeAnimatorController.GetCurrentDeltaRotation(deltaTime), runtimeAnimatorController.weight) * Quaternion.Lerp(Quaternion.identity, runtimMontageMixer.GetCurrentDeltaRotation(deltaTime), runtimMontageMixer.weight);
	}

	public Quaternion GetAccumulatedRootRotation()
	{
		return Quaternion.Lerp(Quaternion.identity, runtimeAnimatorController.GetAccumulatedRootRotation(), runtimeAnimatorController.weight);
	}

	public Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		return Quaternion.Lerp(Quaternion.identity, runtimeAnimatorController.GetCurrentDeltaRotation(offsetTime, deltaTime), runtimeAnimatorController.weight) * Quaternion.Lerp(Quaternion.identity, runtimMontageMixer.GetCurrentDeltaRotation(offsetTime, deltaTime), runtimMontageMixer.weight);
	}

	public float GetRootMotionAverageSpeed(bool ignoreWeight, bool ignoreSpeed)
	{
		return runtimeAnimatorController.GetRootMotionAverageSpeed(ignoreWeight, ignoreSpeed) * runtimeAnimatorController.weight + runtimMontageMixer.GetRootMotionAverageSpeed(ignoreWeight) * runtimMontageMixer.weight;
	}

	public void Rebind()
	{
		using (new ProfilerScope(RuntimeAnimatorMode_Rebind))
		{
			if (blackBoard.graph.IsValid())
			{
				if (blackBoard.output.IsOutputValid())
				{
					blackBoard.graph.DestroyOutput(blackBoard.output);
				}
				blackBoard.animator.Rebind();
				blackBoard.output = AnimationPlayableOutput.Create(blackBoard.graph, blackBoard.graphName, blackBoard.animator);
				blackBoard.output.SetSourcePlayable(m_modeMixer);
				blackBoard.ClearBoneHandles();
				Evaluate();
			}
		}
	}

	public void RebuildAllAnimationClipPlayable()
	{
		if (blackBoard.graph.IsValid())
		{
			blackBoard.output = AnimationPlayableOutput.Create(blackBoard.graph, blackBoard.graphName, blackBoard.animator);
			blackBoard.output.SetSourcePlayable(m_modeMixer);
		}
	}

	public void OnEnable()
	{
		blackBoard.enable = true;
		blackBoard.RebindBoneHandles();
		if (blackBoard.graph.IsValid() && !blackBoard.graph.IsPlaying())
		{
			blackBoard.graph.Play();
		}
		SetCtrlWeight(1f);
	}

	public void OnDisable()
	{
		blackBoard.enable = false;
		blackBoard.ClearBoneHandles();
		if (blackBoard.graph.IsValid() && blackBoard.graph.IsPlaying())
		{
			blackBoard.graph.Stop();
		}
		SetCtrlWeight(0f);
	}

	public void SetCtrlWeight(float weight)
	{
		if (blackBoard.output.IsOutputValid())
		{
			blackBoard.output.SetWeight(weight);
		}
	}

	public void OnReset()
	{
		ClassManager.Free(runtimeAnimatorController);
		runtimeAnimatorController = null;
		ClassManager.Free(runtimMontageMixer);
		runtimMontageMixer = null;
		blackBoard = null;
	}

	void IPlayableTransmit.OnTransmit(PlayableEventType eventType, PlayableEventArgs args)
	{
		switch (eventType)
		{
		case PlayableEventType.MontageInternalPreExit:
		{
			MontageInternalPreExitEventArgs e2 = args as MontageInternalPreExitEventArgs;
			m_currentBlendStatus = BlendStatus.ToControllerBlend;
			m_blendTime = e2.exitDuration;
			m_blendTick = runtimMontageMixer.weight * m_blendTime;
			break;
		}
		case PlayableEventType.MontageInternalEnter:
		{
			MontageInternalEnterEventArgs e = args as MontageInternalEnterEventArgs;
			m_currentBlendStatus = BlendStatus.ToMontageBlend;
			m_blendTime = e.enterDuration;
			m_blendTick = runtimMontageMixer.weight * m_blendTime;
			break;
		}
		}
	}
}
