namespace VGame.Function
{
	public static class ServerDataConverter
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Cfg.Cultivation.InquiryRewardBase, Cfg.Cultivation.InquiryRewardBase> <>9__14_0;

			public static Func<Cfg.CharacterExtraBuildData, int> <>9__17_0;

			public static Func<VGame.Battle.Model.CellBuff, Vector2_Int> <>9__17_1;

			public static Func<int, int> <>9__17_2;

			public static Func<Cfg.CharacterAttrData, int> <>9__19_0;

			public static Func<Cfg.CharacterAttrData, int> <>9__19_1;

			public static Func<Cfg.PSkillInfo, Vector2_Int> <>9__19_2;

			public static Func<Cfg.CharacterStyleInfo, VGame.Battle.Model.CharacterStyleInfo> <>9__19_3;

			public static Func<Cfg.CharacterStyleInfo, int> <>9__19_4;

			public static Func<CultivationStatusConditionBase, CultivationStatusConditionBase> <>9__51_0;

			public static Func<CultivationStatusConditionBase, CultivationStatusConditionBase> <>9__51_1;

			internal Cfg.Cultivation.InquiryRewardBase <GetCultivationInquiryBigStoryInfo>b__14_0(Cfg.Cultivation.InquiryRewardBase x)
			{
				return x;
			}

			internal int <GetTeamExtraBuildData>b__17_0(Cfg.CharacterExtraBuildData x)
			{
				return ((Cfg.CharacterExtraBuildData)(x)).Ipid;
			}

			internal Vector2_Int <GetTeamExtraBuildData>b__17_1(VGame.Battle.Model.CellBuff x)
			{
				return x.pos;
			}

			internal int <GetTeamExtraBuildData>b__17_2(int x)
			{
				return x;
			}

			internal int <GetCharacterExtraBuildData>b__19_0(Cfg.CharacterAttrData x)
			{
				return ((Cfg.CharacterAttrData)(x)).Value;
			}

			internal int <GetCharacterExtraBuildData>b__19_1(Cfg.CharacterAttrData x)
			{
				return ((Cfg.CharacterAttrData)(x)).Attr;
			}

			internal Vector2_Int <GetCharacterExtraBuildData>b__19_2(Cfg.PSkillInfo x)
			{
				return new Vector2_Int(((Cfg.PSkillInfo)(x)).Id, ((Cfg.PSkillInfo)(x)).Lv);
			}

			internal VGame.Battle.Model.CharacterStyleInfo <GetCharacterExtraBuildData>b__19_3(Cfg.CharacterStyleInfo x)
			{
				return new VGame.Battle.Model.CharacterStyleInfo(x);
			}

			internal int <GetCharacterExtraBuildData>b__19_4(Cfg.CharacterStyleInfo x)
			{
				return ((Cfg.CharacterStyleInfo)(x)).VtypeID;
			}

			internal CultivationStatusConditionBase <GetCultivationEffectData>b__51_0(CultivationStatusConditionBase x)
			{
				return x;
			}

			internal CultivationStatusConditionBase <GetCultivationEffectData>b__51_1(CultivationStatusConditionBase x)
			{
				return x;
			}
		}

		public static List<TClientData> ToList<TServerData, TClientData>(IEnumerable<TServerData> infos, Func<TServerData, TClientData> converter)
		{
			if (infos == null || converter == null)
			{
				return new List<TClientData>();
			}
			List<TClientData> list = new List<TClientData>();
			foreach (TServerData info in infos)
			{
				TClientData val = converter(info);
				if (val != null)
				{
					list.Add(val);
				}
			}
			return list;
		}

		public static KeyedList<TClientData, TKey> ToKeyedList<TServerData, TClientData, TKey>(IEnumerable<TServerData> infos, Func<TServerData, TClientData> converter, Func<TClientData, TKey> keySelector)
		{
			if (infos == null || converter == null)
			{
				return new KeyedList<TClientData, TKey>(keySelector, 0, null);
			}
			KeyedList<TClientData, TKey> keyedList = new KeyedList<TClientData, TKey>(keySelector, 0, null);
			foreach (TServerData info in infos)
			{
				TClientData val = converter(info);
				if (val != null)
				{
					keyedList.Add(val);
				}
			}
			return keyedList;
		}

		public static List<TClientData> ToSortedList<TServerData, TClientData>(IEnumerable<TServerData> infos, Func<TServerData, TClientData> converter, Comparer<TClientData> comparer)
		{
			List<TClientData> list = ToList(infos, converter);
			list.Sort(comparer);
			return list;
		}

		public static Dictionary<int, int> ToMap(IEnumerable<IntKV> infos)
		{
			if (infos == null)
			{
				return new Dictionary<int, int>();
			}
			switch (0)
			{
			default:
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				using IEnumerator<IntKV> enumerator = infos.GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							return dictionary;
						}
						break;
					}
					IntKV current = enumerator.Current;
					dictionary[((IntKV)(current)).Key] = ((IntKV)(current)).Value;
				}
			}
			}
		}

		public static Dictionary<TClientKey, TClientData> ToMap<TServerData, TClientData, TClientKey>(IEnumerable<TServerData> infos, Func<TServerData, TClientData> converter, Func<TServerData, TClientKey> keySelector)
		{
			if (infos == null || converter == null || keySelector == null)
			{
				return new Dictionary<TClientKey, TClientData>();
			}
			Dictionary<TClientKey, TClientData> dictionary = new Dictionary<TClientKey, TClientData>();
			foreach (TServerData info in infos)
			{
				TClientData val = converter(info);
				if (val != null)
				{
					TClientKey val2 = keySelector(info);
					if (val2 != null)
					{
						dictionary[val2] = val;
					}
				}
			}
			return dictionary;
		}

		public static Dictionary<TClientKey, TClientData> ToMap<TServerData, TClientData, TClientKey>(IEnumerable<TServerData> infos, Func<TServerData, TClientData> converter, Func<TClientData, TClientKey> keySelector)
		{
			if (infos == null || converter == null || keySelector == null)
			{
				return new Dictionary<TClientKey, TClientData>();
			}
			Dictionary<TClientKey, TClientData> dictionary = new Dictionary<TClientKey, TClientData>();
			foreach (TServerData info in infos)
			{
				TClientData val = converter(info);
				if (val != null)
				{
					TClientKey val2 = keySelector(val);
					if (val2 != null)
					{
						dictionary[val2] = val;
					}
				}
			}
			return dictionary;
		}

		public static Dictionary<TClientKey, ItemData> ToItemMap<TServerData, TClientKey>(IEnumerable<TServerData> infos, Func<TServerData, ItemData> converter, Func<ItemData, TClientKey> keySelector)
		{
			if (infos == null || converter == null || keySelector == null)
			{
				return new Dictionary<TClientKey, ItemData>();
			}
			Dictionary<TClientKey, ItemData> dictionary = new Dictionary<TClientKey, ItemData>();
			foreach (TServerData info in infos)
			{
				ItemData itemData = converter(info);
				if (itemData == null)
				{
					continue;
				}
				TClientKey val = keySelector(itemData);
				if (val != null)
				{
					if (!dictionary.TryGetValue(val, out var value))
					{
						dictionary[val] = itemData;
						continue;
					}
					ItemData itemData2 = value;
					((ItemData)(itemData2)).Count = (((ItemData)(itemData2)).Count + ((ItemData)(itemData)).Count);
				}
			}
			return dictionary;
		}

		public static Dictionary<TClientKey, List<TClientData>> ToMultiMap<TServerData, TClientData, TClientKey>(IEnumerable<TServerData> infos, Func<TServerData, TClientData> converter, Func<TServerData, TClientKey> keySelector)
		{
			if (infos == null || converter == null || keySelector == null)
			{
				return new Dictionary<TClientKey, List<TClientData>>();
			}
			Dictionary<TClientKey, List<TClientData>> dictionary = new Dictionary<TClientKey, List<TClientData>>();
			foreach (TServerData info in infos)
			{
				TClientData val = converter(info);
				if (val == null)
				{
					continue;
				}
				TClientKey val2 = keySelector(info);
				if (val2 != null)
				{
					if (!dictionary.ContainsKey(val2))
					{
						dictionary[val2] = new List<TClientData>();
					}
					dictionary[val2].Add(val);
				}
			}
			return dictionary;
		}

		public static Dictionary<TClientKey, List<TClientData>> ToMultiMap<TServerData, TClientData, TClientKey>(IEnumerable<TServerData> infos, Func<TServerData, TClientData> converter, Func<TClientData, TClientKey> keySelector)
		{
			if (infos == null || converter == null || keySelector == null)
			{
				return new Dictionary<TClientKey, List<TClientData>>();
			}
			Dictionary<TClientKey, List<TClientData>> dictionary = new Dictionary<TClientKey, List<TClientData>>();
			foreach (TServerData info in infos)
			{
				TClientData val = converter(info);
				if (val == null)
				{
					continue;
				}
				TClientKey val2 = keySelector(val);
				if (val2 != null)
				{
					if (!dictionary.ContainsKey(val2))
					{
						dictionary[val2] = new List<TClientData>();
					}
					dictionary[val2].Add(val);
				}
			}
			return dictionary;
		}

		public static NewbieGuideData ConvertToNewbieGuide(NewbieGuideMsg msg)
		{
			NewbieGuideData newbieGuideData = new NewbieGuideData();
			((NewbieGuideData)(newbieGuideData)).GuideID = (((NewbieGuideMsg)(msg)).GuideId);
			((NewbieGuideData)(newbieGuideData)).IsComplete = (((NewbieGuideMsg)(msg)).IsComplete);
			((NewbieGuideData)(newbieGuideData)).Step = (((NewbieGuideMsg)(msg)).Step);
			return newbieGuideData;
		}

		public static CultivationRatingData GetCultivationRatingData(PlayerCultivateScriptRatingMsg info)
		{
			if (info == null)
			{
				return new CultivationRatingData();
			}
			return 0 switch
			{
				_ => new CultivationRatingData
				{
					NameTextID = ((PlayerCultivateScriptRatingMsg)(info)).RatingGradeName,
					Level = ((PlayerCultivateScriptRatingMsg)(info)).ScriptRatingGrade,
					Score = ((PlayerCultivateScriptRatingMsg)(info)).ScriptRating,
					FansScore = ((PlayerCultivateScriptRatingMsg)(info)).FansScore,
					AttrScore = ((PlayerCultivateScriptRatingMsg)(info)).AttrScore,
					CardScore = ((PlayerCultivateScriptRatingMsg)(info)).CardScore,
					BattleWinScore = ((PlayerCultivateScriptRatingMsg)(info)).BattleWinScore,
					MvpScore = ((PlayerCultivateScriptRatingMsg)(info)).MvpScore,
					CurRecordCardNum = ((PlayerCultivateScriptRatingMsg)(info)).CurrentMaxNum,
					NextLevel = ((PlayerCultivateScriptRatingMsg)(info)).NextGradeId,
					NextGradeScoreLimit = ((PlayerCultivateScriptRatingMsg)(info)).NextGradeLimit,
					NextRecordCardNum = ((PlayerCultivateScriptRatingMsg)(info)).NextMaxNum,
					NextGradeNameTextID = ((PlayerCultivateScriptRatingMsg)(info)).NextGradeName,
					MaxStateGrade = ((PlayerCultivateScriptRatingMsg)(info)).MaxStateGrade
				}, 
			};
		}

		public static CultivationInquiryInfo GetCultivationInquiryInfo(ZoneCultivateInquiryInfo info)
		{
			if (info != null)
			{
				int num = 0;
				CultivationInquiryInfo cultivationInquiryInfo5 = default;
				CultivationInquiryInfo cultivationInquiryInfo7 = default;
				ZoneCultivateTaskInfo zoneCultivateTaskInfo = default;
				CultivationInquiryInfo cultivationInquiryInfo2 = default;
				CultivationInquiryInfo cultivationInquiryInfo3 = default;
				object obj = default;
				while (true)
				{
					CultivationInquiryInfo cultivationInquiryInfo4;
					CultivationInquiryInfo cultivationInquiryInfo6;
					object obj2;
					switch (num)
					{
					case 2:
						cultivationInquiryInfo4 = cultivationInquiryInfo5;
						cultivationInquiryInfo6 = cultivationInquiryInfo7;
						obj2 = ((ZoneCultivateTaskInfo)(zoneCultivateTaskInfo)).TaskDataList;
						goto IL_0071;
					case 3:
						cultivationInquiryInfo4 = cultivationInquiryInfo5;
						cultivationInquiryInfo6 = cultivationInquiryInfo7;
						obj2 = null;
						goto IL_0071;
					case 1:
						{
							CultivationInquiryInfo cultivationInquiryInfo = cultivationInquiryInfo2;
							cultivationInquiryInfo3.TaskList = ServerDataConverter.ToList((IEnumerable<ZoneCultivateTaskData>)(obj), (Func<ZoneCultivateTaskData, CultivationInvestigateTaskData>)(new Func<ZoneCultivateTaskData, CultivationInvestigateTaskData>(GetICultivationInvestigateTaskData)));
							cultivationInquiryInfo.StoryInfo = ServerDataConverter.GetCultivationInquiryStoryInfo((CultivateInquiryStoryInfo)(((ZoneCultivateInquiryInfo)(info)).InquiryStoryList));
							return cultivationInquiryInfo;
						}
						IL_0071:
						obj = obj2;
						cultivationInquiryInfo3 = cultivationInquiryInfo6;
						cultivationInquiryInfo2 = cultivationInquiryInfo4;
						num = 1;
						continue;
					}
					CultivationInquiryInfo cultivationInquiryInfo8 = new CultivationInquiryInfo();
					ZoneCultivateTaskInfo zoneCultivateTaskInfo2 = ((ZoneCultivateInquiryInfo)(info)).InquiryTaskList;
					if (zoneCultivateTaskInfo2 == null)
					{
						zoneCultivateTaskInfo = zoneCultivateTaskInfo2;
						cultivationInquiryInfo7 = cultivationInquiryInfo8;
						cultivationInquiryInfo5 = cultivationInquiryInfo8;
						num = 3;
					}
					else
					{
						zoneCultivateTaskInfo = zoneCultivateTaskInfo2;
						cultivationInquiryInfo7 = cultivationInquiryInfo8;
						cultivationInquiryInfo5 = cultivationInquiryInfo8;
						num = 2;
					}
				}
			}
			return null;
		}

		private static CultivationInvestigateTaskData GetICultivationInvestigateTaskData(ZoneCultivateTaskData info)
		{
			return new CultivationInvestigateTaskData
			{
				TaskID = ((ZoneCultivateTaskData)(info)).Id,
				Progress = ((ZoneCultivateTaskData)(info)).Progress,
				Complete = ((ZoneCultivateTaskData)(info)).Complete
			};
		}

		public static CultivationInquiryStoryInfo GetCultivationInquiryStoryInfo(CultivateInquiryStoryInfo info)
		{
			if (info == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => new CultivationInquiryStoryInfo
				{
					ScriptID = ((CultivateInquiryStoryInfo)(info)).ScriptId,
					BigStoryInfo = ServerDataConverter.ToList((IEnumerable<CultivateInquiryBigStoryInfo>)(((CultivateInquiryStoryInfo)(info)).BigStoryList), (Func<CultivateInquiryBigStoryInfo, CultivationInquiryBigStoryInfo>)(new Func<CultivateInquiryBigStoryInfo, CultivationInquiryBigStoryInfo>(GetCultivationInquiryBigStoryInfo)))
				}, 
			};
		}

		private static CultivationInquiryBigStoryInfo GetCultivationInquiryBigStoryInfo(CultivateInquiryBigStoryInfo info)
		{
			int num = 1;
			Func<Cfg.Cultivation.InquiryRewardBase, Cfg.Cultivation.InquiryRewardBase> func = default;
			RepeatedField<Cfg.Cultivation.InquiryRewardBase> repeatedField = default;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo3 = default;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo2 = default;
			while (true)
			{
				CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo4;
				CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo5;
				RepeatedField<Cfg.Cultivation.InquiryRewardBase> repeatedField2;
				Func<Cfg.Cultivation.InquiryRewardBase, Cfg.Cultivation.InquiryRewardBase> func2;
				switch (num)
				{
				default:
					cultivationInquiryBigStoryInfo4 = new CultivationInquiryBigStoryInfo
					{
						InquiryStoryID = ((CultivateInquiryBigStoryInfo)(info)).InquiryStoryId,
						Status = ((CultivateInquiryBigStoryInfo)(info)).InquiryStoryStatus
					};
					cultivationInquiryBigStoryInfo5 = cultivationInquiryBigStoryInfo4;
					repeatedField2 = ((CultivateInquiryBigStoryInfo)(info)).RewardList;
					func2 = <>c.<>9__14_0;
					if (func2 == null)
					{
						func = func2;
						repeatedField = repeatedField2;
						cultivationInquiryBigStoryInfo3 = cultivationInquiryBigStoryInfo5;
						cultivationInquiryBigStoryInfo2 = cultivationInquiryBigStoryInfo4;
						num = 0;
						break;
					}
					goto IL_008d;
				case 0:
					cultivationInquiryBigStoryInfo4 = cultivationInquiryBigStoryInfo2;
					cultivationInquiryBigStoryInfo5 = cultivationInquiryBigStoryInfo3;
					repeatedField2 = repeatedField;
					func2 = (<>c.<>9__14_0 = (Cfg.Cultivation.InquiryRewardBase x) => x);
					goto IL_008d;
				case 2:
					{
						CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = cultivationInquiryBigStoryInfo2;
						cultivationInquiryBigStoryInfo3.RewardList = ServerDataConverter.ToList((IEnumerable<Cfg.Cultivation.InquiryRewardBase>)(repeatedField), (Func<Cfg.Cultivation.InquiryRewardBase, Cfg.Cultivation.InquiryRewardBase>)(func));
						cultivationInquiryBigStoryInfo.StoryChapters = ServerDataConverter.ToList((IEnumerable<CultivateInquiryLittleStoryInfo>)(((CultivateInquiryBigStoryInfo)(info)).LittleStoryList), (Func<CultivateInquiryLittleStoryInfo, CultivationInquiryLittleStoryInfo>)(new Func<CultivateInquiryLittleStoryInfo, CultivationInquiryLittleStoryInfo>(GetCultivationInquiryLittleStoryInfo)));
						cultivationInquiryBigStoryInfo.CompletePrepositionStory = ((CultivateInquiryBigStoryInfo)(info)).CompletePrepositionStory;
						return cultivationInquiryBigStoryInfo;
					}
					IL_008d:
					func = func2;
					repeatedField = repeatedField2;
					cultivationInquiryBigStoryInfo3 = cultivationInquiryBigStoryInfo5;
					cultivationInquiryBigStoryInfo2 = cultivationInquiryBigStoryInfo4;
					num = 2;
					break;
				}
			}
		}

		private static CultivationInquiryLittleStoryInfo GetCultivationInquiryLittleStoryInfo(CultivateInquiryLittleStoryInfo info)
		{
			return new CultivationInquiryLittleStoryInfo
			{
				Complete = ((CultivateInquiryLittleStoryInfo)(info)).IsComplete,
				Status = ((CultivateInquiryLittleStoryInfo)(info)).StoryStatus,
				TimeLimit = ((CultivateInquiryLittleStoryInfo)(info)).TimeLimit,
				ChapterStoryID = ((CultivateInquiryLittleStoryInfo)(info)).LittleId,
				RemainTime = ((CultivateInquiryLittleStoryInfo)(info)).RemainTime
			};
		}

		public static TeamSaveData GetTeamSaveData(CellBoxInfoMsg info, bool bPlayer, ESaveDataSource dataSource = ESaveDataSource.Network)
		{
			if (info == null)
			{
				return null;
			}
			TeamSaveData teamSaveData2 = default;
						goto __obf_state_113_default;
			__obf_state_113_default:
				teamSaveData2 = new TeamSaveData();
				((TeamSaveData)(teamSaveData2)).GetDataFromServer((CellBoxInfoMsg)(info));
				if (bPlayer)
				{
					goto __obf_state_113_1;
				}
				goto IL_004e;
			__obf_state_113_1:
				teamSaveData2.dataSource = dataSource;
				goto IL_004e;
			__obf_state_113_0:
				{
					TeamSaveData teamSaveData = teamSaveData2;
					TraceRt.ViewEnter((168906330));
					ETTask<bool> eTTask = ((TeamSaveData)(teamSaveData)).Judgment((string)(""));
					TraceRt.ViewExit();
					((ETTask<bool>)(eTTask)).Coroutine();
					return teamSaveData2;
				}
			IL_004e:
				goto __obf_state_113_0;


		}

		public static VGame.Battle.Model.TeamExtraBuildData GetTeamExtraBuildData(Cfg.TeamExtraBuildData info)
		{
			int num;
			if (info != null)
			{
				num = 1;
				goto IL_000b;
			}
			object obj = null;
			goto IL_0203;
			IL_000b:
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData11 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData13 = default;
			RepeatedField<Cfg.CellBuff> repeatedField6 = default;
			Func<Cfg.CellBuff, VGame.Battle.Model.CellBuff> func8 = default;
			Func<VGame.Battle.Model.CellBuff, Vector2_Int> func10 = default;
			Func<int, int> func = default;
			RepeatedField<int> repeatedField = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData3 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData7 = default;
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData6 = default;
			RepeatedField<Cfg.CharacterExtraBuildData> repeatedField3 = default;
			Func<Cfg.CharacterExtraBuildData, VGame.Battle.Model.CharacterExtraBuildData> func5 = default;
			Func<Cfg.CharacterExtraBuildData, int> func4 = default;
			object obj2 = default;
			while (true)
			{
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData9;
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData8;
				RepeatedField<int> repeatedField4;
				Func<int, int> func6;
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData10;
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData12;
				RepeatedField<Cfg.CellBuff> repeatedField5;
				Func<Cfg.CellBuff, VGame.Battle.Model.CellBuff> func7;
				Func<VGame.Battle.Model.CellBuff, Vector2_Int> func9;
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData4;
				VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData5;
				RepeatedField<Cfg.CharacterExtraBuildData> repeatedField2;
				Func<Cfg.CharacterExtraBuildData, VGame.Battle.Model.CharacterExtraBuildData> func2;
				Func<Cfg.CharacterExtraBuildData, int> func3;
				switch (num)
				{
				case 7:
				{
					teamExtraBuildData9 = teamExtraBuildData11;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData14 = teamExtraBuildData13;
					Dictionary<Vector2_Int, VGame.Battle.Model.CellBuff> cellsData = ServerDataConverter.ToMap((IEnumerable<Cfg.CellBuff>)(repeatedField6), (Func<Cfg.CellBuff, VGame.Battle.Model.CellBuff>)(func8), (Func<VGame.Battle.Model.CellBuff, Vector2_Int>)(func10));
					TraceRt.ViewDirect((0x4AB2807E ^ 1444851595));
					teamExtraBuildData14.CellsData = cellsData;
					teamExtraBuildData8 = teamExtraBuildData9;
					repeatedField4 = ((Cfg.TeamExtraBuildData)(info)).ExtraFeatures;
					func6 = <>c.<>9__17_2;
					if (func6 == null)
					{
						func = func6;
						repeatedField = repeatedField4;
						teamExtraBuildData3 = teamExtraBuildData8;
						teamExtraBuildData = teamExtraBuildData9;
						num = 3;
						continue;
					}
					goto IL_0272;
				}
				case 5:
				{
					teamExtraBuildData10 = teamExtraBuildData7;
					teamExtraBuildData6.data = ServerDataConverter.ToMap((IEnumerable<Cfg.CharacterExtraBuildData>)(repeatedField3), (Func<Cfg.CharacterExtraBuildData, VGame.Battle.Model.CharacterExtraBuildData>)(func5), (Func<Cfg.CharacterExtraBuildData, int>)(func4));
					teamExtraBuildData10.fans = ((Cfg.TeamExtraBuildData)(info)).Fans;
					teamExtraBuildData10.teamName = ((Cfg.TeamExtraBuildData)(info)).TeamName;
					teamExtraBuildData10.teamIcon = ((Cfg.TeamExtraBuildData)(info)).TeamIcon;
					teamExtraBuildData10.rankNameTextID = ((Cfg.TeamExtraBuildData)(info)).RankNameTextID;
					teamExtraBuildData10.rankLevel = (cfg.Cultivation.EMemoryCardGradeType)((Cfg.TeamExtraBuildData)(info)).RankLevel;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData15 = teamExtraBuildData10;
					int score = ((Cfg.TeamExtraBuildData)(info)).Score;
					TraceRt.ViewDirect((68016014));
					teamExtraBuildData15.score = score;
					teamExtraBuildData12 = teamExtraBuildData10;
					repeatedField5 = ((Cfg.TeamExtraBuildData)(info)).CellsData;
					func7 = GetCellBuff;
					func9 = <>c.<>9__17_1;
					if (func9 == null)
					{
						func10 = func9;
						func8 = func7;
						repeatedField6 = repeatedField5;
						teamExtraBuildData13 = teamExtraBuildData12;
						teamExtraBuildData11 = teamExtraBuildData10;
						num = 8;
						continue;
					}
					goto IL_024a;
				}
				case 6:
					teamExtraBuildData4 = teamExtraBuildData7;
					teamExtraBuildData5 = teamExtraBuildData6;
					repeatedField2 = repeatedField3;
					func2 = func5;
					func3 = (<>c.<>9__17_0 = (Cfg.CharacterExtraBuildData x) => ((Cfg.CharacterExtraBuildData)(x)).Ipid);
					goto IL_0222;
				case 4:
					if (obj2 != null)
					{
						num = 2;
						continue;
					}
					return new VGame.Battle.Model.TeamExtraBuildData();
				case 8:
					teamExtraBuildData10 = teamExtraBuildData11;
					teamExtraBuildData12 = teamExtraBuildData13;
					repeatedField5 = repeatedField6;
					func7 = func8;
					func9 = (<>c.<>9__17_1 = (VGame.Battle.Model.CellBuff x) => x.pos);
					goto IL_024a;
				case 3:
					teamExtraBuildData9 = teamExtraBuildData;
					teamExtraBuildData8 = teamExtraBuildData3;
					repeatedField4 = repeatedField;
					func6 = (<>c.<>9__17_2 = (int x) => x);
					goto IL_0272;
				case 2:
					teamExtraBuildData4 = new VGame.Battle.Model.TeamExtraBuildData();
					teamExtraBuildData5 = teamExtraBuildData4;
					repeatedField2 = ((Cfg.TeamExtraBuildData)(info)).Data;
					func2 = GetCharacterExtraBuildData;
					func3 = <>c.<>9__17_0;
					if (func3 == null)
					{
						func4 = func3;
						func5 = func2;
						repeatedField3 = repeatedField2;
						teamExtraBuildData6 = teamExtraBuildData5;
						teamExtraBuildData7 = teamExtraBuildData4;
						num = 6;
						continue;
					}
					goto IL_0222;
				case 0:
					{
						VGame.Battle.Model.TeamExtraBuildData result = teamExtraBuildData;
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = teamExtraBuildData3;
						List<int> extraFeatures = ServerDataConverter.ToList((IEnumerable<int>)(repeatedField), (Func<int, int>)(func));
						TraceRt.ViewDirect((440215641));
						teamExtraBuildData2.ExtraFeatures = extraFeatures;
						return result;
					}
					IL_0272:
					func = func6;
					repeatedField = repeatedField4;
					teamExtraBuildData3 = teamExtraBuildData8;
					teamExtraBuildData = teamExtraBuildData9;
					num = 0;
					continue;
					IL_024a:
					func10 = func9;
					func8 = func7;
					repeatedField6 = repeatedField5;
					teamExtraBuildData13 = teamExtraBuildData12;
					teamExtraBuildData11 = teamExtraBuildData10;
					num = 7;
					continue;
					IL_0222:
					func4 = func3;
					func5 = func2;
					repeatedField3 = repeatedField2;
					teamExtraBuildData6 = teamExtraBuildData5;
					teamExtraBuildData7 = teamExtraBuildData4;
					num = 5;
					continue;
				}
				break;
			}
			obj = ((Cfg.TeamExtraBuildData)(info)).Data;
			goto IL_0203;
			IL_0203:
			obj2 = obj;
			num = 4;
			goto IL_000b;
		}

		private static VGame.Battle.Model.CellBuff GetCellBuff(Cfg.CellBuff info)
		{
			return new VGame.Battle.Model.CellBuff
			{
				pos = new Vector2_Int(((Vector2int)(((Cfg.CellBuff)(info)).Pos)).X, ((Vector2int)(((Cfg.CellBuff)(info)).Pos)).Y),
				buff = (cfg.Board.ECellBuff)((Cfg.CellBuff)(info)).Buff
			};
		}

		private static VGame.Battle.Model.CharacterExtraBuildData GetCharacterExtraBuildData(Cfg.CharacterExtraBuildData info)
		{
			int num = 3;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData10 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData9 = default;
			RepeatedField<Cfg.PSkillInfo> repeatedField4 = default;
			Func<Cfg.PSkillInfo, Vector2_Int> func6 = default;
			Func<Cfg.CharacterStyleInfo, VGame.Battle.Model.CharacterStyleInfo> func7 = default;
			RepeatedField<Cfg.CharacterStyleInfo> repeatedField5 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData11 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData13 = default;
			Func<Cfg.CharacterStyleInfo, int> func2 = default;
			Func<Cfg.CharacterStyleInfo, VGame.Battle.Model.CharacterStyleInfo> func = default;
			RepeatedField<Cfg.CharacterStyleInfo> repeatedField = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData4 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData2 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData18 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData20 = default;
			RepeatedField<Cfg.CharacterAttrData> repeatedField9 = default;
			Func<Cfg.CharacterAttrData, int> func14 = default;
			Func<Cfg.CharacterAttrData, int> func4 = default;
			Func<Cfg.CharacterAttrData, int> func3 = default;
			RepeatedField<Cfg.CharacterAttrData> repeatedField2 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData7 = default;
			VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData6 = default;
			while (true)
			{
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData14;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData12;
				RepeatedField<Cfg.CharacterStyleInfo> repeatedField6;
				Func<Cfg.CharacterStyleInfo, VGame.Battle.Model.CharacterStyleInfo> func8;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData21;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData22;
				RepeatedField<Cfg.CharacterStyleInfo> repeatedField10;
				Func<Cfg.CharacterStyleInfo, VGame.Battle.Model.CharacterStyleInfo> func12;
				Func<Cfg.CharacterStyleInfo, int> func13;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData5;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData8;
				RepeatedField<Cfg.PSkillInfo> repeatedField3;
				Func<Cfg.PSkillInfo, Vector2_Int> func5;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData15;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData16;
				RepeatedField<Cfg.CharacterAttrData> repeatedField7;
				Func<Cfg.CharacterAttrData, int> func9;
				Func<Cfg.CharacterAttrData, int> func10;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData17;
				VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData19;
				RepeatedField<Cfg.CharacterAttrData> repeatedField8;
				Func<Cfg.CharacterAttrData, int> func11;
				switch (num)
				{
				case 8:
				{
					characterExtraBuildData14 = characterExtraBuildData10;
					VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData23 = characterExtraBuildData9;
					List<Vector2_Int> extraPSkill = ServerDataConverter.ToList((IEnumerable<Cfg.PSkillInfo>)(repeatedField4), (Func<Cfg.PSkillInfo, Vector2_Int>)(func6));
					TraceRt.ViewDirect((195655622));
					characterExtraBuildData23.ExtraPSkill = extraPSkill;
					characterExtraBuildData12 = characterExtraBuildData14;
					repeatedField6 = ((Cfg.CharacterExtraBuildData)(info)).StyleList;
					func8 = <>c.<>9__19_3;
					if (func8 == null)
					{
						func7 = func8;
						repeatedField5 = repeatedField6;
						characterExtraBuildData11 = characterExtraBuildData12;
						characterExtraBuildData13 = characterExtraBuildData14;
						num = 4;
						break;
					}
					goto IL_0278;
				}
				case 0:
					characterExtraBuildData21 = characterExtraBuildData13;
					characterExtraBuildData22 = characterExtraBuildData11;
					repeatedField10 = repeatedField5;
					func12 = func7;
					func13 = <>c.<>9__19_4;
					if (func13 == null)
					{
						func2 = func13;
						func = func12;
						repeatedField = repeatedField10;
						characterExtraBuildData4 = characterExtraBuildData22;
						characterExtraBuildData2 = characterExtraBuildData21;
						num = 1;
						break;
					}
					goto IL_02a0;
				case 5:
					characterExtraBuildData5 = characterExtraBuildData10;
					characterExtraBuildData8 = characterExtraBuildData9;
					repeatedField3 = repeatedField4;
					func5 = (<>c.<>9__19_2 = (Cfg.PSkillInfo x) => new Vector2_Int(((Cfg.PSkillInfo)(x)).Id, ((Cfg.PSkillInfo)(x)).Lv));
					goto IL_0252;
				case 10:
					characterExtraBuildData15 = characterExtraBuildData18;
					characterExtraBuildData16 = characterExtraBuildData20;
					repeatedField7 = repeatedField9;
					func9 = func14;
					func10 = <>c.<>9__19_1;
					if (func10 == null)
					{
						func4 = func10;
						func3 = func9;
						repeatedField2 = repeatedField7;
						characterExtraBuildData7 = characterExtraBuildData16;
						characterExtraBuildData6 = characterExtraBuildData15;
						num = 6;
						break;
					}
					goto IL_022a;
				default:
					characterExtraBuildData17 = new VGame.Battle.Model.CharacterExtraBuildData
					{
						ipid = ((Cfg.CharacterExtraBuildData)(info)).Ipid,
						StarLevel = ((Cfg.CharacterExtraBuildData)(info)).StarLevel
					};
					characterExtraBuildData19 = characterExtraBuildData17;
					repeatedField8 = ((Cfg.CharacterExtraBuildData)(info)).Data;
					func11 = <>c.<>9__19_0;
					if (func11 == null)
					{
						func14 = func11;
						repeatedField9 = repeatedField8;
						characterExtraBuildData20 = characterExtraBuildData19;
						characterExtraBuildData18 = characterExtraBuildData17;
						num = 7;
						break;
					}
					goto IL_0205;
				case 1:
					characterExtraBuildData21 = characterExtraBuildData2;
					characterExtraBuildData22 = characterExtraBuildData4;
					repeatedField10 = repeatedField;
					func12 = func;
					func13 = (<>c.<>9__19_4 = (Cfg.CharacterStyleInfo x) => ((Cfg.CharacterStyleInfo)(x)).VtypeID);
					goto IL_02a0;
				case 7:
					characterExtraBuildData17 = characterExtraBuildData18;
					characterExtraBuildData19 = characterExtraBuildData20;
					repeatedField8 = repeatedField9;
					func11 = (<>c.<>9__19_0 = (Cfg.CharacterAttrData x) => ((Cfg.CharacterAttrData)(x)).Value);
					goto IL_0205;
				case 6:
					characterExtraBuildData15 = characterExtraBuildData6;
					characterExtraBuildData16 = characterExtraBuildData7;
					repeatedField7 = repeatedField2;
					func9 = func3;
					func10 = (<>c.<>9__19_1 = (Cfg.CharacterAttrData x) => ((Cfg.CharacterAttrData)(x)).Attr);
					goto IL_022a;
				case 4:
					characterExtraBuildData14 = characterExtraBuildData13;
					characterExtraBuildData12 = characterExtraBuildData11;
					repeatedField6 = repeatedField5;
					func8 = (<>c.<>9__19_3 = (Cfg.CharacterStyleInfo x) => new VGame.Battle.Model.CharacterStyleInfo(x));
					goto IL_0278;
				case 9:
					characterExtraBuildData5 = characterExtraBuildData6;
					characterExtraBuildData7.Attributes = ServerDataConverter.ToMap((IEnumerable<Cfg.CharacterAttrData>)(repeatedField2), (Func<Cfg.CharacterAttrData, int>)(func3), (Func<Cfg.CharacterAttrData, int>)(func4));
					characterExtraBuildData5.OnStageState = (VGame.Battle.Model.EOnStageState)((Cfg.CharacterExtraBuildData)(info)).OnStageState;
					characterExtraBuildData8 = characterExtraBuildData5;
					repeatedField3 = ((Cfg.CharacterExtraBuildData)(info)).ExtraPSkill;
					func5 = <>c.<>9__19_2;
					if (func5 == null)
					{
						func6 = func5;
						repeatedField4 = repeatedField3;
						characterExtraBuildData9 = characterExtraBuildData8;
						characterExtraBuildData10 = characterExtraBuildData5;
						num = 5;
						break;
					}
					goto IL_0252;
				case 2:
					{
						VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData = characterExtraBuildData2;
						VGame.Battle.Model.CharacterExtraBuildData characterExtraBuildData3 = characterExtraBuildData4;
						Dictionary<int, VGame.Battle.Model.CharacterStyleInfo> styleList = ServerDataConverter.ToMap((IEnumerable<Cfg.CharacterStyleInfo>)(repeatedField), (Func<Cfg.CharacterStyleInfo, VGame.Battle.Model.CharacterStyleInfo>)(func), (Func<Cfg.CharacterStyleInfo, int>)(func2));
						TraceRt.ViewDirect((167962664));
						characterExtraBuildData3.StyleList = styleList;
						List<NumericData> extraNumeric = ServerDataConverter.ToList((IEnumerable<ChessNumericPair>)(((Cfg.CharacterExtraBuildData)(info)).ExtraNumeric), (Func<ChessNumericPair, NumericData>)(new Func<ChessNumericPair, NumericData>(GetNumericData)));
						TraceRt.ViewDirect((ExprUtility.Xor((-2121415213), (-1729751741))));
						characterExtraBuildData.ExtraNumeric = extraNumeric;
						return characterExtraBuildData;
					}
					IL_0278:
					func7 = func8;
					repeatedField5 = repeatedField6;
					characterExtraBuildData11 = characterExtraBuildData12;
					characterExtraBuildData13 = characterExtraBuildData14;
					num = 0;
					break;
					IL_02a0:
					func2 = func13;
					func = func12;
					repeatedField = repeatedField10;
					characterExtraBuildData4 = characterExtraBuildData22;
					characterExtraBuildData2 = characterExtraBuildData21;
					num = 2;
					break;
					IL_0205:
					func14 = func11;
					repeatedField9 = repeatedField8;
					characterExtraBuildData20 = characterExtraBuildData19;
					characterExtraBuildData18 = characterExtraBuildData17;
					num = 10;
					break;
					IL_022a:
					func4 = func10;
					func3 = func9;
					repeatedField2 = repeatedField7;
					characterExtraBuildData7 = characterExtraBuildData16;
					characterExtraBuildData6 = characterExtraBuildData15;
					num = 9;
					break;
					IL_0252:
					func6 = func5;
					repeatedField4 = repeatedField3;
					characterExtraBuildData9 = characterExtraBuildData8;
					characterExtraBuildData10 = characterExtraBuildData5;
					num = 8;
					break;
				}
			}
		}

		private static NumericData GetNumericData(ChessNumericPair numericPair)
		{
			NumericData result = default;
			result.Type = (cfg.Board.EChessNumericType)((ChessNumericPair)(numericPair)).Type;
			result.Value._serializedValue = ((ChessNumericPair)(numericPair)).Value;
			return result;
		}

		public static DungeonExplosionData GetExplosionData(ZoneCultivateExplosionPointDetailInfo info)
		{
			return new DungeonExplosionData
			{
				Round = ((ZoneCultivateExplosionPointDetailInfo)(info)).Round,
				FeatureID = ((ZoneCultivateExplosionPointDetailInfo)(info)).ExplosionPointId,
				Unlocked = ((uint)((ZoneCultivateExplosionPointDetailInfo)(info)).Unlocked > (uint)ExprUtility.Multiply((-1691519837), (0)))
			};
		}

		public static DungeonExplosionData GetExplosionData(ZoneFightExplosionPointDetailInfo info)
		{
			return new DungeonExplosionData
			{
				Round = ((ZoneFightExplosionPointDetailInfo)(info)).Round,
				FeatureID = ((ZoneFightExplosionPointDetailInfo)(info)).ExplosionPointId,
				Unlocked = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
			};
		}

		public static GloryMemoryDungeonData GetGloryMemoryDungeonData(IEnumerable<int> badgeDisplayList)
		{
			if (badgeDisplayList != null)
			{
				return 0 switch
				{
					_ => new GloryMemoryDungeonData
					{
						BadgeDisplayList = new List<int>(badgeDisplayList)
					}, 
				};
			}
			return null;
		}

		public static IPCharacterData GetIPCharacterData(PlayerVtuberIpCharacterInfoMsg info)
		{
			int num = 3;
			IPCharacterData iPCharacterData4 = default;
			IPCharacterData iPCharacterData6 = default;
			PlayerVtuberPersonalStoryInfo playerVtuberPersonalStoryInfo = default;
			IPCharacterData iPCharacterData = default;
			IPCharacterData iPCharacterData2 = default;
			object obj = default;
			while (true)
			{
				IPCharacterData iPCharacterData3;
				IPCharacterData iPCharacterData5;
				object obj2;
				switch (num)
				{
				case 1:
					iPCharacterData3 = iPCharacterData4;
					iPCharacterData5 = iPCharacterData6;
					obj2 = ((PlayerVtuberPersonalStoryInfo)(playerVtuberPersonalStoryInfo)).PersonalStoryList;
					goto IL_0240;
				case 2:
					iPCharacterData3 = iPCharacterData4;
					iPCharacterData5 = iPCharacterData6;
					obj2 = null;
					goto IL_0240;
				case 0:
					{
						IPCharacterData result = iPCharacterData;
						iPCharacterData2.PersonalStoryList = ServerDataConverter.ToList((IEnumerable<PlayerVtuberPersonalStoryItem>)(obj), (Func<PlayerVtuberPersonalStoryItem, PersonalStoryItemData>)(new Func<PlayerVtuberPersonalStoryItem, PersonalStoryItemData>(GetPersonalStoryItemData)));
						return result;
					}
					IL_0240:
					obj = obj2;
					iPCharacterData2 = iPCharacterData5;
					iPCharacterData = iPCharacterData3;
					num = 0;
					continue;
				}
				IPCharacterData iPCharacterData7 = new IPCharacterData
				{
					IP = (cfg.ip_character.IPCharacterEnum)((PlayerVtuberIpCharacterInfoMsg)(info)).VtuberIpId,
					Unlocked = ((uint)((PlayerVtuberIpCharacterInfoMsg)(info)).UnlockStatus > (uint)(0)),
					Level = ((PlayerVtuberIpCharacterInfoMsg)(info)).StarLevel,
					FavorExp = ((PlayerVtuberIpCharacterInfoMsg)(info)).FavorabilityExp,
					FavorExpMax = ((PlayerVtuberIpCharacterInfoMsg)(info)).NextFavorabilityLevelExp,
					FavorLevel = ((PlayerVtuberIpCharacterInfoMsg)(info)).FavorabilityLevel,
					StoryCharacterID = ((PlayerVtuberIpCharacterInfoMsg)(info)).CurrentStoryId,
					BattleCharacterID = ((PlayerVtuberIpCharacterInfoMsg)(info)).CurrentBattleId,
					PendantUnlocked = ((PlayerVtuberIpCharacterInfoMsg)(info)).PendantUnlocked,
					RPUnlocked = ((uint)((PlayerVtuberIpCharacterInfoMsg)(info)).PersonalRp > (uint)(0)),
					RedPoint = ((uint)((PlayerVtuberIpCharacterInfoMsg)(info)).RedPoint > (uint)(0)),
					LeaderStatusID = ((PlayerVtuberIpCharacterInfoMsg)(info)).LeaderStatusId,
					InitStatusId = ((PlayerVtuberIpCharacterInfoMsg)(info)).InitStatusId,
					Attributes = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((PlayerVtuberIpCharacterInfoMsg)(info)).AttrList)),
					Specialities = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((PlayerVtuberIpCharacterInfoMsg)(info)).SpecialList)),
					StoryCharacters = ServerDataConverter.ToList((IEnumerable<PlayerVtuberStoryCharacterInfoMsg>)(((PlayerVtuberIpCharacterInfoMsg)(info)).StoryCharacterList), (Func<PlayerVtuberStoryCharacterInfoMsg, VGame.Model.Biz.Character.StoryCharacterData>)(new Func<PlayerVtuberStoryCharacterInfoMsg, VGame.Model.Biz.Character.StoryCharacterData>(GetStoryCharacterData))),
					BattleCharacters = ServerDataConverter.ToList((IEnumerable<PlayerVtuberBattleCharacterInfoMsg>)(((PlayerVtuberIpCharacterInfoMsg)(info)).BattleCharacterList), (Func<PlayerVtuberBattleCharacterInfoMsg, BattleCharacterData>)(new Func<PlayerVtuberBattleCharacterInfoMsg, BattleCharacterData>(GetBattleCharacterData))),
					UnlockTime = ((PlayerVtuberIpCharacterInfoMsg)(info)).UnlockTime,
					FavorRewardStatuses = ServerDataConverter.GetFavorRewardStatuses((PlayerVtuberFavorRewardMsg)(((PlayerVtuberIpCharacterInfoMsg)(info)).FavorRewardInfo)),
					FavorRewardShows = ServerDataConverter.GetFavorRewardShows((PlayerVtuberFavorRewardMsg)(((PlayerVtuberIpCharacterInfoMsg)(info)).FavorRewardInfo))
				};
				PlayerVtuberPersonalStoryInfo playerVtuberPersonalStoryInfo2 = ((PlayerVtuberIpCharacterInfoMsg)(info)).PersonalStoryInfo;
				if (playerVtuberPersonalStoryInfo2 == null)
				{
					playerVtuberPersonalStoryInfo = playerVtuberPersonalStoryInfo2;
					iPCharacterData6 = iPCharacterData7;
					iPCharacterData4 = iPCharacterData7;
					num = 2;
				}
				else
				{
					playerVtuberPersonalStoryInfo = playerVtuberPersonalStoryInfo2;
					iPCharacterData6 = iPCharacterData7;
					iPCharacterData4 = iPCharacterData7;
					num = 1;
				}
			}
		}

		private static PersonalStoryItemData GetPersonalStoryItemData(PlayerVtuberPersonalStoryItem item)
		{
			return new PersonalStoryItemData
			{
				StoryId = ((PlayerVtuberPersonalStoryItem)(item)).StoryId,
				Status = (EnumVtuberPersonalStoryType)((PlayerVtuberPersonalStoryItem)(item)).Status,
				TaskItemList = ServerDataConverter.ToList((IEnumerable<PlayerVtuberPersonalStoryTaskItem>)(((PlayerVtuberPersonalStoryItem)(item)).TaskItemList), (Func<PlayerVtuberPersonalStoryTaskItem, PersonalStoryTaskItemData>)(new Func<PlayerVtuberPersonalStoryTaskItem, PersonalStoryTaskItemData>(GetPersonalStoryTaskItemData)))
			};
		}

		private static PersonalStoryTaskItemData GetPersonalStoryTaskItemData(PlayerVtuberPersonalStoryTaskItem item)
		{
			if (item != null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return new PersonalStoryTaskItemData
						{
							TaskId = ((PlayerVtuberPersonalStoryTaskItem)(item)).TaskId,
							Complete = ((PlayerVtuberPersonalStoryTaskItem)(item)).Complete
						};
					}
					if (((PlayerVtuberPersonalStoryTaskItem)(item)).TaskId > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return null;
		}

		private static Dictionary<int, EnumComRewardStatus> GetFavorRewardStatuses(PlayerVtuberFavorRewardMsg favorRewardInfo)
		{
			int num = 0;
			object obj2 = default;
			Dictionary<int, EnumComRewardStatus> dictionary = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if (obj2 == null)
					{
						return dictionary;
					}
					num = 2;
					break;
				default:
					dictionary = new Dictionary<int, EnumComRewardStatus>();
					if (favorRewardInfo == null)
					{
						obj = null;
						goto IL_0059;
					}
					num = 3;
					break;
				case 3:
					obj = ((PlayerVtuberFavorRewardMsg)(favorRewardInfo)).RewardList;
					goto IL_0059;
				case 2:
					{
						using IEnumerator<PlayerVtuberFavorRewardMsgInfo> enumerator = ((PlayerVtuberFavorRewardMsg)(favorRewardInfo)).RewardList.GetEnumerator();
						while (true)
						{
							num = 1;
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
									return dictionary;
								}
								break;
							}
							PlayerVtuberFavorRewardMsgInfo current = enumerator.Current;
							dictionary[((PlayerVtuberFavorRewardMsgInfo)(current)).Level] = (EnumComRewardStatus)((PlayerVtuberFavorRewardMsgInfo)(current)).RewardStatus;
						}
					}
					IL_0059:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private static Dictionary<int, FavorRewardShowData> GetFavorRewardShows(PlayerVtuberFavorRewardMsg favorRewardInfo)
		{
			int num = 1;
			Dictionary<int, FavorRewardShowData> dictionary = default;
			object obj3 = default;
			PlayerVtuberFavorRewardMsgInfo current = default;
			RewardItem rewardItem = default;
			RepeatedField<RewardItem> repeatedField = default;
			CRewradConf cRewradConf = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				case 2:
					obj4 = ((PlayerVtuberFavorRewardMsg)(favorRewardInfo)).RewardList;
					goto IL_005e;
				default:
					dictionary = new Dictionary<int, FavorRewardShowData>();
					if (favorRewardInfo == null)
					{
						obj4 = null;
						goto IL_005e;
					}
					num = 2;
					break;
				case 3:
					if (obj3 == null)
					{
						return dictionary;
					}
					num = 0;
					break;
				case 0:
					{
						using IEnumerator<PlayerVtuberFavorRewardMsgInfo> enumerator = ((PlayerVtuberFavorRewardMsg)(favorRewardInfo)).RewardList.GetEnumerator();
						while (true)
						{
							num = 2;
							while (true)
							{
								object obj;
								switch (num)
								{
								case 4:
									dictionary[((PlayerVtuberFavorRewardMsgInfo)(current)).Level] = new FavorRewardShowData
									{
										ItemId = ((RewardItem)(rewardItem)).ItemID,
										ItemName = ((RewardItem)(rewardItem)).ItemName,
										Count = ((RewardItem)(rewardItem)).MinCount
									};
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 7;
										continue;
									}
									return dictionary;
								case 1:
									if (((RepeatedField<RewardItem>)(repeatedField)).Count != 0)
									{
										num = 8;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current == null)
									{
										obj = null;
										goto IL_021f;
									}
									num = 5;
									continue;
								case 8:
									rewardItem = ((RepeatedField<RewardItem>)(repeatedField))[(0)];
									if (rewardItem != null)
									{
										num = 0;
										continue;
									}
									break;
								case 9:
									obj = null;
									goto IL_021f;
								case 5:
								{
									CRewradConf cRewradConf2 = ((PlayerVtuberFavorRewardMsgInfo)(current)).CRewradConf;
									if (cRewradConf2 == null)
									{
										cRewradConf = cRewradConf2;
										num = 9;
									}
									else
									{
										cRewradConf = cRewradConf2;
										num = 3;
									}
									continue;
								}
								case 6:
									repeatedField = (RepeatedField<RewardItem>)obj2;
									if (repeatedField != null)
									{
										num = 1;
										continue;
									}
									break;
								case 3:
									obj = ((CRewradConf)(cRewradConf)).RewardList;
									goto IL_021f;
								case 0:
									{
										if (((RewardItem)(rewardItem)).ItemID > ExprUtility.Multiply((-1691519837), (0)))
										{
											num = 4;
											continue;
										}
										break;
									}
									IL_021f:
									obj2 = obj;
									num = 6;
									continue;
								}
								break;
							}
						}
					}
					IL_005e:
					obj3 = obj4;
					num = 3;
					break;
				}
			}
		}

		public static IPCharacterData GetIPCharacterData(PlayerVtuberIpCharacterBriefInfoMsg info)
		{
			return new IPCharacterData
			{
				IP = (cfg.ip_character.IPCharacterEnum)((PlayerVtuberIpCharacterBriefInfoMsg)(info)).VtuberIpId,
				Unlocked = ((uint)((PlayerVtuberIpCharacterBriefInfoMsg)(info)).UnlockStatus > (uint)(0)),
				Level = ((PlayerVtuberIpCharacterBriefInfoMsg)(info)).StarLevel,
				FavorExp = ((PlayerVtuberIpCharacterBriefInfoMsg)(info)).FavorabilityExp,
				FavorExpMax = ((PlayerVtuberIpCharacterBriefInfoMsg)(info)).NextFavorabilityLevelExp,
				FavorLevel = ((PlayerVtuberIpCharacterBriefInfoMsg)(info)).FavorabilityLevel,
				StoryCharacterID = ((PlayerVtuberIpCharacterBriefInfoMsg)(info)).CurrentStoryId,
				BattleCharacterID = ((PlayerVtuberIpCharacterBriefInfoMsg)(info)).CurrentBattleId,
				PendantUnlocked = ((PlayerVtuberIpCharacterBriefInfoMsg)(info)).PendantUnlocked,
				RPUnlocked = ((uint)((PlayerVtuberIpCharacterBriefInfoMsg)(info)).PersonalRp > (uint)(0)),
				Attributes = new Dictionary<int, int>(),
				Specialities = new Dictionary<int, int>(),
				StoryCharacters = new List<VGame.Model.Biz.Character.StoryCharacterData>(),
				BattleCharacters = new List<BattleCharacterData>()
			};
		}

		public static VGame.Model.Biz.Character.StoryCharacterData GetStoryCharacterData(PlayerVtuberStoryCharacterInfoMsg info)
		{
			return new VGame.Model.Biz.Character.StoryCharacterData
			{
				CharacterID = ((PlayerVtuberStoryCharacterInfoMsg)(info)).CharacterId,
				Unlocked = ((uint)((PlayerVtuberStoryCharacterInfoMsg)(info)).UnlockStatus > (uint)(0))
			};
		}

		public static BattleCharacterData GetBattleCharacterData(PlayerVtuberBattleCharacterInfoMsg info)
		{
			return new BattleCharacterData
			{
				CharacterID = ((PlayerVtuberBattleCharacterInfoMsg)(info)).CharacterId,
				Unlocked = ((uint)((PlayerVtuberBattleCharacterInfoMsg)(info)).UnlockStatus > (uint)(0)),
				StyleID = ((PlayerVtuberBattleCharacterInfoMsg)(info)).SelectStyleId,
				Styles = ServerDataConverter.ToList((IEnumerable<PlayerVtuberBattleCharacterStyleMsg>)(((PlayerVtuberBattleCharacterInfoMsg)(info)).StyleList), (Func<PlayerVtuberBattleCharacterStyleMsg, BattleCharacterStyleData>)(new Func<PlayerVtuberBattleCharacterStyleMsg, BattleCharacterStyleData>(GetBattleCharacterStyleData)))
			};
		}

		public static BattleCharacterStyleData GetBattleCharacterStyleData(PlayerVtuberBattleCharacterStyleMsg info)
		{
			return new BattleCharacterStyleData
			{
				StyleID = ((PlayerVtuberBattleCharacterStyleMsg)(info)).StyleId
			};
		}

		public static (Dictionary<int, int> attr, Dictionary<int, int> special) GetCharacterAttributes(Cfg.IpCharacter.UpgradeIPCharacterAttr info)
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
			dictionary.Add(ExprUtility.Multiply((-1691519837), (0)), ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(info)).BasicWillPower);
			dictionary.Add(ExprUtility.Xor((-2097817526), (-2097817525)), ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(info)).BasicLogic);
			dictionary.Add(2, ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(info)).BasicPerception);
			dictionary2.Add(0, ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(info)).BasicSingLevel);
			dictionary2.Add(1, ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(info)).BasicDanceLevel);
			dictionary2.Add(2, ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(info)).BasicGameLevel);
			dictionary2.Add(3, ((Cfg.IpCharacter.UpgradeIPCharacterAttr)(info)).BasicTalkLevel);
			return (attr: dictionary, special: dictionary2);
		}

		public static MemoryCardBriefData GetMemoryCardBriefData(ZoneMemoryCardBriefInfo info)
		{
			MemoryCardBriefData memoryCardBriefData = new MemoryCardBriefData();
			((MemoryCardBriefData)(memoryCardBriefData)).CardID = (((ZoneMemoryCardBriefInfo)(info)).MemoryCardId);
			((MemoryCardBriefData)(memoryCardBriefData)).ScriptID = (((ZoneMemoryCardBriefInfo)(info)).ScriptId);
			((MemoryCardBriefData)(memoryCardBriefData)).Point = (((ZoneMemoryCardBriefInfo)(info)).Point);
			((MemoryCardBriefData)(memoryCardBriefData)).Rating = (CultivationRatingData)(ServerDataConverter.GetCultivationRatingData((PlayerCultivateScriptRatingMsg)(((ZoneMemoryCardBriefInfo)(info)).RatingInfo)));
			((MemoryCardBriefData)(memoryCardBriefData)).FinalSuccess = ((((uint)((ZoneMemoryCardBriefInfo)(info)).IsFinalSuccess > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0;
			((MemoryCardBriefData)(memoryCardBriefData)).PictureUrl = (string)(((ZoneMemoryCardBriefInfo)(info)).PictureUrl);
			((MemoryCardBriefData)(memoryCardBriefData)).Durability = (((ZoneMemoryCardBriefInfo)(info)).Durability);
			((MemoryCardBriefData)(memoryCardBriefData)).MaxDurability = (((ZoneMemoryCardBriefInfo)(info)).MaxDurability);
			((MemoryCardBriefData)(memoryCardBriefData)).IsFavorited = (((ZoneMemoryCardBriefInfo)(info)).IsFavorited);
			return memoryCardBriefData;
		}

		public static MemoryCardBriefData GetMemoryCardBriefData(ZoneMemoryCardDetailMsg info)
		{
			MemoryCardBriefData memoryCardBriefData = new MemoryCardBriefData();
			((MemoryCardBriefData)(memoryCardBriefData)).CardID = (((ZoneMemoryCardDetailMsg)(info)).Id);
			((MemoryCardBriefData)(memoryCardBriefData)).ScriptID = (((ZoneMemoryCardDetailMsg)(info)).ScriptId);
			((MemoryCardBriefData)(memoryCardBriefData)).Point = (((ZoneMemoryCardDetailMsg)(info)).Point);
			((MemoryCardBriefData)(memoryCardBriefData)).Rating = (CultivationRatingData)(ServerDataConverter.GetCultivationRatingData((PlayerCultivateScriptRatingMsg)(((ZoneMemoryCardDetailMsg)(info)).RatingInfo)));
			((MemoryCardBriefData)(memoryCardBriefData)).FinalSuccess = ((((uint)((ZoneMemoryCardDetailMsg)(info)).IsFinalSuccess > (uint)(0)) ? ((byte)1) : ((byte)0))) != 0;
			((MemoryCardBriefData)(memoryCardBriefData)).TeamID = (((ZoneMemoryCardDetailMsg)(info)).TeamName);
			((MemoryCardBriefData)(memoryCardBriefData)).ResultName = (((ZoneMemoryCardDetailMsg)(info)).CardTextId);
			((MemoryCardBriefData)(memoryCardBriefData)).Statuses = (List<MemoryCardStatusData>)(ServerDataConverter.ToList((IEnumerable<ZoneMemoryCardEffectState>)(((ZoneMemoryCardDetailMsg)(info)).EffectList), (Func<ZoneMemoryCardEffectState, MemoryCardStatusData>)(new Func<ZoneMemoryCardEffectState, MemoryCardStatusData>(GetMemoryCardStatusData))));
			((MemoryCardBriefData)(memoryCardBriefData)).PictureUrl = (string)(((ZoneMemoryCardDetailMsg)(info)).PictureUrl);
			((MemoryCardBriefData)(memoryCardBriefData)).Timestamp = (((ZoneMemoryCardDetailMsg)(info)).RecordTimeMs);
			((MemoryCardBriefData)(memoryCardBriefData)).PictureMd5 = (string)(((ZoneMemoryCardDetailMsg)(info)).PictureMd5);
			((MemoryCardBriefData)(memoryCardBriefData)).PictureFileSize = (((ZoneMemoryCardDetailMsg)(info)).PictureFileSize);
			((MemoryCardBriefData)(memoryCardBriefData)).Durability = (((ZoneMemoryCardDetailMsg)(info)).Durability);
			((MemoryCardBriefData)(memoryCardBriefData)).MaxDurability = (((ZoneMemoryCardDetailMsg)(info)).MaxDurability);
			((MemoryCardBriefData)(memoryCardBriefData)).IsFavorited = (((ZoneMemoryCardDetailMsg)(info)).IsFavorited);
			((MemoryCardBriefData)(memoryCardBriefData)).CustomName = (string)(((ZoneMemoryCardDetailMsg)(info)).CustomName);
			((MemoryCardBriefData)(memoryCardBriefData)).IpIdList = (List<int>)(new List<int>(((ZoneMemoryCardDetailMsg)(info)).IpIdList));
			return memoryCardBriefData;
		}

		private static MemoryCardStatusData GetMemoryCardStatusData(ZoneMemoryCardEffectState info)
		{
			MemoryCardStatusData memoryCardStatusData = new MemoryCardStatusData();
			((MemoryCardStatusData)(memoryCardStatusData)).ID = (((ZoneMemoryCardEffectState)(info)).Index);
			((MemoryCardStatusData)(memoryCardStatusData)).Grade = (((ZoneMemoryCardEffectState)(info)).Grade);
			((MemoryCardStatusData)(memoryCardStatusData)).EffectList = (List<MemoryCardStatusEffectData>)(ServerDataConverter.ToList((IEnumerable<IntKV>)(((ZoneMemoryCardEffectState)(info)).EffectList), (Func<IntKV, MemoryCardStatusEffectData>)(new Func<IntKV, MemoryCardStatusEffectData>(GetMemoryCardEffectData))));
			return memoryCardStatusData;
		}

		private static MemoryCardStatusEffectData GetMemoryCardEffectData(IntKV info)
		{
			MemoryCardStatusEffectData memoryCardStatusEffectData = new MemoryCardStatusEffectData();
			((MemoryCardStatusEffectData)(memoryCardStatusEffectData)).Type = (StateEffectType)(((IntKV)(info)).Key);
			((MemoryCardStatusEffectData)(memoryCardStatusEffectData)).Value = (((IntKV)(info)).Value);
			return memoryCardStatusEffectData;
		}

		public static MemoryCardDetailData GetMemoryCardDetailData(ZoneMemoryCardDetailMsg info)
		{
			MemoryCardDetailData memoryCardDetailData = new MemoryCardDetailData();
			((MemoryCardDetailData)(memoryCardDetailData)).BriefData = (MemoryCardBriefData)(ServerDataConverter.GetMemoryCardBriefData((ZoneMemoryCardDetailMsg)(info)));
			return memoryCardDetailData;
		}

		private static MemoryCardCharacterData GetMemoryCardCharacterData(ZoneCultivateCharacterInfo info)
		{
			MemoryCardCharacterData memoryCardCharacterData = new MemoryCardCharacterData();
			((MemoryCardCharacterData)(memoryCardCharacterData)).IP = (cfg.ip_character.IPCharacterEnum)(((ZoneCultivateCharacterInfo)(info)).IpId);
			((MemoryCardCharacterData)(memoryCardCharacterData)).IsLeader = ((((uint)((ZoneCultivateCharacterInfo)(info)).IsLeader > (uint)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0;
			((MemoryCardCharacterData)(memoryCardCharacterData)).StarLevel = (((ZoneCultivateCharacterInfo)(info)).StarLevel);
			((MemoryCardCharacterData)(memoryCardCharacterData)).Attributes = (Dictionary<int, int>)(ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateCharacterInfo)(info)).AttrList)));
			((MemoryCardCharacterData)(memoryCardCharacterData)).BattleCharacters = (List<BattleCharacterData>)(ServerDataConverter.ToList((IEnumerable<PlayerVtuberBattleCharacterInfoMsg>)(((ZoneCultivateCharacterInfo)(info)).BattleCharacterList), (Func<PlayerVtuberBattleCharacterInfoMsg, BattleCharacterData>)(new Func<PlayerVtuberBattleCharacterInfoMsg, BattleCharacterData>(GetBattleCharacterData))));
			return memoryCardCharacterData;
		}

		public static ReflectionShopCardData GetReflectionCardData(ChessCardShopCardInfo info)
		{
			return new ReflectionShopCardData
			{
				ChessID = ((ChessCardShopCardInfo)(info)).Id,
				Level = ((ChessCardShopCardInfo)(info)).Level,
				InstanceID = ((ChessCardShopCardInfo)(info)).InstanceId,
				CardMockID = ((ChessCardShopCardInfo)(info)).CardMockId,
				CardPoolID = ((ChessCardShopCardInfo)(info)).CardPoolId,
				Rarity = ((ChessCardShopCardInfo)(info)).Rarity,
				Price = ((ChessCardShopCardInfo)(info)).Price,
				Name = ((ChessCardShopCardInfo)(info)).Name
			};
		}

		public static CultivationInheritChessData GetReflectionCardData(PlayerCultivateChessCardSimpleInfoMsg info)
		{
			return new CultivationInheritChessData
			{
				ChessID = ((PlayerCultivateChessCardSimpleInfoMsg)(info)).Id,
				Level = ((PlayerCultivateChessCardSimpleInfoMsg)(info)).Level
			};
		}

		public static ReflectionBriefCardData GetReflectionCardData(CellBoxChessInfoMsg info)
		{
			return new ReflectionBriefCardData
			{
				ChessID = ((CellBoxChessInfoMsg)(info)).ChessId,
				Level = ((CellBoxChessInfoMsg)(info)).Level
			};
		}

		public static List<ReflectionBagData> GetReflectionBagDataList(RepeatedField<ZoneChessBagBagInfo> unlockBagList, int maxCount)
		{
			int num = 7;
			List<ReflectionBagData> list = default;
			ReflectionBagData reflectionBagData3 = default;
			int num3 = default;
			int num2 = default;
			object bagName = default;
			ReflectionBagData reflectionBagData2 = default;
			while (true)
			{
				ReflectionBagData reflectionBagData;
				string text;
				switch (num)
				{
				case 8:
					list.Add(reflectionBagData3);
					num3 += 1;
					goto IL_022a;
				case 2:
					num = ((num3 < ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).DataList.Count) ? 10 : 11);
					break;
				case 10:
				{
					CChessBagConf cChessBagConf = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).DataList[num3];
					reflectionBagData3 = new ReflectionBagData();
					reflectionBagData3.BagID = ((CChessBagConf)(cChessBagConf)).ChessBagId;
					reflectionBagData3.BagName = "";
					num = ((((RepeatedField<ZoneChessBagBagInfo>)(unlockBagList)).Count <= num3) ? 1 : 9);
					break;
				}
				case 0:
					reflectionBagData3.ChessInfoList.Add(new ReflectionBagCardData());
					num2 += 1;
					goto IL_0236;
				default:
					list = new List<ReflectionBagData>();
					num3 = 0;
					goto IL_022a;
				case 9:
					reflectionBagData3.ChessInfoList = ServerDataConverter.GetReflectionBagChessListDataList((RepeatedField<ZoneChessBagChessInfo>)(((ZoneChessBagBagInfo)(((RepeatedField<ZoneChessBagBagInfo>)(unlockBagList))[(num3)])).ChessList), (maxCount));
					reflectionBagData3.State = 0;
					reflectionBagData = reflectionBagData3;
					text = ((ZoneChessBagBagInfo)(((RepeatedField<ZoneChessBagBagInfo>)(unlockBagList))[(num3)])).Name;
					if (text == null)
					{
						bagName = text;
						reflectionBagData2 = reflectionBagData;
						num = 3;
						break;
					}
					goto IL_0252;
				case 6:
					num = ((num2 >= maxCount) ? 4 : 0);
					break;
				case 5:
					reflectionBagData2.BagName = (string)bagName;
					goto IL_0106;
				case 1:
					reflectionBagData3.ChessInfoList = new List<ReflectionBagCardData>(maxCount);
					num2 = 0;
					goto IL_0236;
				case 4:
					reflectionBagData3.State = 2;
					goto IL_0106;
				case 3:
					reflectionBagData = reflectionBagData2;
					text = string.Empty;
					goto IL_0252;
				case 11:
					{
						ServerDataConverter.ApplyCoachPrivilegeRules((List<ReflectionBagData>)(list));
						return list;
					}
					IL_0106:
					num = 8;
					break;
					IL_022a:
					num = 2;
					break;
					IL_0252:
					bagName = text;
					reflectionBagData2 = reflectionBagData;
					num = 5;
					break;
					IL_0236:
					num = 6;
					break;
				}
			}
		}

		private static void ApplyCoachPrivilegeRules(List<ReflectionBagData> bags)
		{
			switch (0)
			{
			default:
			{
				List<ReflectionBagData> list = new List<ReflectionBagData>();
				List<ReflectionBagData>.Enumerator enumerator = bags.GetEnumerator();
				int num;
				try
				{
					ReflectionBagData current = default;
					CChessBagConf cChessBagConf = default;
					while (true)
					{
						IL_00a8:
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								list.Add(current);
								break;
							case 3:
								if (((CChessBagConf)(cChessBagConf)).BagUnlockPrice == 0)
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								cChessBagConf = ((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).GetOrDefault((current.BagID));
								if (cChessBagConf != null)
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0034;
								}
								num = 1;
								continue;
							}
							goto IL_00a8;
							continue;
							end_IL_0034:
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
				num = 0;
				int num6 = default;
				int num2 = default;
				int num5 = default;
				ReflectionBagData reflectionBagData2 = default;
				ReflectionBagData reflectionBagData4 = default;
				int state = default;
				int num3 = default;
				while (true)
				{
					ReflectionBagData reflectionBagData;
					int num4;
					switch (num)
					{
					case 5:
					{
						ReflectionBagData reflectionBagData3 = list[num6];
						reflectionBagData3.IsPrivilegeBag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						if (num2 >= num5)
						{
							reflectionBagData2 = reflectionBagData3;
							num = 4;
						}
						else
						{
							reflectionBagData2 = reflectionBagData3;
							num = 6;
						}
						continue;
					}
					case 2:
						reflectionBagData4.State = state;
						num2 = ExprUtility.Add((num2), (1));
						num6 -= 1;
						goto IL_0161;
					case 3:
						if (num6 >= 0)
						{
							num = 1;
							continue;
						}
						return;
					default:
						num3 = ServerDataConverter.GetPrivilegeBagCount();
						num5 = ServerDataConverter.GetActivePrivilegeBagCount();
						num2 = 0;
						num6 = list.Count - (1);
						goto IL_0161;
					case 4:
						reflectionBagData = reflectionBagData2;
						num4 = 2;
						break;
					case 6:
						reflectionBagData = reflectionBagData2;
						num4 = ExprUtility.Multiply((-1691519837), (0));
						break;
					case 1:
						{
							if (num2 < num3)
							{
								num = 5;
								continue;
							}
							return;
						}
						IL_0161:
						num = 3;
						continue;
					}
					state = num4;
					reflectionBagData4 = reflectionBagData;
					num = 2;
				}
			}
			}
		}

		private static int GetPrivilegeBagCount()
		{
			switch (0)
			{
			default:
			{
				int num = ExprUtility.Multiply((-1691519837), (0));
				List<cfg.Coach.CCoachPrivilege>.Enumerator enumerator = ((cfg.Coach.TbCoachPrivilege)(((Tables)(CfgManager.tables)).TbCoachPrivilege)).DataList.GetEnumerator();
				try
				{
					while (true)
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num += ExprUtility.Xor((-2097817526), (-2097817525));
								break;
							default:
								if (((cfg.Coach.CCoachPrivilege)(enumerator.Current)).PrivilegeEffect is cfg.Coach.InsightCardPrivilegeBagUnlocked)
								{
									num2 = 0;
									continue;
								}
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								return num;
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

		private static int GetActivePrivilegeBagCount()
		{
			int num = 1;
			Scene scene = default;
			object obj2 = default;
			CoachComponent coachComponent = default;
			object obj3 = default;
			ZoneSession zoneSession = default;
			long num3 = default;
			ActivatePrivilegeInfo current = default;
			while (true)
			{
				object obj;
				long num5;
				switch (num)
				{
				case 3:
					return 0;
				default:
					scene = SceneUtil.FirstClientScene();
					if (scene == null)
					{
						obj = null;
						goto IL_00df;
					}
					num = 6;
					break;
				case 0:
					num = ((obj2 != null) ? 8 : 3);
					break;
				case 6:
					obj = ((Entity)(scene)).CoachComp();
					goto IL_00df;
				case 4:
					coachComponent = (CoachComponent)obj3;
					obj2 = coachComponent?.ActivePrivileges;
					num = 0;
					break;
				case 8:
				{
					ZoneSession zoneSession2 = ((Entity)(scene)).GetComponent<ZoneSession>();
					if (zoneSession2 == null)
					{
						zoneSession = zoneSession2;
						num = 7;
					}
					else
					{
						zoneSession = zoneSession2;
						num = 2;
					}
					break;
				}
				case 7:
					num5 = 0;
					goto IL_0117;
				case 2:
					num5 = (long)((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).GetServerTime();
					goto IL_0117;
				case 5:
					{
						long num2 = num3;
						int num4 = 0;
						using IEnumerator<ActivatePrivilegeInfo> enumerator = ((CoachComponent)(coachComponent)).EnumerateActivePrivileges().GetEnumerator();
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 4:
									num4 = ExprUtility.Add((num4), (1));
									break;
								case 0:
									if (current.NextEnableTs > num2)
									{
										break;
									}
									goto IL_0175;
								default:
									current = enumerator.Current;
									if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).ValueCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)6)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									if (current.NextEnableTs > 0)
									{
										num = 0;
										continue;
									}
									goto IL_0175;
								case 1:
									{
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										return num4;
									}
									IL_0175:
									num = 4;
									continue;
								}
								break;
							}
						}
					}
					IL_0117:
					num3 = num5;
					num = 5;
					break;
					IL_00df:
					obj3 = obj;
					num = 4;
					break;
				}
			}
		}

		public static List<ReflectionBagCardData> GetReflectionBagChessListDataList(RepeatedField<ZoneChessBagChessInfo> chessList, int maxCount)
		{
			int num = 4;
			List<ReflectionBagCardData> list = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					list.Add(new ReflectionBagCardData());
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00a6;
				case 0:
					num = ((num2 < num5) ? 3 : 1);
					break;
				case 1:
					num3 = 0;
					goto IL_00a6;
				default:
					list = new List<ReflectionBagCardData>(maxCount);
					num5 = ((RepeatedField<ZoneChessBagChessInfo>)(chessList)).Count;
					num4 = maxCount - num5;
					num2 = 0;
					goto IL_0028;
				case 2:
					if (num3 < num4)
					{
						num = 5;
						break;
					}
					return list;
				case 3:
					{
						ZoneChessBagChessInfo zoneChessBagChessInfo = ((RepeatedField<ZoneChessBagChessInfo>)(chessList))[(num2)];
						list.Add(new ReflectionBagCardData
						{
							ChessID = ((ZoneChessBagChessInfo)(zoneChessBagChessInfo)).Id,
							Level = ((ZoneChessBagChessInfo)(zoneChessBagChessInfo)).Level
						});
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_0028;
					}
					IL_00a6:
					num = 2;
					break;
					IL_0028:
					num = 0;
					break;
				}
			}
		}

		public static Item_AssistCardData GetAssistCardData(ZoneAssistCardCardInfo info)
		{
			int num = 1;
			Item_AssistCardData item_AssistCardData5 = default;
			Item_AssistCardData item_AssistCardData7 = default;
			CAssistConf cAssistConf = default;
			Item_AssistCardData item_AssistCardData2 = default;
			Item_AssistCardData item_AssistCardData3 = default;
			int rarity = default;
			while (true)
			{
				Item_AssistCardData item_AssistCardData4;
				Item_AssistCardData item_AssistCardData6;
				int num2;
				switch (num)
				{
				case 3:
					item_AssistCardData4 = item_AssistCardData5;
					item_AssistCardData6 = item_AssistCardData7;
					num2 = 0;
					goto IL_00ee;
				case 2:
					item_AssistCardData4 = item_AssistCardData5;
					item_AssistCardData6 = item_AssistCardData7;
					num2 = (int)((CAssistConf)(cAssistConf)).Rarity;
					goto IL_00ee;
				case 0:
					{
						Item_AssistCardData item_AssistCardData = item_AssistCardData2;
						item_AssistCardData3.rarity = rarity;
						item_AssistCardData.EquipCostEnergy = ((ZoneAssistCardCardInfo)(info)).EnergyCount;
						return item_AssistCardData;
					}
					IL_00ee:
					rarity = num2;
					item_AssistCardData3 = item_AssistCardData6;
					item_AssistCardData2 = item_AssistCardData4;
					num = 0;
					continue;
				}
				cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((((ZoneAssistCardCardInfo)(info)).Id));
				Item_AssistCardData item_AssistCardData8 = new Item_AssistCardData
				{
					isHave = ((byte)(1) != 0),
					id = ((ZoneAssistCardCardInfo)(info)).Id,
					level = ((ZoneAssistCardCardInfo)(info)).Level,
					exp = ((ZoneAssistCardCardInfo)(info)).Exp,
					star = ((ZoneAssistCardCardInfo)(info)).Star
				};
				if (cAssistConf == null)
				{
					item_AssistCardData7 = item_AssistCardData8;
					item_AssistCardData5 = item_AssistCardData8;
					num = 3;
				}
				else
				{
					item_AssistCardData7 = item_AssistCardData8;
					item_AssistCardData5 = item_AssistCardData8;
					num = 2;
				}
			}
		}

		public static Item_AssistCardData GetAssistCardData(CAssistConf cAssistConf)
		{
			return new Item_AssistCardData
			{
				id = ((CAssistConf)(cAssistConf)).CardId,
				level = (1),
				exp = ExprUtility.Multiply((-1691519837), (0)),
				star = (1),
				isHave = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0),
				rarity = (int)((CAssistConf)(cAssistConf)).Rarity
			};
		}

		public static AssistCardEffectData GetAssistCardEffectData(ZoneCultivateAssistEffectItemInfo info)
		{
			AssistCardEffectData assistCardEffectData = new AssistCardEffectData
			{
				EffectID = ((ZoneCultivateAssistEffectItemInfo)(info)).EffectId
			};
			((AssistCardEffectData)(assistCardEffectData)).UpdateEffectList((IReadOnlyList<CultivationEffectBase>)(((ZoneCultivateAssistEffectItemInfo)(info)).EffectInfo), (IReadOnlyList<CultivationEffectData>)(ServerDataConverter.ToList((IEnumerable<CCultivationEffectInfo>)(((ZoneCultivateAssistEffectItemInfo)(info)).AddEffectList), (Func<CCultivationEffectInfo, CultivationEffectData>)(new Func<CCultivationEffectInfo, CultivationEffectData>(GetCultivationEffectData)))));
			return assistCardEffectData;
		}

		public static CultivationEffectData GetCultivationEffectData(CCultivationEffectInfo info)
		{
			int num = 0;
			CultivationEffectData cultivationEffectData4 = default;
			CultivationEffectData cultivationEffectData5 = default;
			RepeatedField<CultivationStatusConditionBase> repeatedField2 = default;
			CultivationEffectData cultivationEffectData = default;
			CultivationEffectData cultivationEffectData2 = default;
			RepeatedField<CultivationStatusConditionBase> repeatedField = default;
			Func<CultivationStatusConditionBase, CultivationStatusConditionBase> func2 = default;
			Func<CultivationStatusConditionBase, CultivationStatusConditionBase> func = default;
			while (true)
			{
				CultivationEffectData cultivationEffectData7;
				CultivationEffectData cultivationEffectData8;
				RepeatedField<CultivationStatusConditionBase> repeatedField4;
				Func<CultivationStatusConditionBase, CultivationStatusConditionBase> func4;
				CultivationEffectData cultivationEffectData3;
				CultivationEffectData cultivationEffectData6;
				RepeatedField<CultivationStatusConditionBase> repeatedField3;
				Func<CultivationStatusConditionBase, CultivationStatusConditionBase> func3;
				switch (num)
				{
				case 4:
					cultivationEffectData7 = cultivationEffectData4;
					cultivationEffectData8 = cultivationEffectData5;
					repeatedField4 = repeatedField2;
					func4 = (<>c.<>9__51_0 = (CultivationStatusConditionBase x) => x);
					goto IL_013e;
				case 1:
					cultivationEffectData3 = cultivationEffectData;
					cultivationEffectData6 = cultivationEffectData2;
					repeatedField3 = repeatedField;
					func3 = (<>c.<>9__51_1 = (CultivationStatusConditionBase x) => x);
					goto IL_0161;
				default:
					cultivationEffectData7 = new CultivationEffectData
					{
						ID = ((CCultivationEffectInfo)(info)).Id,
						Effect = ((CCultivationEffectInfo)(info)).Effect,
						ObjectType = ((CCultivationEffectInfo)(info)).ObjectType,
						TargetIP = ((CCultivationEffectInfo)(info)).TargetIPId,
						ModificationType = ((CCultivationEffectInfo)(info)).ModificationType,
						ModificationValue = ((CCultivationEffectInfo)(info)).ModificationValue,
						Probability = ((CCultivationEffectInfo)(info)).Probability
					};
					cultivationEffectData8 = cultivationEffectData7;
					repeatedField4 = ((CCultivationEffectInfo)(info)).ConditionListSelf;
					func4 = <>c.<>9__51_0;
					if (func4 == null)
					{
						func2 = func4;
						repeatedField2 = repeatedField4;
						cultivationEffectData5 = cultivationEffectData8;
						cultivationEffectData4 = cultivationEffectData7;
						num = 4;
						break;
					}
					goto IL_013e;
				case 2:
					cultivationEffectData3 = cultivationEffectData4;
					cultivationEffectData5.ConditionListSelf = ServerDataConverter.ToList((IEnumerable<CultivationStatusConditionBase>)(repeatedField2), (Func<CultivationStatusConditionBase, CultivationStatusConditionBase>)(func2));
					cultivationEffectData6 = cultivationEffectData3;
					repeatedField3 = ((CCultivationEffectInfo)(info)).ConditionListSrc;
					func3 = <>c.<>9__51_1;
					if (func3 == null)
					{
						func = func3;
						repeatedField = repeatedField3;
						cultivationEffectData2 = cultivationEffectData6;
						cultivationEffectData = cultivationEffectData3;
						num = 1;
						break;
					}
					goto IL_0161;
				case 3:
					{
						CultivationEffectData result = cultivationEffectData;
						cultivationEffectData2.ConditionListSrc = ServerDataConverter.ToList((IEnumerable<CultivationStatusConditionBase>)(repeatedField), (Func<CultivationStatusConditionBase, CultivationStatusConditionBase>)(func));
						return result;
					}
					IL_013e:
					func2 = func4;
					repeatedField2 = repeatedField4;
					cultivationEffectData5 = cultivationEffectData8;
					cultivationEffectData4 = cultivationEffectData7;
					num = 2;
					break;
					IL_0161:
					func = func3;
					repeatedField = repeatedField3;
					cultivationEffectData2 = cultivationEffectData6;
					cultivationEffectData = cultivationEffectData3;
					num = 3;
					break;
				}
			}
		}

		public static List<AssistanceCardItemData> ConvertAssistanceCardList(object serverResponse)
		{
			List<AssistanceCardItemData> list2 = default;
			List<AssistanceCardItemData> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogWarning(("服务器响应数据为空"));
					return ServerDataConverter.CreateDefaultAssistanceCardList();
				}
				new List<AssistanceCardItemData>();
				if (serverResponse == null)
				{
					num = 0;
					continue;
				}
				try
				{
					num = 0;
										goto __obf_state_114_1;
					__obf_state_114_3:
						if (list2.Count > 0)
						{
							goto __obf_state_114_2;
						}
						goto IL_0103;
					__obf_state_114_6:
						list2 = ServerDataConverter.TryConvertByReflection((serverResponse));
						if (list2 != null)
						{
							goto __obf_state_114_3;
						}
						goto IL_0103;
					__obf_state_114_1:
						if (list.Count > 0)
						{
							goto __obf_state_114_5;
						}
						goto IL_00b4;
					__obf_state_114_2:
						return list2;
					__obf_state_114_5:
						return list;
					__obf_state_114_default:
						list = ServerDataConverter.TryConvertFromKnownStructure((serverResponse));
						if (list != null)
						{
							goto __obf_state_114_1;
						}
						goto IL_00b4;
					__obf_state_114_4:
						{
							UnityEngine.Debug.LogWarning(("无法从服务器数据转换协助卡，使用默认数据"));
							return ServerDataConverter.CreateDefaultAssistanceCardList();
						}
					IL_0103:
						goto __obf_state_114_4;
					IL_00b4:
						goto __obf_state_114_6;


				}
				catch (Exception)
				{
					switch (0)
					{
					default:
						UnityEngine.Debug.LogError(("转换协助卡数据异常: "));
						return ServerDataConverter.CreateDefaultAssistanceCardList();
					}
				}
			}
		}

		private static List<AssistanceCardItemData> TryConvertFromKnownStructure(object serverResponse)
		{
			List<AssistanceCardItemData> list = new List<AssistanceCardItemData>();
			try
			{
				int num = 5;
				IList list2 = default;
				AssistanceCardItemData assistanceCardItemData = default;
				while (true)
				{
					switch (num)
					{
					case 8:
						num = ((!(serverResponse.GetType().Name == "AssistCardInfoRsp")) ? 2 : 3);
						break;
					case 7:
						if (list2.Count > 0)
						{
							num = 1;
							break;
						}
						goto end_IL_000d;
					case 6:
						return ServerDataConverter.ConvertZoneCultivateAssistInfoResponse((serverResponse));
					default:
						num = ((serverResponse.GetType().Name == "CultivateAssistInfoRsp") ? 4 : 0);
						break;
					case 4:
						return ServerDataConverter.ConvertCultivateAssistInfoResponse((serverResponse));
					case 2:
						list2 = ServerDataConverter.GetCardListFromResponse((serverResponse));
						if (list2 != null)
						{
							num = 7;
							break;
						}
						goto end_IL_000d;
					case 3:
						return ServerDataConverter.ConvertAssistCardInfoResponse((serverResponse));
					case 0:
						num = ((!(serverResponse.GetType().Name == "ZoneCultivateAssistInfoResponse")) ? 8 : 6);
						break;
					case 1:
					{
						IEnumerator enumerator = list2.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01b2:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0166;
										}
										num = 0;
										continue;
									case 1:
										list.Add(assistanceCardItemData);
										break;
									default:
										assistanceCardItemData = ServerDataConverter.ConvertSingleCardData((enumerator.Current));
										if (assistanceCardItemData != null)
										{
											num = 1;
											continue;
										}
										break;
									}
									goto IL_01b2;
									continue;
									end_IL_0166:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						return 0 switch
						{
							_ => list, 
						};
					}
					}
					continue;
					end_IL_000d:
					break;
				}
			}
			catch (Exception)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.LogWarning(("已知结构转换失败: "));
					break;
				}
			}
			return list;
		}

		private static IList GetCardListFromResponse(object serverResponse)
		{
			try
			{
				int num = 5;
				IList list = default;
				string[] array = default;
				int num2 = default;
				PropertyInfo property2 = default;
				System.Type type2 = default;
				object value = default;
				string[] array2 = default;
				PropertyInfo property3 = default;
				PropertyInfo property = default;
				while (true)
				{
					switch (num)
					{
					case 4:
						UnityEngine.Debug.Log(("找到卡牌列表属性: , 数量: "));
						return list;
					case 0:
					{
						string name = array[num2];
						property2 = type2.GetProperty(name);
						if (property2 != null)
						{
							num = 14;
							break;
						}
						goto IL_0272;
					}
					case 6:
						if (num2 >= array.Length)
						{
							goto end_IL_0007;
						}
						num = 0;
						break;
					case 7:
						if (list.Count > 0)
						{
							num = 4;
							break;
						}
						goto IL_00aa;
					case 13:
						value = property2.GetValue(serverResponse);
						if (value != null)
						{
							num = 8;
							break;
						}
						goto IL_0272;
					case 11:
						num = ((num2 < array.Length) ? 12 : 15);
						break;
					default:
					{
						type2 = serverResponse.GetType();
						string[] array3 = new string[7];
						array3[0] = "AssistCards";
						array3[1] = "CardList";
						array3[2] = "Cards";
						array3[3] = "AssistCardList";
						array3[4] = "CultivateCards";
						array3[5] = "CultivateAssistCards";
						array3[6] = "CardInfos";
						array2 = array3;
						array = array2;
						num2 = 0;
						goto IL_0104;
					}
					case 9:
						num2 += 1;
						goto IL_0104;
					case 3:
						num2 += 1;
						goto IL_0245;
					case 8:
						property3 = value.GetType().GetProperty("Count");
						if (property3 != null)
						{
							num = 10;
							break;
						}
						goto IL_0272;
					case 2:
						UnityEngine.Debug.Log(("找到 RepeatedField 卡牌列表: 数量: "));
						return value as IList;
					case 12:
					{
						string name2 = array[num2];
						property = type2.GetProperty(name2);
						if (property != null)
						{
							num = 1;
							break;
						}
						goto IL_00aa;
					}
					case 15:
						array = array2;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0245;
					case 10:
						if ((int)property3.GetValue(value) > 0)
						{
							num = 2;
							break;
						}
						goto IL_0272;
					case 14:
						if (property2.PropertyType.IsGenericType)
						{
							num = 13;
							break;
						}
						goto IL_0272;
					case 1:
						{
							list = property.GetValue(serverResponse) as IList;
							if (list != null)
							{
								num = 7;
								break;
							}
							goto IL_00aa;
						}
						IL_00aa:
						num = 9;
						break;
						IL_0245:
						num = 6;
						break;
						IL_0104:
						num = 11;
						break;
						IL_0272:
						num = 3;
						break;
					}
					continue;
					end_IL_0007:
					break;
				}
			}
			catch (Exception)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.LogWarning(("获取卡牌列表失败: "));
					break;
				}
			}
			return null;
		}

		private static List<AssistanceCardItemData> ConvertCultivateAssistInfoResponse(object response)
		{
			List<AssistanceCardItemData> list = new List<AssistanceCardItemData>();
			try
			{
				int num = 0;
				IList list2 = default;
				AssistanceCardItemData assistanceCardItemData = default;
				while (true)
				{
					switch (num)
					{
					default:
						list2 = ServerDataConverter.GetCardListFromResponse((response));
						if (list2 != null)
						{
							goto IL_001e;
						}
						break;
					case 1:
					{
						IEnumerator enumerator = list2.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0094:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0054;
										}
										num = 1;
										continue;
									default:
										assistanceCardItemData = ServerDataConverter.ConvertSingleCardData((enumerator.Current));
										if (assistanceCardItemData != null)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										list.Add(assistanceCardItemData);
										break;
									}
									goto IL_0094;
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						break;
					}
					}
					break;
					IL_001e:
					num = 1;
				}
				switch (0)
				{
				default:
					ServerDataConverter.TrySetEquipStatus((response), (List<AssistanceCardItemData>)(list));
					break;
				}
			}
			catch (Exception)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.LogWarning(("转换 CultivateAssistInfoRsp 失败: "));
					break;
				}
			}
			return list;
		}

		private static List<AssistanceCardItemData> ConvertZoneCultivateAssistInfoResponse(object response)
		{
			List<AssistanceCardItemData> list = new List<AssistanceCardItemData>();
			try
			{
				int num = 2;
				PropertyInfo property = default;
				IList list2 = default;
				AssistanceCardItemData assistanceCardItemData = default;
				while (true)
				{
					switch (num)
					{
					default:
						property = response.GetType().GetProperty("AssistCards");
						if (property != null)
						{
							num = 0;
							continue;
						}
						break;
					case 0:
						list2 = property.GetValue(response) as IList;
						if (list2 != null)
						{
							num = 1;
							continue;
						}
						break;
					case 1:
					{
						IEnumerator enumerator = list2.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c4:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0082;
										}
										num = 2;
										continue;
									default:
										assistanceCardItemData = ServerDataConverter.ConvertSingleCardData((enumerator.Current));
										if (assistanceCardItemData != null)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										list.Add(assistanceCardItemData);
										break;
									}
									goto IL_00c4;
									continue;
									end_IL_0082:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						break;
					}
					}
					break;
				}
				num = 3;
				RepeatedField<int> repeatedField = default;
				PropertyInfo propertyInfo = default;
				PropertyInfo propertyInfo2 = default;
				while (true)
				{
					PropertyInfo property2;
					switch (num)
					{
					case 0:
						property2 = response.GetType().GetProperty("EquippedIds");
						break;
					case 5:
						repeatedField = propertyInfo.GetValue(response) as RepeatedField<int>;
						if (repeatedField != null)
						{
							num = 4;
							continue;
						}
						goto end_IL_0121;
					case 2:
						ServerDataConverter.SetEquipStatus((List<AssistanceCardItemData>)(list), (RepeatedField<int>)(repeatedField));
						goto end_IL_0121;
					default:
						property2 = response.GetType().GetProperty("EquipAssistIds");
						if ((object)property2 == null)
						{
							propertyInfo2 = property2;
							num = 0;
							continue;
						}
						break;
					case 1:
						propertyInfo = propertyInfo2;
						if (propertyInfo != null)
						{
							num = 5;
							continue;
						}
						goto end_IL_0121;
					case 4:
						if (((RepeatedField<int>)(repeatedField)).Count > 0)
						{
							num = 2;
							continue;
						}
						goto end_IL_0121;
					}
					propertyInfo2 = property2;
					num = 1;
					continue;
					end_IL_0121:
					break;
				}
			}
			catch (Exception)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.LogWarning(("转换 ZoneCultivateAssistInfoResponse 失败: "));
					break;
				}
			}
			return list;
		}

		private static List<AssistanceCardItemData> ConvertAssistCardInfoResponse(object response)
		{
			List<AssistanceCardItemData> list = new List<AssistanceCardItemData>();
			try
			{
				int num = 1;
				IList list2 = default;
				AssistanceCardItemData assistanceCardItemData = default;
				while (true)
				{
					switch (num)
					{
					default:
						list2 = ServerDataConverter.GetCardListFromResponse((response));
						if (list2 != null)
						{
							goto IL_0032;
						}
						break;
					case 0:
					{
						IEnumerator enumerator = list2.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0094:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0054;
										}
										num = 0;
										continue;
									default:
										assistanceCardItemData = ServerDataConverter.ConvertSingleCardData((enumerator.Current));
										if (assistanceCardItemData != null)
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										list.Add(assistanceCardItemData);
										break;
									}
									goto IL_0094;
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						break;
					}
					}
					break;
					IL_0032:
					num = 0;
				}
			}
			catch (Exception)
			{
				switch (0)
				{
				default:
					UnityEngine.Debug.LogWarning(("转换 AssistCardInfoRsp 失败: "));
					break;
				}
			}
			return list;
		}

		private static AssistanceCardItemData ConvertSingleCardData(object serverCard)
		{
			if (serverCard == null)
			{
				return null;
			}
			try
			{
				int num = 0;
				AssistanceCardItemData assistanceCardItemData2 = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						serverCard.GetType();
						assistanceCardItemData2 = new AssistanceCardItemData
						{
							RelatedItems = new List<CardItemData>()
						};
						AssistanceCardItemData assistanceCardItemData6 = assistanceCardItemData2;
						string[] array5 = new string[4];
						array5[0] = "Id";
						array5[1] = "CardId";
						array5[2] = "AssistId";
						array5[3] = "ItemId";
						assistanceCardItemData6.CardId = ServerDataConverter.GetPropertyValueInt((serverCard), (array5));
						num = ((assistanceCardItemData2.CardId == 0) ? 1 : 2);
						break;
					}
					case 1:
						UnityEngine.Debug.LogWarning(("卡牌ID为0，跳过此卡牌"));
						return null;
					case 2:
					{
						AssistanceCardItemData assistanceCardItemData = assistanceCardItemData2;
						string[] array = new string[2];
						array[0] = "Level";
						array[ExprUtility.Xor((-2097817526), (-2097817525))] = "CardLevel";
						assistanceCardItemData.Level = ServerDataConverter.GetPropertyValueInt((serverCard), (array));
						AssistanceCardItemData assistanceCardItemData3 = assistanceCardItemData2;
						string[] array2 = new string[3];
						array2[0] = "Star";
						array2[ExprUtility.Xor((-2097817526), (-2097817525))] = "StarLevel";
						array2[2] = "Rarity";
						assistanceCardItemData3.StarLevel = ServerDataConverter.GetPropertyValueInt((serverCard), (array2));
						AssistanceCardItemData assistanceCardItemData4 = assistanceCardItemData2;
						string[] array3 = new string[3];
						array3[0] = "Exp";
						array3[ExprUtility.Xor((-2097817526), (-2097817525))] = "CurrentExp";
						array3[2] = "Experience";
						assistanceCardItemData4.CurrentExp = ServerDataConverter.GetPropertyValueInt((serverCard), (array3));
						AssistanceCardItemData assistanceCardItemData5 = assistanceCardItemData2;
						string[] array4 = new string[3];
						array4[0] = "Score";
						array4[1] = "ItemCount";
						array4[2] = "Count";
						assistanceCardItemData5.Score = ServerDataConverter.GetPropertyValueInt((serverCard), (array4));
						assistanceCardItemData2.CardName = ServerDataConverter.GetCardName((assistanceCardItemData2.CardId));
						assistanceCardItemData2.MaxExp = ServerDataConverter.CalculateMaxExp((assistanceCardItemData2.Level));
						assistanceCardItemData2.ison = (byte)(0) != 0;
						Debuger.Log((string)("转换卡牌: ID= 名称= + clientCard.CardName + "));
						return assistanceCardItemData2;
					}
					}
				}
			}
			catch (Exception)
			{
				switch (0)
				{
				default:
					Debuger.LogWarning((string)("转换单个卡牌数据失败: "));
					return null;
				}
			}
		}

		private static void SetEquipStatus(List<AssistanceCardItemData> cardList, RepeatedField<int> equipIds)
		{
			if (cardList == null || equipIds == null)
			{
				return;
			}
			switch (0)
			{
			default:
			{
				HashSet<int> hashSet = new HashSet<int>(equipIds);
				List<AssistanceCardItemData>.Enumerator enumerator = cardList.GetEnumerator();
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
								return;
							}
							break;
						}
						AssistanceCardItemData current = enumerator.Current;
						current.ison = ((HashSet<int>)(hashSet)).Contains((current.CardId));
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

		private static void TrySetEquipStatus(object response, List<AssistanceCardItemData> cardList)
		{
			try
			{
				RepeatedField<int> repeatedField = default;
				PropertyInfo property = default;
				int num2 = default;
				System.Type type2 = default;
				string[] array = default;
								goto __obf_state_115_default;
				__obf_state_115_0:
					repeatedField = property.GetValue(response) as RepeatedField<int>;
					if (repeatedField != null)
					{
						goto __obf_state_115_2;
					}
					goto IL_0146;
				__obf_state_115_5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00dc;
				__obf_state_115_default:
					{
						type2 = response.GetType();
						string[] array2 = new string[4];
						array2[0] = "EquipAssistIds";
						array2[1] = "EquippedIds";
						array2[2] = "EquipIds";
						array2[3] = "EquippedCardIds";
						array = array2;
						num2 = 0;
						goto IL_00dc;
					}
				__obf_state_115_6:
					if (num2 >= array.Length)
					{
						return;
					}
					goto __obf_state_115_3;
				__obf_state_115_3:
					{
						string name = array[num2];
						property = type2.GetProperty(name);
						if (property != null)
						{
							goto __obf_state_115_0;
						}
						goto IL_0146;
					}
				__obf_state_115_2:
					if (((RepeatedField<int>)(repeatedField)).Count > 0)
					{
						goto __obf_state_115_4;
					}
					goto IL_0146;
				__obf_state_115_4:
					{
						ServerDataConverter.SetEquipStatus((List<AssistanceCardItemData>)(cardList), (RepeatedField<int>)(repeatedField));
						Debuger.Log((string)("设置装备状态，装备数量: "));
						return;
					}
				IL_00dc:
					goto __obf_state_115_6;
				IL_0146:
					goto __obf_state_115_5;


			}
			catch (Exception)
			{
				switch (0)
				{
				}
				Debuger.LogWarning((string)("设置装备状态失败"));
			}
		}

		private static int GetPropertyValueInt(object obj, params string[] propertyNames)
		{
			int num = 1;
			string[] array = default;
			int num2 = default;
			PropertyInfo property = default;
			object value = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = propertyNames;
					num2 = 0;
					goto IL_011c;
				case 0:
					{
						string name = array[num2];
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								default:
									property = obj.GetType().GetProperty(name);
									if (property != null)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									return Convert.ToInt32(value);
								case 1:
									value = property.GetValue(obj);
									if (value != null)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									if (property.CanRead)
									{
										num = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						catch
						{
							switch (0)
							{
							case 0:
								break;
							}
						}
						num = 2;
						goto IL_00f3;
					}
					IL_012e:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_011c;
					IL_011c:
					num = 1;
					goto IL_00f3;
					IL_00f3:
					while (true)
					{
						switch (num)
						{
						case 1:
							if (num2 >= array.Length)
							{
								goto IL_0125;
							}
							goto end_IL_00f3;
						case 0:
							return 0;
						}
						goto IL_012e;
						IL_0125:
						num = 0;
						continue;
						end_IL_00f3:
						break;
					}
					num = 0;
					break;
				}
			}
		}

		private static string GetPropertyValueString(object obj, params string[] propertyNames)
		{
			int num = 0;
			string[] array = default;
			int num2 = default;
			PropertyInfo property = default;
			object value = default;
			while (true)
			{
				switch (num)
				{
				default:
					array = propertyNames;
					num2 = 0;
					goto IL_0128;
				case 1:
					{
						string name = array[num2];
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									property = obj.GetType().GetProperty(name);
									if (property != null)
									{
										num = 0;
										continue;
									}
									break;
								case 3:
									value = property.GetValue(obj);
									if (value != null)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									return value.ToString();
								case 0:
									if (property.CanRead)
									{
										num = 3;
										continue;
									}
									break;
								}
								break;
							}
						}
						catch
						{
							switch (0)
							{
							case 0:
								break;
							}
						}
						num = 0;
						goto IL_00f3;
					}
					IL_00f3:
					switch (num)
					{
					case 1:
						if (num2 >= array.Length)
						{
							return null;
						}
						goto end_IL_0009;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0128;
					IL_0128:
					num = 1;
					goto IL_00f3;
					end_IL_0009:
					break;
				}
				num = 1;
			}
		}

		private static List<AssistanceCardItemData> TryConvertByReflection(object serverResponse)
		{
			return new List<AssistanceCardItemData>();
		}

		private static string GetCardName(int cardId)
		{
			try
			{
				int num = 2;
				CAssistConf cAssistConf2 = default;
				object obj3 = default;
				object result = default;
				while (true)
				{
					object obj;
					object obj2;
					switch (num)
					{
					case 0:
						obj = ((CAssistConf)(cAssistConf2)).Name;
						goto IL_0086;
					case 1:
						obj2 = obj3;
						if (obj2 == null)
						{
							result = obj2;
							num = 4;
							break;
						}
						goto IL_009f;
					default:
					{
						CAssistConf cAssistConf = ((TbAssistConf)(((Tables)(CfgManager.tables)).TbAssistConf)).GetOrDefault((cardId));
						if (cAssistConf == null)
						{
							cAssistConf2 = cAssistConf;
							num = 5;
						}
						else
						{
							cAssistConf2 = cAssistConf;
							num = 0;
						}
						break;
					}
					case 4:
						obj2 = "卡牌_";
						goto IL_009f;
					case 5:
						obj = null;
						goto IL_0086;
					case 3:
						{
							return (string)result;
						}
						IL_009f:
						result = obj2;
						num = 3;
						break;
						IL_0086:
						obj3 = obj;
						num = 1;
						break;
					}
				}
			}
			catch
			{
				return 0 switch
				{
					_ => "卡牌_", 
				};
			}
		}

		private static int CalculateMaxExp(int level)
		{
			return ExprUtility.Add((-2060908889), (2060908989)) * level;
		}

		public static List<AssistanceCardItemData> CreateDefaultAssistanceCardList()
		{
			return new List<AssistanceCardItemData>
			{
				new AssistanceCardItemData
				{
					CardId = ExprUtility.Xor((-2097817526), (-2097817525)),
					CardName = "默认卡牌",
					Level = ExprUtility.Xor((-2097817526), (-2097817525)),
					StarLevel = (1),
					Score = 100,
					CurrentExp = ExprUtility.Multiply((-1691519837), (0)),
					MaxExp = ExprUtility.Add((-2060908889), (2060908989)),
					ison = ((byte)(0) != 0),
					RelatedItems = new List<CardItemData>()
				}
			};
		}

		public static List<AssistanceCardItemData> GetCultivateAssistCardUP(object data)
		{
			return ServerDataConverter.ConvertAssistanceCardList((data));
		}

		public static List<AssistanceCardItemData> CreateDefaultCardData()
		{
			return ServerDataConverter.CreateDefaultAssistanceCardList();
		}

		public static AssistanceCardItemData CreateClientCardData(int cardId)
		{
			return new AssistanceCardItemData
			{
				CardId = cardId,
				CardName = ServerDataConverter.GetCardName((cardId)),
				Level = (1),
				StarLevel = (1),
				Score = 100,
				CurrentExp = ExprUtility.Multiply((-1691519837), (0)),
				MaxExp = ExprUtility.Add((-2060908889), (2060908989)),
				ison = ((byte)(0) != 0),
				RelatedItems = new List<CardItemData>()
			};
		}

		public static ItemData GetItemData(ItemMsg info)
		{
			ItemData itemData = new ItemData();
			((ItemData)(itemData)).ItemID = (((ItemMsg)(info)).Id);
			((ItemData)(itemData)).Count = (((ItemMsg)(info)).Count);
			((ItemData)(itemData)).ChangeCount = (((ItemMsg)(info)).ChangeCount);
			((ItemData)(itemData)).BagType = (EnumItemBagType)(((ItemMsg)(info)).BagType);
			((ItemData)(itemData)).State = (((ItemMsg)(info)).State);
			((ItemData)(itemData)).ExpiredTime = (((ItemMsg)(info)).ExpiredTime);
			((ItemData)(itemData)).Pos = (((ItemMsg)(info)).Pos);
			return itemData;
		}

		public static void FillItemData(ItemMsg info, ItemData data)
		{
			((ItemData)(data)).ItemID = (((ItemMsg)(info)).Id);
			((ItemData)(data)).Count = (((ItemMsg)(info)).Count);
			((ItemData)(data)).ChangeCount = (((ItemMsg)(info)).ChangeCount);
			((ItemData)(data)).BagType = (EnumItemBagType)(((ItemMsg)(info)).BagType);
			((ItemData)(data)).State = (((ItemMsg)(info)).State);
			((ItemData)(data)).ExpiredTime = (((ItemMsg)(info)).ExpiredTime);
			((ItemData)(data)).Pos = (((ItemMsg)(info)).Pos);
		}
	}
}
