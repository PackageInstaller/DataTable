namespace VGame.YIUI.ActivityCenter
{
	public static class ActivityClaimRewardHelper
	{
		private static readonly char[] k_TabTitleSeparators;

		public unsafe static ClaimRewardOpenArgs BuildOpenArgs(ActivityData data, string defaultTitle = null, Action<ClaimRewardTabData, ClaimRewardItemData> onGoTo = null)
		{
			object obj;
			if (data == null)
			{
				obj = null;
				goto IL_04ad;
			}
			int num = 28;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			CActTaskConfig cActTaskConfig2 = default;
			ClaimRewardOpenArgs claimRewardOpenArgs4 = default;
			ClaimRewardOpenArgs claimRewardOpenArgs6 = default;
			ClaimRewardOpenArgs claimRewardOpenArgs11 = default;
			ClaimRewardOpenArgs claimRewardOpenArgs12 = default;
			long endTimeMs = default;
			List<ClaimRewardTabData> list = default;
			Action<ClaimRewardTabData, ClaimRewardItemData> onGoTo2 = default;
			ClaimRewardOpenArgs claimRewardOpenArgs2 = default;
			ClaimRewardOpenArgs claimRewardOpenArgs = default;
			string text4 = default;
			object obj3 = default;
			object obj4 = default;
			string text3 = default;
			object obj6 = default;
			string text2 = default;
			RepeatedField<ZoneActTaskDataItemMsg> repeatedField = default;
			int value = default;
			Dictionary<string, int> dictionary = default;
			object obj8 = default;
			int num4 = default;
			ZoneActClientDetailInfo zoneActClientDetailInfo = default;
			ZoneActTaskDataItemMsg zoneActTaskDataItemMsg = default;
			object obj9 = default;
			object obj5 = default;
			while (true)
			{
				object obj2;
				ClaimRewardOpenArgs claimRewardOpenArgs3;
				ClaimRewardOpenArgs claimRewardOpenArgs5;
				long num5;
				ClaimRewardOpenArgs claimRewardOpenArgs7;
				ClaimRewardOpenArgs claimRewardOpenArgs8;
				Action<ClaimRewardTabData, ClaimRewardItemData> action;
				string text5;
				object obj7;
				int num3;
				string text;
				ClaimRewardOpenArgs claimRewardOpenArgs9;
				ClaimRewardOpenArgs claimRewardOpenArgs10;
				switch (num)
				{
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a0;
				case 3:
					obj2 = ((CActTaskConfig)(cActTaskConfig2)).Title;
					goto IL_0511;
				case 8:
					claimRewardOpenArgs3 = claimRewardOpenArgs4;
					claimRewardOpenArgs5 = claimRewardOpenArgs6;
					num5 = ExprUtility.Multiply((((CActConfig)(data.Cfg)).EndTime), (1000));
					goto IL_056b;
				case 33:
					claimRewardOpenArgs7 = claimRewardOpenArgs11;
					claimRewardOpenArgs12.EndTimeMs = endTimeMs;
					claimRewardOpenArgs7.Tabs = list;
					claimRewardOpenArgs7.DefaultIndex = 0;
					claimRewardOpenArgs8 = claimRewardOpenArgs7;
					action = onGoTo;
					if (action == null)
					{
						onGoTo2 = action;
						claimRewardOpenArgs2 = claimRewardOpenArgs8;
						claimRewardOpenArgs = claimRewardOpenArgs7;
						num = 23;
						continue;
					}
					goto IL_058f;
				case 29:
					text5 = Lang.GetText((((CActConfig)(data.Cfg)).Name), (((byte)(0))) != 0);
					goto IL_04e7;
				case 0:
					text4 = (string)obj3;
					goto IL_026c;
				case 13:
					ActivityClaimRewardHelper.SplitTabTitle((string)(obj4), out text4, out text3);
					if (text4 == null)
					{
						num = 27;
						continue;
					}
					goto IL_026c;
				case 22:
					obj7 = obj6;
					num3 = data.ActId;
					goto IL_04d7;
				case 16:
					obj7 = obj6;
					num3 = 0;
					goto IL_04d7;
				case 27:
					text = text2;
					if (text == null)
					{
						obj3 = text;
						num = 17;
						continue;
					}
					goto IL_052d;
				case 10:
					obj = null;
					break;
				case 2:
					if (((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count == 0)
					{
						goto IL_03fc;
					}
					num = 19;
					continue;
				case 18:
					if (((CActConfig)(data.Cfg)).Name <= ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_02cb;
					}
					num = 29;
					continue;
				case 30:
					value = list.Count;
					dictionary.Add(text4, value);
					list.Add(new ClaimRewardTabData
					{
						Title = text4
					});
					goto IL_0330;
				case 32:
					Log.LogWarning((string)(obj8), (num4));
					return null;
				case 19:
					if (data.Cfg != null)
					{
						num = 18;
						continue;
					}
					goto IL_02cb;
				case 31:
					if (!dictionary.TryGetValue(text4, out value))
					{
						num = 30;
						continue;
					}
					goto IL_0330;
				case 25:
					claimRewardOpenArgs9 = new ClaimRewardOpenArgs
					{
						ActId = data.ActId,
						TitleText = text2
					};
					claimRewardOpenArgs10 = claimRewardOpenArgs9;
					if (data.Cfg != null)
					{
						claimRewardOpenArgs6 = claimRewardOpenArgs10;
						claimRewardOpenArgs4 = claimRewardOpenArgs9;
						num = 21;
						continue;
					}
					goto IL_054b;
				default:
				{
					ZoneActClientDetailInfo detail = data.Detail;
					if (detail == null)
					{
						zoneActClientDetailInfo = detail;
						num = 10;
					}
					else
					{
						zoneActClientDetailInfo = detail;
						num = 1;
					}
					continue;
				}
				case 21:
					claimRewardOpenArgs9 = claimRewardOpenArgs4;
					claimRewardOpenArgs10 = claimRewardOpenArgs6;
					if (((CActConfig)(data.Cfg)).EndTime <= 0)
					{
						goto IL_054b;
					}
					claimRewardOpenArgs6 = claimRewardOpenArgs10;
					claimRewardOpenArgs4 = claimRewardOpenArgs9;
					num = 8;
					continue;
				case 17:
					text = string.Empty;
					goto IL_052d;
				case 5:
					zoneActTaskDataItemMsg = ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField))[(num2)];
					if (zoneActTaskDataItemMsg != null)
					{
						num = 6;
						continue;
					}
					goto IL_0429;
				case 23:
					claimRewardOpenArgs7 = claimRewardOpenArgs;
					claimRewardOpenArgs8 = claimRewardOpenArgs2;
					action = DefaultOnGoTo;
					goto IL_058f;
				case 11:
					if (list.Count == 0)
					{
						return null;
					}
					num = 25;
					continue;
				case 20:
					repeatedField = (RepeatedField<ZoneActTaskDataItemMsg>)obj9;
					if (repeatedField != null)
					{
						num = 2;
						continue;
					}
					goto IL_03fc;
				case 26:
					claimRewardOpenArgs3 = claimRewardOpenArgs4;
					claimRewardOpenArgs5 = claimRewardOpenArgs6;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_056b;
				case 6:
				{
					CActTaskConfig cActTaskConfig = ((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg)).TaskCfg;
					if (cActTaskConfig == null)
					{
						cActTaskConfig2 = cActTaskConfig;
						num = 14;
					}
					else
					{
						cActTaskConfig2 = cActTaskConfig;
						num = 3;
					}
					continue;
				}
				case 4:
					if (data == null)
					{
						obj6 = "[ActivityCenter][ClaimReward] 领奖界面无任务数据 actId={0}";
						num = 16;
					}
					else
					{
						obj6 = "[ActivityCenter][ClaimReward] 领奖界面无任务数据 actId={0}";
						num = 22;
					}
					continue;
				case 7:
					text2 = (string)obj5;
					list = new List<ClaimRewardTabData>();
					dictionary = new Dictionary<string, int>();
					num2 = 0;
					goto IL_00a0;
				case 24:
					list[value].Rewards.Add(ActivityClaimRewardHelper.BuildRow((ZoneActTaskDataItemMsg)(zoneActTaskDataItemMsg), (string)(text3)));
					goto IL_0429;
				case 9:
					num = ((num2 >= ((RepeatedField<ZoneActTaskDataItemMsg>)(repeatedField)).Count) ? 11 : 5);
					continue;
				case 1:
					obj = ((ZoneActClientDetailInfo)(zoneActClientDetailInfo)).TaskList;
					break;
				case 14:
					obj2 = null;
					goto IL_0511;
				case 15:
					{
						ClaimRewardOpenArgs result = claimRewardOpenArgs;
						claimRewardOpenArgs2.OnGoTo = onGoTo2;
						return result;
					}
					IL_0511:
					obj4 = obj2;
					num = 13;
					continue;
					IL_052d:
					obj3 = text;
					num = 0;
					continue;
					IL_04d7:
					num4 = num3;
					obj8 = obj7;
					num = 32;
					continue;
					IL_026c:
					num = 31;
					continue;
					IL_0429:
					num = 12;
					continue;
					IL_04e7:
					obj5 = text5;
					num = 7;
					continue;
					IL_00a0:
					num = 9;
					continue;
					IL_054b:
					claimRewardOpenArgs6 = claimRewardOpenArgs10;
					claimRewardOpenArgs4 = claimRewardOpenArgs9;
					num = 26;
					continue;
					IL_058f:
					onGoTo2 = action;
					claimRewardOpenArgs2 = claimRewardOpenArgs8;
					claimRewardOpenArgs = claimRewardOpenArgs7;
					num = 15;
					continue;
					IL_0330:
					num = 24;
					continue;
					IL_02cb:
					text5 = defaultTitle;
					goto IL_04e7;
					IL_056b:
					endTimeMs = num5;
					claimRewardOpenArgs12 = claimRewardOpenArgs5;
					claimRewardOpenArgs11 = claimRewardOpenArgs3;
					num = 33;
					continue;
					IL_03fc:
					num = 4;
					continue;
				}
				break;
			}
			goto IL_04ad;
			IL_04ad:
			obj9 = obj;
			num = 20;
			goto IL_000c;
		}

		private static void SplitTabTitle(string title, out string tabTitle, out string rowTitle)
		{
			string text = default;
			int num2 = default;
			string text2 = default;
						goto __obf_state_1098_default;
			__obf_state_1098_4:
				text = title.Substring(0, num2).Trim();
				text2 = title.Substring(ExprUtility.Add((num2), (1))).Trim();
				if (text.Length == 0)
				{
					return;
				}
				goto __obf_state_1098_1;
			__obf_state_1098_1:
				if (text2.Length != 0)
				{
					goto __obf_state_1098_2;
				}
				return;
			__obf_state_1098_3:
				num2 = title.IndexOfAny(k_TabTitleSeparators);
				if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_1098_4;
			__obf_state_1098_default:
				tabTitle = null;
				rowTitle = title;
				if (!string.IsNullOrEmpty(title))
				{
					goto __obf_state_1098_3;
				}
				return;
			__obf_state_1098_2:
				tabTitle = text;
				rowTitle = text2;
				return;


		}

		private static ClaimRewardItemData BuildRow(ZoneActTaskDataItemMsg task, string rowTitle)
		{
			int num = 7;
			ClaimRewardItemData claimRewardItemData4 = default;
			Cfg.Act.Reward reward = default;
			ClaimRewardItemData claimRewardItemData6 = default;
			ClaimRewardItemData claimRewardItemData8 = default;
			ClaimRewardItemData claimRewardItemData10 = default;
			ClaimRewardItemData claimRewardItemData12 = default;
			int num2 = default;
			CActTaskConfig cActTaskConfig = default;
			RepeatedField<Cfg.Act.Reward> repeatedField = default;
			object obj5 = default;
			ClaimRewardItemData claimRewardItemData15 = default;
			ClaimRewardItemData claimRewardItemData14 = default;
			object progressText = default;
			ClaimRewardItemData claimRewardItemData2 = default;
			ClaimRewardItemData claimRewardItemData3 = default;
			object obj = default;
			while (true)
			{
				ClaimRewardItemData claimRewardItemData5;
				ClaimRewardItemData claimRewardItemData7;
				object obj3;
				ClaimRewardItemData claimRewardItemData9;
				ClaimRewardItemData claimRewardItemData11;
				object obj4;
				object obj2;
				switch (num)
				{
				case 0:
					claimRewardItemData4.Props.Add(new ClaimRewardPropData
					{
						ItemId = ((Cfg.Act.Reward)(reward)).ItemId,
						Count = ((Cfg.Act.Reward)(reward)).Count
					});
					goto IL_0150;
				case 13:
					claimRewardItemData5 = claimRewardItemData6;
					claimRewardItemData7 = claimRewardItemData8;
					obj3 = null;
					goto IL_02d2;
				case 5:
					claimRewardItemData9 = claimRewardItemData10;
					claimRewardItemData11 = claimRewardItemData12;
					obj4 = ZString.Format((string)("{0}/{1}"), (string)((((ZoneActTaskDataItemMsg)(task)).Progress).ToCompactBigNumber((ENumberUnit)(1), (ENumberLang)(ExprUtility.Multiply((-1691519837), (0))))), (string)((((ZoneActTaskDataItemMsg)(task)).MaxProgress).ToCompactBigNumber((ENumberUnit)(1), (ENumberLang)(0))));
					goto IL_02a0;
				case 11:
					num2 = 0;
					goto IL_01ed;
				case 9:
					claimRewardItemData5 = claimRewardItemData6;
					claimRewardItemData7 = claimRewardItemData8;
					obj3 = ((CActTaskConfig)(cActTaskConfig)).ClientJump;
					goto IL_02d2;
				case 6:
					repeatedField = (RepeatedField<Cfg.Act.Reward>)obj5;
					if (repeatedField != null)
					{
						num = 11;
						continue;
					}
					break;
				case 3:
					if (num2 >= ((RepeatedField<Cfg.Act.Reward>)(repeatedField)).Count)
					{
						break;
					}
					num = 4;
					continue;
				case 10:
				{
					ClaimRewardItemData claimRewardItemData16 = claimRewardItemData15;
					claimRewardItemData14.ProgressText = (string)progressText;
					claimRewardItemData16.State = ActivityClaimRewardHelper.ToClaimState((EnumComRewardStatus)(((ZoneActTaskDataItemMsg)(task)).Status));
					claimRewardItemData16.TaskId = ((ZoneActTaskDataItemMsg)(task)).TaskId;
					if (cActTaskConfig == null)
					{
						claimRewardItemData8 = claimRewardItemData16;
						claimRewardItemData6 = claimRewardItemData16;
						num = 13;
					}
					else
					{
						claimRewardItemData8 = claimRewardItemData16;
						claimRewardItemData6 = claimRewardItemData16;
						num = 9;
					}
					continue;
				}
				case 12:
					num2 += 1;
					goto IL_01ed;
				case 1:
					obj2 = ((CActTaskConfig)(cActTaskConfig)).RewardList;
					goto IL_02e4;
				case 4:
					reward = ((RepeatedField<Cfg.Act.Reward>)(repeatedField))[(num2)];
					if (reward != null)
					{
						num = 0;
						continue;
					}
					goto IL_0150;
				default:
				{
					cActTaskConfig = ((ZoneActTaskDataItemMsg)(task)).TaskCfg;
					ClaimRewardItemData claimRewardItemData13 = new ClaimRewardItemData
					{
						Desc = rowTitle
					};
					if (((ZoneActTaskDataItemMsg)(task)).MaxProgress <= ExprUtility.Multiply((-1691519837), (0)))
					{
						claimRewardItemData12 = claimRewardItemData13;
						claimRewardItemData10 = claimRewardItemData13;
						num = 2;
					}
					else
					{
						claimRewardItemData12 = claimRewardItemData13;
						claimRewardItemData10 = claimRewardItemData13;
						num = 5;
					}
					continue;
				}
				case 2:
					claimRewardItemData9 = claimRewardItemData10;
					claimRewardItemData11 = claimRewardItemData12;
					obj4 = null;
					goto IL_02a0;
				case 8:
					{
						ClaimRewardItemData claimRewardItemData = claimRewardItemData2;
						claimRewardItemData3.JumpId = ActivityClaimRewardHelper.ParseJumpId((string)(obj));
						claimRewardItemData4 = claimRewardItemData;
						if (cActTaskConfig != null)
						{
							num = 1;
							continue;
						}
						obj2 = null;
						goto IL_02e4;
					}
					IL_01ed:
					num = 3;
					continue;
					IL_02a0:
					progressText = obj4;
					claimRewardItemData14 = claimRewardItemData11;
					claimRewardItemData15 = claimRewardItemData9;
					num = 10;
					continue;
					IL_02e4:
					obj5 = obj2;
					num = 6;
					continue;
					IL_02d2:
					obj = obj3;
					claimRewardItemData3 = claimRewardItemData7;
					claimRewardItemData2 = claimRewardItemData5;
					num = 8;
					continue;
					IL_0150:
					num = 12;
					continue;
				}
				break;
			}
			return claimRewardItemData4;
		}

		private static EClaimRewardState ToClaimState(EnumComRewardStatus status)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (EClaimRewardState)(1);
				default:
					num = ((status == (EnumComRewardStatus)(1)) ? 1 : 0);
					break;
				case 0:
					if ((uint)(status - 2) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 3;
						break;
					}
					return (EClaimRewardState)2;
				case 3:
					return (EClaimRewardState)(0);
				}
			}
		}

		private static void DefaultOnGoTo(ClaimRewardTabData tab, ClaimRewardItemData item)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((item.JumpId > 0) ? 1 : 0);
					break;
				case 1:
					PanelOpenHelper.OpenPanel((item.JumpId));
					return;
				case 0:
					Log.LogInfo((string)("[ActivityCenter][ClaimReward] 未配置跳转，关闭奖励面板 taskId={0}"), (item.TaskId));
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<ClaimRewardPanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				}
			}
		}

		private static int ParseJumpId(string clientJump)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					if (!int.TryParse(clientJump, out var result))
					{
						num = 3;
						break;
					}
					return result;
				}
				default:
					num = ((!string.IsNullOrEmpty(clientJump)) ? 2 : 1);
					break;
				case 1:
					return 0;
				case 3:
					return ExprUtility.Multiply((-1691519837), (0));
				}
			}
		}

		static ActivityClaimRewardHelper()
		{
			char[] array = new char[2];
			array[0] = (char)(124);
			array[1] = (char)65372;
			k_TabTitleSeparators = array;
		}
	}
}
