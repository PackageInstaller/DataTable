namespace VGame.YIUI.PVPBattleRecord
{
	[FriendOf(typeof(YIUI_PVPBattleRecordComponent))]
	public static class YIUI_PVPBattleRecordComponentSystem
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <LoadPage>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public bool isFirst;

			public YIUI_PVPBattleRecordComponent self;

			private PVPArenaComponent <arena>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 12 : 16);
					List<PvpHistoryBriefInfo> pvpHistoryBriefList = default;
					int num7 = default;
					ulong num4 = default;
					int num3 = default;
					ETTask<bool> eTTask = default;
					PlayerComponent playerComponent = default;
					int num6 = default;
					while (true)
					{
						int num8;
						switch (num2)
						{
						default:
							<arena>5__2 = ((Entity)(YIUIComponent.ClientScene)).PVPArenaComp();
							num2 = ((<arena>5__2 != null) ? 9 : 20);
							continue;
						case 20:
							if (isFirst)
							{
								num2 = 15;
								continue;
							}
							goto IL_009e;
						case 9:
							num2 = (isFirst ? 8 : 14);
							continue;
						case 21:
							self.RecordList.Clear();
							goto IL_0160;
						case 7:
							self.RecordList.Clear();
							goto IL_01e4;
						case 5:
							if (isFirst)
							{
								num2 = 21;
								continue;
							}
							goto IL_0160;
						case 17:
							self.NoMore = (byte)(1) != 0;
							flag = isFirst;
							break;
						case 22:
							if (isFirst)
							{
								num2 = 7;
								continue;
							}
							goto IL_01e4;
						case 6:
							self.RecordList.Add(YIUI_PVPBattleRecordComponentSystem.ToCellData((PvpHistoryBriefInfo)(pvpHistoryBriefList[num7]), (num4)));
							num7 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0174;
						case 18:
							pvpHistoryBriefList = ((PVPArenaComponent)(<arena>5__2)).PeakComp().PvpHistoryBriefList;
							num3 = 0;
							if (pvpHistoryBriefList != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a7;
						case 8:
							num8 = 0;
							goto IL_0405;
						case 12:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_023c;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 19:
							num4 = (ulong)(0);
							playerComponent = ((Entity)(YIUIComponent.ClientScene)).PlayerComp();
							if (playerComponent != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_034a;
						case 14:
							num8 = self.RecordList.Count;
							goto IL_0405;
						case 4:
							num3 = pvpHistoryBriefList.Count;
							num7 = 0;
							goto IL_0174;
						case 10:
							flag = isFirst;
							break;
						case 11:
							if (num7 >= pvpHistoryBriefList.Count)
							{
								goto IL_00a7;
							}
							num2 = 6;
							continue;
						case 3:
						{
							int num5 = num6;
							eTTask = ((ETTask<bool>)(((PVPPeakComponent)(((PVPArenaComponent)(<arena>5__2)).PeakComp())).PVPHistoryListReq((num5), (18)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_023c;
						}
						case 15:
							self.RecordList.Clear();
							goto IL_009e;
						case 0:
							num4 = ((PlayerComponent)(playerComponent)).GID;
							goto IL_034a;
						case 2:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 22 : 5);
							continue;
						case 13:
							{
								YIUI_PVPBattleRecordComponentSystem.UpdateNoMore((YIUI_PVPBattleRecordComponent)(self), (num3), (((PVPArenaComponent)(<arena>5__2)).PeakComp().PvpHistoryTotalCnt));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_01e4:
							num2 = 10;
							continue;
							IL_0160:
							num2 = 19;
							continue;
							IL_034a:
							num2 = 18;
							continue;
							IL_023c:
							num2 = 2;
							continue;
							IL_0405:
							num6 = num8;
							num2 = 3;
							continue;
							IL_00a7:
							num2 = 13;
							continue;
							IL_0174:
							num2 = 11;
							continue;
							IL_009e:
							num2 = 17;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<arena>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<arena>5__2 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<LoadPage>d__0))]
		public unsafe static ETTask<bool> LoadPage(this YIUI_PVPBattleRecordComponent self, bool isFirst)
		{
			<LoadPage>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.isFirst = isFirst;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void UpdateNoMore(this YIUI_PVPBattleRecordComponent self, int pageCount, int totalCnt)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((pageCount >= 18) ? 6 : 3);
					break;
				case 5:
					self.NoMore = (byte)(1) != 0;
					return;
				case 6:
					if (totalCnt > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					return;
				case 2:
					self.NoMore = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 4:
					if (self.RecordList.Count >= totalCnt)
					{
						num = 2;
						break;
					}
					return;
				default:
					num = ((pageCount > 0) ? 0 : 5);
					break;
				case 3:
					self.NoMore = (byte)(1) != 0;
					return;
				}
			}
		}

		private unsafe static RecordCellData ToCellData(PvpHistoryBriefInfo brief, ulong myGid)
		{
			List<cfg.ip_character.IPCharacterEnum> myTeam = default;
			List<cfg.ip_character.IPCharacterEnum> enemyTeam = default;
			YIUI_PVPBattleRecordComponentSystem.SplitTeams((RepeatedField<PvpHisotryBriefTeamInfo>)(((PvpHistoryBriefInfo)(brief)).TeamList), (myGid), out myTeam, out enemyTeam);
			return new RecordCellData
			{
				Id = ((PvpHistoryBriefInfo)(brief)).Id,
				Result = YIUI_PVPBattleRecordComponentSystem.MapResult((((PvpHistoryBriefInfo)(brief)).Result)),
				TimeDes = ServerTimeDisplayUtility.FormatUtc8(((ulong)((PvpHistoryBriefInfo)(brief)).FightTs)),
				MyTeam = myTeam,
				EnemyTeam = enemyTeam
			};
		}

		private static void SplitTeams(RepeatedField<PvpHisotryBriefTeamInfo> teamList, ulong myGid, out List<cfg.ip_character.IPCharacterEnum> myTeam, out List<cfg.ip_character.IPCharacterEnum> enemyTeam)
		{
			int num = 0;
			List<cfg.ip_character.IPCharacterEnum> list = default;
			List<cfg.ip_character.IPCharacterEnum> list2 = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					list = list2;
					num3 = 0;
					goto IL_0178;
				case 3:
					obj = enemyTeam;
					break;
				default:
					myTeam = new List<cfg.ip_character.IPCharacterEnum>(3);
					enemyTeam = new List<cfg.ip_character.IPCharacterEnum>(3);
					if (teamList == null)
					{
						return;
					}
					num = 6;
					continue;
				case 2:
					list.Add((cfg.ip_character.IPCharacterEnum)((RepeatedField<int>)(((PvpHisotryBriefTeamInfo)(((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList))[(num2)])).IpIdList))[(num3)]);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0178;
				case 4:
					if (num2 < ((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList)).Count)
					{
						num = 7;
						continue;
					}
					return;
				case 6:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00e6;
				case 7:
					if (((PvpHisotryBriefTeamInfo)(((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList))[(num2)])).Gid == myGid)
					{
						obj = myTeam;
						break;
					}
					num = 3;
					continue;
				case 8:
					num = ((num3 >= ((RepeatedField<int>)(((PvpHisotryBriefTeamInfo)(((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList))[(num2)])).IpIdList)).Count) ? 5 : 2);
					continue;
				case 5:
					{
						num2 += 1;
						goto IL_00e6;
					}
					IL_0178:
					num = 8;
					continue;
					IL_00e6:
					num = 4;
					continue;
				}
				list2 = (List<cfg.ip_character.IPCharacterEnum>)obj;
				num = 1;
			}
		}

		private static int MapResult(int fightResult)
		{
			EnumFightResult enumFightResult = default;
						goto __obf_state_352_default;
			__obf_state_352_1:
				if (enumFightResult != (EnumFightResult)3)
				{
					goto __obf_state_352_2;
				}
				goto IL_001e;
			__obf_state_352_default:
				enumFightResult = (EnumFightResult)fightResult;
				if (enumFightResult != (EnumFightResult)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_352_1;
				}
				goto IL_001e;
			__obf_state_352_3:
				return 0;
			__obf_state_352_2:
				{
					return 1;
				}
			IL_001e:
				goto __obf_state_352_3;


		}
	}
}
