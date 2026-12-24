namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "ResolutionSetting", menuName = "性能分级配置文件/ResolutionSetting", order = 1)]
	public class ResolutionSetting : CustomSetting, ITabletProfileSetting
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ResolutionSettingPair, PerformanceLevel> <>9__13_0;

			public static Func<ResolutionSettingPair, ResolutionSettingData> <>9__13_1;

			internal PerformanceLevel <get_customSettingData>b__13_0(ResolutionSettingPair p)
			{
				return p.level;
			}

			internal ResolutionSettingData <get_customSettingData>b__13_1(ResolutionSettingPair p)
			{
				return p.data;
			}
		}

		[SerializeField]
		private BattleProfile<ResolutionSettingPair> _tabletAndroid = new BattleProfile<ResolutionSettingPair>();

		[SerializeField]
		private BattleProfile<ResolutionSettingPair> _tabletIOS = new BattleProfile<ResolutionSettingPair>();

		public ResolutionSettingData data;

		private Dictionary<PerformanceLevel, ResolutionSettingData> _customSettingData;

		private int originWidth;

		private int originHeight;

		[SerializeField]
		private ResolutionSettingPair[] _settingPairs;

		public override string showName
		{
			get
			{
				PerformanceType performanceType = (PerformanceType)8;
				return performanceType.ToString();
			}
		}

		public Dictionary<PerformanceLevel, ResolutionSettingData> customSettingData
		{
			get
			{
				int num = 2;
				ResolutionSetting resolutionSetting3 = default;
				ResolutionSettingPair[] array3 = default;
				Func<ResolutionSettingPair, PerformanceLevel> func4 = default;
				Dictionary<PerformanceLevel, ResolutionSettingData> result = default;
				ResolutionSetting resolutionSetting = default;
				ResolutionSettingPair[] array = default;
				Func<ResolutionSettingPair, PerformanceLevel> func = default;
				Func<ResolutionSettingPair, ResolutionSettingData> func2 = default;
				while (true)
				{
					ResolutionSetting resolutionSetting4;
					ResolutionSettingPair[] array4;
					Func<ResolutionSettingPair, PerformanceLevel> func6;
					Dictionary<PerformanceLevel, ResolutionSettingData> dictionary;
					ResolutionSetting resolutionSetting2;
					ResolutionSettingPair[] array2;
					Func<ResolutionSettingPair, PerformanceLevel> func3;
					Func<ResolutionSettingPair, ResolutionSettingData> func5;
					switch (num)
					{
					case 4:
						resolutionSetting4 = resolutionSetting3;
						array4 = array3;
						func6 = (<>c.<>9__13_0 = (ResolutionSettingPair p) => p.level);
						goto IL_00e2;
					case 3:
						resolutionSetting4 = this;
						array4 = _settingPairs;
						func6 = <>c.<>9__13_0;
						if (func6 == null)
						{
							func4 = func6;
							array3 = array4;
							resolutionSetting3 = resolutionSetting4;
							num = 4;
							break;
						}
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
					case 6:
						resolutionSetting2 = resolutionSetting;
						array2 = array;
						func3 = func;
						func5 = (<>c.<>9__13_1 = (ResolutionSettingPair p) => p.data);
						goto IL_0105;
					case 0:
						resolutionSetting2 = resolutionSetting3;
						array2 = array3;
						func3 = func4;
						func5 = <>c.<>9__13_1;
						if (func5 == null)
						{
							func2 = func5;
							func = func3;
							array = array2;
							resolutionSetting = resolutionSetting2;
							num = 6;
							break;
						}
						goto IL_0105;
					case 5:
						dictionary = (resolutionSetting._customSettingData = ((IEnumerable<ResolutionSettingPair>)(array)).ToDictionary((Func<ResolutionSettingPair, PerformanceLevel>)(func), (Func<ResolutionSettingPair, ResolutionSettingData>)(func2)));
						goto IL_0118;
					case 1:
						{
							return result;
						}
						IL_00e2:
						func4 = func6;
						array3 = array4;
						resolutionSetting3 = resolutionSetting4;
						num = 0;
						break;
						IL_0105:
						func2 = func5;
						func = func3;
						array = array2;
						resolutionSetting = resolutionSetting2;
						num = 5;
						break;
						IL_0118:
						result = dictionary;
						num = 1;
						break;
					}
				}
			}
		}

		public unsafe override string GetPerformanceShowTips(PerformanceLevel level)
		{
			int num = 1;
			ResolutionSettingData resolutionSettingData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return level.ToString();
				case 2:
					return resolutionSettingData.quality.ToString();
				}
				num = ((!((ResolutionSetting)(this)).TryGetData((PerformanceLevel)((int)level), out *(ResolutionSettingData*)((UIntPtr)(&resolutionSettingData)))) ? 0 : 2);
			}
		}

		private BattleProfile<ResolutionSettingPair> GetTabletProfile(PlatformKind platform)
		{
			return BattleProfileUtil.GetTablet((PlatformKind)((int)platform), (BattleProfile<ResolutionSettingPair>)(_tabletAndroid), (BattleProfile<ResolutionSettingPair>)(_tabletIOS));
		}

		private bool TryGetData(PerformanceLevel level, out ResolutionSettingData data)
		{
			int num = 3;
			BattleProfile<ResolutionSettingPair> battleProfile = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!battleProfile.followOutOfBattle)
					{
						num = 6;
						break;
					}
					goto IL_009e;
				case 5:
					data = battleProfile.settingPairs[num2].data;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					battleProfile = ((ResolutionSetting)(this)).GetTabletProfile((PlatformKind)((int)PlatformKindUtil.Current));
					if (battleProfile != null)
					{
						num = 4;
						break;
					}
					goto IL_009e;
				case 0:
					Log.LogWarning((string)("[ResolutionSetting] 平板配置缺少 level={0} 的数据，回退手机配置"), (PerformanceLevel)((int)level));
					goto IL_009e;
				default:
					if (BattleProfileUtil.IsTablet)
					{
						num = 1;
						break;
					}
					goto IL_009e;
				case 6:
					num2 = ResolutionSetting.IndexOfLevel((battleProfile.settingPairs), (PerformanceLevel)((int)level));
					num = ((num2 >= 0) ? 5 : 0);
					break;
				case 2:
					{
						return ((ResolutionSetting)(this)).customSettingData.TryGetValue(level, out data);
					}
					IL_009e:
					num = 2;
					break;
				}
			}
		}

		private static int IndexOfLevel(ResolutionSettingPair[] pairs, PerformanceLevel level)
		{
			if (pairs == null)
			{
				return -1;
			}
			int num2 = default;
						goto __obf_state_1152_default;
			__obf_state_1152_3:
				if (pairs[num2].level != level)
				{
					goto __obf_state_1152_1;
				}
				return num2;
			__obf_state_1152_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0065;
			__obf_state_1152_2:
				if (num2 < pairs.Length)
				{
					goto __obf_state_1152_3;
				}
				return -1;
			__obf_state_1152_1:
				{
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0065;
				}
			IL_0065:
				goto __obf_state_1152_2;


		}

		public void CopyInheritedToTablet(PlatformKind platform, bool battle)
		{
			int num = 1;
			BattleProfile<ResolutionSettingPair> battleProfile3 = default;
			ResolutionSettingPair[] array2 = default;
			BattleProfile<ResolutionSettingPair> battleProfile2 = default;
			while (true)
			{
				BattleProfile<ResolutionSettingPair> battleProfile;
				ResolutionSettingPair[] array;
				switch (num)
				{
				case 3:
					battleProfile3.settingPairs = (ResolutionSettingPair[])array2.Clone();
					return;
				default:
					battleProfile2 = ((ResolutionSetting)(this)).GetTabletProfile((PlatformKind)((int)platform));
					if (battleProfile2 != null && !battle)
					{
						num = 2;
						continue;
					}
					return;
				case 0:
					battleProfile = battleProfile3;
					array = Array.Empty<ResolutionSettingPair>();
					break;
				case 2:
					battleProfile = battleProfile2;
					array = _settingPairs;
					if (array == null)
					{
						array2 = array;
						battleProfile3 = battleProfile;
						num = 0;
						continue;
					}
					break;
				}
				array2 = array;
				battleProfile3 = battleProfile;
				num = 3;
			}
		}

		public void FillMissingTabletLevels(PlatformKind platform, bool battle)
		{
			int num = 10;
			int num2 = default;
			ResolutionSettingPair[] array = default;
			List<ResolutionSettingPair> list3 = default;
			ResolutionSettingPair resolutionSettingPair2 = default;
			List<ResolutionSettingPair> list4 = default;
			ResolutionSettingPair item2 = default;
			int num3 = default;
			ResolutionSettingPair[] array2 = default;
			List<ResolutionSettingPair> list = default;
			BattleProfile<ResolutionSettingPair> battleProfile = default;
			ResolutionSettingPair[] array3 = default;
			ResolutionSettingPair item = default;
			while (true)
			{
				ResolutionSettingPair[] array4;
				List<ResolutionSettingPair> list2;
				ResolutionSettingPair resolutionSettingPair;
				switch (num)
				{
				case 13:
					num = ((num2 >= array.Length) ? 0 : 2);
					break;
				case 1:
					array4 = Array.Empty<ResolutionSettingPair>();
					goto IL_025f;
				case 9:
					list2 = list3;
					resolutionSettingPair = resolutionSettingPair2;
					goto IL_0289;
				case 15:
					list4.Add(item2);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0141;
				case 2:
				{
					resolutionSettingPair2 = array[num2];
					num3 = ResolutionSetting.IndexOfLevel((array2), (PerformanceLevel)((int)resolutionSettingPair2.level));
					List<ResolutionSettingPair> list5 = list;
					if (num3 < 0)
					{
						list3 = list5;
						num = 9;
					}
					else
					{
						list3 = list5;
						num = 11;
					}
					break;
				}
				case 3:
					array4 = battleProfile.settingPairs;
					if (array4 == null)
					{
						array3 = array4;
						num = 1;
						break;
					}
					goto IL_025f;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_016a;
				case 4:
					num = ((num2 < array.Length) ? 5 : 7);
					break;
				case 0:
					array = array2;
					num2 = 0;
					goto IL_016a;
				case 12:
					if (_settingPairs == null)
					{
						return;
					}
					num = 3;
					break;
				case 14:
					list.Add(item);
					goto IL_0062;
				case 5:
					item = array[num2];
					if (ResolutionSetting.IndexOfLevel((_settingPairs), (PerformanceLevel)((int)item.level)) < 0)
					{
						num = 14;
						break;
					}
					goto IL_0062;
				case 11:
					list2 = list3;
					resolutionSettingPair = array2[num3];
					goto IL_0289;
				case 8:
					array2 = array3;
					list = new List<ResolutionSettingPair>(Math.Max(array2.Length, _settingPairs.Length));
					array = _settingPairs;
					num2 = 0;
					goto IL_0141;
				default:
					battleProfile = ((ResolutionSetting)(this)).GetTabletProfile((PlatformKind)((int)platform));
					if ((battleProfile == null) | battle)
					{
						return;
					}
					num = 12;
					break;
				case 7:
					{
						battleProfile.settingPairs = list.ToArray();
						return;
					}
					IL_0062:
					num = 6;
					break;
					IL_0141:
					num = 13;
					break;
					IL_0289:
					item2 = resolutionSettingPair;
					list4 = list2;
					num = 15;
					break;
					IL_016a:
					num = 4;
					break;
					IL_025f:
					array3 = array4;
					num = 8;
					break;
				}
			}
		}

		public override void ClearDetailCache()
		{
			((CustomSetting)(this)).ClearDetailCache();
			_customSettingData = null;
		}

		public void Init()
		{
		}

		public unsafe override bool ApplyCustomSettingLevel(PerformanceLevel level)
		{
			int num = 0;
			ResolutionSettingData resolutionSettingData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!ResolutionModule.HasSampledOrigin)
					{
						goto IL_002a;
					}
					goto IL_0036;
				case 4:
					if (resolutionSettingData.quality != ResolutionQuality.Full)
					{
						num = 1;
						break;
					}
					goto IL_002a;
				default:
					num = ((!((ResolutionSetting)(this)).TryGetData((PerformanceLevel)((int)level), out *(ResolutionSettingData*)((UIntPtr)(&resolutionSettingData)))) ? 3 : 4);
					break;
				case 3:
					Log.LogWarning((string)("[ResolutionSetting] 未找到 level={0} 对应的配置"), (PerformanceLevel)((int)level));
					return (byte)(0) != 0;
				case 2:
					{
						originWidth = ResolutionModule.OriginScreenWidth;
						originHeight = ResolutionModule.OriginScreenHeight;
						ResolutionSetting.SetResolution((ResolutionQuality)((int)resolutionSettingData.quality), (ResolutionMode)((int)resolutionSettingData.mode), (originWidth), (originHeight));
						ResolutionModule.RecordLastApplied((ResolutionQuality)((int)resolutionSettingData.quality), (ResolutionMode)((int)resolutionSettingData.mode), (originWidth), (originHeight));
						return (byte)(1) != 0;
					}
					IL_002a:
					ResolutionModule.SampleOriginScreenSize();
					goto IL_0036;
					IL_0036:
					num = 2;
					break;
				}
			}
		}

		public unsafe static void SetResolution(ResolutionQuality quality, ResolutionMode mode, int originWidth, int originHeight)
		{
			int num = 0;
			Vector2Int vector2Int = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Vector2Int*)((nint)(&vector2Int)))->y > 0)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					ResolutionSetting.SetResolution((((Vector2Int*)((nint)(&vector2Int)))->x), (((Vector2Int*)((nint)(&vector2Int)))->y), (originWidth), (originHeight));
					return;
				}
				vector2Int = ResolutionSetting.CalcTargetSize((ResolutionQuality)((int)quality), (ResolutionMode)((int)mode), (originWidth), (originHeight));
				if (((Vector2Int*)((nint)(&vector2Int)))->x > 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public static Vector2Int CalcTargetSize(ResolutionQuality quality, ResolutionMode mode, int originWidth, int originHeight)
		{
			int num = 6;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					return ResolutionSetting.CalcScaleModeSize((ExprUtility.Multiply((209763203), (-1254035296))), (originWidth), (originHeight), ((flag ? ((byte)1) : ((byte)0))) != 0);
				case 1:
				{
					float num2 = (float)originWidth / -408504368;
					float num3 = (float)originHeight / -404771226;
					float num4 = Mathf.Min((num2), (num3));
					num4 = Mathf.Min((num4), (1908845755));
					return new Vector2Int((int)(-408504368 * num4), (int)(-404771226 * num4));
				}
				case 7:
					return ResolutionSetting.CalcScaleModeSize((1080), (originWidth), (originHeight), (((byte)(1))) != 0);
				case 0:
					return new Vector2Int(originWidth * 2 / 3, originHeight * 2 / 3);
				case 11:
					return new Vector2Int(ExprUtility.Divide((originWidth), (3)), originHeight / 3);
				case 14:
					return new Vector2Int(ExprUtility.Divide((originWidth), (2)), originHeight / 2);
				case 8:
					return ResolutionSetting.CalcScaleModeSize((1440), (originWidth), (originHeight), ((flag ? ((byte)1) : ((byte)0))) != 0);
				case 4:
					return new Vector2Int(ExprUtility.Divide((originWidth), (ExprUtility.Add((2018297415), (-2018297411)))), originHeight / (4));
				case 12:
					return new Vector2Int(originWidth * 3 / (4), originHeight * 3 / (4));
				case 15:
					return ResolutionSetting.CalcScaleModeSize((800), (originWidth), (originHeight), ((flag ? ((byte)1) : ((byte)0))) != 0);
				case 3:
					return new Vector2Int(originWidth, originHeight);
				case 10:
					return ResolutionSetting.CalcScaleModeSize((880), (originWidth), (originHeight), ((flag ? ((byte)1) : ((byte)0))) != 0);
				case 9:
					return ResolutionSetting.CalcScaleModeSize((1080), (originWidth), (originHeight), ((flag ? ((byte)1) : ((byte)0))) != 0);
				case 5:
					return ResolutionSetting.CalcScaleModeSize((720), (originWidth), (originHeight), ((flag ? ((byte)1) : ((byte)0))) != 0);
				case 2:
					return Vector2Int.zero;
				}
				flag = ResolutionSetting.UseLetterboxBand((ResolutionMode)((int)mode), (originWidth), (originHeight));
				num = quality switch
				{
					ResolutionQuality.WH2D3 => 0, 
					ResolutionQuality.r2k => 8, 
					ResolutionQuality.r1080pHD => (!flag) ? 1 : 7, 
					ResolutionQuality.WH1D4 => 4, 
					ResolutionQuality.r800p => 15, 
					ResolutionQuality.r480p => 13, 
					ResolutionQuality.Full => 3, 
					ResolutionQuality.r1080p => 9, 
					ResolutionQuality.WH3D4 => 12, 
					ResolutionQuality.r720p => 5, 
					ResolutionQuality.r880p => 10, 
					ResolutionQuality.WH1D3 => 11, 
					ResolutionQuality.WH1D2 => 14, 
					_ => 2, 
				};
			}
		}

		public static void SetResolution(int w, int h, int originWidth = 0, int originHeight = 0)
		{
			FullScreenMode fullScreenMode = Screen.fullScreenMode;
			ScreenResolutionHelper.SetResolution((w), (h), (FullScreenMode)((int)fullScreenMode), (ExprUtility.Multiply((-1691519837), (0))), (originWidth), (originHeight));
			Log.LogInfo((string)("<Color=red>设置目标分辨率：</Color>{0}-{1} mode={2} origin={3}x{4}"), (w), (h), (FullScreenMode)((int)fullScreenMode), (originWidth), (originHeight));
		}

		public static void SetResolutionFixMode(int width, int originWidth, int originHeight, bool isPhysicsChange = false)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((originHeight < width) ? 1 : 0);
					break;
				case 1:
					ResolutionSetting.SetResolution((originWidth), (originHeight), (originWidth), (originHeight));
					return;
				case 0:
					ResolutionSetting.SetResolution((ExprUtility.Divide((originWidth * width), (originHeight))), (width), (originWidth), (originHeight));
					return;
				}
			}
		}

		private static bool UseLetterboxBand(ResolutionMode mode, int originWidth, int originHeight)
		{
			int num = 4;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return num2 + 755033775 < -1466732512;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((mode != (ResolutionMode)2) ? 1 : 3);
					break;
				case 3:
					num2 = LetterboxAdapter.GetNormalizedAspect((originWidth), (originHeight));
					num = ((num2 > 1913848805) ? 0 : 2);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		private static Vector2Int CalcScaleModeSize(int height, int originWidth, int originHeight, bool letterboxBand)
		{
			switch ((!letterboxBand) ? 1 : 0)
			{
			default:
			{
				int num2 = Mathf.Max((originWidth), (originHeight));
				float num3 = Mathf.Min(((float)height / (ExprUtility.Multiply((num2), (1159919853)) / 1904539547)), (1908845755));
				return new Vector2Int((int)((float)originWidth * num3), (int)((float)originHeight * num3));
			}
			case 1:
			{
				float num = (float)((double)height / (double)originHeight);
				num = Mathf.Min((num), (1908845755));
				return new Vector2Int((int)((float)originWidth * num), (int)((float)originHeight * num));
			}
			}
		}

		public ResolutionSetting()
		{
			ResolutionSettingPair[] array = new ResolutionSettingPair[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = new ResolutionSettingPair
			{
				level = (PerformanceLevel)6,
				data = new ResolutionSettingData((byte)(1) != 0)
			};
			array[1] = new ResolutionSettingPair
			{
				level = (PerformanceLevel)5,
				data = new ResolutionSettingData((byte)(1) != 0)
			};
			array[2] = new ResolutionSettingPair
			{
				level = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				data = new ResolutionSettingData((byte)(1) != 0)
			};
			array[3] = new ResolutionSettingPair
			{
				level = (PerformanceLevel)3,
				data = new ResolutionSettingData((byte)(1) != 0)
			};
			array[4] = new ResolutionSettingPair
			{
				level = (PerformanceLevel)2,
				data = new ResolutionSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[5] = new ResolutionSettingPair
			{
				level = (PerformanceLevel)(1),
				data = new ResolutionSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			array[6] = new ResolutionSettingPair
			{
				level = (PerformanceLevel)(0),
				data = new ResolutionSettingData((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
			_settingPairs = array;
			base..ctor();
		}
	}
}
