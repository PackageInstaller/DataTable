namespace VGame.FunctionView
{
	[FriendOf(typeof(YIUIComponent))]
	public static class YIUIComponentSystem
	{
		[Event(SceneType.Client)]
		public class ShowPanelEvent : AAsyncEvent<Evt_ShowUIPanel>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ShowUIPanel evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 4 : 3);
						ETTask eTTask = default;
						PanelMgr panelMgr = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (panelMgr != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								eTTask = ((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync((string)(evt.PanelName), (EWindowOpenOption)(evt.WindowOpenOption)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0101;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0101;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0101:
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
			protected unsafe override ETTask Run(Scene scene, Evt_ShowUIPanel evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.ShowPanelEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		public class ShowPanelEvent<P1> : AAsyncEvent<Evt_ShowUIPanel<P1>>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ShowUIPanel<P1> evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					int num = <>1__state;
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b2;
						}
						PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
						if (panelMgr != null)
						{
							awaiter = ((ETTask)(panelMgr.OpenPanelAsync(evt.PanelName, evt.p1, (EWindowOpenOption)evt.WindowOpenOption))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00b2;
						}
						goto end_IL_0007;
						IL_00b2:
						((ETTask)(awaiter)).GetResult();
						end_IL_0007:;
					}
					catch (Exception ex)
					{
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
						return;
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

			[AsyncStateMachine(typeof(ShowPanelEvent<>.<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_ShowUIPanel<P1> evt)
			{
				<Run>d__0 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.evt = evt;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
			}
		}

		public class ShowPanelEvent<P1, P2> : AAsyncEvent<Evt_ShowUIPanel<P1, P2>>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ShowUIPanel<P1, P2> evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					int num = <>1__state;
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						}
						PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
						if (panelMgr != null)
						{
							awaiter = ((ETTask)(panelMgr.OpenPanelAsync(evt.PanelName, evt.p1, evt.p2, (EWindowOpenOption)evt.WindowOpenOption))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00bd;
						}
						goto end_IL_0007;
						IL_00bd:
						((ETTask)(awaiter)).GetResult();
						end_IL_0007:;
					}
					catch (Exception ex)
					{
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
						return;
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

			[AsyncStateMachine(typeof(ShowPanelEvent<, >.<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_ShowUIPanel<P1, P2> evt)
			{
				<Run>d__0 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.evt = evt;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
			}
		}

		public class ShowPanelEvent<P1, P2, P3> : AAsyncEvent<Evt_ShowUIPanel<P1, P2, P3>>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ShowUIPanel<P1, P2, P3> evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					int num = <>1__state;
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c8;
						}
						PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
						if (panelMgr != null)
						{
							awaiter = ((ETTask)(panelMgr.OpenPanelAsync(evt.PanelName, evt.p1, evt.p2, evt.p3, (EWindowOpenOption)evt.WindowOpenOption))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00c8;
						}
						goto end_IL_0007;
						IL_00c8:
						((ETTask)(awaiter)).GetResult();
						end_IL_0007:;
					}
					catch (Exception ex)
					{
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
						return;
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

			[AsyncStateMachine(typeof(ShowPanelEvent<, , >.<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_ShowUIPanel<P1, P2, P3> evt)
			{
				<Run>d__0 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.evt = evt;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
			}
		}

		public class ShowPanelEvent<P1, P2, P3, P4> : AAsyncEvent<Evt_ShowUIPanel<P1, P2, P3, P4>>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ShowUIPanel<P1, P2, P3, P4> evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					int num = <>1__state;
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d3;
						}
						PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
						if (panelMgr != null)
						{
							awaiter = ((ETTask)(panelMgr.OpenPanelAsync(evt.PanelName, evt.p1, evt.p2, evt.p3, evt.p4, (EWindowOpenOption)evt.WindowOpenOption))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00d3;
						}
						goto end_IL_0007;
						IL_00d3:
						((ETTask)(awaiter)).GetResult();
						end_IL_0007:;
					}
					catch (Exception ex)
					{
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
						return;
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

			[AsyncStateMachine(typeof(ShowPanelEvent<, , , >.<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_ShowUIPanel<P1, P2, P3, P4> evt)
			{
				<Run>d__0 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.evt = evt;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
			}
		}

		public class ShowPanelEvent<P1, P2, P3, P4, P5> : AAsyncEvent<Evt_ShowUIPanel<P1, P2, P3, P4, P5>>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ShowUIPanel<P1, P2, P3, P4, P5> evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					int num = <>1__state;
					try
					{
						ETTask awaiter;
						if (num == 0)
						{
							awaiter = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						}
						PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
						if (panelMgr != null)
						{
							awaiter = ((ETTask)(panelMgr.OpenPanelAsync(evt.PanelName, evt.p1, evt.p2, evt.p3, evt.p4, evt.p5, (EWindowOpenOption)evt.WindowOpenOption))).GetAwaiter();
							if (!((ETTask)(awaiter)).IsCompleted)
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = awaiter;
								<>t__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00de;
						}
						goto end_IL_0007;
						IL_00de:
						((ETTask)(awaiter)).GetResult();
						end_IL_0007:;
					}
					catch (Exception ex)
					{
						<>1__state = -2;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex));
						return;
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

			[AsyncStateMachine(typeof(ShowPanelEvent<, , , , >.<Run>d__0))]
			protected unsafe override ETTask Run(Scene scene, Evt_ShowUIPanel<P1, P2, P3, P4, P5> evt)
			{
				<Run>d__0 stateMachine = default;
				stateMachine.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				stateMachine.evt = evt;
				stateMachine.<>1__state = -1;
				stateMachine.<>t__builder.Start(ref stateMachine);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&stateMachine.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class ShowPanelWithOptionsEvent : AEvent<Evt_ShowUIPanelWithOptions>
		{
			protected override void Run(Scene scene, Evt_ShowUIPanelWithOptions evt)
			{
				PanelOpenHelper.OpenPanel((evt.Options));
			}
		}

		[Event(SceneType.Client)]
		public class Show3DPanelEvent : AAsyncEvent<Evt_Show3DUIPanel>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_Show3DUIPanel evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 2 : 6);
						ETTask eTTask = default;
						GameObject gameObject = default;
						PanelMgr panelMgr = default;
						Canvas canvas = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								((ETTask)(eTTask)).GetResult();
								break;
							default:
								gameObject = GameObject.FindGameObjectWithTag((string)(evt.TagName));
								if ((UnityEngine.Object)(gameObject) != (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								break;
							case 5:
								panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (panelMgr == null)
								{
									break;
								}
								num2 = 3;
								continue;
							case 3:
								eTTask = ((ETTask)(((PanelMgr)(panelMgr)).Open3DPanelAsync((string)(evt.PanelName), (Canvas)(canvas), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_008f;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 4:
								if (((GameObject)(gameObject)).TryGetComponent(out *(Canvas*)((UIntPtr)(&canvas))))
								{
									num2 = 5;
									continue;
								}
								break;
							case 2:
								{
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_008f;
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
			protected unsafe override ETTask Run(Scene scene, Evt_Show3DUIPanel evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.Show3DPanelEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class ClosePanelEvent : AAsyncEvent<Evt_CloseUIPanel>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_CloseUIPanel evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 4 : 3);
						ETTask eTTask = default;
						PanelMgr panelMgr = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (panelMgr != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								eTTask = ((ETTask)(((PanelMgr)(panelMgr)).ClosePanelAsync((string)(evt.PanelName), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(evt.WindowCloseOption)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0120;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0120;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0120:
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
			protected unsafe override ETTask Run(Scene scene, Evt_CloseUIPanel evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.ClosePanelEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class CloseUIPanelWithOutTweenEvent : AAsyncEvent<Evt_CloseUIPanelWithOutTween>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_CloseUIPanelWithOutTween evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 4 : 3);
						ETTask eTTask = default;
						PanelMgr panelMgr = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (panelMgr != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								eTTask = ((ETTask)(((PanelMgr)(panelMgr)).ClosePanelAsync((string)(evt.PanelName), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0123;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0123;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0123:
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
			protected unsafe override ETTask Run(Scene scene, Evt_CloseUIPanelWithOutTween evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.CloseUIPanelWithOutTweenEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class CloseTransitionUIPanelsEvent : AAsyncEvent<Evt_CloseTransitionUIPanels>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_CloseTransitionUIPanels evt;

				private string <openingPanelName>5__2;

				private PanelMgr <panelMgr>5__3;

				private List<CTransitionUI> <list>5__4;

				private int <i>5__5;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 9 : 3);
						string text = default;
						ETTask eTTask = default;
						Tables tables = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (!(text == <openingPanelName>5__2))
								{
									num2 = 2;
									continue;
								}
								goto IL_0167;
							default:
								<openingPanelName>5__2 = evt.OpeningPanelName;
								if (string.IsNullOrEmpty(<openingPanelName>5__2))
								{
									goto end_IL_0030;
								}
								num2 = 8;
								continue;
							case 12:
								<panelMgr>5__3 = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (<panelMgr>5__3 != null)
								{
									num2 = 5;
									continue;
								}
								goto end_IL_0030;
							case 2:
								if (((PanelMgr)(<panelMgr>5__3)).HasOpened((string)(text), (((byte)(1))) != 0))
								{
									num2 = 1;
									continue;
								}
								goto IL_0167;
							case 13:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								eTTask = ((ETTask)(((PanelMgr)(<panelMgr>5__3)).ClosePanelAsync((string)(text), ((((evt.DisableTween ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 13;
									continue;
								}
								goto IL_015b;
							case 7:
								text = ((CTransitionUI)(<list>5__4[<i>5__5])).UIName;
								if (!string.IsNullOrEmpty(text))
								{
									num2 = 0;
									continue;
								}
								goto IL_0167;
							case 10:
							{
								int num3 = <i>5__5;
								<i>5__5 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
								break;
							}
							case 4:
								if (<i>5__5 < <list>5__4.Count)
								{
									num2 = 7;
									continue;
								}
								goto end_IL_0030;
							case 11:
								((ETTask)(eTTask)).GetResult();
								goto IL_0167;
							case 6:
								if (((TbTransitionCloseUI)(((Tables)(tables)).TbTransitionCloseUI)).DataMap.ContainsKey(<openingPanelName>5__2))
								{
									num2 = 12;
									continue;
								}
								goto end_IL_0030;
							case 5:
								<list>5__4 = ((TbTransitionUI)(((Tables)(tables)).TbTransitionUI)).DataList;
								<i>5__5 = ExprUtility.Multiply((-1691519837), (0));
								break;
							case 9:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_015b;
							case 8:
								{
									tables = CfgManager.tables;
									if (tables != null)
									{
										num2 = 6;
										continue;
									}
									goto end_IL_0030;
								}
								IL_0167:
								num2 = 10;
								continue;
								IL_015b:
								num2 = 11;
								continue;
							}
							num2 = 4;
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
						<openingPanelName>5__2 = null;
						<panelMgr>5__3 = null;
						<list>5__4 = null;
						((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
						return;
					}
					switch (0)
					{
					}
					<>1__state = -2;
					<openingPanelName>5__2 = null;
					<panelMgr>5__3 = null;
					<list>5__4 = null;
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
			protected unsafe override ETTask Run(Scene scene, Evt_CloseTransitionUIPanels evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.CloseTransitionUIPanelsEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class PlayCloseUITweenEvent : AAsyncEvent<Evt_PlayCloseUITween>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_PlayCloseUITween evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num != 0) ? 4 : 3);
						ETTask eTTask = default;
						PanelMgr panelMgr = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (panelMgr != null)
								{
									num2 = 2;
									continue;
								}
								break;
							case 2:
								eTTask = ((ETTask)(((PanelMgr)(panelMgr)).PlayClosePanelTween((string)(evt.PanelName)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00f6;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00f6;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00f6:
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
			protected unsafe override ETTask Run(Scene scene, Evt_PlayCloseUITween evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.PlayCloseUITweenEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class ShowMiniLoadingEvent : AEvent<Evt_ShowMiniLoading>
		{
			protected override void Run(Scene scene, Evt_ShowMiniLoading evt)
			{
				int num = 2;
				object obj = default;
				while (true)
				{
					string text2;
					switch (num)
					{
					default:
						text2 = evt.Content;
						if (text2 == null)
						{
							obj = text2;
							num = 0;
							break;
						}
						goto IL_003f;
					case 0:
						text2 = string.Empty;
						goto IL_003f;
					case 1:
						{
							string text = (string)obj;
							((YIUIMiniLoadingHelper)(YIUIMiniLoadingHelper.Instance)).Show((evt.Code), ((evt.ShowMask ? ((byte)1) : ((byte)0))) != 0, (string)(text), ((evt.ShowLoad ? ((byte)1) : ((byte)0))) != 0, (1913848805));
							return;
						}
						IL_003f:
						obj = text2;
						num = 1;
						break;
					}
				}
			}
		}

		[Event(SceneType.Client)]
		public class HideMiniLoadingEvent : AEvent<Evt_HideMiniLoading>
		{
			protected override void Run(Scene scene, Evt_HideMiniLoading evt)
			{
				((YIUIMiniLoadingHelper)(YIUIMiniLoadingHelper.Instance)).Hide((evt.Code));
			}
		}

		[Event(SceneType.Client)]
		public class UILayerActiveEvent : AAsyncEvent<Evt_UILayerActive>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_UILayerActive evt;

				private unsafe void MoveNext()
				{
					try
					{
						int num = 0;
						PanelMgr panelMgr = default;
						while (true)
						{
							switch (num)
							{
							default:
								panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (panelMgr != null)
								{
									goto IL_0023;
								}
								break;
							case 1:
								((PanelMgr)(panelMgr)).SetLayerActive((EPanelLayer)(evt.layer), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								break;
							}
							break;
							IL_0023:
							num = 1;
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
			protected unsafe override ETTask Run(Scene scene, Evt_UILayerActive evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.UILayerActiveEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class CloseAllPanelEvent : AAsyncEvent<Evt_CloseAllUIPanel>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				private unsafe void MoveNext()
				{
					try
					{
						int num = 0;
						PanelMgr panelMgr = default;
						while (true)
						{
							switch (num)
							{
							default:
								panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (panelMgr != null)
								{
									goto IL_0023;
								}
								break;
							case 1:
								((PanelMgr)(panelMgr)).CloseAllPanel();
								break;
							}
							break;
							IL_0023:
							num = 1;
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
			protected unsafe override ETTask Run(Scene scene, Evt_CloseAllUIPanel evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.CloseAllPanelEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class CloseAllPanelExceptOneEvent : AAsyncEvent<Evt_CloseAllUIPanelExceptOne>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_CloseAllUIPanelExceptOne evt;

				private unsafe void MoveNext()
				{
					try
					{
						int num = 0;
						PanelMgr panelMgr = default;
						while (true)
						{
							switch (num)
							{
							default:
								panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
								if (panelMgr != null)
								{
									goto IL_0023;
								}
								break;
							case 1:
								((PanelMgr)(panelMgr)).CloseAllPanelExceptOne((string)(evt.PanelName));
								break;
							}
							break;
							IL_0023:
							num = 1;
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
			protected unsafe override ETTask Run(Scene scene, Evt_CloseAllUIPanelExceptOne evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.CloseAllPanelExceptOneEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class HomePanelEvent : AAsyncEvent<Evt_HomePanel>
		{
			protected override ETTask Run(Scene scene, Evt_HomePanel evt)
			{
				int num = 2;
				PanelMgr panelMgr = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ETTask.CompletedTask;
					case 1:
						return ((PanelMgr)(panelMgr)).HomePanel((string)(evt.PanelName), (((byte)(1))) != 0);
					}
					panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					num = ((panelMgr == null) ? 0 : 1);
				}
			}
		}

		[Event(SceneType.Client)]
		public class DestoryCachePanelEvent : AEvent<Evt_DestoryAllCachePanel>
		{
			protected override void Run(Scene scene, Evt_DestoryAllCachePanel evt)
			{
				int num = 1;
				PanelMgr panelMgr = default;
				while (true)
				{
					switch (num)
					{
					default:
						panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
						if (panelMgr == null)
						{
							return;
						}
						break;
					case 0:
						((PanelMgr)(panelMgr)).DestroyAllCachePanel();
						return;
					}
					num = 0;
				}
			}
		}

		[Event(SceneType.Client)]
		public class ClearAllPooledUIElementsEvent : AEvent<Evt_ClearAllPooledUIElements>
		{
			protected override void Run(Scene scene, Evt_ClearAllPooledUIElements evt)
			{
				int num = 0;
				PanelMgr panelMgr = default;
				YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return;
					default:
						panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
						if (panelMgr == null)
						{
							return;
						}
						num = 3;
						break;
					case 3:
					{
						YIUIAsyncObjectPoolManager yIUIAsyncObjectPoolManager2 = ((PanelMgr)(panelMgr)).AsyncPoolMgr;
						if (yIUIAsyncObjectPoolManager2 == null)
						{
							yIUIAsyncObjectPoolManager = yIUIAsyncObjectPoolManager2;
							num = 1;
						}
						else
						{
							yIUIAsyncObjectPoolManager = yIUIAsyncObjectPoolManager2;
							num = 2;
						}
						break;
					}
					case 2:
						((YIUIAsyncObjectPoolManager)(yIUIAsyncObjectPoolManager)).Clear();
						return;
					}
				}
			}
		}

		[Event(SceneType.Client)]
		public class RemoveAllScopedUIComponentsEvent : AEvent<Evt_RemoveAllScopedUIComponents>
		{
			protected override void Run(Scene scene, Evt_RemoveAllScopedUIComponents evt)
			{
				if (YIUIComponent.Instance != null)
				{
					switch (0)
					{
					}
					((YIUIComponent)(YIUIComponent.Instance)).RemoveScopedUIComponents();
				}
			}
		}

		[EntitySystem]
		public class VGame_ModelView_YIUIComponent_AwakeSystem : AwakeSystem<YIUIComponent>
		{
			protected override void Awake(YIUIComponent self)
			{
				YIUIComponentSystem.Awake((YIUIComponent)(self));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Init>d__22 : IAsyncStateMachine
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
					int num2 = num switch
					{
						3 => 4, 
						0 => 2, 
						1 => 9, 
						2 => 7, 
						_ => 12, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							((ETTask<bool>)(eTTask2)).GetResult();
							eTTask2 = ((ETTask<bool>)(((MgrCenter)(YIUIFramework.MonoSingleton<MgrCenter>.Inst)).Register((IManager)(YIUIFramework.Singleton<PanelMgr>.Inst)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_02ef;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0259;
						case 9:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 2:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e3;
						case 7:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ef;
						case 1:
							((ETTask<bool>)(eTTask2)).GetResult();
							eTTask2 = ((ETTask<bool>)(((MgrCenter)(YIUIFramework.MonoSingleton<MgrCenter>.Inst)).Register((IManager)(YIUIFramework.MonoSingleton<SchedulerMgr>.Inst)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_029f;
						case 5:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							((ETTask<bool>)(eTTask2)).GetResult();
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).InitPanelLayerBG())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0259;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						default:
						{
							((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).Invoke((default));
							YIUILoader.Instance = new VGameUILoader();
							YIUIEventInterface.Instance = new VGameUIEventInterface();
							YIUIMiniLoadingHelper.Instance = new VGameUIMiniLoadingHelper();
							SingletonMgr.Initialize();
							Scene clientScene = YIUIComponent.ClientScene;
							int num3 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((0x760DE685 ^ 2122954903));
							((Entity)(clientScene)).AddComponent<UIRedDotComponent>((((byte)num3)) != 0);
							TraceRt.ViewExit();
							Scene clientScene2 = YIUIComponent.ClientScene;
							int num4 = 0;
							TraceRt.ViewEnter((124663317));
							((Entity)(clientScene2)).AddComponent<OneShotRedDotComponent>((((byte)num4)) != 0);
							TraceRt.ViewExit();
							Scene clientScene3 = YIUIComponent.ClientScene;
							int num5 = 0;
							TraceRt.ViewEnter((232822776));
							((Entity)(clientScene3)).AddComponent<ShopBuyRedDotComponent>((((byte)num5)) != 0);
							TraceRt.ViewExit();
							eTTask2 = ((ETTask<bool>)(((MgrCenter)(YIUIFramework.MonoSingleton<MgrCenter>.Inst)).Register((IManager)(YIUIFramework.Singleton<CountDownMgr>.Inst)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02e3;
						}
						case 11:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								InteractionBlock.Register((Func<IInteractionBlockScope>)(new Func<IInteractionBlockScope>(LayerBlockScope.Create)));
								break;
							}
							IL_0259:
							num2 = 6;
							continue;
							IL_02ef:
							num2 = 3;
							continue;
							IL_02e3:
							num2 = 1;
							continue;
							IL_029f:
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

		[EntitySystem]
		private static void Awake(this YIUIComponent self)
		{
			YIUIComponent.Instance = self;
			YIUIComponent.ClientScene = ((Entity)(self)).ClientScene();
			YIUIComponentSystem.LoadEvents((YIUIComponent)(self));
		}

		[AsyncStateMachine(typeof(<Init>d__22))]
		public unsafe static ETTask Init(this YIUIComponent self)
		{
			<Init>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(YIUIComponentSystem.<Init>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static T GetUIComponent<T>(this YIUIComponent self) where T : Entity, IAwake, new()
		{
			TraceRt.ViewEnter((100594708));
			T orAddComponent = self.GetOrAddComponent<T>();
			TraceRt.ViewExit();
			return orAddComponent;
		}

		public static void RemoveScopedUIComponents(this YIUIComponent self)
		{
			switch (0)
			{
			default:
			{
				List<System.Type>.Enumerator enumerator = ((IEnumerable<System.Type>)(((Entity)(self)).Components.Keys)).ToList().GetEnumerator();
				try
				{
					System.Type current = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 0:
								if (!current.IsDefined(typeof(YIUIRetainedComponentAttribute), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0))
								{
									num = 1;
									continue;
								}
								break;
							case 1:
							{
								System.Type type2 = current;
								TraceRt.ViewEnter((44520249));
								((Entity)(self)).RemoveComponent((System.Type)(type2));
								TraceRt.ViewExit();
								break;
							}
							default:
								current = enumerator.Current;
								if (!(current == typeof(EventDispatcherComponent)))
								{
									num = 0;
									continue;
								}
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

		private unsafe static void LoadEvents(this YIUIComponent self)
		{
			switch (0)
			{
			default:
			{
				HashSet<System.Type> hashSet = ((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).GetTypes((System.Type)(typeof(PanelEvent)));
				HashSet<System.Type> hashSet2 = new HashSet<System.Type>();
				HashSet<System.Type>.Enumerator enumerator = hashSet.GetEnumerator();
				try
				{
					System.Type genericTypeDefinition = default;
					System.Type type3 = default;
					System.Type[] interfaces = default;
					int num2 = default;
					System.Type type2 = default;
					while (true)
					{
						int num = 12;
						while (true)
						{
							switch (num)
							{
							case 15:
								if (genericTypeDefinition == typeof(IYIUIOpen<, , , , >))
								{
									num = 11;
									continue;
								}
								goto IL_02a8;
							case 3:
								num = ((!(genericTypeDefinition == typeof(IYIUIOpen<, , >))) ? 6 : 1);
								continue;
							case 7:
								type3 = interfaces[num2];
								if (type3.IsGenericType)
								{
									num = 5;
									continue;
								}
								goto IL_02a8;
							case 12:
								if (!((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 8:
								break;
							case 13:
							{
								System.Type[] genericArguments2 = type3.GetGenericArguments();
								type2 = typeof(ShowPanelEvent<, >).MakeGenericType(genericArguments2);
								goto IL_0290;
							}
							case 0:
								((HashSet<System.Type>)(hashSet2)).Add((System.Type)(type2));
								Log.LogInfo((string)("RegisterEvent {0}"), (string)(type2.FullName));
								((ET.EventSystem)(ET.Singleton<ET.EventSystem>.Instance)).RegisterOneEvent2((System.Type)(type2), (SceneType)(1));
								goto IL_02a8;
							case 6:
								num = ((genericTypeDefinition == typeof(IYIUIOpen<, , , >)) ? 16 : 15);
								continue;
							case 17:
								num = ((!(genericTypeDefinition == typeof(IYIUIOpen<, >))) ? 3 : 13);
								continue;
							case 4:
								num2 += 1;
								goto IL_01c4;
							default:
								interfaces = ((HashSet<System.Type>.Enumerator*)((nint)(&enumerator)))->Current.GetInterfaces();
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_01c4;
							case 5:
								type2 = null;
								genericTypeDefinition = type3.GetGenericTypeDefinition();
								num = ((!(genericTypeDefinition == typeof(IYIUIOpen<>))) ? 17 : 10);
								continue;
							case 11:
							{
								System.Type[] genericArguments5 = type3.GetGenericArguments();
								type2 = typeof(ShowPanelEvent<, , , , >).MakeGenericType(genericArguments5);
								goto IL_0290;
							}
							case 16:
							{
								System.Type[] genericArguments4 = type3.GetGenericArguments();
								type2 = typeof(ShowPanelEvent<, , , >).MakeGenericType(genericArguments4);
								goto IL_0290;
							}
							case 10:
							{
								System.Type[] genericArguments3 = type3.GetGenericArguments();
								type2 = typeof(ShowPanelEvent<>).MakeGenericType(genericArguments3);
								goto IL_0290;
							}
							case 14:
								if (!((HashSet<System.Type>)(hashSet2)).Contains((System.Type)(type2)))
								{
									num = 0;
									continue;
								}
								goto IL_02a8;
							case 1:
							{
								System.Type[] genericArguments = type3.GetGenericArguments();
								type2 = typeof(ShowPanelEvent<, , >).MakeGenericType(genericArguments);
								goto IL_0290;
							}
							case 9:
								{
									if (!(type2 == null))
									{
										num = 14;
										continue;
									}
									goto IL_02a8;
								}
								IL_0290:
								num = 9;
								continue;
								IL_01c4:
								num = 8;
								continue;
								IL_02a8:
								num = 4;
								continue;
							}
							if (num2 >= interfaces.Length)
							{
								break;
							}
							num = 7;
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
	}
}
