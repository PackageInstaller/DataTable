namespace VGame.YIUI
{
	public static class CultivationHudUnlockUtil
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <MarkScheduleTabViewed>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ERedDot redDot;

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
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = (CultivationHudUnlockUtil.ShouldShowScheduleTabRedPoint((ERedDot)((int)redDot)) ? 2 : 1);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c3;
						case 2:
							eTTask = ((ETTask)(RedDotHelper.ClearRedDot((List<ERedDot>)(new List<ERedDot> { redDot })))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00c3;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00c3:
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		private static int _openCalendarFrame = -1;

		private const int TextCalendarLockID = 300731;

		public static bool IsNewbieFirstScript()
		{
			return ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) == ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).NewBieScriptID;
		}

		public static bool HasReached(int scheduleId, cfg.Cultivation.EScheduleStageType stage)
		{
			int num = 6;
			CultivationComponent cultivationComponent = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					num2 = CultivationHudUnlockUtil.GetScheduleOrder((((CultivationComponent)(cultivationComponent)).GetScheduleID()));
					num3 = CultivationHudUnlockUtil.GetScheduleOrder((scheduleId));
					if (num2 >= 0)
					{
						num = 4;
						break;
					}
					goto IL_00be;
				case 2:
					num = ((num2 == num3) ? 5 : 1);
					break;
				case 0:
					return (byte)(1) != 0;
				case 1:
					return num2 > num3;
				case 4:
					if (num3 < ExprUtility.Multiply((-1691519837), (0)))
					{
						goto IL_00be;
					}
					num = 2;
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					num = ((!CultivationHudUnlockUtil.IsNewbieFirstScript()) ? 0 : 7);
					break;
				case 5:
					{
						return ((((CultivationComponent)(cultivationComponent)).GetScheduleStage() < stage) ? 1 : 0) == 0;
					}
					IL_00be:
					num = 3;
					break;
				}
			}
		}

		private static int GetScheduleOrder(int scheduleId)
		{
			int num = 0;
			cfg.Cultivation.TbCultivationSchedule tbCultivationSchedule = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			cfg.Cultivation.CCultivationSchedule current = default;
			while (true)
			{
				switch (num)
				{
				default:
					tbCultivationSchedule = ((Tables)(CfgManager.tables)).TbCultivationSchedule;
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(tbCultivationSchedule)).GetOrDefault((scheduleId));
					if (cCultivationSchedule == null)
					{
						return -1;
					}
					break;
				case 1:
				{
					int num2 = 0;
					List<cfg.Cultivation.CCultivationSchedule>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationSchedule)(tbCultivationSchedule)).DataList.GetEnumerator();
					try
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
									if (!enumerator.MoveNext())
									{
										goto end_IL_0080;
									}
									num = 3;
									continue;
								case 2:
									num = ((((cfg.Cultivation.CCultivationSchedule)(current)).ID != scheduleId) ? 4 : 1);
									continue;
								default:
									current = enumerator.Current;
									if (((cfg.Cultivation.CCultivationSchedule)(current)).ScriptID == ((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).ScriptID)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									return num2;
								case 4:
									num2 = ExprUtility.Add((num2), (1));
									break;
								}
								goto IL_0104;
								continue;
								end_IL_0080:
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
					return -1;
				}
				}
				num = 1;
			}
		}

		public static bool IsCellBoxUnlocked()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				case 0:
					return ((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsCellBoxUnlocked();
				}
				num = (CultivationHudUnlockUtil.IsNewbieFirstScript() ? 0 : 2);
			}
		}

		public static bool IsPhoneUnlocked()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					return ((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsPhoneUnlocked();
				}
				num = ((!CultivationHudUnlockUtil.IsNewbieFirstScript()) ? 1 : 2);
			}
		}

		public static bool IsSubLiveLocked()
		{
			int num = 5;
			CultivationCharacterData cultivationCharacterData = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					if (((CultivationCharacterData)(cultivationCharacterData)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)))
					{
						num = 3;
						break;
					}
					goto IL_0057;
				default:
					if (CultivationHudUnlockUtil.IsNewbieFirstScript())
					{
						num = 1;
						break;
					}
					goto IL_0057;
				case 4:
					cultivationCharacterData = ((CultivationScriptComponent)(((CultivationComponent)(cultivationComponent)).ScriptComp())).GetCharacterByPosition((ExprUtility.Xor((-2097817526), (-2097817525))));
					if (cultivationCharacterData != null)
					{
						num = 0;
						break;
					}
					goto IL_0057;
				case 1:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					num = ((((CultivationComponent)(cultivationComponent)).GetScheduleID() == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day2ArrangeScheduleId) ? 4 : 6);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_0057:
					num = 2;
					break;
				}
			}
		}

		public static bool CanScheduleLive(int position)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				default:
					num = (CultivationHudUnlockUtil.IsNewbieFirstScript() ? 1 : 2);
					break;
				case 0:
					return position == (1);
				case 1:
					num = ((((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScheduleID() == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day2ArrangeScheduleId) ? 0 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public static bool IsLiveUnlocked()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					return ((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsLiveUnlocked();
				}
				num = ((!CultivationHudUnlockUtil.IsNewbieFirstScript()) ? 1 : 2);
			}
		}

		public static bool IsRestUnlocked()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(1) != 0;
				case 2:
					return ((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsRestUnlocked();
				}
				num = ((!CultivationHudUnlockUtil.IsNewbieFirstScript()) ? 1 : 2);
			}
		}

		public static bool IsScheduleDetailTabUnlocked()
		{
			return CultivationHudUnlockUtil.HasReached((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).NewBieScriptLockLiveScheduleID), (cfg.Cultivation.EScheduleStageType)(ExprUtility.Xor((-2097817526), (-2097817525))));
		}

		public static bool ShouldShowScheduleTabRedPoint(ERedDot redDot)
		{
						goto __obf_state_119_default;
			__obf_state_119_1:
				if (CultivationHudUnlockUtil.IsScheduleDetailTabUnlocked())
				{
					goto __obf_state_119_2;
				}
				goto IL_001e;
			__obf_state_119_3:
				return (byte)(0) != 0;
			__obf_state_119_default:
				if (CultivationHudUnlockUtil.IsNewbieFirstScript())
				{
					goto __obf_state_119_1;
				}
				goto IL_001e;
			__obf_state_119_2:
				{
					return RedDotHelper.GetCount(((int)redDot), (((byte)(0))) != 0) > 0;
				}
			IL_001e:
				goto __obf_state_119_3;


		}

		[AsyncStateMachine(typeof(<MarkScheduleTabViewed>d__12))]
		public unsafe static ETTask<bool> MarkScheduleTabViewed(ERedDot redDot)
		{
			<MarkScheduleTabViewed>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.redDot = redDot;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool IsPrepareUnlocked()
		{
			return CultivationHudUnlockUtil.HasReached((((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).PrepareUnlockScheduleId), (cfg.Cultivation.EScheduleStageType)(1));
		}

		public static bool IsInvestigateUnlocked()
		{
			int num = 3;
			NewbieGuideComponent newbieGuideComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScriptType() != cfg.Cultivation.EScriptType.Cultivation) ? 4 : 0);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return ((NewbieGuideComponent)(newbieGuideComponent)).IsInquiryUnlocked();
				case 0:
					newbieGuideComponent = ((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp();
					num = ((!CultivationHudUnlockUtil.IsNewbieFirstScript()) ? 1 : 2);
					break;
				case 1:
					return (byte)(1) != 0;
				}
			}
		}

		public static bool ShouldHideScoreMatchAndWinningPoints()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return (CultivationHudUnlockUtil.HasReached((((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).PrepareUnlockScheduleId), (cfg.Cultivation.EScheduleStageType)(20)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				}
				num = (CultivationHudUnlockUtil.IsNewbieFirstScript() ? 1 : 0);
			}
		}

		public static bool CanOpenCalendar()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(1) != 0;
				case 1:
					return (byte)(1) != 0;
				case 4:
					num = ((!((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsCalendarUnlocked()) ? 3 : 0);
					break;
				default:
					num = ((!CultivationHudUnlockUtil.IsNewbieFirstScript()) ? 1 : 4);
					break;
				case 3:
					return GuideTriggerService.RunningGuideId == ExprUtility.Add((-1946359706), (1948359767));
				}
			}
		}

		public static bool CanShowShop()
		{
			int num = 3;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((CultivationComponent)(cultivationComponent)).GetScheduleID() != ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day3MatchDayScheduleId) ? 2 : 0);
					continue;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 2:
					return ((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsShopUnlocked();
				}
				cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				bool flag = CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType()));
				if (!CultivationHudUnlockUtil.IsNewbieFirstScript())
				{
					return flag;
				}
				num = (flag ? 1 : 4);
			}
		}

		public static void TryOpenCalendar(CalendarInterfaceData data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_openCalendarFrame == Time.frameCount)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					_openCalendarFrame = Time.frameCount;
					if (CultivationHudUnlockUtil.CanOpenCalendar())
					{
						if (data == null)
						{
							data = new CalendarInterfaceData();
						}
						num = 3;
					}
					else
					{
						num = 2;
					}
					break;
				case 2:
				{
					string text = Lang.GetText((300731), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					int num2 = 0;
					int num3 = 0;
					TraceRt.ViewEnter((513235456));
					UIHelper.ShowTips((string)(text), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 3:
					CultivationHudUnlockUtil.FillCalendarData((CalendarInterfaceData)(data));
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CalendarInterfacePanel, CalendarInterfaceData>((CalendarInterfaceData)(data), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		private static void FillCalendarData(CalendarInterfaceData data)
		{
			int num = 2;
			CalendarInterfaceData calendarInterfaceData = default;
			CalendarInterfaceData calendarInterfaceData7 = default;
			CultivationCalendarDateData item = default;
			CalendarInterfaceData calendarInterfaceData3 = default;
			CalendarInterfaceData calendarInterfaceData5 = default;
			object obj2 = default;
			object conditions = default;
			CalendarInterfaceData calendarInterfaceData4 = default;
			int matchScheduleID = default;
			int item2 = default;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				CalendarInterfaceData calendarInterfaceData8;
				object obj3;
				CalendarInterfaceData calendarInterfaceData6;
				int num2;
				CalendarInterfaceData calendarInterfaceData2;
				object obj;
				switch (num)
				{
				case 7:
					calendarInterfaceData8 = calendarInterfaceData;
					obj3 = data.Conditions;
					goto IL_0165;
				case 0:
					calendarInterfaceData6 = calendarInterfaceData7;
					num2 = item.ScheduleID;
					goto IL_011e;
				case 8:
					calendarInterfaceData2 = calendarInterfaceData3;
					obj = null;
					goto IL_0147;
				case 4:
					calendarInterfaceData8 = calendarInterfaceData5;
					obj3 = obj2;
					if (obj3 == null)
					{
						conditions = obj3;
						calendarInterfaceData = calendarInterfaceData8;
						num = 7;
						continue;
					}
					goto IL_0165;
				case 1:
					calendarInterfaceData6 = calendarInterfaceData7;
					num2 = 0;
					goto IL_011e;
				case 3:
					calendarInterfaceData4.MatchScheduleID = matchScheduleID;
					data.MatchLeftDay = item2;
					data.IsMatchDay = CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType()));
					if (item == null)
					{
						calendarInterfaceData3 = data;
						num = 8;
					}
					else
					{
						calendarInterfaceData3 = data;
						num = 6;
					}
					continue;
				case 6:
					calendarInterfaceData2 = calendarInterfaceData3;
					obj = item.MatchConditions;
					goto IL_0147;
				case 5:
					{
						calendarInterfaceData.Conditions = (List<CultivationMatchConditionData>)conditions;
						data.MomentType = CultivationUtil.GetScheduleMoment((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage()));
						return;
					}
					IL_0147:
					obj2 = obj;
					calendarInterfaceData5 = calendarInterfaceData2;
					num = 4;
					continue;
					IL_011e:
					matchScheduleID = num2;
					calendarInterfaceData4 = calendarInterfaceData6;
					num = 3;
					continue;
					IL_0165:
					conditions = obj3;
					calendarInterfaceData = calendarInterfaceData8;
					num = 5;
					continue;
				}
				cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				(CultivationCalendarDateData, int) tuple = ((CultivationArchiveComponent)(((CultivationComponent)(cultivationComponent)).ArchiveComp())).GetNextMatchCalendarDate();
				item = tuple.Item1;
				item2 = tuple.Item2;
				data.ScheduleID = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
				if (item == null)
				{
					calendarInterfaceData7 = data;
					num = 1;
				}
				else
				{
					calendarInterfaceData7 = data;
					num = 0;
				}
			}
		}

		public static bool MainWatchViewReturnVisible()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = (CultivationHudUnlockUtil.IsNewbieFirstScript() ? 1 : 5);
					break;
				case 5:
					return (byte)(1) != 0;
				case 3:
					if (((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).IsGuideCompleted((2000001)))
					{
						num = 0;
						break;
					}
					goto IL_0043;
				case 1:
					if (((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScheduleID() == ((cfg.Cultivation.TbCultivationCONST)(((Tables)(CfgManager.tables)).TbCultivationCONST)).Day1ArrangeScheduleId)
					{
						num = 3;
						break;
					}
					goto IL_0043;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_0043:
					num = 2;
					break;
				}
			}
		}

		public static void RefreshHudAfterGuide()
		{
			int num = 0;
			CultivationMainPanel cultivationMainPanel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((CultivationMainPanel)(cultivationMainPanel)).RefreshMainViewByGuide();
					return;
				}
				CultivationMainPanel cultivationMainPanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<CultivationMainPanel>();
				if (cultivationMainPanel2 == null)
				{
					cultivationMainPanel = cultivationMainPanel2;
					num = 2;
				}
				else
				{
					cultivationMainPanel = cultivationMainPanel2;
					num = 1;
				}
			}
		}
	}
}
