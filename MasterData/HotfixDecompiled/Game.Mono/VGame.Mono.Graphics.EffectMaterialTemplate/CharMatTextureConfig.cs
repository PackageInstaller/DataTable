namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	[CreateAssetMenu(fileName = "CharMatTextureConfig", menuName = "VGame/CharMatTextureConfig", order = 0)]
	public class CharMatTextureConfig : ScriptableObject
	{
		[Serializable]
		public class MaterialFeatureTypeConfig
		{
			[Tooltip("特性类型名称（唯一标识）")]
			public string typeName;

			[Tooltip("特性类型显示名称（中文描述）")]
			public string displayName;

			[Tooltip("对应的Shader属性名")]
			public string shaderPropertyName;

			[Tooltip("分类（用于编辑器分组显示）")]
			public string category = "其他";

			public MaterialFeatureTypeConfig(string typeName, string displayName, string shaderPropertyName, string category = "其他")
			{
				this.typeName = typeName;
				this.displayName = displayName;
				this.shaderPropertyName = shaderPropertyName;
				this.category = category;
			}
		}

		[Header("材质特性类型配置")]
		[Tooltip("材质特性类型列表")]
		public List<MaterialFeatureTypeConfig> materialFeatureTypes = new List<MaterialFeatureTypeConfig>
		{
			new MaterialFeatureTypeConfig("AuraOutlineNoise", "Aura Outline: Noise Texture", "_NoiseTex", "VFX贴图"),
			new MaterialFeatureTypeConfig("DisturbNoise", "故障扰动：扰动Noise贴图", "_DisturbNoiseTex", "VFX贴图"),
			new MaterialFeatureTypeConfig("ClipTransition", "裁剪效果：裁剪过渡贴图", "_ClipNoiseTex", "VFX贴图"),
			new MaterialFeatureTypeConfig("VFXEmission", "VFX自发光：VFX自发光贴图", "_VFXColorTex", "VFX贴图"),
			new MaterialFeatureTypeConfig("VFXFlow", "VFX流光效果：流光贴图", "_VFXFlowTex", "VFX贴图"),
			new MaterialFeatureTypeConfig("VFXDissolve", "VFX溶解效果：溶解贴图", "_VFXDissolveTex", "VFX贴图")
		};

		private Dictionary<string, MaterialFeatureTypeConfig> _configCache;

		public MaterialFeatureTypeConfig GetFeatureTypeConfig(string typeName)
		{
						goto __obf_state_396_default;
			__obf_state_396_0:
				((CharMatTextureConfig)(this)).BuildCache();
				goto IL_001a;
			__obf_state_396_default:
				if (_configCache == null)
				{
					goto __obf_state_396_0;
				}
				goto IL_001a;
			__obf_state_396_1:
				{
					_configCache.TryGetValue(typeName, out var value);
					return value;
				}
			IL_001a:
				goto __obf_state_396_1;


		}

		public string GetShaderPropertyName(string typeName)
		{
			int num = 5;
			object obj3 = default;
			object result = default;
			MaterialFeatureTypeConfig materialFeatureTypeConfig2 = default;
			while (true)
			{
				object obj;
				object obj2;
				switch (num)
				{
				case 4:
					obj = "";
					goto IL_007f;
				case 1:
					obj = obj3;
					if (obj == null)
					{
						result = obj;
						num = 4;
						break;
					}
					goto IL_007f;
				case 0:
					obj2 = materialFeatureTypeConfig2.shaderPropertyName;
					goto IL_006d;
				case 2:
					obj2 = null;
					goto IL_006d;
				default:
				{
					MaterialFeatureTypeConfig materialFeatureTypeConfig = ((CharMatTextureConfig)(this)).GetFeatureTypeConfig((string)(typeName));
					if (materialFeatureTypeConfig == null)
					{
						materialFeatureTypeConfig2 = materialFeatureTypeConfig;
						num = 2;
					}
					else
					{
						materialFeatureTypeConfig2 = materialFeatureTypeConfig;
						num = 0;
					}
					break;
				}
				case 3:
					{
						return (string)result;
					}
					IL_007f:
					result = obj;
					num = 3;
					break;
					IL_006d:
					obj3 = obj2;
					num = 1;
					break;
				}
			}
		}

		public string GetDisplayName(string typeName)
		{
			int num = 5;
			object obj3 = default;
			object result = default;
			MaterialFeatureTypeConfig materialFeatureTypeConfig = default;
			while (true)
			{
				object obj2;
				object obj;
				switch (num)
				{
				case 2:
					obj2 = obj3;
					if (obj2 == null)
					{
						result = obj2;
						num = 0;
						break;
					}
					goto IL_007b;
				case 4:
					obj = null;
					goto IL_0069;
				case 0:
					obj2 = typeName;
					goto IL_007b;
				default:
				{
					MaterialFeatureTypeConfig materialFeatureTypeConfig2 = ((CharMatTextureConfig)(this)).GetFeatureTypeConfig((string)(typeName));
					if (materialFeatureTypeConfig2 == null)
					{
						materialFeatureTypeConfig = materialFeatureTypeConfig2;
						num = 4;
					}
					else
					{
						materialFeatureTypeConfig = materialFeatureTypeConfig2;
						num = 1;
					}
					break;
				}
				case 1:
					obj = materialFeatureTypeConfig.displayName;
					goto IL_0069;
				case 3:
					{
						return (string)result;
					}
					IL_007b:
					result = obj2;
					num = 3;
					break;
					IL_0069:
					obj3 = obj;
					num = 2;
					break;
				}
			}
		}

		public List<string> GetAllTypeNames()
		{
			switch (0)
			{
			default:
			{
				List<string> list = new List<string>();
				List<MaterialFeatureTypeConfig>.Enumerator enumerator = materialFeatureTypes.GetEnumerator();
				try
				{
					MaterialFeatureTypeConfig current = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 2:
								list.Add(current.typeName);
								break;
							default:
								current = enumerator.Current;
								if (!string.IsNullOrEmpty(current.typeName))
								{
									num = 2;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							}
							break;
						}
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

		public Dictionary<string, List<MaterialFeatureTypeConfig>> GetTypesByCategory()
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, List<MaterialFeatureTypeConfig>> dictionary = new Dictionary<string, List<MaterialFeatureTypeConfig>>();
				List<MaterialFeatureTypeConfig>.Enumerator enumerator = materialFeatureTypes.GetEnumerator();
				try
				{
					MaterialFeatureTypeConfig current = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return dictionary;
							case 3:
								break;
							default:
								current = enumerator.Current;
								if (!dictionary.ContainsKey(current.category))
								{
									num = 1;
									continue;
								}
								goto IL_0095;
							case 1:
								{
									dictionary[current.category] = new List<MaterialFeatureTypeConfig>();
									goto IL_0095;
								}
								IL_0095:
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

		private void BuildCache()
		{
			switch (0)
			{
			default:
			{
				_configCache = new Dictionary<string, MaterialFeatureTypeConfig>();
				List<MaterialFeatureTypeConfig>.Enumerator enumerator = materialFeatureTypes.GetEnumerator();
				try
				{
					MaterialFeatureTypeConfig current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								_configCache[current.typeName] = current;
								break;
							default:
								current = enumerator.Current;
								if (!string.IsNullOrEmpty(current.typeName))
								{
									num = 2;
									continue;
								}
								break;
							}
							break;
						}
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

		private void OnEnable()
		{
			((CharMatTextureConfig)(this)).BuildCache();
		}

		private void OnValidate()
		{
			((CharMatTextureConfig)(this)).BuildCache();
		}
	}
}
