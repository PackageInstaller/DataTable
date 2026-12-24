namespace StoryFlowSys
{
	[ExecuteAlways]
	public class EyeBlinkManager : MonoBehaviour, IStoryFlowActorComponent
	{
		private struct KeepCloseEyesHolder
		{
			public object holder;

			public EyeOverwriteType type;

			public float blendInTime;

			public float blendOutTime;

			public AnimationClip customAnim;

			public float customAnimFrameTime;
		}

		public CharacterPerformMaster animMaster;

		public FEyesAnimator eyesAnimator;

		public SkinnedMeshRenderer faceRenderer;

		public string baseBoneName = "Bip01_Spine";

		public string headBoneName = "Bip01_Head";

		public Transform baseBone;

		public Transform headBone;

		private StoryFlowSysEyeBlinkProfile _eyeBlinkProfile;

		public float minIntervalDuration = 0.6f;

		public float minCloseEyeJudgeValue = 40f;

		public float minAutoCompleteBlinkHeadRotateAcceleration = 7f;

		private readonly List<KeepCloseEyesHolder> _keepCloseEyesHolders = new List<KeepCloseEyesHolder>();

		private static readonly ProceduralBlinkConfig SimulatedProceduralBlinkConfig = new ProceduralBlinkConfig
		{
			blinkOnBodySwitch = false,
			blinkOnFastHeadRotate = false
		};

		private ProceduralBlinkConfig _proceduralBlinkConfig;

		private object _proceduralBlinkOwner;

		private float blinkIntervalDurationTime;

		private float targetBlinkDurationTime = 1f;

		private Vector3 headRotate = Vector3.zero;

		private Vector3 prevHeadRotate = Vector3.zero;

		private float headRotateVelocity;

		private float prevHeadRotateVelocity;

		private float headRotateAcceleration;

		private Vector3 smoothHeadRotate = Vector3.zero;

		private float smoothHeadRotateVelocity;

		private float smoothHeadRotateAcceleration;

		private float animCloseEyesValue;

		private float animCloseEyesValueSmooth;

		private EyeOverwriteType preCloseEyesType = EyeOverwriteType.None;

		private bool isClosingEyes;

		private bool initBlankFlag;

		private bool _initialized;

		private float _initialSilenceRemaining;

		public AnimationClip customBlinkAnim { get; set; }

		public float customBlinkAnimTime { get; set; }

		public float blinkFrequency { get; set; } = 1.5f;

		public float blinkFrequencyRandomStrenght { get; set; } = 0.3f;

		public float blinkSpeed { get; set; } = 0.8f;

		public float blinkSpeedRandomStrenght { get; set; } = 0.2f;

		public float blinkHoldTime { get; set; }

		public float blinkHoldTimeRandomStrenght { get; set; } = 0.1f;

		public AnimationClip customEyesCloseAnim { get; set; }

		public float customEyesCloseAnimTime { get; set; }

		public float eyesCloseBlendInTime { get; set; } = 0.15f;

		public float eyesCloseBlendOutTime { get; set; } = 0.3f;

		public bool useKeepBlinkControl { get; set; }

		public bool keepBlinkingTrigger { get; set; }

		private ProceduralBlinkConfig activeProceduralBlinkConfig => _proceduralBlinkConfig ?? SimulatedProceduralBlinkConfig;

		public void Init()
		{
			if ((UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null))
			{
				animMaster = ((UnityEngine.Component)(this)).GetComponent<CharacterPerformMaster>();
			}
			if ((UnityEngine.Object)(eyesAnimator) == (UnityEngine.Object)(null))
			{
				eyesAnimator = ((UnityEngine.Component)(this)).GetComponent<FEyesAnimator>();
			}
			if ((UnityEngine.Object)(eyesAnimator) != (UnityEngine.Object)(null))
			{
				((UnityEvent)(eyesAnimator.onEyeSwitched)).RemoveListener((UnityAction)(new UnityAction(OnEyeSwitchTarget)));
				((UnityEvent)(eyesAnimator.onEyeSwitched)).AddListener((UnityAction)(new UnityAction(OnEyeSwitchTarget)));
			}
			((EyeBlinkManager)(this)).InitBlendShapeSetting();
			if (!_initialized)
			{
				((EyeBlinkManager)(this)).InitRelevantBone();
				if (!(UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(baseBone) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(headBone) == (UnityEngine.Object)(null))
				{
					((EyeBlinkManager)(this)).InitRuntimeParam();
					initBlankFlag = true;
					_initialSilenceRemaining = 1f;
					_initialized = true;
				}
			}
		}

		void IStoryFlowActorComponent.OnActorSleep()
		{
		}

		void IStoryFlowActorComponent.OnActorWake()
		{
			((EyeBlinkManager)(this)).Init();
			headRotate = ((UnityEngine.Object)(headBone) != (UnityEngine.Object)(null) ? ((Transform)(headBone)).up : Vector3.zero);
			prevHeadRotate = headRotate;
			smoothHeadRotate = headRotate;
			headRotateVelocity = (prevHeadRotateVelocity = (headRotateAcceleration = 0f));
			smoothHeadRotateVelocity = (smoothHeadRotateAcceleration = 0f);
		}

		void IStoryFlowActorComponent.OnActorSessionEnd()
		{
			_proceduralBlinkConfig = null;
			_proceduralBlinkOwner = null;
			((EyeBlinkManager)(this)).useKeepBlinkControl = ((0)) != 0;
			((EyeBlinkManager)(this)).keepBlinkingTrigger = ((0)) != 0;
			_keepCloseEyesHolders.Clear();
			AnimationClip animationClip;
			((EyeBlinkManager)(this)).customEyesCloseAnim = (AnimationClip)(animationClip = null);
			((EyeBlinkManager)(this)).customBlinkAnim = (AnimationClip)(animationClip);
			float num;
			((EyeBlinkManager)(this)).customEyesCloseAnimTime = (num = 0f);
			((EyeBlinkManager)(this)).customBlinkAnimTime = (num);
			((EyeBlinkManager)(this)).blinkFrequency = (1.5f);
			((EyeBlinkManager)(this)).blinkFrequencyRandomStrenght = (0.3f);
			((EyeBlinkManager)(this)).blinkSpeed = (0.8f);
			((EyeBlinkManager)(this)).blinkSpeedRandomStrenght = (0.2f);
			((EyeBlinkManager)(this)).blinkHoldTime = (0f);
			((EyeBlinkManager)(this)).blinkHoldTimeRandomStrenght = (0.1f);
			((EyeBlinkManager)(this)).eyesCloseBlendInTime = (0.15f);
			((EyeBlinkManager)(this)).eyesCloseBlendOutTime = (0.3f);
			isClosingEyes = false;
			preCloseEyesType = EyeOverwriteType.None;
			animCloseEyesValue = (animCloseEyesValueSmooth = 0f);
			targetBlinkDurationTime = 1f;
			((EyeBlinkManager)(this)).InitRuntimeParam();
			initBlankFlag = true;
			_initialSilenceRemaining = 1f;
		}

		private void OnDestroy()
		{
			if ((UnityEngine.Object)(eyesAnimator) != (UnityEngine.Object)(null))
			{
				((UnityEvent)(eyesAnimator.onEyeSwitched)).RemoveListener((UnityAction)(new UnityAction(OnEyeSwitchTarget)));
			}
		}

		private void Update()
		{
			((EyeBlinkManager)(this)).UpdateCloseEyesState();
			if (_initialized && (!(UnityEngine.Object)(animMaster) != (UnityEngine.Object)(null) || !(UnityEngine.Object)(animMaster.animSystem) != (UnityEngine.Object)(null) || !((LogicPerformGraphBase)(animMaster.animSystem)).IsDormant))
			{
				if (((EyeBlinkManager)(this)).useKeepBlinkControl)
				{
					((EyeBlinkManager)(this)).UpdateKeepBlinkState();
				}
				if (((EyeBlinkManager)(this)).activeProceduralBlinkConfig.blinkOnFastHeadRotate)
				{
					((EyeBlinkManager)(this)).AutoHeadRotateBlinkEye();
				}
			}
		}

		private void LateUpdate()
		{
			if (_initialized && (!(UnityEngine.Object)(animMaster) != (UnityEngine.Object)(null) || !(UnityEngine.Object)(animMaster.animSystem) != (UnityEngine.Object)(null) || !((LogicPerformGraphBase)(animMaster.animSystem)).IsDormant))
			{
				float num = StoryFlowAnimCore.StoryDeltaTime;
				_initialSilenceRemaining = Mathf.Max((0f), (_initialSilenceRemaining - num));
				initBlankFlag = _initialSilenceRemaining > 0f;
				((EyeBlinkManager)(this)).UpdateRuntimeParam((num));
				((EyeBlinkManager)(this)).RecordAnimCloseEyesValue((num));
				((EyeBlinkManager)(this)).RecordHeadTransform();
				((EyeBlinkManager)(this)).CalculateHeadMotionParam();
			}
		}

		private void UpdateKeepBlinkState()
		{
			if (((EyeBlinkManager)(this)).keepBlinkingTrigger)
			{
				((EyeBlinkManager)(this)).RandomBlinkOnce();
				((EyeBlinkManager)(this)).keepBlinkingTrigger = ((0)) != 0;
			}
			else
			{
				((EyeBlinkManager)(this)).useKeepBlinkControl = ((0)) != 0;
			}
		}

		public void BeginKeepCloseEyes(EyeOverwriteType type, float blendInTime, float blendOutTime, AnimationClip customAnim, float customAnimFrameTime, object holder)
		{
			if (holder != null)
			{
				if (!((EyeBlinkManager)(this)).UpdateHolderEntry((holder), (EyeOverwriteType)((int)type), (blendInTime), (blendOutTime), (AnimationClip)(customAnim), (customAnimFrameTime)))
				{
					_keepCloseEyesHolders.Add(new KeepCloseEyesHolder
					{
						holder = holder,
						type = type,
						blendInTime = blendInTime,
						blendOutTime = blendOutTime,
						customAnim = customAnim,
						customAnimFrameTime = customAnimFrameTime
					});
				}
				if ((UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null))
				{
					animMaster = ((UnityEngine.Component)(this)).GetComponent<CharacterPerformMaster>();
				}
			}
		}

		public void EndKeepCloseEyes(object holder)
		{
			((EyeBlinkManager)(this)).RemoveHolder((holder));
		}

		private void UpdateCloseEyesState()
		{
			if (_keepCloseEyesHolders.Count == 0)
			{
				if (isClosingEyes)
				{
					((EyeBlinkManager)(this)).OpenEyes();
				}
				return;
			}
			KeepCloseEyesHolder keepCloseEyesHolder = _keepCloseEyesHolders[_keepCloseEyesHolders.Count - 1];
			if (!isClosingEyes || preCloseEyesType != keepCloseEyesHolder.type)
			{
				((EyeBlinkManager)(this)).eyesCloseBlendInTime = (keepCloseEyesHolder.blendInTime);
				((EyeBlinkManager)(this)).eyesCloseBlendOutTime = (keepCloseEyesHolder.blendOutTime);
				((EyeBlinkManager)(this)).customEyesCloseAnim = (AnimationClip)(keepCloseEyesHolder.customAnim);
				((EyeBlinkManager)(this)).customEyesCloseAnimTime = (keepCloseEyesHolder.customAnimFrameTime);
				((EyeBlinkManager)(this)).CloseEyes((EyeOverwriteType)((int)keepCloseEyesHolder.type));
			}
		}

		private bool UpdateHolderEntry(object holder, EyeOverwriteType type, float blendInTime, float blendOutTime, AnimationClip customAnim, float customAnimFrameTime)
		{
			for (int i = 0; i < _keepCloseEyesHolders.Count; i++)
			{
				if (_keepCloseEyesHolders[i].holder == holder)
				{
					KeepCloseEyesHolder value = _keepCloseEyesHolders[i];
					value.type = type;
					value.blendInTime = blendInTime;
					value.blendOutTime = blendOutTime;
					value.customAnim = customAnim;
					value.customAnimFrameTime = customAnimFrameTime;
					_keepCloseEyesHolders[i] = value;
					return true;
				}
			}
			return false;
		}

		private void RemoveHolder(object holder)
		{
			for (int i = 0; i < _keepCloseEyesHolders.Count; i++)
			{
				if (_keepCloseEyesHolders[i].holder == holder)
				{
					_keepCloseEyesHolders.RemoveAt(i);
					break;
				}
			}
		}

		public void SetProceduralBlinkConfig(ProceduralBlinkConfig config, object owner)
		{
			_proceduralBlinkConfig = config;
			_proceduralBlinkOwner = owner;
		}

		public void ReleaseProceduralBlinkConfig(object owner)
		{
			if (_proceduralBlinkOwner == owner)
			{
				_proceduralBlinkConfig = null;
				_proceduralBlinkOwner = null;
			}
		}

		public bool TryProceduralBlink(ProceduralBlinkTrigger trigger)
		{
			if (!_initialized || !((Behaviour)(this)).isActiveAndEnabled || ((UnityEngine.Object)(animMaster) != (UnityEngine.Object)(null) && (UnityEngine.Object)(animMaster.animSystem) != (UnityEngine.Object)(null) && ((LogicPerformGraphBase)(animMaster.animSystem)).IsDormant) || (UnityEngine.Object)(_eyeBlinkProfile) == (UnityEngine.Object)(null) || !((ProceduralBlinkConfig)(((EyeBlinkManager)(this)).activeProceduralBlinkConfig)).IsTriggerEnabled((ProceduralBlinkTrigger)((int)trigger)))
			{
				return false;
			}
			float num = 1f / (((EyeBlinkManager)(this)).GetRandomParam((_eyeBlinkProfile.eventBlinkSpeed * 10f), (_eyeBlinkProfile.eventBlinkSpeedRandomStrength * 10f), ((1)) != 0) + 0.0001f);
			float num2 = ((EyeBlinkManager)(this)).GetRandomParam((_eyeBlinkProfile.eventBlinkCloseDuration), (_eyeBlinkProfile.eventBlinkCloseDurationRandomStrength), ((1)) != 0);
			return ((EyeBlinkManager)(this)).BlinkOnce((EyeOverwriteType)(0), (num), (num2));
		}

		private void OnEyeSwitchTarget()
		{
			((EyeBlinkManager)(this)).TryProceduralBlink((ProceduralBlinkTrigger)(2));
		}

		private bool BlinkOnce(EyeOverwriteType blinkType, float blendInTime, float holdTime)
		{
			if ((UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null) || !((EyeBlinkManager)(this)).CheckBlinkValid())
			{
				return false;
			}
			if (initBlankFlag)
			{
				((EyeBlinkManager)(this)).ResetRuntimeParam();
				return false;
			}
			EyesOverwritePerformConfig eyesOverwritePerformConfig = new EyesOverwritePerformConfig();
			eyesOverwritePerformConfig.overwriteType = blinkType;
			eyesOverwritePerformConfig.eyesOverwriteConfig.useEyesOverwriteAnim = true;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((EyeBlinkManager)(this)).customBlinkAnim;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnimFrameTime = ((EyeBlinkManager)(this)).customBlinkAnimTime;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime = blendInTime;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendOutTime = blendInTime + 0.15f;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnimHoldTime = holdTime;
			if (!((CharacterPerformMaster)(animMaster)).BlinkOnce((EyesOverwritePerformConfig)(eyesOverwritePerformConfig)))
			{
				return false;
			}
			((EyeBlinkManager)(this)).ResetRuntimeParam();
			return true;
		}

		private void RandomBlinkOnce()
		{
			if (!(blinkIntervalDurationTime < targetBlinkDurationTime))
			{
				float num = 1f / (((EyeBlinkManager)(this)).GetRandomParam((((EyeBlinkManager)(this)).blinkSpeed * 10f), (((EyeBlinkManager)(this)).blinkSpeedRandomStrenght * 10f), ((1)) != 0) + 0.0001f);
				float num2 = ((EyeBlinkManager)(this)).GetRandomParam((((EyeBlinkManager)(this)).blinkHoldTime), (((EyeBlinkManager)(this)).blinkHoldTimeRandomStrenght), ((1)) != 0);
				if (((EyeBlinkManager)(this)).BlinkOnce((EyeOverwriteType)(0), (num), (num2)))
				{
					targetBlinkDurationTime = 1f / (((EyeBlinkManager)(this)).GetRandomParam((((EyeBlinkManager)(this)).blinkFrequency), (((EyeBlinkManager)(this)).blinkFrequencyRandomStrenght), ((1)) != 0) + 0.0001f);
				}
			}
		}

		public bool CloseEyes(EyeOverwriteType eyesCloseType)
		{
			if ((UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null))
			{
				return false;
			}
			EyesOverwritePerformConfig eyesOverwritePerformConfig = new EyesOverwritePerformConfig();
			eyesOverwritePerformConfig.overwriteType = eyesCloseType;
			eyesOverwritePerformConfig.eyesOverwriteConfig.useEyesOverwriteAnim = true;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnim = ((EyeBlinkManager)(this)).customEyesCloseAnim;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnimFrameTime = ((EyeBlinkManager)(this)).customEyesCloseAnimTime;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendInTime = ((EyeBlinkManager)(this)).eyesCloseBlendInTime;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnimBlendOutTime = ((EyeBlinkManager)(this)).eyesCloseBlendOutTime;
			eyesOverwritePerformConfig.eyesOverwriteConfig.eyesOverwriteAnimHoldTime = 0f;
			if (((CharacterPerformMaster)(animMaster)).CloseEyes((EyesOverwritePerformConfig)(eyesOverwritePerformConfig)))
			{
				preCloseEyesType = eyesCloseType;
				isClosingEyes = true;
				return true;
			}
			return false;
		}

		public bool CloseEyes(EyesOverwritePerformConfig eyesCloseConfig)
		{
			if ((UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null))
			{
				return false;
			}
			if (eyesCloseConfig == null)
			{
				return false;
			}
			if (((CharacterPerformMaster)(animMaster)).CloseEyes((EyesOverwritePerformConfig)(eyesCloseConfig)))
			{
				preCloseEyesType = eyesCloseConfig.overwriteType;
				isClosingEyes = true;
				return true;
			}
			return false;
		}

		public bool OpenEyes()
		{
			if ((UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null))
			{
				return false;
			}
			if (((CharacterPerformMaster)(animMaster)).OpenEyes())
			{
				isClosingEyes = false;
				return true;
			}
			return false;
		}

		public bool CheckInCloseEyes()
		{
			if ((UnityEngine.Object)(animMaster) == (UnityEngine.Object)(null))
			{
				return false;
			}
			return ((CharacterPerformMaster)(animMaster)).CheckInCloseEyes();
		}

		private void InitBlendShapeSetting()
		{
			if ((UnityEngine.Object)(faceRenderer) == (UnityEngine.Object)(null))
			{
				SkinnedMeshRenderer[] array = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentsInChildren<SkinnedMeshRenderer>();
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in array)
				{
					if (((UnityEngine.Object)(skinnedMeshRenderer)).name.Contains("Face"))
					{
						faceRenderer = skinnedMeshRenderer;
						break;
					}
				}
			}
			CharacterPerformGraph characterPerformGraph = ((UnityEngine.Component)(this)).GetComponent<CharacterPerformGraph>();
			AnimTransFaceProfile animTransFaceProfile = ((UnityEngine.Object)(characterPerformGraph) != (UnityEngine.Object)(null) ? ((CharacterPerformGraph)(characterPerformGraph)).FaceProfile : null);
			_eyeBlinkProfile = ((UnityEngine.Object)(animTransFaceProfile) != (UnityEngine.Object)(null) ? animTransFaceProfile.eyeBlinkProfile : null);
			if ((UnityEngine.Object)(_eyeBlinkProfile) == (UnityEngine.Object)(null))
			{
				StoryDebug.LogWarning((string)(StoryFlowStringUtility.Concat((string)("[EyeBlinkManager] 眨眼闭眼子配置缺失，闭眼检测不生效："), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name))), ((0)) != 0);
			}
			else
			{
				minCloseEyeJudgeValue = _eyeBlinkProfile.minCloseEyeJudgeValue;
			}
		}

		private void InitRelevantBone()
		{
			baseBone = StorySceneManager.FindChildInTransform((Transform)(((UnityEngine.Component)(this)).transform), (string)(baseBoneName), (List<string>)(new List<string>
			{
				StationTemplateDataCollector.namingConvention[NamingConventionTypes.InitBoneTreeStand],
				StationTemplateDataCollector.namingConvention[NamingConventionTypes.InitBoneTreeSit]
			}));
			headBone = StorySceneManager.FindChildInTransform((Transform)(((UnityEngine.Component)(this)).transform), (string)(headBoneName), (List<string>)(new List<string>
			{
				StationTemplateDataCollector.namingConvention[NamingConventionTypes.InitBoneTreeStand],
				StationTemplateDataCollector.namingConvention[NamingConventionTypes.InitBoneTreeSit]
			}));
		}

		private void InitRuntimeParam()
		{
			blinkIntervalDurationTime = minIntervalDuration;
		}

		private void UpdateRuntimeParam(float deltaTime)
		{
			if (animCloseEyesValue > minCloseEyeJudgeValue)
			{
				((EyeBlinkManager)(this)).ResetRuntimeParam();
			}
			else
			{
				blinkIntervalDurationTime += deltaTime;
			}
		}

		private void ResetRuntimeParam()
		{
			blinkIntervalDurationTime = 0f;
		}

		private void RecordHeadTransform()
		{
			prevHeadRotate = headRotate;
			if ((UnityEngine.Object)(headBone) != (UnityEngine.Object)(null))
			{
				headRotate = ((Transform)(headBone)).up;
			}
		}

		private unsafe void CalculateHeadMotionParam()
		{
			prevHeadRotateVelocity = headRotateVelocity;
			Vector3 vector = (headRotate) - (prevHeadRotate);
			headRotateVelocity = ((Vector3*)((nint)(&vector)))->magnitude / Time.deltaTime;
			headRotateAcceleration = (headRotateVelocity - prevHeadRotateVelocity) / Time.deltaTime;
			smoothHeadRotate = Vector3.Lerp((smoothHeadRotate), (headRotate), (0.5f));
			smoothHeadRotateVelocity = Mathf.Lerp((smoothHeadRotateVelocity), (headRotateVelocity), (0.5f));
			smoothHeadRotateAcceleration = Mathf.Lerp((smoothHeadRotateAcceleration), (headRotateAcceleration), (0.5f));
		}

		private void RecordAnimCloseEyesValue(float deltaTime)
		{
			float num = 0f;
			if ((UnityEngine.Object)(_eyeBlinkProfile) != (UnityEngine.Object)(null) && (UnityEngine.Object)(faceRenderer) != (UnityEngine.Object)(null))
			{
				StoryFlowSysEyeClosureCoefficient[] eyeClosureCoefficients = _eyeBlinkProfile.eyeClosureCoefficients;
				float num2 = 0f;
				float num3 = 0f;
				for (int i = 0; i < eyeClosureCoefficients.Length; i++)
				{
					float num4 = BlendShapeBridge.GetWeightByName((SkinnedMeshRenderer)(faceRenderer), (string)(eyeClosureCoefficients[i].bsName)) / 100f;
					num2 += eyeClosureCoefficients[i].leftCoefficient * num4;
					num3 += eyeClosureCoefficients[i].rightCoefficient * num4;
				}
				num = Mathf.Clamp01((Mathf.Max((num2), (num3)))) * 100f;
			}
			animCloseEyesValue = num;
			animCloseEyesValueSmooth = Mathf.Lerp((animCloseEyesValueSmooth), (num), (10f * deltaTime));
		}

		private void AutoHeadRotateBlinkEye()
		{
			if (smoothHeadRotateAcceleration > minAutoCompleteBlinkHeadRotateAcceleration)
			{
				((EyeBlinkManager)(this)).TryProceduralBlink((ProceduralBlinkTrigger)(3));
			}
		}

		private bool CheckBlinkValid()
		{
			if (animCloseEyesValue <= minCloseEyeJudgeValue && blinkIntervalDurationTime >= minIntervalDuration)
			{
				return true;
			}
			return false;
		}

		private float GetRandomParam(float baseValue, float randomStrength, bool positive)
		{
			if (randomStrength < 0f)
			{
				randomStrength = 0f - randomStrength;
			}
			float num = baseValue + UnityEngine.Random.Range((0f - randomStrength), (randomStrength));
			if (positive)
			{
				return Mathf.Clamp((num), (0f), (baseValue + randomStrength));
			}
			return num;
		}

		private void OnDrawGizmos()
		{
		}
	}
}
