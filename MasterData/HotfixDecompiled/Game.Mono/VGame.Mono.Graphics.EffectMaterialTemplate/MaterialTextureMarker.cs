namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	public class MaterialTextureMarker : Marker, INotification
	{
		[Serializable]
		public class TextureSetItem
		{
			[Tooltip("材质特性类型名称（从配置文件中选择）")]
			public string featureTypeName;

			[Tooltip("要设置的贴图")]
			public Texture texture;

			[Tooltip("Shader属性名称（自动根据特性类型设置，也可手动覆盖）")]
			public string shaderPropertyName;

			public TextureSetItem()
			{
				featureTypeName = "NMap";
				texture = null;
				shaderPropertyName = "";
			}

			public string GetActualShaderPropertyName()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((!string.IsNullOrEmpty(shaderPropertyName)) ? 2 : 1);
						break;
					case 2:
						return shaderPropertyName;
					case 1:
						if ((UnityEngine.Object)(MaterialTextureMarker.Config) != (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						return "";
					case 3:
						return ((CharMatTextureConfig)(MaterialTextureMarker.Config)).GetShaderPropertyName((string)(featureTypeName));
					}
				}
			}

			public string GetDisplayName()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CharMatTextureConfig)(MaterialTextureMarker.Config)).GetDisplayName((string)(featureTypeName));
					case 2:
						return featureTypeName;
					}
					num = ((UnityEngine.Object)(MaterialTextureMarker.Config) != (UnityEngine.Object)(null) ? 1 : 2);
				}
			}
		}

		private static CharMatTextureConfig _config;

		[Tooltip("贴图设置列表")]
		public List<TextureSetItem> textureSettings = new List<TextureSetItem>();

		[Tooltip("是否应用到所有激活的Renderer")]
		public bool applyToAllActiveRenderers = (byte)(1) != 0;

		[Tooltip("目标Renderer路径列表（相对于Mesh_lod0的路径）")]
		public List<string> targetRendererPaths = new List<string>();

		[NonSerialized]
		public List<Renderer> targetRenderers = new List<Renderer>();

		public static CharMatTextureConfig Config
		{
			get
			{
				int num = 3;
				string text = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						Log.LogError((string)("[MaterialTextureMarker] 未找到 CharMatTextureConfig 配置文件"));
						break;
					case 5:
						text = EffectMatTools.assTexturePath;
						if (!string.IsNullOrEmpty(text))
						{
							num = 0;
							continue;
						}
						goto IL_0062;
					default:
						if ((UnityEngine.Object)(_config) == (UnityEngine.Object)(null))
						{
							num = 5;
							continue;
						}
						break;
					case 2:
						if ((UnityEngine.Object)(_config) == (UnityEngine.Object)(null))
						{
							num = 4;
							continue;
						}
						break;
					case 1:
						text = text.Substring(num2 + ExprUtility.Xor((-2097817526), (-2097817525)), text.Length - num2 - (1));
						text = text.Replace(".asset", "");
						goto IL_0062;
					case 0:
						{
							num2 = text.LastIndexOf("/");
							if (num2 != -1)
							{
								num = 1;
								continue;
							}
							goto IL_0062;
						}
						IL_0062:
						num = 2;
						continue;
					}
					break;
				}
				return _config;
			}
		}

		public PropertyName id => new PropertyName("MaterialTextureMarker");

		public static string GetDefaultShaderPropertyName(string featureTypeName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(MaterialTextureMarker.Config) != (UnityEngine.Object)(null))
					{
						break;
					}
					return "";
				case 1:
					return ((CharMatTextureConfig)(MaterialTextureMarker.Config)).GetShaderPropertyName((string)(featureTypeName));
				}
				num = 1;
			}
		}

		public static string GetFeatureTypeDescription(string featureTypeName)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CharMatTextureConfig)(MaterialTextureMarker.Config)).GetDisplayName((string)(featureTypeName));
				}
				if ((UnityEngine.Object)(MaterialTextureMarker.Config) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return featureTypeName;
			}
		}

		public static List<string> GetAllFeatureTypeNames()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CharMatTextureConfig)(MaterialTextureMarker.Config)).GetAllTypeNames();
				}
				if ((UnityEngine.Object)(MaterialTextureMarker.Config) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return new List<string>();
			}
		}
	}
}
