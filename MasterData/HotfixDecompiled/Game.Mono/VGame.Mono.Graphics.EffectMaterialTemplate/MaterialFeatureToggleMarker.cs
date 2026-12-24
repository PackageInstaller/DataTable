namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	public class MaterialFeatureToggleMarker : Marker, INotification
	{
		[Serializable]
		public class FeatureToggleItem
		{
			[Tooltip("特性名称（从配置文件中选择）")]
			public string featureName;

			[Tooltip("是否启用该特性")]
			public bool isEnabled;

			[Tooltip("Shader关键字开关（自动根据特性名称设置，也可手动覆盖）")]
			public string shaderKeywordToggle;

			[Tooltip("Shader关键字（自动根据特性名称设置，也可手动覆盖）")]
			public string shaderKeyword;

			public FeatureToggleItem()
			{
				featureName = "Aura";
				isEnabled = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				shaderKeyword = "";
			}

			public string GetActualShaderKeyword()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (!string.IsNullOrEmpty(shaderKeyword))
						{
							num = 1;
							break;
						}
						return "";
					case 3:
						return ((CharMatFeatureConfig)(MaterialFeatureToggleMarker.Config)).GetShaderKeyword((string)(featureName));
					case 1:
						return shaderKeyword;
					default:
						num = ((!(UnityEngine.Object)(MaterialFeatureToggleMarker.Config) != (UnityEngine.Object)(null)) ? 2 : 3);
						break;
					}
				}
			}

			public string GetActualShaderKeywordToggleStr()
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						return shaderKeywordToggle;
					default:
						num = ((!(UnityEngine.Object)(MaterialFeatureToggleMarker.Config) != (UnityEngine.Object)(null)) ? 0 : 2);
						break;
					case 0:
						if (!string.IsNullOrEmpty(shaderKeywordToggle))
						{
							num = 1;
							break;
						}
						return "";
					case 2:
						return ((CharMatFeatureConfig)(MaterialFeatureToggleMarker.Config)).GetShaderKeywordToggle((string)(featureName));
					}
				}
			}

			public string GetDisplayName()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CharMatFeatureConfig)(MaterialFeatureToggleMarker.Config)).GetDisplayName((string)(featureName));
					case 2:
						return featureName;
					}
					num = ((UnityEngine.Object)(MaterialFeatureToggleMarker.Config) != (UnityEngine.Object)(null) ? 0 : 2);
				}
			}
		}

		private static CharMatFeatureConfig _config;

		[Tooltip("特性开关设置列表")]
		public List<FeatureToggleItem> featureToggles = new List<FeatureToggleItem>();

		[Tooltip("是否应用到所有激活的Renderer")]
		public bool applyToAllActiveRenderers = (byte)(1) != 0;

		[Tooltip("目标Renderer路径列表（相对于Mesh_lod0的路径）")]
		public List<string> targetRendererPaths = new List<string>();

		[NonSerialized]
		public List<Renderer> targetRenderers = new List<Renderer>();

		public static CharMatFeatureConfig Config
		{
			get
			{
				int num = 1;
				string text = default;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(_config) == (UnityEngine.Object)(null))
						{
							num = 5;
							continue;
						}
						break;
					case 0:
						text = text.Substring(num2 + ExprUtility.Xor((-2097817526), (-2097817525)), ExprUtility.Subtract((text.Length - num2), (1)));
						text = text.Replace(".asset", "");
						goto IL_00a2;
					case 2:
						Log.LogError((string)("[MaterialFeatureToggleMarker] 未找到 CharMatFeatureConfig 配置文件"));
						break;
					case 4:
						if ((UnityEngine.Object)(_config) == (UnityEngine.Object)(null))
						{
							num = 2;
							continue;
						}
						break;
					case 3:
						num2 = text.LastIndexOf("/");
						if (num2 != -1)
						{
							num = 0;
							continue;
						}
						goto IL_00a2;
					case 5:
						{
							text = EffectMatTools.featureConfigPath;
							if (!string.IsNullOrEmpty(text))
							{
								num = 3;
								continue;
							}
							goto IL_00a2;
						}
						IL_00a2:
						num = 4;
						continue;
					}
					break;
				}
				return _config;
			}
		}

		public PropertyName id => new PropertyName("MaterialFeatureToggleMarker");
	}
}
