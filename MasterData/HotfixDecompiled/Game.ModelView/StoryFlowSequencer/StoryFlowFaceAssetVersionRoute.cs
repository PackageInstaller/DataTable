namespace StoryFlowSequencer
{
	internal static class StoryFlowFaceAssetVersionRoute
	{
		internal readonly struct MouthVowelRow
		{
			public readonly bool isReady;

			public readonly string a;

			public readonly float aMaxWeight;

			public readonly string i;

			public readonly float iMaxWeight;

			public readonly string u;

			public readonly float uMaxWeight;

			public readonly string e;

			public readonly float eMaxWeight;

			public readonly string o;

			public readonly float oMaxWeight;

			public readonly string closeBs;

			public readonly float closeMaxWeight;

			public MouthVowelRow(CEditorMouthAssets row)
			{
				isReady = ((CEditorMouthAssets)(row)).IsReady;
				a = ((CEditorMouthAssets)(row)).A;
				aMaxWeight = ((CEditorMouthAssets)(row)).AMaxWeight;
				i = ((CEditorMouthAssets)(row)).I;
				iMaxWeight = ((CEditorMouthAssets)(row)).IMaxWeight;
				u = ((CEditorMouthAssets)(row)).U;
				uMaxWeight = ((CEditorMouthAssets)(row)).UMaxWeight;
				e = ((CEditorMouthAssets)(row)).E;
				eMaxWeight = ((CEditorMouthAssets)(row)).EMaxWeight;
				o = ((CEditorMouthAssets)(row)).O;
				oMaxWeight = ((CEditorMouthAssets)(row)).OMaxWeight;
				closeBs = ((CEditorMouthAssets)(row)).CloseBS;
				closeMaxWeight = ((CEditorMouthAssets)(row)).MaxCloseWeight;
			}

			public MouthVowelRow(CEditorNewMouthAssets row)
			{
				isReady = ((CEditorNewMouthAssets)(row)).IsReady;
				a = ((CEditorNewMouthAssets)(row)).A;
				aMaxWeight = ((CEditorNewMouthAssets)(row)).AMaxWeight;
				i = ((CEditorNewMouthAssets)(row)).I;
				iMaxWeight = ((CEditorNewMouthAssets)(row)).IMaxWeight;
				u = ((CEditorNewMouthAssets)(row)).U;
				uMaxWeight = ((CEditorNewMouthAssets)(row)).UMaxWeight;
				e = ((CEditorNewMouthAssets)(row)).E;
				eMaxWeight = ((CEditorNewMouthAssets)(row)).EMaxWeight;
				o = ((CEditorNewMouthAssets)(row)).O;
				oMaxWeight = ((CEditorNewMouthAssets)(row)).OMaxWeight;
				closeBs = ((CEditorNewMouthAssets)(row)).CloseBS;
				closeMaxWeight = ((CEditorNewMouthAssets)(row)).MaxCloseWeight;
			}
		}

		private static readonly Dictionary<int, StoryFlowFaceAssetVersion> _versionByActorId = new Dictionary<int, StoryFlowFaceAssetVersion>();

		private static readonly List<SkinnedMeshRenderer> _rendererBuffer = new List<SkinnedMeshRenderer>();

		internal static void RefreshFaceAssetVersion(GameObject actor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (StoryFlowFaceAssetVersionRoute.IsJudgeable((GameObject)(actor)))
					{
						break;
					}
					return;
				case 1:
					_versionByActorId.Remove(((UnityEngine.Object)(actor)).GetInstanceID());
					StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor));
					return;
				}
				num = 1;
			}
		}

		internal static StoryFlowFaceAssetVersion GetFaceAssetVersion(GameObject actor)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					if (_versionByActorId.TryGetValue(((UnityEngine.Object)(actor)).GetInstanceID(), out var value))
					{
						return value;
					}
					goto IL_002a;
				}
				case 1:
					return (StoryFlowFaceAssetVersion)(0);
				case 2:
					num = ((!StoryFlowFaceAssetVersionRoute.IsJudgeable((GameObject)(actor))) ? 1 : 0);
					break;
				default:
					if ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_002a;
				case 0:
					{
						return StoryFlowFaceAssetVersionRoute.DetectAndRecord((GameObject)(actor));
					}
					IL_002a:
					num = 2;
					break;
				}
			}
		}

		private static bool IsJudgeable(GameObject actor)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (UnityEngine.Object)(((GameObject)(actor)).GetComponent<Cutscene>()) == (UnityEngine.Object)(null);
				case 1:
					return (byte)(0) != 0;
				}
				num = ((UnityEngine.Object)(actor) != (UnityEngine.Object)(null) ? 2 : 1);
			}
		}

		private unsafe static StoryFlowFaceAssetVersion DetectAndRecord(GameObject actor)
		{
			int num = 2;
			StoryFlowBlendShapeCompositionConfig storyFlowBlendShapeCompositionConfig = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (StoryFlowFaceAssetVersion)(0);
				default:
					num = (StoryFlowBlendShapeCompositionResolver.TryGetConfig(out *(StoryFlowBlendShapeCompositionConfig*)((UIntPtr)(&storyFlowBlendShapeCompositionConfig))) ? 1 : 0);
					break;
				case 1:
				{
					((GameObject)(actor)).GetComponentsInChildren((((byte)(1))) != 0, (List<SkinnedMeshRenderer>)(_rendererBuffer));
					StoryFlowFaceAssetVersion storyFlowFaceAssetVersion = StoryFlowBlendShapeCompositionResolver.DetectBindingVersion((IReadOnlyList<SkinnedMeshRenderer>)(_rendererBuffer), (StoryFlowBlendShapeCompositionConfig)(storyFlowBlendShapeCompositionConfig));
					_rendererBuffer.Clear();
					_versionByActorId[((UnityEngine.Object)(actor)).GetInstanceID()] = storyFlowFaceAssetVersion;
					return storyFlowFaceAssetVersion;
				}
				}
			}
		}

		internal static StoryFlowFaceBlendShapeMaskProfile ResolveFaceBlendShapeMaskProfile(GameObject actor)
		{
			return StoryFlowCharacterPerformConfigProvider.GetFaceBlendShapeMaskProfile((StoryFlowFaceAssetVersion)((int)StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor))));
		}

		internal static StoryFlowProceduralEyesAssetProfile ResolveProceduralEyesAssetProfile(GameObject actor)
		{
			int num = 1;
			StoryFlowFaceAssetVersion storyFlowFaceAssetVersion = default;
			StoryFlowCharacterPerformConfig storyFlowCharacterPerformConfig = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (storyFlowFaceAssetVersion == (StoryFlowFaceAssetVersion)2)
					{
						num = 0;
						continue;
					}
					return null;
				case 0:
					return storyFlowCharacterPerformConfig.newProceduralEyesAssetProfile;
				case 2:
					storyFlowFaceAssetVersion = StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor));
					num = ((storyFlowFaceAssetVersion != (StoryFlowFaceAssetVersion)(1)) ? 3 : 4);
					continue;
				case 4:
					return storyFlowCharacterPerformConfig.oldProceduralEyesAssetProfile;
				}
				storyFlowCharacterPerformConfig = StoryFlowCharacterPerformConfigProvider.GetPerformConfig();
				if ((UnityEngine.Object)(storyFlowCharacterPerformConfig) == (UnityEngine.Object)(null))
				{
					return null;
				}
				num = 2;
			}
		}

		internal static string GetFaceUpperAnimationAssetKey(GameObject actor, int configId)
		{
			return StoryFlowFaceAssetVersionRoute.GetEyeAndBrowFileName((StoryFlowFaceAssetVersion)((int)StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor))), (configId));
		}

		internal static string GetFaceMouthAnimationAssetKey(GameObject actor, int configId)
		{
			return StoryFlowFaceAssetVersionRoute.GetMouthFileName((StoryFlowFaceAssetVersion)((int)StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor))), (configId));
		}

		internal static void CollectFaceUpperAnimationDependencyKeys(GameObject actor, int configId, List<string> keys)
		{
			int num = 0;
			StoryFlowFaceAssetVersion storyFlowFaceAssetVersion = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					StoryFlowFaceAssetVersionRoute.AppendUnique((string)(StoryFlowFaceAssetVersionRoute.GetEyeAndBrowFileName((StoryFlowFaceAssetVersion)((int)storyFlowFaceAssetVersion), (configId))), (List<string>)(keys));
					return;
				default:
					storyFlowFaceAssetVersion = StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor));
					num = ((storyFlowFaceAssetVersion != StoryFlowFaceAssetVersion.Unknown) ? 2 : 1);
					break;
				case 1:
					StoryFlowFaceAssetVersionRoute.AppendUnique((string)(StoryFlowFaceAssetVersionRoute.GetEyeAndBrowFileName((StoryFlowFaceAssetVersion)(1), (configId))), (List<string>)(keys));
					StoryFlowFaceAssetVersionRoute.AppendUnique((string)(StoryFlowFaceAssetVersionRoute.GetEyeAndBrowFileName((StoryFlowFaceAssetVersion)(2), (configId))), (List<string>)(keys));
					return;
				}
			}
		}

		internal static void CollectFaceMouthAnimationDependencyKeys(GameObject actor, int configId, List<string> keys)
		{
			int num = 1;
			StoryFlowFaceAssetVersion storyFlowFaceAssetVersion = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					StoryFlowFaceAssetVersionRoute.AppendUnique((string)(StoryFlowFaceAssetVersionRoute.GetMouthFileName((StoryFlowFaceAssetVersion)((int)storyFlowFaceAssetVersion), (configId))), (List<string>)(keys));
					return;
				default:
					storyFlowFaceAssetVersion = StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor));
					num = ((storyFlowFaceAssetVersion == StoryFlowFaceAssetVersion.Unknown) ? 0 : 2);
					break;
				case 0:
					StoryFlowFaceAssetVersionRoute.AppendUnique((string)(StoryFlowFaceAssetVersionRoute.GetMouthFileName((StoryFlowFaceAssetVersion)(1), (configId))), (List<string>)(keys));
					StoryFlowFaceAssetVersionRoute.AppendUnique((string)(StoryFlowFaceAssetVersionRoute.GetMouthFileName((StoryFlowFaceAssetVersion)(2), (configId))), (List<string>)(keys));
					return;
				}
			}
		}

		internal static bool TryGetMouthRow(GameObject actor, int rowId, out MouthVowelRow row)
		{
			int num = 2;
			Tables tables = default;
			CEditorMouthAssets cEditorMouthAssets = default;
			CEditorNewMouthAssets cEditorNewMouthAssets = default;
			object obj4 = default;
			StoryFlowFaceAssetVersion storyFlowFaceAssetVersion = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				object obj3;
				switch (num)
				{
				case 13:
					if (((Tables)(tables)).TbCEditorMouthAssets == null)
					{
						obj = null;
						goto IL_022f;
					}
					num = 14;
					break;
				case 9:
					row = new MouthVowelRow(cEditorMouthAssets);
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					row = default;
					tables = CfgManager.tables;
					if (tables != null)
					{
						num = 0;
						break;
					}
					goto IL_01fa;
				case 6:
					if (((Tables)(tables)).TbCEditorNewMouthAssets != null)
					{
						num = 5;
						break;
					}
					obj3 = null;
					goto IL_0221;
				case 1:
					return (byte)(0) != 0;
				case 4:
					cEditorNewMouthAssets = (CEditorNewMouthAssets)obj4;
					num = ((cEditorNewMouthAssets != null) ? 8 : 1);
					break;
				case 5:
					obj3 = ((TbCEditorNewMouthAssets)(((Tables)(tables)).TbCEditorNewMouthAssets)).GetOrDefault((rowId));
					goto IL_0221;
				case 12:
					storyFlowFaceAssetVersion = StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor));
					num = ((storyFlowFaceAssetVersion == (StoryFlowFaceAssetVersion)(1)) ? 13 : 11);
					break;
				case 10:
					return (byte)(0) != 0;
				case 11:
					num = ((storyFlowFaceAssetVersion == (StoryFlowFaceAssetVersion)2) ? 6 : 15);
					break;
				case 8:
					row = new MouthVowelRow(cEditorNewMouthAssets);
					return (byte)(1) != 0;
				case 3:
					cEditorMouthAssets = (CEditorMouthAssets)obj2;
					num = ((cEditorMouthAssets != null) ? 9 : 7);
					break;
				case 0:
					if (rowId > 0)
					{
						num = 12;
						break;
					}
					goto IL_01fa;
				case 14:
					obj = ((TbCEditorMouthAssets)(((Tables)(tables)).TbCEditorMouthAssets)).GetOrDefault((rowId));
					goto IL_022f;
				case 15:
					{
						return (byte)(0) != 0;
					}
					IL_0221:
					obj4 = obj3;
					num = 4;
					break;
					IL_022f:
					obj2 = obj;
					num = 3;
					break;
					IL_01fa:
					num = 10;
					break;
				}
			}
		}

		internal static bool TryGetFirstReadyMouthRowInRange(GameObject actor, int minIdExclusive, int maxIdExclusive, out MouthVowelRow row)
		{
			int num = 8;
			Tables tables = default;
			CEditorMouthAssets cEditorMouthAssets = default;
			List<CEditorNewMouthAssets> list2 = default;
			object obj2 = default;
			int num3 = default;
			int num2 = default;
			CEditorNewMouthAssets cEditorNewMouthAssets = default;
			StoryFlowFaceAssetVersion storyFlowFaceAssetVersion = default;
			List<CEditorMouthAssets> list = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj4;
				switch (num)
				{
				case 2:
					obj3 = ((TbCEditorMouthAssets)(((Tables)(tables)).TbCEditorMouthAssets)).DataList;
					goto IL_044d;
				case 6:
					if (((CEditorMouthAssets)(cEditorMouthAssets)).ID < maxIdExclusive)
					{
						num = 1;
						break;
					}
					goto IL_0272;
				case 11:
					list2 = (List<CEditorNewMouthAssets>)obj2;
					num = ((list2 != null) ? 22 : 3);
					break;
				case 17:
					num3 = 0;
					goto IL_0210;
				case 1:
					row = new MouthVowelRow(cEditorMouthAssets);
					return (byte)(1) != 0;
				case 16:
					if (((CEditorMouthAssets)(cEditorMouthAssets)).ID > minIdExclusive)
					{
						num = 6;
						break;
					}
					goto IL_0272;
				case 3:
					return (byte)(0) != 0;
				case 22:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_017c;
				case 0:
					if (((Tables)(tables)).TbCEditorMouthAssets == null)
					{
						obj3 = null;
						goto IL_044d;
					}
					num = 2;
					break;
				case 19:
					cEditorNewMouthAssets = list2[num2];
					if (((CEditorNewMouthAssets)(cEditorNewMouthAssets)).IsReady)
					{
						num = 20;
						break;
					}
					goto IL_02bb;
				case 18:
					return (byte)(0) != 0;
				case 27:
					storyFlowFaceAssetVersion = StoryFlowFaceAssetVersionRoute.GetFaceAssetVersion((GameObject)(actor));
					num = ((storyFlowFaceAssetVersion == (StoryFlowFaceAssetVersion)(1)) ? 0 : 12);
					break;
				default:
					row = default;
					tables = CfgManager.tables;
					num = ((tables == null) ? 18 : 27);
					break;
				case 20:
					if (((CEditorNewMouthAssets)(cEditorNewMouthAssets)).ID > minIdExclusive)
					{
						num = 23;
						break;
					}
					goto IL_02bb;
				case 9:
					obj4 = ((TbCEditorNewMouthAssets)(((Tables)(tables)).TbCEditorNewMouthAssets)).DataList;
					goto IL_043f;
				case 12:
					num = ((storyFlowFaceAssetVersion != (StoryFlowFaceAssetVersion)2) ? 21 : 25);
					break;
				case 25:
					if (((Tables)(tables)).TbCEditorNewMouthAssets != null)
					{
						num = 9;
						break;
					}
					obj4 = null;
					goto IL_043f;
				case 14:
					num = ((num3 < list.Count) ? 4 : 10);
					break;
				case 7:
					num = ((num2 >= list2.Count) ? 15 : 19);
					break;
				case 4:
					cEditorMouthAssets = list[num3];
					if (((CEditorMouthAssets)(cEditorMouthAssets)).IsReady)
					{
						num = 16;
						break;
					}
					goto IL_0272;
				case 28:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0210;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					if (((CEditorNewMouthAssets)(cEditorNewMouthAssets)).ID < maxIdExclusive)
					{
						num = 13;
						break;
					}
					goto IL_02bb;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					row = new MouthVowelRow(cEditorNewMouthAssets);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_017c;
				case 26:
					list = (List<CEditorMouthAssets>)obj;
					num = ((list != null) ? 17 : 5);
					break;
				case 21:
					{
						return (byte)(0) != 0;
					}
					IL_0272:
					num = 28;
					break;
					IL_02bb:
					num = 24;
					break;
					IL_017c:
					num = 7;
					break;
					IL_043f:
					obj2 = obj4;
					num = 11;
					break;
					IL_044d:
					obj = obj3;
					num = 26;
					break;
					IL_0210:
					num = 14;
					break;
				}
			}
		}

		private static string GetEyeAndBrowFileName(StoryFlowFaceAssetVersion version, int configId)
		{
			int num = 8;
			CEditorNewEyeAndBrowAssets cEditorNewEyeAndBrowAssets = default;
			Tables tables = default;
			object obj2 = default;
			CEditorEyeAndBrowAssets cEditorEyeAndBrowAssets = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj4;
				switch (num)
				{
				case 1:
					return ((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).FileName;
				case 6:
					if (((Tables)(tables)).TbCEditorNewEyeAndBrowAssets != null)
					{
						num = 7;
						break;
					}
					obj3 = null;
					goto IL_01f5;
				case 10:
					cEditorNewEyeAndBrowAssets = (CEditorNewEyeAndBrowAssets)obj2;
					if (cEditorNewEyeAndBrowAssets != null)
					{
						num = 3;
						break;
					}
					goto IL_009c;
				case 0:
					if (((Tables)(tables)).TbCEditorEyeAndBrowAssets == null)
					{
						obj4 = null;
						goto IL_0202;
					}
					num = 5;
					break;
				case 3:
					if (((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).IsReady)
					{
						num = 12;
						break;
					}
					goto IL_009c;
				case 12:
					if (string.IsNullOrEmpty(((CEditorNewEyeAndBrowAssets)(cEditorNewEyeAndBrowAssets)).FileName))
					{
						goto IL_009c;
					}
					num = 1;
					break;
				case 7:
					obj3 = ((TbCEditorNewEyeAndBrowAssets)(((Tables)(tables)).TbCEditorNewEyeAndBrowAssets)).GetOrDefault((configId));
					goto IL_01f5;
				case 14:
					if (((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).IsReady)
					{
						num = 13;
						break;
					}
					goto IL_019b;
				case 13:
					if (!string.IsNullOrEmpty(((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).FileName))
					{
						num = 2;
						break;
					}
					goto IL_019b;
				case 5:
					obj4 = ((TbCEditorEyeAndBrowAssets)(((Tables)(tables)).TbCEditorEyeAndBrowAssets)).GetOrDefault((configId));
					goto IL_0202;
				case 9:
					if (version == (StoryFlowFaceAssetVersion)2)
					{
						num = 6;
						break;
					}
					return null;
				case 11:
					num = ((version != (StoryFlowFaceAssetVersion)(1)) ? 9 : 0);
					break;
				default:
					tables = CfgManager.tables;
					if (tables != null)
					{
						num = 11;
						break;
					}
					return null;
				case 4:
					cEditorEyeAndBrowAssets = (CEditorEyeAndBrowAssets)obj;
					if (cEditorEyeAndBrowAssets != null)
					{
						num = 14;
						break;
					}
					goto IL_019b;
				case 2:
					{
						return ((CEditorEyeAndBrowAssets)(cEditorEyeAndBrowAssets)).FileName;
					}
					IL_01f5:
					obj2 = obj3;
					num = 10;
					break;
					IL_009c:
					return null;
					IL_0202:
					obj = obj4;
					num = 4;
					break;
					IL_019b:
					return null;
				}
			}
		}

		private static string GetMouthFileName(StoryFlowFaceAssetVersion version, int configId)
		{
			int num = 13;
			CEditorMouthAssets cEditorMouthAssets = default;
			object obj4 = default;
			Tables tables = default;
			CEditorNewMouthAssets cEditorNewMouthAssets = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				object obj;
				switch (num)
				{
				case 2:
					cEditorMouthAssets = (CEditorMouthAssets)obj4;
					if (cEditorMouthAssets != null)
					{
						num = 3;
						break;
					}
					goto IL_0052;
				case 10:
					return ((CEditorMouthAssets)(cEditorMouthAssets)).FileName;
				case 0:
					obj3 = ((TbCEditorMouthAssets)(((Tables)(tables)).TbCEditorMouthAssets)).GetOrDefault((configId));
					goto IL_01f9;
				default:
					tables = CfgManager.tables;
					if (tables != null)
					{
						num = 7;
						break;
					}
					return null;
				case 3:
					if (((CEditorMouthAssets)(cEditorMouthAssets)).IsReady)
					{
						num = 11;
						break;
					}
					goto IL_0052;
				case 1:
					if (string.IsNullOrEmpty(((CEditorNewMouthAssets)(cEditorNewMouthAssets)).FileName))
					{
						goto IL_008e;
					}
					num = 8;
					break;
				case 7:
					num = ((version != (StoryFlowFaceAssetVersion)(1)) ? 5 : 9);
					break;
				case 5:
					if (version == (StoryFlowFaceAssetVersion)2)
					{
						num = 14;
						break;
					}
					return null;
				case 8:
					return ((CEditorNewMouthAssets)(cEditorNewMouthAssets)).FileName;
				case 4:
					if (((CEditorNewMouthAssets)(cEditorNewMouthAssets)).IsReady)
					{
						num = 1;
						break;
					}
					goto IL_008e;
				case 14:
					if (((Tables)(tables)).TbCEditorNewMouthAssets != null)
					{
						num = 12;
						break;
					}
					obj = null;
					goto IL_01ec;
				case 9:
					if (((Tables)(tables)).TbCEditorMouthAssets != null)
					{
						num = 0;
						break;
					}
					obj3 = null;
					goto IL_01f9;
				case 6:
					cEditorNewMouthAssets = (CEditorNewMouthAssets)obj2;
					if (cEditorNewMouthAssets != null)
					{
						num = 4;
						break;
					}
					goto IL_008e;
				case 11:
					if (!string.IsNullOrEmpty(((CEditorMouthAssets)(cEditorMouthAssets)).FileName))
					{
						num = 10;
						break;
					}
					goto IL_0052;
				case 12:
					{
						obj = ((TbCEditorNewMouthAssets)(((Tables)(tables)).TbCEditorNewMouthAssets)).GetOrDefault((configId));
						goto IL_01ec;
					}
					IL_0052:
					return null;
					IL_008e:
					return null;
					IL_01f9:
					obj4 = obj3;
					num = 2;
					break;
					IL_01ec:
					obj2 = obj;
					num = 6;
					break;
				}
			}
		}

		private static void AppendUnique(string key, List<string> keys)
		{
						goto __obf_state_61_default;
			__obf_state_61_0:
				keys.Add(key);
				return;
			__obf_state_61_default:
				if (!string.IsNullOrEmpty(key))
				{
					goto __obf_state_61_1;
				}
				return;
			__obf_state_61_1:
				if (!keys.Contains(key))
				{
					goto __obf_state_61_0;
				}
				return;


		}
	}
}
