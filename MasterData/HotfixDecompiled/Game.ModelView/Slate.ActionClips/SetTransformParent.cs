namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Set the parent of the actor gameobject temporarily, or permanently if length is zero")]
	public class SetTransformParent : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		public Transform newParent;

		public bool resetPosition;

		public bool resetRotation;

		public bool resetScale;

		private Transform originalParent;

		private Vector3 originalPos;

		private Quaternion originalRot;

		private Vector3 originalScale;

		private bool temporary;

		public override string info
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
						text = ((UnityEngine.Object)(newParent)).name;
						goto IL_006d;
					case 1:
						obj = obj2;
						text = "none";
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
					if (!(UnityEngine.Object)(newParent) != (UnityEngine.Object)(null))
					{
						obj2 = "Set Parent\n{0}";
						num = 1;
					}
					else
					{
						obj2 = "Set Parent\n{0}";
						num = 3;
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
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((SetTransformParent)(this)).Do();
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((SetTransformParent)(this)).Do();
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((SetTransformParent)(this)).UnDo();
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			((SetTransformParent)(this)).UnDo();
		}

		private void Do()
		{
						goto __obf_state_506_default;
			__obf_state_506_2:
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition = (Vector3.zero);
				goto IL_0171;
			__obf_state_506_default:
				originalParent = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).parent;
				originalPos = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition;
				originalRot = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localRotation;
				originalScale = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale;
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).SetParent((Transform)(newParent), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				if (resetPosition)
				{
					goto __obf_state_506_2;
				}
				goto IL_0171;
			__obf_state_506_0:
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (Vector3.one);
				return;
			__obf_state_506_3:
				if (resetRotation)
				{
					goto __obf_state_506_5;
				}
				goto IL_0054;
			__obf_state_506_1:
				if (resetScale)
				{
					goto __obf_state_506_0;
				}
				return;
			__obf_state_506_5:
				{
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localEulerAngles = (Vector3.zero);
					goto IL_0054;
				}
			IL_0171:
				goto __obf_state_506_3;
			IL_0054:
				goto __obf_state_506_1;


		}

		private void UnDo()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).SetParent((Transform)(originalParent), (((byte)(1))) != 0);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition = (originalPos);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localRotation = (originalRot);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (originalScale);
		}
	}
}
