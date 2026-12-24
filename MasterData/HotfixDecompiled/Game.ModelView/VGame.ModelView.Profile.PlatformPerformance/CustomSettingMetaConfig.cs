namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	[CreateAssetMenu(fileName = "CustomSettingMetaConfig", menuName = "VGame/画质细项元数据", order = 1)]
	public class CustomSettingMetaConfig : ScriptableObject
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<PerformanceLevel> <>9__7_0;

			internal int <GetOrderedLevels>b__7_0(PerformanceLevel a, PerformanceLevel b)
			{
				int num = (int)a;
				return num.CompareTo((int)b);
			}
		}

		public static string defaultProfilePath = "Assets/Bundles/Profile/CustomSettingMetaConfig.asset";

		public static string ResoucePath = "Profile/CustomSettingMetaConfig.asset";

		public List<CustomSettingSharedMeta> SharedMetas = new List<CustomSettingSharedMeta>();

		public List<CustomSettingPlatformMeta> PlatformMetas = new List<CustomSettingPlatformMeta>();

		public List<CustomSettingPlatformMeta> TabletPlatformMetas = new List<CustomSettingPlatformMeta>();

		public List<GradeMeta> GradeMetas = new List<GradeMeta>();

		private static PerformanceLevel[] s_orderedLevels;

		public static readonly EGMGrade[] BusinessGrades;

		private static PerformanceLevel[] GetOrderedLevels()
		{
			if (s_orderedLevels != null)
			{
				return s_orderedLevels;
			}
			int num = 0;
			Comparison<PerformanceLevel> comparison = default;
			PerformanceLevel[] array3 = default;
			PerformanceLevel[] array2 = default;
			while (true)
			{
				PerformanceLevel[] array4;
				PerformanceLevel[] array5;
				Comparison<PerformanceLevel> comparison2;
				switch (num)
				{
				default:
					array4 = (PerformanceLevel[])Enum.GetValues(typeof(PerformanceLevel));
					array5 = array4;
					comparison2 = <>c.<>9__7_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						array3 = array5;
						array2 = array4;
						num = 2;
						break;
					}
					goto IL_0079;
				case 2:
					array4 = array2;
					array5 = array3;
					comparison2 = (<>c.<>9__7_0 = (PerformanceLevel a, PerformanceLevel b) =>
					{
						int num2 = (int)a;
						return num2.CompareTo((int)b);
					});
					goto IL_0079;
				case 1:
					{
						PerformanceLevel[] array = array2;
						Array.Sort(array3, comparison);
						s_orderedLevels = array;
						return s_orderedLevels;
					}
					IL_0079:
					comparison = comparison2;
					array3 = array5;
					array2 = array4;
					num = 1;
					break;
				}
			}
		}

		private void OnValidate()
		{
			((CustomSettingMetaConfig)(this)).RebuildDerivedData();
		}

		public void RebuildDerivedData()
		{
			((CustomSettingMetaConfig)(this)).RebuildDerivedData((List<CustomSettingPlatformMeta>)(PlatformMetas));
			((CustomSettingMetaConfig)(this)).RebuildDerivedData((List<CustomSettingPlatformMeta>)(TabletPlatformMetas));
		}

		private unsafe void RebuildDerivedData(List<CustomSettingPlatformMeta> metas)
		{
			if (metas == null)
			{
				return;
			}
			int num = 12;
			CustomSettingPlatformMeta customSettingPlatformMeta3 = default;
			PerformanceLevel[] array = default;
			int num3 = default;
			string text2 = default;
			CustomSettingSharedMeta customSettingSharedMeta = default;
			CustomSettingPlatformMeta customSettingPlatformMeta5 = default;
			object cnName = default;
			int num4 = default;
			int num7 = default;
			int num6 = default;
			int num5 = default;
			int num2 = default;
			bool flag = default;
			CustomSettingPlatformMeta customSettingPlatformMeta2 = default;
			object obj = default;
			while (true)
			{
				string text3;
				CustomSettingPlatformMeta customSettingPlatformMeta;
				string text;
				CustomSettingPlatformMeta customSettingPlatformMeta4;
				switch (num)
				{
				case 28:
					if (!((CustomSettingPlatformMeta)(customSettingPlatformMeta3)).IsExcluded((PerformanceLevel)((int)array[num3])))
					{
						num = 26;
						continue;
					}
					goto IL_02c4;
				case 13:
					text3 = string.Empty;
					break;
				case 19:
					text2 = CustomSettingMetaConfig.GetDefaultLevelDesc((PerformanceLevel)((int)array[num3]));
					customSettingSharedMeta.levelDescriptions.Add(new LevelDescPair(array[num3], text2));
					goto IL_0488;
				case 7:
					text2 = CustomSettingMetaConfig.GetDefaultLevelDesc((PerformanceLevel)((int)array[num3]));
					goto IL_0488;
				case 18:
					if (customSettingSharedMeta.levelDescriptions != null)
					{
						num = 10;
						continue;
					}
					goto IL_03fe;
				case 0:
					customSettingPlatformMeta5.cnName = (string)cnName;
					num4 = (int)customSettingPlatformMeta3.minLevel;
					num7 = (int)customSettingPlatformMeta3.maxLevel;
					if (num4 > num7)
					{
						num = 11;
						continue;
					}
					goto IL_00f9;
				case 17:
					num = ((customSettingSharedMeta.levelDescriptions[num6].level == array[num3]) ? 31 : 16);
					continue;
				case 26:
					customSettingPlatformMeta3.options.Add(new PerformanceLevelOption(array[num3], text2));
					goto IL_02c4;
				case 9:
					customSettingPlatformMeta3 = metas[num5];
					if (customSettingPlatformMeta3 != null)
					{
						num = 23;
						continue;
					}
					goto IL_0105;
				case 3:
					text2 = CustomSettingMetaConfig.GetDefaultLevelDesc((PerformanceLevel)((int)array[num3]));
					customSettingSharedMeta.levelDescriptions[num6] = new LevelDescPair(array[num3], text2);
					goto IL_04a0;
				case 24:
					if (num5 < metas.Count)
					{
						num = 9;
						continue;
					}
					return;
				case 30:
					customSettingPlatformMeta3.options.Clear();
					goto IL_0494;
				case 21:
					if (num3 < array.Length)
					{
						num = 5;
						continue;
					}
					goto IL_0105;
				case 32:
					if (num2 <= num7)
					{
						num = 1;
						continue;
					}
					goto IL_02c4;
				case 6:
					flag = (byte)(1) != 0;
					goto IL_036e;
				case 29:
					num3 = 0;
					goto IL_037a;
				case 20:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_04d0;
				case 4:
					customSettingPlatformMeta = customSettingPlatformMeta2;
					text = PerformanceTypeUtil.GetDescription((PerformanceType)((int)customSettingPlatformMeta3.type));
					goto IL_0510;
				case 8:
					num = ((customSettingPlatformMeta3.options == null) ? 25 : 30);
					continue;
				case 11:
				{
					int num8 = num4;
					num4 = num7;
					num7 = num8;
					goto IL_00f9;
				}
				case 23:
					customSettingSharedMeta = null;
					((CustomSettingMetaConfig)(this)).TryGetSharedMeta((PerformanceType)((int)customSettingPlatformMeta3.type), out *(CustomSettingSharedMeta*)((UIntPtr)(&customSettingSharedMeta)));
					customSettingPlatformMeta4 = customSettingPlatformMeta3;
					if (customSettingSharedMeta != null)
					{
						customSettingPlatformMeta2 = customSettingPlatformMeta4;
						num = 15;
						continue;
					}
					goto IL_04f4;
				case 14:
					num3 += 1;
					goto IL_037a;
				case 10:
					num6 = 0;
					goto IL_047c;
				case 27:
					text2 = (string)obj;
					if (string.IsNullOrEmpty(text2))
					{
						num = 3;
						continue;
					}
					goto IL_04a0;
				case 1:
					text2 = string.Empty;
					flag = (byte)(0) != 0;
					if (customSettingSharedMeta != null)
					{
						num = 18;
						continue;
					}
					goto IL_03fe;
				case 16:
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_047c;
				case 2:
					if (num6 >= customSettingSharedMeta.levelDescriptions.Count)
					{
						goto IL_036e;
					}
					num = 17;
					continue;
				case 31:
					text3 = customSettingSharedMeta.levelDescriptions[num6].desc;
					if (text3 == null)
					{
						obj = text3;
						num = 13;
						continue;
					}
					break;
				default:
					array = CustomSettingMetaConfig.GetOrderedLevels();
					num5 = 0;
					goto IL_04d0;
				case 15:
					customSettingPlatformMeta4 = customSettingPlatformMeta2;
					if (string.IsNullOrEmpty(customSettingSharedMeta.cnName))
					{
						goto IL_04f4;
					}
					customSettingPlatformMeta2 = customSettingPlatformMeta4;
					num = 22;
					continue;
				case 5:
					num2 = (int)array[num3];
					if (num2 >= num4)
					{
						num = 32;
						continue;
					}
					goto IL_02c4;
				case 25:
					customSettingPlatformMeta3.options = new List<PerformanceLevelOption>(array.Length);
					goto IL_0494;
				case 22:
					{
						customSettingPlatformMeta = customSettingPlatformMeta2;
						text = customSettingSharedMeta.cnName;
						goto IL_0510;
					}
					IL_0105:
					num = 20;
					continue;
					IL_0488:
					num = 28;
					continue;
					IL_047c:
					num = 2;
					continue;
					IL_04f4:
					customSettingPlatformMeta2 = customSettingPlatformMeta4;
					num = 4;
					continue;
					IL_00f9:
					num = 8;
					continue;
					IL_0510:
					cnName = text;
					customSettingPlatformMeta5 = customSettingPlatformMeta;
					num = 0;
					continue;
					IL_04d0:
					num = 24;
					continue;
					IL_037a:
					num = 21;
					continue;
					IL_036e:
					if (!flag)
					{
						num = 19;
						continue;
					}
					goto IL_0488;
					IL_02c4:
					num = 14;
					continue;
					IL_03fe:
					num = 7;
					continue;
					IL_0494:
					num = 29;
					continue;
					IL_04a0:
					num = 6;
					continue;
				}
				obj = text3;
				num = 27;
			}
		}

		public unsafe bool TryGetMeta(PerformanceType type, ETCPlatform platform, out CustomSettingPlatformMeta meta)
		{
			return CustomSettingMetaConfig.TryFindMeta((List<CustomSettingPlatformMeta>)(PlatformMetas), (PerformanceType)((int)type), (ETCPlatform)((int)platform), out meta);
		}

		public unsafe bool TryGetMeta(PerformanceType type, ETCPlatform platform, bool tablet, out CustomSettingPlatformMeta meta)
		{
			int num;
			if (tablet)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003d;
			IL_003d:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 0:
					return ((CustomSettingMetaConfig)(this)).TryGetMeta((PerformanceType)((int)type), (ETCPlatform)((int)platform), out meta);
				}
				if (!((CustomSettingMetaConfig)(this)).TryGetTabletMeta((PerformanceType)((int)type), (ETCPlatform)((int)platform), out meta))
				{
					break;
				}
				num = 1;
			}
			goto IL_003d;
		}

		public unsafe bool TryGetTabletMeta(PerformanceType type, ETCPlatform platform, out CustomSettingPlatformMeta meta)
		{
			return CustomSettingMetaConfig.TryFindMeta((List<CustomSettingPlatformMeta>)(TabletPlatformMetas), (PerformanceType)((int)type), (ETCPlatform)((int)platform), out meta);
		}

		private static bool TryFindMeta(List<CustomSettingPlatformMeta> metas, PerformanceType type, ETCPlatform platform, out CustomSettingPlatformMeta meta)
		{
			int num;
			if (metas != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_007c;
			IL_007c:
			num = 7;
			goto IL_0008;
			IL_0008:
			CustomSettingPlatformMeta customSettingPlatformMeta = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					customSettingPlatformMeta = metas[num2];
					if (customSettingPlatformMeta != null)
					{
						num = 1;
						continue;
					}
					goto IL_005d;
				case 1:
					if (customSettingPlatformMeta.type == type)
					{
						num = 3;
						continue;
					}
					goto IL_005d;
				case 6:
					meta = customSettingPlatformMeta;
					return (byte)(1) != 0;
				default:
					num2 = 0;
					goto IL_0030;
				case 5:
					break;
				case 3:
					if (customSettingPlatformMeta.platform == platform)
					{
						num = 6;
						continue;
					}
					goto IL_005d;
				case 2:
					num2 += 1;
					goto IL_0030;
				case 7:
					{
						meta = null;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0030:
					num = 5;
					continue;
					IL_005d:
					num = 2;
					continue;
				}
				if (num2 < metas.Count)
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_007c;
		}

		public PerformanceLevel ResolveSelectableLevel(PerformanceType type, ETCPlatform platform, PerformanceLevel level)
		{
			return ((CustomSettingMetaConfig)(this)).ResolveSelectableLevel((PerformanceType)((int)type), (ETCPlatform)((int)platform), (((byte)(0))) != 0, (PerformanceLevel)((int)level));
		}

		public unsafe PerformanceLevel ResolveSelectableLevel(PerformanceType type, ETCPlatform platform, bool tablet, PerformanceLevel level)
		{
			int num = 9;
			CustomSettingPlatformMeta customSettingPlatformMeta = default;
			int level2 = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (customSettingPlatformMeta.options != null)
					{
						num = 8;
						break;
					}
					goto IL_0108;
				case 10:
					if (level2 < num5)
					{
						num = 12;
						break;
					}
					goto IL_0158;
				case 3:
					if (level2 > num4)
					{
						num = 10;
						break;
					}
					goto IL_0158;
				case 11:
					if (num5 == ExprUtility.Multiply((1818923289), (1456587991)))
					{
						return (PerformanceLevel)num2;
					}
					return (PerformanceLevel)num5;
				case 1:
					level2 = (int)customSettingPlatformMeta.options[num3].level;
					if (level2 == num4)
					{
						return level;
					}
					num = 3;
					break;
				default:
					if (((CustomSettingMetaConfig)(this)).TryGetMeta((PerformanceType)((int)type), (ETCPlatform)((int)platform), ((tablet ? ((byte)1) : ((byte)0))) != 0, out *(CustomSettingPlatformMeta*)((UIntPtr)(&customSettingPlatformMeta))) && customSettingPlatformMeta != null)
					{
						num = 2;
						break;
					}
					goto IL_0108;
				case 7:
					if (level2 < num4)
					{
						num = 4;
						break;
					}
					goto IL_0173;
				case 0:
					num = ((num3 >= customSettingPlatformMeta.options.Count) ? 11 : 1);
					break;
				case 5:
					num4 = (int)level;
					num5 = 2147483647;
					num2 = -2147483648;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0140;
				case 8:
					if (customSettingPlatformMeta.options.Count == 0)
					{
						goto IL_0108;
					}
					num = 5;
					break;
				case 12:
					num5 = level2;
					goto IL_0173;
				case 6:
					num3 += 1;
					goto IL_0140;
				case 4:
					{
						if (level2 > num2)
						{
							num2 = level2;
						}
						goto IL_0173;
					}
					IL_0140:
					num = 0;
					break;
					IL_0108:
					return level;
					IL_0173:
					num = 6;
					break;
					IL_0158:
					num = 7;
					break;
				}
			}
		}

		public bool TryGetSharedMeta(PerformanceType type, out CustomSettingSharedMeta shared)
		{
			CustomSettingSharedMeta customSettingSharedMeta = default;
			int num2 = default;
						goto __obf_state_1161_default;
			__obf_state_1161_0:
				customSettingSharedMeta = SharedMetas[num2];
				if (customSettingSharedMeta != null)
				{
					goto __obf_state_1161_4;
				}
				goto IL_0074;
			__obf_state_1161_2:
				num2 = 0;
				goto IL_00af;
			__obf_state_1161_7:
				if (num2 < SharedMetas.Count)
				{
					goto __obf_state_1161_0;
				}
				goto IL_0031;
			__obf_state_1161_5:
				shared = customSettingSharedMeta;
				return (byte)(1) != 0;
			__obf_state_1161_3:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00af;
			__obf_state_1161_default:
				if (SharedMetas != null)
				{
					goto __obf_state_1161_2;
				}
				goto IL_0031;
			__obf_state_1161_4:
				if (customSettingSharedMeta.type == type)
				{
					goto __obf_state_1161_5;
				}
				goto IL_0074;
			__obf_state_1161_1:
				{
					shared = null;
					return (byte)(0) != 0;
				}
			IL_00af:
				goto __obf_state_1161_7;
			IL_0031:
				goto __obf_state_1161_1;
			IL_0074:
				goto __obf_state_1161_3;


		}

		public unsafe GradeChoice GetGradeChoice(EGMGrade grade)
		{
			int num = 2;
			GradeChoice result = default;
			GradeMeta gradeMeta = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					result.metaResolved = (byte)(1) != 0;
					if (!string.IsNullOrEmpty(gradeMeta.cnName))
					{
						num = 0;
						continue;
					}
					break;
				default:
					result = GradeChoice.Empty((EGMGrade)((int)grade));
					if (((CustomSettingMetaConfig)(this)).TryGetGradeMeta((EGMGrade)((int)grade), out *(GradeMeta*)((UIntPtr)(&gradeMeta))) && gradeMeta != null)
					{
						num = 1;
						continue;
					}
					return result;
				case 0:
					result.cnName = gradeMeta.cnName;
					break;
				}
				break;
			}
			return result;
		}

		public static List<GradeChoice> GetAllGradeChoices(CustomSettingMetaConfig cfg)
		{
			int num = 1;
			List<GradeChoice> list4 = default;
			int num2 = default;
			List<GradeChoice> list = default;
			List<GradeChoice> list2 = default;
			GradeChoice item = default;
			while (true)
			{
				List<GradeChoice> list3;
				GradeChoice gradeChoice;
				switch (num)
				{
				case 5:
					list3 = list4;
					gradeChoice = ((CustomSettingMetaConfig)(cfg)).GetGradeChoice((EGMGrade)((int)BusinessGrades[num2]));
					goto IL_00ee;
				case 3:
					list3 = list4;
					gradeChoice = GradeChoice.Empty((EGMGrade)((int)BusinessGrades[num2]));
					goto IL_00ee;
				case 2:
				{
					List<GradeChoice> list5 = list;
					if (!(UnityEngine.Object)(cfg) != (UnityEngine.Object)(null))
					{
						list4 = list5;
						num = 3;
					}
					else
					{
						list4 = list5;
						num = 5;
					}
					break;
				}
				case 4:
					list2.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_009b;
				case 0:
					if (num2 < BusinessGrades.Length)
					{
						num = 2;
						break;
					}
					return list;
				default:
					{
						list = new List<GradeChoice>(BusinessGrades.Length);
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_009b;
					}
					IL_00ee:
					item = gradeChoice;
					list2 = list3;
					num = 4;
					break;
					IL_009b:
					num = 0;
					break;
				}
			}
		}

		public unsafe static List<GradeChoice> GetSelectableGradeChoices(CustomSettingMetaConfig cfg, ETCPlatform platform, EGMGrade current)
		{
			int num = 3;
			int num2 = default;
			EGMGrade eGMGrade = default;
			List<GradeChoice> list4 = default;
			List<GradeChoice> list2 = default;
			List<GradeChoice> list5 = default;
			GradeChoice item = default;
			GradeMeta gradeMeta = default;
			while (true)
			{
				List<GradeChoice> list;
				GradeChoice gradeChoice;
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_0110;
				case 9:
					eGMGrade = BusinessGrades[num2];
					if (eGMGrade != current)
					{
						num = 8;
						break;
					}
					goto IL_00b0;
				case 6:
				{
					List<GradeChoice> list3 = list4;
					if (!(UnityEngine.Object)(cfg) != (UnityEngine.Object)(null))
					{
						list2 = list3;
						num = 10;
					}
					else
					{
						list2 = list3;
						num = 1;
					}
					break;
				}
				case 2:
					if (num2 < BusinessGrades.Length)
					{
						num = 9;
						break;
					}
					return list4;
				case 7:
					list5.Add(item);
					goto IL_00d9;
				case 10:
					list = list2;
					gradeChoice = GradeChoice.Empty((EGMGrade)((int)eGMGrade));
					goto IL_0187;
				case 8:
					if ((UnityEngine.Object)(cfg) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00b0;
				default:
					list4 = new List<GradeChoice>(BusinessGrades.Length);
					num2 = 0;
					goto IL_0110;
				case 0:
					if (((CustomSettingMetaConfig)(cfg)).TryGetGradeMeta((EGMGrade)((int)eGMGrade), out *(GradeMeta*)((UIntPtr)(&gradeMeta))) && gradeMeta != null)
					{
						num = 5;
						break;
					}
					goto IL_00b0;
				case 1:
					list = list2;
					gradeChoice = ((CustomSettingMetaConfig)(cfg)).GetGradeChoice((EGMGrade)((int)eGMGrade));
					goto IL_0187;
				case 5:
					{
						if (!((GradeMeta)(gradeMeta)).IsHiddenOn((ETCPlatform)((int)platform)))
						{
							goto IL_00b0;
						}
						goto IL_00d9;
					}
					IL_00b0:
					num = 6;
					break;
					IL_0187:
					item = gradeChoice;
					list5 = list;
					num = 7;
					break;
					IL_00d9:
					num = 4;
					break;
					IL_0110:
					num = 2;
					break;
				}
			}
		}

		public bool TryGetGradeMeta(EGMGrade grade, out GradeMeta meta)
		{
			GradeMeta gradeMeta = default;
			int num2 = default;
						goto __obf_state_1162_default;
			__obf_state_1162_6:
				meta = gradeMeta;
				return (byte)(1) != 0;
			__obf_state_1162_3:
				gradeMeta = GradeMetas[num2];
				if (gradeMeta != null)
				{
					goto __obf_state_1162_4;
				}
				goto IL_00d6;
			__obf_state_1162_4:
				if (gradeMeta.grade == grade)
				{
					goto __obf_state_1162_6;
				}
				goto IL_00d6;
			__obf_state_1162_default:
				if (GradeMetas != null)
				{
					goto __obf_state_1162_2;
				}
				goto IL_0036;
			__obf_state_1162_5:
				num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
				goto IL_003e;
			__obf_state_1162_2:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_003e;
			__obf_state_1162_1:
				if (num2 >= GradeMetas.Count)
				{
					goto IL_0036;
				}
				goto __obf_state_1162_3;
			__obf_state_1162_7:
				{
					meta = null;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			IL_003e:
				goto __obf_state_1162_1;
			IL_0036:
				goto __obf_state_1162_7;
			IL_00d6:
				goto __obf_state_1162_5;


		}

		public static GradeMeta CreateGradeDefault(EGMGrade grade)
		{
			return new GradeMeta
			{
				grade = grade,
				cnName = CustomSettingMetaConfig.GetDefaultGradeCnName((EGMGrade)((int)grade)),
				textId = new TextIdInfo(string.Empty)
			};
		}

		public static string GetDefaultGradeCnName(EGMGrade grade)
		{
			return 0 switch
			{
				_ => ExprUtility.Subtract(((int)grade), (1)) switch
				{
					2 => "中", 
					1 => "低", 
					0 => "极低", 
					3 => "高", 
					4 => "超高", 
					5 => "自定义", 
					_ => string.Empty, 
				}, 
			};
		}

		public unsafe bool TryGetLevelDesc(PerformanceType type, PerformanceLevel level, out string desc)
		{
			int num = 4;
			ref string reference2 = default;
			CustomSettingSharedMeta customSettingSharedMeta = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				ref string reference;
				string text;
				switch (num)
				{
				case 8:
					reference = ref reference2;
					text = string.Empty;
					goto IL_0134;
				case 9:
					if (customSettingSharedMeta.levelDescriptions != null)
					{
						num = 3;
						break;
					}
					goto IL_004e;
				default:
					if (((CustomSettingMetaConfig)(this)).TryGetSharedMeta((PerformanceType)((int)type), out *(CustomSettingSharedMeta*)((UIntPtr)(&customSettingSharedMeta))))
					{
						num = 9;
						break;
					}
					goto IL_004e;
				case 3:
					num2 = 0;
					goto IL_0056;
				case 2:
					if (num2 >= customSettingSharedMeta.levelDescriptions.Count)
					{
						goto IL_004e;
					}
					num = 0;
					break;
				case 0:
					num = ((customSettingSharedMeta.levelDescriptions[num2].level != level) ? 6 : 7);
					break;
				case 1:
					reference2 = (string)obj;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					reference = ref desc;
					text = customSettingSharedMeta.levelDescriptions[num2].desc;
					if (text == null)
					{
						obj = text;
						reference2 = ref reference;
						num = 8;
						break;
					}
					goto IL_0134;
				case 6:
					num2 += 1;
					goto IL_0056;
				case 5:
					{
						desc = string.Empty;
						return (byte)(0) != 0;
					}
					IL_0134:
					obj = text;
					reference2 = ref reference;
					num = 1;
					break;
					IL_004e:
					num = 5;
					break;
					IL_0056:
					num = 2;
					break;
				}
			}
		}

		public static CustomSettingPlatformMeta CreatePlatformDefault(PerformanceType type, ETCPlatform platform)
		{
			return new CustomSettingPlatformMeta
			{
				type = type,
				platform = platform,
				minLevel = (PerformanceLevel)ExprUtility.Multiply((-1691519837), (0)),
				maxLevel = (PerformanceLevel)ExprUtility.Add((2018297415), (-2018297411)),
				textId = new TextIdInfo(string.Empty)
			};
		}

		public static CustomSettingSharedMeta CreateSharedDefault(PerformanceType type)
		{
			switch (0)
			{
			default:
			{
				CustomSettingSharedMeta customSettingSharedMeta = new CustomSettingSharedMeta
				{
					type = type,
					cnName = PerformanceTypeUtil.GetDescription((PerformanceType)((int)type)),
					levelDescriptions = new List<LevelDescPair>()
				};
				IEnumerator enumerator = Enum.GetValues(typeof(PerformanceLevel)).GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return customSettingSharedMeta;
							}
							break;
						}
						PerformanceLevel performanceLevel = (PerformanceLevel)enumerator.Current;
						customSettingSharedMeta.levelDescriptions.Add(new LevelDescPair(performanceLevel, CustomSettingMetaConfig.GetDefaultLevelDesc((PerformanceLevel)((int)performanceLevel))));
					}
				}
				finally
				{
					switch (0)
					{
					default:
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		public static string GetDefaultLevelDesc(PerformanceLevel level)
		{
			return level switch
			{
				PerformanceLevel.VeryLow => "极低", 
				PerformanceLevel.Low => "低", 
				PerformanceLevel.Middle => "中", 
				PerformanceLevel.High => "高", 
				PerformanceLevel.VeryHigh => "超高", 
				_ => string.Empty, 
			};
		}

		public unsafe string GetSharedLevelDesc(PerformanceType type, PerformanceLevel level)
		{
			switch (0)
			{
			default:
			{
				string result = default;
				if (!((CustomSettingMetaConfig)(this)).TryGetLevelDesc((PerformanceType)((int)type), (PerformanceLevel)((int)level), out *(string*)((UIntPtr)(&result))))
				{
					return string.Empty;
				}
				return result;
			}
			}
		}

		public void SetSharedLevelDesc(PerformanceType type, PerformanceLevel level, string desc)
		{
			int num = 18;
			CustomSettingSharedMeta customSettingSharedMeta = default;
			int num3 = default;
			int num7 = default;
			object d2 = default;
			int num5 = default;
			int num4 = default;
			List<LevelDescPair> list2 = default;
			object d = default;
			int num2 = default;
			List<LevelDescPair> list = default;
			while (true)
			{
				List<LevelDescPair> list4;
				int num8;
				int num9;
				string text2;
				List<LevelDescPair> list3;
				int num6;
				string text;
				switch (num)
				{
				case 14:
					num = ((customSettingSharedMeta.levelDescriptions[num3].level != level) ? 2 : 19);
					break;
				default:
					if (SharedMetas == null)
					{
						num = 16;
						break;
					}
					goto IL_0276;
				case 16:
					SharedMetas = new List<CustomSettingSharedMeta>();
					goto IL_0276;
				case 5:
					customSettingSharedMeta = null;
					num7 = 0;
					goto IL_01fe;
				case 2:
					num3 += 1;
					goto IL_01b7;
				case 13:
					num3 = 0;
					goto IL_01b7;
				case 8:
					customSettingSharedMeta = SharedMetas[num7];
					goto IL_00ea;
				case 19:
					list4 = customSettingSharedMeta.levelDescriptions;
					num8 = num3;
					num9 = (int)level;
					text2 = desc;
					if (text2 == null)
					{
						d2 = text2;
						num5 = num9;
						num4 = num8;
						list2 = list4;
						num = 6;
						break;
					}
					goto IL_02c0;
				case 20:
					if (SharedMetas[num7].type == type)
					{
						num = 8;
						break;
					}
					goto IL_0281;
				case 4:
					customSettingSharedMeta = CustomSettingMetaConfig.CreateSharedDefault((PerformanceType)((int)type));
					SharedMetas.Add(customSettingSharedMeta);
					goto IL_02a2;
				case 6:
					list4 = list2;
					num8 = num4;
					num9 = num5;
					text2 = string.Empty;
					goto IL_02c0;
				case 3:
					num7 = ExprUtility.Add((num7), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01fe;
				case 9:
					if (num7 >= SharedMetas.Count)
					{
						goto IL_00ea;
					}
					num = 0;
					break;
				case 17:
					list3 = customSettingSharedMeta.levelDescriptions;
					num6 = (int)level;
					text = desc;
					if (text == null)
					{
						d = text;
						num2 = num6;
						list = list3;
						num = 12;
						break;
					}
					goto IL_02e4;
				case 0:
					if (SharedMetas[num7] != null)
					{
						num = 20;
						break;
					}
					goto IL_0281;
				case 7:
					num = ((num3 < customSettingSharedMeta.levelDescriptions.Count) ? 14 : 17);
					break;
				case 11:
					customSettingSharedMeta.levelDescriptions = new List<LevelDescPair>();
					goto IL_008b;
				case 12:
					list3 = list;
					num6 = num2;
					text = string.Empty;
					goto IL_02e4;
				case 10:
					list2[num4] = new LevelDescPair((PerformanceLevel)num5, (string)d2);
					return;
				case 1:
					if (customSettingSharedMeta.levelDescriptions == null)
					{
						num = 11;
						break;
					}
					goto IL_008b;
				case 15:
					{
						list.Add(new LevelDescPair((PerformanceLevel)num2, (string)d));
						return;
					}
					IL_008b:
					num = 13;
					break;
					IL_01b7:
					num = 7;
					break;
					IL_01fe:
					num = 9;
					break;
					IL_02e4:
					d = text;
					num2 = num6;
					list = list3;
					num = 15;
					break;
					IL_0281:
					num = 3;
					break;
					IL_02c0:
					d2 = text2;
					num5 = num9;
					num4 = num8;
					list2 = list4;
					num = 10;
					break;
					IL_00ea:
					if (customSettingSharedMeta == null)
					{
						num = 4;
						break;
					}
					goto IL_02a2;
					IL_0276:
					num = 5;
					break;
					IL_02a2:
					num = 1;
					break;
				}
			}
		}

		static CustomSettingMetaConfig()
		{
			EGMGrade[] array = new EGMGrade[6];
			EncryptionService<DefaultStaticEncryptionScope>.DecryptInitializeArray(array, __ldtoken(<PrivateImplementationDetails>.90D856B7ECAC90C26898AF8A46404297AA0EF65768F62FDF8C3F08294BCBEE49), 24, 190, -1280744815);
			BusinessGrades = array;
		}
	}
}
