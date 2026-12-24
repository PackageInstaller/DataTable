namespace Slate.ActionClips
{
	[Category("Transform")]
	[Obsolete("Use Set Parent")]
	public class SetParentTemporary : ActorActionClip
	{
		public float _length = 1908845755;

		public Transform newParent;

		public bool matchPosition;

		public bool matchRotation;

		public bool matchScale;

		private Transform originalParent;

		private Vector3 originalPos;

		private Quaternion originalRot;

		private Vector3 originalScale;

		public override string info
		{
			get
			{
				int num = 1;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 0:
						obj = obj2;
						text = "none";
						goto IL_006d;
					case 2:
						obj = obj2;
						text = ((UnityEngine.Object)(newParent)).name;
						goto IL_006d;
					case 3:
						{
							return string.Format((string)format, arg);
						}
						IL_006d:
						arg = text;
						format = obj;
						num = 3;
						continue;
					}
					if (!(UnityEngine.Object)(newParent) != (UnityEngine.Object)(null))
					{
						obj2 = "Set Parent Temporary\n{0}";
						num = 0;
					}
					else
					{
						obj2 = "Set Parent Temporary\n{0}";
						num = 2;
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

		protected override void OnEnter()
		{
			originalParent = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).parent;
			originalPos = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition;
			originalRot = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localRotation;
			originalScale = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale;
		}

		protected override void OnUpdate(float deltaTime)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (matchScale)
					{
						num = 2;
						continue;
					}
					return;
				default:
					num = ((!(deltaTime < ((Slate.ActionClip)(this)).length)) ? 4 : 3);
					continue;
				case 4:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).SetParent((Transform)(originalParent), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 3:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).SetParent((Transform)(newParent), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					if (matchPosition)
					{
						num = 1;
						continue;
					}
					goto IL_0117;
				case 2:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (Vector3.one);
					return;
				case 0:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localEulerAngles = (Vector3.zero);
					break;
				case 6:
					if (matchRotation)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					{
						((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition = (Vector3.zero);
						goto IL_0117;
					}
					IL_0117:
					num = 6;
					continue;
				}
				num = 7;
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).SetParent((Transform)(originalParent), (((byte)(1))) != 0);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition = (originalPos);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localRotation = (originalRot);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (originalScale);
		}
	}
}
