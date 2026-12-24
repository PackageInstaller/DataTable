namespace VGame.YIUI.DungeonPrep
{
	public static class CommissionPrepUtil
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass4_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<ShowCancelPopup>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Func<ETTask> closeAction;

				public MessageBoxStyle style;

				public <>c__DisplayClass4_0 <>4__this;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass4_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 9 : 8);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = ((ETTask)(obj.onConfirm())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0141;
							case 4:
								num = (<>1__state = 1);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 6:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								if (obj.onConfirm == null)
								{
									break;
								}
								num2 = 0;
								continue;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_018b;
							case 5:
								eTTask = ((ETTask)(closeAction())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_018b;
							case 2:
								((ETTask)(eTTask)).GetResult();
								if (style == (MessageBoxStyle)(1))
								{
									num2 = 3;
									continue;
								}
								break;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0141;
							default:
								num2 = ((num == (1)) ? 7 : 5);
								continue;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0141:
								num2 = 1;
								continue;
								IL_018b:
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

			public Func<ETTask> onConfirm;

			[AsyncStateMachine(typeof(<<ShowCancelPopup>b__0>d))]
			internal unsafe ETTask <ShowCancelPopup>b__0(MessageBoxStyle style, Func<ETTask> closeAction)
			{
				<<ShowCancelPopup>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.closeAction = closeAction;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public static bool IsRunning()
		{
			int num = 4;
			CultivationStartupData cultivationStartupData = default;
			ScenarioComponent scenarioComponent = default;
			int valueOrDefault = default;
			int? num3 = default;
			Scene scene = default;
			object obj = default;
			while (true)
			{
				object obj2;
				int? num2;
				switch (num)
				{
				case 8:
					obj2 = null;
					goto IL_0126;
				case 11:
					num2 = ((CultivationStartupData)(cultivationStartupData)).ScriptID;
					goto IL_014d;
				case 3:
					if (((ScenarioComponent)(scenarioComponent)).IsMatchCommission())
					{
						num = 10;
						break;
					}
					goto IL_004a;
				case 10:
					return ((ScenarioComponent)(scenarioComponent)).IsCommissionRunning((valueOrDefault));
				case 0:
				{
					int? num4 = num3;
					valueOrDefault = num4.GetValueOrDefault();
					if (scenarioComponent != null)
					{
						num = 3;
						break;
					}
					goto IL_004a;
				}
				case 9:
					obj2 = ((Entity)(scene)).ScenarioComp();
					goto IL_0126;
				case 1:
					scenarioComponent = (ScenarioComponent)obj;
					num = ((scenarioComponent == null) ? 5 : 7);
					break;
				case 7:
				{
					CultivationStartupData startupData = scenarioComponent.StartupData;
					if (startupData == null)
					{
						cultivationStartupData = startupData;
						num = 2;
					}
					else
					{
						cultivationStartupData = startupData;
						num = 11;
					}
					break;
				}
				case 5:
					num2 = null;
					goto IL_014d;
				case 2:
					num2 = null;
					goto IL_014d;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 8;
					}
					else
					{
						scene = clientScene;
						num = 9;
					}
					break;
				}
				case 6:
					{
						return (byte)(0) != 0;
					}
					IL_0126:
					obj = obj2;
					num = 1;
					break;
					IL_004a:
					num = 6;
					break;
					IL_014d:
					num3 = num2;
					num = 0;
					break;
				}
			}
		}

		public static long GetRemainMinutes(long finishTs)
		{
			int num = 4;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 3:
					num2 = finishTs - ServerTimeUtil.GetCurrentUnixSeconds();
					if (num2 < ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 2;
						break;
					}
					goto IL_003f;
				case 2:
					num2 = 0;
					goto IL_003f;
				default:
					num = ((finishTs <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 3);
					break;
				case 0:
					{
						return (num2 + (0x7D30D9B4 ^ 2100353423)) / 60;
					}
					IL_003f:
					num = 0;
					break;
				}
			}
		}

		public static string BuildRemainText(long finishTs)
		{
			return ZString.Format((string)("委托进行中，剩余时间{0}分钟"), (CommissionPrepUtil.GetRemainMinutes((finishTs))));
		}

		public static void ApplyCountDown(RectTransform root, Tips_Commission_CountDown tips)
		{
			int num = 1;
			int num3 = default;
			ScenarioComponent scenarioComponent = default;
			bool flag = default;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num3 = ((CultivationStartupData)(scenarioComponent.StartupData)).ScriptID;
					goto IL_0114;
				case 8:
					((Tips_Commission_CountDown)(tips)).StopRemainCountDown();
					return;
				case 5:
					((GameObject)(((UnityEngine.Component)(root)).gameObject)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					goto IL_0051;
				case 6:
					cultivationCycleScriptDetailData = ((ScenarioComponent)(scenarioComponent)).GetCycleScript((num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (cultivationCycleScriptDetailData != null)
					{
						num = 4;
						break;
					}
					goto IL_0144;
				case 2:
					scenarioComponent = ((Entity)(YIUIComponent.ClientScene)).ScenarioComp();
					num3 = 0;
					if (scenarioComponent.StartupData != null)
					{
						num = 3;
						break;
					}
					goto IL_0114;
				default:
					flag = CommissionPrepUtil.IsRunning();
					if ((UnityEngine.Object)(root) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0051;
				case 9:
					num2 = ((CultivationCommissionData)(((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission)).FinishTs;
					goto IL_0144;
				case 4:
					if (((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission != null)
					{
						num = 9;
						break;
					}
					goto IL_0144;
				case 0:
					((UIBase)(tips)).SetActive(((flag ? ((byte)1) : ((byte)0))) != 0);
					num = (flag ? 2 : 8);
					break;
				case 7:
					{
						((Tips_Commission_CountDown)(tips)).BeginRemainCountDown((num2));
						return;
					}
					IL_0144:
					num = 7;
					break;
					IL_0051:
					if (tips == null)
					{
						return;
					}
					num = 0;
					break;
					IL_0114:
					num = 6;
					break;
				}
			}
		}

		public static void ShowCancelPopup(int scriptID, ScenarioComponent scenario, Func<ETTask> onConfirm)
		{
			int num = 0;
			CultivationCycleScriptDetailData cultivationCycleScriptDetailData = default;
			CultivationCommissionData cultivationCommissionData = default;
			<>c__DisplayClass4_0 obj = default;
			string text = default;
			long? num3 = default;
			while (true)
			{
				long? num5;
				switch (num)
				{
				case 2:
					num5 = null;
					goto IL_010f;
				case 1:
					num5 = null;
					goto IL_010f;
				case 3:
				{
					CultivationCommissionData cultivationCommissionData2 = ((CultivationCycleScriptDetailData)(cultivationCycleScriptDetailData)).Commission;
					if (cultivationCommissionData2 == null)
					{
						cultivationCommissionData = cultivationCommissionData2;
						num = 1;
					}
					else
					{
						cultivationCommissionData = cultivationCommissionData2;
						num = 6;
					}
					break;
				}
				case 5:
				{
					CultivationCycleScriptDetailData cultivationCycleScriptDetailData2 = ((ScenarioComponent)(scenario)).GetCycleScript((scriptID));
					if (cultivationCycleScriptDetailData2 == null)
					{
						cultivationCycleScriptDetailData = cultivationCycleScriptDetailData2;
						num = 4;
					}
					else
					{
						cultivationCycleScriptDetailData = cultivationCycleScriptDetailData2;
						num = 3;
					}
					break;
				}
				default:
					obj = new <>c__DisplayClass4_0();
					obj.onConfirm = onConfirm;
					text = CultivationViewUtil.GetScriptName((scriptID));
					num = ((scenario == null) ? 2 : 5);
					break;
				case 6:
					num5 = ((CultivationCommissionData)(cultivationCommissionData)).FinishTs;
					goto IL_010f;
				case 4:
					num5 = null;
					goto IL_010f;
				case 7:
					{
						long? num2 = num3;
						long num4 = CommissionPrepUtil.GetRemainMinutes((num2.GetValueOrDefault()));
						PopupData popupData = new PopupData
						{
							Title = ZString.Format((string)("{0} | 剩余时间：{1}分钟"), (string)(text), (num4)),
							ContentText = "提前结束委托<color=#E74270>不会获得任何奖励</color>，\n<color=#E74270>也不会返还消耗的体力和参赛证明耐久</color>，\n是否确定提前结束委托？",
							Style = (MessageBoxStyle)3,
							OkLabel = Lang.GetText((300743), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
							ConfirmBtnAudioId = 30008,
							CancelLabel = "取消",
							ConfirmBtnStyle = (BtnPopupStyle)(0),
							CancelBtnStyle = (BtnPopupStyle)3,
							PopupState = (CommonPopupState)(1),
							Callback = obj.<ShowCancelPopup>b__0
						};
						TraceRt.ViewEnter((440358098));
						UIHelper.ShowPopup((PopupData)(popupData));
						TraceRt.ViewExit();
						return;
					}
					IL_010f:
					num3 = num5;
					num = 7;
					break;
				}
			}
		}
	}
}
