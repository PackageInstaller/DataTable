namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "VRSSetting", menuName = "性能分级配置文件/VRSSetting", order = 1)]
	public class VRSSetting : CustomSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<VRSSettingPair, PerformanceLevel> <>9__5_0;

			public static Func<VRSSettingPair, VRSSettingData> <>9__5_1;

			internal PerformanceLevel <get_customSettingData>b__5_0(VRSSettingPair p)
			{
				return p.level;
			}

			internal VRSSettingData <get_customSettingData>b__5_1(VRSSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private VRSSettingPair[] _settingPairs;

		private Dictionary<PerformanceLevel, VRSSettingData> _customSettingData;

		public override string showName => ((PerformanceType)(19)/*cast due to constrained. prefix*/).ToString();

		public Dictionary<PerformanceLevel, VRSSettingData> customSettingData
		{
			get
			{
				int num = 2;
				Dictionary<PerformanceLevel, VRSSettingData> result = default;
				Func<VRSSettingPair, PerformanceLevel> func2 = default;
				VRSSettingPair[] array2 = default;
				VRSSetting vRSSetting2 = default;
				VRSSetting vRSSetting3 = default;
				VRSSettingPair[] array3 = default;
				Func<VRSSettingPair, PerformanceLevel> func5 = default;
				Func<VRSSettingPair, VRSSettingData> func4 = default;
				while (true)
				{
					Dictionary<PerformanceLevel, VRSSettingData> dictionary;
					VRSSetting vRSSetting4;
					VRSSettingPair[] array4;
					Func<VRSSettingPair, PerformanceLevel> func6;
					VRSSetting vRSSetting;
					VRSSettingPair[] array;
					Func<VRSSettingPair, PerformanceLevel> func;
					Func<VRSSettingPair, VRSSettingData> func3;
					switch (num)
					{
					default:
						dictionary = _customSettingData;
						if (dictionary == null)
						{
							result = dictionary;
							num = 1;
							break;
						}
						goto IL_0118;
					case 1:
						vRSSetting4 = this;
						array4 = _settingPairs;
						func6 = <>c.<>9__5_0;
						if (func6 == null)
						{
							func2 = func6;
							array2 = array4;
							vRSSetting2 = vRSSetting4;
							num = 3;
							break;
						}
						goto IL_00e2;
					case 3:
						vRSSetting4 = vRSSetting2;
						array4 = array2;
						func6 = (<>c.<>9__5_0 = (VRSSettingPair p) => p.level);
						goto IL_00e2;
					case 0:
						dictionary = (vRSSetting3._customSettingData = ((IEnumerable<VRSSettingPair>)(array3)).ToDictionary((Func<VRSSettingPair, PerformanceLevel>)(func5), (Func<VRSSettingPair, VRSSettingData>)(func4)));
						goto IL_0118;
					case 6:
						vRSSetting = vRSSetting3;
						array = array3;
						func = func5;
						func3 = (<>c.<>9__5_1 = (VRSSettingPair p) => p.data);
						goto IL_0105;
					case 4:
						vRSSetting = vRSSetting2;
						array = array2;
						func = func2;
						func3 = <>c.<>9__5_1;
						if (func3 == null)
						{
							func4 = func3;
							func5 = func;
							array3 = array;
							vRSSetting3 = vRSSetting;
							num = 6;
							break;
						}
						goto IL_0105;
					case 5:
						{
							return result;
						}
						IL_0105:
						func4 = func3;
						func5 = func;
						array3 = array;
						vRSSetting3 = vRSSetting;
						num = 0;
						break;
						IL_0118:
						result = dictionary;
						num = 5;
						break;
						IL_00e2:
						func2 = func6;
						array2 = array4;
						vRSSetting2 = vRSSetting4;
						num = 4;
						break;
					}
				}
			}
		}

		public override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 4;
			VRSSettingData value = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((VRSSetting)(this)).customSettingData.TryGetValue(level, out value)) ? 1 : 2);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					VRSRenderFeature.EnableVRS = ((value.enable ? ((byte)1) : ((byte)0))) != 0;
					if ((UnityEngine.Object)(VRSRenderFeature.featureInstance) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00a4;
				case 0:
					VRSRenderFeature.featureInstance.defaultMode = value.mode;
					goto IL_00a4;
				case 3:
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00a4:
					num = 3;
					break;
				}
			}
		}

		public override void RefreshSetting(bool b)
		{
			int num = ((!b) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				default:
					VRSRenderFeature.EnableVRS = (((byte)(0))) != 0;
					if (!(UnityEngine.Object)(VRSRenderFeature.featureInstance) != (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 2:
					VRSRenderFeature.featureInstance.defaultMode = (VariableRateShadingMode)(1);
					VRSRenderFeature.CurrentGlobalVRSMode = (VariableRateShadingMode)(1);
					return;
				case 1:
					((CustomSetting)(this)).ForceRefreshSetting();
					return;
				}
				num = 2;
			}
		}

		public VRSSetting()
		{
			VRSSettingPair[] array = new VRSSettingPair[2];
			array[0] = new VRSSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new VRSSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = new VRSSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new VRSSettingData((byte)(1) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
