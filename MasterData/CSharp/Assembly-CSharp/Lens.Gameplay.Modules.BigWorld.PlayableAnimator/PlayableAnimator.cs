using System;
using System.Collections.Generic;
using System.Diagnostics;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Tools.TimelineExtensions.EntityShowUp;
using Unity.Profiling;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class PlayableAnimator : MonoBehaviour, IPlayableTransmit
{
	public enum UpdateMode
	{
		Normal,
		Manual,
		FixedUpdate,
		LateUpdate,
		SkillUpdate
	}

	public struct PlayableCurrentInfo
	{
		public bool isBlending;

		public string curState;

		public double curNormalizedTime;

		public float curWeight;

		public string preState;

		public double preNormalizedTime;

		public float preWeight;
	}

	[SerializeField]
	private float m_Speed = 1f;

	[SerializeField]
	private RootMotionController m_RootMotionController;

	private RuntimeAnimatorMode m_runtimeAnimatorMode;

	public Action freshBonesCallBack;

	[SerializeField]
	private bool m_ApplyRootMotion;

	[SerializeField]
	private AnimatorCullingMode m_CullingMode;

	private EnumSetter<AnimatorCullingMode, ECullingModeLayer> m_cullingModeSetter;

	[SerializeField]
	private UpdateMode m_UpdateMode;

	[SerializeField]
	private Avatar m_Avatar;

	private bool isInitAnimator;

	private bool m_useLod;

	public static float[] lodDistances = new float[4] { 10f, 50f, 150f, 300f };

	public static int[] lodFrameFrequencyCounts = new int[4] { 1, 2, 5, 10 };

	public int frameFrequencyCount = 1;

	[SerializeField]
	private int m_currentFrame;

	[SerializeField]
	private float m_deltaTime;

	private static ProfilerMarker PlayableAnimator_Update = new ProfilerMarker("PlayableAnimator_Update");

	private static ProfilerMarker PlayableAnimator_OnUpdate = new ProfilerMarker("PlayableAnimator_OnUpdate");

	private static ProfilerMarker PlayableAnimator_UpdatePlayable = new ProfilerMarker("PlayableAnimator_UpdatePlayable");

	public bool isOpenStackDebug;

	private EventListHandler<AnimationEventType> m_animationNotifyEvent = new EventListHandler<AnimationEventType>();

	private EventListHandler<int, StateNotifyType, string> m_StateNotifyEvent = new EventListHandler<int, StateNotifyType, string>();

	private static ProfilerMarker PlayableAnimator_OnTransmit = new ProfilerMarker("PlayableAnimator_OnTransmit");

	private static ProfilerMarker PlayableAnimator_OnTransmit_StateEnter = new ProfilerMarker("PlayableAnimator_OnTransmit_StateEnter");

	private static ProfilerMarker PlayableAnimator_OnTransmit_StatePreEnter = new ProfilerMarker("PlayableAnimator_OnTransmit_StatePreEnter");

	private static ProfilerMarker PlayableAnimator_OnTransmit_StatePreExit = new ProfilerMarker("PlayableAnimator_OnTransmit_StatePreExit");

	private static ProfilerMarker PlayableAnimator_OnTransmit_StateExit = new ProfilerMarker("PlayableAnimator_OnTransmit_StateExit");

	private static ProfilerMarker PlayableAnimator_OnTransmit_StateComplete = new ProfilerMarker("PlayableAnimator_OnTransmit_StateComplete");

	[SerializeField]
	private AnimatorController m_DefaultAnimatorController;

	private long m_controllerHash;

	private long m_entityId;

	internal List<ContinuousAniClip.AniState> allRuntimeContinuousClip = new List<ContinuousAniClip.AniState>();

	private AssetOperation[] m_handles;

	private AnimationClip[] m_clips;

	private static ProfilerMarker PlayableAnimator_SetBool_parameterName = new ProfilerMarker("PlayableAnimator_SetBool_parameterName");

	private static ProfilerMarker PlayableAnimator_SetBool_parameterNameHash = new ProfilerMarker("PlayableAnimator_SetBool_parameterNameHash");

	private static ProfilerMarker PlayableAnimator_SetInteger_parameterName = new ProfilerMarker("PlayableAnimator_SetInteger_parameterName");

	private static ProfilerMarker PlayableAnimator_SetInteger_parameterNameHash = new ProfilerMarker("PlayableAnimator_SetInteger_parameterNameHash");

	private static ProfilerMarker PlayableAnimator_SetFloat_parameterName = new ProfilerMarker("PlayableAnimator_SetFloat_parameterName");

	private static ProfilerMarker PlayableAnimator_SetFloat_parameterNameHash = new ProfilerMarker("PlayableAnimator_SetFloat_parameterNameHash");

	public Animator animator
	{
		get
		{
			if (isInitAnimator)
			{
				return blackBoard.animator;
			}
			return GetComponent<Animator>();
		}
	}

	public float speed
	{
		get
		{
			return m_Speed;
		}
		set
		{
			m_Speed = value;
		}
	}

	public RootMotionController rootMotionController
	{
		get
		{
			if (m_RootMotionController == null)
			{
				TryGetComponent<RootMotionController>(out m_RootMotionController);
			}
			return m_RootMotionController;
		}
		set
		{
			m_RootMotionController = value;
		}
	}

	public PlayableDataCenter blackBoard { get; set; }

	public bool lockState
	{
		get
		{
			return blackBoard.lockState;
		}
		set
		{
			blackBoard.lockState = value;
		}
	}

	public bool applyRootMotion
	{
		get
		{
			m_ApplyRootMotion = animator.applyRootMotion;
			return m_ApplyRootMotion;
		}
		set
		{
			m_ApplyRootMotion = value;
			animator.applyRootMotion = value;
			rootMotionController?.SetApplyRootMotion(value);
		}
	}

	private EnumSetter<AnimatorCullingMode, ECullingModeLayer> cullingModeSetter
	{
		get
		{
			if (m_cullingModeSetter == null)
			{
				m_cullingModeSetter = SetterStorage.GetEnumSetter<AnimatorCullingMode, ECullingModeLayer>(AnimatorCullingMode.AlwaysAnimate);
				m_cullingModeSetter.TryApply(m_CullingMode, ECullingModeLayer.Default);
				m_cullingModeSetter.onValueChanged += OnSetter_ValueChanged;
			}
			return m_cullingModeSetter;
		}
	}

	public AnimatorCullingMode cullingMode
	{
		get
		{
			if (animator != null)
			{
				m_CullingMode = animator.cullingMode;
			}
			return m_CullingMode;
		}
		set
		{
			SetCullingMode(value, ECullingModeLayer.Default);
		}
	}

	public UpdateMode updateMode
	{
		get
		{
			return m_UpdateMode;
		}
		set
		{
			m_UpdateMode = value;
		}
	}

	public Avatar avatar
	{
		get
		{
			m_Avatar = animator.avatar;
			return m_Avatar;
		}
		set
		{
			m_Avatar = value;
			animator.avatar = value;
		}
	}

	public bool useLod
	{
		get
		{
			return m_useLod;
		}
		set
		{
			m_useLod = value;
			if (!value)
			{
				frameFrequencyCount = 1;
			}
		}
	}

	public EventListHandler<AnimationEventType> animationNotifyEvent => m_animationNotifyEvent;

	public EventListHandler<int, StateNotifyType, string> stateNotify => m_StateNotifyEvent;

	public bool isRunning => enabled;

	public bool hasRunBattle => blackBoard.hasRunBattle;

	public bool hasWalkBattle => blackBoard.hasWalkBattle;

	public bool hasRunWorld => blackBoard.hasRunWorld;

	public bool useRunWorld
	{
		get
		{
			if (!blackBoard.isBattle)
			{
				return blackBoard.hasRunWorld;
			}
			return false;
		}
	}

	public bool HasEngage => blackBoard.hasEngage;

	public bool HasEngageF => blackBoard.hasEngageF;

	public bool HasEngageB => blackBoard.hasEngageB;

	public AnimatorController defaultAnimatorController
	{
		get
		{
			return m_DefaultAnimatorController;
		}
		set
		{
			if (Application.isPlaying)
			{
				if (!isInitAnimator)
				{
					InitAnimator();
				}
				m_DefaultAnimatorController = value;
				blackBoard.defaultAnimatorController = value;
				blackBoard.controllerHash = m_controllerHash;
				m_runtimeAnimatorMode.SetDefaultAnimatorController();
			}
			else
			{
				m_DefaultAnimatorController = value;
			}
		}
	}

	public RuntimeAnimatorController runtimeAnimatorController => m_runtimeAnimatorMode.runtimeAnimatorController;

	private RuntimeMontageMixer montageMixer => m_runtimeAnimatorMode.runtimMontageMixer;

	public void InitAnimator()
	{
		if (!isInitAnimator && Application.isPlaying)
		{
			isInitAnimator = true;
			System.Random random = new System.Random();
			m_currentFrame = random.Next(0, 100);
			blackBoard = ClassManager.Get<PlayableDataCenter>();
			blackBoard.isOpenStackDebug = isOpenStackDebug;
			blackBoard.biologyData = GetComponent<BiologyAvatar>();
			blackBoard.animator = GetComponent<Animator>();
			blackBoard.animator.cullingMode = m_CullingMode;
			blackBoard.defaultAnimatorController = defaultAnimatorController;
			blackBoard.graphName = "PlayableAnimator/" + name + "/" + GetInstanceID();
			blackBoard.Init();
			blackBoard.AddListener(PlayableEventType.StateEnter, this);
			blackBoard.AddListener(PlayableEventType.StatePreEnter, this);
			blackBoard.AddListener(PlayableEventType.StatePreExit, this);
			blackBoard.AddListener(PlayableEventType.StateExit, this);
			blackBoard.AddListener(PlayableEventType.StateComplete, this);
			m_runtimeAnimatorMode = RuntimeAnimatorMode.New(blackBoard);
			m_runtimeAnimatorMode.InitAnimator();
		}
	}

	public void ClearAnimator()
	{
		isInitAnimator = false;
		m_DefaultAnimatorController = null;
		if (blackBoard != null)
		{
			blackBoard.ClearAllListener();
		}
		if (m_runtimeAnimatorMode != null)
		{
			try
			{
				m_runtimeAnimatorMode.ClearAnimator();
			}
			catch (Exception ex)
			{
				MJLog.LogError("ClearAnimator runtimeAnimatorMode.ClearAnimator exception: {0}", ex.ToString(), ELogModule.Entity);
			}
			ClassManager.Free(m_runtimeAnimatorMode);
			m_runtimeAnimatorMode = null;
		}
		if (blackBoard != null)
		{
			ClassManager.Free(blackBoard);
			blackBoard = null;
		}
		if (m_cullingModeSetter != null)
		{
			SetterStorage.ReleaseSetter(m_cullingModeSetter);
			m_cullingModeSetter = null;
		}
	}

	public void SetOverrideTypeId(int overrideTypeId, bool refreshClip = false)
	{
		if (blackBoard != null && blackBoard.overrideTypeId != overrideTypeId)
		{
			blackBoard.overrideTypeId = overrideTypeId;
			if (refreshClip)
			{
				blackBoard.overrideTypeChangeHandles.Invoke(overrideTypeId);
			}
		}
	}

	public int GetOverrideTypeId()
	{
		return blackBoard.overrideTypeId;
	}

	public void DestroyAllAnimationClipPlayable()
	{
		if (isInitAnimator)
		{
			m_runtimeAnimatorMode.DestroyAllAnimationClipPlayable();
		}
	}

	public void RebuildAllAnimationClipPlayable()
	{
		if (isInitAnimator)
		{
			m_runtimeAnimatorMode.RebuildAllAnimationClipPlayable();
		}
	}

	private void OnSetter_ValueChanged(SetterData<AnimatorCullingMode, ECullingModeLayer> cur, SetterData<AnimatorCullingMode, ECullingModeLayer> pre)
	{
		m_CullingMode = cur.value;
		if ((bool)animator)
		{
			animator.cullingMode = cur.value;
		}
	}

	public void SetCullingMode(AnimatorCullingMode mode, ECullingModeLayer layer)
	{
		cullingModeSetter?.TryApply(mode, layer);
	}

	public void CancelCullingMode(ECullingModeLayer layer)
	{
		cullingModeSetter?.Cancel(layer);
	}

	protected virtual void Update()
	{
		UpdateStackDebug();
		if (useLod && SingletonMono<CameraManager>.isInstanced)
		{
			float num = Vector3.SqrMagnitude(transform.position - CameraManager.mainCamera.transform.position);
			for (int i = 0; i < lodDistances.Length; i++)
			{
				if (num <= lodDistances[i] * lodDistances[i])
				{
					frameFrequencyCount = lodFrameFrequencyCounts[i];
					break;
				}
			}
		}
		if (updateMode == UpdateMode.Normal)
		{
			Update(Time.deltaTime);
		}
	}

	public void OnUpdate(float deltaTime)
	{
		if (updateMode == UpdateMode.Manual)
		{
			Update(deltaTime);
		}
	}

	public virtual void Update(float deltaTime)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR)
		{
			return;
		}
		using (new ProfilerScope(PlayableAnimator_Update))
		{
			if (!isRunning)
			{
				return;
			}
			m_currentFrame++;
			m_currentFrame %= frameFrequencyCount;
			m_deltaTime += deltaTime;
			if (m_currentFrame != frameFrequencyCount - 1)
			{
				return;
			}
			using (new ProfilerScope(PlayableAnimator_OnUpdate))
			{
				m_runtimeAnimatorMode.OnUpdate(m_deltaTime * speed);
			}
		}
		m_deltaTime = 0f;
	}

	public void UpdatePlayable(bool withEvaluate = false)
	{
		if (isRunning)
		{
			using (new ProfilerScope(PlayableAnimator_UpdatePlayable))
			{
				m_runtimeAnimatorMode.UpdatePlayable(withEvaluate);
			}
			blackBoard.UpdateMotages();
			UpdateContinuous();
		}
	}

	public void Rebind()
	{
		if (isInitAnimator)
		{
			m_runtimeAnimatorMode.Rebind();
		}
	}

	public void Evaluate(float dt = 0f)
	{
		Update(dt);
		speed = 0f;
	}

	public void OnAnimationEvent(int animatorEventType)
	{
		m_animationNotifyEvent?.Invoke((AnimationEventType)animatorEventType);
	}

	protected virtual void Awake()
	{
		if (!SingletonManager<ClassManager>.isInstanced)
		{
			new ClassManager().Initialize();
		}
		InitAnimator();
	}

	protected virtual void Start()
	{
		Update(0f);
	}

	protected virtual void OnEnable()
	{
		if (isInitAnimator)
		{
			m_runtimeAnimatorMode.OnEnable();
			UpdateSource.AddAfterLastUpdateEventHandler(LastUpdate, "PlayableAnimator.LastUpdate");
		}
	}

	protected virtual void OnDisable()
	{
		if (isInitAnimator)
		{
			m_runtimeAnimatorMode.OnDisable();
			UpdateSource.RemoveAfterLastUpdateEventHandler(LastUpdate);
		}
	}

	private void LastUpdate()
	{
		UpdatePlayable();
	}

	private void FixedUpdate()
	{
		if (updateMode == UpdateMode.FixedUpdate)
		{
			Update(Time.fixedDeltaTime);
		}
	}

	private void LateUpdate()
	{
		if (updateMode == UpdateMode.LateUpdate)
		{
			Update(Time.deltaTime);
		}
		freshBonesCallBack?.Invoke();
	}

	protected virtual void OnDestroy()
	{
		m_StateNotifyEvent.Clear();
		m_animationNotifyEvent.Clear();
		ClearAnimator();
	}

	public Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity = true)
	{
		if (m_ApplyRootMotion)
		{
			return m_runtimeAnimatorMode.GetCurrentDeltaPosition(speed * deltaTime, needIdentity);
		}
		return Vector3.zero;
	}

	public Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity = true)
	{
		if (m_ApplyRootMotion)
		{
			return m_runtimeAnimatorMode.GetCurrentDeltaPosition(speed * offsetTime, speed * deltaTime, needIdentity);
		}
		return Vector3.zero;
	}

	public Vector3 GetDeltaPosition(ref float currentTime, float deltaTime, bool needIdentity = true)
	{
		if (m_ApplyRootMotion)
		{
			Vector3 deltaPosition = m_runtimeAnimatorMode.GetDeltaPosition(currentTime, speed * deltaTime, needIdentity);
			currentTime += speed * deltaTime;
			return deltaPosition;
		}
		return Vector3.zero;
	}

	public Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity = true)
	{
		if (m_ApplyRootMotion)
		{
			return m_runtimeAnimatorMode.GetCurrentDeltaPosition(speed * deltaTime, needIdentity) / deltaTime;
		}
		return Vector3.zero;
	}

	public Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity = true)
	{
		if (m_ApplyRootMotion)
		{
			return m_runtimeAnimatorMode.GetCurrentDeltaPosition(speed * offsetTime, speed * deltaTime, needIdentity) / deltaTime;
		}
		return Vector3.zero;
	}

	public Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		if (m_ApplyRootMotion)
		{
			return m_runtimeAnimatorMode.GetCurrentDeltaRotation(speed * deltaTime);
		}
		return Quaternion.identity;
	}

	public Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		if (m_ApplyRootMotion)
		{
			return m_runtimeAnimatorMode.GetCurrentDeltaRotation(speed * offsetTime, speed * deltaTime);
		}
		return Quaternion.identity;
	}

	public Quaternion GetAccumulatedRootRotation()
	{
		if (m_ApplyRootMotion)
		{
			return m_runtimeAnimatorMode.GetAccumulatedRootRotation();
		}
		return Quaternion.identity;
	}

	public float GetRootMotionAverageSpeed(bool ignoreWeight, bool ingoreAniSpeed = false)
	{
		if (m_ApplyRootMotion)
		{
			return m_runtimeAnimatorMode.GetRootMotionAverageSpeed(ignoreWeight, ingoreAniSpeed);
		}
		return 0f;
	}

	public void UpdateStackDebug()
	{
		if (blackBoard != null && isOpenStackDebug != blackBoard.isOpenStackDebug)
		{
			blackBoard.isOpenStackDebug = isOpenStackDebug;
		}
	}

	void IPlayableTransmit.OnTransmit(PlayableEventType eventType, PlayableEventArgs args)
	{
		using (new ProfilerScope(PlayableAnimator_OnTransmit))
		{
			StateNotifyEventArgs e = args as StateNotifyEventArgs;
			switch (eventType)
			{
			case PlayableEventType.StateEnter:
				using (new ProfilerScope(PlayableAnimator_OnTransmit_StateEnter))
				{
					m_StateNotifyEvent.Invoke(e.layerIndex, StateNotifyType.Enter, e.stateName);
					break;
				}
			case PlayableEventType.StatePreEnter:
				using (new ProfilerScope(PlayableAnimator_OnTransmit_StatePreEnter))
				{
					m_StateNotifyEvent.Invoke(e.layerIndex, StateNotifyType.PrepEnter, e.stateName);
					break;
				}
			case PlayableEventType.StatePreExit:
				using (new ProfilerScope(PlayableAnimator_OnTransmit_StatePreExit))
				{
					m_StateNotifyEvent.Invoke(e.layerIndex, StateNotifyType.PrepExit, e.stateName);
					break;
				}
			case PlayableEventType.StateExit:
				using (new ProfilerScope(PlayableAnimator_OnTransmit_StateExit))
				{
					m_StateNotifyEvent.Invoke(e.layerIndex, StateNotifyType.Exit, e.stateName);
					break;
				}
			case PlayableEventType.StateComplete:
				using (new ProfilerScope(PlayableAnimator_OnTransmit_StateComplete))
				{
					m_StateNotifyEvent.Invoke(e.layerIndex, StateNotifyType.Complete, e.stateName);
					break;
				}
			}
		}
	}

	public void SetControllerHash(long controllerHash)
	{
		m_controllerHash = controllerHash;
	}

	public void SetEntityId(long entityId)
	{
		m_entityId = entityId;
	}

	public void SetSkipPoseMatchingForNextEntry(bool skip)
	{
	}

	public float GetStateRootMotionSpeed(string stateName)
	{
		if (!isInitAnimator || blackBoard.defaultAnimatorController == null)
		{
			return 0f;
		}
		return blackBoard.defaultAnimatorController.GetStateSpeed(stateName, blackBoard.overrideTypeId);
	}

	public float GetStateRootMotionSpeed(int stateNameHash)
	{
		if (!isInitAnimator || blackBoard.defaultAnimatorController == null)
		{
			return 0f;
		}
		return blackBoard.defaultAnimatorController.GetStateSpeed(stateNameHash, blackBoard.overrideTypeId);
	}

	public bool HasStateRootMotionSpeed(string stateName)
	{
		if (!isInitAnimator || blackBoard.defaultAnimatorController == null)
		{
			return false;
		}
		return blackBoard.defaultAnimatorController.HasStateSpeed(stateName);
	}

	public bool HasStateRootMotionSpeed(int stateNameHash)
	{
		if (!isInitAnimator || blackBoard.defaultAnimatorController == null)
		{
			return false;
		}
		return blackBoard.defaultAnimatorController.HasStateSpeed(stateNameHash);
	}

	public void Play(string stateName, int layerIndex = -1, float normalizedTime = float.NegativeInfinity, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR || !isInitAnimator)
		{
			return;
		}
		using (new ProfilerScopeName("PlayableAnimator.Play(layerIndex)"))
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.Play,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.Play(stateName, layerIndex, normalizedTime, enablePoseMatching, checkSameState);
		}
	}

	public void Play(string stateName, string layerName, float normalizedTime = float.NegativeInfinity, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR || !isInitAnimator)
		{
			return;
		}
		using (new ProfilerScopeName("PlayableAnimator.Play(layerName)"))
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.Play,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.Play(stateName, layerName, normalizedTime, enablePoseMatching, checkSameState);
		}
	}

	public void PlayInFixedTime(string stateName, int layerIndex = -1, float fixedTime = float.NegativeInfinity, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR || !isInitAnimator)
		{
			return;
		}
		using (new ProfilerScopeName("PlayableAnimator.PlayInFixedTime(layerIndex)"))
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.PlayInFixedTime,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.PlayInFixedTime(stateName, layerIndex, fixedTime, enablePoseMatching, checkSameState);
		}
	}

	public void PlayInFixedTime(string stateName, string layerName, float fixedTime = float.NegativeInfinity, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR || !isInitAnimator)
		{
			return;
		}
		using (new ProfilerScopeName("PlayableAnimator.PlayInFixedTime(layerName)"))
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.PlayInFixedTime,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.PlayInFixedTime(stateName, layerName, fixedTime, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFade(string stateName, int layerIndex = -1, float normalizedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (Macro.ENABLE_PLAYABLE_ANIMATOR && isInitAnimator)
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.CrossFade,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.CrossFade(stateName, layerIndex, normalizedOffsetTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFade(string stateName, string layerName, float normalizedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (Macro.ENABLE_PLAYABLE_ANIMATOR && isInitAnimator)
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.CrossFade,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.CrossFade(stateName, layerName, normalizedOffsetTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFade(string stateName, float normalizedTransitionTime, int layerIndex = -1, float normalizedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (Macro.ENABLE_PLAYABLE_ANIMATOR && isInitAnimator)
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.CrossFadeWithTransition,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.CrossFade(stateName, normalizedTransitionTime, layerIndex, normalizedOffsetTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFade(string stateName, float normalizedTransitionTime, string layerName, float normalizedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (Macro.ENABLE_PLAYABLE_ANIMATOR && isInitAnimator)
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.CrossFadeWithTransition,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.CrossFade(stateName, normalizedTransitionTime, layerName, normalizedOffsetTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFadeInFixedTime(string stateName, int layerIndex = -1, float fixedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (Macro.ENABLE_PLAYABLE_ANIMATOR && isInitAnimator)
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.CrossFadeInFixedTime,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.CrossFadeInFixedTime(stateName, layerIndex, fixedOffsetTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFadeInFixedTime(string stateName, string layerName, float fixedOffsetTime = 0f, float dValue = 0f, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (Macro.ENABLE_PLAYABLE_ANIMATOR && isInitAnimator)
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.CrossFadeInFixedTime,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.CrossFadeInFixedTime(stateName, layerName, fixedOffsetTime, dValue, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFadeInFixedTime(string stateName, float fixedTransitionTime, int layerIndex = -1, float fixedOffsetTime = 0f, float dValue = 0f, TransitionInterruptionSource interruptionSource = TransitionInterruptionSource.None, bool enablePoseMatching = true, bool checkSameState = true)
	{
		if (Macro.ENABLE_PLAYABLE_ANIMATOR && isInitAnimator)
		{
			if (blackBoard.isOpenStackDebug)
			{
				NewAnimatorRecordData item = new NewAnimatorRecordData
				{
					timeStr = NewAnimatorRecordData.GetTimeStr(),
					frame = TimeManager.frameCount,
					recordType = EAnimatorRecordType.CrossFadeInFixedTimeWithTransition,
					sourceState = GetCurrentAnimatorStateInfo(0).name,
					targetState = stateName
				};
				StackTrace stackTrace = new StackTrace();
				item.stackTrace = stackTrace.ToString();
				blackBoard.animatorRecordDatas.Add(item);
			}
			runtimeAnimatorController?.CrossFadeInFixedTime(stateName, fixedTransitionTime, layerIndex, fixedOffsetTime, dValue, interruptionSource, enablePoseMatching, checkSameState);
		}
	}

	public void CrossFadeContinuous(ContinuousAniClip.AniState[] clips, int configId = 0)
	{
		allRuntimeContinuousClip.Clear();
		if (m_handles != null)
		{
			for (int i = 0; i < m_handles.Length; i++)
			{
				m_handles[i].Dispose();
			}
			m_handles = null;
		}
		m_clips = null;
		if (clips == null)
		{
			return;
		}
		allRuntimeContinuousClip.AddRange(clips);
		m_handles = new AssetOperation[clips.Length];
		m_clips = new AnimationClip[clips.Length];
		for (int j = 0; j < clips.Length; j++)
		{
			string aniState = allRuntimeContinuousClip.get_Item(j).aniState;
			if (!HasState(aniState))
			{
				string address = $"Assets/Arts/Character/Animation/Story/{configId}/Base/anim_{configId}@{aniState}.anim";
				m_handles[j] = AssetManager.Instance.LoadAssetSync<AnimationClip>(address, EAssetOperationModule.Battle);
				if (m_handles[j].Success)
				{
					m_clips[j] = m_handles[j].GetAsset<AnimationClip>();
				}
				AddState(aniState, m_clips[j]);
			}
		}
		CrossFade(allRuntimeContinuousClip.get_Item(0).aniState, allRuntimeContinuousClip.get_Item(0).blendInDuration);
	}

	public void UpdateContinuous()
	{
		int count = allRuntimeContinuousClip.Count;
		if (count == 0 || runtimeAnimatorController == null)
		{
			if (m_handles != null)
			{
				for (int i = 0; i < m_handles.Length; i++)
				{
					m_handles[i].Dispose();
				}
				m_handles = null;
			}
			m_clips = null;
		}
		else if ((double)allRuntimeContinuousClip.get_Item(0).exitNormalTime <= runtimeAnimatorController.GetCurrentNormalizedTime(0))
		{
			allRuntimeContinuousClip.RemoveAt(0);
			if (count > 1)
			{
				CrossFade(allRuntimeContinuousClip.get_Item(0).aniState, allRuntimeContinuousClip.get_Item(0).blendInDuration);
			}
		}
	}

	public bool AddState(string stateName, AnimationClip clip, int layerIndex = 0)
	{
		if (!isInitAnimator)
		{
			return false;
		}
		return runtimeAnimatorController.AddState(stateName, clip, layerIndex);
	}

	public bool AddState(string stateName, Motion motion, int layerIndex = 0)
	{
		if (!isInitAnimator)
		{
			return false;
		}
		return runtimeAnimatorController.AddState(stateName, motion, layerIndex);
	}

	public bool HasState(string stateName, int layerIndex = 0)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return false;
		}
		return runtimeAnimatorController.HasState(stateName, layerIndex);
	}

	public void SetStateSpeed(string stateName, float speed, int layerIndex = 0)
	{
		if (isInitAnimator)
		{
			runtimeAnimatorController?.SetStateSpeed(stateName, speed, layerIndex);
		}
	}

	public int GetLayerIndex(string layerName)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return -1;
		}
		return runtimeAnimatorController.GetLayerIndex(layerName);
	}

	public int GetRuntimeLayerIndex(string layerName)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return -1;
		}
		return runtimeAnimatorController.GetRuntimeLayerIndex(layerName);
	}

	public RuntimeAnimatorControllerLayer GetRuntimeLayer(int layerIndex)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return null;
		}
		return runtimeAnimatorController.GetRuntimeLayerByLayerIndex(layerIndex);
	}

	public float? GetAnimatorStateLength(string stateName, int layerIndex)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return null;
		}
		return runtimeAnimatorController.GetAnimatorStateLength(stateName, layerIndex);
	}

	public AnimatorStateInfo GetPreviousAnimatorStateInfo(int layerIndex)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return default;
		}
		return runtimeAnimatorController.GetPreviousStateInfo(layerIndex);
	}

	public AnimatorBlendStateInfo GetAnimatorBlendStateInfo(int layerIndex, string blendStateName)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return default;
		}
		return runtimeAnimatorController.GetBlendStateInfo(layerIndex, blendStateName);
	}

	public AnimatorStateInfo GetCurrentAnimatorStateInfoRef(int layerIndex, AnimatorStateInfo _info)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return _info;
		}
		return runtimeAnimatorController.GetCurrentStateInfoRef(layerIndex, _info);
	}

	public AnimatorStateInfo GetPreviousAnimatorStateInfoRef(int layerIndex, AnimatorStateInfo _info)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return _info;
		}
		return runtimeAnimatorController.GetPreviousStateInfoRef(layerIndex, _info);
	}

	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return default;
		}
		return runtimeAnimatorController.GetCurrentStateInfo(layerIndex);
	}

	public double GetCurrentStateNormalizedTime(int layerIndex)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return 0.0;
		}
		return runtimeAnimatorController.GetCurrentNormalizedTime(layerIndex);
	}

	public double GetPreStateNormalizedTime(int layerIndex)
	{
		if (!isInitAnimator)
		{
			return 0.0;
		}
		return runtimeAnimatorController.GetPreNormalizedTime(layerIndex);
	}

	public string GetCurrentStateName(int layerIndex)
	{
		if (!isInitAnimator)
		{
			return string.Empty;
		}
		return runtimeAnimatorController.GetCurrentName(layerIndex);
	}

	public string GetPreStateName(int layerIndex)
	{
		if (!isInitAnimator)
		{
			return string.Empty;
		}
		return runtimeAnimatorController.GetPreName(layerIndex);
	}

	public float GetCurrentStateWeight(int layerIndex)
	{
		if (!isInitAnimator)
		{
			return 0f;
		}
		return runtimeAnimatorController.GetCurrentWeight(layerIndex);
	}

	public float GetPreStateWeight(int layerIndex)
	{
		if (!isInitAnimator)
		{
			return 0f;
		}
		return runtimeAnimatorController.GetPreWeight(layerIndex);
	}

	public PlayableCurrentInfo GetCurrentPlayInfo()
	{
		PlayableCurrentInfo result = new PlayableCurrentInfo
		{
			curState = GetCurrentStateName(0),
			curNormalizedTime = GetCurrentStateNormalizedTime(0),
			curWeight = GetCurrentStateWeight(0),
			preState = GetPreStateName(0),
			preNormalizedTime = GetPreStateNormalizedTime(0),
			preWeight = GetPreStateWeight(0)
		};
		result.isBlending = result.preWeight > 0f;
		return result;
	}

	public void SetLayerWeight(int layerIndex, float weight)
	{
		if (isInitAnimator)
		{
			runtimeAnimatorController?.SetLayerWeight(layerIndex, weight);
		}
	}

	public void SetLayerSpeed(int layerIndex, float speed)
	{
		if (isInitAnimator)
		{
			runtimeAnimatorController?.SetRuntimeLayerSpeed(layerIndex, speed);
		}
	}

	public bool GetBool(int nameHash)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR)
		{
			return false;
		}
		return blackBoard.GetBool(nameHash);
	}

	public int GetInteger(int nameHash)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR)
		{
			return 0;
		}
		return blackBoard.GetInteger(nameHash);
	}

	public float GetFloat(int nameHash)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR)
		{
			return 0f;
		}
		return blackBoard.GetFloat(nameHash);
	}

	public void SetBool(int parameterName, bool value)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR)
		{
			return;
		}
		using (new ProfilerScope(PlayableAnimator_SetBool_parameterNameHash))
		{
			blackBoard?.SetBool(parameterName, value);
		}
	}

	public void SetInteger(int nameHash, int value)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR)
		{
			return;
		}
		using (new ProfilerScope(PlayableAnimator_SetInteger_parameterNameHash))
		{
			if (isInitAnimator && blackBoard.HasIntegerParameter(nameHash))
			{
				blackBoard.SetInteger(nameHash, value);
			}
		}
	}

	public void SetFloat(int parameterName, float value)
	{
		if (!Macro.ENABLE_PLAYABLE_ANIMATOR)
		{
			return;
		}
		using (new ProfilerScope(PlayableAnimator_SetFloat_parameterNameHash))
		{
			if (isInitAnimator && blackBoard.HasFloatParameter(parameterName))
			{
				blackBoard.SetFloat(parameterName, value);
			}
		}
	}

	public float? GetStateLength(string stateName, int layerIndex = 0)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return null;
		}
		return runtimeAnimatorController.GetAnimatorStateLength(stateName, layerIndex);
	}

	public RuntimeStateMotion GetState(string stateName, int layerIndex = 0)
	{
		if (!isInitAnimator || !runtimeAnimatorController.running)
		{
			return null;
		}
		return runtimeAnimatorController.GetState(stateName, layerIndex);
	}

	public void OnReborn()
	{
		m_runtimeAnimatorMode.OnReborn();
	}

	public RuntimeMontageState CreateMontage(string[] clipPaths, RootMotion rootMotion = null)
	{
		RuntimeMontage runtimeMontage = RuntimeMontage.New(clipPaths, blackBoard, rootMotion);
		blackBoard.allRuntimeMotage.Add(runtimeMontage);
		return new RuntimeMontageState(runtimeMontage);
	}

	public RuntimeMontageState CreateMontage(AnimationClip[] clips, RootMotion rootMotion = null)
	{
		RuntimeMontage runtimeMontage = RuntimeMontage.New(clips, blackBoard, rootMotion);
		blackBoard.allRuntimeMotage.Add(runtimeMontage);
		return new RuntimeMontageState(runtimeMontage);
	}

	public void PlayMontage(RuntimeMontageState state, float enterNormalOffsetTime = 0f, bool autoExit = false, float exitTime = 0.75f, float exitDuration = 0.25f)
	{
		if (state.IsValid())
		{
			montageMixer.Play(state.montageState, enterNormalOffsetTime, autoExit, exitTime, exitDuration);
		}
	}

	public RuntimeMontageState PlayMontage(string[] clipPaths, RootMotion rootMotion = null, float enterNormalOffsetTime = 0f, bool autoExit = false, float exitTime = 0.75f, float exitDuration = 0.25f)
	{
		RuntimeMontage runtimeMontage = RuntimeMontage.New(clipPaths, blackBoard, rootMotion);
		blackBoard.allRuntimeMotage.Add(runtimeMontage);
		montageMixer.Play(runtimeMontage, enterNormalOffsetTime, autoExit, exitTime, exitDuration);
		return new RuntimeMontageState(runtimeMontage);
	}

	public RuntimeMontageState PlayMontage(AnimationClip[] clips, RootMotion rootMotion = null, float enterNormalOffsetTime = 0f, bool autoExit = false, float exitTime = 0.75f, float exitDuration = 0.25f)
	{
		RuntimeMontage runtimeMontage = RuntimeMontage.New(clips, blackBoard, rootMotion);
		blackBoard.allRuntimeMotage.Add(runtimeMontage);
		montageMixer.Play(runtimeMontage, enterNormalOffsetTime, autoExit, exitTime, exitDuration);
		return new RuntimeMontageState(runtimeMontage);
	}

	public void CrossFadeMontage(RuntimeMontageState state, float enterNormalOffsetTime = 0f, float enterDuration = 0.25f, bool autoExit = false, float exitNormalTime = 0.75f, float exitDuration = 0.25f)
	{
		if (state.IsValid())
		{
			montageMixer.CrossFade(state.montageState, enterNormalOffsetTime, enterDuration, autoExit, exitNormalTime, exitDuration);
		}
	}

	public RuntimeMontageState CrossFadeMontage(string[] clipPaths, RootMotion rootMotion = null, float enterNormalOffsetTime = 0f, float enterDuration = 0.25f, bool autoExit = false, float exitTime = 0.75f, float exitDuration = 0.25f)
	{
		RuntimeMontage runtimeMontage = RuntimeMontage.New(clipPaths, blackBoard, rootMotion);
		blackBoard.allRuntimeMotage.Add(runtimeMontage);
		montageMixer.CrossFade(runtimeMontage, enterNormalOffsetTime, enterDuration, autoExit, exitTime, exitDuration);
		return new RuntimeMontageState(runtimeMontage);
	}

	public RuntimeMontageState CrossFadeMontage(AnimationClip[] clips, RootMotion rootMotion = null, float enterNormalOffsetTime = 0f, float enterDuration = 0.25f, bool autoExit = false, float exitTime = 0.75f, float exitDuration = 0.25f)
	{
		RuntimeMontage runtimeMontage = RuntimeMontage.New(clips, blackBoard, rootMotion);
		blackBoard.allRuntimeMotage.Add(runtimeMontage);
		montageMixer.CrossFade(runtimeMontage, enterNormalOffsetTime, enterDuration, autoExit, exitTime, exitDuration);
		return new RuntimeMontageState(runtimeMontage);
	}
}
