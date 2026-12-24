namespace VGame.YIUI.CultivationDayEntry
{
	[PanelEvent]
	public sealed class CultivationDayEntryPanel : CultivationDayEntryPanelBase, IYIUIOpen<CultivationDayEntryParam>, IYIUIOpen
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass23_0
		{
			public CultivationDayEntryPanel <>4__this;

			public (EBattleIntelType, int) preEnemyInfoUnlockStatus;

			public (EBattleIntelType, int) enemyInfoUnlockStatus;

			internal void <UpdateIntelligence>b__0(double b1, double b2, double b3)
			{
				((TextRolling)(((CultivationDayEntryPanelBase)(<>4__this)).u_ComTxt_NumeratorTextRolling)).ScrollToLine((preEnemyInfoUnlockStatus.Item2), (enemyInfoUnlockStatus.Item2), (1908845755));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDayEntryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayEntryPanel cultivationDayEntryPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					cfg.Cultivation.EWeatherType weatherType = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).u_ComUIAnimationAdapter)).Play((string)("CultivationDayEntryPanel_Night_Sun_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_02f4;
						case 2:
							if (weatherType != (cfg.Cultivation.EWeatherType)2)
							{
								break;
							}
							num2 = 9;
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 6);
							continue;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).u_ComUIAnimationAdapter)).Play((string)("CultivationDayEntryPanel_Night_Rian_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_0151;
						case 6:
							weatherType = cultivationDayEntryPanel._weatherType;
							num2 = ((weatherType != (cfg.Cultivation.EWeatherType)(1)) ? 2 : 7);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02f4;
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						case 10:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0151;
							}
							IL_02f4:
							num2 = 1;
							continue;
							IL_0151:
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
		private struct <OnOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationDayEntryPanel <>4__this;

			public CultivationDayEntryParam param;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayEntryPanel cultivationDayEntryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						default:
							cultivationDayEntryPanel._openParam = param;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_008f;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationDayEntryPanel)(cultivationDayEntryPanel)).Update();
								flag = (byte)(1) != 0;
								break;
							}
							IL_008f:
							num2 = 1;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationDayEntryPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayEntryPanel cultivationDayEntryPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							cultivationDayEntryPanel._openParam = null;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b1;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b1;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationDayEntryPanel)(cultivationDayEntryPanel)).Update();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00b1:
							num2 = 2;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpenTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationDayEntryPanel <>4__this;

			private CultivationComponent <comp>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationDayEntryPanel cultivationDayEntryPanel = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 23, 
						0 => 19, 
						1 => 31, 
						3 => 15, 
						_ => 11, 
					};
					CultivationDayEntryParam cultivationDayEntryParam = default;
					cfg.Cultivation.EWeatherType eWeatherType = default;
					cfg.Cultivation.CWeather cWeather = default;
					ETTask eTTask = default;
					CultivationArchiveComponent cultivationArchiveComponent = default;
					cfg.Cultivation.EActionStage? eActionStage2 = default;
					cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
					CultivationCalendarDateData cultivationCalendarDateData = default;
					cfg.Cultivation.EActionStage? eActionStage3 = default;
					cfg.Cultivation.EActionStage? eActionStage4 = default;
					while (true)
					{
						cfg.Cultivation.EActionStage? eActionStage;
						switch (num2)
						{
						case 22:
						{
							CultivationDayEntryParam openParam = cultivationDayEntryPanel._openParam;
							if (openParam == null)
							{
								cultivationDayEntryParam = openParam;
								num2 = 25;
							}
							else
							{
								cultivationDayEntryParam = openParam;
								num2 = 9;
							}
							continue;
						}
						case 1:
							((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).ApplyStateWeather((CultivationDayEntryPanelBase.EWeather)(0));
							goto IL_00f0;
						case 10:
							eWeatherType = ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
							num2 = ((eWeatherType != (cfg.Cultivation.EWeatherType)(1)) ? 17 : 1);
							continue;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_031d;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_065d;
						case 2:
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Multiply((976354201), (-659569450))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							goto IL_03ff;
						case 18:
							if (((CultivationArchiveComponent)(cultivationArchiveComponent)).IsFirstCalendarDate())
							{
								num2 = 10;
								continue;
							}
							goto IL_0566;
						case 8:
							eActionStage2.GetValueOrDefault();
							goto IL_03bc;
						case 24:
							if (eWeatherType != (cfg.Cultivation.EWeatherType)2)
							{
								goto IL_00f0;
							}
							num2 = 27;
							continue;
						case 31:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03c8;
						case 21:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).u_ComUIAnimationAdapter)).Play((string)("CultivationDayEntryPanel_Night_Sun_Show"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								continue;
							}
							goto IL_031d;
						case 6:
							((ETTask)(eTTask)).GetResult();
							((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).ApplyStateWeather((CultivationDayEntryPanelBase.EWeather)(0));
							goto IL_00f0;
						case 5:
							CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
							goto IL_03bc;
						case 28:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 17:
							if (eWeatherType != (cfg.Cultivation.EWeatherType)2)
							{
								goto IL_00f0;
							}
							num2 = 7;
							continue;
						case 14:
							((ETTask)(eTTask)).GetResult();
							((CultivationDayEntryPanel)(cultivationDayEntryPanel)).UpdateIntelligence();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1000), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 32;
								continue;
							}
							goto IL_065d;
						case 0:
							Log.Error((string)(ZString.Format((string)("[CultivationDayEntryPanel] 天气数据缺失 ID:{0}"), (cultivationCalendarDateData.WeatherID))));
							break;
						default:
						{
							<comp>5__2 = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
							cultivationArchiveComponent = ((CultivationComponent)(<comp>5__2)).ArchiveComp();
							int num3 = ((CultivationComponent)(<comp>5__2)).GetScheduleID();
							cultivationCalendarDateData = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetCalendarDate((num3));
							cWeather = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((cultivationCalendarDateData.WeatherID));
							num2 = ((cWeather == null) ? 0 : 22);
							continue;
						}
						case 7:
							((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).ApplyStateWeather((CultivationDayEntryPanelBase.EWeather)(1));
							goto IL_00f0;
						case 4:
							if (!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(<comp>5__2)).GetScheduleType())))
							{
								num2 = 2;
								continue;
							}
							goto IL_03ff;
						case 25:
							eActionStage2 = null;
							eActionStage = eActionStage2;
							goto IL_0872;
						case 23:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0624;
						case 16:
							((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).ApplyStateWeather((CultivationDayEntryPanelBase.EWeather)(2));
							eWeatherType = ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
							num2 = ((eWeatherType == (cfg.Cultivation.EWeatherType)(1)) ? 21 : 24);
							continue;
						case 30:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							eActionStage3 = eActionStage4;
							cultivationDayEntryPanel._weatherType = ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
							if (!eActionStage3.HasValue)
							{
								num2 = 18;
								continue;
							}
							goto IL_0566;
						case 29:
							((ETTask)(eTTask)).GetResult();
							((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).ApplyStateWeather((CultivationDayEntryPanelBase.EWeather)(1));
							goto IL_00f0;
						case 27:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).u_ComUIAnimationAdapter)).Play((string)("CultivationDayEntryPanel_Night_Rian_Show"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_03c8;
						case 32:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 26:
							eTTask = ((ETTask)(((Animator)(((CultivationDayEntryPanelBase)(cultivationDayEntryPanel)).u_ComContainer_DayAnimator)).PlayAndWaitAnimation((string)("UI_Container_Day_Show"), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 30;
								continue;
							}
							goto IL_0624;
						case 20:
							((CultivationComponent)(<comp>5__2)).GetScheduleType();
							eScheduleStageType = ((CultivationComponent)(<comp>5__2)).GetScheduleStage();
							eActionStage2 = eActionStage3;
							num2 = ((!eActionStage2.HasValue) ? 5 : 8);
							continue;
						case 9:
							eActionStage = ((CultivationDayEntryParam)(cultivationDayEntryParam)).TargetStage;
							goto IL_0872;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_03bc:
							num2 = 16;
							continue;
							IL_0566:
							num2 = 20;
							continue;
							IL_03ff:
							num2 = 26;
							continue;
							IL_0624:
							num2 = 14;
							continue;
							IL_0872:
							eActionStage4 = eActionStage;
							num2 = 12;
							continue;
							IL_065d:
							num2 = 3;
							continue;
							IL_031d:
							num2 = 6;
							continue;
							IL_00f0:
							num2 = 4;
							continue;
							IL_03c8:
							num2 = 29;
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
					<comp>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<comp>5__2 = null;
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

		private const int NewIntelligenceTipsTextID = 300400;

		private const string NightToSunShow = "CultivationDayEntryPanel_Night_Sun_Show";

		private const string NightToSunHide = "CultivationDayEntryPanel_Night_Sun_Hide";

		private const string NightToRainShow = "CultivationDayEntryPanel_Night_Rian_Show";

		private const string NightToRainHide = "CultivationDayEntryPanel_Night_Rian_Hide";

		private cfg.Cultivation.EWeatherType _weatherType;

		private bool _isNewWeek;

		private CultivationDayEntryParam _openParam;

		private List<CultivationDayEntryCondition> _conditionComponents = new List<CultivationDayEntryCondition>();

		private const int maxIntelligenceCount = 9;

		private int _lastCountDownGuid;

		private const float DelayTime = 0.5f;

		private const float DurationTime = 1f;

		protected override void Initialize()
		{
			((CultivationDayEntryPanel)(this)).InitConditionComponents();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__10))]
		public unsafe ETTask<bool> OnOpen(CultivationDayEntryParam param)
		{
			<OnOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__11))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__12))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitConditionComponents()
		{
			_conditionComponents = new List<CultivationDayEntryCondition>
			{
				((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_1,
				((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_2,
				((CultivationDayEntryPanelBase)(this)).u_UICultivationDayEntryCondition_3
			};
			((CultivationDayEntryPanel)(this)).SetConditionComponentActive((((byte)(0))) != 0);
		}

		private void SetConditionComponentActive(bool active)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					break;
				case 1:
					((CultivationDayEntryPanel)(this)).SetConditionComponentActive((num2), ((active ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 0:
					if (num2 < _conditionComponents.Count)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 0;
			}
		}

		private void SetConditionComponentActive(int index, bool active)
		{
						goto __obf_state_798_default;
			__obf_state_798_0:
				if (index >= _conditionComponents.Count)
				{
					return;
				}
				goto __obf_state_798_1;
			__obf_state_798_default:
				if (index < ExprUtility.Multiply((-1691519837), (0)))
				{
					return;
				}
				goto __obf_state_798_0;
			__obf_state_798_1:
				((UIBase)(_conditionComponents[index])).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		public void Update()
		{
			int num = 1;
			CultivationDayEntryPanel cultivationDayEntryPanel3 = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			CultivationDayEntryPanel cultivationDayEntryPanel = default;
			object obj = default;
			while (true)
			{
				CultivationDayEntryPanel cultivationDayEntryPanel2;
				object obj2;
				switch (num)
				{
				case 0:
					cultivationDayEntryPanel2 = cultivationDayEntryPanel3;
					obj2 = cultivationCalendarDateData.MatchConditions;
					goto IL_00a8;
				case 3:
					cultivationDayEntryPanel2 = cultivationDayEntryPanel3;
					obj2 = null;
					goto IL_00a8;
				case 2:
					{
						((CultivationDayEntryPanel)(cultivationDayEntryPanel)).UpdateMatchConditions((List<CultivationMatchConditionData>)(obj));
						((CultivationDayEntryPanel)(this)).CheckNewIntelligenceTips();
						((CultivationDayEntryPanel)(this)).UpdateFestival();
						return;
					}
					IL_00a8:
					obj = obj2;
					cultivationDayEntryPanel = cultivationDayEntryPanel2;
					num = 2;
					continue;
				}
				_isNewWeek = CultivationDayEntryPanel.IsNewWeek();
				int num2;
				(cultivationCalendarDateData, num2) = ((CultivationArchiveComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ArchiveComp())).GetNextMatchCalendarDate();
				((CultivationDayEntryPanel)(this)).UpdateCultivationDayTitle((num2));
				((CultivationDayEntryPanel)(this)).UpdateMatchDayTitle();
				if (cultivationCalendarDateData == null)
				{
					cultivationDayEntryPanel3 = this;
					num = 3;
				}
				else
				{
					cultivationDayEntryPanel3 = this;
					num = 0;
				}
			}
		}

		private void UpdateFestival()
		{
			int num = 1;
			string text = default;
			object obj2 = default;
			cfg.Cultivation.CCultivationSchedule cCultivationSchedule = default;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			CultivationComponent cultivationComponent = default;
			int num2 = default;
			cfg.Cultivation.CFestival cFestival2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
				{
					bool flag = (string.IsNullOrEmpty(text) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					((GameObject)(((UnityEngine.Component)(((CultivationDayEntryPanelBase)(this)).u_ComBirthdayPartyRectTransform)).gameObject)).Active(((flag ? ((byte)1) : ((byte)0))) != 0);
					if (flag)
					{
						num = 10;
						continue;
					}
					return;
				}
				case 8:
					text = (string)obj2;
					goto IL_01d0;
				case 5:
					if (((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Type == (cfg.Cultivation.EScheduleType)2)
					{
						num = 4;
						continue;
					}
					goto IL_0158;
				case 10:
					((TMP_Text)(((CultivationDayEntryPanelBase)(this)).u_ComTxt_BirthdayTextMeshProUGUI)).SetText((string)(text), (((byte)(1))) != 0);
					return;
				case 0:
					obj = null;
					break;
				case 9:
					if (cultivationCalendarDateData.FestivalID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01d0;
				default:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					num2 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
					cCultivationSchedule = ((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((num2));
					text = null;
					if (cCultivationSchedule != null)
					{
						num = 5;
						continue;
					}
					goto IL_0158;
				case 6:
					obj = ((cfg.Cultivation.CFestival)(cFestival2)).Text;
					break;
				case 2:
					cultivationCalendarDateData = ((CultivationArchiveComponent)(((CultivationComponent)(cultivationComponent)).ArchiveComp())).GetCalendarDate((num2));
					if (cultivationCalendarDateData != null)
					{
						num = 9;
						continue;
					}
					goto IL_01d0;
				case 3:
				{
					cfg.Cultivation.CFestival cFestival = ((cfg.Cultivation.TbFestival)(((Tables)(CfgManager.tables)).TbFestival)).GetOrDefault((cultivationCalendarDateData.FestivalID));
					if (cFestival == null)
					{
						cFestival2 = cFestival;
						num = 0;
					}
					else
					{
						cFestival2 = cFestival;
						num = 6;
					}
					continue;
				}
				case 4:
					{
						text = YIUIL10N.GetText((((cfg.Cultivation.CCultivationSchedule)(cCultivationSchedule)).Name));
						goto IL_01d0;
					}
					IL_0158:
					num = 2;
					continue;
					IL_01d0:
					num = 7;
					continue;
				}
				obj2 = obj;
				num = 8;
			}
		}

		private unsafe void UpdateIntelligence()
		{
			int num = 0;
			CountDownMgr countDownMgr = default;
			<>c__DisplayClass23_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					CountDownMgr countDownMgr2 = YIUIFramework.Singleton<CountDownMgr>.Inst;
					if (countDownMgr2 == null)
					{
						countDownMgr = countDownMgr2;
						num = 2;
					}
					else
					{
						countDownMgr = countDownMgr2;
						num = 1;
					}
					break;
				}
				case 3:
					UIHelper.ShowTipsLeftTop((new LeftTopTipsArgs(Lang.GetText((ExprUtility.Multiply((1828081075), (-1093485360))), (((byte)(0))) != 0), (ELeftTopTips)2, (ELeftTopTipsIcon)(4), null, (ELeftTopTipsStatus)2, 3000, 0, ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((654786763), (-1431824712)), (ELeftTopTipsRightTopIcon)(0), (ETextStyle)-1, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0)));
					goto IL_016f;
				default:
				{
					obj = new <>c__DisplayClass23_0();
					obj.<>4__this = this;
					DungeonComponent dungeonComponent = ((Entity)(((Entity)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ClientScene())).GetComponent<DungeonComponent>();
					obj.enemyInfoUnlockStatus = ((DungeonComponent)(dungeonComponent)).GetEnemyInfoUnlockStatus();
					obj.preEnemyInfoUnlockStatus = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetPreviousEnemyInfoUnlockStatus();
					if (_isNewWeek)
					{
						num = 3;
						break;
					}
					goto IL_016f;
				}
				case 2:
					return;
				case 1:
					{
						((CountDownMgr)(countDownMgr)).Add(ref _lastCountDownGuid, (148753800), (CountDownMgr.TimerCallback)(new CountDownMgr.TimerCallback(obj.<UpdateIntelligence>b__0)), (((byte)(0))) != 0);
						return;
					}
					IL_016f:
					num = 4;
					break;
				}
			}
		}

		private void UpdateCultivationDayTitle(int leftDay)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScheduleType()))) ? 1 : 2);
					break;
				case 2:
					((GameObject)(((UnityEngine.Component)(((CultivationDayEntryPanelBase)(this)).u_ComContainer_CultivationTitleRectTransform)).gameObject)).Active((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationDayEntryPanelBase)(this)).u_ComContainer_CultivationTitleRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((TMP_Text)(((CultivationDayEntryPanelBase)(this)).u_ComText_DayPrevTextMeshProUGUI)).text = (string)((leftDay + (1)).ToString());
					((TMP_Text)(((CultivationDayEntryPanelBase)(this)).u_ComText_DayNextTextMeshProUGUI)).text = (string)(leftDay.ToString());
					return;
				}
			}
		}

		private void UpdateMatchDayTitle()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationDayEntryPanelBase)(this)).u_ComContainer_MatchTitleRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				default:
					num = ((!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).GetScheduleType()))) ? 1 : 0);
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(((CultivationDayEntryPanelBase)(this)).u_ComContainer_MatchTitleRectTransform)).gameObject)).Active((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				}
			}
		}

		private void UpdateMatchConditions(List<CultivationMatchConditionData> conditions)
		{
			int num = 4;
			int num3 = default;
			bool flag3 = default;
			bool flag = default;
			bool flag2 = default;
			CultivationComponent cultivationComponent = default;
			cfg.Cultivation.EScheduleType eScheduleType = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
				{
					((CultivationDayEntryPanel)(this)).SetConditionComponentActive((num3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					bool isAchieved = conditions[num3].IsAchieved;
					((CultivationDayEntryCondition)(_conditionComponents[num3])).Update((string)(conditions[num3].Detail), ((isAchieved ? ((byte)1) : ((byte)0))) != 0, ((flag3 ? ((byte)1) : ((byte)0))) != 0, ((flag ? ((byte)1) : ((byte)0))) != 0);
					flag2 &= isAchieved;
					num3 += 1;
					goto IL_029d;
				}
				case 1:
					((TMP_Text)(((CultivationDayEntryPanelBase)(this)).u_ComText_ConditionTitleTextMeshProUGUI)).text = (string)(CultivationConstants.TextDayEntryConditionTitleNotAchieved);
					((Graphic)(((CultivationDayEntryPanelBase)(this)).u_ComText_ConditionTitleTextMeshProUGUI)).color = (CultivationConstants.ColorDayEntryConditionTitleNotAchieved);
					return;
				case 3:
					((TMP_Text)(((CultivationDayEntryPanelBase)(this)).u_ComText_ConditionTitleTextMeshProUGUI)).text = (string)(string.Empty);
					return;
				case 7:
					num = ((ExprUtility.Or((flag2 ? 1 : 0), (flag ? 1 : 0)) == 0) ? 1 : 6);
					break;
				case 6:
					((TMP_Text)(((CultivationDayEntryPanelBase)(this)).u_ComText_ConditionTitleTextMeshProUGUI)).text = (string)(CultivationConstants.TextDayEntryConditionTitleAchieved);
					((Graphic)(((CultivationDayEntryPanelBase)(this)).u_ComText_ConditionTitleTextMeshProUGUI)).color = (CultivationConstants.ColorDayEntryConditionTitleAchieved);
					return;
				default:
					((CultivationDayEntryPanel)(this)).SetConditionComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					num = ((conditions == null) ? 3 : 11);
					break;
				case 10:
					flag3 = CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)eScheduleType));
					num3 = 0;
					goto IL_029d;
				case 2:
					if (num3 < conditions.Count)
					{
						num = 8;
						break;
					}
					goto IL_01c9;
				case 11:
					flag2 = (byte)(1) != 0;
					flag = (byte)(0) != 0;
					eScheduleType = ((CultivationComponent)(cultivationComponent)).GetScheduleType();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_020f;
				case 5:
					flag |= conditions[num2].IsAchieved;
					num2 += 1;
					goto IL_020f;
				case 8:
					if (num3 < _conditionComponents.Count)
					{
						num = 13;
						break;
					}
					goto IL_01c9;
				case 9:
					if (num2 < _conditionComponents.Count)
					{
						num = 5;
						break;
					}
					goto IL_02b5;
				case 0:
					if (num2 < conditions.Count)
					{
						num = 9;
						break;
					}
					goto IL_02b5;
				case 12:
					{
						((TMP_Text)(((CultivationDayEntryPanelBase)(this)).u_ComText_ConditionTitleTextMeshProUGUI)).text = (string)(CultivationConstants.TextDayEntryConditionTitleNormal);
						((Graphic)(((CultivationDayEntryPanelBase)(this)).u_ComText_ConditionTitleTextMeshProUGUI)).color = (CultivationConstants.ColorDayEntryConditionTitleNormal);
						return;
					}
					IL_02b5:
					num = 10;
					break;
					IL_020f:
					num = 0;
					break;
					IL_01c9:
					num = (flag3 ? 7 : 12);
					break;
					IL_029d:
					num = 2;
					break;
				}
			}
		}

		private void CheckNewIntelligenceTips()
		{
			CultivationScriptComponent cultivationScriptComponent = default;
						goto __obf_state_799_default;
			__obf_state_799_2:
				((CultivationScriptComponent)(cultivationScriptComponent)).SetPreviousEnemyInfoUnlockStatus((EBattleIntelType)(0));
				goto IL_002a;
			__obf_state_799_default:
				cultivationScriptComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp();
				if (_isNewWeek)
				{
					goto __obf_state_799_2;
				}
				goto IL_002a;
			__obf_state_799_0:
				{
					((TextRolling)(((CultivationDayEntryPanelBase)(this)).u_ComTxt_NumeratorTextRolling)).ResetToLine((((CultivationScriptComponent)(cultivationScriptComponent)).GetPreviousEnemyInfoUnlockStatus().Item2));
					return;
				}
			IL_002a:
				goto __obf_state_799_0;


		}

		private static bool IsNewWeek()
		{
			int num = 0;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)cultivationCalendarDateData.ScheduleType));
				case 1:
					return (byte)(0) != 0;
				}
				CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
				int num2 = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetLastScheduleID((cultivationComponent.ScheduleID));
				cultivationCalendarDateData = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetCalendarDate((num2));
				num = ((cultivationCalendarDateData != null) ? 2 : 1);
			}
		}
	}
}
