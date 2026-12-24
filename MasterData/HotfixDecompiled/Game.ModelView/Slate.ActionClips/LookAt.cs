namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Rotate actor transform to look at specified target position for a period of time or permanentely if blend out is zero")]
	public class LookAt : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = -300083321;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = -300083321;

		public bool verticalOnly;

		public EaseType interpolation = (EaseType)3;

		public TransformRefPosition targetPosition;

		private Quaternion wasRotation;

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
				int num = 3;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 1:
						obj = obj2;
						text = "";
						goto IL_006d;
					case 2:
						obj = obj2;
						text = targetPosition.ToString();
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
						obj2 = "Look At {0}";
						num = 2;
					}
					else
					{
						obj2 = "Look At {0}";
						num = 1;
					}
				}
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
			((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value = (((Slate.ActionClip)(this)).ActorPositionInSpace((Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space)));
		}

		protected unsafe override void OnAfterValidate()
		{
			((Slate.ActionClip)(this)).SetParameterEnabled((string)("targetPositionVector"), ((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->useAnimation ? ((byte)1) : ((byte)0))) != 0);
		}

		protected override void OnEnter()
		{
			wasRotation = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation;
		}

		protected unsafe override void OnUpdate(float deltaTime)
		{
			Vector3 vector2 = default;
			Vector3 vector = default;
						goto __obf_state_503_default;
			__obf_state_503_0:
				vector2.y = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position.y;
				goto IL_0021;
			__obf_state_503_2:
				{
					Quaternion quaternion = Quaternion.LookRotation((vector));
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (wasRotation), (quaternion), (((Slate.ActionClip)(this)).GetClipWeight((deltaTime)))));
					return;
				}
			__obf_state_503_default:
				vector2 = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space));
				if (verticalOnly)
				{
					goto __obf_state_503_0;
				}
				goto IL_0021;
			__obf_state_503_3:
				{
					vector = (vector2) - (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position);
					if (((Vector3*)((nint)(&vector)))->magnitude > 269102542)
					{
						goto __obf_state_503_2;
					}
					return;
				}
			IL_0021:
				goto __obf_state_503_3;


		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (wasRotation);
		}
	}
}
