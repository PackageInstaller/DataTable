namespace StoryFlowSequencer
{
	internal static class StoryFlowProjectAssetConfigAdapter
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CEditorBodyAssetsTable, bool> <>9__2_0;

			public static Func<CEditorBodyAssetsTable, StoryFlowBodyAnimationOption> <>9__2_1;

			public static Func<CEditorHandheldTable, bool> <>9__6_0;

			public static Func<CEditorHandheldTable, StoryFlowHandheldOption> <>9__6_1;

			public static Func<CEditorEyeAndBrowAssets, bool> <>9__9_0;

			public static Func<CEditorEyeAndBrowAssets, StoryFlowAnimationAssetOption> <>9__9_1;

			public static Func<CEditorMouthAssets, bool> <>9__11_0;

			public static Func<CEditorMouthAssets, StoryFlowAnimationAssetOption> <>9__11_1;

			public static Func<CEditorBreathAssetsTable, bool> <>9__14_0;

			public static Func<CEditorBreathAssetsTable, StoryFlowAnimationAssetOption> <>9__14_1;

			public static Func<cfg.story.StoryFlowPlacementPreset, bool> <>9__17_0;

			public static Func<cfg.story.StoryFlowPlacementPreset, StoryFlowAnimationAssetOption> <>9__17_1;

			public static Func<CEditorFaceExpression, bool> <>9__22_0;

			public static Func<CEditorFaceExpression, StoryFlowFaceDetailOption> <>9__22_1;

			internal bool <GetBodyAnimationOptions>b__2_0(CEditorBodyAssetsTable cfg)
			{
				return ((CEditorBodyAssetsTable)(cfg)).IsReady;
			}

			internal StoryFlowBodyAnimationOption <GetBodyAnimationOptions>b__2_1(CEditorBodyAssetsTable cfg)
			{
				return new StoryFlowBodyAnimationOption(((CEditorBodyAssetsTable)(cfg)).ID, ((CEditorBodyAssetsTable)(cfg)).PreviewName);
			}

			internal bool <GetHandheldOptions>b__6_0(CEditorHandheldTable cfg)
			{
				return (byte)(1) != 0;
			}

			internal StoryFlowHandheldOption <GetHandheldOptions>b__6_1(CEditorHandheldTable cfg)
			{
				return new StoryFlowHandheldOption(((CEditorHandheldTable)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorHandheldTable)(cfg)).ID), (string)(((CEditorHandheldTable)(cfg)).Detail)));
			}

			internal bool <GetFaceUpperAnimationOptions>b__9_0(CEditorEyeAndBrowAssets cfg)
			{
				return ((CEditorEyeAndBrowAssets)(cfg)).IsReady;
			}

			internal StoryFlowAnimationAssetOption <GetFaceUpperAnimationOptions>b__9_1(CEditorEyeAndBrowAssets cfg)
			{
				return new StoryFlowAnimationAssetOption(((CEditorEyeAndBrowAssets)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorEyeAndBrowAssets)(cfg)).ID), (string)(((CEditorEyeAndBrowAssets)(cfg)).Detail)));
			}

			internal bool <GetFaceMouthAnimationOptions>b__11_0(CEditorMouthAssets cfg)
			{
				return ((CEditorMouthAssets)(cfg)).IsReady;
			}

			internal StoryFlowAnimationAssetOption <GetFaceMouthAnimationOptions>b__11_1(CEditorMouthAssets cfg)
			{
				return new StoryFlowAnimationAssetOption(((CEditorMouthAssets)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorMouthAssets)(cfg)).ID), (string)(((CEditorMouthAssets)(cfg)).Detail)));
			}

			internal bool <GetBreathingAnimationOptions>b__14_0(CEditorBreathAssetsTable cfg)
			{
				return ((CEditorBreathAssetsTable)(cfg)).IsReady;
			}

			internal StoryFlowAnimationAssetOption <GetBreathingAnimationOptions>b__14_1(CEditorBreathAssetsTable cfg)
			{
				return new StoryFlowAnimationAssetOption(((CEditorBreathAssetsTable)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorBreathAssetsTable)(cfg)).ID), (string)(((CEditorBreathAssetsTable)(cfg)).Detail)));
			}

			internal bool <GetPlacementPresetOptions>b__17_0(cfg.story.StoryFlowPlacementPreset row)
			{
				return (string.IsNullOrEmpty(((cfg.story.StoryFlowPlacementPreset)(row)).FileName) ? 1 : 0) == 0;
			}

			internal StoryFlowAnimationAssetOption <GetPlacementPresetOptions>b__17_1(cfg.story.StoryFlowPlacementPreset row)
			{
				int num = 1;
				int num3 = default;
				int id = default;
				object displayName = default;
				while (true)
				{
					int num2;
					string text;
					switch (num)
					{
					case 0:
						num2 = num3;
						text = ((cfg.story.StoryFlowPlacementPreset)(row)).Detail;
						goto IL_0073;
					case 2:
						num2 = num3;
						text = ((cfg.story.StoryFlowPlacementPreset)(row)).FileName;
						goto IL_0073;
					case 3:
						{
							return new StoryFlowAnimationAssetOption(id, (string)displayName);
						}
						IL_0073:
						displayName = text;
						id = num2;
						num = 3;
						continue;
					}
					int num4 = ((cfg.story.StoryFlowPlacementPreset)(row)).ID;
					if (!string.IsNullOrEmpty(((cfg.story.StoryFlowPlacementPreset)(row)).Detail))
					{
						num3 = num4;
						num = 0;
					}
					else
					{
						num3 = num4;
						num = 2;
					}
				}
			}

			internal bool <GetFaceDetailOptions>b__22_0(CEditorFaceExpression cfg)
			{
				return ((CEditorFaceExpression)(cfg)).IsReady;
			}

			internal StoryFlowFaceDetailOption <GetFaceDetailOptions>b__22_1(CEditorFaceExpression cfg)
			{
				return new StoryFlowFaceDetailOption(((CEditorFaceExpression)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorFaceExpression)(cfg)).ID), (string)(((CEditorFaceExpression)(cfg)).Detail)));
			}
		}

		internal static string GetBodyAnimationAssetKey(int bodyAnimationId)
		{
			CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
						goto __obf_state_36_default;
			__obf_state_36_4:
				if (!((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).IsReady)
				{
					goto IL_0022;
				}
				goto __obf_state_36_1;
			__obf_state_36_1:
				{
					string text = ((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).FinalFileName;
					if (!string.IsNullOrEmpty(text))
					{
						return text;
					}
					return null;
				}
			__obf_state_36_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_36_3;
				}
				goto IL_0079;
			__obf_state_36_3:
				if (((Tables)(CfgManager.tables)).TbCEditorBodyAssets == null)
				{
					goto IL_0079;
				}
				goto __obf_state_36_2;
			__obf_state_36_2:
				{
					cEditorBodyAssetsTable = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).GetOrDefault((bodyAnimationId));
					if (cEditorBodyAssetsTable != null)
					{
						goto __obf_state_36_4;
					}
					goto IL_0022;
				}
			IL_0022:
				return null;
			IL_0079:
				return null;


		}

		internal static string GetBodyAnimationDisplayName(int bodyAnimationId)
		{
			CEditorBodyAssetsTable cEditorBodyAssetsTable = default;
						goto __obf_state_37_default;
			__obf_state_37_1:
				if (((Tables)(CfgManager.tables)).TbCEditorBodyAssets == null)
				{
					goto IL_0071;
				}
				goto __obf_state_37_3;
			__obf_state_37_3:
				cEditorBodyAssetsTable = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).GetOrDefault((bodyAnimationId));
				if (cEditorBodyAssetsTable != null)
				{
					goto __obf_state_37_2;
				}
				return null;
			__obf_state_37_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_37_1;
				}
				goto IL_0071;
			__obf_state_37_2:
				{
					return ((CEditorBodyAssetsTable)(cEditorBodyAssetsTable)).PreviewName;
				}
			IL_0071:
				return null;


		}

		internal static IReadOnlyList<StoryFlowBodyAnimationOption> GetBodyAnimationOptions()
		{
			int num = 0;
			object obj3 = default;
			Func<CEditorBodyAssetsTable, bool> func4 = default;
			Func<CEditorBodyAssetsTable, StoryFlowBodyAnimationOption> func2 = default;
			Func<CEditorBodyAssetsTable, bool> func = default;
			object obj = default;
			object obj4 = default;
			while (true)
			{
				object obj6;
				object obj2;
				Func<CEditorBodyAssetsTable, bool> func3;
				object obj5;
				Func<CEditorBodyAssetsTable, bool> func5;
				Func<CEditorBodyAssetsTable, StoryFlowBodyAnimationOption> func6;
				switch (num)
				{
				case 6:
					obj6 = ((TbCEditorBodyAssets)(((Tables)(CfgManager.tables)).TbCEditorBodyAssets)).DataList;
					goto IL_00f2;
				case 2:
					obj2 = obj3;
					func3 = (<>c.<>9__2_0 = (CEditorBodyAssetsTable cfg) => ((CEditorBodyAssetsTable)(cfg)).IsReady);
					goto IL_010b;
				case 5:
					obj5 = obj3;
					func5 = func4;
					func6 = <>c.<>9__2_1;
					if (func6 == null)
					{
						func2 = func6;
						func = func5;
						obj = obj5;
						num = 1;
						break;
					}
					goto IL_0129;
				case 3:
					if (((Tables)(CfgManager.tables)).TbCEditorBodyAssets != null)
					{
						num = 6;
						break;
					}
					goto IL_00cb;
				case 1:
					obj5 = obj;
					func5 = func;
					func6 = (<>c.<>9__2_1 = (CEditorBodyAssetsTable cfg) => new StoryFlowBodyAnimationOption(((CEditorBodyAssetsTable)(cfg)).ID, ((CEditorBodyAssetsTable)(cfg)).PreviewName));
					goto IL_0129;
				case 4:
					obj2 = obj4;
					func3 = <>c.<>9__2_0;
					if (func3 == null)
					{
						func4 = func3;
						obj3 = obj2;
						num = 2;
						break;
					}
					goto IL_010b;
				default:
					if (CfgManager.tables != null)
					{
						num = 3;
						break;
					}
					goto IL_00cb;
				case 7:
					{
						return StoryFlowProjectAssetConfigAdapter.CollectOptions<CEditorBodyAssetsTable, StoryFlowBodyAnimationOption>((IReadOnlyList<CEditorBodyAssetsTable>)(obj), (Func<CEditorBodyAssetsTable, bool>)(func), (Func<CEditorBodyAssetsTable, StoryFlowBodyAnimationOption>)(func2));
					}
					IL_010b:
					func4 = func3;
					obj3 = obj2;
					num = 5;
					break;
					IL_00cb:
					obj6 = null;
					goto IL_00f2;
					IL_00f2:
					obj4 = obj6;
					num = 4;
					break;
					IL_0129:
					func2 = func6;
					func = func5;
					obj = obj5;
					num = 7;
					break;
				}
			}
		}

		internal static StoryFlowHandheldConfig? GetHandheldConfig(int handheldId)
		{
			int num = 9;
			CEditorHandheldTable cEditorHandheldTable = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num = ((!string.IsNullOrEmpty(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectName)) ? 8 : 6);
					break;
				case 0:
					cEditorHandheldTable = ((TbCEditorHandheldTable)(((Tables)(CfgManager.tables)).TbCEditorHandheldTable)).GetOrDefault((handheldId));
					num = ((cEditorHandheldTable != null) ? 4 : 5);
					break;
				case 6:
					num3 = 0;
					goto IL_0154;
				case 5:
					return null;
				case 7:
					if (CfgManager.tables != null)
					{
						num = 2;
						break;
					}
					goto IL_0133;
				case 2:
					if (((Tables)(CfgManager.tables)).TbCEditorHandheldTable == null)
					{
						goto IL_0133;
					}
					num = 0;
					break;
				case 1:
					return null;
				case 8:
					num3 = (((string.IsNullOrEmpty(((CEditorHandheldTable)(cEditorHandheldTable)).HangingBoneName) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_0154;
				default:
					if (handheldId > 0)
					{
						num = 7;
						break;
					}
					goto IL_0133;
				case 3:
					{
						bool isReady = (byte)num2 != 0;
						return new StoryFlowHandheldConfig(((CEditorHandheldTable)(cEditorHandheldTable)).ID, ((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectName, StoryFlowProjectAssetConfigAdapter.NormalizeOptionalAnimationAssetKey((string)(((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteAnimName)), ((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteRightHand, ((CEditorHandheldTable)(cEditorHandheldTable)).OverwriteLeftHand, StoryFlowProjectAssetConfigAdapter.NormalizeOptionalAnimationAssetKey((string)(((CEditorHandheldTable)(cEditorHandheldTable)).GameObjectAnimName)), ((CEditorHandheldTable)(cEditorHandheldTable)).HangingBoneName, new Vector3(((CEditorHandheldTable)(cEditorHandheldTable)).PositionOffsetX, ((CEditorHandheldTable)(cEditorHandheldTable)).PositionOffsetY, ((CEditorHandheldTable)(cEditorHandheldTable)).PositionOffsetZ), new Vector3(((CEditorHandheldTable)(cEditorHandheldTable)).RotateOffsetX, ((CEditorHandheldTable)(cEditorHandheldTable)).RotateOffsetY, ((CEditorHandheldTable)(cEditorHandheldTable)).RotateOffsetZ), new Vector3(((CEditorHandheldTable)(cEditorHandheldTable)).ScaleX, ((CEditorHandheldTable)(cEditorHandheldTable)).ScaleY, ((CEditorHandheldTable)(cEditorHandheldTable)).ScaleZ), isReady);
					}
					IL_0154:
					num2 = num3;
					num = 3;
					break;
					IL_0133:
					num = 1;
					break;
				}
			}
		}

		private static string NormalizeOptionalAnimationAssetKey(string rawKey)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrWhiteSpace(rawKey))
					{
						break;
					}
					goto IL_0044;
				case 1:
					{
						if (rawKey.Equals("null", (StringComparison)5))
						{
							goto IL_0044;
						}
						return rawKey;
					}
					IL_0044:
					return null;
				}
				num = 1;
			}
		}

		internal static string GetHandheldDisplayName(int handheldId)
		{
			CEditorHandheldTable cEditorHandheldTable = default;
						goto __obf_state_38_default;
			__obf_state_38_3:
				if (string.IsNullOrEmpty(((CEditorHandheldTable)(cEditorHandheldTable)).Detail))
				{
					goto IL_00a6;
				}
				goto __obf_state_38_4;
			__obf_state_38_1:
				if (CfgManager.tables != null)
				{
					goto __obf_state_38_0;
				}
				goto IL_00a8;
			__obf_state_38_5:
				cEditorHandheldTable = ((TbCEditorHandheldTable)(((Tables)(CfgManager.tables)).TbCEditorHandheldTable)).GetOrDefault((handheldId));
				if (cEditorHandheldTable != null)
				{
					goto __obf_state_38_3;
				}
				goto IL_00a6;
			__obf_state_38_default:
				if (handheldId > 0)
				{
					goto __obf_state_38_1;
				}
				goto IL_00a8;
			__obf_state_38_0:
				if (((Tables)(CfgManager.tables)).TbCEditorHandheldTable != null)
				{
					goto __obf_state_38_5;
				}
				goto IL_00a8;
			__obf_state_38_4:
				{
					return ((CEditorHandheldTable)(cEditorHandheldTable)).Detail;
				}
			IL_00a6:
				return null;
			IL_00a8:
				return null;


		}

		internal static IReadOnlyList<StoryFlowHandheldOption> GetHandheldOptions()
		{
			int num = 0;
			object obj3 = default;
			object obj = default;
			Func<CEditorHandheldTable, bool> func = default;
			object obj6 = default;
			Func<CEditorHandheldTable, bool> func4 = default;
			Func<CEditorHandheldTable, StoryFlowHandheldOption> func2 = default;
			while (true)
			{
				object obj5;
				Func<CEditorHandheldTable, bool> func6;
				object obj2;
				Func<CEditorHandheldTable, bool> func3;
				Func<CEditorHandheldTable, StoryFlowHandheldOption> func5;
				object obj4;
				switch (num)
				{
				case 7:
					if (((Tables)(CfgManager.tables)).TbCEditorHandheldTable == null)
					{
						goto IL_00e0;
					}
					num = 2;
					break;
				case 3:
					obj5 = obj3;
					func6 = (<>c.<>9__6_0 = (CEditorHandheldTable cfg) => (byte)(1) != 0);
					goto IL_0108;
				case 1:
					obj2 = obj;
					func3 = func;
					func5 = (<>c.<>9__6_1 = (CEditorHandheldTable cfg) => new StoryFlowHandheldOption(((CEditorHandheldTable)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorHandheldTable)(cfg)).ID), (string)(((CEditorHandheldTable)(cfg)).Detail))));
					goto IL_0126;
				default:
					if (CfgManager.tables != null)
					{
						num = 7;
						break;
					}
					goto IL_00e0;
				case 5:
					obj5 = obj6;
					func6 = <>c.<>9__6_0;
					if (func6 == null)
					{
						func4 = func6;
						obj3 = obj5;
						num = 3;
						break;
					}
					goto IL_0108;
				case 2:
					obj4 = ((TbCEditorHandheldTable)(((Tables)(CfgManager.tables)).TbCEditorHandheldTable)).DataList;
					goto IL_00ef;
				case 4:
					obj2 = obj3;
					func3 = func4;
					func5 = <>c.<>9__6_1;
					if (func5 == null)
					{
						func2 = func5;
						func = func3;
						obj = obj2;
						num = 1;
						break;
					}
					goto IL_0126;
				case 6:
					{
						return StoryFlowProjectAssetConfigAdapter.CollectOptions<CEditorHandheldTable, StoryFlowHandheldOption>((IReadOnlyList<CEditorHandheldTable>)(obj), (Func<CEditorHandheldTable, bool>)(func), (Func<CEditorHandheldTable, StoryFlowHandheldOption>)(func2));
					}
					IL_00e0:
					obj4 = null;
					goto IL_00ef;
					IL_00ef:
					obj6 = obj4;
					num = 5;
					break;
					IL_0126:
					func2 = func5;
					func = func3;
					obj = obj2;
					num = 6;
					break;
					IL_0108:
					func4 = func6;
					obj3 = obj5;
					num = 4;
					break;
				}
			}
		}

		internal static int[] GetBodyHandheldMapping(int bodyAnimationId)
		{
			CEditorBodyHandheldMapping cEditorBodyHandheldMapping = default;
						goto __obf_state_39_default;
			__obf_state_39_0:
				if (((Tables)(CfgManager.tables)).TbCEditorBodyHandheldMapping == null)
				{
					goto IL_0046;
				}
				goto __obf_state_39_2;
			__obf_state_39_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_39_0;
				}
				goto IL_0046;
			__obf_state_39_2:
				cEditorBodyHandheldMapping = ((TbCEditorBodyHandheldMapping)(((Tables)(CfgManager.tables)).TbCEditorBodyHandheldMapping)).GetOrDefault((bodyAnimationId));
				if (cEditorBodyHandheldMapping != null)
				{
					goto __obf_state_39_3;
				}
				return null;
			__obf_state_39_3:
				{
					int[] array = new int[5];
					array[0] = ((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID1;
					array[1] = ((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID2;
					array[2] = ((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID3;
					array[3] = ((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID4;
					array[ExprUtility.Add((2018297415), (-2018297411))] = ((CEditorBodyHandheldMapping)(cEditorBodyHandheldMapping)).HandheldID5;
					return array;
				}
			IL_0046:
				return null;


		}

		internal static string GetFaceUpperAnimationDisplayName(int configId)
		{
			CEditorEyeAndBrowAssets cEditorEyeAndBrowAssets = default;
						goto __obf_state_40_default;
			__obf_state_40_0:
				cEditorEyeAndBrowAssets = ((TbCEditorEyeAndBrowAssets)(((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets)).GetOrDefault((configId));
				if (cEditorEyeAndBrowAssets != null)
				{
					goto __obf_state_40_3;
				}
				return null;
			__obf_state_40_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_40_2;
				}
				goto IL_0053;
			__obf_state_40_2:
				if (((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets != null)
				{
					goto __obf_state_40_0;
				}
				goto IL_0053;
			__obf_state_40_3:
				{
					return ((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).Detail;
				}
			IL_0053:
				return null;


		}

		internal static IReadOnlyList<StoryFlowAnimationAssetOption> GetFaceUpperAnimationOptions()
		{
			int num = 7;
			object obj5 = default;
			Func<CEditorEyeAndBrowAssets, bool> func4 = default;
			object obj3 = default;
			object obj = default;
			Func<CEditorEyeAndBrowAssets, bool> func = default;
			Func<CEditorEyeAndBrowAssets, StoryFlowAnimationAssetOption> func2 = default;
			while (true)
			{
				object obj6;
				object obj4;
				Func<CEditorEyeAndBrowAssets, bool> func6;
				object obj2;
				Func<CEditorEyeAndBrowAssets, bool> func3;
				Func<CEditorEyeAndBrowAssets, StoryFlowAnimationAssetOption> func5;
				switch (num)
				{
				default:
					if (CfgManager.tables != null)
					{
						num = 0;
						break;
					}
					goto IL_008d;
				case 0:
					if (((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets == null)
					{
						goto IL_008d;
					}
					num = 3;
					break;
				case 3:
					obj6 = ((TbCEditorEyeAndBrowAssets)(((Tables)(CfgManager.tables)).TbCEditorEyeAndBrowAssets)).DataList;
					goto IL_00ec;
				case 1:
					obj4 = obj5;
					func6 = <>c.<>9__9_0;
					if (func6 == null)
					{
						func4 = func6;
						obj3 = obj4;
						num = 6;
						break;
					}
					goto IL_0105;
				case 6:
					obj4 = obj3;
					func6 = (<>c.<>9__9_0 = (CEditorEyeAndBrowAssets cfg) => ((CEditorEyeAndBrowAssets)(cfg)).IsReady);
					goto IL_0105;
				case 5:
					obj2 = obj;
					func3 = func;
					func5 = (<>c.<>9__9_1 = (CEditorEyeAndBrowAssets cfg) => new StoryFlowAnimationAssetOption(((CEditorEyeAndBrowAssets)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorEyeAndBrowAssets)(cfg)).ID), (string)(((CEditorEyeAndBrowAssets)(cfg)).Detail))));
					goto IL_0123;
				case 2:
					obj2 = obj3;
					func3 = func4;
					func5 = <>c.<>9__9_1;
					if (func5 == null)
					{
						func2 = func5;
						func = func3;
						obj = obj2;
						num = 5;
						break;
					}
					goto IL_0123;
				case 4:
					{
						return StoryFlowProjectAssetConfigAdapter.CollectOptions<CEditorEyeAndBrowAssets, StoryFlowAnimationAssetOption>((IReadOnlyList<CEditorEyeAndBrowAssets>)(obj), (Func<CEditorEyeAndBrowAssets, bool>)(func), (Func<CEditorEyeAndBrowAssets, StoryFlowAnimationAssetOption>)(func2));
					}
					IL_0123:
					func2 = func5;
					func = func3;
					obj = obj2;
					num = 4;
					break;
					IL_00ec:
					obj5 = obj6;
					num = 1;
					break;
					IL_0105:
					func4 = func6;
					obj3 = obj4;
					num = 2;
					break;
					IL_008d:
					obj6 = null;
					goto IL_00ec;
				}
			}
		}

		internal static string GetFaceMouthAnimationDisplayName(int configId)
		{
			CEditorMouthAssets cEditorMouthAssets = default;
						goto __obf_state_41_default;
			__obf_state_41_2:
				if (((Tables)(CfgManager.tables)).TbCEditorMouthAssets != null)
				{
					goto __obf_state_41_1;
				}
				goto IL_0058;
			__obf_state_41_1:
				cEditorMouthAssets = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).GetOrDefault((configId));
				if (cEditorMouthAssets == null)
				{
					return null;
				}
				goto __obf_state_41_0;
			__obf_state_41_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_41_2;
				}
				goto IL_0058;
			__obf_state_41_0:
				{
					return ((CEditorMouthAssets)(cEditorMouthAssets)).Detail;
				}
			IL_0058:
				return null;


		}

		internal static IReadOnlyList<StoryFlowAnimationAssetOption> GetFaceMouthAnimationOptions()
		{
			int num = 4;
			object obj6 = default;
			Func<CEditorMouthAssets, bool> func6 = default;
			object obj3 = default;
			Func<CEditorMouthAssets, StoryFlowAnimationAssetOption> func2 = default;
			Func<CEditorMouthAssets, bool> func = default;
			object obj = default;
			while (true)
			{
				object obj2;
				Func<CEditorMouthAssets, bool> func3;
				object obj4;
				Func<CEditorMouthAssets, bool> func4;
				Func<CEditorMouthAssets, StoryFlowAnimationAssetOption> func5;
				object obj5;
				switch (num)
				{
				case 7:
					if (((Tables)(CfgManager.tables)).TbCEditorMouthAssets == null)
					{
						goto IL_002e;
					}
					num = 0;
					break;
				case 6:
					obj2 = obj6;
					func3 = <>c.<>9__11_0;
					if (func3 == null)
					{
						func6 = func3;
						obj3 = obj2;
						num = 2;
						break;
					}
					goto IL_0111;
				case 3:
					obj4 = obj3;
					func4 = func6;
					func5 = <>c.<>9__11_1;
					if (func5 == null)
					{
						func2 = func5;
						func = func4;
						obj = obj4;
						num = 5;
						break;
					}
					goto IL_012f;
				case 0:
					obj5 = ((TbCEditorMouthAssets)(((Tables)(CfgManager.tables)).TbCEditorMouthAssets)).DataList;
					goto IL_00f8;
				default:
					if (CfgManager.tables != null)
					{
						num = 7;
						break;
					}
					goto IL_002e;
				case 5:
					obj4 = obj;
					func4 = func;
					func5 = (<>c.<>9__11_1 = (CEditorMouthAssets cfg) => new StoryFlowAnimationAssetOption(((CEditorMouthAssets)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorMouthAssets)(cfg)).ID), (string)(((CEditorMouthAssets)(cfg)).Detail))));
					goto IL_012f;
				case 2:
					obj2 = obj3;
					func3 = (<>c.<>9__11_0 = (CEditorMouthAssets cfg) => ((CEditorMouthAssets)(cfg)).IsReady);
					goto IL_0111;
				case 1:
					{
						return StoryFlowProjectAssetConfigAdapter.CollectOptions<CEditorMouthAssets, StoryFlowAnimationAssetOption>((IReadOnlyList<CEditorMouthAssets>)(obj), (Func<CEditorMouthAssets, bool>)(func), (Func<CEditorMouthAssets, StoryFlowAnimationAssetOption>)(func2));
					}
					IL_002e:
					obj5 = null;
					goto IL_00f8;
					IL_012f:
					func2 = func5;
					func = func4;
					obj = obj4;
					num = 1;
					break;
					IL_00f8:
					obj6 = obj5;
					num = 6;
					break;
					IL_0111:
					func6 = func3;
					obj3 = obj2;
					num = 3;
					break;
				}
			}
		}

		internal static string GetBreathingAnimationAssetKey(int configId)
		{
			CEditorBreathAssetsTable cEditorBreathAssetsTable = default;
						goto __obf_state_42_default;
			__obf_state_42_5:
				if (((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).IsReady)
				{
					goto __obf_state_42_0;
				}
				goto IL_0029;
			__obf_state_42_4:
				cEditorBreathAssetsTable = ((TbCEditorBreathAssets)(((Tables)(CfgManager.tables)).TbCEditorBreathAssets)).GetOrDefault((configId));
				if (cEditorBreathAssetsTable != null)
				{
					goto __obf_state_42_5;
				}
				goto IL_0029;
			__obf_state_42_0:
				if (string.IsNullOrEmpty(((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).FileName))
				{
					goto IL_0029;
				}
				goto __obf_state_42_1;
			__obf_state_42_3:
				if (((Tables)(CfgManager.tables)).TbCEditorBreathAssets == null)
				{
					goto IL_00a6;
				}
				goto __obf_state_42_4;
			__obf_state_42_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_42_3;
				}
				goto IL_00a6;
			__obf_state_42_1:
				{
					return ((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).FileName;
				}
			IL_00a6:
				return null;
			IL_0029:
				return null;


		}

		internal static string GetBreathingAnimationDisplayName(int configId)
		{
			CEditorBreathAssetsTable cEditorBreathAssetsTable = default;
						goto __obf_state_43_default;
			__obf_state_43_2:
				if (((Tables)(CfgManager.tables)).TbCEditorBreathAssets == null)
				{
					goto IL_008e;
				}
				goto __obf_state_43_3;
			__obf_state_43_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_43_2;
				}
				goto IL_008e;
			__obf_state_43_3:
				cEditorBreathAssetsTable = ((TbCEditorBreathAssets)(((Tables)(CfgManager.tables)).TbCEditorBreathAssets)).GetOrDefault((configId));
				if (cEditorBreathAssetsTable != null)
				{
					goto __obf_state_43_1;
				}
				return null;
			__obf_state_43_1:
				{
					return ((CEditorBreathAssetsTable)(cEditorBreathAssetsTable)).Detail;
				}
			IL_008e:
				return null;


		}

		internal static IReadOnlyList<StoryFlowAnimationAssetOption> GetBreathingAnimationOptions()
		{
			int num = 6;
			object obj4 = default;
			Func<CEditorBreathAssetsTable, bool> func4 = default;
			object obj3 = default;
			object obj = default;
			Func<CEditorBreathAssetsTable, bool> func = default;
			Func<CEditorBreathAssetsTable, StoryFlowAnimationAssetOption> func2 = default;
			while (true)
			{
				object obj6;
				Func<CEditorBreathAssetsTable, bool> func6;
				object obj5;
				object obj2;
				Func<CEditorBreathAssetsTable, bool> func3;
				Func<CEditorBreathAssetsTable, StoryFlowAnimationAssetOption> func5;
				switch (num)
				{
				case 7:
					obj6 = obj4;
					func6 = <>c.<>9__14_0;
					if (func6 == null)
					{
						func4 = func6;
						obj3 = obj6;
						num = 2;
						break;
					}
					goto IL_010b;
				case 1:
					obj5 = ((TbCEditorBreathAssets)(((Tables)(CfgManager.tables)).TbCEditorBreathAssets)).DataList;
					goto IL_00f2;
				case 5:
					if (((Tables)(CfgManager.tables)).TbCEditorBreathAssets != null)
					{
						num = 1;
						break;
					}
					goto IL_00e3;
				case 0:
					obj2 = obj;
					func3 = func;
					func5 = (<>c.<>9__14_1 = (CEditorBreathAssetsTable cfg) => new StoryFlowAnimationAssetOption(((CEditorBreathAssetsTable)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorBreathAssetsTable)(cfg)).ID), (string)(((CEditorBreathAssetsTable)(cfg)).Detail))));
					goto IL_0129;
				default:
					if (CfgManager.tables != null)
					{
						num = 5;
						break;
					}
					goto IL_00e3;
				case 2:
					obj6 = obj3;
					func6 = (<>c.<>9__14_0 = (CEditorBreathAssetsTable cfg) => ((CEditorBreathAssetsTable)(cfg)).IsReady);
					goto IL_010b;
				case 3:
					obj2 = obj3;
					func3 = func4;
					func5 = <>c.<>9__14_1;
					if (func5 == null)
					{
						func2 = func5;
						func = func3;
						obj = obj2;
						num = 0;
						break;
					}
					goto IL_0129;
				case 4:
					{
						return StoryFlowProjectAssetConfigAdapter.CollectOptions<CEditorBreathAssetsTable, StoryFlowAnimationAssetOption>((IReadOnlyList<CEditorBreathAssetsTable>)(obj), (Func<CEditorBreathAssetsTable, bool>)(func), (Func<CEditorBreathAssetsTable, StoryFlowAnimationAssetOption>)(func2));
					}
					IL_00f2:
					obj4 = obj5;
					num = 7;
					break;
					IL_0129:
					func2 = func5;
					func = func3;
					obj = obj2;
					num = 4;
					break;
					IL_00e3:
					obj5 = null;
					goto IL_00f2;
					IL_010b:
					func4 = func6;
					obj3 = obj6;
					num = 3;
					break;
				}
			}
		}

		internal static string GetPlacementPresetAssetKey(int presetId)
		{
			int num = 6;
			Tables tables2 = default;
			TbStoryFlowPlacementPreset tbStoryFlowPlacementPreset = default;
			cfg.story.StoryFlowPlacementPreset storyFlowPlacementPreset = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					obj = null;
					goto IL_00d1;
				default:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 7;
					}
					else
					{
						tables2 = tables;
						num = 0;
					}
					break;
				}
				case 0:
				{
					TbStoryFlowPlacementPreset tbStoryFlowPlacementPreset2 = ((Tables)(tables2)).TbStoryFlowPlacementPreset;
					if (tbStoryFlowPlacementPreset2 == null)
					{
						tbStoryFlowPlacementPreset = tbStoryFlowPlacementPreset2;
						num = 3;
					}
					else
					{
						tbStoryFlowPlacementPreset = tbStoryFlowPlacementPreset2;
						num = 4;
					}
					break;
				}
				case 2:
					if (!string.IsNullOrEmpty(((cfg.story.StoryFlowPlacementPreset)(storyFlowPlacementPreset)).FileName))
					{
						num = 5;
						break;
					}
					goto IL_002e;
				case 1:
					storyFlowPlacementPreset = (cfg.story.StoryFlowPlacementPreset)obj2;
					if (storyFlowPlacementPreset != null)
					{
						num = 2;
						break;
					}
					goto IL_002e;
				case 4:
					obj = ((TbStoryFlowPlacementPreset)(tbStoryFlowPlacementPreset)).GetOrDefault((presetId));
					goto IL_00d1;
				case 3:
					obj = null;
					goto IL_00d1;
				case 5:
					{
						return ((cfg.story.StoryFlowPlacementPreset)(storyFlowPlacementPreset)).FileName;
					}
					IL_00d1:
					obj2 = obj;
					num = 1;
					break;
					IL_002e:
					return null;
				}
			}
		}

		internal static string GetPlacementPresetDisplayName(int presetId)
		{
			int num = 3;
			Tables tables = default;
			cfg.story.StoryFlowPlacementPreset storyFlowPlacementPreset = default;
			object obj2 = default;
			TbStoryFlowPlacementPreset tbStoryFlowPlacementPreset = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = null;
					goto IL_00ec;
				default:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 4;
					}
					else
					{
						tables = tables2;
						num = 2;
					}
					break;
				}
				case 7:
					storyFlowPlacementPreset = (cfg.story.StoryFlowPlacementPreset)obj2;
					if (storyFlowPlacementPreset == null)
					{
						return null;
					}
					num = 8;
					break;
				case 8:
					num = ((!string.IsNullOrEmpty(((cfg.story.StoryFlowPlacementPreset)(storyFlowPlacementPreset)).Detail)) ? 5 : 1);
					break;
				case 5:
					return ((cfg.story.StoryFlowPlacementPreset)(storyFlowPlacementPreset)).Detail;
				case 2:
				{
					TbStoryFlowPlacementPreset tbStoryFlowPlacementPreset2 = ((Tables)(tables)).TbStoryFlowPlacementPreset;
					if (tbStoryFlowPlacementPreset2 == null)
					{
						tbStoryFlowPlacementPreset = tbStoryFlowPlacementPreset2;
						num = 0;
					}
					else
					{
						tbStoryFlowPlacementPreset = tbStoryFlowPlacementPreset2;
						num = 6;
					}
					break;
				}
				case 6:
					obj = ((TbStoryFlowPlacementPreset)(tbStoryFlowPlacementPreset)).GetOrDefault((presetId));
					goto IL_00ec;
				case 4:
					obj = null;
					goto IL_00ec;
				case 1:
					{
						return ((cfg.story.StoryFlowPlacementPreset)(storyFlowPlacementPreset)).FileName;
					}
					IL_00ec:
					obj2 = obj;
					num = 7;
					break;
				}
			}
		}

		internal static IReadOnlyList<StoryFlowAnimationAssetOption> GetPlacementPresetOptions()
		{
			int num = 1;
			Tables tables = default;
			object obj = default;
			Func<cfg.story.StoryFlowPlacementPreset, bool> func = default;
			object obj5 = default;
			TbStoryFlowPlacementPreset tbStoryFlowPlacementPreset = default;
			Func<cfg.story.StoryFlowPlacementPreset, bool> func4 = default;
			Func<cfg.story.StoryFlowPlacementPreset, StoryFlowAnimationAssetOption> func2 = default;
			object obj4 = default;
			while (true)
			{
				object obj2;
				object obj6;
				Func<cfg.story.StoryFlowPlacementPreset, bool> func6;
				Func<cfg.story.StoryFlowPlacementPreset, StoryFlowAnimationAssetOption> func5;
				object obj3;
				Func<cfg.story.StoryFlowPlacementPreset, bool> func3;
				switch (num)
				{
				default:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 9;
					}
					else
					{
						tables = tables2;
						num = 0;
					}
					break;
				}
				case 9:
					obj2 = null;
					goto IL_010b;
				case 5:
					obj6 = obj;
					func6 = func;
					func5 = (<>c.<>9__17_1 = (cfg.story.StoryFlowPlacementPreset row) =>
					{
						int num2 = 1;
						int num4 = default;
						int id = default;
						object displayName = default;
						while (true)
						{
							int num3;
							string text;
							switch (num2)
							{
							default:
							{
								int num5 = ((cfg.story.StoryFlowPlacementPreset)(row)).ID;
								if (!string.IsNullOrEmpty(((cfg.story.StoryFlowPlacementPreset)(row)).Detail))
								{
									num4 = num5;
									num2 = 0;
								}
								else
								{
									num4 = num5;
									num2 = 2;
								}
								break;
							}
							case 0:
								num3 = num4;
								text = ((cfg.story.StoryFlowPlacementPreset)(row)).Detail;
								goto IL_0073;
							case 2:
								num3 = num4;
								text = ((cfg.story.StoryFlowPlacementPreset)(row)).FileName;
								goto IL_0073;
							case 3:
								{
									return new StoryFlowAnimationAssetOption(id, (string)displayName);
								}
								IL_0073:
								displayName = text;
								id = num3;
								num2 = 3;
								break;
							}
						}
					});
					goto IL_0146;
				case 7:
					obj3 = obj5;
					func3 = (<>c.<>9__17_0 = (cfg.story.StoryFlowPlacementPreset row) => (string.IsNullOrEmpty(((cfg.story.StoryFlowPlacementPreset)(row)).FileName) ? 1 : 0) == 0);
					goto IL_0126;
				case 0:
				{
					TbStoryFlowPlacementPreset tbStoryFlowPlacementPreset2 = ((Tables)(tables)).TbStoryFlowPlacementPreset;
					if (tbStoryFlowPlacementPreset2 == null)
					{
						tbStoryFlowPlacementPreset = tbStoryFlowPlacementPreset2;
						num = 6;
					}
					else
					{
						tbStoryFlowPlacementPreset = tbStoryFlowPlacementPreset2;
						num = 3;
					}
					break;
				}
				case 3:
					obj2 = ((TbStoryFlowPlacementPreset)(tbStoryFlowPlacementPreset)).DataList;
					goto IL_010b;
				case 8:
					obj6 = obj5;
					func6 = func4;
					func5 = <>c.<>9__17_1;
					if (func5 == null)
					{
						func2 = func5;
						func = func6;
						obj = obj6;
						num = 5;
						break;
					}
					goto IL_0146;
				case 2:
					obj3 = obj4;
					func3 = <>c.<>9__17_0;
					if (func3 == null)
					{
						func4 = func3;
						obj5 = obj3;
						num = 7;
						break;
					}
					goto IL_0126;
				case 6:
					obj2 = null;
					goto IL_010b;
				case 4:
					{
						return StoryFlowProjectAssetConfigAdapter.CollectOptions<cfg.story.StoryFlowPlacementPreset, StoryFlowAnimationAssetOption>((IReadOnlyList<cfg.story.StoryFlowPlacementPreset>)(obj), (Func<cfg.story.StoryFlowPlacementPreset, bool>)(func), (Func<cfg.story.StoryFlowPlacementPreset, StoryFlowAnimationAssetOption>)(func2));
					}
					IL_0146:
					func2 = func5;
					func = func6;
					obj = obj6;
					num = 4;
					break;
					IL_010b:
					obj4 = obj2;
					num = 2;
					break;
					IL_0126:
					func4 = func3;
					obj5 = obj3;
					num = 8;
					break;
				}
			}
		}

		private static IReadOnlyList<TOption> CollectOptions<TCfg, TOption>(IReadOnlyList<TCfg> dataList, Func<TCfg, bool> include, Func<TCfg, TOption> create) where TCfg : class
		{
			if (dataList == null)
			{
				return Array.Empty<TOption>();
			}
			List<TOption> list = new List<TOption>(dataList.Count);
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < dataList.Count; i += 1)
			{
				TCfg val = dataList[i];
				if (val != null && include(val))
				{
					list.Add(create(val));
				}
			}
			return list;
		}

		private static string FormatIdAndDetail(int id, string detail)
		{
			return StoryFlowSequencer.StoryFlowStringUtility.Format((string)("{0} [ {1} ]"), (id), (string)(detail));
		}

		internal static string GetFaceDetailAssetKey(int faceDetailId)
		{
			CEditorFaceExpression cEditorFaceExpression = default;
						goto __obf_state_44_default;
			__obf_state_44_1:
				if (!string.IsNullOrEmpty(((CEditorFaceExpression)(cEditorFaceExpression)).FileName))
				{
					goto __obf_state_44_4;
				}
				goto IL_007c;
			__obf_state_44_5:
				if (((Tables)(CfgManager.tables)).TbCEditorFaceExpression == null)
				{
					goto IL_00c1;
				}
				goto __obf_state_44_2;
			__obf_state_44_3:
				if (((CEditorFaceExpression)(cEditorFaceExpression)).IsReady)
				{
					goto __obf_state_44_1;
				}
				goto IL_007c;
			__obf_state_44_2:
				cEditorFaceExpression = ((TbCEditorFaceExpression)(((Tables)(CfgManager.tables)).TbCEditorFaceExpression)).GetOrDefault((faceDetailId));
				if (cEditorFaceExpression != null)
				{
					goto __obf_state_44_3;
				}
				goto IL_007c;
			__obf_state_44_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_44_5;
				}
				goto IL_00c1;
			__obf_state_44_4:
				{
					return ((CEditorFaceExpression)(cEditorFaceExpression)).FileName;
				}
			IL_00c1:
				return null;
			IL_007c:
				return null;


		}

		internal static string GetFaceDetailDisplayName(int faceDetailId)
		{
			CEditorFaceExpression cEditorFaceExpression = default;
						goto __obf_state_45_default;
			__obf_state_45_default:
				if (CfgManager.tables != null)
				{
					goto __obf_state_45_1;
				}
				goto IL_009a;
			__obf_state_45_1:
				if (((Tables)(CfgManager.tables)).TbCEditorFaceExpression == null)
				{
					goto IL_009a;
				}
				goto __obf_state_45_4;
			__obf_state_45_4:
				cEditorFaceExpression = ((TbCEditorFaceExpression)(((Tables)(CfgManager.tables)).TbCEditorFaceExpression)).GetOrDefault((faceDetailId));
				if (cEditorFaceExpression != null)
				{
					goto __obf_state_45_2;
				}
				goto IL_008d;
			__obf_state_45_2:
				if (!string.IsNullOrEmpty(((CEditorFaceExpression)(cEditorFaceExpression)).Detail))
				{
					goto __obf_state_45_3;
				}
				goto IL_008d;
			__obf_state_45_3:
				{
					return ((CEditorFaceExpression)(cEditorFaceExpression)).Detail;
				}
			IL_009a:
				return null;
			IL_008d:
				return null;


		}

		internal static IReadOnlyList<StoryFlowFaceDetailOption> GetFaceDetailOptions()
		{
			int num = 7;
			object obj5 = default;
			Func<CEditorFaceExpression, bool> func6 = default;
			object obj6 = default;
			Func<CEditorFaceExpression, StoryFlowFaceDetailOption> func2 = default;
			Func<CEditorFaceExpression, bool> func = default;
			object obj = default;
			while (true)
			{
				object obj4;
				Func<CEditorFaceExpression, bool> func5;
				object obj2;
				Func<CEditorFaceExpression, bool> func4;
				Func<CEditorFaceExpression, StoryFlowFaceDetailOption> func3;
				object obj3;
				switch (num)
				{
				case 2:
					obj4 = obj5;
					func5 = <>c.<>9__22_0;
					if (func5 == null)
					{
						func6 = func5;
						obj6 = obj4;
						num = 0;
						break;
					}
					goto IL_010e;
				case 3:
					obj2 = obj6;
					func4 = func6;
					func3 = <>c.<>9__22_1;
					if (func3 == null)
					{
						func2 = func3;
						func = func4;
						obj = obj2;
						num = 5;
						break;
					}
					goto IL_012c;
				case 5:
					obj2 = obj;
					func4 = func;
					func3 = (<>c.<>9__22_1 = (CEditorFaceExpression cfg) => new StoryFlowFaceDetailOption(((CEditorFaceExpression)(cfg)).ID, StoryFlowProjectAssetConfigAdapter.FormatIdAndDetail((((CEditorFaceExpression)(cfg)).ID), (string)(((CEditorFaceExpression)(cfg)).Detail))));
					goto IL_012c;
				case 0:
					obj4 = obj6;
					func5 = (<>c.<>9__22_0 = (CEditorFaceExpression cfg) => ((CEditorFaceExpression)(cfg)).IsReady);
					goto IL_010e;
				default:
					if (CfgManager.tables != null)
					{
						num = 4;
						break;
					}
					goto IL_0096;
				case 6:
					obj3 = ((TbCEditorFaceExpression)(((Tables)(CfgManager.tables)).TbCEditorFaceExpression)).DataList;
					goto IL_00f5;
				case 4:
					if (((Tables)(CfgManager.tables)).TbCEditorFaceExpression != null)
					{
						num = 6;
						break;
					}
					goto IL_0096;
				case 1:
					{
						return StoryFlowProjectAssetConfigAdapter.CollectOptions<CEditorFaceExpression, StoryFlowFaceDetailOption>((IReadOnlyList<CEditorFaceExpression>)(obj), (Func<CEditorFaceExpression, bool>)(func), (Func<CEditorFaceExpression, StoryFlowFaceDetailOption>)(func2));
					}
					IL_012c:
					func2 = func3;
					func = func4;
					obj = obj2;
					num = 1;
					break;
					IL_0096:
					obj3 = null;
					goto IL_00f5;
					IL_00f5:
					obj5 = obj3;
					num = 2;
					break;
					IL_010e:
					func6 = func5;
					obj6 = obj4;
					num = 3;
					break;
				}
			}
		}
	}
}
