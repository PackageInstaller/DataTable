namespace VGame.ModelView.Biz.Lipsync
{
	public static class LipsyncAssetPath
	{
		public const string Root = "LipsyncPrebake";

		public const string TestCase1_In = "vo_narrative_1000010301_CH_XINGTONG";

		public const string TestCase1_Out = "LipsyncPrebake/narrative/100/vo_narrative_1000010301_CH_XINGTONG.asset";

		public const string TestCase2_In = "vo_narrative_common_110035_CH_HARUKA";

		public const string TestCase2_Out = "LipsyncPrebake/common/110/vo_narrative_common_110035_CH_HARUKA.asset";

		public const string TestCase3_In = "vo_system_502110302_CH_QIHAI";

		public const string TestCase3_Out = "LipsyncPrebake/system/502/vo_system_502110302_CH_QIHAI.asset";

		public const string TestCase4_In = "vo_system_lulu_day1_show1";

		public const string TestCase4_Out = "LipsyncPrebake/system/vo_system_lulu_day1_show1.asset";

		public const string TestCase5_In = "vo_battlecommentary_200002_CH_JIESHUO";

		public const string TestCase5_Out = "LipsyncPrebake/battlecommentary/200/vo_battlecommentary_200002_CH_JIESHUO.asset";

		public const string TestCase6_In = "vo_A_pv2_CS_1004";

		public const string TestCase6_Out = "LipsyncPrebake/other/vo_A_pv2_CS_1004.asset";

		public const string TestCase7_In = "vo_caidan_1";

		public const string TestCase7_Out = "LipsyncPrebake/other/vo_caidan_1.asset";

		public static string GetAddress(string wwiseId)
		{
			int num = 1;
			LipsyncCategory lipsyncCategory = default;
			string text = default;
			string text3 = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					lipsyncCategory = LipsyncAssetPath.Classify((string)(wwiseId));
					if (lipsyncCategory == LipsyncCategory.Unknown)
					{
						return null;
					}
					num = 0;
					break;
				case 0:
					text = LipsyncAssetPath.GetCategoryFolder((LipsyncCategory)((int)lipsyncCategory));
					text3 = LipsyncAssetPath.ExtractSubfolder((string)(wwiseId), (LipsyncCategory)((int)lipsyncCategory));
					text2 = ZString.Concat((string)(wwiseId), (string)(".asset"));
					num = (string.IsNullOrEmpty(text3) ? 3 : 4);
					break;
				default:
					if (string.IsNullOrEmpty(wwiseId))
					{
						return null;
					}
					num = 2;
					break;
				case 4:
					return ZString.Format((string)("{0}/{1}/{2}/{3}"), (string)("LipsyncPrebake"), (string)(text), (string)(text3), (string)(text2));
				case 3:
					return ZString.Format((string)("{0}/{1}/{2}"), (string)("LipsyncPrebake"), (string)(text), (string)(text2));
				}
			}
		}

		public static LipsyncCategory Classify(string wwiseId)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (wwiseId.StartsWith("vo_system_", (StringComparison)(4)))
					{
						return (LipsyncCategory)3;
					}
					return (LipsyncCategory)5;
				case 0:
					return (LipsyncCategory)(4);
				case 3:
					return (LipsyncCategory)ExprUtility.Multiply((-1691519837), (0));
				default:
					num = ((!string.IsNullOrEmpty(wwiseId)) ? 7 : 3);
					break;
				case 6:
					if (wwiseId.StartsWith("vo_narrative_common_", (StringComparison)(4)))
					{
						return (LipsyncCategory)2;
					}
					num = 5;
					break;
				case 4:
					return (LipsyncCategory)(1);
				case 7:
					num = ((!wwiseId.StartsWith("vo_battlecommentary_", (StringComparison)ExprUtility.Add((2018297415), (-2018297411)))) ? 6 : 0);
					break;
				case 5:
					num = (wwiseId.StartsWith("vo_narrative_", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) ? 4 : 1);
					break;
				}
			}
		}

		public static string GetCategoryFolder(LipsyncCategory cat)
		{
			return 0 switch
			{
				_ => (cat - (1)) switch
				{
					LipsyncCategory.Unknown => "narrative", 
					LipsyncCategory.Common => "system", 
					LipsyncCategory.System => "battlecommentary", 
					LipsyncCategory.BattleCommentary => "other", 
					LipsyncCategory.Narrative => "common", 
					_ => null, 
				}, 
			};
		}

		public static string ExtractSubfolder(string wwiseId, LipsyncCategory cat)
		{
			int num = 7;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return text.Substring(0, 3);
				case 1:
					if (((IEnumerable<char>)(text)).All((Func<char, bool>)(new Func<char, bool>(char.IsDigit))))
					{
						num = 5;
						continue;
					}
					break;
				case 6:
					if (!LipsyncAssetPath.HasNumericId((string)(wwiseId)))
					{
						return null;
					}
					goto IL_009f;
				case 2:
					if (cat == (LipsyncCategory)3)
					{
						num = 6;
						continue;
					}
					goto IL_009f;
				case 4:
					text = LipsyncAssetPath.ExtractIdSegment((string)(wwiseId), (LipsyncCategory)((int)cat));
					if (text != null)
					{
						num = 0;
						continue;
					}
					break;
				case 3:
					if (cat != (LipsyncCategory)5 && cat != LipsyncCategory.Unknown)
					{
						num = 2;
						continue;
					}
					return null;
				case 0:
					if (text.Length >= 3)
					{
						num = 1;
						continue;
					}
					break;
				default:
					{
						if (!string.IsNullOrEmpty(wwiseId))
						{
							num = 3;
							continue;
						}
						return null;
					}
					IL_009f:
					num = 4;
					continue;
				}
				break;
			}
			return null;
		}

		public static string ExtractIdSegment(string wwiseId, LipsyncCategory cat)
		{
			int num = 0;
			string text2 = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (!wwiseId.StartsWith(text2, (StringComparison)(4)))
					{
						return null;
					}
					num = 3;
					break;
				case 5:
					text2 = "vo_battlecommentary_";
					goto IL_004e;
				default:
					if (!string.IsNullOrEmpty(wwiseId))
					{
						num = 1;
						break;
					}
					return null;
				case 3:
					text = wwiseId.Substring(text2.Length);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b9;
				case 10:
					text2 = "vo_system_";
					goto IL_004e;
				case 8:
					if (char.IsDigit(text[num2]))
					{
						num = 11;
						break;
					}
					goto IL_0056;
				case 2:
					if (num2 < text.Length)
					{
						num = 8;
						break;
					}
					goto IL_0056;
				case 7:
					text2 = "vo_narrative_common_";
					goto IL_004e;
				case 1:
					switch (ExprUtility.Subtract(((int)cat), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
					case 0:
						num = 6;
						break;
					case 1:
						num = 7;
						break;
					case 3:
						num = 5;
						break;
					case 2:
						num = 10;
						break;
					default:
						return null;
					}
					break;
				case 6:
					text2 = "vo_narrative_";
					goto IL_004e;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b9;
				case 4:
					{
						return text.Substring(0, num2);
					}
					IL_0056:
					if (num2 != 0)
					{
						num = 4;
						break;
					}
					return null;
					IL_004e:
					num = 9;
					break;
					IL_00b9:
					num = 2;
					break;
				}
			}
		}

		public static bool HasNumericId(string wwiseId)
		{
			LipsyncCategory lipsyncCategory = LipsyncAssetPath.Classify((string)(wwiseId));
			return LipsyncAssetPath.ExtractIdSegment((string)(wwiseId), (LipsyncCategory)((int)lipsyncCategory)) != null;
		}

		public static bool HasBakedAsset(string wwiseId)
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return LipsyncAssetPath.HasAddress((string)(text));
				case 0:
					return (byte)(0) != 0;
				}
				text = LipsyncAssetPath.GetAddress((string)(wwiseId));
				num = (string.IsNullOrEmpty(text) ? 0 : 2);
			}
		}

		public unsafe static bool HasAddress(string address)
		{
			int num = 2;
			IList<IResourceLocation> list = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrEmpty(address)) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
				{
					using (IEnumerator<IResourceLocator> enumerator = Addressables.ResourceLocators.GetEnumerator())
					{
						while (true)
						{
							IL_0074:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0060;
									}
									num = 0;
									continue;
								case 1:
									return (byte)(1) != 0;
								}
								if (((IResourceLocator)(enumerator.Current)).Locate((address), (System.Type)(typeof(object)), out *(IList<IResourceLocation>*)((UIntPtr)(&list))))
								{
									num = 1;
									continue;
								}
								goto IL_0074;
								continue;
								end_IL_0060:
								break;
							}
							break;
						}
					}
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		public static bool RunUnitTests(out string failureMessage)
		{
			int num = 5;
			int num2 = default;
			(string, string)[] array2 = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					object[] array3 = new object[4];
					array3[0] = num2 + ExprUtility.Xor((-2097817526), (-2097817525));
					array3[1] = array2[num2].Item1;
					array3[2] = array2[num2].Item2;
					array3[3] = text;
					failureMessage = string.Format("[LipsyncAssetPath] Case {0} FAILED: in='{1}'\n  expected='{2}'\n  actual  ='{3}'", array3);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				case 0:
					text = LipsyncAssetPath.GetAddress((string)(array2[num2].Item1));
					num = ((!(text != array2[num2].Item2)) ? 4 : 2);
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0029;
				case 1:
					num = ((num2 >= array2.Length) ? 3 : 0);
					break;
				default:
				{
					(string, string)[] array = new (string, string)[7];
					array[0] = ("vo_narrative_1000010301_CH_XINGTONG", "LipsyncPrebake/narrative/100/vo_narrative_1000010301_CH_XINGTONG.asset");
					array[1] = ("vo_narrative_common_110035_CH_HARUKA", "LipsyncPrebake/common/110/vo_narrative_common_110035_CH_HARUKA.asset");
					array[2] = ("vo_system_502110302_CH_QIHAI", "LipsyncPrebake/system/502/vo_system_502110302_CH_QIHAI.asset");
					array[3] = ("vo_system_lulu_day1_show1", "LipsyncPrebake/system/vo_system_lulu_day1_show1.asset");
					array[4] = ("vo_battlecommentary_200002_CH_JIESHUO", "LipsyncPrebake/battlecommentary/200/vo_battlecommentary_200002_CH_JIESHUO.asset");
					array[5] = ("vo_A_pv2_CS_1004", "LipsyncPrebake/other/vo_A_pv2_CS_1004.asset");
					array[6] = ("vo_caidan_1", "LipsyncPrebake/other/vo_caidan_1.asset");
					array2 = array;
					num2 = 0;
					goto IL_0029;
				}
				case 3:
					{
						failureMessage = null;
						return (byte)(1) != 0;
					}
					IL_0029:
					num = 1;
					break;
				}
			}
		}

		public unsafe static void RunUnitTestsAndLog()
		{
			int num = 1;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (LipsyncAssetPath.RunUnitTests(out *(string*)((UIntPtr)(&text))) ? 0 : 2);
					break;
				case 0:
					UnityEngine.Debug.Log(("[LipsyncAssetPath] All 7 unit-test cases passed."));
					return;
				case 2:
					UnityEngine.Debug.LogError((text));
					return;
				}
			}
		}
	}
}
