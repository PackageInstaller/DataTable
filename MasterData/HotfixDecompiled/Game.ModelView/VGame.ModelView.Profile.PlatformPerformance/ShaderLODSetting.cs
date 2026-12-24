namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "ShaderLODSetting", menuName = "性能分级配置文件/ShaderLODSetting", order = 1)]
	public class ShaderLODSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ShaderLODSettingPair, PerformanceLevel> <>9__8_0;

			public static Func<ShaderLODSettingPair, ShaderLODSettingData> <>9__8_1;

			internal PerformanceLevel <get_customSettingData>b__8_0(ShaderLODSettingPair p)
			{
				return p.level;
			}

			internal ShaderLODSettingData <get_customSettingData>b__8_1(ShaderLODSettingPair p)
			{
				return p.data;
			}
		}

		private const string KW_QUALITY_HIGH = "QUALITY_HIGH";

		private const string KW_QUALITY_MEDIUM = "QUALITY_MEDIUM";

		private const string KW_QUALITY_LOW = "QUALITY_LOW";

		public ShaderLODSettingData data;

		private Dictionary<PerformanceLevel, ShaderLODSettingData> _customSettingData;

		[SerializeField]
		private ShaderLODSettingPair[] _settingPairs;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)9;
				return performanceType.ToString();
			}
		}

		public Dictionary<PerformanceLevel, ShaderLODSettingData> customSettingData
		{
			get
			{
				int num = 2;
				ShaderLODSetting shaderLODSetting2 = default;
				ShaderLODSettingPair[] array2 = default;
				Func<ShaderLODSettingPair, PerformanceLevel> func2 = default;
				Func<ShaderLODSettingPair, ShaderLODSettingData> func6 = default;
				ShaderLODSetting shaderLODSetting4 = default;
				ShaderLODSettingPair[] array4 = default;
				Func<ShaderLODSettingPair, PerformanceLevel> func5 = default;
				Dictionary<PerformanceLevel, ShaderLODSettingData> result = default;
				while (true)
				{
					Dictionary<PerformanceLevel, ShaderLODSettingData> dictionary;
					ShaderLODSetting shaderLODSetting;
					ShaderLODSettingPair[] array;
					Func<ShaderLODSettingPair, PerformanceLevel> func;
					Func<ShaderLODSettingPair, ShaderLODSettingData> func3;
					ShaderLODSetting shaderLODSetting3;
					ShaderLODSettingPair[] array3;
					Func<ShaderLODSettingPair, PerformanceLevel> func4;
					switch (num)
					{
					case 4:
						dictionary = (shaderLODSetting2._customSettingData = ((IEnumerable<ShaderLODSettingPair>)(array2)).ToDictionary((Func<ShaderLODSettingPair, PerformanceLevel>)(func2), (Func<ShaderLODSettingPair, ShaderLODSettingData>)(func6)));
						goto IL_0118;
					case 6:
						shaderLODSetting = shaderLODSetting4;
						array = array4;
						func = func5;
						func3 = <>c.<>9__8_1;
						if (func3 == null)
						{
							func6 = func3;
							func2 = func;
							array2 = array;
							shaderLODSetting2 = shaderLODSetting;
							num = 0;
							break;
						}
						goto IL_0105;
					case 1:
						shaderLODSetting3 = shaderLODSetting4;
						array3 = array4;
						func4 = (<>c.<>9__8_0 = (ShaderLODSettingPair p) => p.level);
						goto IL_00e2;
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 3;
							break;
						}
						goto IL_0118;
					case 3:
						shaderLODSetting3 = this;
						array3 = _settingPairs;
						func4 = <>c.<>9__8_0;
						if (func4 == null)
						{
							func5 = func4;
							array4 = array3;
							shaderLODSetting4 = shaderLODSetting3;
							num = 1;
							break;
						}
						goto IL_00e2;
					case 0:
						shaderLODSetting = shaderLODSetting2;
						array = array2;
						func = func2;
						func3 = (<>c.<>9__8_1 = (ShaderLODSettingPair p) => p.data);
						goto IL_0105;
					case 5:
						{
							return result;
						}
						IL_0105:
						func6 = func3;
						func2 = func;
						array2 = array;
						shaderLODSetting2 = shaderLODSetting;
						num = 4;
						break;
						IL_00e2:
						func5 = func4;
						array4 = array3;
						shaderLODSetting4 = shaderLODSetting3;
						num = 6;
						break;
						IL_0118:
						result = dictionary;
						num = 5;
						break;
					}
				}
			}
		}

		public void Init()
		{
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			ShaderLODSetting.ApplyShaderQualityKeyword((ShaderLODLevel)((int)((ShaderLODSetting)(this)).customSettingData[level].ShaderLODLevel));
			return (byte)(1) != 0;
		}

		private static void ApplyShaderQualityKeyword(ShaderLODLevel lodLevel)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((lodLevel == (ShaderLODLevel)(100)) ? 2 : 5);
					break;
				case 3:
					Shader.DisableKeyword((string)("QUALITY_HIGH"));
					Shader.EnableKeyword((string)("QUALITY_MEDIUM"));
					Shader.DisableKeyword((string)("QUALITY_LOW"));
					ShaderPreLoader.OnShaderQualityApplied((2));
					return;
				case 0:
					Shader.EnableKeyword((string)("QUALITY_HIGH"));
					Shader.DisableKeyword((string)("QUALITY_MEDIUM"));
					Shader.DisableKeyword((string)("QUALITY_LOW"));
					ShaderPreLoader.OnShaderQualityApplied((3));
					return;
				case 6:
					if (lodLevel == (ShaderLODLevel)(400))
					{
						goto IL_0031;
					}
					return;
				case 5:
					if (lodLevel != (ShaderLODLevel)(200))
					{
						return;
					}
					num = 3;
					break;
				default:
					num = (((int)lodLevel <= ExprUtility.Multiply((-1222258517), (-646131112))) ? 4 : 7);
					break;
				case 7:
					if (lodLevel != (ShaderLODLevel)300)
					{
						num = 6;
						break;
					}
					goto IL_0031;
				case 2:
					{
						Shader.DisableKeyword((string)("QUALITY_HIGH"));
						Shader.DisableKeyword((string)("QUALITY_MEDIUM"));
						Shader.EnableKeyword((string)("QUALITY_LOW"));
						ShaderPreLoader.OnShaderQualityApplied((1));
						return;
					}
					IL_0031:
					num = 0;
					break;
				}
			}
		}

		private static void DisableAllQualityKeywords()
		{
			Shader.DisableKeyword((string)("QUALITY_HIGH"));
			Shader.DisableKeyword((string)("QUALITY_MEDIUM"));
			Shader.DisableKeyword((string)("QUALITY_LOW"));
		}

		public ShaderLODSetting()
		{
			ShaderLODSettingPair[] array = new ShaderLODSettingPair[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = new ShaderLODSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = new ShaderLODSettingData((byte)(1) != 0)
			};
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new ShaderLODSettingPair
			{
				level = (PerformanceLevel)3,
				data = new ShaderLODSettingData((byte)(1) != 0)
			};
			array[2] = new ShaderLODSettingPair
			{
				level = (PerformanceLevel)2,
				data = new ShaderLODSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[3] = new ShaderLODSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new ShaderLODSettingData((byte)(1) != 0)
			};
			array[4] = new ShaderLODSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				data = new ShaderLODSettingData((byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
