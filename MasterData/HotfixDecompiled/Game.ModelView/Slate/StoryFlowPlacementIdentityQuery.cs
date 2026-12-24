namespace Slate
{
	public static class StoryFlowPlacementIdentityQuery
	{
		public static bool TryCollectOpeningSegmentIdentity(Cutscene cutscene, out StoryFlowSegmentStationIdentity identity)
		{
			int num = 0;
			StoryFlowPlacementClip storyFlowPlacementClip = default;
			StoryFlowSequencer.StoryFlowPlacementPreset storyFlowPlacementPreset = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					storyFlowPlacementClip = StoryFlowPlacementIdentityQuery.FindEarliestActiveClip((Cutscene)(cutscene));
					num = ((UnityEngine.Object)(storyFlowPlacementClip) == (UnityEngine.Object)(null) ? 1 : 6);
					break;
				default:
					identity = default;
					num = ((UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null) ? 4 : 5);
					break;
				case 6:
					storyFlowPlacementPreset = ((StoryFlowPlacementClip)(storyFlowPlacementClip)).placementPreset;
					num = ((!(UnityEngine.Object)(storyFlowPlacementPreset) == (UnityEngine.Object)(null)) ? 2 : 3);
					break;
				case 2:
					identity = StoryFlowPlacementIdentityQuery.BuildIdentity((StoryFlowSequencer.StoryFlowPlacementPreset)(storyFlowPlacementPreset), (string)(storyFlowPlacementClip.sceneAnchorName));
					return (byte)(1) != 0;
				}
			}
		}

		public static bool TryCollectSegmentIdentityAt(Cutscene cutscene, float time, out StoryFlowSegmentStationIdentity identity)
		{
			int num = 6;
			StoryFlowSequencer.StoryFlowPlacementPreset storyFlowPlacementPreset = default;
			StoryFlowPlacementClip storyFlowPlacementClip = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					storyFlowPlacementPreset = ((StoryFlowPlacementClip)(storyFlowPlacementClip)).placementPreset;
					num = ((UnityEngine.Object)(storyFlowPlacementPreset) == (UnityEngine.Object)(null) ? 2 : 3);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					storyFlowPlacementClip = StoryFlowPlacementIdentityQuery.FindGoverningClipAt((Cutscene)(cutscene), (time));
					num = ((UnityEngine.Object)(storyFlowPlacementClip) == (UnityEngine.Object)(null) ? 0 : 5);
					break;
				default:
					identity = default;
					num = ((!(UnityEngine.Object)(cutscene) == (UnityEngine.Object)(null)) ? 1 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 3:
					identity = StoryFlowPlacementIdentityQuery.BuildIdentity((StoryFlowSequencer.StoryFlowPlacementPreset)(storyFlowPlacementPreset), (string)(storyFlowPlacementClip.sceneAnchorName));
					return (byte)(1) != 0;
				}
			}
		}

		private static StoryFlowPlacementClip FindEarliestActiveClip(Cutscene cutscene)
		{
			StoryFlowPlacementClip earliest = null;
			StoryFlowPlacementIdentityQuery.ForEachActivePlacementClip((Cutscene)(cutscene), (Action<StoryFlowPlacementClip>)((Action<StoryFlowPlacementClip>)((StoryFlowPlacementClip clip) =>
			{
								goto __obf_state_394_default;
				__obf_state_394_2:
					if (!(((Slate.ActionClip)(clip)).startTime < ((Slate.ActionClip)(earliest)).startTime))
					{
						return;
					}
					goto IL_004e;
				__obf_state_394_default:
					if (!(UnityEngine.Object)(earliest) == (UnityEngine.Object)(null))
					{
						goto __obf_state_394_2;
					}
					goto IL_004e;
				__obf_state_394_1:
					{
						earliest = clip;
						return;
					}
				IL_004e:
					goto __obf_state_394_1;


			})));
			return earliest;
		}

		private static StoryFlowPlacementClip FindGoverningClipAt(Cutscene cutscene, float time)
		{
			StoryFlowPlacementClip governing = null;
			StoryFlowPlacementIdentityQuery.ForEachActivePlacementClip((Cutscene)(cutscene), (Action<StoryFlowPlacementClip>)((Action<StoryFlowPlacementClip>)((StoryFlowPlacementClip clip) =>
			{
								goto __obf_state_395_default;
				__obf_state_395_0:
					governing = clip;
					return;
				__obf_state_395_3:
					if (!(((Slate.ActionClip)(clip)).startTime >= ((Slate.ActionClip)(governing)).startTime))
					{
						return;
					}
					goto IL_009c;
				__obf_state_395_2:
					if (!(UnityEngine.Object)(governing) == (UnityEngine.Object)(null))
					{
						goto __obf_state_395_3;
					}
					goto IL_009c;
				__obf_state_395_default:
					if (!(((Slate.ActionClip)(clip)).startTime <= time))
					{
						return;
					}
					goto __obf_state_395_1;
				__obf_state_395_1:
					{
						if (!(time < ((Slate.ActionClip)(clip)).endTime))
						{
							return;
						}
						goto __obf_state_395_2;
					}
				IL_009c:
					goto __obf_state_395_0;


			})));
			return governing;
		}

		private static void ForEachActivePlacementClip(Cutscene cutscene, Action<StoryFlowPlacementClip> visit)
		{
			int num = 1;
			StoryFlowPlacementClip storyFlowPlacementClip = default;
			int num4 = default;
			List<CutsceneTrack> list2 = default;
			int num2 = default;
			int num3 = default;
			CutsceneGroup cutsceneGroup = default;
			List<CutsceneGroup> groups = default;
			object obj2 = default;
			List<ActionClip> list = default;
			StoryFlowPlacementTrack storyFlowPlacementTrack = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 20:
					if (((Behaviour)(storyFlowPlacementClip)).enabled)
					{
						num = 2;
						continue;
					}
					goto IL_0224;
				case 17:
					if (num4 >= list2.Count)
					{
						goto IL_0099;
					}
					num = 10;
					continue;
				case 0:
					num2 = 0;
					goto IL_01e6;
				case 7:
					num4 += 1;
					goto IL_016a;
				case 5:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01c8;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01e6;
				case 9:
					num4 = 0;
					goto IL_016a;
				case 8:
					obj = ((CutsceneGroup)(cutsceneGroup)).tracks;
					break;
				case 2:
					if (((StoryFlowConfigurableAssetRef<StoryFlowSequencer.StoryFlowPlacementPreset>)(storyFlowPlacementClip.placementPresetRef)).isConfigured)
					{
						num = 3;
						continue;
					}
					goto IL_0224;
				default:
					groups = cutscene.groups;
					if (groups == null)
					{
						return;
					}
					num = 19;
					continue;
				case 14:
					list2 = (List<CutsceneTrack>)obj2;
					if (list2 != null)
					{
						num = 9;
						continue;
					}
					goto IL_0099;
				case 11:
					if (num2 < list.Count)
					{
						num = 16;
						continue;
					}
					goto IL_00a5;
				case 13:
					if (((CutsceneTrack)(storyFlowPlacementTrack)).isTrackActive)
					{
						num = 15;
						continue;
					}
					goto IL_00a5;
				case 12:
					if (!((CutsceneGroup)(cutsceneGroup)).isActive)
					{
						goto IL_02aa;
					}
					num = 8;
					continue;
				case 19:
					num3 = 0;
					goto IL_01c8;
				case 4:
					cutsceneGroup = groups[num3];
					if ((UnityEngine.Object)(cutsceneGroup) != (UnityEngine.Object)(null))
					{
						num = 12;
						continue;
					}
					goto IL_02aa;
				case 18:
					if (num3 < groups.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 10:
					storyFlowPlacementTrack = list2[num4] as StoryFlowPlacementTrack;
					if ((object)storyFlowPlacementTrack != null)
					{
						num = 13;
						continue;
					}
					goto IL_00a5;
				case 15:
					list = ((CutsceneTrack)(storyFlowPlacementTrack)).clips;
					if (list != null)
					{
						num = 0;
						continue;
					}
					goto IL_00a5;
				case 3:
					visit(storyFlowPlacementClip);
					goto IL_0224;
				case 16:
					{
						storyFlowPlacementClip = list[num2] as StoryFlowPlacementClip;
						if (!(UnityEngine.Object)(storyFlowPlacementClip) == (UnityEngine.Object)(null))
						{
							num = 20;
							continue;
						}
						goto IL_0224;
					}
					IL_01c8:
					num = 18;
					continue;
					IL_016a:
					num = 17;
					continue;
					IL_02aa:
					obj = null;
					break;
					IL_01e6:
					num = 11;
					continue;
					IL_00a5:
					num = 7;
					continue;
					IL_0099:
					num = 5;
					continue;
					IL_0224:
					num = 6;
					continue;
				}
				obj2 = obj;
				num = 14;
			}
		}

		private unsafe static StoryFlowSegmentStationIdentity BuildIdentity(StoryFlowSequencer.StoryFlowPlacementPreset preset, string sceneAnchorName)
		{
			int num = 3;
			StoryFlowSceneManager.StoryFlowSceneAnchorEntry storyFlowSceneAnchorEntry = default;
			object obj = default;
			IReadOnlyList<StoryFlowSceneManager.StoryFlowSceneAnchorEntry> readOnlyList = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = (string.IsNullOrEmpty(sceneAnchorName) ? 9 : 2);
					break;
				case 10:
				{
					Transform transform = storyFlowSceneAnchorEntry.transform;
					int hasAnchorWorldPose = 1;
					UnityEngine.SceneManagement.Scene scene = ((GameObject)(((UnityEngine.Component)(transform)).gameObject)).scene;
					return new StoryFlowSegmentStationIdentity(preset, sceneAnchorName, (byte)hasAnchorWorldPose != 0, ((UnityEngine.SceneManagement.Scene*)((nint)(&scene)))->name, ((Transform)(transform)).position);
				}
				case 9:
					return new StoryFlowSegmentStationIdentity(preset, sceneAnchorName, (byte)(0) != 0, null, Vector3.zero);
				case 2:
					obj = StoryFlowSceneManager.sceneAnchorProvider?.Invoke();
					num = 4;
					break;
				case 8:
					storyFlowSceneAnchorEntry = readOnlyList[num2];
					if (!(UnityEngine.Object)(storyFlowSceneAnchorEntry.transform) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00c9;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0183;
				case 0:
					if (string.Equals(storyFlowSceneAnchorEntry.name, sceneAnchorName, (StringComparison)(4)))
					{
						num = 10;
						break;
					}
					goto IL_00c9;
				case 5:
					if (num2 >= readOnlyList.Count)
					{
						goto IL_010b;
					}
					num = 8;
					break;
				case 4:
					readOnlyList = (IReadOnlyList<StoryFlowSceneManager.StoryFlowSceneAnchorEntry>)obj;
					if (readOnlyList != null)
					{
						num = 1;
						break;
					}
					goto IL_010b;
				case 6:
					num2 += 1;
					goto IL_0183;
				case 7:
					{
						return new StoryFlowSegmentStationIdentity(preset, sceneAnchorName, (byte)(0) != 0, null, Vector3.zero);
					}
					IL_010b:
					num = 7;
					break;
					IL_0183:
					num = 5;
					break;
					IL_00c9:
					num = 6;
					break;
				}
			}
		}
	}
}
