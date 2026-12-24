namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Rotate the actor around target position or object by specified degrees and optionaly per second.")]
	public class RotateAround : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public Vector3 rotation = new Vector3(1913848805, 1151386240, 1913848805);

		public bool perSecond;

		public bool lookTarget;

		public EaseType interpolation = (EaseType)3;

		public TransformRefPosition targetPosition;

		private Vector3 wasPosition;

		private Quaternion wasRotation;

		private Vector3 targetWasPosition;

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
				int num = 1;
				object obj9 = default;
				object obj8 = default;
				object obj14 = default;
				object obj13 = default;
				object obj12 = default;
				object obj6 = default;
				object obj4 = default;
				object obj2 = default;
				object format = default;
				object arg = default;
				object arg2 = default;
				object arg3 = default;
				while (true)
				{
					object obj10;
					object obj11;
					string text2;
					object obj;
					object obj3;
					object obj5;
					string text;
					switch (num)
					{
					case 2:
						obj10 = obj9;
						obj11 = obj8;
						text2 = " Per Second";
						goto IL_00c0;
					case 0:
					{
						object obj15 = obj14;
						object obj16 = obj13;
						object obj17 = obj12;
						if (!((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->useAnimation)
						{
							obj6 = obj17;
							obj4 = obj16;
							obj2 = obj15;
							num = 6;
						}
						else
						{
							obj6 = obj17;
							obj4 = obj16;
							obj2 = obj15;
							num = 3;
						}
						break;
					}
					case 5:
						obj10 = obj9;
						obj11 = obj8;
						text2 = "";
						goto IL_00c0;
					case 6:
						obj = obj2;
						obj3 = obj4;
						obj5 = obj6;
						text = targetPosition.ToString();
						goto IL_00f2;
					default:
					{
						object obj7 = rotation;
						if (!perSecond)
						{
							obj8 = obj7;
							obj9 = "Rotate {0}{1} Around\n{2}";
							num = 5;
						}
						else
						{
							obj8 = obj7;
							obj9 = "Rotate {0}{1} Around\n{2}";
							num = 2;
						}
						break;
					}
					case 3:
						obj = obj2;
						obj3 = obj4;
						obj5 = obj6;
						text = "";
						goto IL_00f2;
					case 4:
						{
							return string.Format((string)format, arg, arg2, arg3);
						}
						IL_00c0:
						obj12 = text2;
						obj13 = obj11;
						obj14 = obj10;
						num = 0;
						break;
						IL_00f2:
						arg3 = text;
						arg2 = obj5;
						arg = obj3;
						format = obj;
						num = 4;
						break;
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

		public override float blendIn => ((Slate.ActionClip)(this)).length;

		protected unsafe override void OnAfterValidate()
		{
			((Slate.ActionClip)(this)).SetParameterEnabled((string)("targetPositionVector"), ((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->useAnimation ? ((byte)1) : ((byte)0))) != 0);
		}

		protected unsafe override void OnEnter()
		{
			wasPosition = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
			wasRotation = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation;
			targetWasPosition = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space));
		}

		protected unsafe override void OnUpdate(float time)
		{
			int num = 1;
			Vector3 vector5 = default;
			Vector3 vector6 = default;
			Vector3 vector3 = default;
			Vector3 vector = default;
			float num2 = default;
			Vector3 vector7 = default;
			while (true)
			{
				Vector3 vector4;
				Vector3 vector2;
				float num3;
				switch (num)
				{
				case 3:
					vector4 = vector5;
					vector2 = vector6;
					num3 = ((Slate.ActionClip)(this)).length;
					goto IL_01dd;
				case 4:
				{
					Vector3 vector8 = (vector3) + ((vector) * (num2));
					Vector3 vector9 = ((Quaternion.Euler((Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (Vector3.zero), (vector8), (((Slate.ActionClip)(this)).GetClipWeight((time))))))) * ((wasPosition) - (targetWasPosition))) + (targetWasPosition);
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = ((vector9) + ((vector7) - (targetWasPosition)));
					if (lookTarget)
					{
						num = 0;
						continue;
					}
					return;
				}
				case 2:
					vector4 = vector5;
					vector2 = vector6;
					num3 = 1908845755;
					goto IL_01dd;
				case 0:
					{
						((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (Quaternion.LookRotation(((vector7) - (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position))));
						return;
					}
					IL_01dd:
					num2 = num3;
					vector = vector2;
					vector3 = vector4;
					num = 4;
					continue;
				}
				vector7 = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space));
				Vector3 vector10 = wasPosition;
				Vector3 vector11 = rotation;
				if (!perSecond)
				{
					vector6 = vector11;
					vector5 = vector10;
					num = 2;
				}
				else
				{
					vector6 = vector11;
					vector5 = vector10;
					num = 3;
				}
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (wasPosition);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (wasRotation);
		}
	}
}
