namespace VGame.Function
{
	[FriendOf(typeof(CultivationArchiveComponent))]
	public static class CultivationArchiveComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCalendarDateData, int> <>9__17_0;

			internal int <SyncFromCultivateInfo>b__17_0(CultivationCalendarDateData x)
			{
				return x.ScheduleID;
			}
		}

		[CompilerGenerated]
		private sealed class <GetScheduleHistoriesByRange>d__28 : IEnumerable<CultivationScheduleHistoryData>, IEnumerable, IEnumerator<CultivationScheduleHistoryData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationScheduleHistoryData <>2__current;

			private int <>l__initialThreadId;

			private CultivationArchiveComponent self;

			public CultivationArchiveComponent <>3__self;

			private int startScheduleID;

			public int <>3__startScheduleID;

			private int endScheduleID;

			public int <>3__endScheduleID;

			private int <maxIndex>5__2;

			private int <i>5__3;

			CultivationScheduleHistoryData IEnumerator<CultivationScheduleHistoryData>.Current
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
			public <GetScheduleHistoriesByRange>d__28(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				int num3 = default;
				int num2 = default;
				CultivationScheduleHistoryData scheduleHistory = default;
				while (true)
				{
					switch (num)
					{
					case 12:
						return (byte)(0) != 0;
					default:
						num3 = <>1__state;
						num = ((num3 != 0) ? 11 : 5);
						break;
					case 14:
						(num2, <maxIndex>5__2) = CultivationArchiveComponentSystem.GetScheduleHistoryInterval((CultivationArchiveComponent)(self), (startScheduleID), (endScheduleID));
						if (num2 != -1)
						{
							num = 10;
							break;
						}
						goto IL_024a;
					case 11:
						num = ((num3 != ExprUtility.Xor((-2097817526), (-2097817525))) ? 12 : 13);
						break;
					case 9:
						<i>5__3 = num2;
						goto IL_0262;
					case 3:
						scheduleHistory = ((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates))[(<i>5__3)].ScheduleHistory;
						num = ((scheduleHistory == null) ? 6 : 8);
						break;
					case 13:
					{
						<>1__state = -1;
						int num4 = <i>5__3 + ExprUtility.Xor((-2097817526), (-2097817525));
						<i>5__3 = num4;
						goto IL_0262;
					}
					case 5:
						<>1__state = -1;
						num = ((self.CalendarDates != null) ? 14 : 7);
						break;
					case 4:
						num = ((<i>5__3 > <maxIndex>5__2) ? 2 : 3);
						break;
					case 0:
						return (byte)(0) != 0;
					case 8:
						<>2__current = scheduleHistory;
						<>1__state = 1;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 7:
						return (byte)(0) != 0;
					case 10:
						if (<maxIndex>5__2 != -1)
						{
							num = 9;
							break;
						}
						goto IL_024a;
					case 6:
						return (byte)(0) != 0;
					case 2:
						{
							return (byte)(0) != 0;
						}
						IL_0262:
						num = 4;
						break;
						IL_024a:
						num = 0;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationScheduleHistoryData> IEnumerable<CultivationScheduleHistoryData>.GetEnumerator()
			{
				<GetScheduleHistoriesByRange>d__28 obj = default;
								goto __obf_state_26_default;
				__obf_state_26_2:
					<>1__state = 0;
					obj = this;
					goto IL_0037;
				__obf_state_26_default:
					if (<>1__state == -2)
					{
						goto __obf_state_26_0;
					}
					goto IL_0080;
				__obf_state_26_3:
					obj = new <GetScheduleHistoriesByRange>d__28(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0037;
				__obf_state_26_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_26_2;
					}
					goto IL_0080;
				__obf_state_26_1:
					{
						obj.self = <>3__self;
						obj.startScheduleID = <>3__startScheduleID;
						obj.endScheduleID = <>3__endScheduleID;
						return obj;
					}
				IL_0037:
					goto __obf_state_26_1;
				IL_0080:
					goto __obf_state_26_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationScheduleHistoryData>)(this)).GetEnumerator();
			}
		}

		public static KeyedList<CultivationCalendarDateData, int> GetCalendarDates(this CultivationArchiveComponent self)
		{
			return self.CalendarDates;
		}

		public unsafe static CultivationCalendarDateData GetCalendarDate(this CultivationArchiveComponent self, int scheduleID)
		{
			int num = 0;
			CultivationCalendarDateData result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.CalendarDates == null)
					{
						return null;
					}
					break;
				case 1:
					if (!((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates)).TryGetValue((scheduleID), out *(CultivationCalendarDateData*)((UIntPtr)(&result))))
					{
						return null;
					}
					return result;
				}
				num = 1;
			}
		}

		public static int GetTotalCalendarDateCount(this CultivationArchiveComponent self)
		{
			int num = 2;
			KeyedList<CultivationCalendarDateData, int> keyedList = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 0:
					return ((KeyedList<CultivationCalendarDateData, int>)(keyedList)).Count;
				}
				KeyedList<CultivationCalendarDateData, int> calendarDates = self.CalendarDates;
				if (calendarDates == null)
				{
					keyedList = calendarDates;
					num = 1;
				}
				else
				{
					keyedList = calendarDates;
					num = 0;
				}
			}
		}

		public static int GetElapsedCalendarDateCount(this CultivationArchiveComponent self)
		{
			int num = ((CultivationComponent)(((CultivationArchiveComponent)(self)).CultivationComp())).GetScheduleID();
			return ((CultivationArchiveComponent)(self)).GetScheduleDayCount((num));
		}

		public static int GetScheduleDayCount(this CultivationArchiveComponent self, int scheduleID)
		{
			CultivationCalendarDateData cultivationCalendarDateData = default;
						goto __obf_state_27_default;
			__obf_state_27_1:
				cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((scheduleID));
				if (cultivationCalendarDateData == null)
				{
					return -1;
				}
				goto __obf_state_27_2;
			__obf_state_27_default:
				if (self.CalendarDates != null)
				{
					goto __obf_state_27_1;
				}
				return -1;
			__obf_state_27_2:
				return cultivationCalendarDateData.DayCount;


		}

		public static int GetScheduleWeekCount(this CultivationArchiveComponent self, int scheduleID)
		{
			CultivationCalendarDateData cultivationCalendarDateData = default;
						goto __obf_state_28_default;
			__obf_state_28_default:
				if (self.CalendarDates != null)
				{
					goto __obf_state_28_1;
				}
				return -1;
			__obf_state_28_1:
				cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((scheduleID));
				if (cultivationCalendarDateData == null)
				{
					return -1;
				}
				goto __obf_state_28_0;
			__obf_state_28_0:
				return cultivationCalendarDateData.WeekCount;


		}

		public static bool IsFirstCalendarDate(this CultivationArchiveComponent self)
		{
			KeyedList<CultivationCalendarDateData, int> calendarDates = default;
						goto __obf_state_29_default;
			__obf_state_29_3:
				if (((KeyedList<CultivationCalendarDateData, int>)(calendarDates)).Count == 0)
				{
					goto IL_0066;
				}
				goto __obf_state_29_0;
			__obf_state_29_default:
				calendarDates = self.CalendarDates;
				if (calendarDates != null)
				{
					goto __obf_state_29_3;
				}
				goto IL_0066;
			__obf_state_29_2:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_29_0:
				{
					CultivationComponent cultivationComponent = ((CultivationArchiveComponent)(self)).CultivationComp();
					return ((KeyedList<CultivationCalendarDateData, int>)(calendarDates))[(0)].ScheduleID == ((CultivationComponent)(cultivationComponent)).GetScheduleID();
				}
			IL_0066:
				goto __obf_state_29_2;


		}

		public static bool IsLastCalendarDate(this CultivationArchiveComponent self)
		{
			KeyedList<CultivationCalendarDateData, int> calendarDates = default;
						goto __obf_state_30_default;
			__obf_state_30_default:
				calendarDates = self.CalendarDates;
				if (calendarDates != null)
				{
					goto __obf_state_30_2;
				}
				goto IL_0046;
			__obf_state_30_0:
				return (byte)(0) != 0;
			__obf_state_30_2:
				if (((KeyedList<CultivationCalendarDateData, int>)(calendarDates)).Count != 0)
				{
					goto __obf_state_30_3;
				}
				goto IL_0046;
			__obf_state_30_3:
				{
					CultivationComponent cultivationComponent = ((CultivationArchiveComponent)(self)).CultivationComp();
					KeyedList<CultivationCalendarDateData, int> keyedList = calendarDates;
					return ((KeyedList<CultivationCalendarDateData, int>)(keyedList))[(((KeyedList<CultivationCalendarDateData, int>)(keyedList)).Count - ExprUtility.Xor((-2097817526), (-2097817525)))].ScheduleID == ((CultivationComponent)(cultivationComponent)).GetScheduleID();
				}
			IL_0046:
				goto __obf_state_30_0;


		}

		public static List<int> GetMatchSchedules(this CultivationArchiveComponent self)
		{
			return self.MatchSchedules;
		}

		public static (CultivationCalendarDateData matchDate, int leftDay) GetNextMatchCalendarDate(this CultivationArchiveComponent self)
		{
			int num = 9;
			int num2 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			CultivationCalendarDateData cultivationCalendarDateData2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					int num3 = self.MatchSchedules[num2];
					cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((num3));
					num = ((cultivationCalendarDateData != null) ? 8 : 4);
					break;
				}
				case 3:
					num2 = cultivationCalendarDateData2.WeekCount - (1);
					if (self.MatchSchedules != null)
					{
						num = 7;
						break;
					}
					goto IL_00f3;
				case 4:
					return (matchDate: null, leftDay: -1);
				default:
				{
					int num4 = ((CultivationComponent)(((CultivationArchiveComponent)(self)).CultivationComp())).GetScheduleID();
					cultivationCalendarDateData2 = ((CultivationArchiveComponent)(self)).GetCalendarDate((num4));
					num = ((cultivationCalendarDateData2 == null) ? 10 : 6);
					break;
				}
				case 5:
					return (matchDate: null, leftDay: -1);
				case 2:
					if (num2 < self.MatchSchedules.Count)
					{
						num = 0;
						break;
					}
					goto IL_00f3;
				case 10:
					return (matchDate: null, leftDay: -1);
				case 6:
					num = ((!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)cultivationCalendarDateData2.ScheduleType))) ? 3 : 1);
					break;
				case 7:
					if (num2 >= 0)
					{
						num = 2;
						break;
					}
					goto IL_00f3;
				case 1:
					return (matchDate: cultivationCalendarDateData2, leftDay: ExprUtility.Multiply((-1691519837), (0)));
				case 8:
					{
						return (matchDate: cultivationCalendarDateData, leftDay: cultivationCalendarDateData.DayCount - cultivationCalendarDateData2.DayCount);
					}
					IL_00f3:
					num = 5;
					break;
				}
			}
		}

		public static CultivationCalendarDateData GetLastMatchCalendarDate(this CultivationArchiveComponent self)
		{
			int num = 4;
			int num3 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						continue;
					}
					goto IL_0040;
				case 3:
					if (num3 >= self.MatchSchedules.Count)
					{
						goto IL_0040;
					}
					num = 2;
					continue;
				case 0:
					num3 = ExprUtility.Subtract((cultivationCalendarDateData.WeekCount), (ExprUtility.Xor((-2097817526), (-2097817525)))) - ExprUtility.Xor((-2097817526), (-2097817525));
					if (self.MatchSchedules != null)
					{
						num = 1;
						continue;
					}
					goto IL_0040;
				case 2:
					{
						int num2 = self.MatchSchedules[num3];
						return ((CultivationArchiveComponent)(self)).GetCalendarDate((num2));
					}
					IL_0040:
					return null;
				}
				int num4 = ((CultivationComponent)(((CultivationArchiveComponent)(self)).CultivationComp())).GetScheduleID();
				cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((num4));
				if (cultivationCalendarDateData == null)
				{
					return null;
				}
				num = 0;
			}
		}

		public static bool IsLastPointsMatchDay(this CultivationArchiveComponent self)
		{
			int num = 8;
			int weekCount = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (weekCount >= 0)
					{
						num = 1;
						break;
					}
					goto IL_0090;
				case 6:
				{
					int num3 = ((CultivationComponent)(((CultivationArchiveComponent)(self)).CultivationComp())).GetScheduleID();
					cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((num3));
					num = ((cultivationCalendarDateData == null) ? 3 : 7);
					break;
				}
				case 3:
					return (byte)(0) != 0;
				default:
				{
					CultivationCalendarDateData item = ((CultivationArchiveComponent)(self)).GetNextMatchCalendarDate().Item1;
					num = ((item.ScheduleType == (cfg.Cultivation.EScheduleType)(1)) ? 0 : 6);
					break;
				}
				case 7:
					weekCount = cultivationCalendarDateData.WeekCount;
					if (self.MatchSchedules != null)
					{
						num = 5;
						break;
					}
					goto IL_0090;
				case 0:
					return (byte)(0) != 0;
				case 1:
					if (weekCount < self.MatchSchedules.Count)
					{
						num = 4;
						break;
					}
					goto IL_0090;
				case 2:
					return (byte)(0) != 0;
				case 4:
					{
						int num2 = self.MatchSchedules[weekCount];
						return ((CultivationArchiveComponent)(self)).GetCalendarDate((num2)).ScheduleType == (cfg.Cultivation.EScheduleType)(1);
					}
					IL_0090:
					num = 2;
					break;
				}
			}
		}

		public static int GetRemainFriendMatchDayCount(this CultivationArchiveComponent self)
		{
			int num = 3;
			int num2 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			CultivationCalendarDateData item = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= self.MatchSchedules.Count)
					{
						break;
					}
					num = 1;
					continue;
				case 4:
					return 0;
				case 8:
					if (self.MatchSchedules != null)
					{
						num = 5;
						continue;
					}
					goto IL_004d;
				case 2:
					if (num2 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 0;
						continue;
					}
					break;
				case 6:
					if (cultivationCalendarDateData.ScheduleType == (cfg.Cultivation.EScheduleType)3)
					{
						num = 7;
						continue;
					}
					break;
				default:
					item = ((CultivationArchiveComponent)(self)).GetNextMatchCalendarDate().Item1;
					if (item != null)
					{
						num = 8;
						continue;
					}
					goto IL_004d;
				case 5:
					num3 = 0;
					num2 = item.WeekCount - (1);
					goto IL_00c4;
				case 7:
					num3 += 1;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00c4;
				case 1:
					{
						cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((self.MatchSchedules[num2]));
						if (cultivationCalendarDateData != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_00c4:
					num = 2;
					continue;
					IL_004d:
					num = 4;
					continue;
				}
				break;
			}
			return num3;
		}

		public static bool IsAllMatchConditionAchieved(this CultivationArchiveComponent self)
		{
			int num = 4;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			List<CultivationMatchConditionData> list = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					obj2 = cultivationCalendarDateData.MatchConditions;
					goto IL_0099;
				default:
				{
					CultivationCalendarDateData item = ((CultivationArchiveComponent)(self)).GetNextMatchCalendarDate().Item1;
					if (item == null)
					{
						cultivationCalendarDateData = item;
						num = 0;
					}
					else
					{
						cultivationCalendarDateData = item;
						num = 2;
					}
					break;
				}
				case 0:
					obj2 = null;
					goto IL_0099;
				case 3:
					list = (List<CultivationMatchConditionData>)obj;
					num = ((list != null) ? 5 : 1);
					break;
				case 5:
					{
						List<CultivationMatchConditionData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0107:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										return (byte)(0) != 0;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_00b5;
									}
									if (!enumerator.Current.IsAchieved)
									{
										num = 1;
										continue;
									}
									goto IL_0107;
									continue;
									end_IL_00b5:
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
						return 0 switch
						{
							_ => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, 
						};
					}
					IL_0099:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		public static bool IsAnyMatchConditionAchieved(this CultivationArchiveComponent self)
		{
			int num = 0;
			List<CultivationMatchConditionData> list = default;
			object obj = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 1:
					obj2 = null;
					goto IL_008d;
				case 2:
					list = (List<CultivationMatchConditionData>)obj;
					num = ((list != null) ? 4 : 5);
					break;
				case 3:
					obj2 = cultivationCalendarDateData.MatchConditions;
					goto IL_008d;
				default:
				{
					CultivationCalendarDateData item = ((CultivationArchiveComponent)(self)).GetNextMatchCalendarDate().Item1;
					if (item == null)
					{
						cultivationCalendarDateData = item;
						num = 1;
					}
					else
					{
						cultivationCalendarDateData = item;
						num = 3;
					}
					break;
				}
				case 4:
					{
						List<CultivationMatchConditionData>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00bd:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										return (byte)(1) != 0;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00a9;
										}
										num = 1;
										continue;
									}
									if (enumerator.Current.IsAchieved)
									{
										num = 2;
										continue;
									}
									goto IL_00bd;
									continue;
									end_IL_00a9:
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_008d:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		internal static void SetMatchData(this CultivationArchiveComponent self, Dictionary<int, List<CultivationMatchConditionData>> allConditions)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, List<CultivationMatchConditionData>>.Enumerator enumerator = allConditions.GetEnumerator();
				try
				{
					List<CultivationMatchConditionData> matchConditions = default;
					CultivationCalendarDateData cultivationCalendarDateData = default;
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
							default:
							{
								int num3;
								(num3, matchConditions) = enumerator.Current;
								cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((num3));
								if (cultivationCalendarDateData != null)
								{
									num = 2;
									continue;
								}
								break;
							}
							case 2:
								cultivationCalendarDateData.MatchConditions = matchConditions;
								break;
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

		public static int GetLastScheduleID(this CultivationArchiveComponent self, int scheduleID)
		{
			int num2 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
						goto __obf_state_31_default;
			__obf_state_31_1:
				num2 = ((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates)).IndexOf((CultivationCalendarDateData)(cultivationCalendarDateData));
				if (num2 - (1) >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_31_0;
				}
				return -1;
			__obf_state_31_default:
				cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((scheduleID));
				if (cultivationCalendarDateData != null)
				{
					goto __obf_state_31_1;
				}
				return -1;
			__obf_state_31_0:
				return ((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates))[(ExprUtility.Subtract((num2), (1)))].ScheduleID;


		}

		internal unsafe static void SyncFromCultivateInfo(this CultivationArchiveComponent self, ZoneCultivateInfo info)
		{
			int num = 0;
			Func<CultivationCalendarDateData, int> func2 = default;
			Func<ZoneCultivateCalendarInfoItem, CultivationCalendarDateData> func = default;
			RepeatedField<ZoneCultivateCalendarInfoItem> repeatedField = default;
			CultivationArchiveComponent cultivationArchiveComponent = default;
			CultivationCalendarDateData current = default;
			while (true)
			{
				CultivationArchiveComponent cultivationArchiveComponent2;
				RepeatedField<ZoneCultivateCalendarInfoItem> repeatedField2;
				Func<ZoneCultivateCalendarInfoItem, CultivationCalendarDateData> func4;
				Func<CultivationCalendarDateData, int> func3;
				switch (num)
				{
				default:
					cultivationArchiveComponent2 = self;
					repeatedField2 = ((ZoneCultivateInfo)(info)).CalendarInfoList;
					func4 = GetCalendarDateDataFromServer;
					func3 = <>c.<>9__17_0;
					if (func3 == null)
					{
						func2 = func3;
						func = func4;
						repeatedField = repeatedField2;
						cultivationArchiveComponent = cultivationArchiveComponent2;
						num = 3;
						continue;
					}
					goto IL_00c5;
				case 3:
					cultivationArchiveComponent2 = cultivationArchiveComponent;
					repeatedField2 = repeatedField;
					func4 = func;
					func3 = (<>c.<>9__17_0 = (CultivationCalendarDateData x) => x.ScheduleID);
					goto IL_00c5;
				case 2:
					cultivationArchiveComponent.CalendarDates = ServerDataConverter.ToKeyedList((IEnumerable<ZoneCultivateCalendarInfoItem>)(repeatedField), (Func<ZoneCultivateCalendarInfoItem, CultivationCalendarDateData>)(func), (Func<CultivationCalendarDateData, int>)(func2));
					self.MatchSchedules = new List<int>();
					if (((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates)).Count != 0)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						int num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						int num3 = 1;
						using (IEnumerator<CultivationCalendarDateData> enumerator = ((IEnumerable<CultivationCalendarDateData>)self.CalendarDates).GetEnumerator())
						{
							while (true)
							{
								IL_0147:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 2:
										self.MatchSchedules.Add(current.ScheduleID);
										num3 += 1;
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_010f;
									default:
										current = enumerator.Current;
										current.DayCount = num2;
										current.WeekCount = num3;
										num2 += ExprUtility.Xor((-2097817526), (-2097817525));
										if (CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)current.ScheduleType)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_0147;
									continue;
									end_IL_010f:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_00c5:
					func2 = func3;
					func = func4;
					repeatedField = repeatedField2;
					cultivationArchiveComponent = cultivationArchiveComponent2;
					num = 2;
					continue;
				}
				break;
			}
			num = 1;
			ZoneCultivateScheduleHistoryInfo current2 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ZoneCultivateInfo)(info)).HistoryInfo != null)
					{
						break;
					}
					return;
				case 0:
				{
					using IEnumerator<ZoneCultivateScheduleHistoryInfo> enumerator2 = ((ZoneCultivateHistoryInfo)(((ZoneCultivateInfo)(info)).HistoryInfo)).ScheduleHistoryList.GetEnumerator();
					while (true)
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								current2 = enumerator2.Current;
								if (((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates)).TryGetValue((((ZoneCultivateScheduleHistoryInfo)(current2)).ScheduleId), out *(CultivationCalendarDateData*)((UIntPtr)(&cultivationCalendarDateData))))
								{
									num = 0;
									continue;
								}
								break;
							case 0:
								cultivationCalendarDateData.ScheduleHistory = CultivationArchiveComponentSystem.GetCultivationScheduleHistoryDataFromServer((ZoneCultivateScheduleHistoryInfo)(current2));
								break;
							case 1:
								if (enumerator2.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							}
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		private static CultivationCalendarDateData GetCalendarDateDataFromServer(ZoneCultivateCalendarInfoItem info)
		{
			return new CultivationCalendarDateData
			{
				ScheduleID = ((ZoneCultivateCalendarInfoItem)(info)).ScheduleId,
				ScheduleType = (cfg.Cultivation.EScheduleType)((ZoneCultivateCalendarInfoItem)(info)).Type,
				WeatherID = ((ZoneCultivateCalendarInfoItem)(info)).Weather,
				FestivalID = ((ZoneCultivateCalendarInfoItem)(info)).Festival,
				DiaryTextID = ((ZoneCultivateCalendarInfoItem)(info)).DiaryId,
				MatchConditions = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCompetitionTaskInfo>)(((ZoneCultivateCalendarInfoItem)(info)).TaskList), (Func<ZoneCultivateCompetitionTaskInfo, CultivationMatchConditionData>)(new Func<ZoneCultivateCompetitionTaskInfo, CultivationMatchConditionData>(GetMatchConditionDataFromServer))),
				ScheduleHistory = null
			};
		}

		internal static CultivationMatchConditionData GetMatchConditionDataFromServer(ZoneCultivateCompetitionTaskInfo info)
		{
			return new CultivationMatchConditionData
			{
				Detail = ((ZoneCultivateCompetitionTaskInfo)(info)).Description,
				IsAchieved = ((uint)((ZoneCultivateCompetitionTaskInfo)(info)).Complete > (uint)ExprUtility.Multiply((-1691519837), (0)))
			};
		}

		private static CultivationScheduleHistoryData GetCultivationScheduleHistoryDataFromServer(ZoneCultivateScheduleHistoryInfo info)
		{
			return new CultivationScheduleHistoryData
			{
				CharacterScheduleHistories = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCharacterScheduleHistoryInfo>)(((ZoneCultivateScheduleHistoryInfo)(info)).ScheduleCharacterHistoryList), (Func<ZoneCultivateCharacterScheduleHistoryInfo, CultivationCharacterScheduleHistoryData>)(new Func<ZoneCultivateCharacterScheduleHistoryInfo, CultivationCharacterScheduleHistoryData>(GetCharacterScheduleHistoryDataFromServer))),
				CharacterMatchHistories = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCharacterMatchHistoryInfo>)(((ZoneCultivateScheduleHistoryInfo)(info)).MatchCharacterHistoryList), (Func<ZoneCultivateCharacterMatchHistoryInfo, CultivationCharacterMatchHistoryData>)(new Func<ZoneCultivateCharacterMatchHistoryInfo, CultivationCharacterMatchHistoryData>(GetCultivationCharacterMatchHistoryDataFromServer))),
				ScheduleWatchingCharacter = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateScheduleHistoryInfo)(info)).WatchingIpid,
				NightHealingCharacter = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateScheduleHistoryInfo)(info)).NightHealthIpid,
				DungeonID = ((ZoneCultivateScheduleHistoryInfo)(info)).DungeonId,
				MatchResult = (EnumFightResult)((ZoneCultivateScheduleHistoryInfo)(info)).MatchResult,
				ScoreDelta = ((ZoneCultivateScheduleHistoryInfo)(info)).ScoreDelta
			};
		}

		private static CultivationCharacterScheduleHistoryData GetCharacterScheduleHistoryDataFromServer(ZoneCultivateCharacterScheduleHistoryInfo info)
		{
			if (info == null)
			{
				return null;
			}
			return 0 switch
			{
				_ => new CultivationCharacterScheduleHistoryData
				{
					CharacterIP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateCharacterScheduleHistoryInfo)(info)).IpId,
					StoryCharacterID = ((ZoneCultivateCharacterScheduleHistoryInfo)(info)).StoryCharacterId,
					ArrangeHistories = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCharacterArrangeHistoryInfo>)(((ZoneCultivateCharacterScheduleHistoryInfo)(info)).ArrangeHistoryList), (Func<ZoneCultivateCharacterArrangeHistoryInfo, CultivationCharacterArrangeHistoryData>)(new Func<ZoneCultivateCharacterArrangeHistoryInfo, CultivationCharacterArrangeHistoryData>(GetCharacterArrangeHistoryDataFromServer))),
					IsLiveHost = ((uint)((ZoneCultivateCharacterScheduleHistoryInfo)(info)).IsLiveHost > (uint)(0))
				}, 
			};
		}

		private static CultivationCharacterArrangeHistoryData GetCharacterArrangeHistoryDataFromServer(ZoneCultivateCharacterArrangeHistoryInfo info)
		{
			return new CultivationCharacterArrangeHistoryData
			{
				ScheduleType = (cfg.Cultivation.ECharacterScheduleType)((ZoneCultivateCharacterArrangeHistoryInfo)(info)).ScheduleType,
				ScheduleSubType = ((ZoneCultivateCharacterArrangeHistoryInfo)(info)).ScheduleSubtype,
				ScheduleID = ((ZoneCultivateCharacterArrangeHistoryInfo)(info)).ScheduleId
			};
		}

		private static CultivationCharacterMatchHistoryData GetCultivationCharacterMatchHistoryDataFromServer(ZoneCultivateCharacterMatchHistoryInfo info)
		{
			if (info != null)
			{
				return 0 switch
				{
					_ => new CultivationCharacterMatchHistoryData
					{
						CharacterIP = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateCharacterMatchHistoryInfo)(info)).IpId,
						BattleCharacterID = ((ZoneCultivateCharacterMatchHistoryInfo)(info)).BattleVtypeId,
						BattleStyleID = ((ZoneCultivateCharacterMatchHistoryInfo)(info)).BattleStyleId,
						TeamPosition = ((ZoneCultivateCharacterMatchHistoryInfo)(info)).TeamPosition,
						IsOnStage = ((uint)((ZoneCultivateCharacterMatchHistoryInfo)(info)).OnStage > (uint)(0)),
						Score = ((ZoneCultivateCharacterMatchHistoryInfo)(info)).Score,
						IsMVP = ((uint)((ZoneCultivateCharacterMatchHistoryInfo)(info)).IsMvp > (uint)ExprUtility.Multiply((-1691519837), (0)))
					}, 
				};
			}
			return null;
		}

		public static void RecordCharacterScheduleHistory(this CultivationArchiveComponent self)
		{
			int num = 2;
			CultivationComponent cultivationComponent = default;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			CultivationCharacterData current = default;
			List<CultivationCharacterArrangeHistoryData> list2 = default;
			IScheduleDetailData scheduleDetailData = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationComponent = ((CultivationArchiveComponent)(self)).CultivationComp();
					if (CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType())))
					{
						return;
					}
					num = 0;
					break;
				case 0:
					cultivationScheduleHistoryData = ((CultivationArchiveComponent)(self)).GetOrAddScheduleHistory();
					if (cultivationScheduleHistoryData == null)
					{
						return;
					}
					num = 1;
					break;
				case 1:
				{
					CultivationScriptComponent cultivationScriptComponent = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					List<CultivationCharacterScheduleHistoryData> list = new List<CultivationCharacterScheduleHistoryData>();
					using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
					{
						while (true)
						{
							IL_020e:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										goto end_IL_01bb;
									}
									switch (0)
									{
									}
									current = enumerator.Current;
									list2 = new List<CultivationCharacterArrangeHistoryData>();
									using (IEnumerator<(cfg.Cultivation.ECharacterScheduleType, int)> enumerator2 = ((CultivationCharacterData)(current)).GetArrangedSchedules().GetEnumerator())
									{
										while (true)
										{
											IL_0153:
											num = 2;
											while (true)
											{
												switch (num)
												{
												default:
												{
													(cfg.Cultivation.ECharacterScheduleType, int) current2 = enumerator2.Current;
													cfg.Cultivation.ECharacterScheduleType item = current2.Item1;
													int item2 = current2.Item2;
													scheduleDetailData = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetSchedule((cfg.Cultivation.ECharacterScheduleType)((int)item), (item2));
													if (scheduleDetailData != null)
													{
														num = 0;
														continue;
													}
													break;
												}
												case 2:
													if (enumerator2.MoveNext())
													{
														num = 1;
														continue;
													}
													goto end_IL_00f4;
												case 0:
													list2.Add(new CultivationCharacterArrangeHistoryData
													{
														ScheduleType = ((IScheduleDetailData)(scheduleDetailData)).ScheduleType,
														ScheduleSubType = ((IScheduleDetailData)(scheduleDetailData)).ScheduleSubType,
														ScheduleID = ((IScheduleDetailData)(scheduleDetailData)).ScheduleID
													});
													break;
												}
												goto IL_0153;
												continue;
												end_IL_00f4:
												break;
											}
											break;
										}
									}
									num = 1;
									continue;
								}
								}
								list.Add(new CultivationCharacterScheduleHistoryData
								{
									CharacterIP = current.IP,
									StoryCharacterID = current.StoryCharacterID,
									ArrangeHistories = list2,
									IsLiveHost = ((CultivationCharacterData)(current)).GetLiveHostFlag()
								});
								goto IL_020e;
								continue;
								end_IL_01bb:
								break;
							}
							break;
						}
					}
					switch (0)
					{
					}
					cultivationScheduleHistoryData.CharacterScheduleHistories = list;
					cultivationScheduleHistoryData.ScheduleWatchingCharacter = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduleWatchingCharacterIP();
					return;
				}
				}
			}
		}

		public static void RecordCharacterHealingHistory(this CultivationArchiveComponent self)
		{
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			CultivationComponent cultivationComponent = default;
						goto __obf_state_32_default;
			__obf_state_32_2:
				cultivationScheduleHistoryData = ((CultivationArchiveComponent)(self)).GetOrAddScheduleHistory();
				if (cultivationScheduleHistoryData == null)
				{
					return;
				}
				goto __obf_state_32_1;
			__obf_state_32_default:
				cultivationComponent = ((CultivationArchiveComponent)(self)).CultivationComp();
				if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType())))
				{
					goto __obf_state_32_2;
				}
				return;
			__obf_state_32_1:
				{
					CultivationScheduleComponent cultivationScheduleComponent = ((CultivationComponent)(cultivationComponent)).ScheduleComp();
					cultivationScheduleHistoryData.NightHealingCharacter = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetNightHealingCharacterIP();
					return;
				}


		}

		public static void RecordCharacterMatchHistory(this CultivationArchiveComponent self, int dungeonID, EnumFightResult matchResult, IReadOnlyList<ZoneCultivateCharacterMatchHistoryInfo> characterHistories, int scoreDelta)
		{
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
						goto __obf_state_33_default;
			__obf_state_33_default:
				if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(((CultivationArchiveComponent)(self)).CultivationComp())).GetScheduleType())))
				{
					return;
				}
				goto __obf_state_33_2;
			__obf_state_33_2:
				cultivationScheduleHistoryData = ((CultivationArchiveComponent)(self)).GetOrAddScheduleHistory();
				if (cultivationScheduleHistoryData != null)
				{
					goto __obf_state_33_1;
				}
				return;
			__obf_state_33_1:
				cultivationScheduleHistoryData.CharacterMatchHistories = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCharacterMatchHistoryInfo>)(characterHistories), (Func<ZoneCultivateCharacterMatchHistoryInfo, CultivationCharacterMatchHistoryData>)(new Func<ZoneCultivateCharacterMatchHistoryInfo, CultivationCharacterMatchHistoryData>(GetCultivationCharacterMatchHistoryDataFromServer)));
				cultivationScheduleHistoryData.DungeonID = dungeonID;
				cultivationScheduleHistoryData.MatchResult = matchResult;
				cultivationScheduleHistoryData.ScoreDelta = scoreDelta;
				return;


		}

		public static CultivationScheduleHistoryData GetOrAddScheduleHistory(this CultivationArchiveComponent self)
		{
			int num = 0;
			CultivationCalendarDateData cultivationCalendarDateData2 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					cultivationCalendarDateData2.ScheduleHistory = new CultivationScheduleHistoryData
					{
						CharacterScheduleHistories = new List<CultivationCharacterScheduleHistoryData>(),
						CharacterMatchHistories = new List<CultivationCharacterMatchHistoryData>()
					};
					goto IL_001e;
				case 3:
					cultivationCalendarDateData2 = cultivationCalendarDateData;
					if (cultivationCalendarDateData2.ScheduleHistory == null)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 2:
					{
						return cultivationCalendarDateData.ScheduleHistory;
					}
					IL_001e:
					num = 2;
					continue;
				}
				int num2 = ((CultivationComponent)(((CultivationArchiveComponent)(self)).CultivationComp())).GetScheduleID();
				cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((num2));
				if (cultivationCalendarDateData != null)
				{
					num = 3;
					continue;
				}
				return null;
			}
		}

		[IteratorStateMachine(typeof(<GetScheduleHistoriesByRange>d__28))]
		private static IEnumerable<CultivationScheduleHistoryData> GetScheduleHistoriesByRange(this CultivationArchiveComponent self, int startScheduleID = -1, int endScheduleID = -1)
		{
			return new <GetScheduleHistoriesByRange>d__28(-2)
			{
				<>3__self = self,
				<>3__startScheduleID = startScheduleID,
				<>3__endScheduleID = endScheduleID
			};
		}

		private static (int min, int max) GetScheduleHistoryInterval(this CultivationArchiveComponent self, int startScheduleID = -1, int endScheduleID = -1)
		{
			int num = 9;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num3 == -1)
					{
						num = 8;
						break;
					}
					goto IL_0092;
				case 7:
					if (num2 == -1)
					{
						num = 3;
						break;
					}
					goto IL_011b;
				case 8:
					num3 = ((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates)).Count - (1);
					goto IL_0092;
				case 2:
					return (min: -1, max: -1);
				case 0:
					num2 = num5;
					num3 = num4;
					goto IL_006a;
				case 6:
					num5 = ((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates)).IndexOfKey((startScheduleID));
					num4 = ((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates)).IndexOfKey((endScheduleID));
					num = ((num5 >= num4) ? 5 : 0);
					break;
				default:
					num = ((self.CalendarDates != null) ? 6 : 2);
					break;
				case 5:
					num2 = num4;
					num3 = num5;
					goto IL_006a;
				case 3:
					num2 = 0;
					goto IL_011b;
				case 4:
					{
						return (min: num2, max: num3);
					}
					IL_0092:
					num = 4;
					break;
					IL_011b:
					num = 1;
					break;
					IL_006a:
					num = 7;
					break;
				}
			}
		}

		public static bool IsScheduleInHistoryRange(this CultivationArchiveComponent self, int scheduleID, int startScheduleID = -1, int endScheduleID = -1)
		{
			int num = 0;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				default:
					num = ((self.CalendarDates != null) ? 7 : 9);
					break;
				case 4:
					return ((num2 > num4) ? 1 : 0) == 0;
				case 3:
					(num3, num4) = CultivationArchiveComponentSystem.GetScheduleHistoryInterval((CultivationArchiveComponent)(self), (startScheduleID), (endScheduleID));
					if (num3 != -1)
					{
						num = 8;
						break;
					}
					goto IL_00e5;
				case 8:
					if (num4 == -1)
					{
						goto IL_00e5;
					}
					num = 2;
					break;
				case 6:
					return (byte)(0) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((num3 <= num2) ? 4 : 5);
					break;
				case 7:
					num2 = ((KeyedList<CultivationCalendarDateData, int>)(self.CalendarDates)).IndexOfKey((scheduleID));
					num = ((num2 != -1) ? 3 : 1);
					break;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_00e5:
					num = 6;
					break;
				}
			}
		}

		public static CultivationScheduleHistoryData GetMatchScheduleHistoryByDungeonID(this CultivationArchiveComponent self, int dungeonID)
		{
			int num = 1;
			CultivationCalendarDateData cultivationCalendarDateData2 = default;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.CalendarDates != null)
					{
						num = 2;
						break;
					}
					goto IL_0038;
				case 2:
					if (self.MatchSchedules == null)
					{
						goto IL_0038;
					}
					num = 0;
					break;
				case 0:
					{
						List<int>.Enumerator enumerator = self.MatchSchedules.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00b2:
								num = 0;
								while (true)
								{
									object obj2;
									switch (num)
									{
									case 1:
										obj2 = null;
										break;
									default:
									{
										int current = enumerator.Current;
										CultivationCalendarDateData cultivationCalendarDateData = ((CultivationArchiveComponent)(self)).GetCalendarDate((current));
										if (cultivationCalendarDateData == null)
										{
											cultivationCalendarDateData2 = cultivationCalendarDateData;
											num = 1;
										}
										else
										{
											cultivationCalendarDateData2 = cultivationCalendarDateData;
											num = 6;
										}
										continue;
									}
									case 2:
										return cultivationScheduleHistoryData;
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0062;
										}
										num = 4;
										continue;
									case 6:
										obj2 = cultivationCalendarDateData2.ScheduleHistory;
										break;
									case 5:
										goto IL_00e1;
									case 3:
										cultivationScheduleHistoryData = (CultivationScheduleHistoryData)obj;
										if (cultivationScheduleHistoryData != null)
										{
											num = 5;
											continue;
										}
										goto end_IL_0062;
									}
									obj = obj2;
									num = 3;
									continue;
									IL_00e1:
									if (cultivationScheduleHistoryData.DungeonID == dungeonID)
									{
										num = 2;
										continue;
									}
									goto IL_00b2;
									continue;
									end_IL_0062:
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
					IL_0038:
					return null;
				}
			}
		}

		public static CultivationScheduleHistoryData GetScheduleHistoryByID(this CultivationArchiveComponent self, int scheduleID)
		{
			int num = 1;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				case 0:
					return cultivationCalendarDateData.ScheduleHistory;
				}
				CultivationCalendarDateData cultivationCalendarDateData2 = ((CultivationArchiveComponent)(self)).GetCalendarDate((scheduleID));
				if (cultivationCalendarDateData2 == null)
				{
					cultivationCalendarDateData = cultivationCalendarDateData2;
					num = 2;
				}
				else
				{
					cultivationCalendarDateData = cultivationCalendarDateData2;
					num = 0;
				}
			}
		}

		public static CultivationScheduleHistoryData GetLatestMatchScheduleHistory(this CultivationArchiveComponent self)
		{
			int num = 2;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return cultivationCalendarDateData.ScheduleHistory;
				}
				CultivationCalendarDateData cultivationCalendarDateData2 = ((CultivationArchiveComponent)(self)).GetLastMatchCalendarDate();
				if (cultivationCalendarDateData2 == null)
				{
					cultivationCalendarDateData = cultivationCalendarDateData2;
					num = 0;
				}
				else
				{
					cultivationCalendarDateData = cultivationCalendarDateData2;
					num = 1;
				}
			}
		}

		public static bool IsCharacterScheduledInHistory(this CultivationArchiveComponent self, int scheduleID, cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType = -1)
		{
			int num = 0;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CultivationScheduleHistoryData)(cultivationScheduleHistoryData)).IsCharacterScheduled((cfg.ip_character.IPCharacterEnum)((int)characterIP), (cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType));
				case 1:
					return (byte)(0) != 0;
				}
				cultivationScheduleHistoryData = ((CultivationArchiveComponent)(self)).GetScheduleHistoryByID((scheduleID));
				num = ((cultivationScheduleHistoryData != null) ? 2 : 1);
			}
		}

		public static (bool hasTrain, bool isMatch) IsCharacterScheduledInLastHistory(this CultivationArchiveComponent self, cfg.ip_character.IPCharacterEnum characterIP, int scheduleID)
		{
			int num = 6;
			KeyedList<CultivationCalendarDateData, int> calendarDates = default;
			object obj = default;
			CultivationScheduleHistoryData scheduleHistory = default;
			int num2 = default;
			CultivationCharacterScheduleHistoryData current = default;
			CultivationCharacterArrangeHistoryData current2 = default;
			while (true)
			{
				List<CultivationCharacterScheduleHistoryData> list;
				switch (num)
				{
				case 2:
					if (((KeyedList<CultivationCalendarDateData, int>)(calendarDates)).Count != 0)
					{
						num = 1;
						continue;
					}
					goto IL_008a;
				default:
					calendarDates = self.CalendarDates;
					if (calendarDates != null)
					{
						num = 2;
						continue;
					}
					goto IL_008a;
				case 4:
					if (obj != null)
					{
						num = 0;
						continue;
					}
					goto IL_03a1;
				case 5:
					scheduleHistory = ((KeyedList<CultivationCalendarDateData, int>)(calendarDates))[(num2)].ScheduleHistory;
					list = scheduleHistory?.CharacterScheduleHistories;
					break;
				case 1:
					num2 = ExprUtility.Subtract((((KeyedList<CultivationCalendarDateData, int>)(calendarDates)).IndexOfKey((((CultivationComponent)(((CultivationArchiveComponent)(self)).CultivationComp())).GetScheduleID()))), (1));
					goto IL_0360;
				case 3:
					return (hasTrain: (byte)(0) != 0, isMatch: (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
				case 0:
					{
						List<CultivationCharacterScheduleHistoryData>.Enumerator enumerator = scheduleHistory.CharacterScheduleHistories.GetEnumerator();
						try
						{
							while (true)
							{
								IL_02aa:
								num = 0;
								while (true)
								{
									switch (num)
									{
									default:
										return (hasTrain: (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, isMatch: (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
									case 0:
										break;
									}
									if (!enumerator.MoveNext())
									{
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (current.ArrangeHistories != null)
											{
												num = 1;
												continue;
											}
											break;
										default:
											current = enumerator.Current;
											if (current.CharacterIP == characterIP)
											{
												num = 2;
												continue;
											}
											break;
										case 1:
										{
											bool flag = (byte)(0) != 0;
											List<CultivationCharacterArrangeHistoryData>.Enumerator enumerator2 = current.ArrangeHistories.GetEnumerator();
											try
											{
												while (true)
												{
													IL_01e7:
													num = 3;
													while (true)
													{
														switch (num)
														{
														default:
															current2 = enumerator2.Current;
															if (current2.ScheduleType == (cfg.Cultivation.ECharacterScheduleType)(4))
															{
																num = 1;
																continue;
															}
															break;
														case 3:
															if (enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															goto end_IL_01bc;
														case 1:
															flag = (byte)(1) != 0;
															if (current2.ScheduleID == scheduleID)
															{
																num = 2;
																continue;
															}
															break;
														case 2:
															return (hasTrain: (byte)(1) != 0, isMatch: (byte)(1) != 0);
														}
														goto IL_01e7;
														continue;
														end_IL_01bc:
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
											if (!flag)
											{
												break;
											}
											goto end_IL_013d;
										}
										}
										goto IL_02aa;
										continue;
										end_IL_013d:
										break;
									}
									num = 1;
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
						goto IL_03a1;
					}
					IL_0360:
					num = 1;
					goto IL_033b;
					IL_008a:
					num = 3;
					continue;
					IL_03a1:
					num = 2;
					goto IL_033b;
					IL_033b:
					while (true)
					{
						switch (num)
						{
						case 1:
							goto IL_0372;
						case 0:
							return (hasTrain: (byte)(0) != 0, isMatch: (byte)(0) != 0);
						}
						break;
						IL_0372:
						if (num2 < 0)
						{
							num = 0;
							continue;
						}
						goto IL_0096;
					}
					num2 -= 1;
					goto IL_0360;
					IL_0096:
					num = 5;
					continue;
				}
				obj = list;
				num = 4;
			}
		}

		public static int GetCharacterScheduleCountInHistoryRange(this CultivationArchiveComponent self, cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType = -1, int startScheduleID = -1, int endScheduleID = -1)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				using IEnumerator<CultivationScheduleHistoryData> enumerator = CultivationArchiveComponentSystem.GetScheduleHistoriesByRange((CultivationArchiveComponent)(self), (startScheduleID), (endScheduleID)).GetEnumerator();
				while (true)
				{
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							if (((CultivationScheduleHistoryData)(enumerator.Current)).IsCharacterScheduled((cfg.ip_character.IPCharacterEnum)((int)characterIP), (cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType)))
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
							num += 1;
							break;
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
				}
			}
			}
		}

		public static bool IsCharactersScheduledInHistory(this CultivationArchiveComponent self, int scheduleID, List<cfg.ip_character.IPCharacterEnum> scheduleCharacters, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType, bool strictMatch)
		{
			int num = 1;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CultivationScheduleHistoryData)(cultivationScheduleHistoryData)).IsCharactersScheduled((List<cfg.ip_character.IPCharacterEnum>)(scheduleCharacters), (cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType), ((strictMatch ? ((byte)1) : ((byte)0))) != 0);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				cultivationScheduleHistoryData = ((CultivationArchiveComponent)(self)).GetScheduleHistoryByID((scheduleID));
				num = ((cultivationScheduleHistoryData == null) ? 0 : 2);
			}
		}

		public static bool IsCharacterWatchedInHistory(this CultivationArchiveComponent self, int scheduleID, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((CultivationScheduleHistoryData)(cultivationScheduleHistoryData)).IsCharacterWatched((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				cultivationScheduleHistoryData = ((CultivationArchiveComponent)(self)).GetScheduleHistoryByID((scheduleID));
				num = ((cultivationScheduleHistoryData == null) ? 1 : 0);
			}
		}

		public static bool IsCharacterWatchedInHistoryRange(this CultivationArchiveComponent self, cfg.ip_character.IPCharacterEnum characterIP, int startScheduleID = -1, int endScheduleID = -1)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationScheduleHistoryData> enumerator = CultivationArchiveComponentSystem.GetScheduleHistoriesByRange((CultivationArchiveComponent)(self), (startScheduleID), (endScheduleID)).GetEnumerator())
				{
					while (true)
					{
						IL_0086:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(1) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_0035;
							}
							if (((CultivationScheduleHistoryData)(enumerator.Current)).IsCharacterWatched((cfg.ip_character.IPCharacterEnum)((int)characterIP)))
							{
								num = 0;
								continue;
							}
							goto IL_0086;
							continue;
							end_IL_0035:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		public static bool IsCharacterScheduleAndWatchedInHistory(this CultivationArchiveComponent self, int scheduleID, List<cfg.ip_character.IPCharacterEnum> scheduleCharacters, cfg.ip_character.IPCharacterEnum watchingCharacter, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CultivationArchiveComponent)(self)).IsCharacterWatchedInHistory((scheduleID), (cfg.ip_character.IPCharacterEnum)((int)watchingCharacter));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = (((CultivationArchiveComponent)(self)).IsCharactersScheduledInHistory((scheduleID), (List<cfg.ip_character.IPCharacterEnum>)(scheduleCharacters), (cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType), (((byte)(1))) != 0) ? 1 : 0);
			}
		}

		public static bool IsCharacterScheduleAndWatchedInHistory(this CultivationArchiveComponent self, int scheduleID, List<cfg.ip_character.IPCharacterEnum> characters, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!((CultivationArchiveComponent)(self)).IsCharactersScheduledInHistory((scheduleID), (List<cfg.ip_character.IPCharacterEnum>)(characters), (cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType), (((byte)(1))) != 0)) ? 1 : 0);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
				{
					List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator = characters.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0089:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									return (byte)(1) != 0;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0075;
									}
									num = 2;
									continue;
								}
								cfg.ip_character.IPCharacterEnum current = enumerator.Current;
								if (((CultivationArchiveComponent)(self)).IsCharacterWatchedInHistory((scheduleID), (cfg.ip_character.IPCharacterEnum)((int)current)))
								{
									num = 1;
									continue;
								}
								goto IL_0089;
								continue;
								end_IL_0075:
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
					return 0 switch
					{
						_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
					};
				}
				}
			}
		}

		public static bool IsCharacterHealedInHistory(this CultivationArchiveComponent self, int scheduleID, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 0;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CultivationScheduleHistoryData)(cultivationScheduleHistoryData)).IsCharacterHealed((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				case 2:
					return (byte)(0) != 0;
				}
				cultivationScheduleHistoryData = ((CultivationArchiveComponent)(self)).GetScheduleHistoryByID((scheduleID));
				num = ((cultivationScheduleHistoryData != null) ? 1 : 2);
			}
		}

		public static bool IsCharacterHealedInHistoryRange(this CultivationArchiveComponent self, cfg.ip_character.IPCharacterEnum characterIP, int startScheduleID = -1, int endScheduleID = -1)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationScheduleHistoryData> enumerator = CultivationArchiveComponentSystem.GetScheduleHistoriesByRange((CultivationArchiveComponent)(self), (startScheduleID), (endScheduleID)).GetEnumerator())
				{
					while (true)
					{
						IL_0072:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0035;
							}
							if (((CultivationScheduleHistoryData)(enumerator.Current)).IsCharacterHealed((cfg.ip_character.IPCharacterEnum)((int)characterIP)))
							{
								num = 1;
								continue;
							}
							goto IL_0072;
							continue;
							end_IL_0035:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		public static EnumFightResult GetMatchResultInScheduleHistory(this CultivationArchiveComponent self, int scheduleID)
		{
			int num = 0;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (EnumFightResult)(0);
				case 2:
					return ((CultivationScheduleHistoryData)(cultivationScheduleHistoryData)).GetMatchResult();
				}
				CultivationScheduleHistoryData cultivationScheduleHistoryData2 = ((CultivationArchiveComponent)(self)).GetScheduleHistoryByID((scheduleID));
				if (cultivationScheduleHistoryData2 == null)
				{
					cultivationScheduleHistoryData = cultivationScheduleHistoryData2;
					num = 1;
				}
				else
				{
					cultivationScheduleHistoryData = cultivationScheduleHistoryData2;
					num = 2;
				}
			}
		}

		public static EnumFightResult GetMatchResultInScheduleHistory(this CultivationArchiveComponent self, int scheduleID, int dungeonID)
		{
			int num = 2;
			CultivationScheduleHistoryData cultivationScheduleHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (EnumFightResult)(0);
				case 0:
					return ((CultivationScheduleHistoryData)(cultivationScheduleHistoryData)).GetMatchResult((dungeonID));
				}
				CultivationScheduleHistoryData cultivationScheduleHistoryData2 = ((CultivationArchiveComponent)(self)).GetScheduleHistoryByID((scheduleID));
				if (cultivationScheduleHistoryData2 == null)
				{
					cultivationScheduleHistoryData = cultivationScheduleHistoryData2;
					num = 1;
				}
				else
				{
					cultivationScheduleHistoryData = cultivationScheduleHistoryData2;
					num = 0;
				}
			}
		}

		public static EnumFightResult GetMatchResultInScheduleHistoryRange(this CultivationArchiveComponent self, int dungeonID, int startScheduleID = -1, int endScheduleID = -1)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationScheduleHistoryData> enumerator = CultivationArchiveComponentSystem.GetScheduleHistoriesByRange((CultivationArchiveComponent)(self), (startScheduleID), (endScheduleID)).GetEnumerator())
				{
					EnumFightResult enumFightResult = default;
					while (true)
					{
						IL_0051:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								return enumFightResult;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0035;
							}
							enumFightResult = ((CultivationScheduleHistoryData)(enumerator.Current)).GetMatchResult((dungeonID));
							if (enumFightResult != EnumFightResult.EFightResultDeuce)
							{
								num = 1;
								continue;
							}
							goto IL_0051;
							continue;
							end_IL_0035:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (EnumFightResult)(0), 
				};
			}
			}
		}
	}
}
