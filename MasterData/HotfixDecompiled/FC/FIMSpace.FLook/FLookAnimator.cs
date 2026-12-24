namespace FIMSpace.FLook
{
	[AddComponentMenu("FImpossible Creations/Look Animator 2")]
	[DefaultExecutionOrder(-10)]
	[ExecuteAlways]
	public class FLookAnimator : MonoBehaviour, IDropHandler, IEventSystemHandler, IFHierarchyIcon
	{
		[Serializable]
		public class CompensationBone
		{
			public Transform Transform;

			private Vector3 compensatedPosition;

			private Quaternion compensatedRotation;

			private Quaternion lastFinalLocalRotation;

			private Quaternion lastKeyframeLocalRotation;

			private Vector3 lastFinalLocalPosition;

			private Vector3 lastKeyframeLocalPosition;

			public CompensationBone(Transform t)
			{
				Transform = t;
				if ((bool)t)
				{
					lastKeyframeLocalPosition = t.localPosition;
					lastKeyframeLocalRotation = t.localRotation;
				}
			}

			public void RefreshCompensationFrame()
			{
				compensatedPosition = Transform.position;
				compensatedRotation = Transform.rotation;
			}

			public void CheckForZeroKeyframes()
			{
				if (lastFinalLocalRotation.QIsSame(Transform.localRotation))
				{
					Transform.localRotation = lastKeyframeLocalRotation;
					compensatedRotation = Transform.rotation;
				}
				else
				{
					lastKeyframeLocalRotation = Transform.localRotation;
				}
				if (lastFinalLocalPosition.VIsSame(Transform.localPosition))
				{
					Transform.localPosition = lastKeyframeLocalPosition;
					compensatedPosition = Transform.position;
				}
				else
				{
					lastKeyframeLocalPosition = Transform.localPosition;
				}
			}

			public void SetRotationCompensation(float weight)
			{
				if (weight > 0f)
				{
					if (weight >= 1f)
					{
						Transform.rotation = compensatedRotation;
					}
					else
					{
						Transform.rotation = Quaternion.LerpUnclamped(Transform.rotation, compensatedRotation, weight);
					}
					lastFinalLocalRotation = Transform.localRotation;
				}
			}

			public void SetPositionCompensation(float weight)
			{
				if (weight > 0f)
				{
					if (weight >= 1f)
					{
						Transform.position = compensatedPosition;
					}
					else
					{
						Transform.position = Vector3.LerpUnclamped(Transform.position, compensatedPosition, weight);
					}
					lastFinalLocalPosition = Transform.localPosition;
				}
			}
		}

		[Serializable]
		public class LookBone
		{
			public Transform Transform;

			public Quaternion animatedStaticRotation;

			public Vector3 animatedStaticPosition;

			public Quaternion targetStaticRotation;

			public Quaternion localStaticRotation;

			public Quaternion finalRotation;

			public Quaternion lastKeyframeLocalRotation;

			public Quaternion lastFinalLocalRotation;

			public float lookWeight = 1f;

			public float lookWeightB = 1f;

			public float motionWeight = 1f;

			public LookBone(Transform t)
			{
				Transform = t;
			}

			public void RefreshStaticTransform(Transform baseT, Quaternion mBase2LookBone, bool hard = true)
			{
				targetStaticRotation = Transform.rotation;
				animatedStaticPosition = Transform.position;
				if (hard)
				{
					animatedStaticRotation = targetStaticRotation;
				}
				else
				{
					animatedStaticRotation = baseT.rotation * mBase2LookBone;
				}
			}

			public static Quaternion CalculateStaticRotation(Transform baseT, Quaternion mBase2LookBone)
			{
				return baseT.rotation * mBase2LookBone;
			}

			internal void CalculateMotion(Quaternion targetLook, float overallWeightMultiplier, float delta, float mainWeight)
			{
				Quaternion targetRot = GetTargetRot(targetLook, motionWeight * overallWeightMultiplier);
				finalRotation = Quaternion.LerpUnclamped(Transform.rotation, targetRot * Transform.rotation, mainWeight);
			}

			public void CheckForZeroKeyframes()
			{
				if (lastFinalLocalRotation.QIsSame(Transform.localRotation))
				{
					Transform.localRotation = lastKeyframeLocalRotation;
				}
				else
				{
					lastKeyframeLocalRotation = Transform.localRotation;
				}
			}

			internal Quaternion GetTargetRot(Quaternion targetLook, float weight)
			{
				if (!(targetLook.x * targetLook.x + targetLook.y * targetLook.y + targetLook.z * targetLook.z + targetLook.w * targetLook.w > 1E-08f))
				{
					return Quaternion.identity;
				}
				return Quaternion.LerpUnclamped(Quaternion.identity, targetLook, weight);
			}
		}

		public enum EEasingType
		{
			CubicEaseInOut,
			SmoothStepEaseInOut,
			QuinticEaseInOut
		}

		public enum EReferenceType
		{
			Root,
			Head
		}

		public enum EEditorLookCategory
		{
			Setup,
			Tweak,
			Limit,
			Features,
			Corrections
		}

		public enum EFAxisFixOrder
		{
			Parental,
			FromBased,
			FullManual,
			ZYX,
			Reference
		}

		public enum EFHeadLookState
		{
			Null,
			Following,
			OutOfMaxRotation,
			ClampedAngle,
			OutOfMaxDistance
		}

		public enum EFFollowMode
		{
			FollowObject,
			LocalOffset,
			WorldOffset,
			ToFollowSpaceOffset,
			FollowJustPosition
		}

		public enum EFDeltaType
		{
			DeltaTime,
			SmoothDeltaTime,
			UnscaledDeltaTime,
			FixedDeltaTime
		}

		public enum EFAnimationStyle
		{
			SmoothDamp,
			FastLerp,
			Linear
		}

		private float prevFalloffValue = -1f;

		private float[] baseWeights;

		private float[] targetWeights;

		private EEasingType _easingType;

		private bool _isSmoothTransitioning;

		private bool _isCalibratingPose;

		private Quaternion _smoothTransitionStartRotation = Quaternion.identity;

		private float _smoothTransitionCurrentTime;

		private float _smoothTransitionDuration;

		private const float BaseTransitionTime = 0.3f;

		private const float HorizontalTimePerDegree = 0.012f;

		private const float VerticalTimePerDegree = 0.045f;

		private const float MinTransitionDuration = 0.6f;

		private const float MaxTransitionDuration = 2f;

		private bool _lookAmountBlending;

		private float _lookAmountBlendFrom;

		private float _lookAmountBlendTo;

		private float _lookAmountBlendDuration;

		private float _lookAmountBlendElapsed;

		public int ParentalOffsetsV = 2;

		private Vector3 finalLookPosition = Vector3.zero;

		private Quaternion additiveLookRotationReference = Quaternion.identity;

		private float delta;

		private float animatedMotionWeight;

		private float _veloMotionWeight;

		[Tooltip("Seconds to smoothly blend look influence in/out when entering/leaving look (lost target, out of max rotation/distance). 0 = instant.")]
		public float MotionWeightBlendTime = 0.25f;

		[Tooltip("If your neck bones are rotated in a wrong way, you can try putting here parent game object of last back bone in chain")]
		public Transform ParentalReferenceBone;

		private Quaternion _parentalBackParentRot;

		private Quaternion _rootReferenceHeadLocalRotation = Quaternion.identity;

		private Vector2 _parentalAngles = Vector2.zero;

		private Vector3 _rootForwardReferenceForward = Vector3.forward;

		private Vector3 _rootForwardReferenceUp = Vector3.up;

		private Vector3 _rootForwardDynamicUp = Vector3.up;

		private Vector2 _smoothedParentalAngles = Vector2.zero;

		private Vector2 _veloParentalAngles = Vector2.zero;

		private bool _useStableStateYaw;

		private float _stableStateYaw;

		[Tooltip("Root-mode per-frame look angle smoothing time (seconds). 0 = no smoothing (instant). Higher = smoother but slower follow.")]
		public float RootAngleSmoothTime = 0.12f;

		private Coroutine switchLookingTransitionCoroutine;

		private Vector3 unclampedLookAngles = Vector3.zero;

		private Vector3 _preLookAboveLookAngles = Vector3.zero;

		private float _rememberSideLookHorizontalAngle;

		private EFHeadLookState previousState;

		private float whenAboveGoBackDuration;

		private float whenAboveGoBackTimer;

		private float _whenAboveGoBackVelo;

		private float _whenAboveGoBackVerticalVelo;

		private Vector2 whenAboveGoBackAngles;

		private Transform activeLookTarget;

		private Vector3 activeLookPosition;

		private Transform preActiveLookTarget;

		private bool isLooking;

		private bool overrideRefInitialized;

		private UniRotateBone headOv;

		private EReferenceType _referenceType;

		private bool _refreshReferencePose;

		private float _pendingReferenceFollowWeight;

		public int BackBonesCount;

		public int _preBackBonesCount;

		public List<LookBone> LookBones;

		[Tooltip("When target to follow is null then head will stop moving instead of going back to look in forward direction")]
		public bool NoTargetHeadStops;

		private Quaternion targetLookRotation = Quaternion.identity;

		protected bool initialized;

		public bool _editor_hideEyes;

		public string _editor_displayName = "Look Animator 2";

		public EEditorLookCategory _Editor_Category;

		[Tooltip("Lead / Head bone - head of look chain")]
		public Transform LeadBone;

		[Tooltip("Base root transform - object which moves / rotates - character transform / game object")]
		public Transform BaseTransform;

		private Quaternion _MBaseT2LeadB = new Quaternion(0.5f, -0.5f, -0.5f, 0.5f);

		[FormerlySerializedAs("FaloffValue")]
		[Tooltip("Falloff value of how weight of animation should be spread over bones")]
		public float FalloffValue = 0.35f;

		[FormerlySerializedAs("FaloffValueB")]
		public float FalloffValueBigAngle = 1.1f;

		[Tooltip("When character is looking far back in big angle or far high, you can automate weights falloff value")]
		public bool BigAngleAutomation;

		[Tooltip("When character is looking far back in big angle or far high, you can automate compensation values")]
		public bool BigAngleAutomationCompensation;

		[Tooltip("If bone weights spread should be computed automatically or by hand")]
		public bool AutoBackbonesWeights = true;

		[Tooltip("When you want use curve for more custom falloff or define it by simple slider - 'FalloffValue'")]
		public bool CurveSpread;

		[Tooltip("Configurable rotation weight placed over back bones - when you will use for example spine bones, here you can define how much will they rotate towards target in reference to other animated bones")]
		public AnimationCurve BackBonesFalloff = AnimationCurve.Linear(0f, 1f, 1f, 0.1f);

		[Header("bone is rotated by script (drag & drop here)", order = 3)]
		[Header("If you don't want arms to be rotated when spine", order = 1)]
		public List<CompensationBone> CompensationBones;

		[Range(0f, 1f)]
		public float CompensationWeight = 0.5f;

		[Range(0f, 1f)]
		public float CompensationWeightB = 0.5f;

		[Range(0f, 1f)]
		public float CompensatePositions;

		[Range(0f, 1f)]
		public float CompensatePositionsB;

		private float targetCompensationWeight = 0.5f;

		private float targetCompensationPosWeight;

		private float _compWeightBlendFrom;

		private float _compWeightBlendTo;

		private float _compWeightBlendDuration;

		private float _compWeightBlendElapsed;

		private bool _compWeightBlending;

		[Tooltip("If you want look animator to stop computing when choosed mesh is not visible in any camera view (editor's scene camera is detecting it too)")]
		public Renderer OptimizeWithMesh;

		[Tooltip("Object which will be main target of look.\n\nYou can use feature called 'Moment Target' to look at other object for a moment then look back on ObjectToFollow - check LookAnimator.SetMomentLookTarget()")]
		public Transform ObjectToFollow;

		[Tooltip("Position offset on 'ObjectToFollow'")]
		public Vector3 FollowOffset;

		[Tooltip("If 'FollowOffset' should be world position translation\n\nor target object local space translation\n\nor we don't want to use ObjectToFollow and use just 'FollowOffset' position.")]
		public EFFollowMode FollowMode;

		[Tooltip("This variable is making rotation animation become very smooth (but also slower).\nIt is enabling smooth rotation transition in bone rotations")]
		[Range(0f, 1f)]
		public float UltraSmoother;

		[Header("Look forward if this angle is exceeded", order = 1)]
		[Range(25f, 180f)]
		[Tooltip("If target is too much after transform's back we smooth rotating head back to default animation's rotation")]
		public float StopLookingAbove = 180f;

		[Tooltip("If object in rotation range should be detected only when is nearer than 'StopLookingAbove' to avoid stuttery target changes")]
		[Range(0.1f, 1f)]
		public float StopLookingAboveFactor = 1f;

		[Range(0f, 1f)]
		[Tooltip("If your character moves head too fast when loosing / changing target, here you can adjust it")]
		public float ChangeTargetSmoothing;

		[Tooltip("Switch to enable advanced settings for back bones falloff")]
		public bool AdvancedFalloff;

		[Tooltip("Max distance to target object to lost interest in it.\nValue = 0 -> Not using distance limits.\nWhen you have moment target - after exceeding distance moment target will be forgotten!")]
		public float MaximumDistance;

		[Tooltip("When Character is looking at something on his back but more on his right he look to right, when target suddenly goes more on his left and again to right very frequently you can set with this variable range from which rotating head to opposide shoulder side should be triggered to prevent strange looking behaviour when looking at dynamic objects")]
		[FPD_Suffix(0f, 45f, FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float HoldRotateToOppositeUntil;

		[Range(0f, 1f)]
		[Tooltip("If object in range should be detected only when is nearer than 'MaxDistance' to avoid stuttery target changes")]
		public float MaxOutDistanceFactor;

		[Tooltip("If distance should be measured not using Up (y) axis")]
		public bool Distance2D;

		[Tooltip("Offsetting point from which we want to measure distance to target")]
		public Vector3 DistanceMeasurePoint;

		[FPD_Suffix(0f, 45f, FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		[Tooltip("Minimum angle needed to trigger head follow movement. Can be useful to make eyes move first and then head when angle is bigger")]
		public float LookWhenAbove;

		private float animatedLookWhenAbove;

		[FPD_Suffix(0f, 45f, FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		[Tooltip("Separated start look angle for vertical look axis\n\nWhen Zero it will have same value as 'LookWhenAbove'")]
		public float LookWhenAboveVertical;

		private float animatedLookWhenAboveVertical;

		[Tooltip("Head going back looking in front of target after this amount of seconds")]
		[FPD_Suffix(0f, 3f, FPD_SuffixAttribute.SuffixMode.FromMinToMax, "sec", true, 0)]
		public float WhenAboveGoBackAfter;

		[Tooltip("Head going back looking in front of target after this amount of seconds")]
		[FPD_Suffix(0f, 3f, FPD_SuffixAttribute.SuffixMode.FromMinToMax, "sec", true, 0)]
		public float WhenAboveGoBackAfterVertical;

		[Tooltip("Head going back looking in front of target after this amount of seconds")]
		[FPD_Suffix(0.05f, 1f, FPD_SuffixAttribute.SuffixMode.FromMinToMax, "sec", true, 0)]
		public float WhenAboveGoBackDuration = 0.2f;

		[FPD_Suffix(0f, 90f, FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		[Tooltip("Rotating towards target slower when target don't need much angle to look at")]
		public float StartLookElasticRangeX;

		[FPD_Suffix(0f, 90f, FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		[Tooltip("Separated elastic start angle for vertical look axis\n\nIf zero then value will be same like 'StartLookElasticRange'")]
		public float StartLookElasticRangeY;

		[Header("Limits for rotation | Horizontal: X Vertical: Y")]
		public Vector2 XRotationLimits = new Vector2(-80f, 80f);

		[FPD_Suffix(0f, 60f, FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		[Tooltip("Making clamp ranges elastic, so when it starts to reach clamp value it slows like muscles needs more effort")]
		public float XElasticRange;

		[Tooltip("When head want go back to default state of looking, it will blend with default animation instead of changing values of rotation variables to go back")]
		public bool LimitHolder = true;

		public Vector2 YRotationLimits = new Vector2(-50f, 50f);

		[Tooltip("Making clamp ranges elastic, so when it starts to reach clamp value it slows like muscles needs more effort")]
		[FPD_Suffix(0f, 45f, FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float YElasticRange;

		[FPD_Percentage(0f, 1f, false, true, "%", false)]
		[Tooltip("You can use this variable to blend intensity of look animator motion over skeleton animation\n\nValue = 1: Animation with Look Animator motion\nValue = 0: Only skeleton animation")]
		public float LookAnimatorAmount = 1f;

		[Tooltip("Freezes reference start look position in x and z axes to avoid re-reaching max rotation limits when hips etc. are rotating in animation clip.\n\nIf your character is crouching or so, you would like to have this parameter disabled")]
		public bool AnchorStartLookPoint = true;

		[Tooltip("[When some of your bones are rotating making circles]\n\nDon't set hard rotations for bones, use animation rotation and add rotation offset to bones so animation's rotations are animated correctly (useful when using attack animations for example)")]
		public bool SyncWithAnimator = true;

		[FPD_Percentage(0f, 3f, true, true, "%", false)]
		[Tooltip("When you want create strange effects - this variable will overrotate bones")]
		public float WeightsMultiplier = 1f;

		[Range(0.1f, 2.5f)]
		[Tooltip("If speed of looking toward target should be limited then lower this value")]
		public float MaxRotationSpeed = 2.5f;

		[Tooltip("When character is rotating and head is rotating with it instead of keep focusing on target, change this value higher")]
		[Range(0f, 1f)]
		public float BaseRotationCompensation;

		[Tooltip("If your skeleton have not animated keyframes in animation clip then bones would start doing circles with this option disabled\n\nIn most cases all keyframes are filled, if you're sure for baked keyframes you can disable this option to avoid some not needed calculations")]
		public bool DetectZeroKeyframes = true;

		[Tooltip("Delta Time for Look Animator calculations")]
		public EFDeltaType DeltaType;

		[Tooltip("Multiplier for delta time resulting in changed speed of calculations for Look Animator")]
		public float SimulationSpeed = 1f;

		[Tooltip("It will make head animation stiff but perfectly looking at target")]
		[Range(0f, 1f)]
		public float OverrideHeadForPerfectLookDirection;

		[Tooltip("With crazy flipped axes from models done in different modelling softwares, sometimes you have to change axes order for Quaternion.LookRotation to work correctly")]
		public EFAxisFixOrder FixingPreset = EFAxisFixOrder.Reference;

		[Tooltip("If your model is not facing 'Z' axis (blue) you can adjust it with this value")]
		public Vector3 ModelForwardAxis = Vector3.forward;

		[Tooltip("If your model is not pointing up 'Y' axis (green) you can adjust it with this value")]
		public Vector3 ModelUpAxis = Vector3.up;

		[Tooltip("If your look bones are not facing 'Y' axis (green) you can adjust it with this value")]
		public Vector3 LookBoneForwardAxis = Vector3.up;

		[Tooltip("If your look bones upwards are not pointing up 'Negate X' axis (- red) you can adjust it with this value")]
		public Vector3 LookBoneUpAxis = Vector3.left;

		[Tooltip("If your look bones rightwards are not pointing right 'Negate Z' axis (- blue) you can adjust it with this value")]
		public Vector3 LookBoneRightAxis = Vector3.back;

		[Tooltip("Additional degrees of rotations for head look - for simple correction, sometimes you have just to rotate head in y axis by 90 degrees")]
		public Vector3 RotationOffset = new Vector3(0f, 0f, 0f);

		[Tooltip("[ADVANCED] Axes multiplier for custom fixing flipped armature rotations")]
		public Vector3 RotCorrectionMultiplier = new Vector3(1f, 1f, 1f);

		[Tooltip("View debug rays in scene window")]
		public bool DebugRays;

		[Tooltip("Animation curve mode for rotating toward target")]
		public EFAnimationStyle AnimationStyle;

		private float _overrideTransitionTime;

		public EFHeadLookState LookState { get; protected set; }

		public string EditorIconPath
		{
			get
			{
				if (PlayerPrefs.GetInt("AnimsH", 1) == 0)
				{
					return "";
				}
				return "Look Animator/LookAnimator_SmallIcon";
			}
		}

		public bool UseBoneOffsetRotation => SyncWithAnimator;

		public bool UpdateManual { get; set; }

		public void SwitchLooking(bool? enableLooking = null, float transitionTime = 0.2f, Action callback = null)
		{
			bool enableAnimation = true;
			if (!enableLooking.HasValue)
			{
				if (LookAnimatorAmount > 0.5f)
				{
					enableAnimation = false;
				}
			}
			else if (enableLooking == false)
			{
				enableAnimation = false;
			}
			if (switchLookingTransitionCoroutine != null)
			{
				StopCoroutine(switchLookingTransitionCoroutine);
			}
			switchLookingTransitionCoroutine = StartCoroutine(SwitchLookingTransition(transitionTime, enableAnimation, callback));
		}

		public void SwitchLookingAmount(float lookingAmount, float transitionScale = 1f, Action callback = null)
		{
			if (switchLookingTransitionCoroutine != null)
			{
				StopCoroutine(switchLookingTransitionCoroutine);
			}
			switchLookingTransitionCoroutine = StartCoroutine(SwitchLookingTransition(transitionScale, lookingAmount, callback));
		}

		public void SwitchLooking(bool enable = true)
		{
			SwitchLooking(enable, 0.5f);
		}

		public void SetLookTarget(Transform transform)
		{
			ObjectToFollow = transform;
		}

		public void SetLookPosition(Vector3 targetPosition)
		{
			FollowMode = EFFollowMode.FollowJustPosition;
			FollowOffset = targetPosition;
		}

		public Vector2 GetUnclampedLookAngles()
		{
			return unclampedLookAngles;
		}

		public EFHeadLookState GetCurrentLookState()
		{
			return LookState;
		}

		public void SetAutoWeightsDefault()
		{
			CalculateRotationWeights(FalloffValue);
			if (!BigAngleAutomation)
			{
				for (int i = 1; i < LookBones.Count; i++)
				{
					LookBones[i].lookWeight = targetWeights[i];
					LookBones[i].motionWeight = targetWeights[i];
				}
			}
			else
			{
				for (int j = 1; j < LookBones.Count; j++)
				{
					LookBones[j].lookWeight = targetWeights[j];
				}
			}
		}

		public void UpdateAutomationWeights()
		{
			float t = Mathf.InverseLerp(45f, 170f, Mathf.Abs(unclampedLookAngles.y));
			for (int i = 0; i < LookBones.Count; i++)
			{
				LookBones[i].motionWeight = Mathf.LerpUnclamped(LookBones[i].lookWeight, LookBones[i].lookWeightB, t);
			}
		}

		public void RefreshBoneMotionWeights()
		{
			for (int i = 1; i < LookBones.Count; i++)
			{
				LookBones[i].motionWeight = LookBones[i].lookWeight;
			}
		}

		public float[] CalculateRotationWeights(float falloff)
		{
			if (LookBones.Count > 1)
			{
				float num = 0f;
				if (baseWeights == null)
				{
					baseWeights = new float[LookBones.Count];
				}
				if (baseWeights.Length != LookBones.Count)
				{
					baseWeights = new float[LookBones.Count];
				}
				if (targetWeights == null)
				{
					targetWeights = new float[LookBones.Count];
				}
				if (targetWeights.Length != LookBones.Count)
				{
					targetWeights = new float[LookBones.Count];
				}
				if (BackBonesFalloff.length < 2 || !CurveSpread)
				{
					CalculateWeights(baseWeights);
					for (int i = 0; i < baseWeights.Length; i++)
					{
						num += baseWeights[i];
					}
					float b = 1f / (float)(LookBones.Count - 1);
					for (int j = 1; j < LookBones.Count; j++)
					{
						targetWeights[j] = Mathf.LerpUnclamped(baseWeights[j - 1], b, falloff * 1.25f);
					}
				}
				else
				{
					num = 0f;
					float num2 = 1f;
					float num3 = 1f / (float)(LookBones.Count - 1);
					for (int k = 1; k < LookBones.Count; k++)
					{
						targetWeights[k] = BackBonesFalloff.Evaluate(num3 * (float)k) / num2;
						num += targetWeights[k];
					}
					for (int l = 1; l < LookBones.Count; l++)
					{
						targetWeights[l] /= num;
					}
				}
			}
			return targetWeights;
		}

		private void CalculateWeights(float[] weights)
		{
			float num = 1f;
			float num2 = 0.75f;
			float num3 = num;
			weights[0] = num * num2 * 0.65f;
			num3 -= weights[0];
			for (int i = 1; i < weights.Length - 1; i++)
			{
				num3 -= (weights[i] = num3 / (1f + (1f - num2)) * num2);
			}
			weights[weights.Length - 1] = num3;
			num3 = 0f;
		}

		private float CalculateTransitionDuration(float horizontalAngle, float verticalAngle)
		{
			return Mathf.Clamp(0.3f + horizontalAngle * 0.012f + verticalAngle * 0.045f, 0.6f, 2f);
		}

		private void CalculateAngleDifferences(Quaternion oldRotation, Quaternion newRotation, out float horizontalAngle, out float verticalAngle)
		{
			Vector3 normalized = (newRotation * Quaternion.Inverse(oldRotation) * BaseTransform.rotation * Vector3.forward).normalized;
			Vector3 vector = normalized - Vector3.Dot(normalized, BaseTransform.rotation * Vector3.up) * (BaseTransform.rotation * Vector3.up);
			horizontalAngle = 0f;
			float magnitude = vector.magnitude;
			if (magnitude > 0.0001f)
			{
				horizontalAngle = Vector3.Angle(BaseTransform.rotation * Vector3.forward, vector / magnitude);
			}
			verticalAngle = Mathf.Acos(Mathf.Clamp01(magnitude)) * 57.29578f;
		}

		private float ApplyEasing(float t)
		{
			return _easingType switch
			{
				EEasingType.CubicEaseInOut => CubicEaseInOut(t), 
				EEasingType.SmoothStepEaseInOut => SmoothStepEaseInOut(t), 
				EEasingType.QuinticEaseInOut => QuinticEaseInOut(t), 
				_ => t, 
			};
		}

		private float CubicEaseInOut(float t)
		{
			if (!(t < 0.5f))
			{
				return 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
			}
			return 4f * t * t * t;
		}

		private float SmoothStepEaseInOut(float t)
		{
			return Mathf.SmoothStep(0f, 1f, t);
		}

		private float QuinticEaseInOut(float t)
		{
			if (!(t < 0.5f))
			{
				return 1f - Mathf.Pow(-2f * t + 2f, 5f) / 2f;
			}
			return 16f * t * t * t * t * t;
		}

		private Quaternion ApplySmoothTransition(Quaternion newTargetRotation)
		{
			if (_isCalibratingPose)
			{
				_isCalibratingPose = false;
				if (_overrideTransitionTime > 0f)
				{
					_smoothTransitionDuration = _overrideTransitionTime;
				}
				else
				{
					CalculateAngleDifferences(targetLookRotation, newTargetRotation, out var horizontalAngle, out var verticalAngle);
					_smoothTransitionDuration = CalculateTransitionDuration(horizontalAngle, verticalAngle);
				}
				_smoothTransitionCurrentTime = 0f;
				_isSmoothTransitioning = true;
				return _smoothTransitionStartRotation;
			}
			if (_isSmoothTransitioning)
			{
				_smoothTransitionCurrentTime += delta;
				float num = Mathf.Clamp01(_smoothTransitionCurrentTime / _smoothTransitionDuration);
				float t = ApplyEasing(num);
				Quaternion result = Quaternion.Slerp(_smoothTransitionStartRotation, newTargetRotation, t);
				if (num >= 1f)
				{
					_isSmoothTransitioning = false;
					return newTargetRotation;
				}
				return result;
			}
			return newTargetRotation;
		}

		public void StartSmoothTransition()
		{
			_smoothTransitionStartRotation = targetLookRotation;
			_isCalibratingPose = true;
			_isSmoothTransitioning = false;
		}

		public void BlendToCompensationWeight(float targetWeight, float blendDuration)
		{
			targetWeight = Mathf.Clamp01(targetWeight);
			if (Mathf.Approximately(targetWeight, CompensationWeight))
			{
				_compWeightBlending = false;
				CompensationWeight = targetWeight;
				return;
			}
			if (blendDuration <= 0f)
			{
				_compWeightBlending = false;
				CompensationWeight = targetWeight;
				return;
			}
			_compWeightBlendFrom = CompensationWeight;
			_compWeightBlendTo = targetWeight;
			_compWeightBlendDuration = blendDuration;
			_compWeightBlendElapsed = 0f;
			_compWeightBlending = true;
		}

		private void AdvanceCompensationWeightBlend()
		{
			if (_compWeightBlending)
			{
				_compWeightBlendElapsed += delta;
				float num = ((_compWeightBlendDuration > 0f) ? Mathf.Clamp01(_compWeightBlendElapsed / _compWeightBlendDuration) : 1f);
				CompensationWeight = Mathf.Lerp(_compWeightBlendFrom, _compWeightBlendTo, num);
				if (num >= 1f)
				{
					_compWeightBlending = false;
				}
			}
		}

		public void BlendToLookAnimatorAmount(float targetAmount, float blendDuration)
		{
			targetAmount = Mathf.Clamp01(targetAmount);
			if (Mathf.Approximately(targetAmount, LookAnimatorAmount))
			{
				_lookAmountBlending = false;
				LookAnimatorAmount = targetAmount;
				return;
			}
			if (blendDuration <= 0f)
			{
				_lookAmountBlending = false;
				LookAnimatorAmount = targetAmount;
				return;
			}
			_lookAmountBlendFrom = LookAnimatorAmount;
			_lookAmountBlendTo = targetAmount;
			_lookAmountBlendDuration = blendDuration;
			_lookAmountBlendElapsed = 0f;
			_lookAmountBlending = true;
		}

		private void AdvanceLookAnimatorAmountBlend()
		{
			if (_lookAmountBlending)
			{
				_lookAmountBlendElapsed += delta;
				float num = ((_lookAmountBlendDuration > 0f) ? Mathf.Clamp01(_lookAmountBlendElapsed / _lookAmountBlendDuration) : 1f);
				LookAnimatorAmount = Mathf.Lerp(_lookAmountBlendFrom, _lookAmountBlendTo, num);
				if (num >= 1f)
				{
					_lookAmountBlending = false;
				}
			}
		}

		private void AnimateBonesParental(float d)
		{
			for (int num = LookBones.Count - 1; num >= 1; num--)
			{
				LookBones[num].CalculateMotion(targetLookRotation, WeightsMultiplier, d, animatedMotionWeight);
			}
			LookBones[0].CalculateMotion(targetLookRotation, WeightsMultiplier, d, animatedMotionWeight);
		}

		public void ResetLookMotionWeight()
		{
			animatedMotionWeight = 0f;
			_veloMotionWeight = 0f;
		}

		private void UpdateLookMotionWeight()
		{
			float target = ((activeLookTarget != null && LookState != EFHeadLookState.OutOfMaxRotation && LookState != EFHeadLookState.OutOfMaxDistance && LookState != EFHeadLookState.Null) ? 1f : 0f);
			if (MotionWeightBlendTime > 0f && delta > 0f)
			{
				animatedMotionWeight = Mathf.SmoothDamp(animatedMotionWeight, target, ref _veloMotionWeight, MotionWeightBlendTime, float.PositiveInfinity, delta);
			}
			else
			{
				animatedMotionWeight = target;
			}
		}

		private void SmoothWeightLookAnimation()
		{
			RefreshRootForwardReferenceFromCurrentTarget();
			Quaternion newTargetRotation = Quaternion.Lerp(Quaternion.identity, additiveLookRotationReference, LookAnimatorAmount);
			targetLookRotation = ApplySmoothTransition(newTargetRotation);
			UpdateLookMotionWeight();
			SetTargetBonesRotations();
		}

		private void RefreshRootForwardReferenceFromCurrentTarget()
		{
			if (_referenceType == EReferenceType.Root)
			{
				TargetingUpdate();
				finalLookPosition = activeLookPosition;
				if ((bool)activeLookTarget)
				{
					Vector3 normalized = (finalLookPosition - GetLookStartMeasurePosition()).normalized;
					additiveLookRotationReference = LookRotationReference(normalized);
				}
				else
				{
					additiveLookRotationReference = Quaternion.identity;
				}
			}
		}

		private void SetTargetBonesRotations()
		{
			AnimateBonesParental(1f);
		}

		private Quaternion LookRotationReference(Vector3 direction)
		{
			if (_referenceType == EReferenceType.Root)
			{
				return CalculateRootForwardAdditiveRotation(direction);
			}
			_useStableStateYaw = false;
			_parentalBackParentRot = LookBones[0].animatedStaticRotation;
			Vector3 vector = Quaternion.Inverse(_parentalBackParentRot) * direction.normalized;
			_parentalAngles.y = AngleAroundAxis(LookBoneForwardAxis, vector, LookBoneUpAxis);
			Vector3 axis = Vector3.Cross(LookBoneUpAxis, vector);
			Vector3 firstDirection = vector - Vector3.Project(vector, LookBoneUpAxis);
			_parentalAngles.x = AngleAroundAxis(firstDirection, vector, axis);
			_parentalAngles = LimitAnglesCalculations(_parentalAngles);
			Vector3 referenceRightDir = Vector3.Cross(LookBoneUpAxis, LookBoneForwardAxis);
			return ParentalRotationMaths(referenceRightDir, _parentalAngles.x, _parentalAngles.y);
		}

		private Quaternion CalculateRootForwardAdditiveRotation(Vector3 direction)
		{
			RefreshRootForwardReferenceAxes();
			_parentalBackParentRot = GetRootReferenceParentRotation() * _rootReferenceHeadLocalRotation;
			Vector3 vector = Quaternion.Inverse(_parentalBackParentRot) * direction.normalized;
			_parentalAngles.y = AngleAroundAxis(_rootForwardReferenceForward, vector, _rootForwardReferenceUp);
			Vector3 axis = Vector3.Cross(_rootForwardReferenceUp, vector);
			Vector3 firstDirection = vector - Vector3.Project(vector, _rootForwardReferenceUp);
			_parentalAngles.x = AngleAroundAxis(firstDirection, vector, axis);
			Vector3 secondDirection = Quaternion.Inverse(BaseTransform.rotation) * direction.normalized;
			_stableStateYaw = AngleAroundAxis(ModelForwardAxis.normalized, secondDirection, ModelUpAxis.normalized);
			_useStableStateYaw = true;
			_parentalAngles = LimitAnglesCalculations(_parentalAngles);
			if (RootAngleSmoothTime > 0f && delta > 0f)
			{
				_smoothedParentalAngles = Vector2.SmoothDamp(_smoothedParentalAngles, _parentalAngles, ref _veloParentalAngles, RootAngleSmoothTime, float.PositiveInfinity, delta);
			}
			else
			{
				_smoothedParentalAngles = _parentalAngles;
			}
			Vector3 referenceRightDir = Vector3.Cross(_rootForwardReferenceUp, _rootForwardReferenceForward);
			return BuildRootForwardAdditiveRotation(referenceRightDir, _smoothedParentalAngles.x, _smoothedParentalAngles.y);
		}

		public void ResetRootAngleSmoothing()
		{
			_smoothedParentalAngles = Vector2.zero;
			_veloParentalAngles = Vector2.zero;
		}

		private Quaternion ParentalRotationMaths(Vector3 referenceRightDir, float xAngle, float yAngle)
		{
			Vector3 axis = _parentalBackParentRot * LookBoneUpAxis;
			Vector3 axis2 = _parentalBackParentRot * LookBoneRightAxis;
			return Quaternion.AngleAxis(yAngle, axis) * Quaternion.AngleAxis(xAngle, axis2);
		}

		private void RefreshRootForwardReferenceAxes()
		{
			Quaternion rotation = BaseTransform.rotation * _MBaseT2LeadB;
			_rootForwardReferenceForward = Quaternion.Inverse(rotation) * BaseTransform.rotation * ModelForwardAxis.normalized;
			_rootForwardReferenceUp = Quaternion.Inverse(rotation) * BaseTransform.rotation * ModelUpAxis.normalized;
		}

		private Quaternion GetRootReferenceParentRotation()
		{
			if (ParentalReferenceBone != null)
			{
				return ParentalReferenceBone.rotation;
			}
			if (LeadBone != null && LeadBone.parent != null)
			{
				return LeadBone.parent.rotation;
			}
			return BaseTransform.rotation;
		}

		private void CaptureRootReferenceHeadLocalRotation()
		{
			_rootReferenceHeadLocalRotation = ((LeadBone != null) ? (Quaternion.Inverse(GetRootReferenceParentRotation()) * LeadBone.rotation) : Quaternion.identity);
		}

		private Quaternion BuildRootForwardAdditiveRotation(Vector3 referenceRightDir, float xAngle, float yAngle)
		{
			Vector3 normal = Quaternion.AngleAxis(yAngle, _rootForwardReferenceUp) * Quaternion.AngleAxis(xAngle, referenceRightDir) * _rootForwardReferenceForward;
			Vector3 tangent = _rootForwardReferenceUp;
			Vector3.OrthoNormalize(ref normal, ref tangent);
			Vector3 normal2 = normal;
			_rootForwardDynamicUp = tangent;
			Vector3.OrthoNormalize(ref normal2, ref _rootForwardDynamicUp);
			return _parentalBackParentRot * Quaternion.LookRotation(normal2, _rootForwardDynamicUp) * Quaternion.Inverse(_parentalBackParentRot * Quaternion.LookRotation(_rootForwardReferenceForward, _rootForwardReferenceUp));
		}

		private IEnumerator SwitchLookingTransition(float transitionTime, bool enableAnimation, Action callback = null)
		{
			float time = 0f;
			float startBlend = LookAnimatorAmount;
			while (time < transitionTime)
			{
				time += delta;
				float t = time / transitionTime;
				if (enableAnimation)
				{
					LookAnimatorAmount = Mathf.Lerp(startBlend, 1f, t);
				}
				else
				{
					LookAnimatorAmount = Mathf.Lerp(startBlend, 0f, t);
				}
				yield return null;
			}
			switchLookingTransitionCoroutine = null;
			callback?.Invoke();
		}

		private IEnumerator SwitchLookingTransition(float transitionTimeScale, float amount, Action callback = null)
		{
			float startBlend = LookAnimatorAmount;
			float num = Mathf.Abs(amount - startBlend) * 1f;
			if (transitionTimeScale > 0f)
			{
				num *= transitionTimeScale;
			}
			float duration = Mathf.Clamp(num, 0.5f, 1.5f);
			float time = 0f;
			while (time < duration)
			{
				time += delta;
				float t = Mathf.Clamp01(time / duration);
				float t2 = Mathf.SmoothStep(0f, 1f, t);
				LookAnimatorAmount = Mathf.Lerp(startBlend, amount, t2);
				yield return null;
			}
			LookAnimatorAmount = amount;
			switchLookingTransitionCoroutine = null;
			callback?.Invoke();
		}

		public void InitLookAnimator()
		{
			enabled = true;
			UpdateManual = true;
			StopAllCoroutines();
			switchLookingTransitionCoroutine = null;
			ObjectToFollow = null;
			FollowOffset = Vector3.zero;
			ResetLookRuntimeState();
			initialized = false;
			_refreshReferencePose = true;
		}

		public void UnInitLookAnimator()
		{
			enabled = false;
			StopAllCoroutines();
			switchLookingTransitionCoroutine = null;
			ObjectToFollow = null;
			FollowOffset = Vector3.zero;
			ResetLookRuntimeState();
			initialized = false;
			_refreshReferencePose = true;
		}

		private void ResetLookRuntimeState()
		{
			activeLookTarget = null;
			preActiveLookTarget = null;
			LookState = EFHeadLookState.Null;
			isLooking = false;
			targetLookRotation = Quaternion.identity;
			additiveLookRotationReference = Quaternion.identity;
			_rootReferenceHeadLocalRotation = Quaternion.identity;
			ResetLookMotionWeight();
			ResetRootAngleSmoothing();
			animatedLookWhenAbove = 0f;
			animatedLookWhenAboveVertical = 0f;
			whenAboveGoBackDuration = 0f;
			whenAboveGoBackTimer = 0f;
			_whenAboveGoBackVelo = 0f;
			_whenAboveGoBackVerticalVelo = 0f;
			whenAboveGoBackAngles = Vector2.zero;
			_preLookAboveLookAngles = Vector3.zero;
			_rememberSideLookHorizontalAngle = 0f;
			unclampedLookAngles = Vector3.zero;
			_isSmoothTransitioning = false;
			_isCalibratingPose = false;
			_smoothTransitionStartRotation = Quaternion.identity;
			_smoothTransitionCurrentTime = 0f;
			_smoothTransitionDuration = 0f;
			_overrideTransitionTime = 0f;
			_pendingReferenceFollowWeight = 0f;
		}

		public Vector2 LimitAnglesCalculations(Vector2 angles)
		{
			if (LookState == EFHeadLookState.OutOfMaxDistance)
			{
				angles = Vector2.zero;
				return angles;
			}
			unclampedLookAngles = angles;
			float f = (_useStableStateYaw ? _stableStateYaw : angles.y);
			if (LookState != EFHeadLookState.OutOfMaxRotation)
			{
				if (Mathf.Abs(f) > StopLookingAbove)
				{
					LookState = EFHeadLookState.OutOfMaxRotation;
					return angles;
				}
			}
			else
			{
				if (!(Mathf.Abs(f) <= StopLookingAbove * StopLookingAboveFactor))
				{
					angles = Vector2.zero;
					return angles;
				}
				LookState = EFHeadLookState.Null;
			}
			if (LookState == EFHeadLookState.Null)
			{
				LookState = EFHeadLookState.Following;
			}
			if (LookState == EFHeadLookState.Following || LookState == EFHeadLookState.ClampedAngle)
			{
				if (angles.y < XRotationLimits.x)
				{
					angles.y = GetClampedAngle(unclampedLookAngles.y, XRotationLimits.x, XElasticRange, -1f);
					if (angles.y < unclampedLookAngles.y)
					{
						angles.y = unclampedLookAngles.y;
					}
					LookState = EFHeadLookState.ClampedAngle;
				}
				else if (angles.y > XRotationLimits.y)
				{
					angles.y = GetClampedAngle(unclampedLookAngles.y, XRotationLimits.y, XElasticRange);
					if (angles.y > unclampedLookAngles.y)
					{
						angles.y = unclampedLookAngles.y;
					}
					LookState = EFHeadLookState.ClampedAngle;
				}
				else
				{
					LookState = EFHeadLookState.Following;
				}
				if (angles.x < YRotationLimits.x)
				{
					angles.x = GetClampedAngle(angles.x, YRotationLimits.x, YElasticRange, -1f);
					if (angles.x < unclampedLookAngles.x)
					{
						angles.x = unclampedLookAngles.x;
					}
					LookState = EFHeadLookState.ClampedAngle;
				}
				else if (angles.x > YRotationLimits.y)
				{
					angles.x = GetClampedAngle(angles.x, YRotationLimits.y, YElasticRange);
					if (angles.x > unclampedLookAngles.x)
					{
						angles.x = unclampedLookAngles.x;
					}
					LookState = EFHeadLookState.ClampedAngle;
				}
				else if (LookState != EFHeadLookState.ClampedAngle)
				{
					LookState = EFHeadLookState.Following;
				}
			}
			if (StartLookElasticRangeX > 0f)
			{
				float t = Mathf.Abs(angles.y) / StartLookElasticRangeX;
				angles.y = Mathf.Lerp(0f, angles.y, t);
			}
			if (StartLookElasticRangeY > 0f)
			{
				float t2 = Mathf.Abs(angles.x) / StartLookElasticRangeY;
				angles.x = Mathf.Lerp(0f, angles.x, t2);
			}
			if (HoldRotateToOppositeUntil > 0f)
			{
				int num = 0;
				if (_rememberSideLookHorizontalAngle > 0f && unclampedLookAngles.y < 0f)
				{
					num = 1;
				}
				else if (_rememberSideLookHorizontalAngle < 0f && unclampedLookAngles.y > 0f)
				{
					num = -1;
				}
				if (num != 0)
				{
					if (num < 0)
					{
						if (unclampedLookAngles.y < 180f - HoldRotateToOppositeUntil)
						{
							_rememberSideLookHorizontalAngle = angles.y;
						}
						else
						{
							angles.y = _rememberSideLookHorizontalAngle;
						}
					}
					else if (0f - unclampedLookAngles.y < 180f - HoldRotateToOppositeUntil)
					{
						_rememberSideLookHorizontalAngle = angles.y;
					}
					else
					{
						angles.y = _rememberSideLookHorizontalAngle;
					}
				}
				else
				{
					_rememberSideLookHorizontalAngle = angles.y;
				}
			}
			if (LookWhenAbove > 0f)
			{
				whenAboveGoBackAngles = angles;
				float num2 = Mathf.Abs(Mathf.DeltaAngle(_preLookAboveLookAngles.y, angles.y));
				if (num2 < animatedLookWhenAbove)
				{
					angles.y = _preLookAboveLookAngles.y;
				}
				else
				{
					angles.y = Mathf.LerpUnclamped(_preLookAboveLookAngles.y, angles.y, (num2 - animatedLookWhenAbove) / num2);
					_preLookAboveLookAngles.y = angles.y;
				}
				float num3 = ((animatedLookWhenAboveVertical > 0f) ? animatedLookWhenAboveVertical : animatedLookWhenAbove);
				num2 = Mathf.Abs(Mathf.DeltaAngle(_preLookAboveLookAngles.x, angles.x));
				if (num2 < num3)
				{
					angles.x = _preLookAboveLookAngles.x;
				}
				else
				{
					angles.x = Mathf.LerpUnclamped(_preLookAboveLookAngles.x, angles.x, (num2 - num3) / num2);
					_preLookAboveLookAngles.x = angles.x;
				}
			}
			return angles;
		}

		public Vector3 GetDistanceMeasurePosition()
		{
			return BaseTransform.position + BaseTransform.TransformVector(DistanceMeasurePoint);
		}

		public Vector3 GetLookStartMeasurePosition()
		{
			_LOG_NoRefs();
			if (AnchorStartLookPoint && initialized)
			{
				return LookBones[0].animatedStaticPosition;
			}
			return LookBones[0].Transform.position;
		}

		private float GetDistanceMeasure(Vector3 targetPosition)
		{
			if (Distance2D)
			{
				Vector3 distanceMeasurePosition = GetDistanceMeasurePosition();
				return Vector2.Distance(new Vector2(distanceMeasurePosition.x, distanceMeasurePosition.z), new Vector2(targetPosition.x, targetPosition.z));
			}
			return Vector3.Distance(GetDistanceMeasurePosition(), targetPosition);
		}

		private void BeginStateCheck()
		{
			if (activeLookTarget == null)
			{
				LookState = EFHeadLookState.Null;
			}
			else if (LookState == EFHeadLookState.Null)
			{
				LookState = EFHeadLookState.Following;
			}
			previousState = LookState;
			isLooking = LookState != EFHeadLookState.OutOfMaxDistance && LookState != EFHeadLookState.OutOfMaxRotation;
		}

		private void LookWhenAboveGoBackCalculations()
		{
			if (whenAboveGoBackDuration > 0f)
			{
				if (WhenAboveGoBackAfter > 0f)
				{
					animatedLookWhenAbove = Mathf.SmoothDamp(animatedLookWhenAbove, 0f, ref _whenAboveGoBackVelo, whenAboveGoBackDuration, float.PositiveInfinity, delta);
					if (animatedLookWhenAbove <= 0.001f)
					{
						whenAboveGoBackDuration = 0f;
					}
					if (LookWhenAboveVertical <= 0f)
					{
						animatedLookWhenAboveVertical = animatedLookWhenAbove;
					}
					else
					{
						animatedLookWhenAboveVertical = Mathf.SmoothDamp(animatedLookWhenAboveVertical, 0f, ref _whenAboveGoBackVerticalVelo, whenAboveGoBackDuration, float.PositiveInfinity, delta);
					}
				}
				return;
			}
			if (animatedLookWhenAbove < LookWhenAbove)
			{
				animatedLookWhenAbove = Mathf.SmoothDamp(animatedLookWhenAbove, LookWhenAbove, ref _whenAboveGoBackVelo, whenAboveGoBackDuration, float.PositiveInfinity, delta);
			}
			if (LookWhenAboveVertical <= 0f)
			{
				animatedLookWhenAboveVertical = animatedLookWhenAbove;
			}
			else if (animatedLookWhenAboveVertical < LookWhenAboveVertical)
			{
				animatedLookWhenAboveVertical = Mathf.SmoothDamp(animatedLookWhenAboveVertical, LookWhenAboveVertical, ref _whenAboveGoBackVerticalVelo, whenAboveGoBackDuration, float.PositiveInfinity, delta);
			}
			if (WhenAboveGoBackAfter > 0f)
			{
				float value = Mathf.Abs(_preLookAboveLookAngles.x - whenAboveGoBackAngles.x) + Mathf.Abs(_preLookAboveLookAngles.y - whenAboveGoBackAngles.y);
				whenAboveGoBackTimer += delta * Mathf.Lerp(0f, 1f, Mathf.InverseLerp(LookWhenAbove / 5f, LookWhenAbove, value));
				if (whenAboveGoBackTimer > WhenAboveGoBackAfter)
				{
					whenAboveGoBackTimer = 0f;
					whenAboveGoBackDuration = WhenAboveGoBackDuration;
				}
			}
		}

		private void TargetingUpdate()
		{
			activeLookTarget = GetLookAtTransform();
			activeLookPosition = GetLookAtPosition();
			if (preActiveLookTarget != activeLookTarget)
			{
				OnTargetChanged();
			}
		}

		public Vector3 GetLookAtPosition()
		{
			_LOG_NoRefs();
			if (FollowMode == EFFollowMode.FollowJustPosition)
			{
				return FollowOffset;
			}
			Transform lookAtTransform = activeLookTarget;
			if (lookAtTransform == null)
			{
				lookAtTransform = GetLookAtTransform();
			}
			if (!lookAtTransform)
			{
				return GetHeadForwardPointStaticPosition();
			}
			return lookAtTransform.position;
		}

		public Transform GetLookAtTransform()
		{
			if ((bool)ObjectToFollow)
			{
				return ObjectToFollow;
			}
			return null;
		}

		private Vector3 GetHeadForwardPointStaticPosition()
		{
			if ((bool)LookBones[0].Transform)
			{
				return LookBones[0].animatedStaticPosition + LookBones[0].animatedStaticRotation * LookBoneForwardAxis;
			}
			UnityEngine.Debug.LogError("LookAnimator: LookBones[0].Transform is null.");
			return Vector3.zero;
		}

		public Vector3 GetHeadForwardPointPosition()
		{
			return LeadBone.position + LeadBone.rotation * LookBoneForwardAxis;
		}

		private void MaxDistanceCalculations()
		{
			if (MaximumDistance > 0f)
			{
				if (isLooking)
				{
					if (GetDistanceMeasure(activeLookPosition) > MaximumDistance + MaximumDistance * MaxOutDistanceFactor)
					{
						LookState = EFHeadLookState.OutOfMaxDistance;
						OnRangeStateChanged();
					}
				}
				else if (LookState == EFHeadLookState.OutOfMaxDistance && GetDistanceMeasure(activeLookPosition) <= MaximumDistance)
				{
					LookState = EFHeadLookState.Null;
					OnRangeStateChanged();
				}
			}
			else if (LookState == EFHeadLookState.OutOfMaxDistance)
			{
				LookState = EFHeadLookState.Null;
			}
		}

		protected virtual void OnTargetChanged()
		{
		}

		protected virtual void OnRangeStateChanged()
		{
		}

		private void EndUpdate()
		{
			preActiveLookTarget = activeLookTarget;
			prevFalloffValue = FalloffValue;
		}

		private void CalibrateBones()
		{
			for (int i = 0; i < LookBones.Count; i++)
			{
				LookBones[i].CheckForZeroKeyframes();
			}
			if (_preBackBonesCount != BackBonesCount)
			{
				if (BackBonesCount > _preBackBonesCount)
				{
					for (int j = _preBackBonesCount; j < LookBones.Count; j++)
					{
						LookBones[j].RefreshStaticTransform(BaseTransform, _MBaseT2LeadB);
					}
				}
				prevFalloffValue = FalloffValue - 0.001f;
				_preBackBonesCount = BackBonesCount;
			}
			for (int k = 0; k < CompensationBones.Count; k++)
			{
				if (!(CompensationBones[k].Transform == null))
				{
					CompensationBones[k].RefreshCompensationFrame();
					CompensationBones[k].CheckForZeroKeyframes();
				}
			}
			if (!BigAngleAutomation)
			{
				if (AutoBackbonesWeights)
				{
					if (FalloffValue != prevFalloffValue)
					{
						SetAutoWeightsDefault();
					}
				}
				else
				{
					RefreshBoneMotionWeights();
				}
				LookBones[0].motionWeight = LookBones[0].lookWeight;
			}
			else
			{
				UpdateAutomationWeights();
			}
			switch (DeltaType)
			{
			case EFDeltaType.DeltaTime:
				delta = Time.deltaTime;
				break;
			case EFDeltaType.SmoothDeltaTime:
				delta = Time.smoothDeltaTime;
				break;
			case EFDeltaType.UnscaledDeltaTime:
				delta = Time.unscaledDeltaTime;
				break;
			case EFDeltaType.FixedDeltaTime:
				delta = Time.fixedDeltaTime;
				break;
			}
			delta *= SimulationSpeed;
		}

		private void ChangeBonesRotations()
		{
			for (int i = 0; i < LookBones.Count; i++)
			{
				LookBones[i].Transform.rotation = LookBones[i].finalRotation;
			}
			LookBones[0].Transform.rotation = LookBones[0].finalRotation;
			AdvanceCompensationWeightBlend();
			if (BigAngleAutomationCompensation)
			{
				float t = Mathf.InverseLerp(45f, 170f, Mathf.Abs(unclampedLookAngles.y));
				targetCompensationWeight = Mathf.Lerp(CompensationWeight, CompensationWeightB, t);
				targetCompensationPosWeight = Mathf.Lerp(CompensatePositions, CompensatePositionsB, t);
			}
			else
			{
				targetCompensationWeight = CompensationWeight;
				targetCompensationPosWeight = CompensatePositions;
			}
			for (int j = 0; j < CompensationBones.Count; j++)
			{
				if (!(CompensationBones[j].Transform == null))
				{
					CompensationBones[j].SetRotationCompensation(targetCompensationWeight);
					CompensationBones[j].SetPositionCompensation(targetCompensationPosWeight);
				}
			}
			for (int k = 0; k < LookBones.Count; k++)
			{
				LookBones[k].lastFinalLocalRotation = LookBones[k].Transform.localRotation;
			}
		}

		private void CheckOverrideReference()
		{
			if (!overrideRefInitialized)
			{
				GameObject gameObject = new GameObject(LookBones[0].Transform.name + "-Overr");
				gameObject.transform.SetParent(LookBones[0].Transform);
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localPosition = Vector3.zero;
				headOv = new UniRotateBone(gameObject.transform, BaseTransform);
				headOv.RefreshCustomAxis(Vector3.up, Vector3.forward);
				overrideRefInitialized = true;
			}
		}

		private void PostAnimatingTweaks()
		{
			if (OverrideHeadForPerfectLookDirection > 0f)
			{
				CheckOverrideReference();
				Quaternion rotation = LookBones[0].Transform.rotation;
				headOv.transform.localRotation = headOv.initialLocalRotation;
				Vector3 direction = activeLookPosition - headOv.transform.position;
				Vector2 customLookAngles = headOv.GetCustomLookAngles(direction, headOv);
				headOv.transform.rotation = headOv.RotateCustomAxis(customLookAngles.x + RotationOffset.x, customLookAngles.y + RotationOffset.y, headOv) * headOv.transform.rotation;
				LookBones[0].Transform.rotation = Quaternion.Lerp(rotation, headOv.transform.rotation, OverrideHeadForPerfectLookDirection);
			}
		}

		internal void RefreshLookBones()
		{
			if (LookBones == null)
			{
				LookBones = new List<LookBone>();
				LookBones.Add(new LookBone(null));
			}
			if (LookBones.Count == 0)
			{
				LookBones.Add(new LookBone(null));
			}
			if (LookBones.Count > BackBonesCount + 1)
			{
				LookBones.RemoveRange(BackBonesCount + 1, LookBones.Count - (BackBonesCount + 1));
			}
			if ((bool)LeadBone)
			{
				if (LookBones[0].Transform != LeadBone)
				{
					LookBones[0] = new LookBone(LeadBone);
				}
				for (int i = 1; i < 1 + BackBonesCount; i++)
				{
					if (i >= LookBones.Count)
					{
						LookBone item = new LookBone(LookBones[i - 1].Transform.parent);
						LookBones.Add(item);
					}
					else if (LookBones[i] == null || LookBones[i].Transform == null)
					{
						LookBones[i] = new LookBone(LookBones[i - 1].Transform.parent);
					}
				}
			}
			else if (LookBones.Count > 1)
			{
				LookBones.RemoveRange(1, LookBones.Count);
			}
		}

		public void DupCallOnValidate()
		{
			_editor_hideEyes = false;
			RefreshLookBones();
			if (!BigAngleAutomation && AutoBackbonesWeights)
			{
				SetAutoWeightsDefault();
			}
			ModelForwardAxis.Normalize();
			ModelUpAxis.Normalize();
		}

		private void RefreshReferencePose()
		{
			_pendingReferenceFollowWeight = 0f;
			CaptureRootReferenceHeadLocalRotation();
			for (int i = 0; i < LookBones.Count; i++)
			{
				if (_referenceType == EReferenceType.Root)
				{
					LookBones[i].RefreshStaticTransform(BaseTransform, _MBaseT2LeadB, hard: false);
				}
				else if (_referenceType == EReferenceType.Head)
				{
					LookBones[i].RefreshStaticTransform(BaseTransform, _MBaseT2LeadB);
				}
			}
			TargetingUpdate();
			finalLookPosition = activeLookPosition;
			if ((bool)activeLookTarget)
			{
				additiveLookRotationReference = LookRotationReference((finalLookPosition - GetLookStartMeasurePosition()).normalized);
			}
			else
			{
				additiveLookRotationReference = Quaternion.identity;
			}
			_refreshReferencePose = false;
		}

		public void RequestReferencePoseFollow(float weight)
		{
			if (weight > _pendingReferenceFollowWeight)
			{
				_pendingReferenceFollowWeight = Mathf.Min(weight, 1f);
			}
		}

		private void ApplyReferencePoseFollow()
		{
			float pendingReferenceFollowWeight = _pendingReferenceFollowWeight;
			_pendingReferenceFollowWeight = 0f;
			if (!(pendingReferenceFollowWeight <= 0f) && !(LeadBone == null) && _referenceType == EReferenceType.Root)
			{
				Quaternion b = Quaternion.Inverse(GetRootReferenceParentRotation()) * LeadBone.rotation;
				_rootReferenceHeadLocalRotation = Quaternion.Slerp(_rootReferenceHeadLocalRotation, b, pendingReferenceFollowWeight);
				for (int i = 0; i < LookBones.Count; i++)
				{
					LookBones[i].animatedStaticPosition = Vector3.Lerp(LookBones[i].animatedStaticPosition, LookBones[i].Transform.position, pendingReferenceFollowWeight);
				}
			}
		}

		public void UpdateReferencePoseOnNextFrame()
		{
			_refreshReferencePose = true;
		}

		public void InitializeBaseVariables()
		{
			_LOG_NoRefs();
			LookState = EFHeadLookState.Null;
			targetLookRotation = Quaternion.identity;
			if (AutoBackbonesWeights)
			{
				SetAutoWeightsDefault();
			}
			activeLookPosition = GetHeadForwardPointPosition();
			_refreshReferencePose = true;
			_preBackBonesCount = BackBonesCount;
			ResetRootAngleSmoothing();
			ResetLookMotionWeight();
			for (int i = 0; i < LookBones.Count; i++)
			{
				LookBones[i].lastKeyframeLocalRotation = LookBones[i].Transform.localRotation;
			}
			initialized = true;
		}

		public void FindBaseTransform()
		{
			BaseTransform = transform;
			if (!GetComponentInChildren<Animator>() && !GetComponentInChildren<Animation>())
			{
				UnityEngine.Debug.LogWarning(gameObject.name + " don't have animator. '" + name + "' is it root transform for your character?");
			}
		}

		public Vector3 TryFindHeadPositionInTarget(Transform other)
		{
			FLookAnimator component = other.GetComponent<FLookAnimator>();
			if ((bool)component && (bool)component.LeadBone)
			{
				return component.GetLookStartMeasurePosition();
			}
			Animator componentInChildren = other.GetComponentInChildren<Animator>();
			if ((bool)componentInChildren && componentInChildren.isHuman)
			{
				if ((bool)componentInChildren.GetBoneTransform(HumanBodyBones.LeftEye))
				{
					return componentInChildren.GetBoneTransform(HumanBodyBones.LeftEye).position;
				}
				if ((bool)componentInChildren.GetBoneTransform(HumanBodyBones.Head))
				{
					return componentInChildren.GetBoneTransform(HumanBodyBones.Head).position;
				}
			}
			Renderer componentInChildren2 = other.GetComponentInChildren<Renderer>();
			if (!componentInChildren2 && other.childCount > 0)
			{
				componentInChildren2 = other.GetChild(0).GetComponentInChildren<Renderer>();
			}
			if ((bool)componentInChildren2)
			{
				return other.position + other.TransformVector(Vector3.up * (componentInChildren2.bounds.max.y * 0.9f)) + other.TransformVector(Vector3.forward * (componentInChildren2.bounds.max.z * 0.75f));
			}
			return other.position;
		}

		public void OnDrop(PointerEventData data)
		{
		}

		private float GetClampedAngle(float current, float limit, float elastic, float sign = 1f)
		{
			if (elastic <= 0f)
			{
				return limit;
			}
			float num = FEasing.EaseOutCubic(0f, elastic, (current * sign - limit * sign) / (180f + limit * sign));
			return limit + num * sign;
		}

		public Vector3 GetCurrentHeadForwardDirection()
		{
			return LeadBone.rotation * Vector3.up;
		}

		private void _LOG_NoRefs()
		{
		}

		private void _Debug_Rays()
		{
			if (DebugRays)
			{
				UnityEngine.Debug.DrawRay(GetLookStartMeasurePosition() + Vector3.up * 0.01f, LookBones[0].animatedStaticPosition + LookBones[0].animatedStaticRotation * Vector3.up * 3f, Color.cyan);
			}
		}

		private Vector3 WrapVector(Vector3 v)
		{
			return new Vector3(FLogicMethods.WrapAngle(v.x), FLogicMethods.WrapAngle(v.y), FLogicMethods.WrapAngle(v.z));
		}

		public static float AngleAroundAxis(Vector3 firstDirection, Vector3 secondDirection, Vector3 axis)
		{
			firstDirection -= Vector3.Project(firstDirection, axis);
			secondDirection -= Vector3.Project(secondDirection, axis);
			return Vector3.Angle(firstDirection, secondDirection) * (float)((!(Vector3.Dot(axis, Vector3.Cross(firstDirection, secondDirection)) < 0f)) ? 1 : (-1));
		}

		private void Reset()
		{
			FindBaseTransform();
		}

		protected virtual void Start()
		{
			_LOG_NoRefs();
			initialized = false;
			if (LeadBone == null)
			{
				UnityEngine.Debug.LogWarning("[LookAnimator] LeadBone is not assigned, skip initialization, name:" + name);
			}
		}

		public void UpdateLookClip(EReferenceType referenceType, float overrideTransitionTime = 0f, EEasingType easeT = EEasingType.CubicEaseInOut)
		{
			UpdateReferencePoseOnNextFrame();
			StartSmoothTransition();
			_referenceType = referenceType;
			_overrideTransitionTime = overrideTransitionTime;
			_easingType = easeT;
		}

		public void ExecuteLookAnimatorUpdate()
		{
			if (LookBones == null || LeadBone == null || BaseTransform == null)
			{
				initialized = false;
				return;
			}
			if (!initialized)
			{
				InitializeBaseVariables();
			}
			CalibrateBones();
			BeginStateCheck();
			MaxDistanceCalculations();
			if (_refreshReferencePose)
			{
				RefreshReferencePose();
			}
			else
			{
				ApplyReferencePoseFollow();
			}
			AdvanceLookAnimatorAmountBlend();
			SmoothWeightLookAnimation();
			ChangeBonesRotations();
			_Debug_Rays();
			EndUpdate();
			PostAnimatingTweaks();
		}

		public virtual void LateUpdate()
		{
			if (!UpdateManual)
			{
				ExecuteLookAnimatorUpdate();
			}
		}
	}
}
