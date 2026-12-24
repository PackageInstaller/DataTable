namespace Slate.ActionClips
{
	[Category("Renderer")]
	public class SetMaterialTexture : ActorActionClip<Renderer>
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		[ShaderPropertyPopup(typeof(UnityEngine.Texture))]
		public string propertyName = "_MainTex";

		public UnityEngine.Texture texture;

		private UnityEngine.Texture originalTexture;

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
					case 1:
						obj = obj2;
						text = "null";
						goto IL_006c;
					case 3:
						obj = obj2;
						text = ((UnityEngine.Object)(texture)).name;
						goto IL_006c;
					case 0:
						{
							return string.Format((string)format, arg);
						}
						IL_006c:
						arg = text;
						format = obj;
						num = 0;
						continue;
					}
					if (!(UnityEngine.Object)(texture))
					{
						obj2 = "Set Texture\n{0}";
						num = 1;
					}
					else
					{
						obj2 = "Set Texture\n{0}";
						num = 3;
					}
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_502_default;
				__obf_state_502_default:
					if ((UnityEngine.Object)(((ActorActionClip<Renderer>)(this)).actor) != (UnityEngine.Object)(null))
					{
						goto __obf_state_502_1;
					}
					goto IL_0074;
				__obf_state_502_1:
					if ((UnityEngine.Object)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial) != (UnityEngine.Object)(null))
					{
						goto __obf_state_502_3;
					}
					goto IL_0074;
				__obf_state_502_3:
					return ((Material)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial)).HasProperty((string)(propertyName));
				__obf_state_502_2:
					{
						return (byte)(0) != 0;
					}
				IL_0074:
					goto __obf_state_502_2;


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

		private Material targetMaterial
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial;
					case 1:
						return ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).material;
					}
					num = ((!Application.isPlaying) ? 2 : 1);
				}
			}
		}

		protected override void OnEnter()
		{
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((SetMaterialTexture)(this)).DoSet();
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((SetMaterialTexture)(this)).DoSet();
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
			((SetMaterialTexture)(this)).DoReset();
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((SetMaterialTexture)(this)).DoReset();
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

		private void DoSet()
		{
			originalTexture = ((Material)(((SetMaterialTexture)(this)).targetMaterial)).GetTexture((string)(propertyName));
			((Material)(((SetMaterialTexture)(this)).targetMaterial)).SetTexture((string)(propertyName), (UnityEngine.Texture)(texture));
		}

		private void DoReset()
		{
			((Material)(((SetMaterialTexture)(this)).targetMaterial)).SetTexture((string)(propertyName), (UnityEngine.Texture)(originalTexture));
		}
	}
}
