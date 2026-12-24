namespace Slate.ActionClips
{
	[Name("Animation Clip")]
	[Description("Play an Animation Clip on target actor with Animator component attached.\nIf this is the Layer 0 Animator Track, you can choose to explicitely set a 'Starting Position' and a 'Starting Rotation' for when the clip starts. This also takes into account Root Motion if enabled in the Animator Track.")]
	[Attachable(new System.Type[] { typeof(AnimatorTrack) })]
	public class PlayAnimatorClip : ActorActionClip, ISubClipContainable, IDirectable
	{
		public enum StartingTransformsMode
		{
			AutoMatchTransforms,
			ManualSetTransforms
		}

		public enum ClipWrapMode
		{
			Loop,
			PingPong
		}

		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[Required]
		[UnityEngine.Header("Animation Clip Settings")]
		public AnimationClip animationClip;

		public float clipOffset;

		public ClipWrapMode clipWrapMode;

		[Range(0f, 1f)]
		public float clipWeight = 1908845755;

		[Range(-5f, 5f)]
		public float playbackSpeed = 1908845755;

		[UnityEngine.Header("Starting Transforms Settings")]
		[ShowIf("isMasterTrack", 1, false)]
		public StartingTransformsMode startingTransformsMode;

		[ShowIf("isMasterAndManualSet", 1, false)]
		public MiniTransformSpace transformSpace;

		[ShowIf("isMasterAndManualSet", 1, false)]
		public Vector3 startingPosition;

		[ShowIf("isMasterAndManualSet", 1, false)]
		public Vector3 startingRotation;

		[UnityEngine.Header("Offsets")]
		[AnimatableParameter("Local Rotation Offset")]
		[HelpBox("'Local Rotation Offset' is only used if this clip is part of the Layer 0 Track and RootMotion is enabled in that Track.\nYou can animate this parameter to rotate the actor while using it's RootMotion within the Animation Clip.\nThis can be very useful for animations like Walk or Run. Most of the times, simply animating 'Y' will suffice.")]
		public Vector2 steerLocalRotation;

		private Vector3 wasPosition;

		private Quaternion wasRotation;

		private bool isMasterAndManualSet
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return startingTransformsMode == (StartingTransformsMode)(1);
					case 1:
						return (byte)(0) != 0;
					}
					num = (((PlayAnimatorClip)(this)).isMasterTrack ? 0 : 1);
				}
			}
		}

		float ISubClipContainable.subClipOffset
		{
			get
			{
				return clipOffset;
			}
			set
			{
				clipOffset = value;
			}
		}

		float ISubClipContainable.subClipLength
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 0:
						return ((AnimationClip)(animationClip)).length;
					}
					num = 0;
				}
			}
		}

		float ISubClipContainable.subClipSpeed => playbackSpeed;

		public override string info
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((Slate.ActionClip)(this)).info;
					case 1:
						return ((UnityEngine.Object)(animationClip)).name;
					}
					num = ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null) ? 1 : 0);
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_562_default;
				__obf_state_562_0:
					return (((AnimationClip)(animationClip)).legacy ? 1 : 0) == 0;
				__obf_state_562_3:
					if ((UnityEngine.Object)(((PlayAnimatorClip)(this)).animator) != (UnityEngine.Object)(null))
					{
						goto __obf_state_562_1;
					}
					goto IL_0048;
				__obf_state_562_1:
					if ((UnityEngine.Object)(animationClip) != (UnityEngine.Object)(null))
					{
						goto __obf_state_562_0;
					}
					goto IL_0048;
				__obf_state_562_default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						goto __obf_state_562_3;
					}
					goto IL_0048;
				__obf_state_562_4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				IL_0048:
					goto __obf_state_562_4;


			}
		}

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		public override bool canCrossBlend => (byte)(1) != 0;

		private AnimatorTrack track => (AnimatorTrack)((Slate.ActionClip)(this)).parent;

		private Animator animator => ((AnimatorTrack)(((PlayAnimatorClip)(this)).track)).animator;

		private bool isMasterTrack => ((AnimatorTrack)(((PlayAnimatorClip)(this)).track)).isMasterTrack;

		protected override void OnEnter()
		{
						goto __obf_state_563_default;
			__obf_state_563_5:
				if (startingTransformsMode == (StartingTransformsMode)(1))
				{
					goto __obf_state_563_3;
				}
				goto IL_011f;
			__obf_state_563_0:
				startingPosition = ((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).position;
				startingRotation = ((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).eulerAngles;
				goto IL_012a;
			__obf_state_563_default:
				wasPosition = ((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).position;
				wasRotation = ((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).rotation;
				if (((PlayAnimatorClip)(this)).isMasterTrack)
				{
					goto __obf_state_563_1;
				}
				goto IL_0109;
			__obf_state_563_1:
				if (startingTransformsMode == StartingTransformsMode.AutoMatchTransforms)
				{
					goto IL_0109;
				}
				goto IL_012a;
			__obf_state_563_3:
				((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).position = (((Slate.ActionClip)(this)).TransformPosition((startingPosition), (Slate.TransformSpace)((int)transformSpace)));
				((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).rotation = (((Slate.ActionClip)(this)).TransformRotation((startingRotation), (Slate.TransformSpace)((int)transformSpace)));
				goto IL_011f;
			__obf_state_563_4:
				{
					((AnimatorTrack)(((PlayAnimatorClip)(this)).track)).EnableClip((PlayAnimatorClip)(this), (ExprUtility.Multiply((((Slate.ActionClip)(this)).GetClipWeight((1913848805))), (clipWeight))));
					return;
				}
			IL_011f:
				goto __obf_state_563_4;
			IL_0109:
				goto __obf_state_563_0;
			IL_012a:
				goto __obf_state_563_5;


		}

		protected override void OnReverseEnter()
		{
			((AnimatorTrack)(((PlayAnimatorClip)(this)).track)).EnableClip((PlayAnimatorClip)(this), (((Slate.ActionClip)(this)).GetClipWeight((((Slate.ActionClip)(this)).length)) * clipWeight));
		}

		protected override void OnUpdate(float time, float previousTime)
		{
			int num = 5;
			float num2 = default;
			float num3 = default;
			int num4 = default;
			float num7 = default;
			while (true)
			{
				float num5;
				int num8;
				switch (num)
				{
				case 8:
					if (((Slate.ActionClip)(this)).blendIn > 1913848805)
					{
						num = 4;
						break;
					}
					num5 = 1908845755;
					goto IL_036a;
				case 11:
					num2 = ExprUtility.Subtract((time), (clipOffset)) * playbackSpeed;
					num3 = (previousTime - clipOffset) * playbackSpeed;
					if (clipWrapMode == (ClipWrapMode)(1))
					{
						num = 1;
						break;
					}
					goto IL_01a7;
				case 10:
					if (num4 != 0)
					{
						num = 12;
						break;
					}
					goto IL_00c5;
				case 2:
					if ((steerLocalRotation) != (default))
					{
						num = 14;
						break;
					}
					goto IL_00d1;
				case 4:
					num5 = time / ((Slate.ActionClip)(this)).blendIn;
					goto IL_036a;
				case 9:
					num8 = ((((!(previousTime <= ((Slate.ActionClip)(this)).blendIn)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_035c;
				default:
					if (((PlayAnimatorClip)(this)).track.useRootMotion)
					{
						num = 2;
						break;
					}
					goto IL_00d1;
				case 6:
					num8 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_035c;
				case 0:
				{
					float num6 = num7;
					Vector3 vector = ((Slate.ActionClip)(this)).TransformPosition((startingPosition), (Slate.TransformSpace)((int)transformSpace));
					((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).position = (Vector3.Lerp((wasPosition), (vector), (num6)));
					Quaternion quaternion2 = ((Slate.ActionClip)(this)).TransformRotation((startingRotation), (Slate.TransformSpace)((int)transformSpace));
					((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).rotation = (Quaternion.Lerp((wasRotation), (quaternion2), (num6)));
					goto IL_00c5;
				}
				case 13:
					num = ((!(time <= ((Slate.ActionClip)(this)).blendIn)) ? 9 : 6);
					break;
				case 7:
					if (startingTransformsMode == (StartingTransformsMode)(1))
					{
						num = 8;
						break;
					}
					goto IL_00c5;
				case 14:
				{
					Quaternion quaternion = ((Slate.ActionClip)(this)).TransformRotation(((startingRotation) + ((Vector3)(steerLocalRotation))), (Slate.TransformSpace)((int)transformSpace));
					((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).localRotation = (quaternion);
					goto IL_00d1;
				}
				case 12:
					if (((PlayAnimatorClip)(this)).isMasterTrack)
					{
						num = 7;
						break;
					}
					goto IL_00c5;
				case 1:
					num2 = Mathf.PingPong((num2), (((AnimationClip)(animationClip)).length));
					num3 = Mathf.PingPong((num3), (((AnimationClip)(animationClip)).length));
					goto IL_01a7;
				case 3:
					{
						((AnimatorTrack)(((PlayAnimatorClip)(this)).track)).UpdateClip((PlayAnimatorClip)(this), (num2), (num3), (((Slate.ActionClip)(this)).GetClipWeight((time)) * clipWeight));
						return;
					}
					IL_00c5:
					num = 11;
					break;
					IL_036a:
					num7 = num5;
					num = 0;
					break;
					IL_035c:
					num4 = num8;
					num = 10;
					break;
					IL_01a7:
					num = 3;
					break;
					IL_00d1:
					num = 13;
					break;
				}
			}
		}

		protected override void OnExit()
		{
			((AnimatorTrack)(((PlayAnimatorClip)(this)).track)).DisableClip((PlayAnimatorClip)(this), (((Slate.ActionClip)(this)).GetClipWeight((((Slate.ActionClip)(this)).length)) * clipWeight));
		}

		protected override void OnReverse()
		{
			((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).position = (wasPosition);
			((Transform)(((UnityEngine.Component)(((PlayAnimatorClip)(this)).animator)).transform)).rotation = (wasRotation);
			((AnimatorTrack)(((PlayAnimatorClip)(this)).track)).DisableClip((PlayAnimatorClip)(this), (((Slate.ActionClip)(this)).GetClipWeight((1913848805)) * clipWeight));
		}

		string IDirectable.get_name()
		{
			return ((UnityEngine.Object)(this)).name;
		}
	}
}
