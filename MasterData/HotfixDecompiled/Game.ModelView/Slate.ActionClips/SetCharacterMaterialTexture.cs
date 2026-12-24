namespace Slate.ActionClips
{
	[Category("角色专用")]
	[Name("设置角色材质球贴图")]
	public class SetCharacterMaterialTexture : ActorActionClip<Renderer>
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		public Material targetMaterial;

		[ShaderPropertyPopup(typeof(UnityEngine.Texture))]
		public string propertyName = "_MainTex";

		public UnityEngine.Texture texture;

		private UnityEngine.Texture originalTexture;

		private bool temporary;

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
					case 2:
						obj = obj2;
						text = ((UnityEngine.Object)(texture)).name;
						goto IL_006c;
					case 3:
						obj = obj2;
						text = "null";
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
						num = 3;
					}
					else
					{
						obj2 = "Set Texture\n{0}";
						num = 2;
					}
				}
			}
		}

		public override bool isValid
		{
			get
			{
								goto __obf_state_501_default;
				__obf_state_501_2:
					return ((IEnumerable<Material>)(((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterials)).Any((Func<Material, bool>)((Func<Material, bool>)((Material m) => ((Material)(m)).HasProperty((string)(propertyName)))));
				__obf_state_501_default:
					if ((UnityEngine.Object)(((ActorActionClip<Renderer>)(this)).actor) != (UnityEngine.Object)(null))
					{
						goto __obf_state_501_3;
					}
					goto IL_008d;
				__obf_state_501_3:
					if (((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterials != null)
					{
						goto __obf_state_501_2;
					}
					goto IL_008d;
				__obf_state_501_0:
					{
						return (byte)(0) != 0;
					}
				IL_008d:
					goto __obf_state_501_0;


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

		private IEnumerable<Material> GetMaterials()
		{
			int num = 2;
			Renderer[] array = default;
			int num2 = default;
			List<Material> list = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					Renderer renderer = array[num2];
					list.AddRange(((Renderer)(renderer)).sharedMaterials);
					num2 += 1;
					goto IL_0155;
				}
				case 5:
					if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(((ActorActionClip<Renderer>)(this)).actor)).transform)).parent) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if (num2 >= array.Length)
					{
						break;
					}
					num = 3;
					continue;
				case 4:
					if ((UnityEngine.Object)(((UnityEngine.Component)(((ActorActionClip<Renderer>)(this)).actor)).transform) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					array = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(((ActorActionClip<Renderer>)(this)).actor)).transform)).parent)).GetComponentsInChildren<Renderer>((((byte)(1))) != 0);
					num2 = 0;
					goto IL_0155;
				default:
					{
						list = new List<Material>();
						if ((UnityEngine.Object)(((ActorActionClip<Renderer>)(this)).actor) != (UnityEngine.Object)(null))
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_0155:
					num = 0;
					continue;
				}
				break;
			}
			return list;
		}

		protected override void OnEnter()
		{
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((SetCharacterMaterialTexture)(this)).DoSet();
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((SetCharacterMaterialTexture)(this)).DoSet();
					return;
				}
				if (temporary)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			((SetCharacterMaterialTexture)(this)).DoReset();
		}

		protected override void OnExit()
		{
			int num = 1;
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
				case 0:
					((SetCharacterMaterialTexture)(this)).DoReset();
					return;
				}
				num = 0;
			}
		}

		private void DoSet()
		{
			originalTexture = ((Material)(targetMaterial)).GetTexture((string)(propertyName));
			((Material)(targetMaterial)).SetTexture((string)(propertyName), (UnityEngine.Texture)(texture));
		}

		private void DoReset()
		{
			((Material)(targetMaterial)).SetTexture((string)(propertyName), (UnityEngine.Texture)(originalTexture));
		}
	}
}
