using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Gameplay.Modules.Story.Runtime.Timeline.Character.Config;
using Lens.Framework;
using Lens.Framework.Animancer;
using TaggedAlloc;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[ExecuteInEditMode]
public class StoryCharacterAnimationControl : MonoBehaviour
{
	public enum EAniLayer
	{
		BaseLayer = 0,
		BaseOverrideLayer = 1,
		BlendAdditiveLayer = 2,
		LowerBodyLayer = 6,
		ExpressionClipLayer = 9,
		MouthClipLayer = 10,
		BlendShapeHideEyesClipLayer = 11,
		BlendShapeHideMouthClipLayer = 12,
		BothHandLayer = 13,
		LeftHandLayer = 14,
		RightHandLayer = 15,
		DefaultMaxClipCnt = 16
	}

	private struct DestroyNonPlayingStateParam
	{
		internal int layerIndex;

		internal AnimancerState exceptState;

		internal bool destroyFirst;

		internal float executeTime;
	}

	public enum EBlendType
	{
		None,
		BlendTimeDefault,
		BlendTimeSlowly
	}

	internal struct BlendShapeValue
	{
		public float value;

		public EBlendType blendType;

		public bool autoReset;

		public bool forcedCrossfade;

		public bool ignoreMinValue;

		public float easyDuration;
	}

	internal struct BlendShapeRecord
	{
		public float lastValue;

		public float lastOutputValue;

		public float blendTimeElapsed;
	}

	internal enum EPropertySetType
	{
		None,
		Override,
		Offset
	}

	internal struct TransformValue
	{
		public Vector3 pos;

		public EPropertySetType setTypeX;

		public EPropertySetType setTypeY;

		public EPropertySetType setTypeZ;
	}

	internal struct CustomStoryAnimationJob : IAnimationJob
	{
		internal NativeArray<float> speedMultiples;

		internal NativeArray<float> blendShapeMinValues;

		internal NativeArray<PropertyStreamHandle> blendShapeHandles;

		internal NativeArray<BlendShapeValue> blendShapeValues;

		internal NativeArray<BlendShapeRecord> blendShapeRecords;

		public void ProcessAnimation(AnimationStream stream)
		{
			int length = blendShapeHandles.Length;
			for (int i = 0; i < length; i++)
			{
				BlendShapeValue blendShapeValue = blendShapeValues.get_Item(i);
				BlendShapeRecord value = blendShapeRecords.get_Item(i);
				float a = blendShapeMinValues.get_Item(i);
				if (blendShapeValue.ignoreMinValue)
				{
					a = 0f;
				}
				float num = 0f;
				try
				{
					PropertyStreamHandle propertyStreamHandle = blendShapeHandles.get_Item(i);
					if (propertyStreamHandle.GetReadMask(stream))
					{
						num = propertyStreamHandle.GetFloat(stream);
					}
				}
				catch (Exception)
				{
					continue;
				}
				float lastOutputValue = value.lastOutputValue;
				float lastValue = value.lastValue;
				if (blendShapeValue.autoReset && num > 0f)
				{
					blendShapeValue.autoReset = false;
					blendShapeValue.value = -1f;
				}
				value.lastValue = blendShapeValue.value;
				float num2 = 0f;
				num2 = ((!(blendShapeValue.value >= 0f)) ? Mathf.Max(a, num) : blendShapeValue.value);
				if (blendShapeValue.blendType == EBlendType.None)
				{
					value.blendTimeElapsed = -1f;
				}
				else
				{
					float num3 = value.blendTimeElapsed;
					if ((lastValue < 0f && blendShapeValue.value >= 0f) || (lastValue >= 0f && blendShapeValue.value < 0f))
					{
						num3 = 0f;
					}
					if (blendShapeValue.forcedCrossfade)
					{
						num3 = 0f;
						blendShapeValue.forcedCrossfade = false;
					}
					if (num3 >= 0f)
					{
						num3 += stream.deltaTime * speedMultiples.get_Item(0);
						float num4;
						if (blendShapeValue.easyDuration >= 0f)
						{
							num4 = ((blendShapeValue.easyDuration > 0f) ? blendShapeValue.easyDuration : 0.2f);
						}
						else
						{
							num4 = 0.1f;
							if (blendShapeValue.blendType == EBlendType.BlendTimeDefault)
							{
								num4 = 0.15f;
							}
							else if (blendShapeValue.blendType == EBlendType.BlendTimeSlowly)
							{
								num4 = 0.25f;
							}
						}
						float t = Mathf.Clamp01(num3 / num4);
						num2 = Mathf.Lerp(lastOutputValue, num2, t);
						if (num3 >= num4)
						{
							num3 = -1f;
						}
					}
					value.blendTimeElapsed = num3;
				}
				blendShapeHandles.get_Item(i).SetFloat(stream, num2);
				value.lastOutputValue = num2;
				blendShapeRecords.set_Item(i, value);
			}
		}

		public void ProcessRootMotion(AnimationStream stream)
		{
		}
	}

	private struct BlendShapeCarry
	{
		public BlendShapeValue value;

		public BlendShapeRecord record;
	}

	internal struct ScaleValue
	{
		public Vector3 scale;

		public bool isEnabled;
	}

	public enum EEyeOffsetReason
	{
		None,
		BlinkEye,
		EyeLookAtClip
	}

	internal struct CustomEyeAnimationJob : IAnimationJob
	{
		internal NativeArray<TransformValue> transformEyeValues;

		internal NativeArray<TransformStreamHandle> transformEyeHandles;

		internal NativeArray<TransformStreamHandle> transformEyeA02Handles;

		internal NativeArray<ScaleValue> transformEyeA02Scales;

		public void ProcessAnimation(AnimationStream stream)
		{
			if (transformEyeValues.IsCreated && transformEyeHandles.IsCreated)
			{
				int length = transformEyeHandles.Length;
				for (int i = 0; i < length; i++)
				{
					if (transformEyeHandles.get_Item(i).IsValid(stream))
					{
						SetTransformValue(transformEyeHandles.get_Item(i), transformEyeValues.get_Item(i), stream);
					}
				}
			}
			if (!transformEyeA02Handles.IsCreated || !transformEyeA02Scales.IsCreated)
			{
				return;
			}
			for (int j = 0; j < transformEyeA02Handles.Length; j++)
			{
				if (transformEyeA02Handles.get_Item(j).IsValid(stream))
				{
					ScaleValue scaleValue = transformEyeA02Scales.get_Item(j);
					if (scaleValue.isEnabled)
					{
						transformEyeA02Handles.get_Item(j).SetLocalScale(stream, scaleValue.scale);
					}
				}
			}
		}

		public void ProcessRootMotion(AnimationStream stream)
		{
		}
	}

	[Serializable]
	public class BlendShapeMinValue
	{
		public string blendShapeName;

		public float minValue;
	}

	public class BlendShapeData : IClass
	{
		public SkinnedMeshRenderer renderer;

		public int index;

		public int handleIndex;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			renderer = null;
			index = 0;
			handleIndex = 0;
		}
	}

	public enum BlendShapeSource
	{
		Expression,
		MouthShape,
		LookAt,
		Emoji,
		Preview
	}

	public class BlendShapeSourceData
	{
		public float value;

		public bool autoReset;

		public bool forcedCrossFade;

		public EBlendType blendType;

		public bool ignoreMinValue;

		public float easyDuration;
	}

	public static EAniLayer s_SpecialAnimationLayer = EAniLayer.LowerBodyLayer;

	private List<DestroyNonPlayingStateParam> m_DestroyNonPlayingStateParams = new List<DestroyNonPlayingStateParam>();

	[Header("默认播放的片段")]
	public List<AnimationClip> DefaultClips = new List<AnimationClip>();

	public AnimancerComponent PlayableAnimancer;

	public CharacterActor CharacterActor;

	public float curFadeTime;

	private Animator m_Animator;

	private static readonly MethodInfo s_RebindNoDefault = typeof(Animator).GetMethod("Rebind", BindingFlags.Instance | BindingFlags.NonPublic, null, new Type[1] { typeof(bool) }, null);

	private static readonly object[] s_RebindArgs = new object[1] { false };

	private static bool s_RebindUnavailableLogged;

	private bool m_isInit;

	private bool m_isPlayIdle;

	private Dictionary<int, bool> m_clipToAutoIdle = new Dictionary<int, bool>();

	private bool IsEndEventTrigger;

	private AssetOperation m_EmptyClipHandle;

	private AnimationClip m_EnemyClip;

	private bool m_IsDestroy;

	private AvatarMask m_BothHandMask;

	private AvatarMask m_LeftHandMask;

	private AvatarMask m_RightHandMask;

	private bool m_IsHandMasksInit;

	private const string SKELETON_ROOT_NAME = "Global";

	private static readonly List<string> m_LeftHandPaths = new List<string>
	{
		"Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandWeapon", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger01_01", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger01_01/LeftHandFinger01_02", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger01_01/LeftHandFinger01_02/LeftHandFinger01_03", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger02_01", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger02_01/LeftHandFinger02_02", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger02_01/LeftHandFinger02_02/LeftHandFinger02_03", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger03_01", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger03_01/LeftHandFinger03_02",
		"Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger03_01/LeftHandFinger03_02/LeftHandFinger03_03", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger04_01", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger04_01/LeftHandFinger04_02", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger04_01/LeftHandFinger04_02/LeftHandFinger04_03", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger05_01", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger05_01/LeftHandFinger05_02", "Global/Hips/LowerBack/Spine/Spine1/LeftShoulder/LeftArm/LeftForeArm/LeftHand/LeftHandFinger05_01/LeftHandFinger05_02/LeftHandFinger05_03"
	};

	private static readonly List<string> m_RightHandPaths = new List<string>
	{
		"Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandWeapon", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger01_01", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger01_01/RightHandFinger01_02", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger01_01/RightHandFinger01_02/RightHandFinger01_03", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger02_01", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger02_01/RightHandFinger02_02", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger02_01/RightHandFinger02_02/RightHandFinger02_03", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger03_01", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger03_01/RightHandFinger03_02",
		"Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger03_01/RightHandFinger03_02/RightHandFinger03_03", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger04_01", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger04_01/RightHandFinger04_02", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger04_01/RightHandFinger04_02/RightHandFinger04_03", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger05_01", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger05_01/RightHandFinger05_02", "Global/Hips/LowerBack/Spine/Spine1/RightShoulder/RightArm/RightForeArm/RightHand/RightHandFinger05_01/RightHandFinger05_02/RightHandFinger05_03"
	};

	private bool m_IsInitCustomPlayable;

	private CustomStoryAnimationJob m_AnimationJob;

	private AnimationScriptPlayable m_AnimationJobPlayable;

	private NativeArray<float> m_SpeedMultiples;

	private NativeArray<float> m_BlendShapeMinValues;

	private NativeArray<PropertyStreamHandle> m_BlendShapeHandles;

	private NativeArray<BlendShapeValue> m_BlendShapeValues;

	private NativeArray<BlendShapeRecord> m_BlendShapeRecords;

	private bool m_IsBindStream;

	private readonly Dictionary<string, BlendShapeCarry> m_BlendShapeCarryOver = new Dictionary<string, BlendShapeCarry>();

	private const string LEFT_EYE_BONE_NAME = "LeftHeadEyeA01";

	private const string RIGHT_EYE_BONE_NAME = "RightHeadEyeA01";

	private const string LEFT_EYE_BONE_A02_NAME = "LeftHeadEyeA02";

	private const string RIGHT_EYE_BONE_A02_NAME = "RightHeadEyeA02";

	private CustomEyeAnimationJob m_EyeAnimationJob;

	private AnimationScriptPlayable m_EyeAnimationJobPlayable;

	private NativeArray<TransformValue> m_TransformEyeValues;

	private NativeArray<TransformStreamHandle> m_TransformEyeHandles;

	private NativeArray<TransformStreamHandle> m_TransformEyeA02Handles;

	private NativeArray<ScaleValue> m_TransformEyeA02Scales;

	private Transform m_LeftEye;

	private Transform m_RightEye;

	private Transform m_LeftEyeA02;

	private Transform m_RightEyeA02;

	private EEyeOffsetReason m_EEyeOffsetReason;

	private bool m_HasEyeCarryOver;

	private TransformValue m_EyeValueCarry0;

	private TransformValue m_EyeValueCarry1;

	private ScaleValue m_EyeA02ScaleCarry0;

	private ScaleValue m_EyeA02ScaleCarry1;

	private SkinnedMeshRenderer m_mesh_eyebrow;

	private SkinnedMeshRenderer m_mesh_eyelash;

	private SkinnedMeshRenderer m_mesh_mouth;

	private SkinnedMeshRenderer m_mesh_head;

	private SkinnedMeshRenderer m_mesh_body01;

	private SkinnedMeshRenderer m_mesh_body09;

	private Dictionary<string, BlendShapeData> m_BlendShapeDatas = new Dictionary<string, BlendShapeData>();

	[SerializeField]
	private List<BlendShapeMinValue> m_EditorBlendShapeMinValues = new List<BlendShapeMinValue>();

	private static readonly Dictionary<BlendShapeSource, int> s_DefaultPriority = new Dictionary<BlendShapeSource, int>
	{
		{
			BlendShapeSource.MouthShape,
			50
		},
		{
			BlendShapeSource.Expression,
			100
		},
		{
			BlendShapeSource.LookAt,
			150
		},
		{
			BlendShapeSource.Emoji,
			200
		},
		{
			BlendShapeSource.Preview,
			10000
		}
	};

	private static readonly Dictionary<string, BlendShapeSource> s_SpecialPriority = new Dictionary<string, BlendShapeSource>
	{
		{
			"mouth_a",
			BlendShapeSource.MouthShape
		},
		{
			"mouth_i",
			BlendShapeSource.MouthShape
		},
		{
			"mouth_o",
			BlendShapeSource.MouthShape
		}
	};

	private Dictionary<string, Dictionary<BlendShapeSource, BlendShapeSourceData>> m_BlendShapeMultiSourceValues = new Dictionary<string, Dictionary<BlendShapeSource, BlendShapeSourceData>>();

	private Dictionary<string, float> m_BlendShapeReleaseDurations = new Dictionary<string, float>();

	public bool IsV3Model => true;

	public AnimationClip emptyClip
	{
		get
		{
			if (m_EnemyClip == null)
			{
				m_EnemyClip = StoryRuntimeHelper.GetAsset<AnimationClip>("Config/StoryData/anim_empty.anim", out m_EmptyClipHandle);
			}
			return m_EnemyClip;
		}
	}

	public void Init()
	{
		if (m_isInit)
		{
			return;
		}
		if (CharacterActor == null)
		{
			CharacterActor = gameObject.GetComponentInChildren<CharacterActor>(includeInactive: true);
		}
		if (CharacterActor == null || CharacterActor.assetReference == null)
		{
			return;
		}
		if (!CharacterActor.IsLoadCompleted)
		{
			CharacterActor.RemoveLoadCompleteAction(OnCharacterActorLoadComplete_Init);
			CharacterActor.AddLoadCompleteAction(OnCharacterActorLoadComplete_Init);
			return;
		}
		if (PlayableAnimancer == null)
		{
			PlayableAnimancer = gameObject.GetComponentInChildren<AnimancerComponent>(includeInactive: true);
		}
		if (PlayableAnimancer != null)
		{
			PlayableAnimancer.ActionOnDisable = AnimancerComponent.DisableAction.Pause;
			PlayableAnimancer.Layers.Capacity = 16;
			if (m_Animator == null)
			{
				if (CharacterActor.GetEntityGo != null)
				{
					m_Animator = CharacterActor.GetEntityGo.GetComponentInChildren<Animator>(includeInactive: true);
				}
				if (m_Animator != null)
				{
					m_Animator.writeDefaultValuesOnDisable = true;
				}
			}
			_ = DefaultClips.Count;
			BindBlendShapes();
			m_isInit = true;
			PlayIdle();
		}
		else
		{
			StoryLog.LogWarning("未配置动画组件" + gameObject.name);
		}
	}

	public void BindBlendShapes(bool clear = false)
	{
		BindBlendShapes(clear, rebindAnimator: false);
	}

	public void RebindAfterLodChange()
	{
		if (m_isInit && !m_IsDestroy)
		{
			BindBlendShapes(clear: true, rebindAnimator: true);
		}
	}

	private void BindBlendShapes(bool clear, bool rebindAnimator)
	{
		if (clear)
		{
			CaptureBlendShapeState();
			CaptureEyeState();
			DisposeCustomAnimationPlayable();
			DisposeCustomAnimationPlayable_Eye();
		}
		if (rebindAnimator)
		{
			RebindAnimatorWithoutDefaultValues();
		}
		InitBlendShape();
		InitCustomAnimationPlayable();
		InitCustomAnimationPlayable_Eye();
		ClearBlendShapeCarryOver();
		ClearEyeCarryOver();
	}

	private void RebindAnimatorWithoutDefaultValues()
	{
		if (!m_Animator || !m_Animator.isActiveAndEnabled)
		{
			return;
		}
		if (s_RebindNoDefault == null)
		{
			if (!s_RebindUnavailableLogged)
			{
				s_RebindUnavailableLogged = true;
				MJLog.LogError("[剧情LOD] Animator.Rebind(false) 反射入口不可用", ELogModule.Story);
			}
		}
		else
		{
			s_RebindNoDefault.Invoke(m_Animator, s_RebindArgs);
		}
	}

	private void OnCharacterActorLoadComplete_Init()
	{
		CharacterActor?.RemoveLoadCompleteAction(OnCharacterActorLoadComplete_Init);
		Init();
	}

	public void ClearInitTag()
	{
		PlayableAnimancer = null;
		CharacterActor = null;
		m_Animator = null;
		m_isInit = false;
		m_IsInitCustomPlayable = false;
	}

	private void OnAnimEnd(int clipHash, int layerIndex)
	{
		if (Application.isPlaying && (clipHash == 0 || !m_clipToAutoIdle.TryGetValue(clipHash, out var value) || value) && layerIndex == 0 && !m_isPlayIdle)
		{
			m_isPlayIdle = true;
			PlayFade(DefaultClips);
		}
	}

	public void ResetAutoIdle()
	{
		m_clipToAutoIdle.Clear();
	}

	public void SetAutoIdle(int clipHash, bool isAuto)
	{
		if (!m_clipToAutoIdle.ContainsKey(clipHash))
		{
			m_clipToAutoIdle.Add(clipHash, isAuto);
		}
		m_clipToAutoIdle.set_Item(clipHash, isAuto);
	}

	public AnimancerState AddAdditiveClipToPlay(AnimationClip clip, int layerCnt, float fadeTime = -1f, float startNormalized = 0f)
	{
		if (clip == null || PlayableAnimancer == null)
		{
			return null;
		}
		if (fadeTime < 0f)
		{
			fadeTime = curFadeTime;
		}
		if (PlayableAnimancer.Layers.Capacity != 16)
		{
			m_isInit = false;
		}
		if (!m_isInit)
		{
			Init();
		}
		if (layerCnt < PlayableAnimancer.Layers.Count)
		{
			AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(layerCnt);
			AnimancerState currentState = animancerLayer.CurrentState;
			if (currentState != null && currentState.Clip != null && currentState.IsPlaying && currentState.Clip != clip)
			{
				animancerLayer.CurrentState.Events.endEvent.callback = null;
				animancerLayer.Stop();
			}
		}
		AnimancerState orCreate = PlayableAnimancer.States.GetOrCreate(clip);
		if (orCreate.IsPlaying && orCreate.Weight >= 1f && (orCreate.NormalizedTime <= 1f || (orCreate.IsLooping && orCreate.NormalizedTime > 1f)))
		{
			return orCreate;
		}
		DestroyNonPlayingState(layerCnt, orCreate, destroyFirst: true, fadeTime + 0.2f);
		orCreate.LayerIndex = layerCnt;
		orCreate.NormalizedTime = startNormalized;
		PlayableAnimancer.Layers.get_Item(layerCnt).Play(orCreate, fadeTime);
		PlayableAnimancer.Layers.get_Item(layerCnt).IsAdditive = false;
		return orCreate;
	}

	public AnimancerState AddAdditiveClipsToPlay(List<AnimationClip> clips, int layerCnt, float fadeTime = -1f, float startNormalized = 0f)
	{
		if (clips == null || clips.Count == 0 || PlayableAnimancer == null)
		{
			return null;
		}
		if (fadeTime < 0f)
		{
			fadeTime = curFadeTime;
		}
		if (PlayableAnimancer.Layers.Capacity != 16)
		{
			m_isInit = false;
		}
		if (!m_isInit)
		{
			Init();
		}
		if (layerCnt < PlayableAnimancer.Layers.Count)
		{
			AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(layerCnt);
			AnimancerState currentState = animancerLayer.CurrentState;
			if (currentState != null && currentState.Clip != null && currentState.IsPlaying)
			{
				animancerLayer.CurrentState.Events.endEvent.callback = null;
				animancerLayer.Stop();
			}
		}
		AnimancerState orCreate = PlayableAnimancer.States.GetOrCreate(new StoryMultiClipTransition(clips));
		if (orCreate.IsPlaying && orCreate.Weight >= 1f && (orCreate.NormalizedTime <= 1f || (orCreate.IsLooping && orCreate.NormalizedTime > 1f)))
		{
			return orCreate;
		}
		DestroyNonPlayingState(layerCnt, orCreate);
		orCreate.LayerIndex = layerCnt;
		orCreate.NormalizedTime = startNormalized;
		PlayableAnimancer.Layers.get_Item(layerCnt).Play(orCreate, fadeTime);
		PlayableAnimancer.Layers.get_Item(layerCnt).IsAdditive = false;
		return orCreate;
	}

	public void DestroyAllStates(int layerIndex, bool playEmptyClip = true)
	{
		if (!(PlayableAnimancer == null) && layerIndex >= 0 && layerIndex < PlayableAnimancer.Layers.Count)
		{
			AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(layerIndex);
			if (animancerLayer.CurrentState != null && animancerLayer.CurrentState.Clip != null)
			{
				animancerLayer.CurrentState.Events.endEvent.callback = null;
				animancerLayer.Stop();
			}
			AnimancerState exceptState = null;
			if (playEmptyClip)
			{
				PlayEmptyClip(animancerLayer);
				exceptState = animancerLayer.CurrentState;
			}
			DestroyNonPlayingState(layerIndex, exceptState);
		}
	}

	public void SetLayerAdditive(int layerIndex, bool isAdditive)
	{
		if ((bool)PlayableAnimancer && layerIndex >= 0 && layerIndex < 16)
		{
			if (PlayableAnimancer.Layers.Capacity != 16)
			{
				m_isInit = false;
			}
			if (!m_isInit)
			{
				Init();
			}
			if ((bool)m_Animator)
			{
				PlayableAnimancer.Layers.SetAdditive(layerIndex, isAdditive);
			}
		}
	}

	public void SetSpeed(float playSpeed)
	{
		SetAnimancerSpeed(playSpeed);
		SetAnimationPlayableSpeed(playSpeed);
	}

	public void SetAnimancerSpeed(float playSpeed)
	{
		if ((bool)PlayableAnimancer)
		{
			if (PlayableAnimancer.Layers.Capacity != 16)
			{
				m_isInit = false;
			}
			if (!m_isInit)
			{
				Init();
			}
			if ((bool)m_Animator)
			{
				PlayableAnimancer.Playable.Speed = playSpeed;
			}
		}
	}

	public void SetLayerSpeed(int layerIndex, float playSpeed, bool effective = false)
	{
		if (!PlayableAnimancer || layerIndex < 0 || layerIndex >= 16)
		{
			return;
		}
		if (PlayableAnimancer.Layers.Capacity != 16)
		{
			m_isInit = false;
		}
		if (!m_isInit)
		{
			Init();
		}
		if ((bool)m_Animator)
		{
			AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(layerIndex);
			if (effective)
			{
				animancerLayer.EffectiveSpeed = playSpeed;
			}
			else
			{
				animancerLayer.Speed = playSpeed;
			}
		}
	}

	private void DestroyNonPlayingState(int layerIndex, AnimancerState exceptState = null, bool destroyFirst = true, float delayTime = 1f)
	{
		m_DestroyNonPlayingStateParams.Add(new DestroyNonPlayingStateParam
		{
			layerIndex = layerIndex,
			exceptState = exceptState,
			destroyFirst = destroyFirst,
			executeTime = Time.time + Math.Max(delayTime, 1f)
		});
	}

	private void _DestroyNonPlayingState(int layerIndex, AnimancerState exceptState, bool destroyFirst)
	{
		if (PlayableAnimancer == null || !PlayableAnimancer.Playable.IsValid || layerIndex < 0 || layerIndex >= PlayableAnimancer.Layers.Count)
		{
			return;
		}
		AnimancerLayer animancerLayer = PlayableAnimancer.Layers.get_Item(layerIndex);
		for (int num = animancerLayer.ChildCount - 1; num >= 0; num--)
		{
			if (destroyFirst || num != 0)
			{
				AnimancerState child = animancerLayer.GetChild(num);
				if (child != null && child != exceptState && !child.IsPlaying)
				{
					child.Destroy();
				}
			}
		}
	}

	private int InternalFade(List<AnimationClip> clips, float fadeTime, float startTimeNormalized, float endTimeNormalized = 1f, int clipHash = 0, float speed = 1f, int layerIndex = 0, bool isAdditive = false)
	{
		if (clips == null || clips.Count == 0 || PlayableAnimancer == null)
		{
			return 0;
		}
		clips.RemoveAll((AnimationClip a) => a == null);
		if (PlayableAnimancer.Layers.Capacity != 16)
		{
			m_isInit = false;
		}
		if (!m_isInit)
		{
			Init();
		}
		if (layerIndex < 0 || layerIndex >= 16)
		{
			return 0;
		}
		m_isPlayIdle = false;
		curFadeTime = fadeTime;
		bool flag = clips.Exists((AnimationClip a) => a != null && a.isLooping);
		string key = StoryMultiClipTransition.GetKey(clips);
		AnimancerLayer layer = PlayableAnimancer.Layers.get_Item(layerIndex);
		if (!PlayableAnimancer.States.TryGet(key, out var state))
		{
			state = PlayableAnimancer.States.GetOrCreate(new StoryMultiClipTransition(clips));
		}
		bool flag2 = layer.CurrentState == state && layer.TargetWeight > 0f;
		if (flag2 && fadeTime == 0f && state.FadeSpeed > 0f)
		{
			state.Stop();
			flag2 = false;
		}
		if (!flag2)
		{
			DestroyNonPlayingState(layer.Index, state, destroyFirst: false);
			state.LayerIndex = layer.Index;
			layer.IsAdditive = isAdditive;
			state.NormalizedTime = startTimeNormalized;
			layer.Play(state, curFadeTime);
		}
		state.Speed = speed;
		state.NormalizedEndTime = endTimeNormalized;
		state.Events.endEvent.callback = null;
		if (!flag && !state.IsLooping)
		{
			state.Events.endEvent.callback = () =>
			{
				if (AnimancerUtilities.IsValid(layer) && AnimancerUtilities.IsValid(state))
				{
					state.Events.endEvent.callback = null;
					IsEndEventTrigger = true;
					OnAnimEnd(clipHash, layerIndex);
					IsEndEventTrigger = false;
				}
			};
		}
		else if (flag)
		{
			_ = state.IsLooping;
		}
		if (!IsEndEventTrigger && !flag2)
		{
			PlayableAnimancer.Evaluate();
		}
		return clips.Count;
	}

	private void PlayEmptyClip(AnimancerLayer layer)
	{
		if (!emptyClip)
		{
			return;
		}
		layer.Play(PlayableAnimancer.States.GetOrCreate(emptyClip));
		layer.CurrentState.Events.endEvent.callback = () =>
		{
			if (AnimancerUtilities.IsValid(layer) && layer.CurrentState != null && !(layer.CurrentState.Clip == null) && AnimancerUtilities.IsValid(layer.CurrentState))
			{
				layer.CurrentState.Events.endEvent.callback = null;
				layer.Stop();
			}
		};
	}

	public void PlayIdle()
	{
		m_isPlayIdle = true;
		DefaultClips.RemoveAll((AnimationClip a) => a == null);
		PlayFade(DefaultClips);
	}

	public int PlayFade(List<AnimationClip> clips, float fadeTime = 0.25f, float startTimeNormalized = 0f, float endTimeNormalized = 1f, int clipHash = 0, float speed = 1f, int layerIndex = 0, bool isAdditive = false)
	{
		if (fadeTime < 0f)
		{
			fadeTime = AnimancerPlayable.DefaultFadeDuration;
		}
		return InternalFade(clips, fadeTime, startTimeNormalized, endTimeNormalized, clipHash, speed, layerIndex, isAdditive);
	}

	public void PlayLayerFadeOut(int layerIndex, float fadeTime = 0.25f)
	{
		if (layerIndex >= 0 && layerIndex < 16)
		{
			PlayableAnimancer.Layers.get_Item(layerIndex).StartFade(0f, fadeTime);
		}
	}

	private void Update()
	{
		if (m_DestroyNonPlayingStateParams.Count <= 0)
		{
			return;
		}
		for (int num = m_DestroyNonPlayingStateParams.Count - 1; num >= 0; num--)
		{
			DestroyNonPlayingStateParam destroyNonPlayingStateParam = m_DestroyNonPlayingStateParams.get_Item(num);
			if (Time.time > destroyNonPlayingStateParam.executeTime)
			{
				m_DestroyNonPlayingStateParams.RemoveAt(num);
				_DestroyNonPlayingState(destroyNonPlayingStateParam.layerIndex, destroyNonPlayingStateParam.exceptState, destroyNonPlayingStateParam.destroyFirst);
			}
		}
	}

	private void OnDestroy()
	{
		if (!m_IsDestroy)
		{
			Destroy();
		}
	}

	public void Destroy()
	{
		if (!m_IsDestroy)
		{
			m_IsDestroy = true;
			if (m_EmptyClipHandle.IsValid)
			{
				m_EmptyClipHandle.Dispose();
				m_EmptyClipHandle = default;
			}
			DisposeMasks();
			DestroyBlendShape();
			DisposeCustomAnimationPlayable();
			DisposeCustomAnimationPlayable_Eye();
			CharacterActor?.RemoveLoadCompleteAction(OnCharacterActorLoadComplete_Init);
			m_DestroyNonPlayingStateParams.Clear();
		}
	}

	public void SetRootMotion(bool isEnable)
	{
		if (m_Animator != null)
		{
			m_Animator.applyRootMotion = isEnable;
		}
	}

	public void ResetRootMotionTransform()
	{
		if (CharacterActor != null && CharacterActor.GetEntityGo != null)
		{
			Transform transform = CharacterActor.GetEntityGo.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
		}
	}

	public void SetDefaultLayerMask(int layerIndex)
	{
		if (layerIndex > 15 || layerIndex < 13 || !PlayableAnimancer || !m_Animator)
		{
			return;
		}
		if (!m_IsHandMasksInit)
		{
			InitHandLayerMasks();
		}
		AvatarMask avatarMask = null;
		switch ((EAniLayer)layerIndex)
		{
		case EAniLayer.BothHandLayer:
			avatarMask = m_BothHandMask;
			break;
		case EAniLayer.LeftHandLayer:
			avatarMask = m_LeftHandMask;
			break;
		case EAniLayer.RightHandLayer:
			avatarMask = m_RightHandMask;
			break;
		}
		if ((bool)avatarMask)
		{
			if (PlayableAnimancer.Layers.Capacity != 16)
			{
				m_isInit = false;
			}
			if (!m_isInit)
			{
				Init();
			}
			PlayableAnimancer.Layers.SetMask(layerIndex, avatarMask);
		}
	}

	private void InitHandLayerMasks()
	{
		if (m_IsHandMasksInit)
		{
			return;
		}
		Transform transform = base.transform.FindChildRecursive("Global", 5);
		if (!transform)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		Transform parent = transform.parent;
		List<string> list = AzurCollectionPool<List<string>, string>.Get();
		list.Clear();
		if (!m_LeftHandMask)
		{
			m_LeftHandMask = new AvatarMask();
			foreach (string leftHandPath in m_LeftHandPaths)
			{
				if ((bool)parent.Find(leftHandPath))
				{
					list.Add(leftHandPath);
				}
			}
			m_LeftHandMask.transformCount = list.Count;
			for (int i = 0; i < list.Count; i++)
			{
				m_LeftHandMask.SetTransformPath(i, list.get_Item(i));
				m_LeftHandMask.SetTransformActive(i, value: true);
			}
			flag = true;
		}
		if (!m_RightHandMask)
		{
			int count = list.Count;
			foreach (string rightHandPath in m_RightHandPaths)
			{
				if ((bool)parent.Find(rightHandPath))
				{
					list.Add(rightHandPath);
				}
			}
			m_RightHandMask = new AvatarMask();
			m_RightHandMask.transformCount = list.Count - count;
			for (int j = count; j < list.Count; j++)
			{
				m_RightHandMask.SetTransformPath(j - count, list.get_Item(j));
				m_RightHandMask.SetTransformActive(j - count, value: true);
			}
			flag2 = true;
		}
		if (!m_BothHandMask)
		{
			if (!flag)
			{
				foreach (string leftHandPath2 in m_LeftHandPaths)
				{
					if ((bool)parent.Find(leftHandPath2))
					{
						list.Add(leftHandPath2);
					}
				}
			}
			if (!flag2)
			{
				foreach (string rightHandPath2 in m_RightHandPaths)
				{
					if ((bool)parent.Find(rightHandPath2))
					{
						list.Add(rightHandPath2);
					}
				}
			}
			m_BothHandMask = new AvatarMask();
			m_BothHandMask.transformCount = list.Count;
			for (int k = 0; k < list.Count; k++)
			{
				m_BothHandMask.SetTransformPath(k, list.get_Item(k));
				m_BothHandMask.SetTransformActive(k, value: true);
			}
		}
		list.Clear();
		AzurCollectionPool<List<string>, string>.Release(list);
		m_IsHandMasksInit = true;
	}

	private void DisposeMasks()
	{
		if ((bool)m_LeftHandMask)
		{
			if (!Application.isPlaying)
			{
				UnityEngine.Object.DestroyImmediate(m_LeftHandMask);
			}
			else
			{
				UnityEngine.Object.Destroy(m_LeftHandMask);
			}
			m_LeftHandMask = null;
		}
		if ((bool)m_RightHandMask)
		{
			if (!Application.isPlaying)
			{
				UnityEngine.Object.DestroyImmediate(m_RightHandMask);
			}
			else
			{
				UnityEngine.Object.Destroy(m_RightHandMask);
			}
			m_RightHandMask = null;
		}
		if ((bool)m_BothHandMask)
		{
			if (!Application.isPlaying)
			{
				UnityEngine.Object.DestroyImmediate(m_BothHandMask);
			}
			else
			{
				UnityEngine.Object.Destroy(m_BothHandMask);
			}
			m_BothHandMask = null;
		}
		m_IsHandMasksInit = false;
	}

	private static void SetTransformValue(TransformStreamHandle handle, TransformValue value, AnimationStream stream)
	{
		Vector3 localPosition = handle.GetLocalPosition(stream);
		if (value.setTypeX != EPropertySetType.None || value.setTypeY != EPropertySetType.None || value.setTypeZ != EPropertySetType.None)
		{
			Vector3 position = new Vector3
			{
				x = ((value.setTypeX == EPropertySetType.Override) ? value.pos.x : ((value.setTypeX == EPropertySetType.Offset) ? (value.pos.x + localPosition.x) : localPosition.x)),
				y = ((value.setTypeY == EPropertySetType.Override) ? value.pos.y : ((value.setTypeY == EPropertySetType.Offset) ? (value.pos.y + localPosition.y) : localPosition.y)),
				z = ((value.setTypeZ == EPropertySetType.Override) ? value.pos.z : ((value.setTypeZ == EPropertySetType.Offset) ? (value.pos.z + localPosition.z) : localPosition.z))
			};
			handle.SetLocalPosition(stream, position);
		}
		else
		{
			handle.SetLocalPosition(stream, localPosition);
		}
	}

	private void InitCustomAnimationPlayable()
	{
		if (m_Animator == null)
		{
			MJLog.LogError("InitCustomAnimationPlayable Animator is null", ELogModule.Story);
		}
		else if (PlayableAnimancer == null)
		{
			MJLog.LogError("InitCustomAnimationPlayable PlayableAnimancer is null", ELogModule.Story);
		}
		else
		{
			if (m_IsInitCustomPlayable)
			{
				return;
			}
			m_IsInitCustomPlayable = true;
			int count = m_BlendShapeDatas.Count;
			if (count == 0)
			{
				return;
			}
			if (m_SpeedMultiples.IsCreated)
			{
				m_SpeedMultiples.Dispose();
			}
			if (m_BlendShapeMinValues.IsCreated)
			{
				m_BlendShapeMinValues.Dispose();
			}
			if (m_BlendShapeHandles.IsCreated)
			{
				m_BlendShapeHandles.Dispose();
			}
			if (m_BlendShapeValues.IsCreated)
			{
				m_BlendShapeValues.Dispose();
			}
			if (m_BlendShapeRecords.IsCreated)
			{
				m_BlendShapeRecords.Dispose();
			}
			m_SpeedMultiples = NativeTagFactory.CreateArray<float>(1, Allocator.Persistent, "Story SpeedValue");
			m_SpeedMultiples.set_Item(0, 1f);
			m_BlendShapeMinValues = NativeTagFactory.CreateArray<float>(count, Allocator.Persistent, "Story BlendShapeMinValue");
			m_BlendShapeHandles = NativeTagFactory.CreateArray<PropertyStreamHandle>(count, Allocator.Persistent, "Story BlendShapeHandle");
			m_BlendShapeValues = NativeTagFactory.CreateArray<BlendShapeValue>(count, Allocator.Persistent, "Story BlendShapeValue");
			m_BlendShapeRecords = NativeTagFactory.CreateArray<BlendShapeRecord>(count, Allocator.Persistent, "Story BlendShapeRecord");
			int num = 0;
			foreach (KeyValuePair<string, BlendShapeData> blendShapeData in m_BlendShapeDatas)
			{
				string property = StringTool.Concat("blendShape.", blendShapeData.Key);
				blendShapeData.Value.handleIndex = num;
				m_BlendShapeMinValues.set_Item(num, 0f);
				m_BlendShapeHandles.set_Item(num, m_Animator.BindStreamProperty(blendShapeData.Value.renderer.transform, typeof(SkinnedMeshRenderer), property));
				m_IsBindStream = true;
				WriteBlendShapeInitData(num, blendShapeData.Key);
				num++;
			}
			m_AnimationJob = new CustomStoryAnimationJob
			{
				speedMultiples = m_SpeedMultiples,
				blendShapeMinValues = m_BlendShapeMinValues,
				blendShapeHandles = m_BlendShapeHandles,
				blendShapeValues = m_BlendShapeValues,
				blendShapeRecords = m_BlendShapeRecords
			};
			m_AnimationJobPlayable = PlayableAnimancer.Playable.InsertOutputJob(m_AnimationJob);
			SetBlendShapeMinValues();
		}
	}

	private void DisposeCustomAnimationPlayable()
	{
		if (m_IsBindStream && m_Animator != null && CharacterActor != null)
		{
			m_Animator.UnbindAllStreamHandles();
		}
		m_IsBindStream = false;
		m_IsInitCustomPlayable = false;
		if (m_SpeedMultiples.IsCreated)
		{
			m_SpeedMultiples.Dispose();
		}
		if (m_BlendShapeMinValues.IsCreated)
		{
			m_BlendShapeMinValues.Dispose();
		}
		if (m_BlendShapeHandles.IsCreated)
		{
			m_BlendShapeHandles.Dispose();
		}
		if (m_BlendShapeValues.IsCreated)
		{
			m_BlendShapeValues.Dispose();
		}
		if (m_BlendShapeRecords.IsCreated)
		{
			m_BlendShapeRecords.Dispose();
		}
		if (m_AnimationJobPlayable.IsValid())
		{
			AnimancerUtilities.RemovePlayable(m_AnimationJobPlayable);
		}
	}

	private void SetBlendShapeMinValues()
	{
		if (!m_BlendShapeMinValues.IsCreated)
		{
			return;
		}
		foreach (BlendShapeMinValue editorBlendShapeMinValue in m_EditorBlendShapeMinValues)
		{
			if (!string.IsNullOrEmpty(editorBlendShapeMinValue.blendShapeName) && m_BlendShapeDatas.TryGetValue(editorBlendShapeMinValue.blendShapeName, out var value))
			{
				int handleIndex = value.handleIndex;
				if (handleIndex >= 0 && handleIndex < m_BlendShapeMinValues.Length)
				{
					m_BlendShapeMinValues.set_Item(handleIndex, editorBlendShapeMinValue.minValue);
				}
			}
		}
	}

	private void SetAnimationPlayableSpeed(float speed)
	{
		if (m_SpeedMultiples.IsCreated)
		{
			m_SpeedMultiples.set_Item(0, speed);
		}
	}

	private void WriteBlendShapeHandle(int handleIndex, float value, bool autoReset = false, bool forcedCrossFade = false, EBlendType blendType = EBlendType.BlendTimeDefault, bool ignoreMinValue = false, float easyDuration = -1f)
	{
		if (m_BlendShapeValues.IsCreated && handleIndex >= 0 && handleIndex < m_BlendShapeValues.Length)
		{
			BlendShapeValue value2 = m_BlendShapeValues.get_Item(handleIndex);
			value2.value = value;
			value2.blendType = blendType;
			value2.autoReset = autoReset;
			value2.forcedCrossfade = forcedCrossFade;
			value2.ignoreMinValue = ignoreMinValue;
			value2.easyDuration = easyDuration;
			m_BlendShapeValues.set_Item(handleIndex, value2);
		}
	}

	private void SetBlendShapeValue(string blendShapeName, float value, bool autoReset = false, bool forcedCrossFade = false, EBlendType blendType = EBlendType.BlendTimeDefault, bool ignoreMinValue = false, float easyDuration = -1f)
	{
		if (m_BlendShapeDatas.TryGetValue(blendShapeName, out var value2))
		{
			WriteBlendShapeHandle(value2.handleIndex, value, autoReset, forcedCrossFade, blendType, ignoreMinValue, easyDuration);
		}
	}

	private void CaptureBlendShapeState()
	{
		m_BlendShapeCarryOver.Clear();
		if (!m_BlendShapeValues.IsCreated || !m_BlendShapeRecords.IsCreated)
		{
			return;
		}
		foreach (KeyValuePair<string, BlendShapeData> blendShapeData in m_BlendShapeDatas)
		{
			int handleIndex = blendShapeData.Value.handleIndex;
			if (handleIndex >= 0 && handleIndex < m_BlendShapeValues.Length)
			{
				m_BlendShapeCarryOver.set_Item(blendShapeData.Key, new BlendShapeCarry
				{
					value = m_BlendShapeValues.get_Item(handleIndex),
					record = m_BlendShapeRecords.get_Item(handleIndex)
				});
			}
		}
	}

	private void WriteBlendShapeInitData(int index, string blendShapeName)
	{
		if (m_BlendShapeCarryOver.TryGetValue(blendShapeName, out var value))
		{
			m_BlendShapeValues.set_Item(index, value.value);
			m_BlendShapeRecords.set_Item(index, value.record);
			return;
		}
		m_BlendShapeValues.set_Item(index, new BlendShapeValue
		{
			value = -1f,
			blendType = EBlendType.BlendTimeDefault,
			autoReset = false,
			forcedCrossfade = false,
			easyDuration = -1f
		});
		m_BlendShapeRecords.set_Item(index, new BlendShapeRecord
		{
			lastValue = -1f,
			lastOutputValue = 0f,
			blendTimeElapsed = -1f
		});
	}

	private void ClearBlendShapeCarryOver()
	{
		m_BlendShapeCarryOver.Clear();
	}

	private void DisposeCustomAnimationPlayable_Eye()
	{
		if (m_TransformEyeValues.IsCreated)
		{
			m_TransformEyeValues.Dispose();
		}
		if (m_TransformEyeHandles.IsCreated)
		{
			m_TransformEyeHandles.Dispose();
		}
		if (m_TransformEyeA02Handles.IsCreated)
		{
			m_TransformEyeA02Handles.Dispose();
		}
		if (m_TransformEyeA02Scales.IsCreated)
		{
			m_TransformEyeA02Scales.Dispose();
		}
		if (m_EyeAnimationJobPlayable.IsValid())
		{
			AnimancerUtilities.RemovePlayable(m_EyeAnimationJobPlayable);
		}
		if (m_LeftEye != null)
		{
			m_LeftEye.localPosition = Vector3.zero;
			m_LeftEye = null;
		}
		if (m_RightEye != null)
		{
			m_RightEye.localPosition = Vector3.zero;
			m_RightEye = null;
		}
		if (m_LeftEyeA02 != null)
		{
			m_LeftEyeA02.localScale = Vector3.one;
			m_LeftEyeA02 = null;
		}
		if (m_RightEyeA02 != null)
		{
			m_RightEyeA02.localScale = Vector3.one;
			m_RightEyeA02 = null;
		}
	}

	private void InitCustomAnimationPlayable_Eye()
	{
		if (!m_EyeAnimationJobPlayable.IsValid() && !(m_Animator == null) && !(PlayableAnimancer == null))
		{
			Transform transform = null;
			Transform transform2 = null;
			Transform transform3 = null;
			Transform transform4 = null;
			if (CharacterActor != null && CharacterActor.GetEntityGo != null)
			{
				Transform parent = CharacterActor.GetEntityGo.transform;
				transform = FindChildRecursive(parent, "LeftHeadEyeA01");
				transform2 = FindChildRecursive(parent, "RightHeadEyeA01");
				transform3 = FindChildRecursive(parent, "LeftHeadEyeA02");
				transform4 = FindChildRecursive(parent, "RightHeadEyeA02");
			}
			m_TransformEyeValues = NativeTagFactory.CreateArray<TransformValue>(2, Allocator.Persistent, "Story Eye");
			m_TransformEyeHandles = NativeTagFactory.CreateArray<TransformStreamHandle>(2, Allocator.Persistent, "Story Eye");
			m_TransformEyeA02Handles = NativeTagFactory.CreateArray<TransformStreamHandle>(2, Allocator.Persistent, "Story Eye A02");
			m_TransformEyeA02Scales = NativeTagFactory.CreateArray<ScaleValue>(2, Allocator.Persistent, "Story Eye A02");
			WriteEyeInitData();
			if (transform != null && transform2 != null)
			{
				m_LeftEye = transform;
				m_RightEye = transform2;
				m_TransformEyeHandles.set_Item(0, m_Animator.BindStreamTransform(transform));
				m_TransformEyeHandles.set_Item(1, m_Animator.BindStreamTransform(transform2));
				m_IsBindStream = true;
			}
			else
			{
				StoryLog.LogWarning("[绑定眼球] 角色 " + CharacterActor.name + " 没有找到眼球");
			}
			if (transform3 != null && transform4 != null)
			{
				m_LeftEyeA02 = transform3;
				m_RightEyeA02 = transform4;
				m_TransformEyeA02Handles.set_Item(0, m_Animator.BindStreamTransform(transform3));
				m_TransformEyeA02Handles.set_Item(1, m_Animator.BindStreamTransform(transform4));
			}
			else
			{
				StoryLog.LogWarning("[绑定眼球A02] 角色 " + CharacterActor.name + " 没有找到眼球A02骨骼");
			}
			m_EyeAnimationJob = new CustomEyeAnimationJob
			{
				transformEyeValues = m_TransformEyeValues,
				transformEyeHandles = m_TransformEyeHandles,
				transformEyeA02Handles = m_TransformEyeA02Handles,
				transformEyeA02Scales = m_TransformEyeA02Scales
			};
			m_EyeAnimationJobPlayable = PlayableAnimancer.Playable.InsertOutputJob(m_EyeAnimationJob);
		}
	}

	public void SetEyeOffset(float xMove, float yMove, EEyeOffsetReason reason)
	{
		if (!m_EyeAnimationJobPlayable.IsValid())
		{
			InitCustomAnimationPlayable_Eye();
		}
		if (!(m_LeftEye == null) && !(m_RightEye == null))
		{
			m_EEyeOffsetReason |= reason;
			bool flag = true;
			if (reason < (m_EEyeOffsetReason & EEyeOffsetReason.EyeLookAtClip))
			{
				flag = false;
			}
			else if (reason < (m_EEyeOffsetReason & EEyeOffsetReason.BlinkEye))
			{
				flag = false;
			}
			if (flag)
			{
				xMove = Mathf.Clamp(xMove, -1f, 1f);
				yMove = Mathf.Clamp(yMove, -1f, 1f);
				float x = xMove * 0.0085f;
				float y = yMove * 0.0085f;
				TransformValue value = m_TransformEyeValues.get_Item(0);
				value.pos = new Vector3(x, y, 0f);
				value.setTypeX = EPropertySetType.Offset;
				value.setTypeY = EPropertySetType.Offset;
				value.setTypeZ = EPropertySetType.None;
				m_TransformEyeValues.set_Item(0, value);
				m_TransformEyeValues.set_Item(1, value);
			}
		}
	}

	public void CloseEyeOffset(EEyeOffsetReason reason)
	{
		m_EEyeOffsetReason &= ~reason;
		if (m_EEyeOffsetReason == EEyeOffsetReason.None && m_TransformEyeValues.IsCreated)
		{
			TransformValue value = m_TransformEyeValues.get_Item(0);
			value.pos = Vector3.zero;
			value.setTypeX = EPropertySetType.None;
			value.setTypeY = EPropertySetType.None;
			value.setTypeZ = EPropertySetType.None;
			m_TransformEyeValues.set_Item(0, value);
			m_TransformEyeValues.set_Item(1, value);
		}
	}

	public void SetEyeBoneScale(Vector3 leftScale, Vector3 rightScale, bool isEnabled)
	{
		if (!m_EyeAnimationJobPlayable.IsValid())
		{
			InitCustomAnimationPlayable_Eye();
		}
		if (!(m_LeftEyeA02 == null) && !(m_RightEyeA02 == null) && m_TransformEyeA02Scales.IsCreated)
		{
			m_TransformEyeA02Scales.set_Item(0, new ScaleValue
			{
				scale = leftScale,
				isEnabled = isEnabled
			});
			m_TransformEyeA02Scales.set_Item(1, new ScaleValue
			{
				scale = rightScale,
				isEnabled = isEnabled
			});
		}
	}

	public void CloseEyeBoneScale()
	{
		if (m_TransformEyeA02Scales.IsCreated)
		{
			ScaleValue value = new ScaleValue
			{
				scale = Vector3.one,
				isEnabled = false
			};
			m_TransformEyeA02Scales.set_Item(0, value);
			m_TransformEyeA02Scales.set_Item(1, value);
		}
	}

	private static Transform FindChildRecursive(Transform parent, string name)
	{
		if (parent.name == name)
		{
			return parent;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Transform transform = FindChildRecursive(parent.GetChild(i), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	private void CaptureEyeState()
	{
		m_HasEyeCarryOver = false;
		if (m_TransformEyeValues.IsCreated && m_TransformEyeA02Scales.IsCreated)
		{
			m_EyeValueCarry0 = m_TransformEyeValues.get_Item(0);
			m_EyeValueCarry1 = m_TransformEyeValues.get_Item(1);
			m_EyeA02ScaleCarry0 = m_TransformEyeA02Scales.get_Item(0);
			m_EyeA02ScaleCarry1 = m_TransformEyeA02Scales.get_Item(1);
			m_HasEyeCarryOver = true;
		}
	}

	private void WriteEyeInitData()
	{
		if (m_HasEyeCarryOver)
		{
			m_TransformEyeValues.set_Item(0, m_EyeValueCarry0);
			m_TransformEyeValues.set_Item(1, m_EyeValueCarry1);
			m_TransformEyeA02Scales.set_Item(0, m_EyeA02ScaleCarry0);
			m_TransformEyeA02Scales.set_Item(1, m_EyeA02ScaleCarry1);
			return;
		}
		TransformValue value = new TransformValue
		{
			pos = Vector3.zero,
			setTypeX = EPropertySetType.None,
			setTypeY = EPropertySetType.None,
			setTypeZ = EPropertySetType.None
		};
		m_TransformEyeValues.set_Item(0, value);
		m_TransformEyeValues.set_Item(1, value);
		ScaleValue value2 = new ScaleValue
		{
			scale = Vector3.one,
			isEnabled = false
		};
		m_TransformEyeA02Scales.set_Item(0, value2);
		m_TransformEyeA02Scales.set_Item(1, value2);
	}

	private void ClearEyeCarryOver()
	{
		m_HasEyeCarryOver = false;
	}

	private void InitBlendShape()
	{
		foreach (KeyValuePair<string, BlendShapeData> blendShapeData7 in m_BlendShapeDatas)
		{
			ClassManager.Free(blendShapeData7.Value);
		}
		m_BlendShapeDatas.Clear();
		if (CharacterActor == null)
		{
			MJLog.LogError("InitBlendShape CharacterActor is null", ELogModule.Story);
			return;
		}
		if (CharacterActor.m_entityGo == null)
		{
			MJLog.LogError("InitBlendShape m_entityGo is null", ELogModule.Story);
			return;
		}
		Transform transform = CharacterActor.m_entityGo.transform.Find("mesh_eyebrow");
		Transform transform2 = CharacterActor.m_entityGo.transform.Find("mesh_eyelash");
		Transform transform3 = CharacterActor.m_entityGo.transform.Find("mesh_mouth");
		Transform transform4 = CharacterActor.m_entityGo.transform.Find("mesh_head");
		if (transform4 != null)
		{
			m_mesh_head = transform4.GetComponent<SkinnedMeshRenderer>();
			if (m_mesh_head != null && m_mesh_head.sharedMesh != null)
			{
				for (int i = 0; i < m_mesh_head.sharedMesh.blendShapeCount; i++)
				{
					BlendShapeData blendShapeData = ClassManager.Get<BlendShapeData>();
					blendShapeData.renderer = m_mesh_head;
					blendShapeData.index = i;
					m_BlendShapeDatas.Add(m_mesh_head.sharedMesh.GetBlendShapeName(i), blendShapeData);
				}
			}
			else
			{
				MJLog.LogError("InitBlendShape [mesh_head] renderer is null or sharedMesh is null", ELogModule.Story);
			}
		}
		if (transform != null)
		{
			m_mesh_eyebrow = transform.GetComponent<SkinnedMeshRenderer>();
			if (m_mesh_eyebrow != null && m_mesh_eyebrow.sharedMesh != null)
			{
				for (int j = 0; j < m_mesh_eyebrow.sharedMesh.blendShapeCount; j++)
				{
					BlendShapeData blendShapeData2 = ClassManager.Get<BlendShapeData>();
					blendShapeData2.renderer = m_mesh_eyebrow;
					blendShapeData2.index = j;
					m_BlendShapeDatas.Add(m_mesh_eyebrow.sharedMesh.GetBlendShapeName(j), blendShapeData2);
				}
			}
			else
			{
				MJLog.LogError("InitBlendShape [mesh_eyebrow] renderer is null or sharedMesh is null", ELogModule.Story);
			}
		}
		else
		{
			m_mesh_eyebrow = m_mesh_head;
		}
		if (transform2 != null)
		{
			m_mesh_eyelash = transform2.GetComponent<SkinnedMeshRenderer>();
			if (m_mesh_eyelash != null && m_mesh_eyelash.sharedMesh != null)
			{
				for (int k = 0; k < m_mesh_eyelash.sharedMesh.blendShapeCount; k++)
				{
					BlendShapeData blendShapeData3 = ClassManager.Get<BlendShapeData>();
					blendShapeData3.renderer = m_mesh_eyelash;
					blendShapeData3.index = k;
					m_BlendShapeDatas.Add(m_mesh_eyelash.sharedMesh.GetBlendShapeName(k), blendShapeData3);
				}
			}
			else
			{
				MJLog.LogError("InitBlendShape [mesh_eyelash] renderer is null or sharedMesh is null", ELogModule.Story);
			}
		}
		else
		{
			m_mesh_eyelash = m_mesh_head;
		}
		if (transform3 != null)
		{
			m_mesh_mouth = transform3.GetComponent<SkinnedMeshRenderer>();
			if (m_mesh_mouth != null && m_mesh_mouth.sharedMesh != null)
			{
				for (int l = 0; l < m_mesh_mouth.sharedMesh.blendShapeCount; l++)
				{
					BlendShapeData blendShapeData4 = ClassManager.Get<BlendShapeData>();
					blendShapeData4.renderer = m_mesh_mouth;
					blendShapeData4.index = l;
					m_BlendShapeDatas.Add(m_mesh_mouth.sharedMesh.GetBlendShapeName(l), blendShapeData4);
				}
			}
			else
			{
				MJLog.LogError("InitBlendShape [mesh_mouth] renderer is null or sharedMesh is null", ELogModule.Story);
			}
		}
		else
		{
			m_mesh_mouth = m_mesh_head;
		}
		bool flag = false;
		Transform transform5 = CharacterActor.m_entityGo.transform.Find("mesh_body01");
		if (transform5 != null)
		{
			m_mesh_body01 = transform5.GetComponent<SkinnedMeshRenderer>();
			if (m_mesh_body01 != null && m_mesh_body01.sharedMesh != null && m_mesh_body01.sharedMesh.blendShapeCount > 0)
			{
				flag = true;
				for (int m = 0; m < m_mesh_body01.sharedMesh.blendShapeCount; m++)
				{
					BlendShapeData blendShapeData5 = ClassManager.Get<BlendShapeData>();
					blendShapeData5.renderer = m_mesh_body01;
					blendShapeData5.index = m;
					m_BlendShapeDatas.Add(m_mesh_body01.sharedMesh.GetBlendShapeName(m), blendShapeData5);
				}
			}
		}
		if (flag)
		{
			return;
		}
		Transform transform6 = CharacterActor.m_entityGo.transform.Find("mesh_body09");
		if (!(transform6 != null))
		{
			return;
		}
		m_mesh_body09 = transform6.GetComponent<SkinnedMeshRenderer>();
		if (m_mesh_body09 != null && m_mesh_body09.sharedMesh != null)
		{
			for (int n = 0; n < m_mesh_body09.sharedMesh.blendShapeCount; n++)
			{
				BlendShapeData blendShapeData6 = ClassManager.Get<BlendShapeData>();
				blendShapeData6.renderer = m_mesh_body09;
				blendShapeData6.index = n;
				m_BlendShapeDatas.Add(m_mesh_body09.sharedMesh.GetBlendShapeName(n), blendShapeData6);
			}
		}
	}

	private void DestroyBlendShape()
	{
		foreach (KeyValuePair<string, BlendShapeData> blendShapeData in m_BlendShapeDatas)
		{
			ClassManager.Free(blendShapeData.Value);
		}
		m_BlendShapeDatas.Clear();
	}

	public Dictionary<string, BlendShapeData> GetBlendShapeDatas()
	{
		return m_BlendShapeDatas;
	}

	private int GetPriority(string bsName, BlendShapeSource source)
	{
		if (s_SpecialPriority.TryGetValue(bsName, out var value) && source == value)
		{
			return 999;
		}
		return s_DefaultPriority.GetValueOrDefault(source, 0);
	}

	public void SetBlendShapeValueWithSource(string name, float value, BlendShapeSource source, bool autoReset = false, bool forcedCrossFade = false, EBlendType blendType = EBlendType.BlendTimeDefault, bool ignoreMinValue = false, float easyDuration = -1f)
	{
		if (!m_BlendShapeMultiSourceValues.TryGetValue(name, out var value2))
		{
			value2 = new Dictionary<BlendShapeSource, BlendShapeSourceData>();
			m_BlendShapeMultiSourceValues.set_Item(name, value2);
		}
		if (!value2.TryGetValue(source, out var value3))
		{
			value3 = new BlendShapeSourceData();
			value2.set_Item(source, value3);
		}
		value3.value = value;
		value3.autoReset = autoReset;
		value3.forcedCrossFade = forcedCrossFade;
		value3.blendType = blendType;
		value3.ignoreMinValue = ignoreMinValue;
		value3.easyDuration = easyDuration;
		ApplyHighestPriorityValue(name);
	}

	private void ApplyHighestPriorityValue(string name, EBlendType? overrideBlendType = null)
	{
		if (!m_BlendShapeMultiSourceValues.TryGetValue(name, out var value) || value.Count == 0)
		{
			if (m_BlendShapeReleaseDurations.Remove(name, out var value2))
			{
				SetBlendShapeValue(name, -1f, autoReset: false, forcedCrossFade: true, easyDuration: value2, blendType: overrideBlendType ?? EBlendType.BlendTimeDefault);
				return;
			}
			SetBlendShapeValue(name, -1f, autoReset: false, forcedCrossFade: true, overrideBlendType ?? EBlendType.BlendTimeDefault);
			return;
		}
		BlendShapeSourceData blendShapeSourceData = null;
		int num = -1;
		foreach (KeyValuePair<BlendShapeSource, BlendShapeSourceData> item in value)
		{
			int priority = GetPriority(name, item.Key);
			if (priority > num)
			{
				num = priority;
				blendShapeSourceData = item.Value;
			}
		}
		if (blendShapeSourceData != null)
		{
			SetBlendShapeValue(name, blendShapeSourceData.value, blendShapeSourceData.autoReset, blendShapeSourceData.forcedCrossFade, overrideBlendType ?? blendShapeSourceData.blendType, blendShapeSourceData.ignoreMinValue, blendShapeSourceData.easyDuration);
		}
	}

	public void ReleaseBlendShapeSource(string name, BlendShapeSource source, float easyDuration = -1f, EBlendType? overrideBlendType = null)
	{
		if (easyDuration >= 0f)
		{
			m_BlendShapeReleaseDurations.set_Item(name, easyDuration);
		}
		if (m_BlendShapeMultiSourceValues.TryGetValue(name, out var value) && value.Remove(source))
		{
			ApplyHighestPriorityValue(name, overrideBlendType);
		}
	}

	public void ReleaseAllBlendShapeBySource(BlendShapeSource source, EBlendType? overrideBlendType = null)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, Dictionary<BlendShapeSource, BlendShapeSourceData>> blendShapeMultiSourceValue in m_BlendShapeMultiSourceValues)
		{
			if (blendShapeMultiSourceValue.Value.Remove(source))
			{
				list.Add(blendShapeMultiSourceValue.Key);
			}
		}
		foreach (string item in list)
		{
			ApplyHighestPriorityValue(item, overrideBlendType);
		}
	}

	public Dictionary<string, Dictionary<BlendShapeSource, BlendShapeSourceData>> GetBlendShapeMultiSourceValues()
	{
		return m_BlendShapeMultiSourceValues;
	}

	public void SetBlendShapesWithSource(float value, BlendShapeSource source, bool setAll = false, bool setEyeBrow = false, bool setEyeLash = false, bool setMouth = false, EBlendType blendType = EBlendType.BlendTimeDefault)
	{
		foreach (KeyValuePair<string, BlendShapeData> blendShapeData in m_BlendShapeDatas)
		{
			if (setAll)
			{
				SetBlendShapeValueWithSource(blendShapeData.Key, value, source, autoReset: false, forcedCrossFade: false, blendType);
				continue;
			}
			bool flag = false;
			if (setEyeBrow && m_mesh_eyebrow != null && blendShapeData.Value.renderer == m_mesh_eyebrow)
			{
				flag = true;
			}
			else if (setEyeLash && m_mesh_eyelash != null && blendShapeData.Value.renderer == m_mesh_eyelash)
			{
				flag = true;
			}
			else if (setMouth && m_mesh_mouth != null && blendShapeData.Value.renderer == m_mesh_mouth)
			{
				flag = true;
			}
			if (flag)
			{
				SetBlendShapeValueWithSource(blendShapeData.Key, value, source, autoReset: false, forcedCrossFade: false, blendType);
			}
		}
	}

	public void SetNoneBlendShapesWithSource(float value, BlendShapeSource source, EBlendType blendType = EBlendType.BlendTimeDefault)
	{
		foreach (KeyValuePair<string, BlendShapeData> blendShapeData in m_BlendShapeDatas)
		{
			if (blendShapeData.Key.Contains("none"))
			{
				SetBlendShapeValueWithSource(blendShapeData.Key, value, source, autoReset: false, forcedCrossFade: false, blendType);
			}
		}
	}

	public void ClearBlendShapeMultiSourceValues()
	{
		m_BlendShapeMultiSourceValues.Clear();
	}

	public float GetEditorBlendShapeMinValue(string blendShapeName)
	{
		return m_EditorBlendShapeMinValues.Find((BlendShapeMinValue x) => x.blendShapeName == blendShapeName)?.minValue ?? 0f;
	}

	public void SetEditorBlendShapeMinValue(string blendShapeName, float minValue)
	{
		BlendShapeMinValue blendShapeMinValue = m_EditorBlendShapeMinValues.Find((BlendShapeMinValue x) => x.blendShapeName == blendShapeName);
		if (blendShapeMinValue != null)
		{
			blendShapeMinValue.minValue = minValue;
			return;
		}
		m_EditorBlendShapeMinValues.Add(new BlendShapeMinValue
		{
			blendShapeName = blendShapeName,
			minValue = minValue
		});
	}

	public List<BlendShapeMinValue> GetEditorBlendShapeMinValues()
	{
		return m_EditorBlendShapeMinValues;
	}

	public void ResetEditorBlendShapeMinValue()
	{
		m_EditorBlendShapeMinValues.Clear();
		Dictionary<string, float> defaultMinValueDictionary = StoryBlendShapeDefaultConfig.GetDefaultMinValueDictionary(CharacterActor.ConfigId);
		if (defaultMinValueDictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<string, float> item in defaultMinValueDictionary)
		{
			m_EditorBlendShapeMinValues.Add(new BlendShapeMinValue
			{
				blendShapeName = item.Key,
				minValue = item.Value
			});
		}
	}
}
