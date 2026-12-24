namespace VGame.YIUI.CultivateJumpSchedule
{
	[PanelEvent]
	public sealed class CultivateJumpSchedulePanel : CultivateJumpSchedulePanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoJumpAsync>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int targetScheduleId;

			public int targetStageInt;

			private Scene <scene>5__2;

			private CultivationComponent <cultivation>5__3;

			private bool <overlayOpened>5__4;

			private object <>7__wrap4;

			private int <>7__wrap5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = 1;
					ETTask eTTask = default;
					ETTask<bool> eTTask2 = default;
					object obj2 = default;
					Exception source = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							<cultivation>5__3 = ((Entity)(<scene>5__2)).CultivationComp();
							num2 = ((<cultivation>5__3 != null) ? 4 : 0);
							continue;
						case 5:
							Log.Warning((string)("[CultivateJumpSchedule] DoJumpAsync 启动时 ClientScene 为空，已中止"));
							goto end_IL_002b;
						case 6:
							<scene>5__2 = YIUIComponent.ClientScene;
							num2 = ((<scene>5__2 != null) ? 2 : 5);
							continue;
						case 4:
							Log.LogInfo((string)("[CultivateJumpSchedule] 跳转开始 targetScheduleId={0} targetStage={1}"), (targetScheduleId), (targetStageInt));
							<overlayOpened>5__4 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							<>7__wrap4 = null;
							<>7__wrap5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_01d3;
						case 3:
							if (num != 5)
							{
								num2 = 6;
								continue;
							}
							num2 = 8;
							break;
						case 0:
						{
							Log.Warning((string)("[CultivateJumpSchedule] DoJumpAsync 启动时 Cultivation 为空，已中止"));
							int num3 = 0;
							int num4 = 0;
							TraceRt.ViewEnter((0x81A50A6 ^ 210254171));
							UIHelper.ShowTips((string)("当前不在养成中，无法跳转日程"), (TipsMode)(num3), (num4));
							TraceRt.ViewExit();
							goto end_IL_002b;
						}
						default:
							{
								if ((uint)num > (uint)ExprUtility.Add((2018297415), (-2018297411)))
								{
									num2 = 3;
									continue;
								}
								goto IL_01d3;
							}
							IL_01d3:
							try
							{
								num2 = num switch
								{
									2 => 13, 
									4 => 14, 
									3 => 9, 
									1 => 5, 
									0 => 12, 
									_ => 1, 
								};
								while (true)
								{
									switch (num2)
									{
									case 6:
										num = (<>1__state = 2);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 5:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0759;
									case 2:
									{
										((ETTask)(eTTask)).GetResult();
										<overlayOpened>5__4 = (byte)(1) != 0;
										string text2 = ZString.Concat((string)("gm:CultivateSetScheduleId("), (targetScheduleId), (string)(")"));
										Log.LogInfo((string)("[CultivateJumpSchedule] 发送 GM 命令: {0}"), (string)(text2));
										((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke((new Evt_SR_SendGMCmd
										{
											Command = text2
										}));
										eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((1000), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 16;
											continue;
										}
										goto IL_0741;
									}
									case 12:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_025f;
									case 7:
										num = (<>1__state = 4);
										<>u__1 = eTTask2;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
										return;
									case 14:
										eTTask2 = (ETTask<bool>)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0547;
									case 16:
										num = (<>1__state = 3);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 8:
									{
										((ETTask)(eTTask)).GetResult();
										ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
										Scene scene = <scene>5__2;
										Evt_ShowUIPanel<Color, float, float> evt_ShowUIPanel = new Evt_ShowUIPanel<Color, float, float>
										{
											PanelName = "ColorOverlayPanel",
											p1 = Color.black,
											p2 = -1530698754,
											p3 = -1530698754
										};
										TraceRt.ViewEnter((369756676));
										ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
										TraceRt.ViewExit();
										eTTask = ((ETTask)(eTTask3)).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 6;
											continue;
										}
										goto IL_05d4;
									}
									case 0:
										((ETTask)(eTTask)).GetResult();
										eTTask2 = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationComponent)(<cultivation>5__3)).NetworkComp())).RequestCultivateInfo())).GetAwaiter();
										if (!((ETTask<bool>)(eTTask2)).IsCompleted)
										{
											num2 = 7;
											continue;
										}
										goto IL_0547;
									case 9:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_0741;
									case 15:
										if (!((ETTask<bool>)(eTTask2)).GetResult())
										{
											num2 = 3;
											continue;
										}
										goto IL_074d;
									case 13:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_05d4;
									case 4:
										((ETTask)(eTTask)).GetResult();
										eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("GMPanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 11;
											continue;
										}
										goto IL_0759;
									default:
										eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("CultivateJumpSchedulePanel"), (((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 17;
											continue;
										}
										goto IL_025f;
									case 11:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 3:
										Log.LogError((string)("[CultivateJumpSchedule] RequestCultivateInfo 失败"));
										goto IL_074d;
									case 17:
										num = (<>1__state = 0);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 10:
										{
											string text = ZString.Concat((string)("gm:CultivateSetStage("), (targetStageInt), (string)(",0,0)"));
											Log.LogInfo((string)("[CultivateJumpSchedule] 发送 GM 命令: {0}"), (string)(text));
											((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke((new Evt_SR_SendGMCmd
											{
												Command = text
											}));
											Log.LogInfo((string)("[CultivateJumpSchedule] 跳转完成 targetScheduleId={0} targetStage={1}"), (targetScheduleId), (targetStageInt));
											break;
										}
										IL_0741:
										num2 = 0;
										continue;
										IL_074d:
										num2 = 10;
										continue;
										IL_0759:
										num2 = 8;
										continue;
										IL_05d4:
										num2 = 2;
										continue;
										IL_0547:
										num2 = 15;
										continue;
										IL_025f:
										num2 = 4;
										continue;
									}
									break;
								}
							}
							catch (object obj)
							{
								obj2 = 0 switch
								{
									_ => <>7__wrap4 = obj, 
								};
							}
							num2 = 4;
							break;
						}
						while (true)
						{
							switch (num2)
							{
							case 3:
								((ETTask)(eTTask)).GetResult();
								goto IL_08a8;
							case 2:
								num = (<>1__state = 5);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 7:
								throw obj2;
							case 0:
							{
								Exception obj3 = obj2 as Exception;
								if (obj3 == null)
								{
									source = obj3;
									num2 = 7;
								}
								else
								{
									source = obj3;
									num2 = 9;
								}
								continue;
							}
							case 9:
								ExceptionDispatchInfo.Capture(source).Throw();
								goto IL_0850;
							default:
								if (<overlayOpened>5__4)
								{
									num2 = 6;
									continue;
								}
								goto IL_08a8;
							case 1:
								obj2 = <>7__wrap4;
								if (obj2 != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0850;
							case 8:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_098f;
							case 6:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync((string)("ColorOverlayPanel"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_098f;
							case 5:
								{
									<>7__wrap4 = null;
									break;
								}
								IL_08a8:
								num2 = 1;
								continue;
								IL_098f:
								num2 = 3;
								continue;
								IL_0850:
								num2 = 5;
								continue;
							}
							break;
						}
						break;
						continue;
						end_IL_002b:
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
					<scene>5__2 = null;
					<cultivation>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
				<cultivation>5__3 = null;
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

			public CultivateJumpSchedulePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivateJumpSchedulePanel cultivateJumpSchedulePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 11 : 2);
					int num3 = default;
					ETTask eTTask = default;
					cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
					CultivationComponent cultivationComponent = default;
					Scene clientScene = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							((TMP_Text)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComText_CurrentStage)).text = (string)("夜晚");
							num3 = 1;
							goto IL_0210;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((TMP_Text)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComText_CurrentStage)).text = (string)("未知");
							num3 = 0;
							goto IL_0210;
						case 1:
							num2 = ((CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)eScheduleStageType)) == (cfg.Cultivation.EActionStage)(1)) ? 6 : 9);
							continue;
						case 4:
						{
							int num4 = 0;
							int num5 = 0;
							TraceRt.ViewEnter((288984588));
							UIHelper.ShowTips((string)("当前不在养成中，无法跳转日程"), (TipsMode)(num4), (num5));
							TraceRt.ViewExit();
							((BasePanel)(cultivateJumpSchedulePanel)).Close((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
							flag = (byte)(1) != 0;
							break;
						}
						case 6:
							((TMP_Text)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComText_CurrentStage)).text = (string)("白天");
							num3 = 0;
							goto IL_0210;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_025a;
						case 8:
							cultivationComponent = ((Entity)(clientScene)).CultivationComp();
							goto IL_01ef;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025a;
						case 10:
						{
							int num6 = ((CultivationComponent)(cultivationComponent)).GetScheduleID();
							((TMP_Text)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComText_CurrentScheduleId)).text = (string)(num6.ToString());
							eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
							num2 = (((int)eScheduleStageType > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
							continue;
						}
						case 5:
							((ETTask)(eTTask)).GetResult();
							clientScene = YIUIComponent.ClientScene;
							cultivationComponent = null;
							if (clientScene != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_01ef;
						case 3:
							{
								((TMP_Dropdown)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComDropdown_TargetStage)).ClearOptions();
								((TMP_Dropdown)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComDropdown_TargetStage)).AddOptions((List<TMP_Dropdown.OptionData>)(new List<TMP_Dropdown.OptionData>
								{
									new TMP_Dropdown.OptionData("白天"),
									new TMP_Dropdown.OptionData("夜晚")
								}));
								((TMP_Dropdown)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComDropdown_TargetStage)).value = (num3);
								((TMP_Dropdown)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComDropdown_TargetStage)).RefreshShownValue();
								((TMP_InputField)(((CultivateJumpSchedulePanelBase)(cultivateJumpSchedulePanel)).u_ComInput_TargetScheduleId)).text = (string)(string.Empty);
								flag = (byte)(1) != 0;
								break;
							}
							IL_01ef:
							num2 = ((cultivationComponent != null) ? 10 : 4);
							continue;
							IL_0210:
							num2 = 3;
							continue;
							IL_025a:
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

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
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

		protected override void OnEventButton_CancelAction()
		{
			((BasePanel)(this)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventButton_CloseAction()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
		}

		protected override void OnEventButton_ConfirmAction()
		{
			int num = 19;
			int num2 = default;
			int result = default;
			cfg.Cultivation.EScheduleStageType eScheduleStageType = default;
			CultivationComponent cultivationComponent = default;
			string text2 = default;
			Scene clientScene = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num11 = 0;
					int num12 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Add((357849709), (-323988915))));
					UIHelper.ShowTips((string)("比赛/结算阶段不可跳转，请先结束当前阶段"), (TipsMode)(num11), (num12));
					TraceRt.ViewExit();
					return;
				}
				case 10:
					num2 = 70;
					goto IL_015f;
				case 15:
				{
					string text = ZString.Format((string)("日程 ID {0} 不在配置表中"), (result));
					int num7 = ExprUtility.Multiply((-1691519837), (0));
					int num8 = 0;
					TraceRt.ViewEnter((301531864));
					UIHelper.ShowTips((string)(text), (TipsMode)(num7), (num8));
					TraceRt.ViewExit();
					return;
				}
				case 12:
				{
					int num5 = 0;
					int num6 = 0;
					TraceRt.ViewEnter((ExprUtility.Add((121460596), (308572551))));
					UIHelper.ShowTips((string)("请输入目标日程 ID"), (TipsMode)(num5), (num6));
					TraceRt.ViewExit();
					return;
				}
				case 14:
					eScheduleStageType = ((CultivationComponent)(cultivationComponent)).GetScheduleStage();
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)ExprUtility.Add((1441111153), (-1441110643)))
					{
						num = 5;
						break;
					}
					goto IL_02a8;
				case 8:
					num = ((!int.TryParse(text2, out result)) ? 18 : 11);
					break;
				case 17:
					text2 = text2.Trim();
					goto IL_013b;
				case 11:
					num = ((((cfg.Cultivation.TbCultivationSchedule)(((Tables)(CfgManager.tables)).TbCultivationSchedule)).GetOrDefault((result)) != null) ? 13 : 15);
					break;
				case 9:
					if (eScheduleStageType == (cfg.Cultivation.EScheduleStageType)990)
					{
						goto IL_02a8;
					}
					num = 16;
					break;
				case 16:
					text2 = ((TMP_InputField)(((CultivateJumpSchedulePanelBase)(this)).u_ComInput_TargetScheduleId)).text;
					if (text2 != null)
					{
						num = 17;
						break;
					}
					goto IL_013b;
				case 6:
					num2 = ExprUtility.Add((-201418147), (201418157));
					goto IL_015f;
				case 4:
					num = (string.IsNullOrEmpty(text2) ? 12 : 8);
					break;
				case 18:
				{
					int num9 = ExprUtility.Multiply((-1691519837), (0));
					int num10 = 0;
					TraceRt.ViewEnter((0x4557164D ^ 1341541335));
					UIHelper.ShowTips((string)("日程 ID 必须为整数"), (TipsMode)(num9), (num10));
					TraceRt.ViewExit();
					return;
				}
				case 13:
					num = ((((TMP_Dropdown)(((CultivateJumpSchedulePanelBase)(this)).u_ComDropdown_TargetStage)).value == ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 6);
					break;
				case 3:
					cultivationComponent = ((Entity)(clientScene)).CultivationComp();
					goto IL_02f4;
				default:
					clientScene = YIUIComponent.ClientScene;
					cultivationComponent = null;
					if (clientScene != null)
					{
						num = 3;
						break;
					}
					goto IL_02f4;
				case 5:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)520)
					{
						num = 7;
						break;
					}
					goto IL_02a8;
				case 1:
				{
					int num3 = 0;
					int num4 = 0;
					TraceRt.ViewEnter((262408424));
					UIHelper.ShowTips((string)("当前不在养成中，无法跳转日程"), (TipsMode)(num3), (num4));
					TraceRt.ViewExit();
					return;
				}
				case 7:
					if (eScheduleStageType != (cfg.Cultivation.EScheduleStageType)530)
					{
						num = 9;
						break;
					}
					goto IL_02a8;
				case 0:
					{
						((ETTask)(CultivateJumpSchedulePanel.DoJumpAsync((result), (num2)))).Coroutine();
						return;
					}
					IL_02f4:
					num = ((cultivationComponent != null) ? 14 : 1);
					break;
					IL_013b:
					num = 4;
					break;
					IL_015f:
					num = 0;
					break;
					IL_02a8:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<DoJumpAsync>d__9))]
		private unsafe static ETTask DoJumpAsync(int targetScheduleId, int targetStageInt)
		{
			<DoJumpAsync>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.targetScheduleId = targetScheduleId;
			obj.targetStageInt = targetStageInt;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
