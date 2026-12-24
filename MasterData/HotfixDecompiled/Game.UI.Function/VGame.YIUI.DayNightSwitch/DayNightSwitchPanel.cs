namespace VGame.YIUI.DayNightSwitch
{
	[PanelEvent]
	public sealed class DayNightSwitchPanel : DayNightSwitchPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DayNightSwitchPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DayNightSwitchPanel dayNightSwitchPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((DayNightSwitchPanelBase)(dayNightSwitchPanel)).u_ComUIAnimationAdapter)).Play((string)("UI_DayNightSwitchPanel_Hide"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006f;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006f:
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
		private struct <OnOpen>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DayNightSwitchPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DayNightSwitchPanel dayNightSwitchPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00a8;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((DayNightSwitchPanel)(dayNightSwitchPanel)).Update();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00a8:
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
		private struct <OnOpenTween>d__6 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DayNightSwitchPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DayNightSwitchPanel dayNightSwitchPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 4);
					ETTask eTTask = default;
					cfg.Cultivation.EWeatherType weatherType = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((DayNightSwitchPanelBase)(dayNightSwitchPanel)).u_ComUIAnimationAdapter)).Play((string)("UI_DayNightSwitchPanel_Sun_Night_Show"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01c4;
						case 5:
							weatherType = dayNightSwitchPanel._weatherType;
							num2 = ((weatherType == (cfg.Cultivation.EWeatherType)(1)) ? 3 : 2);
							continue;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0151;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c4;
						case 10:
							((ETTask)(eTTask)).GetResult();
							break;
						case 6:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((DayNightSwitchPanelBase)(dayNightSwitchPanel)).u_ComUIAnimationAdapter)).Play((string)("UI_DayNightSwitchPanel_Rian_Night_Show"), (((byte)(1))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0151;
						case 9:
							((ETTask)(eTTask)).GetResult();
							break;
						case 7:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 1);
							continue;
						case 2:
							{
								if (weatherType != (cfg.Cultivation.EWeatherType)2)
								{
									break;
								}
								num2 = 6;
								continue;
							}
							IL_0151:
							num2 = 9;
							continue;
							IL_01c4:
							num2 = 10;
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

		private cfg.Cultivation.EWeatherType _weatherType;

		private const string DayToNightSunShow = "UI_DayNightSwitchPanel_Sun_Night_Show";

		private const string DayToNightRainShow = "UI_DayNightSwitchPanel_Rian_Night_Show";

		private const string CloseAnim = "UI_DayNightSwitchPanel_Hide";

		private void Update()
		{
			int num = 7;
			CultivationCalendarDateData cultivationCalendarDateData = default;
			cfg.Cultivation.EWeatherType eWeatherType = default;
			cfg.Cultivation.CWeather cWeather = default;
			cfg.Cultivation.EActionStage eActionStage = default;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.Error((string)(ZString.Format((string)("[DayNightSwitchPanel] 天气数据缺失 ID:{0}"), (cultivationCalendarDateData.WeatherID))));
					return;
				case 2:
					eWeatherType = ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
					num = ((eWeatherType == (cfg.Cultivation.EWeatherType)(1)) ? 1 : 0);
					break;
				case 0:
					if (eWeatherType != (cfg.Cultivation.EWeatherType)2)
					{
						return;
					}
					num = 8;
					break;
				case 1:
					((DayNightSwitchPanelBase)(this)).ApplyStateWeather((DayNightSwitchPanelBase.EWeather)(0));
					return;
				case 8:
					((DayNightSwitchPanelBase)(this)).ApplyStateWeather((DayNightSwitchPanelBase.EWeather)(1));
					return;
				case 6:
					if (eActionStage != (cfg.Cultivation.EActionStage)2)
					{
						return;
					}
					num = 4;
					break;
				case 5:
					_weatherType = ((cfg.Cultivation.CWeather)(cWeather)).WeatherType;
					eActionStage = CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType));
					num = ((eActionStage != (cfg.Cultivation.EActionStage)ExprUtility.Xor((-2097817526), (-2097817525))) ? 6 : 2);
					break;
				default:
				{
					CultivationComponent cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					CultivationArchiveComponent cultivationArchiveComponent = ((CultivationComponent)(cultivationComponent)).ArchiveComp();
					eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
					int num2 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
					cultivationCalendarDateData = ((CultivationArchiveComponent)(cultivationArchiveComponent)).GetCalendarDate((num2));
					cWeather = ((cfg.Cultivation.TbWeather)(((Tables)(CfgManager.tables)).TbWeather)).GetOrDefault((cultivationCalendarDateData.WeatherID));
					num = ((cWeather == null) ? 3 : 5);
					break;
				}
				case 4:
					((DayNightSwitchPanelBase)(this)).ApplyStateWeather((DayNightSwitchPanelBase.EWeather)(2));
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__5))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__6))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__6 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__7))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseAction()
		{
		}
	}
}
