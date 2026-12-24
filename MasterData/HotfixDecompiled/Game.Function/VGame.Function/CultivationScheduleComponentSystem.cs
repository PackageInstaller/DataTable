namespace VGame.Function
{
	[FriendOf(typeof(CultivationScheduleComponent))]
	public static class CultivationScheduleComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<ZoneCultivateCharacterResultInfo, int> <>9__2_0;

			public static Comparison<IScheduleDetailData> <>9__7_0;

			public static Func<Cfg.Cultivation.Reward, CultivationScheduleRewardData> <>9__9_0;

			public static Comparison<CultivationScheduleRewardData> <>9__12_0;

			public static Func<Cfg.Cultivation.Reward, CultivationScheduleRewardData> <>9__13_0;

			public static Func<ZoneCultivateDaySettleStageCharacterInfo, int> <>9__19_0;

			public static Func<CultivationCharacterData, bool> <>9__28_0;

			public static Comparison<(CultivationScheduleRewardData reward, bool available)> <>9__59_0;

			public static Func<CultivationCharacterData, bool> <>9__63_0;

			public static Func<CultivationCharacterData, bool> <>9__63_1;

			public static Func<CultivationCharacterData, bool> <>9__65_0;

			public static Func<CultivationCharacterData, bool> <>9__66_0;

			internal int <SyncFromCultivateScheduleWatchResult>b__2_0(ZoneCultivateCharacterResultInfo x)
			{
				return ((ZoneCultivateCharacterResultInfo)(x)).IpId;
			}

			internal int <GetDefaultOriginComparer>b__7_0(IScheduleDetailData lhs, IScheduleDetailData rhs)
			{
				return CultivationScheduleComponentSystem.GetOriginRank((IScheduleDetailData)(lhs)).CompareTo(CultivationScheduleComponentSystem.GetOriginRank((IScheduleDetailData)(rhs)));
			}

			internal CultivationScheduleRewardData <GetLiveDataFromServer>b__9_0(Cfg.Cultivation.Reward x)
			{
				return CultivationScheduleComponentSystem.GetScheduleRewardDataFromServer((Cfg.Cultivation.Reward)(x), (((byte)(0))) != 0);
			}

			internal int <GetDefaultRewardComparer>b__12_0(CultivationScheduleRewardData lhs, CultivationScheduleRewardData rhs)
			{
				return lhs.RewardType.CompareTo(rhs.RewardType);
			}

			internal CultivationScheduleRewardData <GetTrainingDataFromServer>b__13_0(Cfg.Cultivation.Reward x)
			{
				return CultivationScheduleComponentSystem.GetScheduleRewardDataFromServer((Cfg.Cultivation.Reward)(x), (((byte)(0))) != 0);
			}

			internal int <GetDaySettlementStepDataFromServer>b__19_0(ZoneCultivateDaySettleStageCharacterInfo x)
			{
				return ((ZoneCultivateDaySettleStageCharacterInfo)(x)).IpId;
			}

			internal bool <GetDefaultEditingCharacterPosition>b__28_0(CultivationCharacterData x)
			{
								goto __obf_state_58_default;
				__obf_state_58_default:
					if (((CultivationCharacterData)(x)).IsDayAvailable())
					{
						goto __obf_state_58_0;
					}
					goto IL_001e;
				__obf_state_58_0:
					if (((CultivationCharacterData)(x)).CanSelectSchedule())
					{
						goto __obf_state_58_2;
					}
					goto IL_001e;
				__obf_state_58_2:
					return (x.IsScheduleConfirmed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				__obf_state_58_3:
					{
						return (byte)(0) != 0;
					}
				IL_001e:
					goto __obf_state_58_3;


			}

			internal int <GetVisibleLiveRewardsForSchedule>b__59_0((CultivationScheduleRewardData reward, bool available) lhs, (CultivationScheduleRewardData reward, bool available) rhs)
			{
				return lhs.reward.RewardType.CompareTo(rhs.reward.RewardType);
			}

			internal bool <ValidateLiveScheduleHost>b__63_0(CultivationCharacterData x)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((CultivationCharacterData)(x)).GetLiveHostFlag();
					case 1:
						return (byte)(0) != 0;
					}
					num = (((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)) ? 0 : 1);
				}
			}

			internal bool <ValidateLiveScheduleHost>b__63_1(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2));
			}

			internal bool <GetScheduledLiveID>b__65_0(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2));
			}

			internal bool <GetScheduledLiveSpecialities>b__66_0(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass70_0
		{
			public CultivationCharacterData character;

			public CultivationLiveData liveData;

			public Dictionary<int, int> attributes;

			internal bool <GetScheduledAttributeRewards>b__1(CultivationScheduleRewardData x)
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((!((CultivationCharacterData)(character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2), (((CultivationLiveData)(liveData)).ScheduleID))) ? 1 : 3);
						break;
					case 3:
						return x.IsGlobal;
					case 1:
						return (byte)(0) != 0;
					default:
						num = ((!((CultivationCharacterData)(character)).GetLiveHostFlag()) ? 2 : 0);
						break;
					case 0:
						return (byte)(1) != 0;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <GetNightArrangeList>d__47<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : class, INightScheduleDetailData
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			private CultivationScheduleComponent self;

			public CultivationScheduleComponent <>3__self;

			private Func<T, bool> predicate;

			public Func<T, bool> <>3__predicate;

			private List<INightScheduleDetailData>.Enumerator <>7__wrap1;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetNightArrangeList>d__47(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if (num == -3 || num == (1))
				{
					try
					{
					}
					finally
					{
						<>m__Finally1();
					}
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					if (num != 0)
					{
						if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							return (byte)(0) != 0;
						}
						<>1__state = -3;
					}
					else
					{
						<>1__state = -1;
						if (self.NightSchedules == null)
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						<>7__wrap1 = self.NightSchedules.GetEnumerator();
						<>1__state = -3;
					}
					while (<>7__wrap1.MoveNext())
					{
						if (<>7__wrap1.Current is T val && (predicate == null || predicate(val)))
						{
							<>2__current = val;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
					}
					<>m__Finally1();
					<>7__wrap1 = default;
					return (byte)(0) != 0;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<GetNightArrangeList>d__47<T> obj;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					obj = this;
				}
				else
				{
					obj = new <GetNightArrangeList>d__47<T>(0);
				}
				obj.self = <>3__self;
				obj.predicate = <>3__predicate;
				return obj;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetNightBattleOption>d__108 : IEnumerable<CultivationNightBattleOptionData>, IEnumerable, IEnumerator<CultivationNightBattleOptionData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationNightBattleOptionData <>2__current;

			private int <>l__initialThreadId;

			private CultivationScheduleComponent self;

			public CultivationScheduleComponent <>3__self;

			private Func<CultivationNightBattleOptionData, bool> predicate;

			public Func<CultivationNightBattleOptionData, bool> <>3__predicate;

			private List<CultivationNightBattleOptionData>.Enumerator <>7__wrap1;

			CultivationNightBattleOptionData IEnumerator<CultivationNightBattleOptionData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetNightBattleOption>d__108(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 == (1))
						{
							goto IL_0048;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0048;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationScheduleComponentSystem.<GetNightBattleOption>d__108)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 7;
					List<CultivationNightBattleOptionData> list = default;
					CultivationNightBattleOptionData current = default;
					CultivationNightBattleData cultivationNightBattleData = default;
					int num2 = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 3:
							<>7__wrap1 = list.GetEnumerator();
							<>1__state = -3;
							goto IL_00bf;
						case 8:
							<>1__state = -3;
							goto IL_00bf;
						case 11:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 0:
							obj = cultivationNightBattleData.NightBattleOptions;
							goto IL_0204;
						case 9:
							num = (<>7__wrap1.MoveNext() ? 6 : 4);
							break;
						case 13:
							if (!predicate(current))
							{
								goto IL_00bf;
							}
							goto IL_0151;
						case 12:
							return (byte)(0) != 0;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 1 : 10);
							break;
						case 1:
						{
							<>1__state = -1;
							CultivationNightBattleData nightBattleData = self.NightBattleData;
							if (nightBattleData == null)
							{
								cultivationNightBattleData = nightBattleData;
								num = 5;
							}
							else
							{
								cultivationNightBattleData = nightBattleData;
								num = 0;
							}
							break;
						}
						case 14:
							return (byte)(0) != 0;
						case 10:
							num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 14);
							break;
						case 2:
							list = (List<CultivationNightBattleOptionData>)obj2;
							num = ((list != null) ? 3 : 12);
							break;
						case 6:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 13;
								break;
							}
							goto IL_0151;
						case 5:
							obj = null;
							goto IL_0204;
						case 4:
							{
								((CultivationScheduleComponentSystem.<GetNightBattleOption>d__108)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_0151:
							num = 11;
							break;
							IL_00bf:
							num = 9;
							break;
							IL_0204:
							obj2 = obj;
							num = 2;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationNightBattleOptionData> IEnumerable<CultivationNightBattleOptionData>.GetEnumerator()
			{
				<GetNightBattleOption>d__108 obj = default;
								goto __obf_state_59_default;
				__obf_state_59_4:
					<>1__state = 0;
					obj = this;
					goto IL_0037;
				__obf_state_59_3:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_59_4;
					}
					goto IL_0091;
				__obf_state_59_0:
					obj = new <GetNightBattleOption>d__108(0);
					goto IL_0037;
				__obf_state_59_default:
					if (<>1__state == -2)
					{
						goto __obf_state_59_3;
					}
					goto IL_0091;
				__obf_state_59_2:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0037:
					goto __obf_state_59_2;
				IL_0091:
					goto __obf_state_59_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationNightBattleOptionData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetScheduleList>d__53<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IEnumerator, IDisposable where T : class, IScheduleDetailData
		{
			private int <>1__state;

			private T <>2__current;

			private int <>l__initialThreadId;

			private CultivationScheduleComponent self;

			public CultivationScheduleComponent <>3__self;

			private Func<T, bool> predicate;

			public Func<T, bool> <>3__predicate;

			private List<IScheduleDetailData>.Enumerator <>7__wrap1;

			T IEnumerator<T>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetScheduleList>d__53(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if (num == -3 || num == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					try
					{
					}
					finally
					{
						<>m__Finally1();
					}
				}
			}

			private unsafe bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					if (num != 0)
					{
						if (num != (1))
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						<>1__state = -3;
					}
					else
					{
						<>1__state = -1;
						IndexedList<List<IScheduleDetailData>> schedules = self.Schedules;
						IUniqueIndex<List<IScheduleDetailData>, System.Type> uniqueIndex = ((schedules != null) ? ((IndexedList<List<IScheduleDetailData>>)(schedules)).GetUniqueIndex<ScheduleDataTag, System.Type>() : null);
						if (uniqueIndex == null)
						{
							return (byte)(0) != 0;
						}
						System.Type typeFromHandle = typeof(T);
						List<IScheduleDetailData> list = default;
						if (!((IUniqueIndex<List<IScheduleDetailData>, System.Type>)(uniqueIndex)).TryGet((System.Type)(typeFromHandle), out *(List<IScheduleDetailData>*)((UIntPtr)(&list))))
						{
							return (byte)(0) != 0;
						}
						<>7__wrap1 = list.GetEnumerator();
						<>1__state = -3;
					}
					while (<>7__wrap1.MoveNext())
					{
						if (<>7__wrap1.Current is T val && (predicate == null || predicate(val)))
						{
							<>2__current = val;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						}
					}
					<>m__Finally1();
					<>7__wrap1 = default;
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				<GetScheduleList>d__53<T> obj;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					obj = this;
				}
				else
				{
					obj = new <GetScheduleList>d__53<T>(0);
				}
				obj.self = <>3__self;
				obj.predicate = <>3__predicate;
				return obj;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetScheduleList>d__57 : IEnumerable<IScheduleDetailData>, IEnumerable, IEnumerator<IScheduleDetailData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IScheduleDetailData <>2__current;

			private int <>l__initialThreadId;

			private CultivationScheduleComponent self;

			public CultivationScheduleComponent <>3__self;

			private cfg.Cultivation.ECharacterScheduleType scheduleType;

			public cfg.Cultivation.ECharacterScheduleType <>3__scheduleType;

			private Func<IScheduleDetailData, bool> predicate;

			public Func<IScheduleDetailData, bool> <>3__predicate;

			private List<IScheduleDetailData>.Enumerator <>7__wrap1;

			IScheduleDetailData IEnumerator<IScheduleDetailData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetScheduleList>d__57(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0048;
					case 0:
						{
							if (num2 == (1))
							{
								goto IL_0048;
							}
							return;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationScheduleComponentSystem.<GetScheduleList>d__57)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private unsafe bool MoveNext()
			{
				try
				{
					int num = 5;
					IScheduleDetailData current = default;
					IndexedList<List<IScheduleDetailData>> indexedList = default;
					int num2 = default;
					IUniqueIndex<List<IScheduleDetailData>, cfg.Cultivation.ECharacterScheduleType> uniqueIndex = default;
					List<IScheduleDetailData> list = default;
					object obj = default;
					while (true)
					{
						object obj2;
						switch (num)
						{
						case 0:
							obj2 = null;
							goto IL_0272;
						case 1:
							<>1__state = -3;
							goto IL_01e9;
						case 9:
							if (predicate(current))
							{
								goto IL_0163;
							}
							goto IL_01e9;
						case 10:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 13:
						{
							<>1__state = -1;
							IndexedList<List<IScheduleDetailData>> schedules = self.Schedules;
							if (schedules == null)
							{
								indexedList = schedules;
								num = 0;
							}
							else
							{
								indexedList = schedules;
								num = 7;
							}
							break;
						}
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 13 : 14);
							break;
						case 7:
							obj2 = ((IndexedList<List<IScheduleDetailData>>)(indexedList)).GetUniqueIndex<ScheduleTypeTag, cfg.Cultivation.ECharacterScheduleType>();
							goto IL_0272;
						case 11:
							return (byte)(0) != 0;
						case 2:
							num = ((!<>7__wrap1.MoveNext()) ? 12 : 6);
							break;
						case 15:
							num = ((!((IUniqueIndex<List<IScheduleDetailData>, cfg.Cultivation.ECharacterScheduleType>)(uniqueIndex)).TryGet((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), out *(List<IScheduleDetailData>*)((UIntPtr)(&list)))) ? 8 : 16);
							break;
						case 14:
							num = ((num2 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 1);
							break;
						case 8:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 16:
							<>7__wrap1 = list.GetEnumerator();
							<>1__state = -3;
							goto IL_01e9;
						case 6:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 9;
								break;
							}
							goto IL_0163;
						case 4:
							return (byte)(0) != 0;
						case 3:
							uniqueIndex = (IUniqueIndex<List<IScheduleDetailData>, cfg.Cultivation.ECharacterScheduleType>)obj;
							num = ((uniqueIndex == null) ? 11 : 15);
							break;
						case 12:
							{
								((CultivationScheduleComponentSystem.<GetScheduleList>d__57)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_01e9:
							num = 2;
							break;
							IL_0272:
							obj = obj2;
							num = 3;
							break;
							IL_0163:
							num = 10;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<IScheduleDetailData> IEnumerable<IScheduleDetailData>.GetEnumerator()
			{
				<GetScheduleList>d__57 obj = default;
								goto __obf_state_60_default;
				__obf_state_60_0:
					obj = new <GetScheduleList>d__57(0);
					goto IL_0052;
				__obf_state_60_default:
					if (<>1__state == -2)
					{
						goto __obf_state_60_2;
					}
					goto IL_005a;
				__obf_state_60_4:
					<>1__state = 0;
					obj = this;
					goto IL_0052;
				__obf_state_60_2:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_60_4;
					}
					goto IL_005a;
				__obf_state_60_1:
					{
						obj.self = <>3__self;
						obj.scheduleType = <>3__scheduleType;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0052:
					goto __obf_state_60_1;
				IL_005a:
					goto __obf_state_60_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<IScheduleDetailData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <ValidateLiveScheduleHost>d__63 : IEnumerable<CultivationCharacterData>, IEnumerable, IEnumerator<CultivationCharacterData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationCharacterData <>2__current;

			private int <>l__initialThreadId;

			private CultivationScheduleComponent self;

			public CultivationScheduleComponent <>3__self;

			private CultivationScriptComponent <scriptComp>5__2;

			private int <hostCount>5__3;

			private IEnumerator<CultivationCharacterData> <>7__wrap3;

			CultivationCharacterData IEnumerator<CultivationCharacterData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <ValidateLiveScheduleHost>d__63(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						if (num2 == (1))
						{
							goto IL_0048;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0048;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationScheduleComponentSystem.<ValidateLiveScheduleHost>d__63)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 8;
					Func<CultivationCharacterData, bool> func2 = default;
					CultivationScriptComponent cultivationScriptComponent3 = default;
					CultivationCharacterData cultivationCharacterData = default;
					CultivationScriptComponent cultivationScriptComponent2 = default;
					Func<CultivationCharacterData, bool> func3 = default;
					CultivationCharacterData current = default;
					while (true)
					{
						CultivationScriptComponent cultivationScriptComponent4;
						Func<CultivationCharacterData, bool> func4;
						CultivationScriptComponent cultivationScriptComponent;
						Func<CultivationCharacterData, bool> func;
						switch (num)
						{
						case 16:
							<>1__state = -1;
							<scriptComp>5__2 = ((CultivationScheduleComponent)(self)).ScriptComp();
							<hostCount>5__3 = 0;
							cultivationScriptComponent4 = <scriptComp>5__2;
							func4 = <>c.<>9__63_0;
							if (func4 == null)
							{
								func2 = func4;
								cultivationScriptComponent3 = cultivationScriptComponent4;
								num = 5;
								break;
							}
							goto IL_03a8;
						case 5:
							cultivationScriptComponent4 = cultivationScriptComponent3;
							func4 = (<>c.<>9__63_0 = (CultivationCharacterData x) =>
							{
								int num3 = 2;
								while (true)
								{
									switch (num3)
									{
									default:
										num3 = (((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)) ? 0 : 1);
										break;
									case 0:
										return ((CultivationCharacterData)(x)).GetLiveHostFlag();
									case 1:
										return (byte)(0) != 0;
									}
								}
							});
							goto IL_03a8;
						case 9:
							cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetCharacterByCondition((Func<CultivationCharacterData, bool>)(func3));
							if (cultivationCharacterData != null)
							{
								num = 11;
								break;
							}
							goto IL_00a3;
						default:
							num = <>1__state switch
							{
								0 => 16, 
								2 => 14, 
								1 => 10, 
								_ => 1, 
							};
							break;
						case 6:
							num = (<>7__wrap3.MoveNext() ? 2 : 7);
							break;
						case 0:
							current.IsScheduleConfirmed = (byte)(0) != 0;
							((CultivationCharacterData)(current)).SetLiveHostFlag((((byte)(0))) != 0);
							<>2__current = current;
							<>1__state = 1;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						case 7:
							((CultivationScheduleComponentSystem.<ValidateLiveScheduleHost>d__63)(this)).<>m__Finally1();
							<>7__wrap3 = null;
							num = ((<hostCount>5__3 <= 0) ? 15 : 4);
							break;
						case 4:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 13:
						{
							int num2 = <hostCount>5__3;
							<hostCount>5__3 = num2 + ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_0321;
						}
						case 10:
							<>1__state = -3;
							goto IL_00e7;
						case 11:
							cultivationCharacterData.IsScheduleConfirmed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							((CultivationCharacterData)(cultivationCharacterData)).SetLiveHostFlag((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							<>2__current = cultivationCharacterData;
							<>1__state = 2;
							return (byte)(1) != 0;
						case 15:
							cultivationScriptComponent = <scriptComp>5__2;
							func = <>c.<>9__63_1;
							if (func == null)
							{
								func3 = func;
								cultivationScriptComponent2 = cultivationScriptComponent;
								num = 3;
								break;
							}
							goto IL_03c8;
						case 2:
							current = <>7__wrap3.Current;
							if (<hostCount>5__3 > 0)
							{
								num = 0;
								break;
							}
							goto IL_00e7;
						case 12:
						{
							IEnumerable<CultivationCharacterData> enumerable = ((CultivationScriptComponent)(cultivationScriptComponent3)).GetCharacters((Func<CultivationCharacterData, bool>)(func2));
							<>7__wrap3 = enumerable.GetEnumerator();
							<>1__state = -3;
							goto IL_0321;
						}
						case 1:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 3:
							cultivationScriptComponent = cultivationScriptComponent2;
							func = (<>c.<>9__63_1 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)));
							goto IL_03c8;
						case 14:
							<>1__state = -1;
							goto IL_00a3;
						case 17:
							{
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_03c8:
							func3 = func;
							cultivationScriptComponent2 = cultivationScriptComponent;
							num = 9;
							break;
							IL_00e7:
							num = 13;
							break;
							IL_0321:
							num = 6;
							break;
							IL_03a8:
							func2 = func4;
							cultivationScriptComponent3 = cultivationScriptComponent4;
							num = 12;
							break;
							IL_00a3:
							num = 17;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						<>7__wrap3.Dispose();
						return;
					}
					<>1__state = -1;
					if (<>7__wrap3 != null)
					{
						num = 1;
						continue;
					}
					return;
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationCharacterData> IEnumerable<CultivationCharacterData>.GetEnumerator()
			{
				<ValidateLiveScheduleHost>d__63 obj = default;
								goto __obf_state_61_default;
				__obf_state_61_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_61_1;
					}
					goto IL_0022;
				__obf_state_61_default:
					if (<>1__state == -2)
					{
						goto __obf_state_61_0;
					}
					goto IL_0022;
				__obf_state_61_3:
					obj = new <ValidateLiveScheduleHost>d__63(0);
					goto IL_0041;
				__obf_state_61_1:
					<>1__state = 0;
					obj = this;
					goto IL_0041;
				__obf_state_61_4:
					{
						obj.self = <>3__self;
						return obj;
					}
				IL_0041:
					goto __obf_state_61_4;
				IL_0022:
					goto __obf_state_61_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationCharacterData>)(this)).GetEnumerator();
			}
		}

		internal unsafe static void SyncFromCultivateInfo(this CultivationScheduleComponent self, ZoneCultivateInfo info)
		{
			int num = 5;
			object obj10 = default;
			<>c__DisplayClass0_0 obj2 = default;
			ZoneCultivateDayArrangeInfo zoneCultivateDayArrangeInfo5 = default;
			object obj9 = default;
			ZoneCultivateDayArrangeInfo zoneCultivateDayArrangeInfo3 = default;
			CultivationScheduleComponent cultivationScheduleComponent3 = default;
			ZoneCultivateMercenaryInfo zoneCultivateMercenaryInfo = default;
			ZoneCultivateDayArrangeInfo zoneCultivateDayArrangeInfo2 = default;
			object obj8 = default;
			ZoneCultivateDayArrangeInfo zoneCultivateDayArrangeInfo4 = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			object obj6 = default;
			object obj = default;
			while (true)
			{
				object obj7;
				object obj3;
				CultivationScheduleComponent cultivationScheduleComponent2;
				object obj11;
				object obj5;
				object obj4;
				switch (num)
				{
				case 4:
					obj7 = null;
					goto IL_0402;
				case 6:
				{
					AddSchedules((List<IScheduleDetailData>)(ServerDataConverter.ToSortedList((IEnumerable<ZoneCultivateTrainInfo>)(obj10), (Func<ZoneCultivateTrainInfo, IScheduleDetailData>)(new Func<ZoneCultivateTrainInfo, IScheduleDetailData>(GetTrainingDataFromServer)), (Comparer<IScheduleDetailData>)(CultivationScheduleComponentSystem.GetDefaultOriginComparer()))), ref *(CultivationScheduleComponentSystem.<>c__DisplayClass0_0*)((UIntPtr)(&obj2)));
					ZoneCultivateDayArrangeInfo zoneCultivateDayArrangeInfo8 = ((ZoneCultivateInfo)(info)).DayArrangeInfo;
					if (zoneCultivateDayArrangeInfo8 == null)
					{
						zoneCultivateDayArrangeInfo5 = zoneCultivateDayArrangeInfo8;
						num = 4;
					}
					else
					{
						zoneCultivateDayArrangeInfo5 = zoneCultivateDayArrangeInfo8;
						num = 11;
					}
					continue;
				}
				case 14:
				{
					AddSchedules((List<IScheduleDetailData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateRestInfo>)(obj9), (Func<ZoneCultivateRestInfo, IScheduleDetailData>)(new Func<ZoneCultivateRestInfo, IScheduleDetailData>(GetRestDataFromServer)))), ref *(CultivationScheduleComponentSystem.<>c__DisplayClass0_0*)((UIntPtr)(&obj2)));
					ZoneCultivateDayArrangeInfo zoneCultivateDayArrangeInfo7 = ((ZoneCultivateInfo)(info)).DayArrangeInfo;
					if (zoneCultivateDayArrangeInfo7 == null)
					{
						zoneCultivateDayArrangeInfo3 = zoneCultivateDayArrangeInfo7;
						num = 10;
					}
					else
					{
						zoneCultivateDayArrangeInfo3 = zoneCultivateDayArrangeInfo7;
						num = 7;
					}
					continue;
				}
				case 11:
					obj7 = ((ZoneCultivateDayArrangeInfo)(zoneCultivateDayArrangeInfo5)).RestInfoList;
					goto IL_0402;
				case 7:
					obj3 = ((ZoneCultivateDayArrangeInfo)(zoneCultivateDayArrangeInfo3)).DateArrangeList;
					goto IL_0429;
				case 8:
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					obj11 = ((ZoneCultivateMercenaryInfo)(zoneCultivateMercenaryInfo)).MercenaryList;
					goto IL_038b;
				case 0:
					obj5 = ((ZoneCultivateDayArrangeInfo)(zoneCultivateDayArrangeInfo2)).LiveInfoList;
					goto IL_03b4;
				case 17:
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					obj11 = null;
					goto IL_038b;
				case 12:
					obj4 = null;
					goto IL_03db;
				case 13:
					obj2.self.HasNightMeetingFlag = ((ZoneCultivateNightArrangeInfo)(((ZoneCultivateInfo)(info)).NightArrangeInfo)).HealingMeetingAvailable;
					obj2.self.SelectedNightBattleInstanceID = ((ZoneCultivateNightArrangeInfo)(((ZoneCultivateInfo)(info)).NightArrangeInfo)).NightBattleInstanceId;
					obj2.self.NightMeetingFlag = (uint)((ZoneCultivateNightArrangeInfo)(((ZoneCultivateInfo)(info)).NightArrangeInfo)).NightMeethingFlag > (uint)(0);
					goto IL_0170;
				case 2:
				{
					AddSchedules((List<IScheduleDetailData>)(ServerDataConverter.ToSortedList((IEnumerable<ZoneCultivateLiveInfo>)(obj8), (Func<ZoneCultivateLiveInfo, IScheduleDetailData>)(new Func<ZoneCultivateLiveInfo, IScheduleDetailData>(GetLiveDataFromServer)), (Comparer<IScheduleDetailData>)(CultivationScheduleComponentSystem.GetDefaultOriginComparer()))), ref *(CultivationScheduleComponentSystem.<>c__DisplayClass0_0*)((UIntPtr)(&obj2)));
					ZoneCultivateDayArrangeInfo zoneCultivateDayArrangeInfo6 = ((ZoneCultivateInfo)(info)).DayArrangeInfo;
					if (zoneCultivateDayArrangeInfo6 == null)
					{
						zoneCultivateDayArrangeInfo4 = zoneCultivateDayArrangeInfo6;
						num = 12;
					}
					else
					{
						zoneCultivateDayArrangeInfo4 = zoneCultivateDayArrangeInfo6;
						num = 16;
					}
					continue;
				}
				case 9:
					cultivationScheduleComponent.HasAnyAssistCharacters = CultivationScheduleComponentSystem.HasAnyAssistCharacters((IReadOnlyList<ZoneCultivateMercenaryItemInfo>)(obj6));
					obj2.self.InvestigateFlag = ((ZoneCultivateInfo)(info)).InvestigateFlag;
					obj2.self.RequestAssistFlag = (EnumCultivateMercenaryStatus)((ZoneCultivateInfo)(info)).MercenaryFlag;
					obj2.self.NightHealingCharacterIP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateInfo)(info)).NightHealingIpId;
					obj2.self.LiveGuestCharacterIP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateInfo)(info)).GuestIpId;
					obj2.self.LiveLimitCount = ((ZoneCultivateInfo)(info)).LiveCharacterCountLimit;
					if (((ZoneCultivateInfo)(info)).NightArrangeInfo != null)
					{
						num = 13;
						continue;
					}
					goto IL_0170;
				case 1:
					obj5 = null;
					goto IL_03b4;
				case 16:
					obj4 = ((ZoneCultivateDayArrangeInfo)(zoneCultivateDayArrangeInfo4)).TrainInfoList;
					goto IL_03db;
				case 10:
					obj3 = null;
					goto IL_0429;
				case 15:
				{
					obj2.self.NightBattleData = CultivationScheduleComponentSystem.GetNightBattleDataFromServer((CultivationScheduleComponent)(obj2.self), (ZoneCultivateNightBattleInfo)(((ZoneCultivateInfo)(info)).NightBattleInfo));
					obj2.self.Schedules = new IndexedList<List<IScheduleDetailData>>();
					((IndexedList<List<IScheduleDetailData>>)(obj2.self.Schedules)).AddUniqueIndex<ScheduleDataTag, System.Type>((IEqualityComparer<System.Type>)(null));
					((IndexedList<List<IScheduleDetailData>>)(obj2.self.Schedules)).AddUniqueIndex<ScheduleTypeTag, cfg.Cultivation.ECharacterScheduleType>((IEqualityComparer<cfg.Cultivation.ECharacterScheduleType>)(null));
					ZoneCultivateDayArrangeInfo zoneCultivateDayArrangeInfo = ((ZoneCultivateInfo)(info)).DayArrangeInfo;
					if (zoneCultivateDayArrangeInfo == null)
					{
						zoneCultivateDayArrangeInfo2 = zoneCultivateDayArrangeInfo;
						num = 1;
					}
					else
					{
						zoneCultivateDayArrangeInfo2 = zoneCultivateDayArrangeInfo;
						num = 0;
					}
					continue;
				}
				case 3:
					{
						AddSchedules((List<IScheduleDetailData>)(ServerDataConverter.ToList((IEnumerable<ZoneCultivateDateArrangeInfo>)(obj), (Func<ZoneCultivateDateArrangeInfo, IScheduleDetailData>)(new Func<ZoneCultivateDateArrangeInfo, IScheduleDetailData>(GetDateDataFromServer)))), ref *(CultivationScheduleComponentSystem.<>c__DisplayClass0_0*)((UIntPtr)(&obj2)));
						return;
					}
					IL_0429:
					obj = obj3;
					num = 3;
					continue;
					IL_0170:
					num = 15;
					continue;
					IL_03db:
					obj10 = obj4;
					num = 6;
					continue;
					IL_03b4:
					obj8 = obj5;
					num = 2;
					continue;
					IL_038b:
					obj6 = obj11;
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 9;
					continue;
					IL_0402:
					obj9 = obj7;
					num = 14;
					continue;
				}
				obj2.self = self;
				obj2.self.ScheduleWatchingCharacterIP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateInfo)(info)).WatchingIpId;
				CultivationScheduleComponent cultivationScheduleComponent4 = obj2.self;
				ZoneCultivateMercenaryInfo zoneCultivateMercenaryInfo2 = ((ZoneCultivateInfo)(info)).MercenaryChange;
				if (zoneCultivateMercenaryInfo2 == null)
				{
					zoneCultivateMercenaryInfo = zoneCultivateMercenaryInfo2;
					cultivationScheduleComponent3 = cultivationScheduleComponent4;
					num = 17;
				}
				else
				{
					zoneCultivateMercenaryInfo = zoneCultivateMercenaryInfo2;
					cultivationScheduleComponent3 = cultivationScheduleComponent4;
					num = 8;
				}
			}
		}

		internal static void SyncFromCultivateStage(this CultivationScheduleComponent self, ZoneCultivateChangeNextStageResp info)
		{
			self.ScheduleWatchingCharacterIP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateChangeNextStageResp)(info)).WatchingIpId;
			self.InvestigateFlag = ((ZoneCultivateChangeNextStageResp)(info)).InvestigateFlag;
			self.RequestAssistFlag = (EnumCultivateMercenaryStatus)((ZoneCultivateChangeNextStageResp)(info)).MercenaryFlag;
		}

		internal static void SyncFromCultivateScheduleWatchResult(this CultivationScheduleComponent self, ZoneCultivateScheduleWatchInfo info)
		{
			int num = 0;
			CultivationScheduleComponent cultivationScheduleComponent2 = default;
			CultivationScheduleWatchResultData cultivationScheduleWatchResultData = default;
			CultivationScheduleWatchResultData cultivationScheduleWatchResultData2 = default;
			RepeatedField<ZoneCultivateCharacterResultInfo> repeatedField = default;
			Func<ZoneCultivateCharacterResultInfo, CultivationScheduleWatchCharacterResultData> func = default;
			Func<ZoneCultivateCharacterResultInfo, int> func2 = default;
			while (true)
			{
				CultivationScheduleComponent cultivationScheduleComponent3;
				CultivationScheduleWatchResultData cultivationScheduleWatchResultData3;
				CultivationScheduleWatchResultData cultivationScheduleWatchResultData4;
				RepeatedField<ZoneCultivateCharacterResultInfo> repeatedField2;
				Func<ZoneCultivateCharacterResultInfo, CultivationScheduleWatchCharacterResultData> func3;
				Func<ZoneCultivateCharacterResultInfo, int> func4;
				switch (num)
				{
				case 1:
					cultivationScheduleComponent3 = cultivationScheduleComponent2;
					cultivationScheduleWatchResultData3 = cultivationScheduleWatchResultData;
					cultivationScheduleWatchResultData4 = cultivationScheduleWatchResultData2;
					repeatedField2 = repeatedField;
					func3 = func;
					func4 = (<>c.<>9__2_0 = (ZoneCultivateCharacterResultInfo x) => ((ZoneCultivateCharacterResultInfo)(x)).IpId);
					goto IL_009e;
				default:
					cultivationScheduleComponent3 = self;
					cultivationScheduleWatchResultData3 = new CultivationScheduleWatchResultData
					{
						TeamResult = CultivationScheduleComponentSystem.GetScheduleWatchTeamDataFromServer((ZoneCultivateTeamChangeResultInfo)(((ZoneCultivateScheduleWatchInfo)(info)).AfterTeamInfo))
					};
					cultivationScheduleWatchResultData4 = cultivationScheduleWatchResultData3;
					repeatedField2 = ((ZoneCultivateScheduleWatchInfo)(info)).CharacterList;
					func3 = GetScheduleWatchCharacterDataFromServer;
					func4 = <>c.<>9__2_0;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						repeatedField = repeatedField2;
						cultivationScheduleWatchResultData2 = cultivationScheduleWatchResultData4;
						cultivationScheduleWatchResultData = cultivationScheduleWatchResultData3;
						cultivationScheduleComponent2 = cultivationScheduleComponent3;
						num = 1;
						break;
					}
					goto IL_009e;
				case 2:
					{
						CultivationScheduleComponent cultivationScheduleComponent = cultivationScheduleComponent2;
						CultivationScheduleWatchResultData scheduleWatchResult = cultivationScheduleWatchResultData;
						cultivationScheduleWatchResultData2.CharacterResults = ServerDataConverter.ToMap((IEnumerable<ZoneCultivateCharacterResultInfo>)(repeatedField), (Func<ZoneCultivateCharacterResultInfo, CultivationScheduleWatchCharacterResultData>)(func), (Func<ZoneCultivateCharacterResultInfo, int>)(func2));
						cultivationScheduleComponent.ScheduleWatchResult = scheduleWatchResult;
						return;
					}
					IL_009e:
					func2 = func4;
					func = func3;
					repeatedField = repeatedField2;
					cultivationScheduleWatchResultData2 = cultivationScheduleWatchResultData4;
					cultivationScheduleWatchResultData = cultivationScheduleWatchResultData3;
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					num = 2;
					break;
				}
			}
		}

		internal static void SyncFromDaySettleStageShow(this CultivationScheduleComponent self, ZoneCultivateDaySettleStageShowInfo info)
		{
			switch (0)
			{
			}
			CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData = null;
			CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData2 = null;
			using (IEnumerator<ZoneCultivateDaySettleStageShowStepInfo> enumerator = ((ZoneCultivateDaySettleStageShowInfo)(info)).StepList.GetEnumerator())
			{
				ZoneCultivateDaySettleStageShowStepInfo current = default;
				int num2 = default;
				while (true)
				{
					IL_0072:
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 3:
							cultivationDaySettlementStepResultData2 = CultivationScheduleComponentSystem.GetDaySettlementStepDataFromServer((ZoneCultivateDaySettleStageShowStepInfo)(current));
							break;
						case 4:
							if (num2 != 2)
							{
								break;
							}
							num = 3;
							continue;
						default:
							current = enumerator.Current;
							num2 = ((ZoneCultivateDaySettleStageShowStepInfo)(current)).StepType;
							num = ((num2 == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 4);
							continue;
						case 0:
							cultivationDaySettlementStepResultData = CultivationScheduleComponentSystem.GetDaySettlementStepDataFromServer((ZoneCultivateDaySettleStageShowStepInfo)(current));
							break;
						case 1:
							if (enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							goto end_IL_003e;
						}
						goto IL_0072;
						continue;
						end_IL_003e:
						break;
					}
					break;
				}
			}
			switch ((cultivationDaySettlementStepResultData != null) ? ((cultivationDaySettlementStepResultData2 == null) ? 2 : 0) : 1)
			{
			default:
				Log.LogError((string)("[Cultivation] 白天结算初始数据为空"));
				break;
			case 2:
				Log.LogError((string)("[Cultivation] 白天结算最终数据为空"));
				break;
			case 0:
				self.DaySettlementResult = new CultivationDaySettlementResultData
				{
					OriginResult = cultivationDaySettlementStepResultData,
					FinalResult = cultivationDaySettlementStepResultData2
				};
				break;
			}
		}

		internal static void SyncFromCultivateNightHealingResult(this CultivationScheduleComponent self, ZoneCultivateNightHealthStageShowInfo info)
		{
			self.NightHealingResult = new CultivationNightHealingResultData
			{
				CharacterResult = CultivationScheduleComponentSystem.GetNightHealingCharacterDataFromServer((ZoneCultivateNightHealthStageShowCharacterInfo)(((ZoneCultivateNightHealthStageShowInfo)(info)).CharacterInfo)),
				ExplosionPoints = ServerDataConverter.ToList((IEnumerable<ZoneCultivateExplosionPointDetailInfo>)(((ZoneCultivateExplosionPointInfo)(((ZoneCultivateNightHealthStageShowInfo)(info)).ExplosionPointInfo)).ExplosionPointList), (Func<ZoneCultivateExplosionPointDetailInfo, ExplosionPointData>)(new Func<ZoneCultivateExplosionPointDetailInfo, ExplosionPointData>(GetExplosionPointDataFromServer))),
				MeetingResults = CultivationScheduleComponentSystem.SyncFromCultivateNightMeetingResult((CultivateNightMeetingShowInfo)(((ZoneCultivateNightHealthStageShowInfo)(info)).MeetingInfo))
			};
		}

		private static CultivationNightMeetingResultData SyncFromCultivateNightMeetingResult(CultivateNightMeetingShowInfo info)
		{
			if (info == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => new CultivationNightMeetingResultData
				{
					CharacterResults = ServerDataConverter.ToList((IEnumerable<CultivateNightMeetingCharacterInfo>)(((CultivateNightMeetingShowInfo)(info)).CharacterList), (Func<CultivateNightMeetingCharacterInfo, CultivationNightMeetingCharacterResultData>)(new Func<CultivateNightMeetingCharacterInfo, CultivationNightMeetingCharacterResultData>(GetNightMeetingCharacterDataFromServer)))
				}, 
			};
		}

		internal static bool HasAnyAssistCharacters(IReadOnlyList<ZoneCultivateMercenaryItemInfo> infos)
		{
			switch ((infos != null) ? 1 : 0)
			{
			default:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 1:
			{
				using (IEnumerator<ZoneCultivateMercenaryItemInfo> enumerator = infos.GetEnumerator())
				{
					while (true)
					{
						IL_008b:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0051;
								}
								num = 0;
								continue;
							case 1:
								return (byte)(1) != 0;
							}
							if (((ZoneCultivateMercenaryItemInfo)(enumerator.Current)).MercenaryFlag == 0)
							{
								num = 1;
								continue;
							}
							goto IL_008b;
							continue;
							end_IL_0051:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		private static Comparer<IScheduleDetailData> GetDefaultOriginComparer()
		{
			int num = 0;
			Comparison<IScheduleDetailData> comparison = default;
			while (true)
			{
				Comparison<IScheduleDetailData> comparison2;
				switch (num)
				{
				case 2:
					comparison2 = (<>c.<>9__7_0 = (IScheduleDetailData lhs, IScheduleDetailData rhs) => CultivationScheduleComponentSystem.GetOriginRank((IScheduleDetailData)(lhs)).CompareTo(CultivationScheduleComponentSystem.GetOriginRank((IScheduleDetailData)(rhs))));
					goto IL_004f;
				default:
					comparison2 = <>c.<>9__7_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						num = 2;
						break;
					}
					goto IL_004f;
				case 1:
					{
						return Comparer<IScheduleDetailData>.Create(comparison);
					}
					IL_004f:
					comparison = comparison2;
					num = 1;
					break;
				}
			}
		}

		private static int GetOriginRank(IScheduleDetailData schedule)
		{
			int num = 3;
			CultivationLiveData cultivationLiveData = default;
			CultivationTrainingData cultivationTrainingData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return 0;
				default:
					cultivationLiveData = schedule as CultivationLiveData;
					num = ((cultivationLiveData != null) ? 2 : 5);
					break;
				case 6:
					num = ((cultivationTrainingData.OriginType != (EnumCultivateTrainOriginType)2) ? 7 : 0);
					break;
				case 7:
					return 1;
				case 5:
					cultivationTrainingData = schedule as CultivationTrainingData;
					num = ((cultivationTrainingData != null) ? 6 : 4);
					break;
				case 8:
					return 1;
				case 2:
					num = ((cultivationLiveData.OriginType != (EnumCultivateLiveOriginType)(4)) ? 8 : 1);
					break;
				case 4:
					return 1;
				}
			}
		}

		private static IScheduleDetailData GetLiveDataFromServer(ZoneCultivateLiveInfo info)
		{
			int num = 0;
			CultivationLiveData cultivationLiveData2 = default;
			CultivationLiveData cultivationLiveData3 = default;
			RepeatedField<Cfg.Cultivation.Reward> repeatedField = default;
			Func<Cfg.Cultivation.Reward, CultivationScheduleRewardData> func = default;
			while (true)
			{
				CultivationLiveData cultivationLiveData4;
				CultivationLiveData cultivationLiveData5;
				RepeatedField<Cfg.Cultivation.Reward> repeatedField2;
				Func<Cfg.Cultivation.Reward, CultivationScheduleRewardData> func2;
				switch (num)
				{
				case 1:
					cultivationLiveData4 = cultivationLiveData2;
					cultivationLiveData5 = cultivationLiveData3;
					repeatedField2 = repeatedField;
					func2 = (<>c.<>9__9_0 = (Cfg.Cultivation.Reward x) => CultivationScheduleComponentSystem.GetScheduleRewardDataFromServer((Cfg.Cultivation.Reward)(x), (((byte)(0))) != 0));
					goto IL_0144;
				default:
					cultivationLiveData4 = new CultivationLiveData();
					((CultivationLiveData)(cultivationLiveData4)).ScheduleID = (((ZoneCultivateLiveInfo)(info)).LiveId);
					((CultivationLiveData)(cultivationLiveData4)).ScheduleSubType = ((int)((CCultivationLive)(((ZoneCultivateLiveInfo)(info)).LiveCfg)).Type);
					cultivationLiveData4.Name = ((CCultivationLive)(((ZoneCultivateLiveInfo)(info)).LiveCfg)).Name;
					cultivationLiveData4.RandomType = (cfg.Cultivation.ELiveRandomType)((CCultivationLive)(((ZoneCultivateLiveInfo)(info)).LiveCfg)).RandomType;
					((CultivationLiveData)(cultivationLiveData4)).Pressure = (((CCultivationLive)(((ZoneCultivateLiveInfo)(info)).LiveCfg)).BasicPressure);
					cultivationLiveData4.RemainingDays = ((ZoneCultivateLiveInfo)(info)).RemainSchedule;
					cultivationLiveData4.RequiredSpecialities = CultivationScheduleComponentSystem.GetLiveRequiredSpecialitiesFromServer((CCultivationLive)(((ZoneCultivateLiveInfo)(info)).LiveCfg));
					cultivationLiveData4.OriginType = (EnumCultivateLiveOriginType)((ZoneCultivateLiveInfo)(info)).OriginType;
					cultivationLiveData5 = cultivationLiveData4;
					repeatedField2 = ((CCultivationLive)(((ZoneCultivateLiveInfo)(info)).LiveCfg)).BasicRewardList;
					func2 = <>c.<>9__9_0;
					if (func2 == null)
					{
						func = func2;
						repeatedField = repeatedField2;
						cultivationLiveData3 = cultivationLiveData5;
						cultivationLiveData2 = cultivationLiveData4;
						num = 1;
						break;
					}
					goto IL_0144;
				case 2:
					{
						CultivationLiveData cultivationLiveData = cultivationLiveData2;
						((CultivationLiveData)(cultivationLiveData3)).RewardList = (List<CultivationScheduleRewardData>)(ServerDataConverter.ToSortedList((IEnumerable<Cfg.Cultivation.Reward>)(repeatedField), (Func<Cfg.Cultivation.Reward, CultivationScheduleRewardData>)(func), (Comparer<CultivationScheduleRewardData>)(CultivationScheduleComponentSystem.GetDefaultRewardComparer())));
						((CultivationLiveData)(cultivationLiveData)).PreviewCards = (List<ItemData>)(ServerDataConverter.ToList((IEnumerable<ItemMsg>)(((ZoneCultivateLiveInfo)(info)).PreviewExperienceCard), (Func<ItemMsg, ItemData>)(new Func<ItemMsg, ItemData>(ServerDataConverter.GetItemData))));
						cultivationLiveData.LiveIcon = ((CCultivationLive)(((ZoneCultivateLiveInfo)(info)).LiveCfg)).Icon;
						return cultivationLiveData;
					}
					IL_0144:
					func = func2;
					repeatedField = repeatedField2;
					cultivationLiveData3 = cultivationLiveData5;
					cultivationLiveData2 = cultivationLiveData4;
					num = 2;
					break;
				}
			}
		}

		private static Dictionary<int, int> GetLiveRequiredSpecialitiesFromServer(CCultivationLive liveCfg)
		{
			return new Dictionary<int, int>
			{
				{
					0,
					((CCultivationLive)(liveCfg)).RequiredSingLevel
				},
				{
					ExprUtility.Xor((-2097817526), (-2097817525)),
					((CCultivationLive)(liveCfg)).RequiredDanceLevel
				},
				{
					3,
					((CCultivationLive)(liveCfg)).RequiredTalkLevel
				},
				{
					2,
					((CCultivationLive)(liveCfg)).RequiredGameLevel
				}
			};
		}

		private static CultivationScheduleRewardData GetScheduleRewardDataFromServer(Cfg.Cultivation.Reward info, bool isExtra)
		{
			return new CultivationScheduleRewardData
			{
				Number = ((Cfg.Cultivation.Reward)(info)).Num,
				RewardType = (cfg.Cultivation.ERewardType)((Cfg.Cultivation.Reward)(info)).Type,
				RarityType = (cfg.Cultivation.ERewardRarityType)((Cfg.Cultivation.Reward)(info)).Rarity,
				GainType = (cfg.Cultivation.ERewardGainType)((Cfg.Cultivation.Reward)(info)).GainType,
				SpecialTextID = ((Cfg.Cultivation.Reward)(info)).TextID,
				IsExtra = isExtra,
				IsGlobal = (((Cfg.Cultivation.Reward)(info)).Global == (1))
			};
		}

		private static Comparer<CultivationScheduleRewardData> GetDefaultRewardComparer()
		{
			int num = 0;
			Comparison<CultivationScheduleRewardData> comparison = default;
			while (true)
			{
				Comparison<CultivationScheduleRewardData> comparison2;
				switch (num)
				{
				default:
					comparison2 = <>c.<>9__12_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						num = 2;
						break;
					}
					goto IL_004f;
				case 2:
					comparison2 = (<>c.<>9__12_0 = (CultivationScheduleRewardData lhs, CultivationScheduleRewardData rhs) => lhs.RewardType.CompareTo(rhs.RewardType));
					goto IL_004f;
				case 1:
					{
						return Comparer<CultivationScheduleRewardData>.Create(comparison);
					}
					IL_004f:
					comparison = comparison2;
					num = 1;
					break;
				}
			}
		}

		private static IScheduleDetailData GetTrainingDataFromServer(ZoneCultivateTrainInfo info)
		{
			int num = 0;
			CultivationTrainingData cultivationTrainingData = default;
			CultivationTrainingData cultivationTrainingData2 = default;
			RepeatedField<Cfg.Cultivation.Reward> repeatedField = default;
			Func<Cfg.Cultivation.Reward, CultivationScheduleRewardData> func = default;
			while (true)
			{
				CultivationTrainingData cultivationTrainingData3;
				CultivationTrainingData cultivationTrainingData4;
				RepeatedField<Cfg.Cultivation.Reward> repeatedField2;
				Func<Cfg.Cultivation.Reward, CultivationScheduleRewardData> func2;
				switch (num)
				{
				case 2:
					cultivationTrainingData3 = cultivationTrainingData;
					cultivationTrainingData4 = cultivationTrainingData2;
					repeatedField2 = repeatedField;
					func2 = (<>c.<>9__13_0 = (Cfg.Cultivation.Reward x) => CultivationScheduleComponentSystem.GetScheduleRewardDataFromServer((Cfg.Cultivation.Reward)(x), (((byte)(0))) != 0));
					goto IL_00e2;
				default:
					cultivationTrainingData3 = new CultivationTrainingData();
					((CultivationTrainingData)(cultivationTrainingData3)).ScheduleID = (((ZoneCultivateTrainInfo)(info)).TrainId);
					((CultivationTrainingData)(cultivationTrainingData3)).ScheduleSubType = ((int)((CCultivationTraining)(((ZoneCultivateTrainInfo)(info)).TrainCfg)).Type);
					((CultivationTrainingData)(cultivationTrainingData3)).Pressure = (((CCultivationTraining)(((ZoneCultivateTrainInfo)(info)).TrainCfg)).BasicPressure);
					cultivationTrainingData3.OriginType = (EnumCultivateTrainOriginType)((ZoneCultivateTrainInfo)(info)).OriginType;
					cultivationTrainingData4 = cultivationTrainingData3;
					repeatedField2 = ((CCultivationTraining)(((ZoneCultivateTrainInfo)(info)).TrainCfg)).RewardList;
					func2 = <>c.<>9__13_0;
					if (func2 == null)
					{
						func = func2;
						repeatedField = repeatedField2;
						cultivationTrainingData2 = cultivationTrainingData4;
						cultivationTrainingData = cultivationTrainingData3;
						num = 2;
						break;
					}
					goto IL_00e2;
				case 1:
					{
						CultivationTrainingData result = cultivationTrainingData;
						((CultivationTrainingData)(cultivationTrainingData2)).RewardList = (List<CultivationScheduleRewardData>)(ServerDataConverter.ToSortedList((IEnumerable<Cfg.Cultivation.Reward>)(repeatedField), (Func<Cfg.Cultivation.Reward, CultivationScheduleRewardData>)(func), (Comparer<CultivationScheduleRewardData>)(CultivationScheduleComponentSystem.GetDefaultRewardComparer())));
						return result;
					}
					IL_00e2:
					func = func2;
					repeatedField = repeatedField2;
					cultivationTrainingData2 = cultivationTrainingData4;
					cultivationTrainingData = cultivationTrainingData3;
					num = 1;
					break;
				}
			}
		}

		private static IScheduleDetailData GetRestDataFromServer(ZoneCultivateRestInfo info)
		{
			CultivationRestData cultivationRestData = new CultivationRestData();
			((CultivationRestData)(cultivationRestData)).ScheduleID = (((ZoneCultivateRestInfo)(info)).RestId);
			((CultivationRestData)(cultivationRestData)).Pressure = (((ZoneCultivateRestInfo)(info)).Pressure);
			((CultivationRestData)(cultivationRestData)).RewardList = (List<CultivationScheduleRewardData>)(new List<CultivationScheduleRewardData>());
			return cultivationRestData;
		}

		private static IScheduleDetailData GetDateDataFromServer(ZoneCultivateDateArrangeInfo info)
		{
			CultivationDateData cultivationDateData = new CultivationDateData();
			((CultivationDateData)(cultivationDateData)).ScheduleID = (((ZoneCultivateDateArrangeInfo)(info)).DateId);
			((CultivationDateData)(cultivationDateData)).Pressure = (((ZoneCultivateDateArrangeInfo)(info)).DatePressure);
			((CultivationDateData)(cultivationDateData)).RewardList = (List<CultivationScheduleRewardData>)(new List<CultivationScheduleRewardData>());
			return cultivationDateData;
		}

		private static CultivationScheduleWatchTeamResultData GetScheduleWatchTeamDataFromServer(ZoneCultivateTeamChangeResultInfo info)
		{
			return new CultivationScheduleWatchTeamResultData
			{
				OriginFans = ((ZoneCultivateTeamChangeResultInfo)(info)).OriginFans,
				OriginPoints = ((ZoneCultivateTeamChangeResultInfo)(info)).OriginPoints,
				Fans = ((ZoneCultivateTeamChangeResultInfo)(info)).Fans,
				Points = ((ZoneCultivateTeamChangeResultInfo)(info)).Points,
				NewCards = ServerDataConverter.ToList((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(((ZoneCultivateTeamChangeResultInfo)(info)).ChessCardList), (Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>)(new Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>(ServerDataConverter.GetReflectionCardData))),
				ExtraFans = ((ZoneCultivateTeamChangeResultInfo)(info)).FansExtra,
				ExtraPoints = ((ZoneCultivateTeamChangeResultInfo)(info)).PointsExtra,
				NewExtraCards = ServerDataConverter.ToList((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(((ZoneCultivateTeamChangeResultInfo)(info)).ExtraChessCardList), (Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>)(new Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>(ServerDataConverter.GetReflectionCardData))),
				NewTrainingCards = ServerDataConverter.ToList((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(((ZoneCultivateTeamChangeResultInfo)(info)).EffectTrainChessCardList), (Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>)(new Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>(ServerDataConverter.GetReflectionCardData)))
			};
		}

		private static CultivationScheduleWatchCharacterResultData GetScheduleWatchCharacterDataFromServer(ZoneCultivateCharacterResultInfo info)
		{
			return new CultivationScheduleWatchCharacterResultData
			{
				CharacterIP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateCharacterResultInfo)(info)).IpId,
				OriginPressure = ((ZoneCultivateCharacterResultInfo)(info)).OriginPressure,
				OriginAttributes = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateCharacterResultInfo)(info)).OriginAttrList)),
				StepResults = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCharacterChangeInfo>)(((ZoneCultivateCharacterResultInfo)(info)).StepChangeInfoList), (Func<ZoneCultivateCharacterChangeInfo, CultivationScheduleWatchCharacterStepResultData>)(new Func<ZoneCultivateCharacterChangeInfo, CultivationScheduleWatchCharacterStepResultData>(GetScheduleWatchCharacterStepDataFromServer)))
			};
		}

		private static CultivationScheduleWatchCharacterStepResultData GetScheduleWatchCharacterStepDataFromServer(ZoneCultivateCharacterChangeInfo info)
		{
			return new CultivationScheduleWatchCharacterStepResultData
			{
				ScheduleType = (cfg.Cultivation.ECharacterScheduleType)((ZoneCultivateCharacterChangeInfo)(info)).ChangedType,
				ScheduleID = ((ZoneCultivateCharacterChangeInfo)(info)).SettleId,
				GreatSuccess = ((uint)((ZoneCultivateCharacterChangeInfo)(info)).IsSuccess > (uint)ExprUtility.Multiply((-1691519837), (0))),
				Pressure = ((ZoneCultivateCharacterChangeInfo)(info)).Pressure,
				Attributes = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateCharacterChangeInfo)(info)).AttrList)),
				ExtraAttributes = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateCharacterChangeInfo)(info)).AttrExtraList))
			};
		}

		private static CultivationDaySettlementStepResultData GetDaySettlementStepDataFromServer(ZoneCultivateDaySettleStageShowStepInfo info)
		{
			int num = 2;
			Func<ZoneCultivateDaySettleStageCharacterInfo, int> func2 = default;
			Func<ZoneCultivateDaySettleStageCharacterInfo, CultivationDaySettlementCharacterResultData> func = default;
			RepeatedField<ZoneCultivateDaySettleStageCharacterInfo> repeatedField = default;
			CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData3 = default;
			CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData2 = default;
			while (true)
			{
				CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData4;
				CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData5;
				RepeatedField<ZoneCultivateDaySettleStageCharacterInfo> repeatedField2;
				Func<ZoneCultivateDaySettleStageCharacterInfo, CultivationDaySettlementCharacterResultData> func3;
				Func<ZoneCultivateDaySettleStageCharacterInfo, int> func4;
				switch (num)
				{
				default:
					cultivationDaySettlementStepResultData4 = new CultivationDaySettlementStepResultData
					{
						Fans = ((ZoneCultivateDaySettleStageShowStepInfo)(info)).Fans,
						Points = ((ZoneCultivateDaySettleStageShowStepInfo)(info)).Points
					};
					cultivationDaySettlementStepResultData5 = cultivationDaySettlementStepResultData4;
					repeatedField2 = ((ZoneCultivateDaySettleStageShowStepInfo)(info)).CharacterList;
					func3 = GetDaySettlementCharacterDataFromServer;
					func4 = <>c.<>9__19_0;
					if (func4 == null)
					{
						func2 = func4;
						func = func3;
						repeatedField = repeatedField2;
						cultivationDaySettlementStepResultData3 = cultivationDaySettlementStepResultData5;
						cultivationDaySettlementStepResultData2 = cultivationDaySettlementStepResultData4;
						num = 1;
						break;
					}
					goto IL_009d;
				case 1:
					cultivationDaySettlementStepResultData4 = cultivationDaySettlementStepResultData2;
					cultivationDaySettlementStepResultData5 = cultivationDaySettlementStepResultData3;
					repeatedField2 = repeatedField;
					func3 = func;
					func4 = (<>c.<>9__19_0 = (ZoneCultivateDaySettleStageCharacterInfo x) => ((ZoneCultivateDaySettleStageCharacterInfo)(x)).IpId);
					goto IL_009d;
				case 0:
					{
						CultivationDaySettlementStepResultData cultivationDaySettlementStepResultData = cultivationDaySettlementStepResultData2;
						cultivationDaySettlementStepResultData3.CharacterResults = ServerDataConverter.ToMap((IEnumerable<ZoneCultivateDaySettleStageCharacterInfo>)(repeatedField), (Func<ZoneCultivateDaySettleStageCharacterInfo, CultivationDaySettlementCharacterResultData>)(func), (Func<ZoneCultivateDaySettleStageCharacterInfo, int>)(func2));
						cultivationDaySettlementStepResultData.NewCards = ServerDataConverter.ToList((IEnumerable<PlayerCultivateChessCardSimpleInfoMsg>)(((ZoneCultivateDaySettleStageShowStepInfo)(info)).RewardCardList), (Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>)(new Func<PlayerCultivateChessCardSimpleInfoMsg, ReflectionBriefCardData>(ServerDataConverter.GetReflectionCardData)));
						return cultivationDaySettlementStepResultData;
					}
					IL_009d:
					func2 = func4;
					func = func3;
					repeatedField = repeatedField2;
					cultivationDaySettlementStepResultData3 = cultivationDaySettlementStepResultData5;
					cultivationDaySettlementStepResultData2 = cultivationDaySettlementStepResultData4;
					num = 0;
					break;
				}
			}
		}

		private static CultivationDaySettlementCharacterResultData GetDaySettlementCharacterDataFromServer(ZoneCultivateDaySettleStageCharacterInfo info)
		{
			return new CultivationDaySettlementCharacterResultData
			{
				Pressure = ((ZoneCultivateDaySettleStageCharacterInfo)(info)).Pressure,
				LiveGreatSuccess = ((uint)((ZoneCultivateDaySettleStageCharacterInfo)(info)).LiveExtraReward > (uint)(0)),
				TrainingGreatSuccess = ((uint)((ZoneCultivateDaySettleStageCharacterInfo)(info)).TrainExtraReward > (uint)ExprUtility.Multiply((-1691519837), (0))),
				Attributes = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateDaySettleStageCharacterInfo)(info)).AttrList)),
				Specialities = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateDaySettleStageCharacterInfo)(info)).SpecialList)),
				Statuses = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCharacterStatusInfo>)(((ZoneCultivateDaySettleStageCharacterInfo)(info)).StatusList), (Func<ZoneCultivateCharacterStatusInfo, CultivationCharacterStatusData>)(new Func<ZoneCultivateCharacterStatusInfo, CultivationCharacterStatusData>(CultivationScriptComponentSystem.GetStatusDataFromServer)))
			};
		}

		private static CultivationNightHealingCharacterResultData GetNightHealingCharacterDataFromServer(ZoneCultivateNightHealthStageShowCharacterInfo info)
		{
			if (info != null)
			{
				return 0 switch
				{
					_ => new CultivationNightHealingCharacterResultData
					{
						CharacterIP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateNightHealthStageShowCharacterInfo)(info)).HealthIpId,
						Pressure = ((ZoneCultivateNightHealthStageShowCharacterInfo)(info)).Pressure
					}, 
				};
			}
			return null;
		}

		private static ExplosionPointData GetExplosionPointDataFromServer(ZoneCultivateExplosionPointDetailInfo info)
		{
			return new ExplosionPointData
			{
				Round = ((ZoneCultivateExplosionPointDetailInfo)(info)).Round,
				ExplosionPointID = ((ZoneCultivateExplosionPointDetailInfo)(info)).ExplosionPointId,
				Unlocked = ((ZoneCultivateExplosionPointDetailInfo)(info)).Unlocked,
				ScheduleID = ((ZoneCultivateExplosionPointDetailInfo)(info)).ScheduleId,
				ScheduleStage = ((ZoneCultivateExplosionPointDetailInfo)(info)).ScheduleStage
			};
		}

		private static CultivationNightMeetingCharacterResultData GetNightMeetingCharacterDataFromServer(CultivateNightMeetingCharacterInfo info)
		{
			return new CultivationNightMeetingCharacterResultData
			{
				CharacterIP = (cfg.ip_character.IPCharacterEnum)((CultivateNightMeetingCharacterInfo)(info)).IpId,
				BeforePressure = ((CultivateNightMeetingCharacterInfo)(info)).BeforePressure,
				AfterPressure = ((CultivateNightMeetingCharacterInfo)(info)).AfterPressure
			};
		}

		private static CultivationNightBattleData GetNightBattleDataFromServer(this CultivationScheduleComponent self, ZoneCultivateNightBattleInfo info)
		{
			if (info != null)
			{
				return 0 switch
				{
					_ => new CultivationNightBattleData
					{
						NightBattleOptions = ServerDataConverter.ToList((IEnumerable<ZoneCultivateNightBattleOneInfo>)(((ZoneCultivateNightBattleInfo)(info)).NightBattleList), (Func<ZoneCultivateNightBattleOneInfo, CultivationNightBattleOptionData>)(new Func<ZoneCultivateNightBattleOneInfo, CultivationNightBattleOptionData>(self.GetNightBattleOptionDataFromServer)))
					}, 
				};
			}
			return null;
		}

		private static CultivationNightBattleOptionData GetNightBattleOptionDataFromServer(this CultivationScheduleComponent self, ZoneCultivateNightBattleOneInfo info)
		{
			int num = 6;
			CellBoxTeamInfo cellBoxTeamInfo5 = default;
			TeamSaveData teamSaveData2 = default;
			object obj3 = default;
			CellBoxTeamInfo cellBoxTeamInfo6 = default;
			CellBoxTeamInfo cellBoxTeamInfo3 = default;
			CellBoxTeamInfo cellBoxTeamInfo2 = default;
			BattleBuildConf battleBuildConf2 = default;
			TeamPresetComponent teamPresetComponent2 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				CellBoxTeamInfo cellBoxTeamInfo7;
				object obj4;
				switch (num)
				{
				case 4:
				{
					CellBoxTeamInfo cellBoxTeamInfo4 = cellBoxTeamInfo5;
					teamSaveData2 = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(obj3), (((byte)(0))) != 0, (ESaveDataSource)(2));
					if (cellBoxTeamInfo4 == null)
					{
						cellBoxTeamInfo6 = cellBoxTeamInfo4;
						num = 3;
					}
					else
					{
						cellBoxTeamInfo6 = cellBoxTeamInfo4;
						num = 5;
					}
					break;
				}
				case 5:
					obj2 = ((CellBoxTeamInfo)(cellBoxTeamInfo6)).TeamExtraBuildData;
					goto IL_010d;
				case 2:
					cellBoxTeamInfo7 = cellBoxTeamInfo3;
					obj4 = ((CellBoxTeamInfo)(cellBoxTeamInfo2)).Info;
					goto IL_00e1;
				case 0:
					cellBoxTeamInfo7 = cellBoxTeamInfo3;
					obj4 = null;
					goto IL_00e1;
				case 3:
					obj2 = null;
					goto IL_010d;
				default:
				{
					CellBoxTeamInfo cellBoxTeamInfo = ((ZoneCultivateNightBattleOneInfo)(info)).CellBoxTeamInfo;
					battleBuildConf2 = new BattleBuildConf();
					teamPresetComponent2 = ((Entity)(((Entity)(self)).ClientScene())).GetComponent<TeamPresetComponent>();
					if (cellBoxTeamInfo == null)
					{
						cellBoxTeamInfo2 = cellBoxTeamInfo;
						cellBoxTeamInfo3 = cellBoxTeamInfo;
						num = 0;
					}
					else
					{
						cellBoxTeamInfo2 = cellBoxTeamInfo;
						cellBoxTeamInfo3 = cellBoxTeamInfo;
						num = 2;
					}
					break;
				}
				case 1:
					{
						VGame.Battle.Model.TeamExtraBuildData teamExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(obj));
						TeamPresetComponent teamPresetComponent = teamPresetComponent2;
						BattleBuildConf battleBuildConf = battleBuildConf2;
						TeamSaveData teamSaveData = teamSaveData2;
						TraceRt.ViewEnter((254907784));
						BattleAPI.Build((TeamPresetComponent)(teamPresetComponent), (BattleBuildConf)(battleBuildConf), (TeamSaveData)(teamSaveData), (BoardData)(null), (VGame.Battle.Model.TeamExtraBuildData)(teamExtraBuildData));
						TraceRt.ViewExit();
						return new CultivationNightBattleOptionData
						{
							NightBattleInstanceID = ((ZoneCultivateNightBattleOneInfo)(info)).NightBattleInstanceId,
							State = (EnumZoneCultivateNightBattleState)((ZoneCultivateNightBattleOneInfo)(info)).NightBattleState,
							DungeonID = ((ZoneCultivateNightBattleOneInfo)(info)).DungeonId,
							LevelID = ((ZoneCultivateNightBattleOneInfo)(info)).DungeonLevelId,
							SaveData = teamSaveData2,
							ExtraBuildData = teamExtraBuildData,
							AssistCfg = ((ZoneCultivateNightBattleOneInfo)(info)).AssistEffectCfg,
							BuildConf = battleBuildConf2
						};
					}
					IL_010d:
					obj = obj2;
					num = 1;
					break;
					IL_00e1:
					obj3 = obj4;
					cellBoxTeamInfo5 = cellBoxTeamInfo7;
					num = 4;
					break;
				}
			}
		}

		public static void ClearInteractData(this CultivationScheduleComponent self)
		{
			self.InteractData = null;
		}

		private static CultivationInteractData GetInteractData(this CultivationScheduleComponent self)
		{
			CultivationScheduleComponent cultivationScheduleComponent = default;
						goto __obf_state_62_default;
			__obf_state_62_default:
				cultivationScheduleComponent = self;
				if (cultivationScheduleComponent.InteractData == null)
				{
					goto __obf_state_62_0;
				}
				goto IL_002e;
			__obf_state_62_0:
				cultivationScheduleComponent.InteractData = new CultivationInteractData
				{
					LastCharacterPosition = -1,
					EditingCharacterPosition = -1,
					CharacterInteractStates = new Dictionary<int, int>()
				};
				goto IL_002e;
			__obf_state_62_2:
				{
					return self.InteractData;
				}
			IL_002e:
				goto __obf_state_62_2;


		}

		public static int GetDefaultEditingCharacterPosition(this CultivationScheduleComponent self)
		{
			int num = 0;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			Func<CultivationCharacterData, bool> func2 = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent;
				Func<CultivationCharacterData, bool> func;
				switch (num)
				{
				case 1:
					return 0;
				case 4:
				{
					CultivationCharacterData cultivationCharacterData2 = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetCharacterByCondition((Func<CultivationCharacterData, bool>)(func2));
					if (cultivationCharacterData2 == null)
					{
						cultivationCharacterData = cultivationCharacterData2;
						num = 1;
					}
					else
					{
						cultivationCharacterData = cultivationCharacterData2;
						num = 2;
					}
					break;
				}
				case 3:
					cultivationScriptComponent = cultivationScriptComponent2;
					func = (<>c.<>9__28_0 = (CultivationCharacterData x) =>
					{
												goto __obf_state_63_default;
						__obf_state_63_default:
							if (((CultivationCharacterData)(x)).IsDayAvailable())
							{
								goto __obf_state_63_0;
							}
							goto IL_001e;
						__obf_state_63_0:
							if (((CultivationCharacterData)(x)).CanSelectSchedule())
							{
								goto __obf_state_63_2;
							}
							goto IL_001e;
						__obf_state_63_2:
							return (x.IsScheduleConfirmed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
						__obf_state_63_3:
							{
								return (byte)(0) != 0;
							}
						IL_001e:
							goto __obf_state_63_3;


					});
					goto IL_0083;
				default:
					cultivationScriptComponent = ((CultivationScheduleComponent)(self)).ScriptComp();
					func = <>c.<>9__28_0;
					if (func == null)
					{
						func2 = func;
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 3;
						break;
					}
					goto IL_0083;
				case 2:
					{
						return cultivationCharacterData.Position;
					}
					IL_0083:
					func2 = func;
					cultivationScriptComponent2 = cultivationScriptComponent;
					num = 4;
					break;
				}
			}
		}

		public static int GetLastCharacterPosition(this CultivationScheduleComponent self)
		{
			int num = 0;
			CultivationInteractData cultivationInteractData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return -1;
				case 2:
					return cultivationInteractData.LastCharacterPosition;
				}
				CultivationInteractData cultivationInteractData2 = CultivationScheduleComponentSystem.GetInteractData((CultivationScheduleComponent)(self));
				if (cultivationInteractData2 == null)
				{
					cultivationInteractData = cultivationInteractData2;
					num = 1;
				}
				else
				{
					cultivationInteractData = cultivationInteractData2;
					num = 2;
				}
			}
		}

		public static int GetEditingCharacterPosition(this CultivationScheduleComponent self)
		{
			int num = 0;
			CultivationInteractData cultivationInteractData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return -1;
				case 2:
					return cultivationInteractData.EditingCharacterPosition;
				}
				CultivationInteractData cultivationInteractData2 = CultivationScheduleComponentSystem.GetInteractData((CultivationScheduleComponent)(self));
				if (cultivationInteractData2 == null)
				{
					cultivationInteractData = cultivationInteractData2;
					num = 1;
				}
				else
				{
					cultivationInteractData = cultivationInteractData2;
					num = 2;
				}
			}
		}

		public unsafe static void SetEditingCharacterPosition(this CultivationScheduleComponent self, int characterPosition, bool updateUI = true, bool validateInteractState = false, int ScheduleType = 1)
		{
			int num = 3;
			<>c__DisplayClass31_0 obj = default;
			Evt_CultivationInteract evt_CultivationInteract4 = default;
			Evt_CultivationInteract evt_CultivationInteract2 = default;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			EventDispatcherComponent eventDispatcherComponent5 = default;
			Evt_CultivationInteract evt_CultivationInteract7 = default;
			Evt_CultivationInteract evt_CultivationInteract8 = default;
			int switchCameraOnly = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				EventDispatcherComponent eventDispatcherComponent;
				Evt_CultivationInteract evt_CultivationInteract;
				Evt_CultivationInteract evt_CultivationInteract3;
				int num2;
				switch (num)
				{
				case 6:
					if (obj.data.EditingCharacterPosition == obj.characterPosition)
					{
						return;
					}
					num = 5;
					break;
				case 2:
				{
					{
						static void DoSet(ref CultivationScheduleComponentSystem.<>c__DisplayClass31_0 reference)
								{
									CultivationCharacterData cultivationCharacterData = default;
												goto __obf_state_230_default;
									__obf_state_230_2:
										((EventDispatcherComponent)(((Entity)(((Entity)(reference.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_NewbieGuideWaitEventNotify
										{
											Key = "CultivationRoleModelByOverPressure"
										}));
										return;
									__obf_state_230_default:
										reference.data.LastCharacterPosition = reference.data.EditingCharacterPosition;
										reference.data.EditingCharacterPosition = reference.characterPosition;
										if (!reference.updateUI)
										{
											return;
										}
										goto __obf_state_230_0;
									__obf_state_230_0:
										((EventDispatcherComponent)(((Entity)(((Entity)(reference.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationEditingCharacterChanged
										{
											CharacterPosition = reference.characterPosition,
											ScheduleType = reference.ScheduleType
										}));
										((EventDispatcherComponent)(((Entity)(((Entity)(reference.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
										cultivationCharacterData = ((CultivationScriptComponent)(((CultivationScheduleComponent)(reference.self)).ScriptComp())).GetCharacterByPosition((reference.characterPosition));
										if (cultivationCharacterData == null)
										{
											return;
										}
										goto __obf_state_230_3;
									__obf_state_230_3:
										if (!((CultivationCharacterData)(cultivationCharacterData)).HasOverPressureStatus())
										{
											return;
										}
										goto __obf_state_230_2;


								}
						DoSet(ref obj);
					}
					EventDispatcherComponent eventDispatcherComponent3 = ((Entity)(((Entity)(obj.self)).ClientScene())).GetComponent<EventDispatcherComponent>();
					Evt_CultivationInteract evt_CultivationInteract5 = new Evt_CultivationInteract
					{
						CharacterPosition = obj.characterPosition
					};
					if (validateInteractState)
					{
						evt_CultivationInteract4 = evt_CultivationInteract5;
						evt_CultivationInteract2 = evt_CultivationInteract5;
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 1;
					}
					else
					{
						evt_CultivationInteract4 = evt_CultivationInteract5;
						evt_CultivationInteract2 = evt_CultivationInteract5;
						eventDispatcherComponent2 = eventDispatcherComponent3;
						num = 4;
					}
					break;
				}
				default:
					obj.characterPosition = characterPosition;
					obj.updateUI = updateUI;
					obj.self = self;
					obj.ScheduleType = ScheduleType;
					obj.data = CultivationScheduleComponentSystem.GetInteractData((CultivationScheduleComponent)(obj.self));
					if (obj.data != null)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					eventDispatcherComponent = eventDispatcherComponent2;
					evt_CultivationInteract = evt_CultivationInteract2;
					evt_CultivationInteract3 = evt_CultivationInteract4;
					num2 = 0;
					goto IL_021f;
				case 8:
				{
					EventDispatcherComponent eventDispatcherComponent4 = eventDispatcherComponent5;
					Evt_CultivationInteract evt_CultivationInteract6 = evt_CultivationInteract7;
					evt_CultivationInteract8.SwitchCameraOnly = (byte)switchCameraOnly != 0;
					((EventDispatcherComponent)(eventDispatcherComponent4)).FireEvent((Evt_CultivationInteract)(evt_CultivationInteract6));
					return;
				}
				case 0:
				{
					CultivationScriptComponent cultivationScriptComponent = ((CultivationScheduleComponent)(obj.self)).ScriptComp();
					cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByPosition((obj.characterPosition));
					if (((CultivationScriptComponent)(cultivationScriptComponent)).IsCharacterInteractable((CultivationCharacterData)(cultivationCharacterData)))
					{
						num = 2;
						break;
					}
					return;
				}
				case 1:
					eventDispatcherComponent = eventDispatcherComponent2;
					evt_CultivationInteract = evt_CultivationInteract2;
					evt_CultivationInteract3 = evt_CultivationInteract4;
					num2 = (((CultivationScheduleComponent)(obj.self)).IsCharacterInSpecialIdleState((cultivationCharacterData.StoryCharacterID)) ? 1 : 0);
					goto IL_021f;
				case 5:
					num = ((obj.characterPosition == -1) ? 7 : 0);
					break;
				case 7:
					{
						{
							static void DoSet(ref CultivationScheduleComponentSystem.<>c__DisplayClass31_0 reference)
									{
										CultivationCharacterData cultivationCharacterData = default;
													goto __obf_state_230_default;
										__obf_state_230_2:
											((EventDispatcherComponent)(((Entity)(((Entity)(reference.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_NewbieGuideWaitEventNotify
											{
												Key = "CultivationRoleModelByOverPressure"
											}));
											return;
										__obf_state_230_default:
											reference.data.LastCharacterPosition = reference.data.EditingCharacterPosition;
											reference.data.EditingCharacterPosition = reference.characterPosition;
											if (!reference.updateUI)
											{
												return;
											}
											goto __obf_state_230_0;
										__obf_state_230_0:
											((EventDispatcherComponent)(((Entity)(((Entity)(reference.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationEditingCharacterChanged
											{
												CharacterPosition = reference.characterPosition,
												ScheduleType = reference.ScheduleType
											}));
											((EventDispatcherComponent)(((Entity)(((Entity)(reference.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((default));
											cultivationCharacterData = ((CultivationScriptComponent)(((CultivationScheduleComponent)(reference.self)).ScriptComp())).GetCharacterByPosition((reference.characterPosition));
											if (cultivationCharacterData == null)
											{
												return;
											}
											goto __obf_state_230_3;
										__obf_state_230_3:
											if (!((CultivationCharacterData)(cultivationCharacterData)).HasOverPressureStatus())
											{
												return;
											}
											goto __obf_state_230_2;


									}
							DoSet(ref obj);
						}
						((EventDispatcherComponent)(((Entity)(((Entity)(obj.self)).ClientScene())).GetComponent<EventDispatcherComponent>())).FireEvent((Evt_CultivationInteract)(new Evt_CultivationInteract
						{
							CharacterPosition = -1,
							SwitchCameraOnly = ((byte)(0) != 0)
						}));
						return;
					}
					IL_021f:
					switchCameraOnly = num2;
					evt_CultivationInteract8 = evt_CultivationInteract3;
					evt_CultivationInteract7 = evt_CultivationInteract;
					eventDispatcherComponent5 = eventDispatcherComponent;
					num = 8;
					break;
				}
			}
		}

		internal static void ValidateEditingCharacter(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum cacheEditingIP, int cacheEditingPosition)
		{
			int num = 3;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (cultivationCharacterData.Position != cacheEditingPosition)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
					((CultivationScheduleComponent)(self)).SetEditingCharacterPosition((cultivationCharacterData.Position), (((byte)(1))) != 0, (((byte)(0))) != 0, (1));
					return;
				case 1:
					((CultivationScheduleComponent)(self)).SetEditingCharacterPosition((-1), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (ExprUtility.Xor((-2097817526), (-2097817525))));
					return;
				case 4:
				{
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)cacheEditingIP));
					num = ((!((CultivationScriptComponent)(cultivationScriptComponent)).IsCharacterInteractable((CultivationCharacterData)(cultivationCharacterData))) ? 1 : 2);
					continue;
				}
				}
				cultivationComponent = ((CultivationScheduleComponent)(self)).CultivationComp();
				if (CultivationUtil.IsStandbyStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage())) && cacheEditingIP != cfg.ip_character.IPCharacterEnum.None)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		public static bool IsEditingCharacter(this CultivationScheduleComponent self)
		{
			return ((((CultivationScheduleComponent)(self)).GetEditingCharacterPosition() == -1) ? 1 : 0) == 0;
		}

		public static void SetSelectingWatchingCharacter(this CultivationScheduleComponent self, bool selecting)
		{
			int num = 1;
			CultivationInteractData cultivationInteractData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationInteractData = CultivationScheduleComponentSystem.GetInteractData((CultivationScheduleComponent)(self));
					if (cultivationInteractData == null)
					{
						return;
					}
					break;
				case 0:
					cultivationInteractData.IsSelectingWatchingCharacter = selecting;
					return;
				}
				num = 0;
			}
		}

		public static bool IsSelectingWatchingCharacter(this CultivationScheduleComponent self)
		{
			int num = 1;
			CultivationInteractData cultivationInteractData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return cultivationInteractData.IsSelectingWatchingCharacter;
				case 2:
					return (byte)(0) != 0;
				}
				cultivationInteractData = CultivationScheduleComponentSystem.GetInteractData((CultivationScheduleComponent)(self));
				num = ((cultivationInteractData == null) ? 2 : 0);
			}
		}

		public static void SetCharacterInteractState(this CultivationScheduleComponent self, Evt_UI_CultivationCharacterInteractStateChanged evt)
		{
			int num = 10;
			Dictionary<int, int> dictionary = default;
			int num2 = default;
			Dictionary<int, int> dictionary4 = default;
			int num4 = default;
			Dictionary<int, int> dictionary2 = default;
			int key = default;
			int value = default;
			CultivationInteractData cultivationInteractData = default;
			Dictionary<int, int> dictionary5 = default;
			int key2 = default;
			int value2 = default;
			while (true)
			{
				Dictionary<int, int> dictionary6;
				int num6;
				int num7;
				Dictionary<int, int> dictionary3;
				int num3;
				int num5;
				switch (num)
				{
				case 5:
					dictionary6 = dictionary;
					num6 = num2;
					num7 = 1;
					goto IL_01ae;
				case 8:
					dictionary3 = dictionary4;
					num3 = num4;
					num5 = 2;
					goto IL_01dd;
				case 0:
					dictionary2[key] = value;
					return;
				case 1:
					cultivationInteractData.CharacterInteractStates[evt.StoryCharacterID] = 5;
					return;
				case 6:
					if (!evt.PlayedInitial)
					{
						num = 2;
						break;
					}
					return;
				case 9:
				{
					Dictionary<int, int> characterInteractStates2 = cultivationInteractData.CharacterInteractStates;
					int storyCharacterID2 = evt.StoryCharacterID;
					if (!evt.IsSpecial)
					{
						num4 = storyCharacterID2;
						dictionary4 = characterInteractStates2;
						num = 8;
					}
					else
					{
						num4 = storyCharacterID2;
						dictionary4 = characterInteractStates2;
						num = 12;
					}
					break;
				}
				case 7:
					dictionary6 = dictionary;
					num6 = num2;
					num7 = 3;
					goto IL_01ae;
				case 4:
					dictionary5[key2] = value2;
					return;
				default:
					cultivationInteractData = CultivationScheduleComponentSystem.GetInteractData((CultivationScheduleComponent)(self));
					if (cultivationInteractData != null)
					{
						num = 3;
						break;
					}
					return;
				case 12:
					dictionary3 = dictionary4;
					num3 = num4;
					num5 = 4;
					goto IL_01dd;
				case 11:
				{
					Dictionary<int, int> characterInteractStates = cultivationInteractData.CharacterInteractStates;
					int storyCharacterID = evt.StoryCharacterID;
					if (!evt.IsSpecial)
					{
						num2 = storyCharacterID;
						dictionary = characterInteractStates;
						num = 5;
					}
					else
					{
						num2 = storyCharacterID;
						dictionary = characterInteractStates;
						num = 7;
					}
					break;
				}
				case 3:
				{
					int animeState = evt.AnimeState;
					switch (animeState - -1)
					{
					case 0:
						num = 6;
						break;
					case 2:
						num = 9;
						break;
					default:
						return;
					case 3:
						num = 1;
						break;
					case 1:
						num = 11;
						break;
					}
					break;
				}
				case 2:
					{
						cultivationInteractData.CharacterInteractStates[evt.StoryCharacterID] = 0;
						return;
					}
					IL_01dd:
					value2 = num5;
					key2 = num3;
					dictionary5 = dictionary3;
					num = 4;
					break;
					IL_01ae:
					value = num7;
					key = num6;
					dictionary2 = dictionary6;
					num = 0;
					break;
				}
			}
		}

		public static int GetCharacterInteractState(this CultivationScheduleComponent self, int storyCharacterID)
		{
			int num = 1;
			CultivationInteractData cultivationInteractData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 1;
				case 2:
					return cultivationInteractData.CharacterInteractStates.GetValueOrDefault(storyCharacterID, 1);
				}
				cultivationInteractData = CultivationScheduleComponentSystem.GetInteractData((CultivationScheduleComponent)(self));
				num = ((cultivationInteractData == null) ? 0 : 2);
			}
		}

		public static bool IsCharacterInDefaultIdleState(this CultivationScheduleComponent self, int storyCharacterID)
		{
			return ((((CultivationScheduleComponent)(self)).GetCharacterInteractState((storyCharacterID)) < (1)) ? 1 : 0) == 0;
		}

		public static bool IsCharacterInSpecialIdleState(this CultivationScheduleComponent self, int storyCharacterID)
		{
			return ((((CultivationScheduleComponent)(self)).GetCharacterInteractState((storyCharacterID)) < 3) ? 1 : 0) == 0;
		}

		public unsafe static void BuildNightArrangeData(this CultivationScheduleComponent self)
		{
			switch (0)
			{
			default:
			{
				((CultivationScheduleComponent)(self)).ClearNightArrangeData();
				self.NightSchedules = new List<INightScheduleDetailData>();
				CultivationComponent cultivationComponent = ((CultivationScheduleComponent)(self)).CultivationComp();
				CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
				int num;
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetVisibleCharacters().GetEnumerator())
				{
					while (true)
					{
						IL_0104:
						num = 0;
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
								goto end_IL_0065;
							}
							CultivationCharacterData current = enumerator.Current;
							NightScheduleEmotionData item = new NightScheduleEmotionData
							{
								Name = current.Name,
								StoryCharacterID = current.StoryCharacterID,
								BeforePressure = current.Pressure,
								ChangePressure = ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).BasicNightChatPressureDecrease,
								MaxPressure = current.PressureMax,
								CharacterIP = current.IP
							};
							self.NightSchedules.Add(item);
							goto IL_0104;
							continue;
							end_IL_0065:
							break;
						}
						break;
					}
				}
				num = 1;
				NightScheduleBattleData nightScheduleBattleData13 = default;
				NightScheduleBattleData nightScheduleBattleData12 = default;
				int showTextID = default;
				CultivationNightBattleOptionData current2 = default;
				NightBattle nightBattle2 = default;
				NightScheduleBattleData nightScheduleBattleData16 = default;
				NightScheduleBattleData nightScheduleBattleData17 = default;
				NightScheduleBattleData nightScheduleBattleData9 = default;
				NightScheduleBattleData nightScheduleBattleData11 = default;
				NightBattle nightBattle = default;
				NightScheduleBattleData nightScheduleBattleData2 = default;
				NightScheduleBattleData nightScheduleBattleData4 = default;
				BattleBuildConf battleBuildConf = default;
				NightScheduleBattleData nightScheduleBattleData6 = default;
				NightScheduleBattleData nightScheduleBattleData7 = default;
				int showTitleID = default;
				int star = default;
				NightScheduleBattleData nightScheduleBattleData20 = default;
				NightScheduleBattleData nightScheduleBattleData21 = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (((CultivationScheduleComponent)(self)).HasVisibleNightBattleOption())
						{
							goto IL_0142;
						}
						break;
					case 0:
					{
						using (IEnumerator<CultivationNightBattleOptionData> enumerator2 = ((CultivationScheduleComponent)(self)).GetAllNightBattleOptions().GetEnumerator())
						{
							while (true)
							{
								IL_01cd:
								num = 9;
								while (true)
								{
									NightScheduleBattleData nightScheduleBattleData8;
									NightScheduleBattleData nightScheduleBattleData10;
									int num3;
									NightScheduleBattleData nightScheduleBattleData18;
									NightScheduleBattleData nightScheduleBattleData19;
									int num4;
									NightScheduleBattleData nightScheduleBattleData;
									NightScheduleBattleData nightScheduleBattleData3;
									int num2;
									switch (num)
									{
									case 9:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_0184;
										}
										num = 4;
										continue;
									case 8:
									{
										NightScheduleBattleData nightScheduleBattleData15 = nightScheduleBattleData13;
										nightScheduleBattleData12.ShowTextID = showTextID;
										NightBattle assistCfg2 = current2.AssistCfg;
										if (assistCfg2 == null)
										{
											nightBattle2 = assistCfg2;
											nightScheduleBattleData16 = nightScheduleBattleData15;
											nightScheduleBattleData17 = nightScheduleBattleData15;
											num = 3;
										}
										else
										{
											nightBattle2 = assistCfg2;
											nightScheduleBattleData16 = nightScheduleBattleData15;
											nightScheduleBattleData17 = nightScheduleBattleData15;
											num = 10;
										}
										continue;
									}
									case 2:
										nightScheduleBattleData8 = nightScheduleBattleData9;
										nightScheduleBattleData10 = nightScheduleBattleData11;
										num3 = 0;
										goto IL_0374;
									case 0:
										nightScheduleBattleData8 = nightScheduleBattleData9;
										nightScheduleBattleData10 = nightScheduleBattleData11;
										num3 = ((NightBattle)(nightBattle)).ShowTxtId;
										goto IL_0374;
									case 5:
										goto IL_0220;
									case 10:
										nightScheduleBattleData18 = nightScheduleBattleData17;
										nightScheduleBattleData19 = nightScheduleBattleData16;
										num4 = ((NightBattle)(nightBattle2)).ShowTitleId;
										goto IL_03aa;
									case 7:
										nightScheduleBattleData = nightScheduleBattleData2;
										nightScheduleBattleData3 = nightScheduleBattleData4;
										num2 = battleBuildConf.TotalStar;
										break;
									case 3:
										nightScheduleBattleData18 = nightScheduleBattleData17;
										nightScheduleBattleData19 = nightScheduleBattleData16;
										num4 = ExprUtility.Multiply((-1691519837), (0));
										goto IL_03aa;
									default:
									{
										current2 = enumerator2.Current;
										NightScheduleBattleData nightScheduleBattleData14 = new NightScheduleBattleData
										{
											InstanceID = current2.NightBattleInstanceID,
											DungeonID = current2.DungeonID,
											State = current2.State
										};
										NightBattle assistCfg = current2.AssistCfg;
										if (assistCfg == null)
										{
											nightBattle = assistCfg;
											nightScheduleBattleData11 = nightScheduleBattleData14;
											nightScheduleBattleData9 = nightScheduleBattleData14;
											num = 2;
										}
										else
										{
											nightBattle = assistCfg;
											nightScheduleBattleData11 = nightScheduleBattleData14;
											nightScheduleBattleData9 = nightScheduleBattleData14;
											num = 0;
										}
										continue;
									}
									case 1:
									{
										NightScheduleBattleData nightScheduleBattleData5 = nightScheduleBattleData6;
										nightScheduleBattleData7.ShowTitleID = showTitleID;
										BattleBuildConf buildConf = current2.BuildConf;
										if (buildConf == null)
										{
											battleBuildConf = buildConf;
											nightScheduleBattleData4 = nightScheduleBattleData5;
											nightScheduleBattleData2 = nightScheduleBattleData5;
											num = 6;
										}
										else
										{
											battleBuildConf = buildConf;
											nightScheduleBattleData4 = nightScheduleBattleData5;
											nightScheduleBattleData2 = nightScheduleBattleData5;
											num = 7;
										}
										continue;
									}
									case 6:
										{
											nightScheduleBattleData = nightScheduleBattleData2;
											nightScheduleBattleData3 = nightScheduleBattleData4;
											num2 = 0;
											break;
										}
										IL_0374:
										showTextID = num3;
										nightScheduleBattleData12 = nightScheduleBattleData10;
										nightScheduleBattleData13 = nightScheduleBattleData8;
										num = 8;
										continue;
										IL_03aa:
										showTitleID = num4;
										nightScheduleBattleData7 = nightScheduleBattleData19;
										nightScheduleBattleData6 = nightScheduleBattleData18;
										num = 1;
										continue;
									}
									star = num2;
									nightScheduleBattleData20 = nightScheduleBattleData3;
									nightScheduleBattleData21 = nightScheduleBattleData;
									num = 5;
									continue;
									IL_0220:
									NightScheduleBattleData nightScheduleBattleData22 = nightScheduleBattleData21;
									nightScheduleBattleData20.Star = star;
									NightScheduleBattleData item2 = nightScheduleBattleData22;
									self.NightSchedules.Add(item2);
									Log.Info((string)(ZString.Format((string)("[Cultivation][NightBattle]当前日程:{0} instanceID:{1}  dungeonID:{2} State:{3}"), (((CultivationComponent)(cultivationComponent)).GetScheduleID()), (current2.NightBattleInstanceID), (current2.DungeonID), (string)(current2.State.ToString()))));
									goto IL_01cd;
									continue;
									end_IL_0184:
									break;
								}
								break;
							}
						}
						break;
					}
					}
					break;
					IL_0142:
					num = 0;
				}
				num = 1;
				int num5 = default;
				HealingMeeting healingMeeting = default;
				while (true)
				{
					switch (num)
					{
					default:
						if (((CultivationScheduleComponent)(self)).GetHasNightMeetingFlag())
						{
							num = 3;
							break;
						}
						return;
					case 2:
					{
						NightSchedulePartyData nightSchedulePartyData = new NightSchedulePartyData();
						((NightSchedulePartyData)(nightSchedulePartyData)).EffectID = (num5);
						((NightSchedulePartyData)(nightSchedulePartyData)).Pressure = (((HealingMeeting)(healingMeeting)).PressureValue);
						NightSchedulePartyData item3 = nightSchedulePartyData;
						self.NightSchedules.Add(item3);
						return;
					}
					case 0:
						Log.Error((string)(ZString.Format((string)("[Cultivation][NightArrange] 当前日程:{0} 服务端开放疗愈大会，但开本快照中未找到疗愈大会协议卡"), (((CultivationComponent)(cultivationComponent)).GetScheduleID()))));
						return;
					case 3:
						num = ((!((CultivationScriptComponent)(cultivationScriptComponent)).TryGetHealingMeetingEffect(out *(int*)((UIntPtr)(&num5)), out *(HealingMeeting*)((UIntPtr)(&healingMeeting)))) ? 0 : 2);
						break;
					}
				}
			}
			}
		}

		public static INightScheduleDetailData GetCurrentNightArrange(this CultivationScheduleComponent self)
		{
			int num = 0;
			INightScheduleDetailData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.NightSchedules == null)
					{
						return null;
					}
					break;
				case 1:
				{
					List<INightScheduleDetailData>.Enumerator enumerator = self.NightSchedules.GetEnumerator();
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
								case 0:
									if (((INightScheduleDetailData)(current)).ID == self.CurrentNightArrangeID)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0046;
									}
									num = 1;
									continue;
								case 3:
									return current;
								default:
									current = enumerator.Current;
									if (((INightScheduleDetailData)(current)).ScheduleType == (ENightScheduleType)self.CurrentNightArrangeType)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_0094;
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
				num = 1;
			}
		}

		public static bool HasSelectedNightArrange(this CultivationScheduleComponent self)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (uint)self.CurrentNightArrangeID > (uint)(0);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((self.CurrentNightArrangeType == 0) ? 0 : 1);
			}
		}

		public static bool SetNightArrangeTarget(this CultivationScheduleComponent self, int scheduleType, int scheduleID)
		{
			self.CurrentNightArrangeType = scheduleType;
			self.CurrentNightArrangeID = scheduleID;
			return (byte)(1) != 0;
		}

		public static bool IsNightArrangeTargetSelected(this CultivationScheduleComponent self, ENightScheduleType scheduleType, int scheduleID)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.CurrentNightArrangeID == scheduleID;
				case 1:
					return (byte)(0) != 0;
				}
				num = ((self.CurrentNightArrangeType != (int)scheduleType) ? 1 : 0);
			}
		}

		public static void GetNightArrangeCategoryList(this CultivationScheduleComponent self, List<List<INightScheduleDetailData>> categoryList)
		{
		}

		public static void GetNightArrangeList<T>(this CultivationScheduleComponent self, List<T> scheduleList, Func<T, bool> predicate = null) where T : class, INightScheduleDetailData
		{
			if (scheduleList == null)
			{
				Log.LogError((string)("[Cultivation] 待填充的 {0} 列表为空"), (System.Type)(typeof(T)));
				return;
			}
			scheduleList.Clear();
			scheduleList.AddRange(self.GetNightArrangeList(predicate));
		}

		[IteratorStateMachine(typeof(<GetNightArrangeList>d__47<>))]
		public static IEnumerable<T> GetNightArrangeList<T>(this CultivationScheduleComponent self, Func<T, bool> predicate = null) where T : class, INightScheduleDetailData
		{
			return new <GetNightArrangeList>d__47<T>(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static void ClearNightArrangeData(this CultivationScheduleComponent self)
		{
			int num = 0;
			List<INightScheduleDetailData> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = 3;
					continue;
				case 1:
					list.Clear();
					goto case 2;
				case 3:
					self.NightSchedules = null;
					self.CurrentNightArrangeType = ExprUtility.Multiply((-1691519837), (0));
					self.CurrentNightArrangeID = ExprUtility.Multiply((-1691519837), (0));
					return;
				}
				List<INightScheduleDetailData> nightSchedules = self.NightSchedules;
				if (nightSchedules == null)
				{
					list = nightSchedules;
					num = 2;
				}
				else
				{
					list = nightSchedules;
					num = 1;
				}
			}
		}

		public static int GetLiveCountLimit(this CultivationScheduleComponent self)
		{
			return self.LiveLimitCount;
		}

		public static bool ReachLiveCountLimit(this CultivationScheduleComponent self, int currentLiveCount)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = ((CultivationScheduleComponent)(self)).GetLiveCountLimit();
					num = ((currentLiveCount >= num2) ? 0 : 3);
					break;
				}
				case 4:
					return (byte)(0) != 0;
				case 3:
					num = ((((CultivationScheduleComponent)(self)).GetLiveGuestCharacterIP() == cfg.ip_character.IPCharacterEnum.None) ? 4 : 1);
					break;
				case 1:
					return ((currentLiveCount + (1) < ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).MaxLiveCharacterCount) ? 1 : 0) == 0;
				case 0:
					return (byte)(1) != 0;
				}
			}
		}

		public static T GetSchedule<T>(this CultivationScheduleComponent self, int scheduleID) where T : class, IScheduleDetailData
		{
			return self.GetSchedule((T x) => ((IScheduleDetailData)(x)).ScheduleID == scheduleID);
		}

		public static T GetSchedule<T>(this CultivationScheduleComponent self, Func<T, bool> predicate) where T : class, IScheduleDetailData
		{
			using (IEnumerator<T> enumerator = self.GetScheduleList(predicate).GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					return enumerator.Current;
				}
			}
			return null;
		}

		[IteratorStateMachine(typeof(<GetScheduleList>d__53<>))]
		public static IEnumerable<T> GetScheduleList<T>(this CultivationScheduleComponent self, Func<T, bool> predicate = null) where T : class, IScheduleDetailData
		{
			return new <GetScheduleList>d__53<T>(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static void GetScheduleList<T>(this CultivationScheduleComponent self, List<T> scheduleList, Func<T, bool> predicate = null) where T : class, IScheduleDetailData
		{
			if (scheduleList == null)
			{
				Log.LogError((string)("[Cultivation] 待填充的 {0} 列表为空"), (System.Type)(typeof(T)));
				return;
			}
			scheduleList.Clear();
			scheduleList.AddRange(self.GetScheduleList(predicate));
		}

		public static IScheduleDetailData GetSchedule(this CultivationScheduleComponent self, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleID)
		{
			return ((CultivationScheduleComponent)(self)).GetSchedule((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (Func<IScheduleDetailData, bool>)((Func<IScheduleDetailData, bool>)((IScheduleDetailData x) => ((IScheduleDetailData)(x)).ScheduleID == scheduleID)));
		}

		public static IScheduleDetailData GetSchedule(this CultivationScheduleComponent self, cfg.Cultivation.ECharacterScheduleType scheduleType, Func<IScheduleDetailData, bool> predicate)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<IScheduleDetailData> enumerator = ((CultivationScheduleComponent)(self)).GetScheduleList((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (Func<IScheduleDetailData, bool>)(predicate)).GetEnumerator())
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 0:
							if (!enumerator.MoveNext())
							{
								break;
							}
							num = 1;
							continue;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		[IteratorStateMachine(typeof(<GetScheduleList>d__57))]
		public static IEnumerable<IScheduleDetailData> GetScheduleList(this CultivationScheduleComponent self, cfg.Cultivation.ECharacterScheduleType scheduleType, Func<IScheduleDetailData, bool> predicate)
		{
			return new <GetScheduleList>d__57(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__self = self,
				<>3__scheduleType = scheduleType,
				<>3__predicate = predicate
			};
		}

		public static int GetScheduleCount(this CultivationScheduleComponent self, cfg.Cultivation.ECharacterScheduleType scheduleType, Func<IScheduleDetailData, bool> predicate)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				using IEnumerator<IScheduleDetailData> enumerator = ((CultivationScheduleComponent)(self)).GetScheduleList((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (Func<IScheduleDetailData, bool>)(predicate)).GetEnumerator();
				while (true)
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num2 = 1;
								continue;
							}
							return num;
						}
						break;
					}
					_ = enumerator.Current;
					num += 1;
				}
			}
			}
		}

		public static List<(CultivationScheduleRewardData reward, bool available)> GetVisibleLiveRewardsForSchedule(this CultivationScheduleComponent self, int liveID)
		{
			int num = 1;
			CultivationLiveData cultivationLiveData = default;
			int rewardType = default;
			CultivationScheduleRewardData current = default;
			(CultivationScheduleRewardData, bool) value = default;
			List<(CultivationScheduleRewardData, bool)> list = default;
			List<(CultivationScheduleRewardData, bool)> list2 = default;
			Comparison<(CultivationScheduleRewardData, bool)> comparison = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationLiveData = ((CultivationScheduleComponent)(self)).GetSchedule<CultivationLiveData>((liveID));
					if (cultivationLiveData == null)
					{
						return new List<(CultivationScheduleRewardData, bool)>();
					}
					break;
				case 0:
				{
					Dictionary<int, (CultivationScheduleRewardData, bool)> dictionary = new Dictionary<int, (CultivationScheduleRewardData, bool)>();
					bool flag = ((CultivationScheduleComponent)(self)).HasLiveCharacterNoRequired();
					List<CultivationScheduleRewardData>.Enumerator enumerator = ((CultivationLiveData)(cultivationLiveData)).RewardList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00ce:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									dictionary[rewardType] = (current, (flag ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
									break;
								case 3:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_006e;
								default:
									current = enumerator.Current;
									rewardType = (int)current.RewardType;
									if (dictionary.TryGetValue(rewardType, out value))
									{
										num = 1;
										continue;
									}
									goto IL_00f7;
								case 1:
									{
										if (value.Item1.RarityType >= current.RarityType)
										{
											break;
										}
										goto IL_00f7;
									}
									IL_00f7:
									num = 2;
									continue;
								}
								goto IL_00ce;
								continue;
								end_IL_006e:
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
					num = 2;
					while (true)
					{
						List<(CultivationScheduleRewardData, bool)> list3;
						List<(CultivationScheduleRewardData, bool)> list4;
						Comparison<(CultivationScheduleRewardData reward, bool available)> comparison2;
						switch (num)
						{
						default:
							if (dictionary.Count == 0)
							{
								return new List<(CultivationScheduleRewardData, bool)>();
							}
							num = 3;
							break;
						case 1:
							list3 = list;
							list4 = list2;
							comparison2 = (<>c.<>9__59_0 = ((CultivationScheduleRewardData reward, bool available) lhs, (CultivationScheduleRewardData reward, bool available) rhs) => lhs.reward.RewardType.CompareTo(rhs.reward.RewardType));
							goto IL_01d5;
						case 3:
							list3 = ((IEnumerable<(CultivationScheduleRewardData, bool)>)(dictionary.Values)).ToList();
							list4 = list3;
							comparison2 = <>c.<>9__59_0;
							if (comparison2 == null)
							{
								comparison = comparison2;
								list2 = list4;
								list = list3;
								num = 1;
								break;
							}
							goto IL_01d5;
						case 0:
							{
								List<(CultivationScheduleRewardData, bool)> result = list;
								list2.Sort(Comparer<(CultivationScheduleRewardData, bool)>.Create(comparison));
								return result;
							}
							IL_01d5:
							comparison = comparison2;
							list2 = list4;
							list = list3;
							num = 0;
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public unsafe static bool ScheduleNone(this CultivationScheduleComponent self, CultivationCharacterData character, out List<CultivationCharacterScheduleChangeInfo> changeInfos)
		{
			CultivationCharacterScheduleChangeInfo item2 = default;
			CultivationCharacterScheduleChangeInfo item3 = default;
			CultivationCharacterScheduleChangeInfo item = default;
						goto __obf_state_64_default;
			__obf_state_64_4:
				if (((CultivationScheduleComponent)(self)).ScheduleTarget((CultivationCharacterData)(character), (cfg.Cultivation.ECharacterScheduleType)(8), (0), out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item2))))
				{
					goto __obf_state_64_3;
				}
				goto IL_00b7;
			__obf_state_64_3:
				changeInfos.Add(item2);
				goto IL_00b7;
			__obf_state_64_0:
				changeInfos.Add(item3);
				goto IL_00a1;
			__obf_state_64_default:
				changeInfos = new List<CultivationCharacterScheduleChangeInfo>();
				if (((CultivationScheduleComponent)(self)).ScheduleLive((CultivationCharacterData)(character), (0), (((byte)(0))) != 0, out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item3))))
				{
					goto __obf_state_64_0;
				}
				goto IL_00a1;
			__obf_state_64_6:
				changeInfos.Add(item);
				goto IL_00ac;
			__obf_state_64_1:
				if (((CultivationScheduleComponent)(self)).ScheduleTarget((CultivationCharacterData)(character), (cfg.Cultivation.ECharacterScheduleType)(4), (0), out *(CultivationCharacterScheduleChangeInfo*)((UIntPtr)(&item))))
				{
					goto __obf_state_64_6;
				}
				goto IL_00ac;
			__obf_state_64_5:
				{
					return (uint)changeInfos.Count > (uint)(0);
				}
			IL_00ac:
				goto __obf_state_64_4;
			IL_00b7:
				goto __obf_state_64_5;
			IL_00a1:
				goto __obf_state_64_1;


		}

		public unsafe static bool ScheduleLive(this CultivationScheduleComponent self, CultivationCharacterData character, int nextScheduleID, bool nextLiveHost, out CultivationCharacterScheduleChangeInfo changeInfo)
		{
			int num = 0;
			IScheduleDetailData scheduleDetailData2 = default;
			cfg.Cultivation.ECharacterScheduleType eCharacterScheduleType = default;
			int num2 = default;
			IScheduleDetailData scheduleDetailData = default;
			CultivationCharacterScheduleChangeInfo cultivationCharacterScheduleChangeInfo = default;
			ref CultivationCharacterScheduleChangeInfo reference14 = default;
			ref CultivationCharacterScheduleChangeInfo reference12 = default;
			ref CultivationCharacterScheduleChangeInfo reference5 = default;
			ref CultivationCharacterScheduleChangeInfo reference7 = default;
			bool flag = default;
			ref CultivationCharacterScheduleChangeInfo reference9 = default;
			ref CultivationCharacterScheduleChangeInfo reference10 = default;
			int prevScheduleSubType = default;
			int num4 = default;
			ref CultivationCharacterScheduleChangeInfo reference2 = default;
			ref CultivationCharacterScheduleChangeInfo reference3 = default;
			int nextScheduleSubType = default;
			while (true)
			{
				ref CultivationCharacterScheduleChangeInfo reference11;
				ref CultivationCharacterScheduleChangeInfo reference13;
				int num6;
				int num5;
				ref CultivationCharacterScheduleChangeInfo reference4;
				ref CultivationCharacterScheduleChangeInfo reference6;
				int num3;
				switch (num)
				{
				case 2:
					scheduleDetailData2 = ((CultivationScheduleComponent)(self)).GetSchedule((cfg.Cultivation.ECharacterScheduleType)((int)eCharacterScheduleType), (num2));
					scheduleDetailData = ((CultivationScheduleComponent)(self)).GetSchedule((cfg.Cultivation.ECharacterScheduleType)((int)eCharacterScheduleType), (nextScheduleID));
					character.IsScheduleConfirmed = (byte)(0) != 0;
					((CultivationCharacterData)(character)).SetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)eCharacterScheduleType), (nextScheduleID));
					((CultivationCharacterData)(character)).SetLiveHostFlag(((nextLiveHost ? ((byte)1) : ((byte)0))) != 0);
					cultivationCharacterScheduleChangeInfo = default;
					((CultivationCharacterScheduleChangeInfo*)((nint)(&cultivationCharacterScheduleChangeInfo)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)character.IP);
					((CultivationCharacterScheduleChangeInfo*)((nint)(&cultivationCharacterScheduleChangeInfo)))->StoryCharacterID = (character.StoryCharacterID);
					((CultivationCharacterScheduleChangeInfo*)((nint)(&cultivationCharacterScheduleChangeInfo)))->Position = (character.Position);
					cultivationCharacterScheduleChangeInfo.ScheduleType = eCharacterScheduleType;
					if (scheduleDetailData2 == null)
					{
						reference14 = ref cultivationCharacterScheduleChangeInfo;
						reference12 = ref changeInfo;
						num = 3;
					}
					else
					{
						reference14 = ref cultivationCharacterScheduleChangeInfo;
						reference12 = ref changeInfo;
						num = 8;
					}
					break;
				case 8:
					reference11 = ref reference12;
					reference13 = ref reference14;
					num6 = ((IScheduleDetailData)(scheduleDetailData2)).ScheduleSubType;
					goto IL_0206;
				case 10:
					num5 = 1;
					goto IL_01d8;
				case 4:
					reference4 = ref reference5;
					reference6 = ref reference7;
					num3 = -1;
					goto IL_0238;
				default:
					changeInfo = default;
					eCharacterScheduleType = (cfg.Cultivation.ECharacterScheduleType)2;
					num2 = ((CultivationCharacterData)(character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)eCharacterScheduleType));
					flag = ((CultivationCharacterData)(character)).GetLiveHostFlag();
					num = ((num2 == nextScheduleID) ? 9 : 10);
					break;
				case 5:
					return (byte)(0) != 0;
				case 3:
					reference11 = ref reference12;
					reference13 = ref reference14;
					num6 = -1;
					goto IL_0206;
				case 1:
				{
					ref CultivationCharacterScheduleChangeInfo reference8 = ref reference9;
					reference10.PrevScheduleSubType = prevScheduleSubType;
					if (scheduleDetailData == null)
					{
						reference7 = ref cultivationCharacterScheduleChangeInfo;
						reference5 = ref reference8;
						num = 4;
					}
					else
					{
						reference7 = ref cultivationCharacterScheduleChangeInfo;
						reference5 = ref reference8;
						num = 11;
					}
					break;
				}
				case 9:
					num5 = ((((flag == nextLiveHost) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_01d8;
				case 6:
					num = ((num4 != 0) ? 2 : 5);
					break;
				case 11:
					reference4 = ref reference5;
					reference6 = ref reference7;
					num3 = ((IScheduleDetailData)(scheduleDetailData)).ScheduleSubType;
					goto IL_0238;
				case 7:
					{
						ref CultivationCharacterScheduleChangeInfo reference = ref reference2;
						reference3.NextScheduleSubType = nextScheduleSubType;
						cultivationCharacterScheduleChangeInfo.PrevScheduleID = num2;
						cultivationCharacterScheduleChangeInfo.NextScheduleID = nextScheduleID;
						cultivationCharacterScheduleChangeInfo.PrevLiveHostFlag = flag;
						cultivationCharacterScheduleChangeInfo.NextLiveHostFlag = nextLiveHost;
						reference = cultivationCharacterScheduleChangeInfo;
						return (byte)(1) != 0;
					}
					IL_0238:
					nextScheduleSubType = num3;
					reference3 = ref reference6;
					reference2 = ref reference4;
					num = 7;
					break;
					IL_01d8:
					num4 = num5;
					num = 6;
					break;
					IL_0206:
					prevScheduleSubType = num6;
					reference10 = ref reference13;
					reference9 = ref reference11;
					num = 1;
					break;
				}
			}
		}

		public unsafe static bool ScheduleTarget(this CultivationScheduleComponent self, CultivationCharacterData character, cfg.Cultivation.ECharacterScheduleType scheduleType, int nextScheduleID, out CultivationCharacterScheduleChangeInfo changeInfo)
		{
			int num = 4;
			int num2 = default;
			ref CultivationCharacterScheduleChangeInfo reference5 = default;
			ref CultivationCharacterScheduleChangeInfo reference4 = default;
			IScheduleDetailData scheduleDetailData = default;
			ref CultivationCharacterScheduleChangeInfo reference13 = default;
			ref CultivationCharacterScheduleChangeInfo reference14 = default;
			int prevScheduleSubType = default;
			IScheduleDetailData scheduleDetailData2 = default;
			ref CultivationCharacterScheduleChangeInfo reference11 = default;
			CultivationCharacterScheduleChangeInfo cultivationCharacterScheduleChangeInfo = default;
			ref CultivationCharacterScheduleChangeInfo reference9 = default;
			ref CultivationCharacterScheduleChangeInfo reference2 = default;
			ref CultivationCharacterScheduleChangeInfo reference3 = default;
			int nextScheduleSubType = default;
			while (true)
			{
				ref CultivationCharacterScheduleChangeInfo reference6;
				ref CultivationCharacterScheduleChangeInfo reference7;
				int num3;
				ref CultivationCharacterScheduleChangeInfo reference8;
				ref CultivationCharacterScheduleChangeInfo reference10;
				int num4;
				switch (num)
				{
				default:
					changeInfo = default;
					num2 = ((CultivationCharacterData)(character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType));
					num = ((((num2 == nextScheduleID) ? 1 : 0) != ExprUtility.Multiply((-1691519837), (0))) ? 2 : 5);
					break;
				case 3:
					reference6 = ref reference5;
					reference7 = ref reference4;
					num3 = ((IScheduleDetailData)(scheduleDetailData)).ScheduleSubType;
					goto IL_019f;
				case 6:
				{
					ref CultivationCharacterScheduleChangeInfo reference12 = ref reference13;
					reference14.PrevScheduleSubType = prevScheduleSubType;
					if (scheduleDetailData2 == null)
					{
						reference11 = ref cultivationCharacterScheduleChangeInfo;
						reference9 = ref reference12;
						num = 8;
					}
					else
					{
						reference11 = ref cultivationCharacterScheduleChangeInfo;
						reference9 = ref reference12;
						num = 7;
					}
					break;
				}
				case 2:
					return (byte)(0) != 0;
				case 8:
					reference8 = ref reference9;
					reference10 = ref reference11;
					num4 = -1;
					goto IL_01d1;
				case 0:
					reference6 = ref reference5;
					reference7 = ref reference4;
					num3 = -1;
					goto IL_019f;
				case 7:
					reference8 = ref reference9;
					reference10 = ref reference11;
					num4 = ((IScheduleDetailData)(scheduleDetailData2)).ScheduleSubType;
					goto IL_01d1;
				case 5:
					scheduleDetailData = ((CultivationScheduleComponent)(self)).GetSchedule((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (num2));
					scheduleDetailData2 = ((CultivationScheduleComponent)(self)).GetSchedule((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (nextScheduleID));
					character.IsScheduleConfirmed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((CultivationCharacterData)(character)).SetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (nextScheduleID));
					cultivationCharacterScheduleChangeInfo = default;
					((CultivationCharacterScheduleChangeInfo*)((nint)(&cultivationCharacterScheduleChangeInfo)))->CharacterIP = (cfg.ip_character.IPCharacterEnum)((int)character.IP);
					((CultivationCharacterScheduleChangeInfo*)((nint)(&cultivationCharacterScheduleChangeInfo)))->StoryCharacterID = (character.StoryCharacterID);
					((CultivationCharacterScheduleChangeInfo*)((nint)(&cultivationCharacterScheduleChangeInfo)))->Position = (character.Position);
					cultivationCharacterScheduleChangeInfo.ScheduleType = scheduleType;
					if (scheduleDetailData == null)
					{
						reference4 = ref cultivationCharacterScheduleChangeInfo;
						reference5 = ref changeInfo;
						num = 0;
					}
					else
					{
						reference4 = ref cultivationCharacterScheduleChangeInfo;
						reference5 = ref changeInfo;
						num = 3;
					}
					break;
				case 1:
					{
						ref CultivationCharacterScheduleChangeInfo reference = ref reference2;
						reference3.NextScheduleSubType = nextScheduleSubType;
						cultivationCharacterScheduleChangeInfo.PrevScheduleID = num2;
						cultivationCharacterScheduleChangeInfo.NextScheduleID = nextScheduleID;
						reference = cultivationCharacterScheduleChangeInfo;
						return (byte)(1) != 0;
					}
					IL_01d1:
					nextScheduleSubType = num4;
					reference3 = ref reference10;
					reference2 = ref reference8;
					num = 1;
					break;
					IL_019f:
					prevScheduleSubType = num3;
					reference14 = ref reference7;
					reference13 = ref reference6;
					num = 6;
					break;
				}
			}
		}

		[IteratorStateMachine(typeof(<ValidateLiveScheduleHost>d__63))]
		public static IEnumerable<CultivationCharacterData> ValidateLiveScheduleHost(this CultivationScheduleComponent self)
		{
			return new <ValidateLiveScheduleHost>d__63(-2)
			{
				<>3__self = self
			};
		}

		public static bool IsAllCharacterScheduleConfirmed(this CultivationScheduleComponent self)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationScheduleComponent)(self)).ScriptComp())).GetCanScheduleCharacters().GetEnumerator())
				{
					while (true)
					{
						IL_0069:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(0) != 0;
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_003d;
								}
								num = 2;
								continue;
							}
							if (!enumerator.Current.IsScheduleConfirmed)
							{
								num = 0;
								continue;
							}
							goto IL_0069;
							continue;
							end_IL_003d:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}

		public static int GetScheduledLiveID(this CultivationScheduleComponent self)
		{
			int num = 2;
			CultivationScriptComponent cultivationScriptComponent = default;
			Func<CultivationCharacterData, bool> func = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 0:
					cultivationScriptComponent2 = cultivationScriptComponent;
					func2 = (<>c.<>9__65_0 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)));
					goto IL_0095;
				default:
					cultivationScriptComponent2 = ((CultivationScheduleComponent)(self)).ScriptComp();
					func2 = <>c.<>9__65_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 0;
						break;
					}
					goto IL_0095;
				case 4:
					return 0;
				case 3:
					cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByCondition((Func<CultivationCharacterData, bool>)(func));
					num = ((cultivationCharacterData == null) ? 4 : 1);
					break;
				case 1:
					{
						return ((CultivationCharacterData)(cultivationCharacterData)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
					}
					IL_0095:
					func = func2;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 3;
					break;
				}
			}
		}

		public static Dictionary<int, int> GetScheduledLiveSpecialities(this CultivationScheduleComponent self)
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent = default;
			Dictionary<int, int> dictionary = default;
			Func<CultivationCharacterData, bool> func = default;
			CultivationCharacterData current = default;
			LiveGuestAssistEffect liveGuestAssistEffect = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 0:
					cultivationScriptComponent2 = cultivationScriptComponent;
					func2 = (<>c.<>9__66_0 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)));
					goto IL_006a;
				default:
					dictionary = new Dictionary<int, int>();
					cultivationScriptComponent2 = ((CultivationScheduleComponent)(self)).ScriptComp();
					func2 = <>c.<>9__66_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 0;
						break;
					}
					goto IL_006a;
				case 2:
					{
						using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(func)).GetEnumerator())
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
											if (current.Specialities != null)
											{
												goto IL_00c7;
											}
											break;
										case 1:
										{
											Dictionary<int, int>.Enumerator enumerator2 = current.Specialities.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0104:
													num = 1;
													while (true)
													{
														switch (num)
														{
														case 1:
															if (!enumerator2.MoveNext())
															{
																goto end_IL_00e6;
															}
															num = 0;
															continue;
														}
														var (num4, num5) = enumerator2.Current;
														CultivationScheduleComponentSystem.AddSpecialityLevel((Dictionary<int, int>)(dictionary), (num4), (num5));
														goto IL_0104;
														continue;
														end_IL_00e6:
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
										IL_00c7:
										num = 1;
									}
									continue;
								}
								break;
							}
						}
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								CultivationScheduleComponentSystem.AddSpecialityLevel((Dictionary<int, int>)(dictionary), (0), (((LiveGuestAssistEffect)(liveGuestAssistEffect)).MedalSing));
								CultivationScheduleComponentSystem.AddSpecialityLevel((Dictionary<int, int>)(dictionary), (1), (((LiveGuestAssistEffect)(liveGuestAssistEffect)).MedalDance));
								CultivationScheduleComponentSystem.AddSpecialityLevel((Dictionary<int, int>)(dictionary), (2), (((LiveGuestAssistEffect)(liveGuestAssistEffect)).MedalGame));
								CultivationScheduleComponentSystem.AddSpecialityLevel((Dictionary<int, int>)(dictionary), (3), (((LiveGuestAssistEffect)(liveGuestAssistEffect)).MedalTalk));
								break;
							default:
								liveGuestAssistEffect = ((CultivationScriptComponent)(((CultivationScheduleComponent)(self)).ScriptComp())).GetLiveSupportAssistCardEffect();
								if (liveGuestAssistEffect != null)
								{
									goto IL_0248;
								}
								break;
							}
							break;
							IL_0248:
							num = 0;
						}
						return dictionary;
					}
					IL_006a:
					func = func2;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 2;
					break;
				}
			}
		}

		private static void AddSpecialityLevel(Dictionary<int, int> specialities, int type, int level)
		{
			int num = 1;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					specialities[type] = value + level;
					return;
				default:
					num = ((!specialities.TryGetValue(type, out value)) ? 0 : 2);
					break;
				case 0:
					specialities.Add(type, level);
					return;
				}
			}
		}

		public static (int addedFans, int addedPoints) GetScheduledTeamRewards(this CultivationScheduleComponent self)
		{
			int num = 5;
			CultivationLiveData cultivationLiveData = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (!((CultivationScheduleComponent)(self)).HasLiveCharacterNoRequired())
					{
						num = 2;
						break;
					}
					goto IL_0087;
				case 3:
					cultivationLiveData = ((CultivationScheduleComponent)(self)).GetSchedule<CultivationLiveData>((num4));
					if (cultivationLiveData != null)
					{
						num = 4;
						break;
					}
					goto IL_0087;
				default:
					num4 = ((CultivationScheduleComponent)(self)).GetScheduledLiveID();
					num = ((num4 != 0) ? 3 : 0);
					break;
				case 1:
					return (addedFans: 0, addedPoints: ExprUtility.Multiply((-1691519837), (0)));
				case 0:
					return (addedFans: 0, addedPoints: ExprUtility.Multiply((-1691519837), (0)));
				case 2:
					{
						int num2 = ExprUtility.Multiply((-1691519837), (0));
						int num3 = 0;
						Dictionary<int, int> dictionary = ((CultivationSnapshotComponent)(((CultivationScheduleComponent)(self)).SnapshotComp())).GetScheduledRewardBonus((IScheduleDetailData)(cultivationLiveData), (CultivationCharacterData)(null), (Func<CultivationScheduleRewardData, bool>)(null));
						int item = num2 + dictionary.GetValueOrDefault(0);
						num3 += dictionary.GetValueOrDefault(1);
						return (addedFans: item, addedPoints: num3);
					}
					IL_0087:
					num = 1;
					break;
				}
			}
		}

		public static Dictionary<int, int> GetScheduledAttributeRewards(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationScheduleComponent)(self)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
			return ((CultivationScheduleComponent)(self)).GetScheduledAttributeRewards((CultivationCharacterData)(cultivationCharacterData));
		}

		public static Dictionary<int, int> GetScheduledAttributeRewards(this CultivationScheduleComponent self, CultivationCharacterData character)
		{
			<>c__DisplayClass70_0 obj = default;
			CultivationTrainingData cultivationTrainingData = default;
			CultivationSnapshotComponent cultivationSnapshotComponent = default;
						goto __obf_state_65_default;
			__obf_state_65_2:
				if (!((CultivationCharacterData)(obj.character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(8)))
				{
					goto __obf_state_65_8;
				}
				goto IL_00bc;
			__obf_state_65_5:
				{
					int num2 = ((CultivationCharacterData)(obj.character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(4));
					cultivationTrainingData = ((CultivationScheduleComponent)(self)).GetSchedule<CultivationTrainingData>((num2));
					if (cultivationTrainingData != null)
					{
						goto __obf_state_65_1;
					}
					goto IL_0132;
				}
			__obf_state_65_4:
				if (!((CultivationScheduleComponent)(self)).HasLiveCharacterNoRequired())
				{
					goto __obf_state_65_0;
				}
				goto IL_01ae;
			__obf_state_65_0:
				{
					Dictionary<int, int> dictionary2 = ((CultivationSnapshotComponent)(cultivationSnapshotComponent)).GetScheduledRewardBonus((IScheduleDetailData)(obj.liveData), (CultivationCharacterData)(obj.character), (Func<CultivationScheduleRewardData, bool>)(new Func<CultivationScheduleRewardData, bool>(obj.<GetScheduledAttributeRewards>b__1)));
					AggregateScheduleRewardAttributes((Dictionary<int, int>)(dictionary2));
					goto IL_01ae;
				}
			__obf_state_65_3:
				if (((CultivationCharacterData)(obj.character)).IsScheduledAny())
				{
					goto __obf_state_65_2;
				}
				goto IL_00bc;
			__obf_state_65_1:
				{
					Dictionary<int, int> dictionary = ((CultivationSnapshotComponent)(cultivationSnapshotComponent)).GetScheduledRewardBonus((IScheduleDetailData)(cultivationTrainingData), (CultivationCharacterData)(obj.character), (Func<CultivationScheduleRewardData, bool>)(null));
					AggregateScheduleRewardAttributes((Dictionary<int, int>)(dictionary));
					goto IL_0132;
				}
			__obf_state_65_8:
				{
					obj.attributes = new Dictionary<int, int>();
					cultivationSnapshotComponent = ((CultivationScheduleComponent)(self)).SnapshotComp();
					int num3 = ((CultivationCharacterData)(obj.character)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
					obj.liveData = ((CultivationScheduleComponent)(self)).GetSchedule<CultivationLiveData>((num3));
					if (obj.liveData != null)
					{
						goto __obf_state_65_4;
					}
					goto IL_01ae;
				}
			__obf_state_65_default:
				obj = new <>c__DisplayClass70_0();
				obj.character = character;
				if (obj.character != null)
				{
					goto __obf_state_65_3;
				}
				goto IL_00bc;
			__obf_state_65_7:
				{
					return obj.attributes;
				}
			IL_00bc:
				return new Dictionary<int, int>();
			IL_0132:
				goto __obf_state_65_7;
			IL_01ae:
				goto __obf_state_65_5;


		}

		public static Dictionary<int, int> GetScheduledAttributeRewards(this CultivationScheduleComponent self)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationScheduleComponent)(self)).ScriptComp())).GetVisibleCharacters().GetEnumerator();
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
					CultivationCharacterData current = enumerator.Current;
					Dictionary<int, int> dictionary2 = ((CultivationScheduleComponent)(self)).GetScheduledAttributeRewards((CultivationCharacterData)(current));
					AddDictionary2((Dictionary<int, int>)(dictionary), (Dictionary<int, int>)(dictionary2));
				}
			}
			}
		}

		public static Dictionary<int, int> GetCoreBoxCharacterAttributeRewards(this CultivationScheduleComponent self)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, int> dictionary = new Dictionary<int, int>();
				using IEnumerator<cfg.ip_character.IPCharacterEnum> enumerator = ((CultivationBattleComponent)(((CultivationScheduleComponent)(self)).BattleComp())).GetCurrentCoreBoxCharacters().GetEnumerator();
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
					cfg.ip_character.IPCharacterEnum current = enumerator.Current;
					Dictionary<int, int> dictionary2 = ((CultivationScheduleComponent)(self)).GetScheduledAttributeRewards((cfg.ip_character.IPCharacterEnum)((int)current));
					AddDictionary((Dictionary<int, int>)(dictionary), (Dictionary<int, int>)(dictionary2));
				}
			}
			}
		}

		public static int GetScheduledPressureChange(this CultivationScheduleComponent self, CultivationCharacterData character)
		{
			int num;
			if (character != null)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_0050;
			IL_0050:
			num = 0;
			goto IL_0009;
			IL_0009:
			IScheduleDetailData scheduleDetailData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
				{
					int num2 = 0;
					CultivationSnapshotComponent cultivationSnapshotComponent = ((CultivationScheduleComponent)(self)).SnapshotComp();
					using IEnumerator<(cfg.Cultivation.ECharacterScheduleType, int)> enumerator = ((CultivationCharacterData)(character)).GetArrangedSchedules().GetEnumerator();
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								num2 += ((CultivationSnapshotComponent)(cultivationSnapshotComponent)).GetPressureBonus((IScheduleDetailData)(scheduleDetailData), (CultivationCharacterData)(character));
								break;
							default:
							{
								(cfg.Cultivation.ECharacterScheduleType, int) current = enumerator.Current;
								cfg.Cultivation.ECharacterScheduleType item = current.Item1;
								int item2 = current.Item2;
								scheduleDetailData = ((CultivationScheduleComponent)(self)).GetSchedule((cfg.Cultivation.ECharacterScheduleType)((int)item), (item2));
								if (scheduleDetailData != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return num2;
							}
							break;
						}
					}
				}
				}
				if (!((CultivationCharacterData)(character)).IsScheduledAny())
				{
					break;
				}
				num = 1;
			}
			goto IL_0050;
		}

		public static bool HasLiveCharacterNoRequired(this CultivationScheduleComponent self)
		{
			int num = 1;
			CultivationSnapshotComponent cultivationSnapshotComponent = default;
			bool result;
			CultivationLiveData cultivationLiveData = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					cultivationSnapshotComponent = ((CultivationScheduleComponent)(self)).SnapshotComp();
					result = (byte)(0) != 0;
					int num2 = ((CultivationScheduleComponent)(self)).GetScheduledLiveID();
					cultivationLiveData = ((CultivationScheduleComponent)(self)).GetSchedule<CultivationLiveData>((num2));
					if (cultivationLiveData != null)
					{
						goto IL_0070;
					}
					break;
				}
				case 0:
					result = (((CultivationSnapshotComponent)(cultivationSnapshotComponent)).GetSpecialityBonus((CultivationLiveData)(cultivationLiveData), (CultivationCharacterData)(null)).Item3 ? 1 : 0) == 0;
					break;
				}
				break;
				IL_0070:
				num = 0;
			}
			return result;
		}

		public static void ClearScheduleWatchResult(this CultivationScheduleComponent self)
		{
			self.ScheduleWatchResult = null;
		}

		public static CultivationScheduleWatchTeamResultData GetScheduleWatchTeamResult(this CultivationScheduleComponent self)
		{
			int num = 2;
			CultivationScheduleWatchResultData cultivationScheduleWatchResultData = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 4:
					obj2 = cultivationScheduleWatchResultData.TeamResult;
					goto IL_0074;
				case 0:
					obj2 = null;
					goto IL_0074;
				case 1:
				{
					CultivationScheduleWatchTeamResultData cultivationScheduleWatchTeamResultData = (CultivationScheduleWatchTeamResultData)obj;
					if (cultivationScheduleWatchTeamResultData == null)
					{
						num = 3;
						continue;
					}
					return cultivationScheduleWatchTeamResultData;
				}
				case 3:
					{
						Log.LogInfo((string)("[Cultivation] 日程观看团队结算数据为空"));
						return null;
					}
					IL_0074:
					obj = obj2;
					num = 1;
					continue;
				}
				CultivationScheduleWatchResultData scheduleWatchResult = self.ScheduleWatchResult;
				if (scheduleWatchResult == null)
				{
					cultivationScheduleWatchResultData = scheduleWatchResult;
					num = 0;
				}
				else
				{
					cultivationScheduleWatchResultData = scheduleWatchResult;
					num = 4;
				}
			}
		}

		private static CultivationScheduleWatchCharacterResultData GetScheduleWatchCharacterResult(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			Dictionary<int, CultivationScheduleWatchCharacterResultData> dictionary = default;
			object obj2 = default;
			CultivationScheduleWatchResultData cultivationScheduleWatchResultData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					obj = null;
					goto IL_00b5;
				case 0:
					Log.LogInfo((string)("[Cultivation] 角色结算列表为空"));
					return null;
				case 4:
				{
					if (!dictionary.TryGetValue((int)characterIP, out var value))
					{
						num = 3;
						continue;
					}
					return value;
				}
				case 1:
					dictionary = (Dictionary<int, CultivationScheduleWatchCharacterResultData>)obj2;
					num = ((dictionary == null) ? 0 : 4);
					continue;
				case 6:
					obj = cultivationScheduleWatchResultData.CharacterResults;
					goto IL_00b5;
				case 3:
					{
						Log.LogInfo((string)("[Cultivation] 角色 {0} 的结算列表为空"), (cfg.ip_character.IPCharacterEnum)((int)characterIP));
						return null;
					}
					IL_00b5:
					obj2 = obj;
					num = 1;
					continue;
				}
				CultivationScheduleWatchResultData scheduleWatchResult = self.ScheduleWatchResult;
				if (scheduleWatchResult == null)
				{
					cultivationScheduleWatchResultData = scheduleWatchResult;
					num = 5;
				}
				else
				{
					cultivationScheduleWatchResultData = scheduleWatchResult;
					num = 6;
				}
			}
		}

		private static CultivationScheduleWatchCharacterStepResultData GetScheduleWatchCharacterStepResult(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 3;
			CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData2 = default;
			List<CultivationScheduleWatchCharacterStepResultData> list = default;
			object obj2 = default;
			CultivationScheduleWatchCharacterStepResultData current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData = CultivationScheduleComponentSystem.GetScheduleWatchCharacterResult((CultivationScheduleComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)characterIP));
					if (cultivationScheduleWatchCharacterResultData == null)
					{
						cultivationScheduleWatchCharacterResultData2 = cultivationScheduleWatchCharacterResultData;
						num = 2;
					}
					else
					{
						cultivationScheduleWatchCharacterResultData2 = cultivationScheduleWatchCharacterResultData;
						num = 4;
					}
					break;
				}
				case 1:
					list = (List<CultivationScheduleWatchCharacterStepResultData>)obj2;
					if (list != null)
					{
						num = 0;
						break;
					}
					return null;
				case 4:
					obj = cultivationScheduleWatchCharacterResultData2.StepResults;
					goto IL_0076;
				case 2:
					obj = null;
					goto IL_0076;
				case 0:
					{
						List<CultivationScheduleWatchCharacterStepResultData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d3:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0091;
									case 1:
										return current;
									}
									current = enumerator.Current;
									if (current.ScheduleType == scheduleType)
									{
										num = 1;
										continue;
									}
									goto IL_00d3;
									continue;
									end_IL_0091:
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
					IL_0076:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		public static (CultivationScheduleWatchCharacterResultData result, int prevIndex, int nextIndex) GetPairedScheduleWatchCharacterResults(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 3;
			CultivationScheduleWatchCharacterResultData cultivationScheduleWatchCharacterResultData = default;
			object obj = default;
			List<CultivationScheduleWatchCharacterStepResultData> list = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationScheduleWatchCharacterResultData = CultivationScheduleComponentSystem.GetScheduleWatchCharacterResult((CultivationScheduleComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)characterIP));
					obj = cultivationScheduleWatchCharacterResultData?.StepResults;
					num = 5;
					break;
				case 6:
					num = ((list[num3].ScheduleType != scheduleType) ? 8 : 0);
					break;
				case 0:
					num2 = num3;
					goto IL_00b4;
				case 8:
					num3 += 1;
					goto IL_0097;
				case 2:
					return (result: null, prevIndex: -1, nextIndex: -1);
				case 9:
					if (num3 >= list.Count)
					{
						goto IL_00b4;
					}
					num = 6;
					break;
				case 1:
					num = ((num2 != -1) ? 10 : 7);
					break;
				case 4:
					num2 = -1;
					num3 = 0;
					goto IL_0097;
				case 5:
					list = (List<CultivationScheduleWatchCharacterStepResultData>)obj;
					num = ((list != null) ? 4 : 2);
					break;
				case 7:
					return (result: null, prevIndex: -1, nextIndex: -1);
				case 10:
					{
						return (result: cultivationScheduleWatchCharacterResultData, prevIndex: ExprUtility.Subtract((num2), (ExprUtility.Xor((-2097817526), (-2097817525)))), nextIndex: num2);
					}
					IL_0097:
					num = 9;
					break;
					IL_00b4:
					num = 1;
					break;
				}
			}
		}

		public static bool IsCharacterScheduleGreatSuccess(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 1;
			CultivationScheduleWatchCharacterStepResultData cultivationScheduleWatchCharacterStepResultData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return cultivationScheduleWatchCharacterStepResultData.GreatSuccess;
				}
				cultivationScheduleWatchCharacterStepResultData = CultivationScheduleComponentSystem.GetScheduleWatchCharacterStepResult((CultivationScheduleComponent)(self), (cfg.ip_character.IPCharacterEnum)((int)characterIP), (cfg.Cultivation.ECharacterScheduleType)((int)scheduleType));
				num = ((cultivationScheduleWatchCharacterStepResultData == null) ? 2 : 0);
			}
		}

		public static void ClearDaySettlementResult(this CultivationScheduleComponent self)
		{
			self.DaySettlementResult = null;
		}

		public static CultivationDaySettlementStepResultData GetDaySettlementOriginResult(this CultivationScheduleComponent self)
		{
			int num = 0;
			CultivationDaySettlementResultData cultivationDaySettlementResultData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return null;
				case 2:
					return cultivationDaySettlementResultData.OriginResult;
				}
				CultivationDaySettlementResultData daySettlementResult = self.DaySettlementResult;
				if (daySettlementResult == null)
				{
					cultivationDaySettlementResultData = daySettlementResult;
					num = 1;
				}
				else
				{
					cultivationDaySettlementResultData = daySettlementResult;
					num = 2;
				}
			}
		}

		public static CultivationDaySettlementStepResultData GetDaySettlementFinalResult(this CultivationScheduleComponent self)
		{
			int num = 0;
			CultivationDaySettlementResultData cultivationDaySettlementResultData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 1:
					return cultivationDaySettlementResultData.FinalResult;
				}
				CultivationDaySettlementResultData daySettlementResult = self.DaySettlementResult;
				if (daySettlementResult == null)
				{
					cultivationDaySettlementResultData = daySettlementResult;
					num = 2;
				}
				else
				{
					cultivationDaySettlementResultData = daySettlementResult;
					num = 1;
				}
			}
		}

		public static void ClearNightHealingResult(this CultivationScheduleComponent self)
		{
			self.NightHealingResult = null;
		}

		public static CultivationNightHealingResultData GetNightHealingResult(this CultivationScheduleComponent self)
		{
			return self.NightHealingResult;
		}

		public static void SetScheduleWatchingCharacterIP(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			self.ScheduleWatchingCharacterIP = characterIP;
		}

		public static cfg.ip_character.IPCharacterEnum GetScheduleWatchingCharacterIP(this CultivationScheduleComponent self)
		{
			return self.ScheduleWatchingCharacterIP;
		}

		public static void SetInvestigateFlag(this CultivationScheduleComponent self, bool investigate)
		{
			int num = 1;
			CultivationScheduleComponent cultivationScheduleComponent3 = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			int investigateFlag = default;
			while (true)
			{
				CultivationScheduleComponent cultivationScheduleComponent2;
				int num2;
				switch (num)
				{
				case 0:
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 2:
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					num2 = 1;
					goto IL_0063;
				case 3:
					{
						cultivationScheduleComponent.InvestigateFlag = investigateFlag;
						return;
					}
					IL_0063:
					investigateFlag = num2;
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 3;
					continue;
				}
				if (!investigate)
				{
					cultivationScheduleComponent3 = self;
					num = 0;
				}
				else
				{
					cultivationScheduleComponent3 = self;
					num = 2;
				}
			}
		}

		public static int GetInvestigateFlag(this CultivationScheduleComponent self)
		{
			return self.InvestigateFlag;
		}

		public static bool DoInvestigate(this CultivationScheduleComponent self)
		{
			return (uint)((CultivationScheduleComponent)(self)).GetInvestigateFlag() > (uint)ExprUtility.Multiply((-1691519837), (0));
		}

		public static void SetRequestAssistFlag(this CultivationScheduleComponent self, bool assist)
		{
			int num = 3;
			CultivationScheduleComponent cultivationScheduleComponent3 = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
			int requestAssistFlag = default;
			while (true)
			{
				CultivationScheduleComponent cultivationScheduleComponent2;
				int num2;
				switch (num)
				{
				case 1:
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					num2 = 1;
					goto IL_0063;
				case 2:
					cultivationScheduleComponent2 = cultivationScheduleComponent3;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0063;
				case 0:
					{
						cultivationScheduleComponent.RequestAssistFlag = (EnumCultivateMercenaryStatus)requestAssistFlag;
						return;
					}
					IL_0063:
					requestAssistFlag = num2;
					cultivationScheduleComponent = cultivationScheduleComponent2;
					num = 0;
					continue;
				}
				if (!assist)
				{
					cultivationScheduleComponent3 = self;
					num = 2;
				}
				else
				{
					cultivationScheduleComponent3 = self;
					num = 1;
				}
			}
		}

		public static int GetRequestAssistFlag(this CultivationScheduleComponent self)
		{
			return (int)self.RequestAssistFlag;
		}

		public static bool DoRequestAssist(this CultivationScheduleComponent self)
		{
			return ((CultivationScheduleComponent)(self)).GetRequestAssistFlag() == (1);
		}

		public static void SetNightHealingCharacterIP(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			self.NightHealingCharacterIP = characterIP;
		}

		public static cfg.ip_character.IPCharacterEnum GetNightHealingCharacterIP(this CultivationScheduleComponent self)
		{
			return self.NightHealingCharacterIP;
		}

		public static void SetLiveGuestCharacterIP(this CultivationScheduleComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			self.LiveGuestCharacterIP = characterIP;
		}

		public static cfg.ip_character.IPCharacterEnum GetLiveGuestCharacterIP(this CultivationScheduleComponent self)
		{
			return self.LiveGuestCharacterIP;
		}

		public static void SetHasAssistCharacterFlag(this CultivationScheduleComponent self, bool hasAssistCharacter)
		{
			self.HasAnyAssistCharacters = hasAssistCharacter;
		}

		public static bool GetHasAssistCharacterFlag(this CultivationScheduleComponent self)
		{
			return self.HasAnyAssistCharacters;
		}

		public static bool GetHasNightMeetingFlag(this CultivationScheduleComponent self)
		{
			return self.HasNightMeetingFlag;
		}

		public static void SetNightMeetingFlag(this CultivationScheduleComponent self, bool nightMeeting)
		{
			self.NightMeetingFlag = nightMeeting;
		}

		public static bool GetNightMeetingFlag(this CultivationScheduleComponent self)
		{
			return self.NightMeetingFlag;
		}

		public static void SetNightBattleInstanceID(this CultivationScheduleComponent self, int instanceID)
		{
			self.SelectedNightBattleInstanceID = instanceID;
		}

		public static int GetNightBattleInstanceID(this CultivationScheduleComponent self)
		{
			return self.SelectedNightBattleInstanceID;
		}

		public static bool HasNightBattleOption(this CultivationScheduleComponent self)
		{
			int num = 0;
			CultivationNightBattleData cultivationNightBattleData = default;
			List<CultivationNightBattleOptionData> list = default;
			int? num3 = default;
			while (true)
			{
				int? num5;
				switch (num)
				{
				case 3:
					num5 = null;
					goto IL_009e;
				default:
				{
					CultivationNightBattleData nightBattleData = self.NightBattleData;
					if (nightBattleData == null)
					{
						cultivationNightBattleData = nightBattleData;
						num = 5;
					}
					else
					{
						cultivationNightBattleData = nightBattleData;
						num = 1;
					}
					break;
				}
				case 4:
					num5 = list.Count;
					goto IL_009e;
				case 1:
				{
					List<CultivationNightBattleOptionData> nightBattleOptions = cultivationNightBattleData.NightBattleOptions;
					if (nightBattleOptions == null)
					{
						list = nightBattleOptions;
						num = 3;
					}
					else
					{
						list = nightBattleOptions;
						num = 4;
					}
					break;
				}
				case 5:
					return (byte)(0) != 0;
				case 2:
					{
						int? num2 = num3;
						int num4 = ExprUtility.Multiply((-1691519837), (0));
						return (byte)ExprUtility.And(((num2.GetValueOrDefault() > num4) ? 1 : 0), (num2.HasValue ? 1 : 0)) != 0;
					}
					IL_009e:
					num3 = num5;
					num = 2;
					break;
				}
			}
		}

		public static bool HasVisibleNightBattleOption(this CultivationScheduleComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((CultivationScheduleComponent)(self)).HasNightBattleOption())
					{
						goto IL_0030;
					}
					break;
				case 0:
				{
					List<CultivationNightBattleOptionData>.Enumerator enumerator = self.NightBattleData.NightBattleOptions.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0098:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									return (byte)(1) != 0;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									goto end_IL_0051;
								}
								if (enumerator.Current.State == EnumZoneCultivateNightBattleState.ECultivateNightBattleStateDefault)
								{
									num = 1;
									continue;
								}
								goto IL_0098;
								continue;
								end_IL_0051:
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
					break;
				}
				}
				break;
				IL_0030:
				num = 0;
			}
			return 0 switch
			{
				_ => (byte)(0) != 0, 
			};
		}

		public static IEnumerable<CultivationNightBattleOptionData> GetAllNightBattleOptions(this CultivationScheduleComponent self)
		{
			return ((CultivationScheduleComponent)(self)).GetNightBattleOption((Func<CultivationNightBattleOptionData, bool>)(null));
		}

		[IteratorStateMachine(typeof(<GetNightBattleOption>d__108))]
		public static IEnumerable<CultivationNightBattleOptionData> GetNightBattleOption(this CultivationScheduleComponent self, Func<CultivationNightBattleOptionData, bool> predicate = null)
		{
			return new <GetNightBattleOption>d__108(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static CultivationNightBattleOptionData GetSelectedNightBattleOption(this CultivationScheduleComponent self)
		{
			int num = 2;
			CultivationNightBattleData cultivationNightBattleData = default;
			List<CultivationNightBattleOptionData> list = default;
			object obj2 = default;
			CultivationNightBattleOptionData current = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				default:
				{
					CultivationNightBattleData nightBattleData = self.NightBattleData;
					if (nightBattleData == null)
					{
						cultivationNightBattleData = nightBattleData;
						num = 1;
					}
					else
					{
						cultivationNightBattleData = nightBattleData;
						num = 0;
					}
					break;
				}
				case 1:
					obj = null;
					goto IL_0070;
				case 0:
					obj = cultivationNightBattleData.NightBattleOptions;
					goto IL_0070;
				case 3:
					list = (List<CultivationNightBattleOptionData>)obj2;
					if (list == null)
					{
						return null;
					}
					num = 4;
					break;
				case 4:
					{
						List<CultivationNightBattleOptionData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00a0:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										return current;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_008b;
									}
									current = enumerator.Current;
									if (current.NightBattleInstanceID == self.SelectedNightBattleInstanceID)
									{
										num = 0;
										continue;
									}
									goto IL_00a0;
									continue;
									end_IL_008b:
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
					IL_0070:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		public static bool GetScriptEndWaitStory(this CultivationScheduleComponent self)
		{
			return self.ScriptEndWaitStory;
		}

		public static void SetScriptEndWaitStory(this CultivationScheduleComponent self, bool waitStory)
		{
			self.ScriptEndWaitStory = waitStory;
		}
	}
}
