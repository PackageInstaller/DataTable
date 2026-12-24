namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	[CreateAssetMenu(fileName = "CharMatFeatureConfig", menuName = "VGame/材质特性开关配置", order = 2)]
	public class CharMatFeatureConfig : ScriptableObject
	{
		[Serializable]
		public class FeatureConfig
		{
			[Tooltip("特性名称（唯一标识）")]
			public string featureName;

			[Tooltip("显示名称（中文）")]
			public string displayName;

			[Tooltip("Shader关键字开关")]
			public string shaderKeywordToggle;

			[Tooltip("Shader关键字")]
			public string shaderKeyword;

			[Tooltip("特性分类")]
			public string category = "VFX特性";

			[Tooltip("描述")]
			[TextArea(2, 4)]
			public string description;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public string featureName;

			internal bool <GetDisplayName>b__0(FeatureConfig f)
			{
				return f.featureName == featureName;
			}
		}

		[Tooltip("所有特性配置")]
		public List<FeatureConfig> features = new List<FeatureConfig>
		{
			new FeatureConfig
			{
				featureName = "Glitch",
				displayName = "故障效果",
				shaderKeywordToggle = "_UseDisturb",
				shaderKeyword = "_Glitch",
				category = "VFX特性",
				description = "故障扭曲效果"
			},
			new FeatureConfig
			{
				featureName = "VFXEmission",
				displayName = "VFX自发光",
				shaderKeywordToggle = "_VFXEMISSION",
				shaderKeyword = "_VFXEMISSION",
				category = "VFX特性",
				description = "VFX自发光效果"
			},
			new FeatureConfig
			{
				featureName = "VFXFlow",
				displayName = "VFX流光效果",
				shaderKeywordToggle = "_VFXFLOW",
				shaderKeyword = "_VFXFLOW",
				category = "VFX特性",
				description = "流光效果"
			},
			new FeatureConfig
			{
				featureName = "VFXDissolve",
				displayName = "VFX溶解效果",
				shaderKeywordToggle = "_VFXDISSOLVE",
				shaderKeyword = "_VFXDISSOLVE",
				category = "VFX特性",
				description = "溶解消失效果"
			},
			new FeatureConfig
			{
				featureName = "VFXFresnel",
				displayName = "VFX菲涅尔效果",
				shaderKeywordToggle = "_VFXFRESNEL",
				shaderKeyword = "_VFXFRESNEL",
				category = "VFX特性",
				description = "菲涅尔边缘光效果"
			},
			new FeatureConfig
			{
				featureName = "Clip",
				displayName = "裁剪效果",
				shaderKeywordToggle = "_ALPHATEST_ON",
				shaderKeyword = "_ALPHATEST_ON",
				category = "VFX特性",
				description = "裁剪遮罩效果"
			}
		};

		public string GetShaderKeyword(string featureName)
		{
			int num = 0;
			FeatureConfig featureConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					featureConfig = features.Find((FeatureConfig f) => f.featureName == featureName);
					if (featureConfig == null)
					{
						return "";
					}
					break;
				case 1:
					return featureConfig.shaderKeyword;
				}
				num = 1;
			}
		}

		public string GetShaderKeywordToggle(string featureName)
		{
			int num = 0;
			FeatureConfig featureConfig = default;
			while (true)
			{
				switch (num)
				{
				default:
					featureConfig = features.Find((FeatureConfig f) => f.featureName == featureName);
					if (featureConfig == null)
					{
						return "";
					}
					break;
				case 1:
					return featureConfig.shaderKeywordToggle;
				}
				num = 1;
			}
		}

		public string GetDisplayName(string featureName)
		{
			int num = 2;
			<>c__DisplayClass4_0 obj = default;
			FeatureConfig featureConfig = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return obj.featureName;
				case 0:
					return featureConfig.displayName;
				}
				obj = new <>c__DisplayClass4_0();
				obj.featureName = featureName;
				featureConfig = features.Find(obj.<GetDisplayName>b__0);
				num = ((featureConfig == null) ? 1 : 0);
			}
		}

		public List<string> GetAllFeatureNames()
		{
			switch (0)
			{
			default:
			{
				List<string> list = new List<string>();
				List<FeatureConfig>.Enumerator enumerator = features.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return list;
							}
							break;
						}
						FeatureConfig current = enumerator.Current;
						list.Add(current.featureName);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public Dictionary<string, List<FeatureConfig>> GetFeaturesByCategory()
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, List<FeatureConfig>> dictionary = new Dictionary<string, List<FeatureConfig>>();
				List<FeatureConfig>.Enumerator enumerator = features.GetEnumerator();
				try
				{
					FeatureConfig current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (!dictionary.ContainsKey(current.category))
								{
									num = 2;
									continue;
								}
								goto IL_007b;
							case 3:
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return dictionary;
							case 2:
								{
									dictionary[current.category] = new List<FeatureConfig>();
									goto IL_007b;
								}
								IL_007b:
								num = 3;
								continue;
							}
							break;
						}
						dictionary[current.category].Add(current);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
