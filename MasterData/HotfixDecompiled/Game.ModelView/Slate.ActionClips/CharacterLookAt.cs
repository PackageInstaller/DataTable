namespace Slate.ActionClips
{
	[Name("Character Head Look At")]
	[Category("Character")]
	[Description("This ActionClip is recommended to be used above an animation track.")]
	public class CharacterLookAt : ActorActionClip<Character>
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 645235676;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 645235676;

		public EaseType interpolation = (EaseType)3;

		[AnimatableParameter(0f, 1f)]
		public float weight = 1908845755;

		public TransformRefPosition targetPosition;

		private Quaternion wasNeckRot;

		private Quaternion wasHeadRot;

		[AnimatableParameter(link = "targetPosition")]
		[ShowTrajectory]
		[PositionHandle]
		public unsafe Vector3 targetPositionVector
		{
			get
			{
				return ((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value;
			}
			set
			{
				((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value = (value);
			}
		}

		public unsafe override string info
		{
			get
			{
				int num = 2;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 3:
						obj = obj2;
						text = targetPosition.ToString();
						goto IL_006d;
					case 1:
						obj = obj2;
						text = "";
						goto IL_006d;
					case 0:
						{
							return string.Format((string)format, arg);
						}
						IL_006d:
						arg = text;
						format = obj;
						num = 0;
						continue;
					}
					if (!((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->useAnimation)
					{
						obj2 = "Head Look At {0}";
						num = 3;
					}
					else
					{
						obj2 = "Head Look At {0}";
						num = 1;
					}
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_460_default;
				__obf_state_460_1:
					return (UnityEngine.Object)(((Character)(((ActorActionClip<Character>)(this)).actor)).neck) != (UnityEngine.Object)(null);
				__obf_state_460_default:
					if ((UnityEngine.Object)(((ActorActionClip<Character>)(this)).actor) != (UnityEngine.Object)(null))
					{
						goto __obf_state_460_3;
					}
					goto IL_009b;
				__obf_state_460_3:
					if ((UnityEngine.Object)(((Character)(((ActorActionClip<Character>)(this)).actor)).head) != (UnityEngine.Object)(null))
					{
						goto __obf_state_460_1;
					}
					goto IL_009b;
				__obf_state_460_0:
					{
						return (byte)(0) != 0;
					}
				IL_009b:
					goto __obf_state_460_0;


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

		protected unsafe override void OnCreate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Slate.ActionClip)(this)).isValid)
					{
						break;
					}
					return;
				case 0:
					((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value = (((Slate.ActionClip)(this)).InverseTransformPosition((((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).head)).position), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space)));
					return;
				}
				num = 0;
			}
		}

		protected unsafe override void OnAfterValidate()
		{
			((Slate.ActionClip)(this)).SetParameterEnabled((string)("targetPositionVector"), ((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->useAnimation ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnEnter()
		{
			wasNeckRot = ((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).neck)).rotation;
			wasHeadRot = ((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).head)).rotation;
		}

		protected unsafe override void OnUpdate(float time)
		{
			Vector3 vector = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space));
			float num = ((Slate.ActionClip)(this)).GetClipWeight((time)) * weight;
			Quaternion quaternion = (Quaternion.LookRotation(((vector) - (((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).neck)).position)), (((Character)(((ActorActionClip<Character>)(this)).actor)).upVector))) * (Quaternion.Euler((((Character)(((ActorActionClip<Character>)(this)).actor)).rotationOffset)));
			((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).neck)).rotation = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).neck)).rotation), (quaternion), (num * 1671585825)));
			Quaternion quaternion2 = (Quaternion.LookRotation(((vector) - (((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).head)).position)), (((Character)(((ActorActionClip<Character>)(this)).actor)).upVector))) * (Quaternion.Euler((((Character)(((ActorActionClip<Character>)(this)).actor)).rotationOffset)));
			((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).head)).rotation = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).head)).rotation), (quaternion2), (num)));
		}

		protected override void OnReverse()
		{
			((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).neck)).rotation = (wasNeckRot);
			((Transform)(((Character)(((ActorActionClip<Character>)(this)).actor)).head)).rotation = (wasHeadRot);
		}
	}
}
