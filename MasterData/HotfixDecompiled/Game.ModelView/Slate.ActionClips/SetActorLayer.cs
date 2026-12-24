namespace Slate.ActionClips
{
	[Category("GameObject")]
	[Description("Set actor layer.")]
	public class SetActorLayer : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		[Layer]
		public int targetLayer;

		public bool recursive;

		private int originalLayer;

		private bool temporary;

		public override string info => $"Set Layer\n{LayerMask.LayerToName((targetLayer))}";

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
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((SetActorLayer)(this)).DoSet();
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (temporary)
					{
						break;
					}
					return;
				case 1:
					((SetActorLayer)(this)).DoSet();
					return;
				}
				num = 1;
			}
		}

		protected override void OnReverse()
		{
			((SetActorLayer)(this)).DoReset();
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (temporary)
					{
						break;
					}
					return;
				case 1:
					((SetActorLayer)(this)).DoReset();
					return;
				}
				num = 1;
			}
		}

		private void DoSet()
		{
			int num = 3;
			int num2 = default;
			Transform[] array = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 1;
					break;
				default:
					if (!(UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					originalLayer = ((GameObject)(((Slate.ActionClip)(this)).actor)).layer;
					num = ((!recursive) ? 2 : 5);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).layer = (targetLayer);
					num2 += 1;
					goto IL_00cd;
				case 5:
					array = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00cd;
				case 2:
					{
						((GameObject)(((Slate.ActionClip)(this)).actor)).layer = (targetLayer);
						return;
					}
					IL_00cd:
					num = 4;
					break;
				}
			}
		}

		private void DoReset()
		{
			int num = 4;
			Transform[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((!recursive) ? 3 : 2);
					break;
				case 2:
					array = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0027;
				case 0:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 5;
					break;
				default:
					if ((UnityEngine.Object)(((Slate.ActionClip)(this)).actor) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 5:
					((GameObject)(((UnityEngine.Component)(array[num2])).gameObject)).layer = (originalLayer);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0027;
				case 3:
					{
						((GameObject)(((Slate.ActionClip)(this)).actor)).layer = (originalLayer);
						return;
					}
					IL_0027:
					num = 0;
					break;
				}
			}
		}
	}
}
