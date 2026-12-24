namespace VGame.YIUI.DormStory
{
	[FriendOf(typeof(YIUI_DormStoryComponent))]
	public static class YIUI_DormStoryComponentSystem
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct PersonalStorySequenceComparer : IComparer<cfg.ip_character.CCharacterPersonalStory>
		{
			public int Compare(cfg.ip_character.CCharacterPersonalStory x, cfg.ip_character.CCharacterPersonalStory y)
			{
				return ((cfg.ip_character.CCharacterPersonalStory)(x)).Sequence.CompareTo(((cfg.ip_character.CCharacterPersonalStory)(y)).Sequence);
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		private struct MemoryFragBasicComparer : IComparer<MemoryFragDisplayData>
		{
			public int Compare(MemoryFragDisplayData x, MemoryFragDisplayData y)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = x.StoryId.CompareTo(y.StoryId);
						if (num2 != 0)
						{
							return num2;
						}
						break;
					}
					case 1:
						return x.SortOrder.CompareTo(y.SortOrder);
					}
					num = 1;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			public PlotRecapComponent plotRecap;

			internal unsafe HashSet<int> <GetMemoryFragReadNodesGetter>b__0(int storyId)
			{
				switch (0)
				{
				default:
				{
					HashSet<int> result = default;
					if (!((PlotRecapComponent)(plotRecap)).TryGetCachedReadNodes((storyId), out result))
					{
						return null;
					}
					return result;
				}
				}
			}
		}

		public const int MemoryFragFilterAllScript = -1;

		public const int MemoryFragFilterOtherScript = -2;

		public static void BuildDisplayList(this YIUI_DormStoryComponent self, cfg.ip_character.IPCharacterEnum ip, IPCharacterData ipData, List<PersonalStoryDisplayData> result)
		{
			int num = 9;
			List<PersonalStoryDisplayData> list6 = default;
			PersonalStoryDisplayData personalStoryDisplayData9 = default;
			PersonalStoryDisplayData personalStoryDisplayData10 = default;
			object serverTaskItems = default;
			PersonalStoryItemData personalStoryItemData = default;
			cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory = default;
			int num5 = default;
			List<cfg.ip_character.CCharacterPersonalStory> list8 = default;
			List<PersonalStoryDisplayData> list4 = default;
			PersonalStoryDisplayData personalStoryDisplayData8 = default;
			PersonalStoryDisplayData personalStoryDisplayData7 = default;
			List<PersonalStoryDisplayData> list3 = default;
			PersonalStoryDisplayData personalStoryDisplayData5 = default;
			PersonalStoryDisplayData personalStoryDisplayData6 = default;
			object lockedTitle = default;
			CBasic cBasic = default;
			EnumVtuberPersonalStoryType enumVtuberPersonalStoryType = default;
			int num7 = default;
			bool flag = default;
			List<PersonalStoryDisplayData> list = default;
			PersonalStoryDisplayData personalStoryDisplayData3 = default;
			PersonalStoryDisplayData personalStoryDisplayData2 = default;
			CPlotProgress cPlotProgress = default;
			int num3 = default;
			while (true)
			{
				int num4;
				List<PersonalStoryDisplayData> list9;
				PersonalStoryDisplayData personalStoryDisplayData13;
				PersonalStoryDisplayData personalStoryDisplayData14;
				object obj;
				int num6;
				List<PersonalStoryDisplayData> list7;
				PersonalStoryDisplayData personalStoryDisplayData11;
				PersonalStoryDisplayData personalStoryDisplayData12;
				string text;
				switch (num)
				{
				case 14:
				{
					List<PersonalStoryDisplayData> list5 = list6;
					PersonalStoryDisplayData item = personalStoryDisplayData9;
					personalStoryDisplayData10.ServerTaskItems = (List<PersonalStoryTaskItemData>)serverTaskItems;
					list5.Add(item);
					goto IL_0195;
				}
				case 7:
					personalStoryItemData = YIUI_DormStoryComponentSystem.FindPersonalStory((IPCharacterData)(ipData), (((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID));
					if (personalStoryItemData != null)
					{
						num4 = (int)personalStoryItemData.Status;
						goto IL_03d5;
					}
					num = 11;
					continue;
				case 3:
					if (num5 >= list8.Count)
					{
						return;
					}
					num = 8;
					continue;
				case 15:
					list9 = list4;
					personalStoryDisplayData13 = personalStoryDisplayData8;
					personalStoryDisplayData14 = personalStoryDisplayData7;
					obj = personalStoryItemData.TaskItemList;
					break;
				case 5:
				{
					List<PersonalStoryDisplayData> list2 = list3;
					PersonalStoryDisplayData personalStoryDisplayData4 = personalStoryDisplayData5;
					personalStoryDisplayData6.LockedTitle = (string)lockedTitle;
					personalStoryDisplayData4.LockedText = Lang.GetText((((CBasic)(cBasic)).LockedText), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					personalStoryDisplayData4.StoryDes = Lang.GetText((((CBasic)(cBasic)).StoryDes), (((byte)(0))) != 0);
					personalStoryDisplayData4.ArchiveStoryId = ((CBasic)(cBasic)).StoryID;
					if (personalStoryItemData == null)
					{
						personalStoryDisplayData7 = personalStoryDisplayData4;
						personalStoryDisplayData8 = personalStoryDisplayData4;
						list4 = list2;
						num = 17;
					}
					else
					{
						personalStoryDisplayData7 = personalStoryDisplayData4;
						personalStoryDisplayData8 = personalStoryDisplayData4;
						list4 = list2;
						num = 15;
					}
					continue;
				}
				case 12:
					num6 = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).Sequence;
					goto IL_03e3;
				case 6:
					enumVtuberPersonalStoryType = (EnumVtuberPersonalStoryType)num7;
					if (enumVtuberPersonalStoryType == (EnumVtuberPersonalStoryType)2)
					{
						goto IL_0097;
					}
					if (!flag)
					{
						num = 13;
						continue;
					}
					goto IL_0195;
				case 2:
					num5 += 1;
					goto IL_03b1;
				case 4:
					list7 = list;
					personalStoryDisplayData11 = personalStoryDisplayData3;
					personalStoryDisplayData12 = personalStoryDisplayData2;
					text = string.Empty;
					goto IL_0415;
				case 10:
					num6 = ExprUtility.Add((num5), (1));
					goto IL_03e3;
				default:
					result.Clear();
					cPlotProgress = YIUI_DormStoryComponentSystem.FindPersonalStoryPlot((cfg.ip_character.IPCharacterEnum)((int)ip));
					list8 = YIUI_DormStoryComponentSystem.GetPersonalStoryConfigs((cfg.ip_character.IPCharacterEnum)((int)ip));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03b1;
				case 17:
					list9 = list4;
					personalStoryDisplayData13 = personalStoryDisplayData8;
					personalStoryDisplayData14 = personalStoryDisplayData7;
					obj = null;
					break;
				case 0:
					num = ((((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).Sequence <= 0) ? 10 : 12);
					continue;
				case 8:
					cCharacterPersonalStory = list8[num5];
					cBasic = YIUI_DormStoryComponentSystem.FindPersonalStoryBasic((cfg.ip_character.IPCharacterEnum)((int)ip), (((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID));
					if (cBasic != null)
					{
						num = 7;
						continue;
					}
					goto IL_0195;
				case 16:
					list7 = list;
					personalStoryDisplayData11 = personalStoryDisplayData3;
					personalStoryDisplayData12 = personalStoryDisplayData2;
					text = Lang.GetText((((CBasic)(cBasic)).LockedTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0415;
				case 11:
					num4 = 0;
					goto IL_03d5;
				case 1:
				{
					int num2 = num3;
					PersonalStoryDisplayData personalStoryDisplayData = new PersonalStoryDisplayData
					{
						StoryId = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).StoryID,
						ConfigTaskId = ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).TaskID,
						PlotTaskId = YIUI_DormStoryComponentSystem.GetPlotTaskId((CPlotProgress)(cPlotProgress), (num2)),
						IP = ip,
						Status = enumVtuberPersonalStoryType,
						StoryTitle = Lang.GetText((((CBasic)(cBasic)).StoryTitle), (((byte)(0))) != 0),
						Icon = ((CBasic)(cBasic)).Icon
					};
					if (((CBasic)(cBasic)).LockedTitle <= ExprUtility.Multiply((-1691519837), (0)))
					{
						personalStoryDisplayData2 = personalStoryDisplayData;
						personalStoryDisplayData3 = personalStoryDisplayData;
						list = result;
						num = 4;
					}
					else
					{
						personalStoryDisplayData2 = personalStoryDisplayData;
						personalStoryDisplayData3 = personalStoryDisplayData;
						list = result;
						num = 16;
					}
					continue;
				}
				case 13:
					{
						flag = (byte)(1) != 0;
						goto IL_0097;
					}
					IL_0195:
					num = 2;
					continue;
					IL_0415:
					lockedTitle = text;
					personalStoryDisplayData6 = personalStoryDisplayData12;
					personalStoryDisplayData5 = personalStoryDisplayData11;
					list3 = list7;
					num = 5;
					continue;
					IL_03b1:
					num = 3;
					continue;
					IL_03d5:
					num7 = num4;
					num = 6;
					continue;
					IL_0097:
					num = 0;
					continue;
					IL_03e3:
					num3 = num6;
					num = 1;
					continue;
				}
				serverTaskItems = obj;
				personalStoryDisplayData10 = personalStoryDisplayData14;
				personalStoryDisplayData9 = personalStoryDisplayData13;
				list6 = list9;
				num = 14;
			}
		}

		public static void BuildMemoryFragDisplayList(this YIUI_DormStoryComponent self, cfg.ip_character.IPCharacterEnum ip, List<TagType> memoryTags, int filterScriptId, Dictionary<int, bool> storyStatusMap, bool unlockedOnly, List<MemoryFragDisplayData> result, bool expandBranches = false, Func<int, HashSet<int>> getReadNodes = null)
		{
			switch (0)
			{
			}
			result.Clear();
			List<CBasic>.Enumerator enumerator = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).DataList.GetEnumerator();
			try
			{
				CBasic current = default;
				bool flag = default;
				while (true)
				{
					IL_01d2:
					int num = 2;
					while (true)
					{
						switch (num)
						{
						case 4:
							if (YIUI_DormStoryComponentSystem.ContainsAnyTag((List<TagType>)(((CBasic)(current)).TagList), (List<TagType>)(memoryTags)))
							{
								num = 6;
								continue;
							}
							break;
						case 5:
							flag = YIUI_DormStoryComponentSystem.IsStoryUnlocked((Dictionary<int, bool>)(storyStatusMap), (((CBasic)(current)).StoryID));
							if (unlockedOnly && !flag)
							{
								break;
							}
							if (expandBranches)
							{
								num = 0;
								continue;
							}
							goto IL_0144;
						case 1:
							result.Add(new MemoryFragDisplayData
							{
								StoryId = ((CBasic)(current)).StoryID,
								StoryTitle = ((CBasic)(current)).StoryTitle,
								StoryDes = ((CBasic)(current)).StoryDes,
								Icon = ((CBasic)(current)).Icon,
								LockedTitle = ((CBasic)(current)).LockedTitle,
								LockedText = ((CBasic)(current)).LockedText,
								Unlocked = flag
							});
							break;
						case 6:
							if (YIUI_DormStoryComponentSystem.MatchScriptFilter((((CBasic)(current)).ScriptID), (filterScriptId)))
							{
								num = 5;
								continue;
							}
							break;
						case 0:
							if (YIUI_DormStoryComponentSystem.AddBranchItems((CBasic)(current), ((flag ? ((byte)1) : ((byte)0))) != 0, ((unlockedOnly ? ((byte)1) : ((byte)0))) != 0, (List<MemoryFragDisplayData>)(result), (Func<int, HashSet<int>>)(getReadNodes)))
							{
								break;
							}
							goto IL_0144;
						case 2:
							if (enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							goto end_IL_0054;
						default:
							{
								current = enumerator.Current;
								if (YIUI_DormStoryComponentSystem.ContainsIp((List<cfg.ip_character.IPCharacterEnum>)(((CBasic)(current)).IpIds), (cfg.ip_character.IPCharacterEnum)((int)ip)))
								{
									num = 4;
									continue;
								}
								break;
							}
							IL_0144:
							num = 1;
							continue;
						}
						goto IL_01d2;
						continue;
						end_IL_0054:
						break;
					}
					break;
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
			switch (0)
			{
			}
			result.Sort(default(MemoryFragBasicComparer));
		}

		private static bool AddBranchItems(CBasic basic, bool unlocked, bool unlockedOnly, List<MemoryFragDisplayData> result, Func<int, HashSet<int>> getReadNodes)
		{
			int num = 13;
			BranchItem branchItem = default;
			List<MemoryFragDisplayData> list11 = default;
			MemoryFragDisplayData memoryFragDisplayData20 = default;
			MemoryFragDisplayData memoryFragDisplayData19 = default;
			List<MemoryFragDisplayData> list15 = default;
			MemoryFragDisplayData memoryFragDisplayData25 = default;
			MemoryFragDisplayData memoryFragDisplayData26 = default;
			TBBranch tBBranch = default;
			CBranch cBranch2 = default;
			bool result2 = default;
			bool flag2 = default;
			bool flag = default;
			int num5 = default;
			List<MemoryFragDisplayData> list = default;
			MemoryFragDisplayData memoryFragDisplayData3 = default;
			MemoryFragDisplayData memoryFragDisplayData2 = default;
			int num4 = default;
			List<BranchItem> list13 = default;
			HashSet<int> hashSet = default;
			List<MemoryFragDisplayData> list6 = default;
			MemoryFragDisplayData memoryFragDisplayData10 = default;
			MemoryFragDisplayData memoryFragDisplayData12 = default;
			List<MemoryFragDisplayData> list12 = default;
			MemoryFragDisplayData memoryFragDisplayData22 = default;
			MemoryFragDisplayData memoryFragDisplayData21 = default;
			int storyTitle = default;
			List<MemoryFragDisplayData> list18 = default;
			MemoryFragDisplayData memoryFragDisplayData30 = default;
			MemoryFragDisplayData memoryFragDisplayData32 = default;
			List<MemoryFragDisplayData> list20 = default;
			MemoryFragDisplayData memoryFragDisplayData34 = default;
			MemoryFragDisplayData memoryFragDisplayData35 = default;
			int lockedTitle = default;
			object obj3 = default;
			object obj4 = default;
			List<MemoryFragDisplayData> list10 = default;
			MemoryFragDisplayData memoryFragDisplayData17 = default;
			MemoryFragDisplayData memoryFragDisplayData18 = default;
			object icon = default;
			List<MemoryFragDisplayData> list8 = default;
			MemoryFragDisplayData memoryFragDisplayData14 = default;
			MemoryFragDisplayData memoryFragDisplayData15 = default;
			int storyDes = default;
			List<MemoryFragDisplayData> list4 = default;
			MemoryFragDisplayData memoryFragDisplayData7 = default;
			MemoryFragDisplayData memoryFragDisplayData8 = default;
			int lockedText = default;
			while (true)
			{
				object obj;
				List<MemoryFragDisplayData> list16;
				MemoryFragDisplayData memoryFragDisplayData27;
				MemoryFragDisplayData memoryFragDisplayData28;
				int num7;
				List<MemoryFragDisplayData> list14;
				MemoryFragDisplayData memoryFragDisplayData24;
				MemoryFragDisplayData memoryFragDisplayData23;
				int num6;
				List<MemoryFragDisplayData> list2;
				MemoryFragDisplayData memoryFragDisplayData4;
				MemoryFragDisplayData memoryFragDisplayData5;
				int num3;
				object obj2;
				int num2;
				List<MemoryFragDisplayData> list5;
				MemoryFragDisplayData memoryFragDisplayData9;
				MemoryFragDisplayData memoryFragDisplayData11;
				string text;
				List<MemoryFragDisplayData> list17;
				MemoryFragDisplayData memoryFragDisplayData29;
				MemoryFragDisplayData memoryFragDisplayData31;
				int num8;
				switch (num)
				{
				case 33:
					obj = null;
					goto IL_0578;
				case 34:
					if (((BranchItem)(branchItem)).NodeID != null)
					{
						num = 25;
						break;
					}
					goto IL_0245;
				case 3:
					list16 = list11;
					memoryFragDisplayData27 = memoryFragDisplayData20;
					memoryFragDisplayData28 = memoryFragDisplayData19;
					num7 = ((BranchItem)(branchItem)).LockedTitle;
					goto IL_066e;
				case 0:
					list14 = list15;
					memoryFragDisplayData24 = memoryFragDisplayData25;
					memoryFragDisplayData23 = memoryFragDisplayData26;
					num6 = ((CBasic)(basic)).StoryDes;
					goto IL_05fe;
				case 11:
				{
					CBranch cBranch = ((TBBranch)(tBBranch)).GetOrDefault((((CBasic)(basic)).StoryID));
					if (cBranch == null)
					{
						cBranch2 = cBranch;
						num = 31;
					}
					else
					{
						cBranch2 = cBranch;
						num = 14;
					}
					break;
				}
				case 31:
					obj = null;
					goto IL_0578;
				case 24:
					result2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					if (unlocked)
					{
						num = (flag2 ? 8 : 2);
					}
					else
					{
						num = 15;
					}
					break;
				case 6:
					list16 = list11;
					memoryFragDisplayData27 = memoryFragDisplayData20;
					memoryFragDisplayData28 = memoryFragDisplayData19;
					num7 = ((CBasic)(basic)).LockedTitle;
					goto IL_066e;
				case 35:
					flag = (byte)num5 != 0;
					if (!unlockedOnly || flag)
					{
						num = 21;
						break;
					}
					goto IL_0245;
				default:
				{
					TBBranch tBBranch2 = ((Tables)(CfgManager.tables)).TBBranch;
					if (tBBranch2 == null)
					{
						tBBranch = tBBranch2;
						num = 33;
					}
					else
					{
						tBBranch = tBBranch2;
						num = 11;
					}
					break;
				}
				case 10:
					list2 = list;
					memoryFragDisplayData4 = memoryFragDisplayData3;
					memoryFragDisplayData5 = memoryFragDisplayData2;
					num3 = ((BranchItem)(branchItem)).StoryTitle;
					goto IL_05c6;
				case 16:
					obj2 = getReadNodes(((CBasic)(basic)).StoryID);
					goto IL_0586;
				case 23:
					if (num4 < list13.Count)
					{
						num = 32;
						break;
					}
					return result2;
				case 8:
					num2 = (YIUI_DormStoryComponentSystem.IsBranchRead((BranchItem)(branchItem), (HashSet<int>)(hashSet)) ? 1 : 0);
					goto IL_0594;
				case 30:
					list5 = list6;
					memoryFragDisplayData9 = memoryFragDisplayData10;
					memoryFragDisplayData11 = memoryFragDisplayData12;
					text = ((CBasic)(basic)).Icon;
					goto IL_0636;
				case 12:
				{
					List<MemoryFragDisplayData> list21 = list12;
					MemoryFragDisplayData memoryFragDisplayData36 = memoryFragDisplayData22;
					memoryFragDisplayData21.StoryTitle = storyTitle;
					if (((BranchItem)(branchItem)).StoryDes <= 0)
					{
						memoryFragDisplayData26 = memoryFragDisplayData36;
						memoryFragDisplayData25 = memoryFragDisplayData36;
						list15 = list21;
						num = 0;
					}
					else
					{
						memoryFragDisplayData26 = memoryFragDisplayData36;
						memoryFragDisplayData25 = memoryFragDisplayData36;
						list15 = list21;
						num = 27;
					}
					break;
				}
				case 14:
					obj = ((CBranch)(cBranch2)).BranchItemList;
					goto IL_0578;
				case 2:
					num2 = 1;
					goto IL_0594;
				case 29:
					list17 = list18;
					memoryFragDisplayData29 = memoryFragDisplayData30;
					memoryFragDisplayData31 = memoryFragDisplayData32;
					num8 = ((BranchItem)(branchItem)).LockedText;
					goto IL_06a6;
				case 9:
				{
					List<MemoryFragDisplayData> list19 = list20;
					MemoryFragDisplayData memoryFragDisplayData33 = memoryFragDisplayData34;
					memoryFragDisplayData35.LockedTitle = lockedTitle;
					if (((BranchItem)(branchItem)).LockedText <= ExprUtility.Multiply((-1691519837), (0)))
					{
						memoryFragDisplayData32 = memoryFragDisplayData33;
						memoryFragDisplayData30 = memoryFragDisplayData33;
						list18 = list19;
						num = 19;
					}
					else
					{
						memoryFragDisplayData32 = memoryFragDisplayData33;
						memoryFragDisplayData30 = memoryFragDisplayData33;
						list18 = list19;
						num = 29;
					}
					break;
				}
				case 27:
					list14 = list15;
					memoryFragDisplayData24 = memoryFragDisplayData25;
					memoryFragDisplayData23 = memoryFragDisplayData26;
					num6 = ((BranchItem)(branchItem)).StoryDes;
					goto IL_05fe;
				case 19:
					list17 = list18;
					memoryFragDisplayData29 = memoryFragDisplayData30;
					memoryFragDisplayData31 = memoryFragDisplayData32;
					num8 = ((CBasic)(basic)).LockedText;
					goto IL_06a6;
				case 32:
					branchItem = list13[num4];
					if (branchItem != null)
					{
						num = 34;
						break;
					}
					goto IL_0245;
				case 20:
					hashSet = (HashSet<int>)obj3;
					flag2 = hashSet != null;
					result2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num4 = 0;
					goto IL_0173;
				case 26:
					if (list13.Count != 0)
					{
						if (unlocked)
						{
							if (getReadNodes != null)
							{
								num = 16;
								break;
							}
							obj2 = null;
						}
						else
						{
							obj2 = null;
						}
						goto IL_0586;
					}
					goto IL_0342;
				case 25:
					if (((BranchItem)(branchItem)).NodeID.Count != 0)
					{
						num = 24;
						break;
					}
					goto IL_0245;
				case 22:
					list13 = (List<BranchItem>)obj4;
					if (list13 != null)
					{
						num = 26;
						break;
					}
					goto IL_0342;
				case 1:
				{
					List<MemoryFragDisplayData> list9 = list10;
					MemoryFragDisplayData memoryFragDisplayData16 = memoryFragDisplayData17;
					memoryFragDisplayData18.Icon = (string)icon;
					if (((BranchItem)(branchItem)).LockedTitle <= 0)
					{
						memoryFragDisplayData19 = memoryFragDisplayData16;
						memoryFragDisplayData20 = memoryFragDisplayData16;
						list11 = list9;
						num = 6;
					}
					else
					{
						memoryFragDisplayData19 = memoryFragDisplayData16;
						memoryFragDisplayData20 = memoryFragDisplayData16;
						list11 = list9;
						num = 3;
					}
					break;
				}
				case 18:
				{
					List<MemoryFragDisplayData> list7 = list8;
					MemoryFragDisplayData memoryFragDisplayData13 = memoryFragDisplayData14;
					memoryFragDisplayData15.StoryDes = storyDes;
					if (!string.IsNullOrEmpty(((BranchItem)(branchItem)).Icon))
					{
						memoryFragDisplayData12 = memoryFragDisplayData13;
						memoryFragDisplayData10 = memoryFragDisplayData13;
						list6 = list7;
						num = 5;
					}
					else
					{
						memoryFragDisplayData12 = memoryFragDisplayData13;
						memoryFragDisplayData10 = memoryFragDisplayData13;
						list6 = list7;
						num = 30;
					}
					break;
				}
				case 7:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0173;
				case 5:
					list5 = list6;
					memoryFragDisplayData9 = memoryFragDisplayData10;
					memoryFragDisplayData11 = memoryFragDisplayData12;
					text = ((BranchItem)(branchItem)).Icon;
					goto IL_0636;
				case 17:
				{
					List<MemoryFragDisplayData> list3 = list4;
					MemoryFragDisplayData memoryFragDisplayData6 = memoryFragDisplayData7;
					memoryFragDisplayData8.LockedText = lockedText;
					memoryFragDisplayData6.Unlocked = flag;
					memoryFragDisplayData6.SortOrder = num4;
					list3.Add(memoryFragDisplayData6);
					goto IL_0245;
				}
				case 4:
					list2 = list;
					memoryFragDisplayData4 = memoryFragDisplayData3;
					memoryFragDisplayData5 = memoryFragDisplayData2;
					num3 = ((CBasic)(basic)).StoryTitle;
					goto IL_05c6;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num2 = 0;
					goto IL_0594;
				case 21:
					{
						MemoryFragDisplayData memoryFragDisplayData = new MemoryFragDisplayData
						{
							StoryId = ((CBasic)(basic)).StoryID,
							BranchId = ((BranchItem)(branchItem)).BranchID
						};
						if (((BranchItem)(branchItem)).StoryTitle <= 0)
						{
							memoryFragDisplayData2 = memoryFragDisplayData;
							memoryFragDisplayData3 = memoryFragDisplayData;
							list = result;
							num = 4;
						}
						else
						{
							memoryFragDisplayData2 = memoryFragDisplayData;
							memoryFragDisplayData3 = memoryFragDisplayData;
							list = result;
							num = 10;
						}
						break;
					}
					IL_0586:
					obj3 = obj2;
					num = 20;
					break;
					IL_05c6:
					storyTitle = num3;
					memoryFragDisplayData21 = memoryFragDisplayData5;
					memoryFragDisplayData22 = memoryFragDisplayData4;
					list12 = list2;
					num = 12;
					break;
					IL_0245:
					num = 7;
					break;
					IL_0342:
					num = 28;
					break;
					IL_05fe:
					storyDes = num6;
					memoryFragDisplayData15 = memoryFragDisplayData23;
					memoryFragDisplayData14 = memoryFragDisplayData24;
					list8 = list14;
					num = 18;
					break;
					IL_0173:
					num = 23;
					break;
					IL_06a6:
					lockedText = num8;
					memoryFragDisplayData8 = memoryFragDisplayData31;
					memoryFragDisplayData7 = memoryFragDisplayData29;
					list4 = list17;
					num = 17;
					break;
					IL_0578:
					obj4 = obj;
					num = 22;
					break;
					IL_066e:
					lockedTitle = num7;
					memoryFragDisplayData35 = memoryFragDisplayData28;
					memoryFragDisplayData34 = memoryFragDisplayData27;
					list20 = list16;
					num = 9;
					break;
					IL_0636:
					icon = text;
					memoryFragDisplayData18 = memoryFragDisplayData11;
					memoryFragDisplayData17 = memoryFragDisplayData9;
					list10 = list5;
					num = 1;
					break;
					IL_0594:
					num5 = num2;
					num = 35;
					break;
				}
			}
		}

		private static bool IsBranchRead(BranchItem branch, HashSet<int> readNodes)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = (((HashSet<int>)(readNodes)).Contains((((BranchItem)(branch)).NodeID[num2])) ? 5 : 4);
					break;
				case 4:
					return (byte)(0) != 0;
				default:
					num2 = 0;
					goto IL_006a;
				case 5:
					num2 += 1;
					goto IL_006a;
				case 1:
					num = ((num2 >= ((BranchItem)(branch)).NodeID.Count) ? 3 : 2);
					break;
				case 3:
					{
						return (byte)(1) != 0;
					}
					IL_006a:
					num = 1;
					break;
				}
			}
		}

		public static Func<int, HashSet<int>> GetMemoryFragReadNodesGetter()
		{
			int num = 4;
			<>c__DisplayClass4_0 obj5 = default;
			Scene scene = default;
			<>c__DisplayClass4_0 obj2 = default;
			object plotRecap = default;
			<>c__DisplayClass4_0 obj = default;
			while (true)
			{
				<>c__DisplayClass4_0 obj4;
				object obj3;
				switch (num)
				{
				case 1:
					obj4 = obj5;
					obj3 = ((Entity)(scene)).PlotRecapComp();
					goto IL_0080;
				case 2:
					obj4 = obj5;
					obj3 = null;
					goto IL_0080;
				case 3:
					obj2.plotRecap = (PlotRecapComponent)plotRecap;
					if (obj.plotRecap == null)
					{
						return null;
					}
					num = 0;
					continue;
				case 0:
					{
						return obj.<GetMemoryFragReadNodesGetter>b__0;
					}
					IL_0080:
					plotRecap = obj3;
					obj2 = obj4;
					num = 3;
					continue;
				}
				obj = new <>c__DisplayClass4_0();
				<>c__DisplayClass4_0 obj6 = obj;
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					obj5 = obj6;
					num = 2;
				}
				else
				{
					scene = clientScene;
					obj5 = obj6;
					num = 1;
				}
			}
		}

		public static CPlotProgress FindMemoryFragPlot(cfg.ip_character.IPCharacterEnum ip)
		{
			switch (0)
			{
			default:
			{
				List<CPlotProgress>.Enumerator enumerator = ((TBPlotProgress)(((Tables)(CfgManager.tables)).TBPlotProgress)).DataList.GetEnumerator();
				try
				{
					ModuleDorm moduleDorm = default;
					CPlotProgress current = default;
					while (true)
					{
						IL_0070:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (((ModuleDorm)(moduleDorm)).DormNavigation == (DormNavigation)3)
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								if (((ModuleDorm)(moduleDorm)).IpId == ip)
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								moduleDorm = ((CPlotProgress)(current)).ModuleSystem as ModuleDorm;
								if (moduleDorm != null)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								return current;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								goto end_IL_004a;
							}
							goto IL_0070;
							continue;
							end_IL_004a:
							break;
						}
						break;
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
				return null;
			}
			}
		}

		public static void CollectMemoryFragScriptIds(this YIUI_DormStoryComponent self, cfg.ip_character.IPCharacterEnum ip, List<TagType> memoryTags, List<int> result)
		{
			switch (0)
			{
			}
			result.Clear();
			List<CBasic>.Enumerator enumerator = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).DataList.GetEnumerator();
			try
			{
				CBasic current = default;
				while (true)
				{
					IL_00b4:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 5:
							result.Add(((CBasic)(current)).ScriptID);
							break;
						default:
							current = enumerator.Current;
							if (YIUI_DormStoryComponentSystem.ContainsIp((List<cfg.ip_character.IPCharacterEnum>)(((CBasic)(current)).IpIds), (cfg.ip_character.IPCharacterEnum)((int)ip)))
							{
								num = 0;
								continue;
							}
							break;
						case 0:
							if (YIUI_DormStoryComponentSystem.ContainsAnyTag((List<TagType>)(((CBasic)(current)).TagList), (List<TagType>)(memoryTags)))
							{
								num = 4;
								continue;
							}
							break;
						case 1:
							if (!enumerator.MoveNext())
							{
								goto end_IL_004f;
							}
							num = 3;
							continue;
						case 2:
							if (!YIUI_DormStoryComponentSystem.ContainsScriptId((List<int>)(result), (((CBasic)(current)).ScriptID)))
							{
								num = 5;
								continue;
							}
							break;
						case 4:
							if (((CBasic)(current)).ScriptID > 0)
							{
								num = 2;
								continue;
							}
							break;
						}
						goto IL_00b4;
						continue;
						end_IL_004f:
						break;
					}
					break;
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
			switch (0)
			{
			}
			result.Sort();
		}

		private static bool MatchScriptFilter(int scriptId, int filterScriptId)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					return scriptId == ExprUtility.Multiply((-1691519837), (0));
				case 1:
					num = ((filterScriptId != -2) ? 4 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					num = ((filterScriptId == -1) ? 2 : 1);
					break;
				case 4:
					return scriptId == filterScriptId;
				}
			}
		}

		private static bool ContainsScriptId(List<int> scriptIds, int scriptId)
		{
			int num = ((scriptIds != null) ? 1 : 4);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((num2 < scriptIds.Count) ? 0 : 5);
					break;
				case 0:
					num = ((scriptIds[num2] == scriptId) ? 2 : 6);
					break;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0064;
				case 1:
					num2 = 0;
					goto IL_0064;
				default:
					return (byte)(0) != 0;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0064:
					num = 3;
					break;
				}
			}
		}

		private static bool ContainsAnyTag(List<TagType> tagList, List<TagType> memoryTags)
		{
			int num = ((tagList != null && memoryTags != null) ? 9 : 7);
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num = ((num3 < memoryTags.Count) ? 5 : 1);
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0142;
				case 5:
					num2 = 0;
					goto IL_0142;
				case 2:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0137;
				case 0:
					num = ((tagList[num2] == memoryTags[num3]) ? 4 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num3 = 0;
					goto IL_0137;
				case 8:
					num = ((num2 < tagList.Count) ? 0 : 2);
					break;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0142:
					num = 8;
					break;
					IL_0137:
					num = 3;
					break;
				}
			}
		}

		private static bool IsStoryUnlocked(Dictionary<int, bool> storyStatusMap, int storyId)
		{
			bool value;
			return ((storyStatusMap != null) ? 0 : 1) switch
			{
				0 => storyStatusMap.TryGetValue(storyId, out value) & value, 
				_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
			};
		}

		public static IPCharacterData GetIPCharacterData(this YIUI_DormStoryComponent self, CharacterComponent character, cfg.ip_character.IPCharacterEnum ip)
		{
			object obj = character?.IPCharacters;
			int num2 = default;
						goto __obf_state_698_default;
			__obf_state_698_2:
				if (num2 < character.IPCharacters.Count)
				{
					goto __obf_state_698_1;
				}
				return null;
			__obf_state_698_3:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_008d;
			__obf_state_698_4:
				num2 = 0;
				goto IL_008d;
			__obf_state_698_default:
				if (obj == null)
				{
					return null;
				}
				goto __obf_state_698_4;
			__obf_state_698_1:
				{
					IPCharacterData iPCharacterData = character.IPCharacters[num2];
					if (iPCharacterData.IP != ip)
					{
						goto __obf_state_698_3;
					}
					return iPCharacterData;
				}
			IL_008d:
				goto __obf_state_698_2;


		}

		private static PersonalStoryItemData FindPersonalStory(IPCharacterData ipData, int storyId)
		{
			object obj = ipData?.PersonalStoryList;
			int num2 = default;
						goto __obf_state_699_default;
			__obf_state_699_2:
				{
					PersonalStoryItemData personalStoryItemData = ipData.PersonalStoryList[num2];
					if (personalStoryItemData.StoryId == storyId)
					{
						return personalStoryItemData;
					}
					goto __obf_state_699_4;
				}
			__obf_state_699_4:
				num2 += 1;
				goto IL_0090;
			__obf_state_699_1:
				if (num2 < ipData.PersonalStoryList.Count)
				{
					goto __obf_state_699_2;
				}
				return null;
			__obf_state_699_default:
				if (obj != null)
				{
					goto __obf_state_699_3;
				}
				return null;
			__obf_state_699_3:
				{
					num2 = 0;
					goto IL_0090;
				}
			IL_0090:
				goto __obf_state_699_1;


		}

		private static List<cfg.ip_character.CCharacterPersonalStory> GetPersonalStoryConfigs(cfg.ip_character.IPCharacterEnum ip)
		{
			switch (0)
			{
			default:
			{
				List<cfg.ip_character.CCharacterPersonalStory> list = new List<cfg.ip_character.CCharacterPersonalStory>();
				List<cfg.ip_character.CCharacterPersonalStory>.Enumerator enumerator = ((cfg.ip_character.TbCharacterPersonalStory)(((Tables)(CfgManager.tables)).TbCharacterPersonalStory)).DataList.GetEnumerator();
				try
				{
					cfg.ip_character.CCharacterPersonalStory current = default;
					while (true)
					{
						IL_0088:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								list.Add(current);
								break;
							default:
								current = enumerator.Current;
								if (((cfg.ip_character.CCharacterPersonalStory)(current)).IPID == ip)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0050;
								}
								num = 1;
								continue;
							}
							goto IL_0088;
							continue;
							end_IL_0050:
							break;
						}
						break;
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
				switch (0)
				{
				default:
					list.Sort(default(PersonalStorySequenceComparer));
					return list;
				}
			}
			}
		}

		private static CBasic FindPersonalStoryBasic(cfg.ip_character.IPCharacterEnum ip, int storyId)
		{
			switch (0)
			{
			default:
			{
				List<CBasic>.Enumerator enumerator = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).DataList.GetEnumerator();
				try
				{
					CBasic current = default;
					while (true)
					{
						IL_00e0:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (YIUI_DormStoryComponentSystem.ContainsIp((List<cfg.ip_character.IPCharacterEnum>)(((CBasic)(current)).IpIds), (cfg.ip_character.IPCharacterEnum)((int)ip)))
								{
									num = 4;
									continue;
								}
								break;
							case 4:
								if (YIUI_DormStoryComponentSystem.ContainsPersonalStoryTag((List<TagType>)(((CBasic)(current)).TagList)))
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (((CBasic)(current)).StoryID == storyId)
								{
									num = 3;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0046;
							case 0:
								return current;
							}
							goto IL_00e0;
							continue;
							end_IL_0046:
							break;
						}
						break;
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
				return null;
			}
			}
		}

		private static bool ContainsIp(List<cfg.ip_character.IPCharacterEnum> ipIds, cfg.ip_character.IPCharacterEnum ip)
		{
			int num = ((ipIds == null) ? 2 : 4);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 >= ipIds.Count) ? 5 : 1);
					break;
				case 1:
					num = ((ipIds[num2] == ip) ? 6 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006d;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006d;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_006d:
					num = 0;
					break;
				}
			}
		}

		private static bool ContainsPersonalStoryTag(List<TagType> tagList)
		{
			int num = ((tagList != null) ? 4 : 2);
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0046;
				case 6:
					num = ((tagList[num2] == (TagType)(1)) ? 0 : 3);
					break;
				case 5:
					num = ((num2 >= tagList.Count) ? 1 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num2 = 0;
					goto IL_0046;
				case 1:
					{
						return (byte)(0) != 0;
					}
					IL_0046:
					num = 5;
					break;
				}
			}
		}

		private static CPlotProgress FindPersonalStoryPlot(cfg.ip_character.IPCharacterEnum ip)
		{
			switch (0)
			{
			default:
			{
				List<CPlotProgress>.Enumerator enumerator = ((TBPlotProgress)(((Tables)(CfgManager.tables)).TBPlotProgress)).DataList.GetEnumerator();
				try
				{
					CPlotProgress current = default;
					ModuleDorm moduleDorm = default;
					while (true)
					{
						IL_00b3:
						int num = 4;
						while (true)
						{
							switch (num)
							{
							case 4:
								if (!enumerator.MoveNext())
								{
									goto end_IL_004a;
								}
								num = 3;
								continue;
							case 0:
								return current;
							case 2:
								if (((ModuleDorm)(moduleDorm)).DormNavigation == (DormNavigation)ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 1;
									continue;
								}
								break;
							case 1:
								if (((ModuleDorm)(moduleDorm)).IpId == ip)
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								moduleDorm = ((CPlotProgress)(current)).ModuleSystem as ModuleDorm;
								if (moduleDorm != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							goto IL_00b3;
							continue;
							end_IL_004a:
							break;
						}
						break;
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
				return null;
			}
			}
		}

		private static int GetPlotTaskId(CPlotProgress plot, int progress)
		{
			object obj;
			if (plot == null)
			{
				obj = null;
				goto IL_012e;
			}
			int num = 5;
			goto IL_000b;
			IL_000b:
			ProgressTask progressTask = default;
			int num2 = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((ProgressTask)(progressTask)).TaskID;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0123;
				case 3:
					num2 = 0;
					goto IL_0123;
				case 2:
					num = ((num2 >= ((CPlotProgress)(plot)).ProgressTask.Count) ? 1 : 0);
					continue;
				case 6:
					return 0;
				case 0:
					progressTask = ((CPlotProgress)(plot)).ProgressTask[num2];
					num = ((((ProgressTask)(progressTask)).Progress == progress) ? 4 : 8);
					continue;
				case 7:
					num = ((obj2 != null) ? 3 : 6);
					continue;
				case 1:
					{
						return 0;
					}
					IL_0123:
					num = 2;
					continue;
				}
				break;
			}
			obj = ((CPlotProgress)(plot)).ProgressTask;
			goto IL_012e;
			IL_012e:
			obj2 = obj;
			num = 7;
			goto IL_000b;
		}
	}
}
