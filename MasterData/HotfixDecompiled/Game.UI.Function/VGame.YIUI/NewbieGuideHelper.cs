namespace VGame.YIUI
{
	public class NewbieGuideHelper
	{
		[Event(SceneType.Client)]
		public class TriggerNewbieGuide : AEvent<Evt_UI_NewbieGuide>
		{
			protected override void Run(Scene scene, Evt_UI_NewbieGuide evt)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (evt.GuideID == 0)
						{
							return;
						}
						break;
					case 1:
					{
						ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
						Evt_NewbieGuideTrigger evt_NewbieGuideTrigger = new Evt_NewbieGuideTrigger
						{
							Type = (EGuideTriggerType)ExprUtility.Add((2018297415), (-2018297411)),
							Args = GuideTriggerArgs.ForGuideNotify((evt.GuideID), (ExprUtility.Multiply((-1691519837), (0)))),
							CompleteCallback = evt.CompleteCallback,
							ForceTrigger = evt.ForceTrigger,
							ForceCallComplete = evt.ForceCallComplete
						};
						TraceRt.ViewEnter((272914604));
						((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_NewbieGuideTrigger));
						TraceRt.ViewExit();
						return;
					}
					}
					num = 1;
				}
			}
		}

		[Event(SceneType.Client)]
		public class OpenNewbieGuideFacePopPanel : AAsyncEvent<Evt_UI_NewbieGuideOpenFacePop>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_UI_NewbieGuideOpenFacePop evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 3 : 0);
						ETTask eTTask = default;
						CTutorialTipsConf valueOrDefault = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0103;
							case 4:
							{
								NewbieGuideFacePopStyleData newbieGuideFacePopStyleData = new NewbieGuideFacePopStyleData
								{
									GuideID = evt.GuideID,
									StepID = evt.StepID,
									Config = valueOrDefault
								};
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<NewbieGuideFacePopStylePanel, NewbieGuideFacePopStyleData>((NewbieGuideFacePopStyleData)(newbieGuideFacePopStyleData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0103;
							}
							default:
								valueOrDefault = ((TbTutorialTipsConf)(((Tables)(CfgManager.tables)).TbTutorialTipsConf)).DataMap.GetValueOrDefault(evt.ParamId);
								num2 = ((valueOrDefault != null) ? 4 : 2);
								continue;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								Log.Error((string)(ZString.Format((string)("{0}TipsID不在表中,非法ID"), (evt.ParamId))));
								break;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0103:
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

			[AsyncStateMachine(typeof(<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_UI_NewbieGuideOpenFacePop evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class OpenNewbieGuideCompositePanel : AAsyncEvent<Evt_UI_NewbieGuideOpenComposite>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_UI_NewbieGuideOpenComposite evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 10 : 1);
						ETTask eTTask = default;
						NewbieGuideStyleData data = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 9:
								if (YIUIFramework.Singleton<PanelMgr>.Inst != null)
								{
									num2 = 11;
									break;
								}
								goto IL_021d;
							case 10:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0168;
							default:
								num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 6);
								break;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0194;
							case 3:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0030;
							case 8:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0030;
							case 5:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<NewbieGuideStylePanel, NewbieGuideStyleData>((NewbieGuideStyleData)(data), (EWindowOpenOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 7;
									break;
								}
								goto IL_0194;
							case 11:
								if (((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<NewbieGuideStylePanel>((((byte)(1))) != 0))
								{
									num2 = 4;
									break;
								}
								goto IL_021d;
							case 7:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								data = evt.Data;
								if (data == null)
								{
									goto end_IL_0030;
								}
								num2 = 9;
								break;
							case 4:
								{
									eTTask = ((ETTask)(((NewbieGuideStylePanel)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<NewbieGuideStylePanel>())).RefreshComposite((NewbieGuideStyleData)(data)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										break;
									}
									goto IL_0168;
								}
								IL_021d:
								num2 = 5;
								break;
								IL_0168:
								num2 = 3;
								break;
								IL_0194:
								num2 = 8;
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
						<>1__state = -2;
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

			[AsyncStateMachine(typeof(<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_UI_NewbieGuideOpenComposite evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class CloseNewbieGuideCompositePanel : AAsyncEvent<Evt_UI_NewbieGuideCloseComposite>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 6 : 4);
						ETTask eTTask = default;
						NewbieGuideStylePanel newbieGuideStylePanel = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num2 = 3;
								continue;
							case 3:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<NewbieGuideStylePanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_017f;
							case 7:
								if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<NewbieGuideStylePanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
								{
									break;
								}
								num2 = 8;
								continue;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 8:
							{
								NewbieGuideStylePanel newbieGuideStylePanel2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<NewbieGuideStylePanel>();
								if (newbieGuideStylePanel2 == null)
								{
									newbieGuideStylePanel = newbieGuideStylePanel2;
									num2 = 1;
								}
								else
								{
									newbieGuideStylePanel = newbieGuideStylePanel2;
									num2 = 0;
								}
								continue;
							}
							default:
								if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
								{
									break;
								}
								num2 = 7;
								continue;
							case 6:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_017f;
							case 0:
								((NewbieGuideStylePanel)(newbieGuideStylePanel)).NotifyGraphStopped();
								goto case 1;
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_017f:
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

			[AsyncStateMachine(typeof(<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_UI_NewbieGuideCloseComposite evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}
	}
}
