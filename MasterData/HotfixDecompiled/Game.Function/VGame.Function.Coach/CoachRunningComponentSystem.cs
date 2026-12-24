namespace VGame.Function.Coach
{
	[FriendOf(typeof(CoachRunningComponent))]
	public static class CoachRunningComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CoachPrivilegeData, int> <>9__0_0;

			public static Comparison<CoachPrivilegeData> <>9__0_1;

			public static Func<CoachPrivilegeData, int> <>9__3_0;

			public static Comparison<CoachPrivilegeData> <>9__3_1;

			internal int <SyncFromCoachTowerMainInfo>b__0_0(CoachPrivilegeData x)
			{
				return x.ID;
			}

			internal int <SyncFromCoachTowerMainInfo>b__0_1(CoachPrivilegeData lhs, CoachPrivilegeData rhs)
			{
				return lhs.RequiredLevel.CompareTo(rhs.RequiredLevel);
			}

			internal int <UpdatePrivilege>b__3_0(CoachPrivilegeData privilege)
			{
				return privilege.ID;
			}

			internal int <UpdatePrivilege>b__3_1(CoachPrivilegeData lhs, CoachPrivilegeData rhs)
			{
				return lhs.RequiredLevel.CompareTo(rhs.RequiredLevel);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass27_0
		{
			public int slotId;

			internal bool <GetTeamSlotDetailInfo>b__0(GloryMemorySlotDetailData s)
			{
				return s.ThirdKey == slotId;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetFromTeamDetail>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CoachRunningComponent self;

			public int teamId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 7);
					GloryMemoryTeamDetailData gloryMemoryTeamDetailData = default;
					ETTask<GloryMemoryTeamDetailData> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							self.TeamDetailDict = new Dictionary<int, GloryMemoryTeamDetailData>();
							goto IL_0087;
						case 0:
							gloryMemoryTeamDetailData = ((ETTask<GloryMemoryTeamDetailData>)(eTTask)).GetResult();
							if (gloryMemoryTeamDetailData == null)
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							eTTask = (ETTask<GloryMemoryTeamDetailData>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0123;
						case 1:
							if (self.TeamDetailDict.ContainsKey(teamId))
							{
								break;
							}
							num2 = 5;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<GloryMemoryTeamDetailData>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if (self.TeamDetailDict == null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0087;
						case 5:
							eTTask = ((ETTask<GloryMemoryTeamDetailData>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((Entity)(((Entity)(self)).ClientScene())).GloryMemoryComp())).NetworkComp())).RequestAndConvertGloryMemoryTeamDetail((teamId)))).GetAwaiter();
							if (!((ETTask<GloryMemoryTeamDetailData>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0123;
						case 2:
							{
								self.TeamDetailDict[gloryMemoryTeamDetailData.TeamId] = gloryMemoryTeamDetailData;
								break;
							}
							IL_0087:
							num2 = 1;
							continue;
							IL_0123:
							num2 = 0;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetTeamBriefInfo>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CoachRunningComponent self;

			public int grade;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 3 : 1);
					List<GloryMemoryTeamBriefData> list = default;
					ETTask<List<GloryMemoryTeamBriefData>> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							self.TeamBriefList.Clear();
							goto IL_0080;
						case 0:
							self.TeamBriefList = list;
							goto end_IL_0030;
						case 6:
							eTTask = ((ETTask<List<GloryMemoryTeamBriefData>>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((Entity)(((Entity)(self)).ClientScene())).GloryMemoryComp())).NetworkComp())).RequestAndConvertGloryMemoryBriefInfo((grade), (((byte)(0))) != 0, (IList<int>)(null)))).GetAwaiter();
							if (!((ETTask<List<GloryMemoryTeamBriefData>>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_0077;
						case 1:
							eTTask = (ETTask<List<GloryMemoryTeamBriefData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0077;
						case 5:
							self.TeamBriefList = new List<GloryMemoryTeamBriefData>();
							goto IL_0080;
						case 4:
							list = ((ETTask<List<GloryMemoryTeamBriefData>>)(eTTask)).GetResult();
							if (list != null)
							{
								num2 = 0;
								break;
							}
							goto end_IL_0030;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<List<GloryMemoryTeamBriefData>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							{
								num2 = ((self.TeamBriefList != null) ? 7 : 5);
								break;
							}
							IL_0077:
							num2 = 4;
							break;
							IL_0080:
							num2 = 6;
							break;
						}
						continue;
						end_IL_0030:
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GetTeamSlotDetailInfo>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData> <>t__builder;

			public int slotId;

			public CoachRunningComponent self;

			public int teamId;

			private <>c__DisplayClass27_0 <>8__1;

			private GloryMemorySlotDetailData <slotDetail>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				GloryMemorySlotDetailData gloryMemorySlotDetailData;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					ETTask eTTask = default;
					GloryMemoryTeamDetailData value = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_020e;
						case 1:
							if (value.SlotList != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0073;
						case 5:
							if (self.TeamDetailDict.TryGetValue(teamId, out value))
							{
								num2 = 1;
								continue;
							}
							goto IL_0073;
						default:
							<>8__1 = new <>c__DisplayClass27_0();
							<>8__1.slotId = slotId;
							<slotDetail>5__2 = null;
							if (self.TeamDetailDict != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_01f7;
						case 6:
							if (!self.TeamDetailDict.ContainsKey(teamId))
							{
								goto IL_01f7;
							}
							goto IL_020e;
						case 9:
							eTTask = ((ETTask)(((CoachRunningComponent)(self)).GetFromTeamDetail((teamId)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01eb;
						case 3:
							<slotDetail>5__2 = value.SlotList.Find((GloryMemorySlotDetailData s) => s.ThirdKey == <>8__1.slotId);
							goto IL_0073;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01eb;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							{
								gloryMemorySlotDetailData = <slotDetail>5__2;
								break;
							}
							IL_020e:
							num2 = 5;
							continue;
							IL_01eb:
							num2 = 0;
							continue;
							IL_0073:
							num2 = 7;
							continue;
							IL_01f7:
							num2 = 9;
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
					<>8__1 = null;
					<slotDetail>5__2 = null;
					((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<slotDetail>5__2 = null;
				((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((GloryMemorySlotDetailData)(gloryMemorySlotDetailData));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RefreshTeamBriefList>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CoachRunningComponent self;

			public int grade;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 2);
					ETTask<List<GloryMemoryTeamBriefData>> eTTask = default;
					List<GloryMemoryTeamBriefData> list = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<List<GloryMemoryTeamBriefData>>)(((GloryMemoryNetworkComponent)(((GloryMemoryComponent)(((Entity)(((Entity)(self)).ClientScene())).GloryMemoryComp())).NetworkComp())).RequestAndConvertGloryMemoryBriefInfo((grade), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (IList<int>)(null)))).GetAwaiter();
							if (!((ETTask<List<GloryMemoryTeamBriefData>>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0153;
						case 4:
							list = ((ETTask<List<GloryMemoryTeamBriefData>>)(eTTask)).GetResult();
							if (list != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 1:
							eTTask = (ETTask<List<GloryMemoryTeamBriefData>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0153;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<List<GloryMemoryTeamBriefData>>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								self.TeamBriefList = list;
								break;
							}
							IL_0153:
							num2 = 4;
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
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		internal static void SyncFromCoachTowerMainInfo(this CoachRunningComponent self, ZoneCoachTowerMainInfoResp info)
		{
			int num = 4;
			CoachRunningComponent coachRunningComponent = default;
			RepeatedField<ZoneCoachTowerPrivilegeInfo> repeatedField = default;
			Func<ZoneCoachTowerPrivilegeInfo, CoachPrivilegeData> func = default;
			Func<CoachPrivilegeData, int> func2 = default;
			Comparison<CoachPrivilegeData> comparison = default;
			KeyedList<CoachPrivilegeData, int> keyedList = default;
			while (true)
			{
				CoachRunningComponent coachRunningComponent2;
				RepeatedField<ZoneCoachTowerPrivilegeInfo> repeatedField2;
				Func<ZoneCoachTowerPrivilegeInfo, CoachPrivilegeData> func3;
				Func<CoachPrivilegeData, int> func4;
				KeyedList<CoachPrivilegeData, int> keyedList2;
				Comparison<CoachPrivilegeData> comparison2;
				switch (num)
				{
				case 0:
					coachRunningComponent2 = coachRunningComponent;
					repeatedField2 = repeatedField;
					func3 = func;
					func4 = (<>c.<>9__0_0 = (CoachPrivilegeData x) => x.ID);
					goto IL_00f1;
				default:
					self.MaxPrivilegeCount = ((ZoneCoachTowerMainInfoResp)(info)).MaxPrivilegeNum;
					self.MaxPrivilegePoints = ((ZoneCoachTowerMainInfoResp)(info)).MaxPrivilegePoint;
					self.RankPercent = ((ZoneCoachTowerMainInfoResp)(info)).RankPer;
					coachRunningComponent2 = self;
					repeatedField2 = ((ZoneCoachTowerMainInfoResp)(info)).PrivilegeList;
					func3 = GetCoachPrivilegeDataFromServer;
					func4 = <>c.<>9__0_0;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						repeatedField = repeatedField2;
						coachRunningComponent = coachRunningComponent2;
						num = 0;
						break;
					}
					goto IL_00f1;
				case 3:
					coachRunningComponent.Privileges = ServerDataConverter.ToKeyedList((IEnumerable<ZoneCoachTowerPrivilegeInfo>)(repeatedField), (Func<ZoneCoachTowerPrivilegeInfo, CoachPrivilegeData>)(func), (Func<CoachPrivilegeData, int>)(func2));
					keyedList2 = self.Privileges;
					comparison2 = <>c.<>9__0_1;
					if (comparison2 == null)
					{
						comparison = comparison2;
						keyedList = keyedList2;
						num = 2;
						break;
					}
					goto IL_0110;
				case 2:
					keyedList2 = keyedList;
					comparison2 = (<>c.<>9__0_1 = (CoachPrivilegeData lhs, CoachPrivilegeData rhs) => lhs.RequiredLevel.CompareTo(rhs.RequiredLevel));
					goto IL_0110;
				case 1:
					{
						((KeyedList<CoachPrivilegeData, int>)(keyedList)).Sort((IComparer<CoachPrivilegeData>)(Comparer<CoachPrivilegeData>.Create(comparison)));
						self.TodaySupplyCount = ((ZoneCoachTowerMainInfoResp)(info)).TodaySupplyTimes;
						self.LastSupplyTimestamp = ((ZoneCoachTowerMainInfoResp)(info)).LastSupplyTs;
						self.IsSupplySend = ((ZoneCoachTowerMainInfoResp)(info)).IsSupplySend;
						self.NewSeasonFlag = ((ZoneCoachTowerMainInfoResp)(info)).NewSeasonFlag;
						self.NotRanking = ((ZoneCoachTowerMainInfoResp)(info)).NoRanking;
						return;
					}
					IL_0110:
					comparison = comparison2;
					keyedList = keyedList2;
					num = 1;
					break;
					IL_00f1:
					func2 = func4;
					func = func3;
					repeatedField = repeatedField2;
					coachRunningComponent = coachRunningComponent2;
					num = 3;
					break;
				}
			}
		}

		private static CoachPrivilegeData GetCoachPrivilegeDataFromServer(ZoneCoachTowerPrivilegeInfo info)
		{
			return new CoachPrivilegeData
			{
				ID = ((ZoneCoachTowerPrivilegeInfo)(info)).PrivilegeId,
				RequiredLevel = ((ZoneCoachTowerPrivilegeInfo)(info)).NeedLv,
				RequiredPoint = ((ZoneCoachTowerPrivilegeInfo)(info)).NeedPoint,
				IsEnabled = ((ZoneCoachTowerPrivilegeInfo)(info)).IsEnable,
				Effect = ((ZoneCoachTowerPrivilegeInfo)(info)).Effect,
				NextEnableTimestamp = ((ZoneCoachTowerPrivilegeInfo)(info)).NextEnableTs,
				NeedCount = ((ZoneCoachTowerPrivilegeInfo)(info)).NeedCount
			};
		}

		internal static void SyncFromCoachTowerPrivilegeSwitch(this CoachRunningComponent self, ZoneCoachTowerPrivilegeSwitchResp info)
		{
			self.LastSupplyTimestamp = ((ZoneCoachTowerPrivilegeSwitchResp)(info)).LastSupplyTs;
			CoachComponent coachComponent = ((CoachRunningComponent)(self)).CoachComp();
			((CoachComponent)(coachComponent)).SetLastSupplyTime((((ZoneCoachTowerPrivilegeSwitchResp)(info)).LastSupplyTs));
			((CoachRunningComponent)(self)).UpdatePrivilege((ZoneCoachTowerPrivilegeInfo)(((ZoneCoachTowerPrivilegeSwitchResp)(info)).PrivilegeInfo));
			((CoachComponent)(coachComponent)).UpdateActivePrivilege((ZoneCoachTowerPrivilegeInfo)(((ZoneCoachTowerPrivilegeSwitchResp)(info)).PrivilegeInfo));
		}

		internal static void UpdatePrivilege(this CoachRunningComponent self, ZoneCoachTowerPrivilegeInfo info)
		{
			if (info == null)
			{
				return;
			}
			int num = 1;
			int num2 = default;
			CoachPrivilegeData coachPrivilegeData = default;
			Func<CoachPrivilegeData, int> keySelector = default;
			CoachRunningComponent coachRunningComponent = default;
			KeyedList<CoachPrivilegeData, int> keyedList2 = default;
			Comparison<CoachPrivilegeData> comparison2 = default;
			while (true)
			{
				CoachRunningComponent coachRunningComponent2;
				Func<CoachPrivilegeData, int> func;
				KeyedList<CoachPrivilegeData, int> keyedList;
				Comparison<CoachPrivilegeData> comparison;
				switch (num)
				{
				case 2:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 11;
						break;
					}
					goto IL_02da;
				case 16:
					num2 = ((KeyedList<CoachPrivilegeData, int>)(self.Privileges)).IndexOfKey((((ZoneCoachTowerPrivilegeInfo)(info)).PrivilegeId));
					coachPrivilegeData = CoachRunningComponentSystem.GetCoachPrivilegeDataFromServer((ZoneCoachTowerPrivilegeInfo)(info));
					if (coachPrivilegeData.Effect == null)
					{
						num = 2;
						break;
					}
					goto IL_02da;
				case 9:
					coachRunningComponent2 = self;
					func = <>c.<>9__3_0;
					if (func == null)
					{
						keySelector = func;
						coachRunningComponent = coachRunningComponent2;
						num = 5;
						break;
					}
					goto IL_0314;
				case 11:
					coachPrivilegeData.Effect = ((KeyedList<CoachPrivilegeData, int>)(self.Privileges))[(num2)].Effect;
					goto IL_02da;
				case 5:
					coachRunningComponent2 = coachRunningComponent;
					func = (<>c.<>9__3_0 = (CoachPrivilegeData privilege) => privilege.ID);
					goto IL_0314;
				default:
					if (self.Privileges == null)
					{
						num = 9;
						break;
					}
					goto IL_017b;
				case 17:
					if (((ZoneCoachTowerPrivilegeInfo)(info)).IsEnable)
					{
						num = 12;
						break;
					}
					goto IL_01c4;
				case 7:
					num = ((coachPrivilegeData.Effect != null) ? 6 : 15);
					break;
				case 6:
					num = ((num2 >= 0) ? 14 : 3);
					break;
				case 8:
					((KeyedList<CoachPrivilegeData, int>)(keyedList2)).Sort((IComparer<CoachPrivilegeData>)(Comparer<CoachPrivilegeData>.Create(comparison2)));
					goto IL_00c0;
				case 12:
				{
					int num3 = ((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetIntAccountPref((string)("CoachLastShowRedPrivilegeCount"), (0));
					if (((CoachRunningComponent)(self)).GetMaxPrivilegeCount() > num3)
					{
						num = 13;
						break;
					}
					goto IL_01c4;
				}
				case 15:
					Log.LogError((string)("[Coach] 特权开关响应缺少效果 privilegeId={0}"), (((ZoneCoachTowerPrivilegeInfo)(info)).PrivilegeId));
					return;
				case 14:
					((KeyedList<CoachPrivilegeData, int>)(self.Privileges))[(num2)] = (CoachPrivilegeData)(coachPrivilegeData);
					goto IL_00c0;
				case 13:
					((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).SetIntAccountPref((string)("CoachLastShowRedPrivilegeCount"), (((CoachRunningComponent)(self)).GetMaxPrivilegeCount()), (string)("default"));
					goto IL_01c4;
				case 3:
					((KeyedList<CoachPrivilegeData, int>)(self.Privileges)).Add((CoachPrivilegeData)(coachPrivilegeData));
					keyedList = self.Privileges;
					comparison = <>c.<>9__3_1;
					if (comparison == null)
					{
						comparison2 = comparison;
						keyedList2 = keyedList;
						num = 0;
						break;
					}
					goto IL_0334;
				case 0:
					keyedList = keyedList2;
					comparison = (<>c.<>9__3_1 = (CoachPrivilegeData lhs, CoachPrivilegeData rhs) => lhs.RequiredLevel.CompareTo(rhs.RequiredLevel));
					goto IL_0334;
				case 4:
					coachRunningComponent.Privileges = new KeyedList<CoachPrivilegeData, int>(keySelector, 0);
					goto IL_017b;
				case 10:
					{
						((EventDispatcherComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CoachUpdatePrivilegeActiveState
						{
							PrivilegeID = ((ZoneCoachTowerPrivilegeInfo)(info)).PrivilegeId,
							IsEnabled = ((ZoneCoachTowerPrivilegeInfo)(info)).IsEnable
						}));
						return;
					}
					IL_017b:
					num = 16;
					break;
					IL_0334:
					comparison2 = comparison;
					keyedList2 = keyedList;
					num = 8;
					break;
					IL_00c0:
					num = 17;
					break;
					IL_0314:
					keySelector = func;
					coachRunningComponent = coachRunningComponent2;
					num = 4;
					break;
					IL_01c4:
					num = 10;
					break;
					IL_02da:
					num = 7;
					break;
				}
			}
		}

		public static int GetMaxPrivilegeCount(this CoachRunningComponent self)
		{
			return self.MaxPrivilegeCount;
		}

		public static int GetMaxPrivilegePoints(this CoachRunningComponent self)
		{
			return self.MaxPrivilegePoints;
		}

		public static int GetRankPercent(this CoachRunningComponent self)
		{
			return self.RankPercent;
		}

		public static int GetNotRank(this CoachRunningComponent self)
		{
			return self.NotRanking;
		}

		public static int GetTodaySupplyCount(this CoachRunningComponent self)
		{
			return self.TodaySupplyCount;
		}

		public static long GetLastSupplyTimestamp(this CoachRunningComponent self)
		{
			return self.LastSupplyTimestamp;
		}

		public static KeyedList<CoachPrivilegeData, int> GetPrivileges(this CoachRunningComponent self)
		{
			return self.Privileges;
		}

		public static int GetActivePrivilegeCount(this CoachRunningComponent self)
		{
			int num = 2;
			CoachPrivilegeData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.Privileges != null) ? 0 : 1);
					break;
				case 1:
					return 0;
				case 0:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ((CoachComponent)(((CoachRunningComponent)(self)).CoachComp())).GetCoachLevel();
					using (IEnumerator<CoachPrivilegeData> enumerator = ((IEnumerable<CoachPrivilegeData>)self.Privileges).GetEnumerator())
					{
						while (true)
						{
							IL_00a8:
							num = 3;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current.IsEnabled)
									{
										num = 0;
										continue;
									}
									goto IL_00f2;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_008d;
									}
									num = 2;
									continue;
								case 0:
									num2 += CoachRunningComponentSystem.GetPrivilegeNeedCount((CoachPrivilegeData)(current));
									goto IL_00f2;
								case 1:
									{
										if (current.RequiredLevel <= num3)
										{
											break;
										}
										goto end_IL_008d;
									}
									IL_00f2:
									num = 1;
									continue;
								}
								goto IL_00a8;
								continue;
								end_IL_008d:
								break;
							}
							break;
						}
					}
					return num2;
				}
				}
			}
		}

		public static int GetActivePrivilegePoints(this CoachRunningComponent self)
		{
			int num = 2;
			CoachPrivilegeData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.Privileges == null) ? 1 : 0);
					break;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 0:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					int num3 = ((CoachComponent)(((CoachRunningComponent)(self)).CoachComp())).GetCoachLevel();
					using (IEnumerator<CoachPrivilegeData> enumerator = ((IEnumerable<CoachPrivilegeData>)self.Privileges).GetEnumerator())
					{
						while (true)
						{
							IL_00e9:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 3:
									num2 += current.RequiredPoint;
									goto IL_00ba;
								default:
									current = enumerator.Current;
									if (current.IsEnabled)
									{
										num = 3;
										continue;
									}
									goto IL_00ba;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0096;
									}
									num = 1;
									continue;
								case 0:
									{
										if (current.RequiredLevel <= num3)
										{
											break;
										}
										goto end_IL_0096;
									}
									IL_00ba:
									num = 0;
									continue;
								}
								goto IL_00e9;
								continue;
								end_IL_0096:
								break;
							}
							break;
						}
					}
					return num2;
				}
				}
			}
		}

		private static int GetPrivilegeNeedCount(CoachPrivilegeData privilege)
		{
			int num = ((privilege != null) ? 1 : 0);
			cfg.Coach.CCoachPrivilege cCoachPrivilege = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((privilege.NeedCount > ExprUtility.Multiply((-1691519837), (0))) ? 4 : 3);
					break;
				default:
					return 0;
				case 4:
					return privilege.NeedCount;
				case 5:
					return 0;
				case 3:
					cCoachPrivilege = ((cfg.Coach.TbCoachPrivilege)(((Tables)(CfgManager.tables)).TbCoachPrivilege)).GetOrDefault((privilege.ID));
					num = ((cCoachPrivilege == null) ? 5 : 2);
					break;
				case 2:
					return ((cfg.Coach.CCoachPrivilege)(cCoachPrivilege)).PrivilegeCountCost;
				}
			}
		}

		public static bool CanGetMorePrivilegeCount(this CoachRunningComponent self)
		{
			int num = 3;
			int num2 = default;
			cfg.Coach.CCoachLevel cCoachLevel = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = CoachUtil.GetMaxCoachLevel();
					num = ((num2 == -1) ? 1 : 2);
					break;
				case 2:
					cCoachLevel = ((cfg.Coach.TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).GetOrDefault((num2));
					num = ((cCoachLevel == null) ? 0 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return ((cfg.Coach.CCoachLevel)(cCoachLevel)).MaxActivateCount > self.MaxPrivilegeCount;
				}
			}
		}

		public static bool CanGetMorePrivilegePoints(this CoachRunningComponent self)
		{
			int num = 3;
			int num2 = default;
			cfg.Coach.CCoachLevel cCoachLevel = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				default:
					num2 = CoachUtil.GetMaxCoachLevel();
					num = ((num2 != -1) ? 1 : 2);
					break;
				case 1:
					cCoachLevel = ((cfg.Coach.TbCoachLevel)(((Tables)(CfgManager.tables)).TbCoachLevel)).GetOrDefault((num2));
					num = ((cCoachLevel == null) ? 4 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 0:
					return ((cfg.Coach.CCoachLevel)(cCoachLevel)).MaxPrivilegePoint > self.MaxPrivilegePoints;
				}
			}
		}

		public static bool IsPrivilegePendingEnable(this CoachRunningComponent self, long nextEnableTs)
		{
			int num = 4;
			ZoneSession zoneSession = default;
			object obj2 = default;
			Scene scene2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					zoneSession = (ZoneSession)obj2;
					num = ((zoneSession != null) ? 2 : 0);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((nextEnableTs > 0) ? 1 : 6);
					break;
				case 7:
					obj = ((Entity)(scene2)).GetComponent<ZoneSession>();
					goto IL_00c7;
				case 1:
				{
					Scene scene = ((Entity)(self)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 5;
					}
					else
					{
						scene2 = scene;
						num = 7;
					}
					break;
				}
				case 6:
					return (byte)(0) != 0;
				case 5:
					obj = null;
					goto IL_00c7;
				case 2:
					{
						long num2 = (long)((ServerTimeClock)(((ZoneSession)(zoneSession)).ServerTimeClock)).GetServerTime();
						return nextEnableTs > num2;
					}
					IL_00c7:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		public static int GetActiveSupplyDeliveryLimitIncreaseCount(this CoachRunningComponent self)
		{
			int num = 1;
			CoachPrivilegeData current = default;
			Cfg.Coach.SupplyDeliveryLimitIncrease supplyDeliveryLimitIncrease = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.Privileges != null) ? 0 : 2);
					break;
				case 2:
					return 0;
				case 0:
				{
					int num2 = 0;
					using IEnumerator<CoachPrivilegeData> enumerator = ((IEnumerable<CoachPrivilegeData>)self.Privileges).GetEnumerator();
					while (true)
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 5:
								if (!((CoachRunningComponent)(self)).IsPrivilegePendingEnable((current.NextEnableTimestamp)))
								{
									num = 4;
									continue;
								}
								break;
							case 1:
								if (current.IsEnabled)
								{
									num = 0;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return num2;
							default:
								current = enumerator.Current;
								if (((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).ValueCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)3)
								{
									num = 1;
									continue;
								}
								break;
							case 0:
								supplyDeliveryLimitIncrease = ((Cfg.Coach.CoachEvaluationPrivilegeBase)(current.Effect)).SupplyDeliveryLimitIncrease;
								if (supplyDeliveryLimitIncrease != null)
								{
									num = 5;
									continue;
								}
								break;
							case 4:
								num2 += ((Cfg.Coach.SupplyDeliveryLimitIncrease)(supplyDeliveryLimitIncrease)).AddPoint;
								break;
							}
							break;
						}
					}
				}
				}
			}
		}

		public static bool IsGloryMemoryTeamSlotPrivilege(this CoachRunningComponent self, int privilegeId)
		{
			int num = 4;
			Cfg.Coach.CoachEvaluationPrivilegeBase effect = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 6:
					return ((Cfg.Coach.CoachEvaluationPrivilegeBase)(effect)).ValueCase == (Cfg.Coach.CoachEvaluationPrivilegeBase.ValueOneofCase)5;
				default:
					num = ((self.Privileges == null) ? 3 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				case 1:
					effect = ((KeyedList<CoachPrivilegeData, int>)(self.Privileges))[(num2)].Effect;
					num = ((effect == null) ? 5 : 6);
					break;
				case 0:
					num2 = ((KeyedList<CoachPrivilegeData, int>)(self.Privileges)).IndexOfKey((privilegeId));
					num = ((num2 < 0) ? 2 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<GetFromTeamDetail>d__19))]
		public unsafe static ETTask GetFromTeamDetail(this CoachRunningComponent self, int teamId)
		{
			<GetFromTeamDetail>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CoachRunningComponentSystem.<GetFromTeamDetail>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static int GetTeamId(this CoachRunningComponent self)
		{
						goto __obf_state_227_default;
			__obf_state_227_default:
				if (self.TeamBriefList != null)
				{
					goto __obf_state_227_4;
				}
				goto IL_0022;
			__obf_state_227_2:
				return 0;
			__obf_state_227_4:
				if (self.TeamBriefList.Count != 0)
				{
					goto __obf_state_227_1;
				}
				goto IL_0022;
			__obf_state_227_1:
				{
					int num2 = ((LocalStorageComponent)(((Entity)(self)).LocalStorageComp())).GetIntAccountPref((string)("CoachSelectTeamId"), (ExprUtility.Multiply((-1691519837), (0))));
					if (num2 == 0)
					{
						goto __obf_state_227_3;
					}
					return num2;
				}
			__obf_state_227_3:
				{
					return ((CoachRunningComponent)(self)).GetMaxPointSlot().Item1;
				}
			IL_0022:
				goto __obf_state_227_2;


		}

		public static bool IsSlotSelectable(this CoachRunningComponent self, int teamId, int slotId)
		{
			int num;
			if (teamId != 0)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_0047;
			IL_0047:
			num = 3;
			goto IL_0009;
			IL_0009:
			GloryMemoryTeamBriefData current = default;
			GloryMemorySlotBriefData current2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((self.TeamBriefList != null) ? 0 : 2);
					continue;
				case 3:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
				{
					List<GloryMemoryTeamBriefData>.Enumerator enumerator = self.TeamBriefList.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (current.SlotList != null)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current.TeamId == teamId)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
									{
										List<GloryMemorySlotBriefData>.Enumerator enumerator2 = current.SlotList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_012a:
												num = 2;
												while (true)
												{
													switch (num)
													{
													case 1:
														return CoachUtil.IsSlotSelectableForCoach((current.UnlockedSlotCount), (current2.ShowPosition));
													case 2:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_0115;
														}
														num = 0;
														continue;
													}
													current2 = enumerator2.Current;
													if (current2.SlotId == slotId)
													{
														num = 1;
														continue;
													}
													goto IL_012a;
													continue;
													end_IL_0115:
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
								}
								continue;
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
				if (slotId >= ExprUtility.Multiply((-1691519837), (0)))
				{
					num = 1;
					continue;
				}
				break;
			}
			goto IL_0047;
		}

		public static (int teamId, int slotId) GetMaxPointSlot(this CoachRunningComponent self)
		{
			int num = 0;
			int item = default;
			int item2 = default;
			int num2 = default;
			int num3 = default;
			GloryMemoryTeamBriefData current = default;
			GloryMemorySlotBriefData current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					item = ExprUtility.Multiply((-1691519837), (0));
					item2 = -1;
					num2 = -2147483648;
					num3 = -2147483648;
					num = ((self.TeamBriefList != null) ? 2 : 1);
					break;
				case 1:
					return (teamId: 0, slotId: -1);
				case 2:
				{
					List<GloryMemoryTeamBriefData>.Enumerator enumerator = self.TeamBriefList.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										current = enumerator.Current;
										if (current.SlotList != null)
										{
											goto IL_00ca;
										}
										break;
									case 1:
									{
										List<GloryMemorySlotBriefData>.Enumerator enumerator2 = current.SlotList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0138:
												num = 4;
												while (true)
												{
													switch (num)
													{
													case 5:
														if (current2.Point == num2)
														{
															num = 1;
															continue;
														}
														goto IL_0143;
													case 1:
														if (current2.Grade <= num3)
														{
															break;
														}
														goto IL_0143;
													case 0:
														if (current2.Point >= num2)
														{
															num = 5;
															continue;
														}
														break;
													default:
														current2 = enumerator2.Current;
														if (CoachUtil.IsSlotSelectableForCoach((current.UnlockedSlotCount), (current2.ShowPosition)))
														{
															num = 0;
															continue;
														}
														break;
													case 4:
														if (enumerator2.MoveNext())
														{
															num = 3;
															continue;
														}
														goto end_IL_00ea;
													case 2:
														{
															num2 = current2.Point;
															num3 = current2.Grade;
															item = current.TeamId;
															item2 = current2.SlotId;
															break;
														}
														IL_0143:
														num = 2;
														continue;
													}
													goto IL_0138;
													continue;
													end_IL_00ea:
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
									IL_00ca:
									num = 1;
								}
								continue;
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
					return 0 switch
					{
						_ => (teamId: item, slotId: item2), 
					};
				}
				}
			}
		}

		public static int GetTeamCount(this CoachRunningComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return self.TeamBriefList.Count;
				}
				num = ((self.TeamBriefList != null) ? 1 : 2);
			}
		}

		[AsyncStateMachine(typeof(<GetTeamBriefInfo>d__24))]
		public unsafe static ETTask GetTeamBriefInfo(this CoachRunningComponent self, int grade)
		{
			<GetTeamBriefInfo>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.grade = grade;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CoachRunningComponentSystem.<GetTeamBriefInfo>d__24*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshTeamBriefList>d__25))]
		public unsafe static ETTask RefreshTeamBriefList(this CoachRunningComponent self, int grade)
		{
			<RefreshTeamBriefList>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.grade = grade;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CoachRunningComponentSystem.<RefreshTeamBriefList>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static GloryMemoryTeamBriefData GetTeamBriefDataById(this CoachRunningComponent self, int teamId)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((self.TeamBriefList[num2].TeamId == teamId) ? 5 : 4);
					break;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0091;
				case 5:
					return self.TeamBriefList[num2];
				default:
					if (self.TeamBriefList == null)
					{
						return null;
					}
					num = 1;
					break;
				case 1:
					num2 = 0;
					goto IL_0091;
				case 3:
					{
						if (num2 < self.TeamBriefList.Count)
						{
							num = 2;
							break;
						}
						return null;
					}
					IL_0091:
					num = 3;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<GetTeamSlotDetailInfo>d__27))]
		public unsafe static ETTask<GloryMemorySlotDetailData> GetTeamSlotDetailInfo(this CoachRunningComponent self, int teamId, int slotId)
		{
			<GetTeamSlotDetailInfo>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>.Create();
			obj.self = self;
			obj.teamId = teamId;
			obj.slotId = slotId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)(&obj.<>t__builder)))->Start(ref *(CoachRunningComponentSystem.<GetTeamSlotDetailInfo>d__27*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<GloryMemorySlotDetailData>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
