namespace VGame.YIUI.VtuberChallenge
{
	public static class VtuberChallengeBubbleText
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass27_0
		{
			public ZoneAct2VtuberBrief brief;

			internal int <FormatCoreBoxEntries>b__0(int left, int right)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
					{
						int num2 = ExprUtility.Subtract((((Cfg.Vtuberchallenge.CEntryAndBuff)(VtuberChallengeBubbleText.FindEntryInfo((((ZoneAct2VtuberEntryInfo)(((RepeatedField<ZoneAct2VtuberEntryInfo>)(((ZoneAct2VtuberBrief)(brief)).EntryList))[(right)])).EntryId)))).Difficulty), (((Cfg.Vtuberchallenge.CEntryAndBuff)(VtuberChallengeBubbleText.FindEntryInfo((((ZoneAct2VtuberEntryInfo)(((RepeatedField<ZoneAct2VtuberEntryInfo>)(((ZoneAct2VtuberBrief)(brief)).EntryList))[(left)])).EntryId)))).Difficulty));
						if (num2 != 0)
						{
							return num2;
						}
						break;
					}
					case 0:
						return left.CompareTo(right);
					}
					num = 0;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RequestCoreBoxStarAsync>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int vtuberIpId;

			public Action<int> onReady;

			private int <version>5__2;

			private int <totalStar>5__3;

			private bool <success>5__4;

			private CellBoxTeamInfo <cellBox>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 8);
					ActivityCenterComponent activityCenterComponent = default;
					int num3 = default;
					ETTask<ZoneActRunCmdResp> eTTask = default;
					ZoneActRunCmdResp zoneActRunCmdResp = default;
					while (true)
					{
						switch (num2)
						{
						default:
							<version>5__2 = (starRequestVersion += 1);
							requestingStarVtuberIpId = vtuberIpId;
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							num3 = VtuberChallengeBubbleText.FindVtuberChallengeActId((ActivityCenterComponent)(activityCenterComponent));
							<totalStar>5__3 = 0;
							<success>5__4 = (byte)(0) != 0;
							<cellBox>5__5 = null;
							if (activityCenterComponent != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0150;
						case 6:
							Log.LogError((string)("[VtuberChallenge] 获取主播芯盒失败，vtuberIpId={0}"), (vtuberIpId));
							goto IL_0150;
						case 4:
							onReady(vtuberIpId);
							break;
						case 15:
							<totalStar>5__3 = VtuberChallengeBubbleText.CalcCoreBoxStar((CellBoxTeamInfo)(<cellBox>5__5));
							<success>5__4 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							goto IL_0150;
						case 2:
							eTTask = (ETTask<ZoneActRunCmdResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027f;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							requestingStarVtuberIpId = -2147483648;
							if (<success>5__4)
							{
								num2 = 13;
								continue;
							}
							break;
						case 1:
							if (((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act2Output != null)
							{
								num2 = 12;
								continue;
							}
							goto IL_021a;
						case 0:
							eTTask = ((ETTask<ZoneActRunCmdResp>)(((ActivityCenterComponent)(activityCenterComponent)).RequestVtuberCellBox((num3), (vtuberIpId)))).GetAwaiter();
							if (!((ETTask<ZoneActRunCmdResp>)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_027f;
						case 13:
							VtuberChallengeBubbleText.SaveReadyMembers((CellBoxTeamInfo)(<cellBox>5__5));
							readyStarVtuberIpId = vtuberIpId;
							readyStarCount = <totalStar>5__3;
							readyScoreCount = VtuberChallengeBubbleText.TakeCellBoxScore((CellBoxTeamInfo)(<cellBox>5__5));
							if (onReady != null)
							{
								num2 = 4;
								continue;
							}
							break;
						case 14:
							if (((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_021a;
						case 9:
							num2 = ((<cellBox>5__5 == null) ? 6 : 15);
							continue;
						case 11:
							if (num3 > 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_0150;
						case 12:
							<cellBox>5__5 = ((ZoneAct2Output)(((ZoneActRunCmdOutput)(((ZoneActRunCmdResp)(zoneActRunCmdResp)).CmdOutput)).Act2Output)).CellBoxTeam;
							goto IL_021a;
						case 5:
							zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask)).GetResult();
							if (<version>5__2 != starRequestVersion)
							{
								break;
							}
							if (zoneActRunCmdResp != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_021a;
						case 3:
							{
								if (<version>5__2 != starRequestVersion)
								{
									break;
								}
								num2 = 7;
								continue;
							}
							IL_021a:
							num2 = 9;
							continue;
							IL_0150:
							num2 = 3;
							continue;
							IL_027f:
							num2 = 5;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<cellBox>5__5 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cellBox>5__5 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static int readyStarVtuberIpId = -2147483648;

		private static int readyStarCount;

		private static int readyScoreCount;

		private static int requestingStarVtuberIpId = -2147483648;

		private static int starRequestVersion;

		private static readonly List<int> readyMemberIpIds = new List<int>();

		private static readonly List<int> emptyMemberIpIds = new List<int>();

		public static string Fill(int textId, ZoneAct2VtuberBrief brief, ActivityMemberInfoItem member)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					switch (textId - ExprUtility.Multiply((-2111494465), (241532772)))
					{
					case 3:
						break;
					default:
						goto IL_00db;
					case 1:
						goto IL_00e6;
					case 0:
						goto IL_010e;
					case 2:
						goto IL_0113;
					}
					goto IL_00cb;
				case 3:
					return Lang.GetText((textId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				case 7:
					return VtuberChallengeBubbleText.FormatLiveTimeInvite((((ActivityMemberInfoItem)(member)).BeginTime));
				case 5:
					switch (ExprUtility.Subtract((textId), (1500081)))
					{
					case 2:
						break;
					case 0:
						goto IL_00e6;
					default:
						goto IL_0160;
					case 1:
						goto IL_016b;
					}
					goto IL_00cb;
				case 8:
					return VtuberChallengeBubbleText.FormatCharacterNames((ZoneAct2VtuberBrief)(brief), (3), (textId), (((byte)(0))) != 0);
				case 0:
					return VtuberChallengeBubbleText.FormatCharacterNames((ZoneAct2VtuberBrief)(brief), (2), (textId), (((byte)(1))) != 0);
				case 1:
					return VtuberChallengeBubbleText.FormatTeamScore((ZoneAct2VtuberBrief)(brief), (textId));
				case 2:
					return VtuberChallengeBubbleText.FormatCoreBoxEntries((ZoneAct2VtuberBrief)(brief), (textId));
				case 6:
					{
						return Lang.GetText((textId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					}
					IL_016b:
					num = 8;
					break;
					IL_0160:
					num = 6;
					break;
					IL_0113:
					num = 0;
					break;
					IL_010e:
					num = ((member == null) ? 3 : 7);
					break;
					IL_00db:
					num = 5;
					break;
					IL_00cb:
					num = 2;
					break;
					IL_00e6:
					num = 1;
					break;
				}
			}
		}

		public static string FillLiveTime(int textId, ActivityMemberInfoItem member)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (textId <= 0 || member == null)
					{
						return string.Empty;
					}
					break;
				case 1:
				{
					DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(((ActivityMemberInfoItem)(member)).BeginTime).ToOffset(TimeSpan.FromHours(249066162));
					return ZString.Format((string)(Lang.GetText((textId), (((byte)(0))) != 0)), (dateTimeOffset.Month), (dateTimeOffset.Day), (dateTimeOffset.Hour));
				}
				}
				num = 1;
			}
		}

		public static string FillTeamScore(int textId, ZoneAct2VtuberBrief brief)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (textId <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return string.Empty;
					}
					break;
				case 1:
					return VtuberChallengeBubbleText.FormatTeamScore((ZoneAct2VtuberBrief)(brief), (textId));
				}
				num = 1;
			}
		}

		public static string FillCoreBoxEntries(int textId, ZoneAct2VtuberBrief brief)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (textId <= 0)
					{
						return string.Empty;
					}
					break;
				case 0:
					return VtuberChallengeBubbleText.FormatCoreBoxEntries((ZoneAct2VtuberBrief)(brief), (textId));
				}
				num = 0;
			}
		}

		private static string FormatLiveTimeInvite(long beginTimeSec)
		{
			DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(beginTimeSec).ToOffset(TimeSpan.FromHours(249066162));
			return ZString.Format((string)(Lang.GetText((1500060), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (dateTimeOffset.Month), (dateTimeOffset.Day), (dateTimeOffset.Hour));
		}

		private static string FormatTeamScore(ZoneAct2VtuberBrief brief, int textId)
		{
			int num2 = default;
			int num3 = default;
			string text = default;
						goto __obf_state_141_default;
			__obf_state_141_3:
				num2 = VtuberChallengeBubbleText.TakeReadyScore((((ZoneAct2VtuberBrief)(brief)).VtuberIpId));
				num3 = VtuberChallengeBubbleText.TakeReadyStar((((ZoneAct2VtuberBrief)(brief)).VtuberIpId));
				goto IL_001e;
			__obf_state_141_default:
				num2 = 0;
				num3 = 0;
				if (brief != null)
				{
					goto __obf_state_141_3;
				}
				goto IL_001e;
			__obf_state_141_1:
				text = Lang.GetText((textId), (((byte)(0))) != 0);
				if (string.IsNullOrEmpty(text))
				{
					return string.Empty;
				}
				goto __obf_state_141_2;
			__obf_state_141_2:
				{
					return ZString.Format((string)(text), (num2), (num3));
				}
			IL_001e:
				goto __obf_state_141_1;


		}

		public static void EnsureCoreBoxStar(int vtuberIpId, Action<int> onReady)
		{
						goto __obf_state_142_default;
			__obf_state_142_1:
				if (vtuberIpId == requestingStarVtuberIpId)
				{
					return;
				}
				goto __obf_state_142_2;
			__obf_state_142_default:
				if (vtuberIpId != readyStarVtuberIpId)
				{
					goto __obf_state_142_1;
				}
				return;
			__obf_state_142_2:
				((ETTask)(VtuberChallengeBubbleText.RequestCoreBoxStarAsync((vtuberIpId), (Action<int>)(onReady)))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<RequestCoreBoxStarAsync>d__14))]
		private unsafe static ETTask RequestCoreBoxStarAsync(int vtuberIpId, Action<int> onReady)
		{
			<RequestCoreBoxStarAsync>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.vtuberIpId = vtuberIpId;
			obj.onReady = onReady;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static int CalcCoreBoxStar(CellBoxTeamInfo cellBox)
		{
			int num;
			if (cellBox != null)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0092;
			IL_0092:
			num = 0;
			goto IL_000c;
			IL_000c:
			VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData2 = default;
			int num3 = default;
			TeamSaveData teamSaveData = default;
			BoardData boardData2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					teamExtraBuildData2 = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(cellBox)).TeamExtraBuildData));
					num3 = teamSaveData.selectBoardIdx;
					if (num3 >= 0)
					{
						num = 5;
						continue;
					}
					goto IL_01de;
				case 7:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e9;
				case 0:
					return 0;
				case 4:
					return 0;
				case 10:
				{
					TeamSaveData teamSaveData2 = teamSaveData;
					int num4 = num3;
					VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData3 = teamExtraBuildData2;
					TraceRt.ViewEnter((251087202));
					BoardData boardData3 = ((TeamSaveData)(teamSaveData2)).GetBoardData((num4), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData3), (BoardData)(null));
					TraceRt.ViewExit();
					boardData2 = boardData3;
					num = ((boardData2 == null) ? 4 : 9);
					continue;
				}
				case 1:
					teamSaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(cellBox)).Info), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ESaveDataSource)(2));
					if (teamSaveData != null)
					{
						num = 6;
						continue;
					}
					goto IL_00aa;
				case 11:
					return ExprUtility.Multiply((-1691519837), (0));
				case 8:
					if (teamSaveData.boardList.Count == 0)
					{
						goto IL_00aa;
					}
					num = 3;
					continue;
				case 6:
					if (teamSaveData.boardList != null)
					{
						num = 8;
						continue;
					}
					goto IL_00aa;
				case 5:
					if (num3 < teamSaveData.boardList.Count)
					{
						goto IL_00e9;
					}
					goto IL_01de;
				case 9:
					{
						BattleBuildConf battleBuildConf = new BattleBuildConf();
						Scene clientScene = YIUIComponent.ClientScene;
						int num2 = 0;
						TraceRt.ViewEnter((192099496));
						TeamPresetComponent teamPresetComponent = ((Entity)(clientScene)).AddChild<TeamPresetComponent>((((byte)num2)) != 0);
						TraceRt.ViewExit();
						using (TeamPresetComponent teamPresetComponent2 = teamPresetComponent)
						{
							switch (0)
							{
							default:
							{
								BoardData boardData = boardData2;
								VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = teamExtraBuildData2;
								TraceRt.ViewEnter((ExprUtility.Multiply((75833223), (1378380444))));
								BattleAPI.BuildBoardData((TeamPresetComponent)(teamPresetComponent2), (BattleBuildConf)(battleBuildConf), (BoardData)(boardData), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData), (List<ChessBuildResult>)(null));
								TraceRt.ViewExit();
								break;
							}
							}
						}
						return 0 switch
						{
							_ => battleBuildConf.TotalStar, 
						};
					}
					IL_00e9:
					num = 10;
					continue;
					IL_00aa:
					num = 11;
					continue;
					IL_01de:
					num = 7;
					continue;
				}
				if (((CellBoxTeamInfo)(cellBox)).Info != null)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0092;
		}

		private static int TakeReadyStar(int vtuberIpId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (vtuberIpId != readyStarVtuberIpId)
					{
						break;
					}
					return readyStarCount;
				case 0:
					return 0;
				}
				num = 0;
			}
		}

		private static int TakeReadyScore(int vtuberIpId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				}
				if (vtuberIpId != readyStarVtuberIpId)
				{
					num = 0;
					continue;
				}
				return readyScoreCount;
			}
		}

		private static int TakeCellBoxScore(CellBoxTeamInfo cellBox)
		{
			int num;
			if (cellBox != null)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return ((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(cellBox)).TeamExtraBuildData)).DisplayScore;
				}
				if (((CellBoxTeamInfo)(cellBox)).TeamExtraBuildData != null)
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_002c;
		}

		private static int FindVtuberChallengeActId(ActivityCenterComponent center)
		{
			int num = ((center != null) ? 2 : 3);
			ActivityData activityData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				default:
					return 0;
				case 2:
					activityData = ((ActivityCenterComponent)(center)).FindActivityByType((EActShowType)(2));
					num = ((activityData == null) ? 0 : 1);
					break;
				case 1:
					return activityData.ActId;
				}
			}
		}

		public static string FillTeammates(int teammateTextId, int soloTextId, ZoneAct2VtuberBrief brief)
		{
			if (brief != null)
			{
				int num = 1;
				int num2 = default;
				List<int> list2 = default;
				List<string> list = default;
				string text = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 >= list2.Count) ? 4 : 7);
						break;
					case 8:
						num = ((list2.Count != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 2);
						break;
					case 6:
						list.Add(text);
						goto IL_00cd;
					default:
						list2 = VtuberChallengeBubbleText.GetReadyMemberIpIds((((ZoneAct2VtuberBrief)(brief)).VtuberIpId));
						if (list2.Count == 0)
						{
							return string.Empty;
						}
						num = 8;
						break;
					case 11:
						list = new List<string>();
						num2 = 0;
						goto IL_00c1;
					case 9:
						return Lang.GetText((soloTextId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					case 7:
						num3 = list2[num2];
						if (num3 != ((ZoneAct2VtuberBrief)(brief)).VtuberIpId)
						{
							num = 0;
							break;
						}
						goto IL_00cd;
					case 3:
						if (teammateTextId > 0)
						{
							num = 11;
							break;
						}
						return string.Empty;
					case 2:
						if (soloTextId <= 0)
						{
							return string.Empty;
						}
						num = 9;
						break;
					case 0:
						text = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName((num3));
						if (!string.IsNullOrEmpty(text))
						{
							num = 6;
							break;
						}
						goto IL_00cd;
					case 10:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_00c1;
					case 4:
						{
							return ZString.Format((string)(Lang.GetText((teammateTextId), (((byte)(0))) != 0)), (string)(string.Join("、", list)));
						}
						IL_00c1:
						num = 5;
						break;
						IL_00cd:
						num = 10;
						break;
					}
				}
			}
			return string.Empty;
		}

		private static string FormatCharacterNames(ZoneAct2VtuberBrief brief, int nameCount, int textId, bool excludeSelf)
		{
			int num5 = default;
			int num2 = default;
			string[] array = default;
			string text = default;
			int num4 = default;
			List<int> list = default;
			int num3 = default;
						goto __obf_state_143_default;
			__obf_state_143_10:
				if (num5 != ((ZoneAct2VtuberBrief)(brief)).VtuberIpId)
				{
					goto IL_015b;
				}
				goto IL_01a8;
			__obf_state_143_13:
				if (num2 < array.Length)
				{
					goto __obf_state_143_6;
				}
				if (brief != null)
				{
					goto __obf_state_143_12;
				}
				goto IL_0252;
			__obf_state_143_11:
				text = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetCharacterName((num5));
				if (!string.IsNullOrEmpty(text))
				{
					goto __obf_state_143_1;
				}
				goto IL_01a8;
			__obf_state_143_7:
				num4 = ExprUtility.Add((num4), (1));
				goto IL_026a;
			__obf_state_143_default:
				array = new string[nameCount];
				num2 = 0;
				goto IL_025e;
			__obf_state_143_9:
				return VtuberChallengeBubbleText.FormatNameText((textId), (array));
			__obf_state_143_5:
				num5 = list[num4];
				if (excludeSelf)
				{
					goto __obf_state_143_10;
				}
				goto IL_015b;
			__obf_state_143_8:
				if (num4 < list.Count)
				{
					goto __obf_state_143_4;
				}
				goto IL_004f;
			__obf_state_143_12:
				if (((ZoneAct2VtuberBrief)(brief)).GloryMemory != null)
				{
					goto __obf_state_143_14;
				}
				goto IL_0252;
			__obf_state_143_4:
				if (num3 < array.Length)
				{
					goto __obf_state_143_5;
				}
				goto IL_004f;
			__obf_state_143_14:
				if (((CVtuberGloryMemory)(((ZoneAct2VtuberBrief)(brief)).GloryMemory)).PresetTeamId <= 0)
				{
					goto IL_0252;
				}
				goto __obf_state_143_0;
			__obf_state_143_1:
				array[num3] = text;
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_01a8;
			__obf_state_143_0:
				list = VtuberChallengeBubbleText.GetPresetTeamMemberIpIds((((CVtuberGloryMemory)(((ZoneAct2VtuberBrief)(brief)).GloryMemory)).PresetTeamId));
				num3 = 0;
				num4 = 0;
				goto IL_026a;
			__obf_state_143_6:
				array[num2] = string.Empty;
				num2 = ExprUtility.Add((num2), (1));
				goto IL_025e;
			__obf_state_143_3:
				{
					return VtuberChallengeBubbleText.FormatNameText((textId), (array));
				}
			IL_015b:
				goto __obf_state_143_11;
			IL_01a8:
				goto __obf_state_143_7;
			IL_004f:
				goto __obf_state_143_3;
			IL_0252:
				goto __obf_state_143_9;
			IL_025e:
				goto __obf_state_143_13;
			IL_026a:
				goto __obf_state_143_8;


		}

		private static void SaveReadyMembers(CellBoxTeamInfo cellBox)
		{
			CellBoxCharacterInfoMsg cellBoxCharacterInfoMsg = default;
			int num2 = default;
						goto __obf_state_144_default;
			__obf_state_144_7:
				cellBoxCharacterInfoMsg = ((RepeatedField<CellBoxCharacterInfoMsg>)(((CellBoxInfoMsg)(((CellBoxTeamInfo)(cellBox)).Info)).CharacterList))[(num2)];
				if (cellBoxCharacterInfoMsg != null)
				{
					goto __obf_state_144_8;
				}
				goto IL_0124;
			__obf_state_144_default:
				readyMemberIpIds.Clear();
				if (cellBox == null)
				{
					return;
				}
				goto __obf_state_144_6;
			__obf_state_144_3:
				readyMemberIpIds.Add(((CellBoxCharacterInfoMsg)(cellBoxCharacterInfoMsg)).IpId);
				goto IL_0124;
			__obf_state_144_8:
				if (((CellBoxCharacterInfoMsg)(cellBoxCharacterInfoMsg)).IpId > 0)
				{
					goto __obf_state_144_3;
				}
				goto IL_0124;
			__obf_state_144_5:
				num2 += 1;
				goto IL_005e;
			__obf_state_144_2:
				if (num2 >= ((RepeatedField<CellBoxCharacterInfoMsg>)(((CellBoxInfoMsg)(((CellBoxTeamInfo)(cellBox)).Info)).CharacterList)).Count)
				{
					return;
				}
				goto __obf_state_144_7;
			__obf_state_144_1:
				num2 = 0;
				goto IL_005e;
			__obf_state_144_0:
				if (((CellBoxInfoMsg)(((CellBoxTeamInfo)(cellBox)).Info)).CharacterList == null)
				{
					return;
				}
				goto __obf_state_144_1;
			__obf_state_144_6:
				{
					if (((CellBoxTeamInfo)(cellBox)).Info == null)
					{
						return;
					}
					goto __obf_state_144_0;
				}
			IL_0124:
				goto __obf_state_144_5;
			IL_005e:
				goto __obf_state_144_2;


		}

		private static List<int> GetReadyMemberIpIds(int vtuberIpId)
		{
			switch (0)
			{
			default:
				if (vtuberIpId != readyStarVtuberIpId)
				{
					return emptyMemberIpIds;
				}
				return readyMemberIpIds;
			}
		}

		private static List<int> GetPresetTeamMemberIpIds(int presetTeamId)
		{
			int num = 4;
			PresetTeamData presetTeamData = default;
			CChallengeTeamConf cChallengeTeamConf = default;
			List<int> list = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (presetTeamData.info.characterVTypeList == null)
					{
						goto IL_002b;
					}
					num = 1;
					break;
				case 2:
				{
					string text = ((CPresetTeamConf)(cChallengeTeamConf)).BoardFile;
					TraceRt.ViewEnter((ExprUtility.Xor((-619971711), (-816756433))));
					PresetTeamData presetTeamData2 = PresetTeamData.LoadData((string)(text));
					TraceRt.ViewExit();
					presetTeamData = presetTeamData2;
					if (presetTeamData != null)
					{
						num = 5;
						break;
					}
					goto IL_002b;
				}
				case 5:
					if (presetTeamData.info != null)
					{
						num = 0;
						break;
					}
					goto IL_002b;
				case 3:
					if (string.IsNullOrEmpty(((CPresetTeamConf)(cChallengeTeamConf)).BoardFile))
					{
						goto IL_00a1;
					}
					num = 2;
					break;
				default:
					list = new List<int>();
					cChallengeTeamConf = ((TBChallengeTeamConf)(((Tables)(CfgManager.tables)).TBChallengeTeamConf)).GetOrDefault((presetTeamId));
					if (cChallengeTeamConf != null)
					{
						num = 3;
						break;
					}
					goto IL_00a1;
				case 1:
					{
						Dictionary<int, List<int>>.KeyCollection.Enumerator enumerator = presetTeamData.info.characterVTypeList.Keys.GetEnumerator();
						try
						{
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
										return list;
									}
									break;
								}
								int current = enumerator.Current;
								list.Add(current);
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
					IL_00a1:
					return list;
					IL_002b:
					return list;
				}
			}
		}

		private static string FormatNameText(int textId, string[] names)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ZString.Format((string)(Lang.GetText((textId), (((byte)(0))) != 0)), (string)(names[0]), (string)(names[1]), (string)(names[2]));
				case 2:
					return ZString.Format((string)(Lang.GetText((textId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)), (string)(names[ExprUtility.Multiply((-1691519837), (0))]), (string)(names[1]));
				}
				num = ((names.Length < 3) ? 2 : 0);
			}
		}

		public static Cfg.Vtuberchallenge.CEntryAndBuff FindEntryInfo(int entryId)
		{
			int num = 0;
			ActivityCenterComponent activityCenterComponent = default;
			Cfg.Vtuberchallenge.CEntryAndBuff cEntryAndBuff = default;
			ActivityData value = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
					if (activityCenterComponent == null)
					{
						return null;
					}
					num = 1;
					break;
				default:
					if (entryId > 0)
					{
						num = 2;
						break;
					}
					return null;
				case 1:
				{
					Dictionary<int, ActivityData>.Enumerator enumerator = activityCenterComponent.ActivityMap.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0243:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 10:
									cEntryAndBuff = ((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(((ZoneAct2Detail)(((ZoneActClientDetailInfo)(value.Detail)).Act2Detail)).EntryInfoList))[(num2)];
									if (cEntryAndBuff != null)
									{
										num = 0;
										continue;
									}
									goto IL_01ac;
								case 2:
									if (((ZoneAct2Detail)(((ZoneActClientDetailInfo)(value.Detail)).Act2Detail)).EntryInfoList != null)
									{
										num = 6;
										continue;
									}
									break;
								case 7:
									if (value.Detail != null)
									{
										num = 8;
										continue;
									}
									break;
								case 0:
									if (((Cfg.Vtuberchallenge.CEntryAndBuff)(cEntryAndBuff)).ID == entryId)
									{
										num = 5;
										continue;
									}
									goto IL_01ac;
								case 8:
									if (((ZoneActClientDetailInfo)(value.Detail)).Act2Detail != null)
									{
										num = 2;
										continue;
									}
									break;
								case 3:
									if (num2 < ((RepeatedField<Cfg.Vtuberchallenge.CEntryAndBuff>)(((ZoneAct2Detail)(((ZoneActClientDetailInfo)(value.Detail)).Act2Detail)).EntryInfoList)).Count)
									{
										num = 10;
										continue;
									}
									break;
								case 5:
									return cEntryAndBuff;
								case 6:
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_00b0;
								default:
									value = enumerator.Current.Value;
									if (value != null)
									{
										num = 7;
										continue;
									}
									break;
								case 9:
									num2 += ExprUtility.Xor((-2097817526), (-2097817525));
									goto IL_00b0;
								case 4:
									{
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0078;
									}
									IL_01ac:
									num = 9;
									continue;
									IL_00b0:
									num = 3;
									continue;
								}
								goto IL_0243;
								continue;
								end_IL_0078:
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
		}

		private static string FormatCoreBoxEntries(ZoneAct2VtuberBrief brief, int textId)
		{
			int num = 9;
			ZoneAct2VtuberEntryInfo zoneAct2VtuberEntryInfo = default;
			<>c__DisplayClass27_0 obj = default;
			int num4 = default;
			string[] array = default;
			int num2 = default;
			string text = default;
			List<int> list = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					zoneAct2VtuberEntryInfo = ((RepeatedField<ZoneAct2VtuberEntryInfo>)(((ZoneAct2VtuberBrief)(obj.brief)).EntryList))[(num4)];
					if (zoneAct2VtuberEntryInfo != null)
					{
						num = 6;
						break;
					}
					goto IL_0107;
				case 8:
					num = ((num4 >= ((RepeatedField<ZoneAct2VtuberEntryInfo>)(((ZoneAct2VtuberBrief)(obj.brief)).EntryList)).Count) ? 3 : 10);
					break;
				case 11:
					array[num2] = text;
					goto IL_0119;
				case 2:
					num4 += 1;
					goto IL_0125;
				case 14:
					Log.LogInfo((string)("[NormalChallenge][CoreBox] ip={0} count={1}"), (((ZoneAct2VtuberBrief)(obj.brief)).VtuberIpId), (((RepeatedField<ZoneAct2VtuberEntryInfo>)(((ZoneAct2VtuberBrief)(obj.brief)).EntryList)).Count));
					list = new List<int>();
					num4 = 0;
					goto IL_0125;
				case 7:
					num3 = array.Length;
					goto IL_0131;
				case 12:
					list.Add(num4);
					goto IL_0107;
				case 4:
					num2 = 0;
					goto IL_015f;
				default:
				{
					obj = new <>c__DisplayClass27_0();
					obj.brief = brief;
					string[] array2 = new string[3];
					array2[0] = string.Empty;
					array2[1] = string.Empty;
					array2[2] = string.Empty;
					array = array2;
					if (obj.brief != null)
					{
						num = 14;
						break;
					}
					goto IL_0153;
				}
				case 3:
					list.Sort(obj.<FormatCoreBoxEntries>b__0);
					num3 = list.Count;
					if (num3 > array.Length)
					{
						num = 7;
						break;
					}
					goto IL_0131;
				case 1:
					if (num2 < num3)
					{
						num = 0;
						break;
					}
					goto IL_0153;
				case 13:
					num2 += 1;
					goto IL_015f;
				case 0:
					text = ((Cfg.Vtuberchallenge.CEntryAndBuff)(VtuberChallengeBubbleText.FindEntryInfo((((ZoneAct2VtuberEntryInfo)(((RepeatedField<ZoneAct2VtuberEntryInfo>)(((ZoneAct2VtuberBrief)(obj.brief)).EntryList))[(list[num2])])).EntryId)))).Name;
					if (text != null)
					{
						num = 11;
						break;
					}
					goto IL_0119;
				case 6:
					if (VtuberChallengeBubbleText.FindEntryInfo((((ZoneAct2VtuberEntryInfo)(zoneAct2VtuberEntryInfo)).EntryId)) != null)
					{
						num = 12;
						break;
					}
					goto IL_0107;
				case 5:
					{
						return ZString.Format((string)(Lang.GetText((textId), (((byte)(0))) != 0)), (string)(array[0]), (string)(array[1]), (string)(array[2]));
					}
					IL_0119:
					num = 13;
					break;
					IL_0107:
					num = 2;
					break;
					IL_0153:
					num = 5;
					break;
					IL_015f:
					num = 1;
					break;
					IL_0131:
					num = 4;
					break;
					IL_0125:
					num = 8;
					break;
				}
			}
		}
	}
}
