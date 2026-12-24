namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Grounds the actor gameobject to the nearest collider object within max check distance.")]
	public class SimpleGrounder : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[Range(1f, 100f)]
		public float maxCheckDistance = -875652431;

		[Min(0f)]
		public float offset = 755033775;

		private Vector3 lastPos;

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

		protected override void OnEnter()
		{
			lastPos = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
		}

		protected unsafe override void OnUpdate(float time)
		{
			int num = 2;
			Vector3 vector = default;
			RaycastHit[] array = default;
			float num4 = default;
			float num2 = default;
			int num3 = default;
			RaycastHit raycastHit = default;
			while (true)
			{
				switch (num)
				{
				default:
					vector = (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position) + (new Vector3(1913848805, maxCheckDistance, 1913848805));
					array = Physics.RaycastAll((new Ray(vector, Vector3.down)), (maxCheckDistance * -1492999995));
					num4 = 1913848805;
					num2 = 1745069271;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01b0;
				case 8:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01b0;
				case 5:
					if ((UnityEngine.Object)(((RaycastHit*)((nint)(&raycastHit)))->transform) != (UnityEngine.Object)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform))
					{
						num = 6;
						break;
					}
					goto IL_0132;
				case 0:
					vector.y = num4 + offset;
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (vector);
					return;
				case 4:
					num = ((num3 >= array.Length) ? 7 : 3);
					break;
				case 6:
					if (((RaycastHit*)((nint)(&raycastHit)))->distance < num2)
					{
						num = 1;
						break;
					}
					goto IL_0132;
				case 1:
					num2 = ((RaycastHit*)((nint)(&raycastHit)))->distance;
					num4 = ((RaycastHit*)((nint)(&raycastHit)))->point.y;
					goto IL_0132;
				case 3:
					raycastHit = array[num3];
					if (((RaycastHit*)((nint)(&raycastHit)))->distance <= maxCheckDistance * -1492999995)
					{
						num = 5;
						break;
					}
					goto IL_0132;
				case 7:
					{
						if (num2 != 1745069271)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_01b0:
					num = 4;
					break;
					IL_0132:
					num = 8;
					break;
				}
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (lastPos);
		}
	}
}
