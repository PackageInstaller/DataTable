namespace Slate.ActionClips
{
	[Category("角色专用")]
	[Name("设置2p色")]
	public class Change2PMaterialTexture : ActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		public bool is2P = (byte)(1) != 0;

		private UnityEngine.Texture originalTexture;

		private bool temporary;

		private CharMateialTransfer matTransfer;

		public CharMateialTransfer MatTransfer
		{
			get
			{
								goto __obf_state_499_default;
				__obf_state_499_default:
					if ((UnityEngine.Object)(matTransfer) == (UnityEngine.Object)(null))
					{
						goto __obf_state_499_1;
					}
					goto IL_005c;
				__obf_state_499_1:
					matTransfer = CharMateialTransfer.GetMatTransferComponent((GameObject)(((Slate.ActionClip)(this)).actor));
					goto IL_005c;
				__obf_state_499_0:
					{
						return matTransfer;
					}
				IL_005c:
					goto __obf_state_499_0;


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

		public override bool isValid
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (UnityEngine.Object)(((Slate.ActionClip)(this)).actor) != (UnityEngine.Object)(null);
					case 2:
						return (byte)(1) != 0;
					}
					num = ((!Application.isPlaying) ? 2 : 0);
				}
			}
		}

		public override string info
		{
			get
			{
				int num = 3;
				object obj4 = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					object obj3;
					string text;
					switch (num)
					{
					case 2:
						obj3 = obj4;
						text = "2";
						goto IL_0057;
					case 1:
						obj3 = obj4;
						text = "1";
						goto IL_0057;
					case 0:
						{
							return ZString.Format((string)(obj), (string)(obj2));
						}
						IL_0057:
						obj2 = text;
						obj = obj3;
						num = 0;
						continue;
					}
					if (!is2P)
					{
						obj4 = "设为{0}P色";
						num = 1;
					}
					else
					{
						obj4 = "设为{0}P色";
						num = 2;
					}
				}
			}
		}

		protected override void OnEnter()
		{
			((Change2PMaterialTexture)(this)).DoSet();
		}

		protected override void OnRootDestroyed()
		{
						goto __obf_state_500_default;
			__obf_state_500_1:
				if ((UnityEngine.Object)(((Change2PMaterialTexture)(this)).MatTransfer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_500_0;
				}
				return;
			__obf_state_500_default:
				if (Application.isPlaying)
				{
					goto __obf_state_500_1;
				}
				return;
			__obf_state_500_0:
				((CharMateialTransfer)(((Change2PMaterialTexture)(this)).MatTransfer)).ChangeCharMaterial((((byte)(0))) != 0);
				return;


		}

		private void DoSet()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					((CharMateialTransfer)(((Change2PMaterialTexture)(this)).MatTransfer)).ChangeCharMaterial(((is2P ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					num = ((UnityEngine.Object)(((Change2PMaterialTexture)(this)).MatTransfer) != (UnityEngine.Object)(null) ? 2 : 0);
					break;
				case 0:
					Log.Error((string)(ZString.Format((string)("{0} MatTransfer == null"), (string)(((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name))));
					return;
				}
			}
		}
	}
}
