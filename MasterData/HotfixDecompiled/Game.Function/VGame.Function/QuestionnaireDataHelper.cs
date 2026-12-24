namespace VGame.Function
{
	public static class QuestionnaireDataHelper
	{
		public static bool HasDisplayableQuestionnaire(ActivityData data)
		{
			return QuestionnaireDataHelper.SelectCurrent((ActivityData)(data)) != null;
		}

		public static QuestionnaireDisplayData SelectCurrent(ActivityData data)
		{
			object obj;
			if (data == null)
			{
				obj = null;
				goto IL_053f;
			}
			int num = 19;
			goto IL_000c;
			IL_000c:
			List<QuestionnaireDisplayData> list12 = default;
			QuestionnaireDisplayData questionnaireDisplayData20 = default;
			QuestionnaireDisplayData questionnaireDisplayData19 = default;
			Cfg.Act.Reward reward = default;
			List<QuestionnaireDisplayData> list14 = default;
			QuestionnaireDisplayData questionnaireDisplayData22 = default;
			QuestionnaireDisplayData questionnaireDisplayData24 = default;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			List<QuestionnaireDisplayData> list16 = default;
			QuestionnaireDisplayData questionnaireDisplayData26 = default;
			QuestionnaireDisplayData questionnaireDisplayData28 = default;
			int num6 = default;
			Dictionary<int, CQuestionnaire> dictionary = default;
			List<QuestionnaireDisplayData> list = default;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			QuestionnaireState questionnaireState = default;
			List<QuestionnaireDisplayData> list8 = default;
			QuestionnaireDisplayData questionnaireDisplayData13 = default;
			QuestionnaireDisplayData questionnaireDisplayData12 = default;
			CQuestionnaire value = default;
			List<QuestionnaireDisplayData> list4 = default;
			QuestionnaireDisplayData questionnaireDisplayData5 = default;
			QuestionnaireDisplayData questionnaireDisplayData4 = default;
			List<QuestionnaireDisplayData> list9 = default;
			QuestionnaireDisplayData questionnaireDisplayData15 = default;
			QuestionnaireDisplayData questionnaireDisplayData14 = default;
			int priority = default;
			QuestionnaireDisplayData questionnaireDisplayData35 = default;
			QuestionnaireDisplayData questionnaireDisplayData33 = default;
			List<QuestionnaireDisplayData> list20 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			List<QuestionnaireDisplayData> list23 = default;
			QuestionnaireDisplayData questionnaireDisplayData39 = default;
			QuestionnaireDisplayData questionnaireDisplayData41 = default;
			CQuestionnaire cQuestionnaire2 = default;
			CActTaskConfig cActTaskConfig2 = default;
			object obj9 = default;
			object url = default;
			List<QuestionnaireDisplayData> list25 = default;
			QuestionnaireDisplayData questionnaireDisplayData43 = default;
			QuestionnaireDisplayData questionnaireDisplayData44 = default;
			CQuestionnaire cQuestionnaire3 = default;
			object obj8 = default;
			object obj2 = default;
			List<QuestionnaireDisplayData> list18 = default;
			QuestionnaireDisplayData questionnaireDisplayData30 = default;
			QuestionnaireDisplayData questionnaireDisplayData31 = default;
			int num5 = default;
			List<QuestionnaireDisplayData> list11 = default;
			QuestionnaireDisplayData questionnaireDisplayData17 = default;
			QuestionnaireDisplayData questionnaireDisplayData18 = default;
			int rewardItemId = default;
			List<QuestionnaireDisplayData> list7 = default;
			QuestionnaireDisplayData questionnaireDisplayData9 = default;
			QuestionnaireDisplayData questionnaireDisplayData11 = default;
			object obj5 = default;
			List<QuestionnaireDisplayData> list3 = default;
			QuestionnaireDisplayData questionnaireDisplayData2 = default;
			QuestionnaireDisplayData questionnaireDisplayData3 = default;
			int questionnaireKey = default;
			while (true)
			{
				List<QuestionnaireDisplayData> list26;
				QuestionnaireDisplayData questionnaireDisplayData45;
				QuestionnaireDisplayData questionnaireDisplayData46;
				int num7;
				List<QuestionnaireDisplayData> list13;
				QuestionnaireDisplayData questionnaireDisplayData21;
				QuestionnaireDisplayData questionnaireDisplayData23;
				int num3;
				List<QuestionnaireDisplayData> list15;
				QuestionnaireDisplayData questionnaireDisplayData25;
				QuestionnaireDisplayData questionnaireDisplayData27;
				int num4;
				List<QuestionnaireDisplayData> list6;
				QuestionnaireDisplayData questionnaireDisplayData8;
				QuestionnaireDisplayData questionnaireDisplayData10;
				object obj4;
				List<QuestionnaireDisplayData> list5;
				QuestionnaireDisplayData questionnaireDisplayData6;
				QuestionnaireDisplayData questionnaireDisplayData7;
				int num2;
				object obj3;
				List<QuestionnaireDisplayData> list22;
				QuestionnaireDisplayData questionnaireDisplayData38;
				QuestionnaireDisplayData questionnaireDisplayData40;
				CQuestionnaire cQuestionnaire;
				object obj7;
				List<QuestionnaireDisplayData> list19;
				QuestionnaireDisplayData questionnaireDisplayData32;
				QuestionnaireDisplayData questionnaireDisplayData34;
				object obj6;
				List<QuestionnaireDisplayData> list21;
				QuestionnaireDisplayData questionnaireDisplayData36;
				QuestionnaireDisplayData questionnaireDisplayData37;
				switch (num)
				{
				case 21:
					list26 = list12;
					questionnaireDisplayData45 = questionnaireDisplayData20;
					questionnaireDisplayData46 = questionnaireDisplayData19;
					num7 = ((Cfg.Act.Reward)(reward)).Count;
					goto IL_06db;
				case 14:
					list13 = list14;
					questionnaireDisplayData21 = questionnaireDisplayData22;
					questionnaireDisplayData23 = questionnaireDisplayData24;
					num3 = ((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).TaskId;
					goto IL_0591;
				case 33:
					list15 = list16;
					questionnaireDisplayData25 = questionnaireDisplayData26;
					questionnaireDisplayData27 = questionnaireDisplayData28;
					num4 = 0;
					goto IL_06a3;
				case 15:
					num6 += 1;
					goto IL_0338;
				case 8:
					dictionary = QuestionnaireDataHelper.BuildConfigByTaskId((ActivityData)(data));
					list = new List<QuestionnaireDisplayData>(((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count);
					num6 = 0;
					goto IL_0338;
				case 35:
					zoneActTaskDataItemMsg = ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField))[(num6)];
					questionnaireState = QuestionnaireDataHelper.ToState((EnumTaskStatusType)(((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).Status));
					if (questionnaireState != (QuestionnaireState)3)
					{
						num = 6;
						continue;
					}
					goto IL_03e2;
				case 34:
					if (list.Count != 0)
					{
						num = 12;
						continue;
					}
					return null;
				case 10:
					num = ((num6 >= ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count) ? 34 : 35);
					continue;
				case 9:
					list6 = list8;
					questionnaireDisplayData8 = questionnaireDisplayData13;
					questionnaireDisplayData10 = questionnaireDisplayData12;
					obj4 = string.Empty;
					goto IL_0629;
				case 23:
					list13 = list14;
					questionnaireDisplayData21 = questionnaireDisplayData22;
					questionnaireDisplayData23 = questionnaireDisplayData24;
					num3 = ((CQuestionnaire)(value)).QuestionnaireID;
					goto IL_0591;
				case 7:
					list5 = list4;
					questionnaireDisplayData6 = questionnaireDisplayData5;
					questionnaireDisplayData7 = questionnaireDisplayData4;
					num2 = ((CQuestionnaire)(value)).Priority;
					goto IL_05c9;
				case 26:
					obj3 = ((RepeatedField<Cfg.Act.Reward>)(((CActTaskConfig)(((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).TaskCfg)).RewardList))[(0)];
					goto IL_054d;
				case 1:
				{
					List<QuestionnaireDisplayData> list28 = list9;
					QuestionnaireDisplayData questionnaireDisplayData48 = questionnaireDisplayData15;
					questionnaireDisplayData14.Priority = priority;
					if (value == null)
					{
						questionnaireDisplayData35 = questionnaireDisplayData48;
						questionnaireDisplayData33 = questionnaireDisplayData48;
						list20 = list28;
						num = 13;
					}
					else
					{
						questionnaireDisplayData35 = questionnaireDisplayData48;
						questionnaireDisplayData33 = questionnaireDisplayData48;
						list20 = list28;
						num = 28;
					}
					continue;
				}
				case 11:
					obj = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					break;
				case 22:
					list22 = list23;
					questionnaireDisplayData38 = questionnaireDisplayData39;
					questionnaireDisplayData40 = questionnaireDisplayData41;
					cQuestionnaire = cQuestionnaire2;
					obj7 = ((CActTaskConfig)(cActTaskConfig2)).Title;
					goto IL_0669;
				case 29:
					if (((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count == 0)
					{
						goto IL_04f4;
					}
					num = 8;
					continue;
				case 13:
					list19 = list20;
					questionnaireDisplayData32 = questionnaireDisplayData33;
					questionnaireDisplayData34 = questionnaireDisplayData35;
					obj6 = null;
					goto IL_0601;
				default:
				{
					ZoneActClientDetailInfo detail = data.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 20;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 11;
					}
					continue;
				}
				case 6:
					dictionary.TryGetValue(((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).TaskId, out value);
					if (((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).TaskCfg != null)
					{
						num = 31;
						continue;
					}
					goto IL_04bd;
				case 20:
					obj = null;
					break;
				case 30:
					list5 = list4;
					questionnaireDisplayData6 = questionnaireDisplayData5;
					questionnaireDisplayData7 = questionnaireDisplayData4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_05c9;
				case 0:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj9;
					if (repeatedField != null)
					{
						num = 29;
						continue;
					}
					goto IL_04f4;
				case 2:
				{
					List<QuestionnaireDisplayData> list27 = list8;
					QuestionnaireDisplayData questionnaireDisplayData47 = questionnaireDisplayData13;
					questionnaireDisplayData12.Url = (string)url;
					CQuestionnaire cQuestionnaire4 = value;
					CActTaskConfig cActTaskConfig = ((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).TaskCfg;
					if (cActTaskConfig == null)
					{
						cActTaskConfig2 = cActTaskConfig;
						cQuestionnaire2 = cQuestionnaire4;
						questionnaireDisplayData41 = questionnaireDisplayData47;
						questionnaireDisplayData39 = questionnaireDisplayData47;
						list23 = list27;
						num = 32;
					}
					else
					{
						cActTaskConfig2 = cActTaskConfig;
						cQuestionnaire2 = cQuestionnaire4;
						questionnaireDisplayData41 = questionnaireDisplayData47;
						questionnaireDisplayData39 = questionnaireDisplayData47;
						list23 = list27;
						num = 22;
					}
					continue;
				}
				case 24:
					list26 = list12;
					questionnaireDisplayData45 = questionnaireDisplayData20;
					questionnaireDisplayData46 = questionnaireDisplayData19;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_06db;
				case 16:
				{
					List<QuestionnaireDisplayData> list24 = list25;
					QuestionnaireDisplayData questionnaireDisplayData42 = questionnaireDisplayData43;
					questionnaireDisplayData44.Title = QuestionnaireDataHelper.ResolveQuestionnaireTitle((CQuestionnaire)(cQuestionnaire3), (string)(obj8));
					if (reward == null)
					{
						questionnaireDisplayData28 = questionnaireDisplayData42;
						questionnaireDisplayData26 = questionnaireDisplayData42;
						list16 = list24;
						num = 33;
					}
					else
					{
						questionnaireDisplayData28 = questionnaireDisplayData42;
						questionnaireDisplayData26 = questionnaireDisplayData42;
						list16 = list24;
						num = 27;
					}
					continue;
				}
				case 25:
					list21 = list14;
					questionnaireDisplayData36 = questionnaireDisplayData22;
					questionnaireDisplayData37 = questionnaireDisplayData24;
					if (((CQuestionnaire)(value)).QuestionnaireID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_056d;
					}
					questionnaireDisplayData24 = questionnaireDisplayData37;
					questionnaireDisplayData22 = questionnaireDisplayData36;
					list14 = list21;
					num = 23;
					continue;
				case 32:
					list22 = list23;
					questionnaireDisplayData38 = questionnaireDisplayData39;
					questionnaireDisplayData40 = questionnaireDisplayData41;
					cQuestionnaire = cQuestionnaire2;
					obj7 = null;
					goto IL_0669;
				case 17:
					reward = (Cfg.Act.Reward)obj2;
					list21 = list;
					questionnaireDisplayData36 = new QuestionnaireDisplayData
					{
						ActId = data.ActId,
						TaskId = ((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).TaskId
					};
					questionnaireDisplayData37 = questionnaireDisplayData36;
					if (value != null)
					{
						questionnaireDisplayData24 = questionnaireDisplayData37;
						questionnaireDisplayData22 = questionnaireDisplayData36;
						list14 = list21;
						num = 25;
						continue;
					}
					goto IL_056d;
				case 31:
					if (((RepeatedField<Cfg.Act.Reward>)(((CActTaskConfig)(((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).TaskCfg)).RewardList)).Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 26;
						continue;
					}
					goto IL_04bd;
				case 28:
					list19 = list20;
					questionnaireDisplayData32 = questionnaireDisplayData33;
					questionnaireDisplayData34 = questionnaireDisplayData35;
					obj6 = ((CQuestionnaire)(value)).Url;
					goto IL_0601;
				case 18:
				{
					List<QuestionnaireDisplayData> list17 = list18;
					QuestionnaireDisplayData questionnaireDisplayData29 = questionnaireDisplayData30;
					questionnaireDisplayData31.RewardCount = num5;
					questionnaireDisplayData29.State = questionnaireState;
					list17.Add(questionnaireDisplayData29);
					goto IL_03e2;
				}
				case 27:
					list15 = list16;
					questionnaireDisplayData25 = questionnaireDisplayData26;
					questionnaireDisplayData27 = questionnaireDisplayData28;
					num4 = ((Cfg.Act.Reward)(reward)).ItemId;
					goto IL_06a3;
				case 5:
				{
					List<QuestionnaireDisplayData> list10 = list11;
					QuestionnaireDisplayData questionnaireDisplayData16 = questionnaireDisplayData17;
					questionnaireDisplayData18.RewardItemId = rewardItemId;
					if (reward == null)
					{
						questionnaireDisplayData19 = questionnaireDisplayData16;
						questionnaireDisplayData20 = questionnaireDisplayData16;
						list12 = list10;
						num = 24;
					}
					else
					{
						questionnaireDisplayData19 = questionnaireDisplayData16;
						questionnaireDisplayData20 = questionnaireDisplayData16;
						list12 = list10;
						num = 21;
					}
					continue;
				}
				case 3:
					list6 = list7;
					questionnaireDisplayData8 = questionnaireDisplayData9;
					questionnaireDisplayData10 = questionnaireDisplayData11;
					obj4 = obj5;
					if (obj4 == null)
					{
						url = obj4;
						questionnaireDisplayData12 = questionnaireDisplayData10;
						questionnaireDisplayData13 = questionnaireDisplayData8;
						list8 = list6;
						num = 9;
						continue;
					}
					goto IL_0629;
				case 4:
				{
					List<QuestionnaireDisplayData> list2 = list3;
					QuestionnaireDisplayData questionnaireDisplayData = questionnaireDisplayData2;
					questionnaireDisplayData3.QuestionnaireKey = questionnaireKey;
					if (value == null)
					{
						questionnaireDisplayData4 = questionnaireDisplayData;
						questionnaireDisplayData5 = questionnaireDisplayData;
						list4 = list2;
						num = 30;
					}
					else
					{
						questionnaireDisplayData4 = questionnaireDisplayData;
						questionnaireDisplayData5 = questionnaireDisplayData;
						list4 = list2;
						num = 7;
					}
					continue;
				}
				case 12:
					{
						list.Sort(CompareCandidate);
						return list[0];
					}
					IL_054d:
					obj2 = obj3;
					num = 17;
					continue;
					IL_05c9:
					priority = num2;
					questionnaireDisplayData14 = questionnaireDisplayData7;
					questionnaireDisplayData15 = questionnaireDisplayData6;
					list9 = list5;
					num = 1;
					continue;
					IL_0629:
					url = obj4;
					questionnaireDisplayData12 = questionnaireDisplayData10;
					questionnaireDisplayData13 = questionnaireDisplayData8;
					list8 = list6;
					num = 2;
					continue;
					IL_056d:
					questionnaireDisplayData24 = questionnaireDisplayData37;
					questionnaireDisplayData22 = questionnaireDisplayData36;
					list14 = list21;
					num = 14;
					continue;
					IL_06a3:
					rewardItemId = num4;
					questionnaireDisplayData18 = questionnaireDisplayData27;
					questionnaireDisplayData17 = questionnaireDisplayData25;
					list11 = list15;
					num = 5;
					continue;
					IL_0591:
					questionnaireKey = num3;
					questionnaireDisplayData3 = questionnaireDisplayData23;
					questionnaireDisplayData2 = questionnaireDisplayData21;
					list3 = list13;
					num = 4;
					continue;
					IL_06db:
					num5 = num7;
					questionnaireDisplayData31 = questionnaireDisplayData46;
					questionnaireDisplayData30 = questionnaireDisplayData45;
					list18 = list26;
					num = 18;
					continue;
					IL_04bd:
					obj3 = null;
					goto IL_054d;
					IL_03e2:
					num = 15;
					continue;
					IL_0601:
					obj5 = obj6;
					questionnaireDisplayData11 = questionnaireDisplayData34;
					questionnaireDisplayData9 = questionnaireDisplayData32;
					list7 = list19;
					num = 3;
					continue;
					IL_04f4:
					return null;
					IL_0669:
					obj8 = obj7;
					cQuestionnaire3 = cQuestionnaire;
					questionnaireDisplayData44 = questionnaireDisplayData40;
					questionnaireDisplayData43 = questionnaireDisplayData38;
					list25 = list22;
					num = 16;
					continue;
					IL_0338:
					num = 10;
					continue;
				}
				break;
			}
			goto IL_053f;
			IL_053f:
			obj9 = obj;
			num = 0;
			goto IL_000c;
		}

		public unsafe static ActivityData SelectBestAct(IEnumerable<ActivityData> activities, int preferActId, out QuestionnaireDisplayData bestItem)
		{
			int num = 1;
			ActivityData current = default;
			QuestionnaireDisplayData questionnaireDisplayData3 = default;
			int num4 = default;
			while (true)
			{
				ActivityData activityData;
				QuestionnaireDisplayData questionnaireDisplayData;
				int num2;
				ActivityData activityData2;
				QuestionnaireDisplayData questionnaireDisplayData2;
				int num3;
				switch (num)
				{
				default:
					bestItem = null;
					if (activities == null)
					{
						return null;
					}
					break;
				case 0:
					{
						activityData = null;
						questionnaireDisplayData = null;
						num2 = -1;
						activityData2 = null;
						questionnaireDisplayData2 = null;
						num3 = -1;
						using (IEnumerator<ActivityData> enumerator = activities.GetEnumerator())
						{
							while (true)
							{
								IL_00e7:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 7:
										if (current.ActId == preferActId)
										{
											num = 6;
											continue;
										}
										goto IL_00bb;
									default:
										current = enumerator.Current;
										if (QuestionnaireDataHelper.TryGetCandidate((ActivityData)(current), out *(QuestionnaireDisplayData*)((UIntPtr)(&questionnaireDisplayData3)), out *(int*)((UIntPtr)(&num4))))
										{
											num = 7;
											continue;
										}
										break;
									case 5:
										activityData = current;
										questionnaireDisplayData = questionnaireDisplayData3;
										num2 = num4;
										break;
									case 0:
										if (num4 == num2)
										{
											num = 2;
											continue;
										}
										break;
									case 4:
										if (num4 <= num2)
										{
											num = 0;
											continue;
										}
										goto IL_0112;
									case 6:
										activityData2 = current;
										questionnaireDisplayData2 = questionnaireDisplayData3;
										num3 = num4;
										goto IL_00bb;
									case 2:
										if (QuestionnaireDataHelper.CompareWithinTier((ActivityData)(current), (QuestionnaireDisplayData)(questionnaireDisplayData3), (ActivityData)(activityData), (QuestionnaireDisplayData)(questionnaireDisplayData)) >= ExprUtility.Multiply((-1691519837), (0)))
										{
											break;
										}
										goto IL_0112;
									case 1:
										{
											if (enumerator.MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_005b;
										}
										IL_00bb:
										if (activityData != null)
										{
											num = 4;
											continue;
										}
										goto IL_0112;
										IL_0112:
										num = 5;
										continue;
									}
									goto IL_00e7;
									continue;
									end_IL_005b:
									break;
								}
								break;
							}
						}
						if (activityData == null)
						{
							return null;
						}
						if (activityData2 != null)
						{
							num = 1;
							goto IL_0188;
						}
						goto IL_01db;
					}
					IL_01db:
					num = 0;
					goto IL_0188;
					IL_0188:
					while (true)
					{
						switch (num)
						{
						case 2:
							if (num3 == num2)
							{
								num = 3;
								continue;
							}
							break;
						case 3:
							bestItem = questionnaireDisplayData2;
							return activityData2;
						default:
							if (activityData2 != activityData)
							{
								num = 2;
								continue;
							}
							break;
						case 0:
							bestItem = questionnaireDisplayData;
							return activityData;
						}
						break;
					}
					goto IL_01db;
				}
				num = 0;
			}
		}

		private static bool TryGetCandidate(ActivityData act, out QuestionnaireDisplayData item, out int tier)
		{
			int num = 6;
			ref int reference5 = default;
			ref int reference4 = default;
			ref int reference2 = default;
			int num3 = default;
			ref int reference = default;
			int num2 = default;
			while (true)
			{
				ref int reference6;
				int num5;
				ref int reference3;
				int num4;
				switch (num)
				{
				case 4:
					reference6 = ref reference5;
					num5 = 1;
					goto IL_01ff;
				case 8:
					reference3 = ref reference4;
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01d8;
				default:
					item = null;
					tier = 0;
					if (act != null)
					{
						num = 2;
						break;
					}
					goto IL_0149;
				case 2:
					if (act.Type == (EActShowType)6)
					{
						num = 9;
						break;
					}
					goto IL_0149;
				case 14:
					return (byte)(0) != 0;
				case 10:
					if (!act.IsCompleted)
					{
						reference4 = ref tier;
						num = 8;
					}
					else
					{
						reference4 = ref tier;
						num = 5;
					}
					break;
				case 7:
					reference6 = ref reference5;
					num5 = 0;
					goto IL_01ff;
				case 13:
					item = QuestionnaireDataHelper.SelectCurrent((ActivityData)(act));
					num = ((item == null) ? 14 : 1);
					break;
				case 11:
					num = ((act.Detail != null) ? 13 : 10);
					break;
				case 1:
					if (!((QuestionnaireDisplayData)(item)).Actionable)
					{
						reference5 = ref tier;
						num = 7;
					}
					else
					{
						reference5 = ref tier;
						num = 4;
					}
					break;
				case 12:
					return (byte)(0) != 0;
				case 5:
					reference3 = ref reference4;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d8;
				case 15:
					return (byte)(0) != 0;
				case 9:
					num = ((!act.IsVisibleInCenter) ? 12 : 11);
					break;
				case 0:
					reference2 = num3;
					return (byte)(1) != 0;
				case 3:
					{
						reference = num2;
						return (byte)(1) != 0;
					}
					IL_01d8:
					num3 = num4;
					reference2 = ref reference3;
					num = 0;
					break;
					IL_01ff:
					num2 = num5;
					reference = ref reference6;
					num = 3;
					break;
					IL_0149:
					num = 15;
					break;
				}
			}
		}

		private static int CompareWithinTier(ActivityData a, QuestionnaireDisplayData itemA, ActivityData b, QuestionnaireDisplayData itemB)
		{
			return ((itemA != null && itemB != null) ? 0 : 1) switch
			{
				1 => a.ActId.CompareTo(b.ActId), 
				_ => QuestionnaireDataHelper.CompareCandidate((QuestionnaireDisplayData)(itemA), (QuestionnaireDisplayData)(itemB)), 
			};
		}

		private static int CompareCandidate(QuestionnaireDisplayData a, QuestionnaireDisplayData b)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((a.Priority == b.Priority) ? 2 : 0);
					break;
				case 7:
					return 1;
				case 0:
					return b.Priority.CompareTo(a.Priority);
				case 4:
					if (!((QuestionnaireDisplayData)(a)).Actionable)
					{
						num = 7;
						break;
					}
					return -1;
				case 1:
					return a.TaskId.CompareTo(b.TaskId);
				case 2:
					num = ((a.TaskId == b.TaskId) ? 3 : 1);
					break;
				default:
					num = ((((QuestionnaireDisplayData)(a)).Actionable != ((QuestionnaireDisplayData)(b)).Actionable) ? 4 : 5);
					break;
				case 3:
					return a.ActId.CompareTo(b.ActId);
				}
			}
		}

		private static QuestionnaireState ToState(EnumTaskStatusType status)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (QuestionnaireState)(1);
				case 0:
					return (QuestionnaireState)ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (QuestionnaireState)2;
				default:
					num = ((status != (EnumTaskStatusType)ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 4);
					break;
				case 3:
					num = ((status != (EnumTaskStatusType)2) ? 0 : 2);
					break;
				}
			}
		}

		private static string ResolveQuestionnaireTitle(CQuestionnaire cfg, string taskCfgTitle)
		{
			int num;
			if (cfg != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_005d;
			IL_0008:
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					string text = (string)obj2;
					if (string.IsNullOrEmpty(text))
					{
						goto IL_0052;
					}
					return text;
				}
				case 2:
					if (!string.IsNullOrEmpty(taskCfgTitle))
					{
						return taskCfgTitle;
					}
					return string.Empty;
				}
				break;
				IL_0052:
				num = 2;
			}
			obj = ((CQuestionnaire)(cfg)).Name;
			goto IL_005d;
			IL_005d:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		private static Dictionary<int, CQuestionnaire> BuildConfigByTaskId(ActivityData data)
		{
			int num = 16;
			Tables tables = default;
			PropertyInfo propertyInfo = default;
			int num4 = default;
			RepeatedField<CQuestionnaire> repeatedField = default;
			Dictionary<int, CQuestionnaire> dictionary = default;
			CQuestionnaire cQuestionnaire2 = default;
			CQuestionnaire value2 = default;
			PropertyInfo propertyInfo2 = default;
			object obj7 = default;
			IEnumerable enumerable = default;
			object obj = default;
			int num2 = default;
			int num3 = default;
			object obj6 = default;
			ZoneAct5Detail zoneAct5Detail2 = default;
			object obj4 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			CQuestionnaire cQuestionnaire = default;
			CQuestionnaire value = default;
			while (true)
			{
				object obj2;
				object obj3;
				int num5;
				object obj5;
				switch (num)
				{
				case 23:
				{
					PropertyInfo property = tables.GetType().GetProperty("TbQuestionnaire", (BindingFlags)(52));
					if ((object)property == null)
					{
						propertyInfo = property;
						num = 24;
					}
					else
					{
						propertyInfo = property;
						num = 4;
					}
					break;
				}
				case 13:
					if (num4 < ((RepeatedField<CQuestionnaire>)(repeatedField)).Count)
					{
						num = 6;
						break;
					}
					return dictionary;
				case 15:
					if (((CQuestionnaire)(cQuestionnaire2)).Priority > ((CQuestionnaire)(value2)).Priority)
					{
						goto IL_01b6;
					}
					goto IL_022c;
				case 5:
					if (((RepeatedField<CQuestionnaire>)(repeatedField)).Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 10;
						break;
					}
					goto IL_0328;
				case 1:
					obj2 = propertyInfo2.GetValue(obj7);
					goto IL_043b;
				case 11:
					enumerable = obj as IEnumerable;
					if (enumerable == null)
					{
						return dictionary;
					}
					num = 0;
					break;
				case 3:
					dictionary[((CQuestionnaire)(cQuestionnaire2)).TaskID] = cQuestionnaire2;
					goto IL_022c;
				case 27:
					if (dictionary.TryGetValue(((CQuestionnaire)(cQuestionnaire2)).TaskID, out value2))
					{
						num = 15;
						break;
					}
					goto IL_01b6;
				case 18:
					num2 = num3;
					if (num2 <= 0)
					{
						return dictionary;
					}
					if (data == null)
					{
						obj3 = null;
						goto IL_03e7;
					}
					num = 25;
					break;
				case 12:
					obj7 = obj6;
					if (obj7 != null)
					{
						num = 22;
						break;
					}
					return dictionary;
				case 26:
					obj3 = ((ZoneAct5Detail)(zoneAct5Detail2)).Questionnaire;
					goto IL_03e7;
				case 9:
					obj2 = null;
					goto IL_043b;
				case 8:
					repeatedField = (RepeatedField<CQuestionnaire>)obj4;
					if (repeatedField != null)
					{
						num = 5;
						break;
					}
					goto IL_0328;
				case 22:
				{
					PropertyInfo property2 = obj7.GetType().GetProperty("DataList", (BindingFlags)ExprUtility.Add((582985239), (-582985187)));
					if ((object)property2 == null)
					{
						propertyInfo2 = property2;
						num = 9;
					}
					else
					{
						propertyInfo2 = property2;
						num = 1;
					}
					break;
				}
				case 10:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0208;
				case 2:
					num4 += 1;
					goto IL_0208;
				case 21:
					num5 = 0;
					goto IL_03a1;
				case 4:
					obj5 = propertyInfo.GetValue(tables);
					goto IL_0411;
				case 19:
					if (((CQuestionnaire)(cQuestionnaire2)).TaskID > 0)
					{
						num = 27;
						break;
					}
					goto IL_022c;
				case 24:
					obj5 = null;
					goto IL_0411;
				case 14:
					obj3 = null;
					goto IL_03e7;
				case 17:
					tables = CfgManager.tables;
					if (tables == null)
					{
						return dictionary;
					}
					num = 23;
					break;
				case 7:
					obj3 = null;
					goto IL_03e7;
				default:
					dictionary = new Dictionary<int, CQuestionnaire>();
					if (data != null)
					{
						num5 = data.ActId;
						goto IL_03a1;
					}
					num = 21;
					break;
				case 20:
				{
					ZoneAct5Detail zoneAct5Detail = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).Act5Detail;
					if (zoneAct5Detail == null)
					{
						zoneAct5Detail2 = zoneAct5Detail;
						num = 7;
					}
					else
					{
						zoneAct5Detail2 = zoneAct5Detail;
						num = 26;
					}
					break;
				}
				case 6:
					cQuestionnaire2 = ((RepeatedField<CQuestionnaire>)(repeatedField))[(num4)];
					if (cQuestionnaire2 != null)
					{
						num = 19;
						break;
					}
					goto IL_022c;
				case 25:
				{
					ZoneActClientDetailInfo detail = data.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 14;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 20;
					}
					break;
				}
				case 0:
					{
						IEnumerator enumerator = enumerable.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										dictionary[((CQuestionnaire)(cQuestionnaire)).TaskID] = cQuestionnaire;
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 5;
											continue;
										}
										return dictionary;
									case 4:
										if (((CQuestionnaire)(cQuestionnaire)).ActID == num2)
										{
											num = 3;
											continue;
										}
										break;
									default:
										cQuestionnaire = enumerator.Current as CQuestionnaire;
										if (cQuestionnaire != null)
										{
											num = 4;
											continue;
										}
										break;
									case 3:
										if (((CQuestionnaire)(cQuestionnaire)).TaskID > 0)
										{
											num = 6;
											continue;
										}
										break;
									case 6:
										if (dictionary.TryGetValue(((CQuestionnaire)(cQuestionnaire)).TaskID, out value))
										{
											num = 1;
											continue;
										}
										goto IL_052b;
									case 1:
										{
											if (((CQuestionnaire)(cQuestionnaire)).Priority <= ((CQuestionnaire)(value)).Priority)
											{
												break;
											}
											goto IL_052b;
										}
										IL_052b:
										num = 0;
										continue;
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
					}
					IL_043b:
					obj = obj2;
					num = 11;
					break;
					IL_0328:
					num = 17;
					break;
					IL_03e7:
					obj4 = obj3;
					num = 8;
					break;
					IL_01b6:
					num = 3;
					break;
					IL_0411:
					obj6 = obj5;
					num = 12;
					break;
					IL_03a1:
					num3 = num5;
					num = 18;
					break;
					IL_0208:
					num = 13;
					break;
					IL_022c:
					num = 2;
					break;
				}
			}
		}
	}
}
