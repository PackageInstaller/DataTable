namespace VGame.FunctionView
{
	[FriendOf(typeof(UILoadingComponent))]
	public static class UILoadingComponentSystem
	{
		[Event(SceneType.Client)]
		public class ShowLoadingWithOptionsEvent : AAsyncEvent<Evt_ShowLoadingWithOptions>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ShowLoadingWithOptions evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								ShaderPreLoader.StartLoadingShaderWarmup();
								eTTask = ((ETTask)(UILoadingComponentSystem.ShowLoading((UILoadingComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<UILoadingComponent>()), (evt.Options)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_004c;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_004c;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_004c:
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
			protected unsafe override ETTask Run(Scene scene, Evt_ShowLoadingWithOptions evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.ShowLoadingWithOptionsEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class HideLoadingWithOptionsEvent : AAsyncEvent<Evt_HideLoadingWithOptions>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_HideLoadingWithOptions evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								ShaderPreLoader.PauseShaderWarmup();
								eTTask = ((ETTask)(UILoadingComponentSystem.HideLoading((UILoadingComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<UILoadingComponent>()), (evt.Level), ((evt.ForceClose ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_004c;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_004c;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_004c:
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
			protected unsafe override ETTask Run(Scene scene, Evt_HideLoadingWithOptions evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.HideLoadingWithOptionsEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class ShowLoadingEvent : AAsyncEvent<Evt_ShowLoading>
		{
			[StructLayout(LayoutKind.Auto)]
			[CompilerGenerated]
			private struct <Run>d__0 : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public Evt_ShowLoading evt;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					try
					{
						int num2 = ((num == 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
							{
								UILoadingComponent uILoadingComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<UILoadingComponent>();
								LoadingOptions loadingOptions = new LoadingOptions
								{
									UIPath = evt.UIPath
								};
								eTTask = ((ETTask)(UILoadingComponentSystem.ShowLoading((UILoadingComponent)(uILoadingComponent), (loadingOptions)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0052;
							}
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0052;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0052:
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
			protected unsafe override ETTask Run(Scene scene, Evt_ShowLoading evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.evt = evt;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.ShowLoadingEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[Event(SceneType.Client)]
		public class HideCurLoadingEvent : AAsyncEvent<Evt_HideCurLoading>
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
						int num2 = ((num == 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								eTTask = ((ETTask)(UILoadingComponentSystem.HideLoading((UILoadingComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<UILoadingComponent>()), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_004c;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_004c;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_004c:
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
			protected unsafe override ETTask Run(Scene scene, Evt_HideCurLoading evt)
			{
				<Run>d__0 obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.HideCurLoadingEvent.<Run>d__0*)((UIntPtr)(&obj)));
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[EntitySystem]
		public class VGame_ModelView_UILoadingComponent_AwakeSystem : AwakeSystem<UILoadingComponent>
		{
			protected override void Awake(UILoadingComponent self)
			{
				UILoadingComponentSystem.Awake((UILoadingComponent)(self));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass11_0
		{
			public UILoadingComponent self;

			internal bool <HideLoading>b__0()
			{
				return (int)self.LoadingState > 2;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseLoading>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UILoadingComponent self;

			public string panelName;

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
						2 => 9, 
						0 => 0, 
						1 => 5, 
						_ => 4, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							((ETTask)(eTTask)).GetResult();
							((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
							((SceneComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<SceneComponent>())).SetIsLoading((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							eTTask = ((ETTask)(((SceneComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<SceneComponent>())).BeforeLoadingTasksFinish())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_010a;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010a;
						default:
						{
							UILoadingComponentSystem.PlayLoadingCloseSoundEffect((UILoadingComponent)(self), (string)(panelName));
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							Evt_PlayCloseUITween evt_PlayCloseUITween = new Evt_PlayCloseUITween
							{
								PanelName = panelName
							};
							TraceRt.ViewEnter((312339769));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_PlayCloseUITween));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0160;
						}
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0243;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0160;
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_CloseUIPanelWithOutTween evt_CloseUIPanelWithOutTween = new Evt_CloseUIPanelWithOutTween
							{
								PanelName = panelName
							};
							TraceRt.ViewEnter((378717489));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_CloseUIPanelWithOutTween));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0243;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_CloseUIPanelWithOutTween
								{
									PanelName = panelName
								}));
								UILoadingComponentSystem.MarkLoadingPanelClosed((string)(panelName));
								UILoadingComponentSystem.Reset((UILoadingComponent)(self));
								Log.LogInfo((string)("[Loading] 当前界面 {0} 结束关闭"), (string)(panelName));
								break;
							}
							IL_0243:
							num2 = 1;
							continue;
							IL_010a:
							num2 = 8;
							continue;
							IL_0160:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CreateMinLoopWaitTask>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UILoadingComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							self.MinLoopWaitToken = new ETCancellationToken();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((self.MinLoopWaitTime), (ETCancellationToken)(self.MinLoopWaitToken), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00e9;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e9;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								self.LoadingState = (ELoadingState)3;
								self.MinLoopWaitToken = null;
								break;
							}
							IL_00e9:
							num2 = 3;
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
		private struct <HideLoading>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UILoadingComponent self;

			public int loadingLevel;

			public bool forceClose;

			private <>c__DisplayClass11_0 <>8__1;

			private string <panelName>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 0 : 6);
					ETTask eTTask = default;
					ETCancellationToken eTCancellationToken = default;
					while (true)
					{
						switch (num2)
						{
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 20:
							if (<>8__1.self.ShouldWaitHide)
							{
								num2 = 13;
								break;
							}
							goto IL_03a0;
						default:
							num2 = ((num != (1)) ? 23 : 7);
							break;
						case 19:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_002c;
						case 14:
							((ETTask)(UILoadingComponentSystem.CloseLoading((UILoadingComponent)(<>8__1.self), (string)(<panelName>5__2)))).Coroutine();
							goto end_IL_002c;
						case 13:
							eTTask = ((ETTask)(UILoadingComponentSystem.CloseLoading((UILoadingComponent)(<>8__1.self), (string)(<panelName>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								break;
							}
							goto IL_00c6;
						case 17:
							((ETTask)(eTTask)).GetResult();
							goto IL_0196;
						case 15:
							((ETCancellationToken)(eTCancellationToken)).Cancel();
							goto case 12;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0358;
						case 3:
							Log.LogInfo((string)("[Loading] 当前界面 {0} 无法关闭，目标级别 {1} 低于当前级别 {2}"), (string)(<panelName>5__2), (loadingLevel), (<>8__1.self.LoadingOptions.Level));
							goto end_IL_002c;
						case 22:
							Log.LogInfo((string)("[Loading] 当前界面 {0} 处于 {1} 状态，需要重置非法数据"), (string)(<panelName>5__2), (ELoadingState)((int)<>8__1.self.LoadingState));
							UILoadingComponentSystem.Reset((UILoadingComponent)(<>8__1.self));
							UILoadingComponentSystem.MarkLoadingPanelClosed((string)(<panelName>5__2));
							goto end_IL_002c;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c6;
						case 18:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 23:
							<>8__1 = new <>c__DisplayClass11_0();
							<>8__1.self = self;
							<panelName>5__2 = <>8__1.self.LoadingOptions.UIPath;
							if (string.IsNullOrEmpty(<panelName>5__2))
							{
								goto end_IL_002c;
							}
							num2 = 8;
							break;
						case 8:
							num2 = ((loadingLevel < <>8__1.self.LoadingOptions.Level) ? 3 : 4);
							break;
						case 1:
							if (forceClose)
							{
								num2 = 5;
								break;
							}
							goto case 12;
						case 4:
							num2 = ((<>8__1.self.LoadingState != (ELoadingState)(4)) ? 9 : 10);
							break;
						case 12:
							num2 = 21;
							break;
						case 21:
							if ((int)<>8__1.self.LoadingState <= 2)
							{
								num2 = 2;
								break;
							}
							goto IL_0196;
						case 2:
							eTTask = ((ETTask)(ETTaskWaitUntil.WaitUntil((Func<bool>)((Func<bool>)(() => (int)<>8__1.self.LoadingState > 2)), (ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 18;
								break;
							}
							goto IL_0358;
						case 9:
							num2 = ((<>8__1.self.LoadingState == ELoadingState.Idle) ? 22 : 1);
							break;
						case 10:
							Log.LogInfo((string)("[Loading] 当前界面 {0} 处于 {1} 状态，无需重复关闭"), (string)(<panelName>5__2), (ELoadingState)((int)<>8__1.self.LoadingState));
							goto end_IL_002c;
						case 16:
							Log.LogInfo((string)("[Loading] 当前界面 {0} 开始关闭，级别：{1}，是否强制关闭：{2}"), (string)(<panelName>5__2), (ELoadingLevel)(loadingLevel), ((forceClose ? ((byte)1) : ((byte)0))) != 0);
							<>8__1.self.LoadingState = (ELoadingState)ExprUtility.Add((2018297415), (-2018297411));
							if (!<>8__1.self.LoadingOptions.DisableWaitHide)
							{
								num2 = 20;
								break;
							}
							goto IL_03a0;
						case 5:
							{
								ETCancellationToken minLoopWaitToken = <>8__1.self.MinLoopWaitToken;
								if (minLoopWaitToken == null)
								{
									eTCancellationToken = minLoopWaitToken;
									num2 = 12;
								}
								else
								{
									eTCancellationToken = minLoopWaitToken;
									num2 = 15;
								}
								break;
							}
							IL_0358:
							num2 = 17;
							break;
							IL_0196:
							num2 = 16;
							break;
							IL_00c6:
							num2 = 19;
							break;
							IL_03a0:
							num2 = 14;
							break;
						}
						continue;
						end_IL_002c:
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
					<>8__1 = null;
					<panelName>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<panelName>5__2 = null;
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
		private struct <OpenLoading>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UILoadingComponent self;

			public string panelName;

			public object openParam;

			private DungeonComponent <dungeonComp>5__2;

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
						0 => 14, 
						2 => 2, 
						4 => 25, 
						1 => 31, 
						8 => 16, 
						3 => 12, 
						7 => 9, 
						5 => 47, 
						6 => 22, 
						_ => 44, 
					};
					Color p = default;
					ETTask eTTask = default;
					string text = default;
					CultivationDayEntryParam cultivationDayEntryParam = default;
					ScreenTransitionParam screenTransitionParam = default;
					while (true)
					{
						switch (num2)
						{
						case 36:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = ((Entity)(self)).ClientScene();
							Evt_ShowUIPanel<Color, float, float, float, bool> evt_ShowUIPanel = new Evt_ShowUIPanel<Color, float, float, float, bool>
							{
								PanelName = panelName,
								p1 = p,
								p2 = 1671585825,
								p3 = 1908845755,
								p4 = -1719887780,
								p5 = ((byte)(0) != 0)
							};
							TraceRt.ViewEnter((278903079));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_0c89;
						}
						case 11:
						{
							ET.EventSystem eventSystem8 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene8 = ((Entity)(self)).ClientScene();
							Evt_ShowUIPanel<float> evt_ShowUIPanel8 = new Evt_ShowUIPanel<float>
							{
								PanelName = panelName,
								p1 = 1671585825
							};
							TraceRt.ViewEnter((502913966));
							ETTask eTTask9 = ((ET.EventSystem)(eventSystem8)).PublishAsync((Scene)(scene8), (evt_ShowUIPanel8));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask9)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 29;
								continue;
							}
							goto IL_02bc;
						}
						case 28:
							num = (<>1__state = 8);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 22:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0c89;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0baf;
						case 45:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 24:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 30:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a84;
						case 29:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02bc;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0cfd;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0a9c;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a84;
						case 3:
							num2 = ((!(text == "ScreenTransitionPanel")) ? 13 : 15);
							continue;
						case 15:
							if (openParam != null)
							{
								num2 = 37;
								continue;
							}
							goto IL_0464;
						case 6:
						{
							ET.EventSystem eventSystem7 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene7 = ((Entity)(self)).ClientScene();
							Evt_ShowUIPanel<bool, bool> evt_ShowUIPanel7 = new Evt_ShowUIPanel<bool, bool>
							{
								PanelName = panelName,
								p1 = ((byte)(1) != 0),
								p2 = ((byte)(1) != 0)
							};
							TraceRt.ViewEnter((330665452));
							ETTask eTTask8 = ((ET.EventSystem)(eventSystem7)).PublishAsync((Scene)(scene7), (evt_ShowUIPanel7));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask8)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 45;
								continue;
							}
							goto IL_05dc;
						}
						case 40:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a84;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 39:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a84;
						case 13:
						{
							ET.EventSystem eventSystem6 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene6 = ((Entity)(self)).ClientScene();
							Evt_ShowUIPanel evt_ShowUIPanel6 = new Evt_ShowUIPanel
							{
								PanelName = panelName
							};
							TraceRt.ViewEnter((475929086));
							ETTask eTTask7 = ((ET.EventSystem)(eventSystem6)).PublishAsync((Scene)(scene6), (evt_ShowUIPanel6));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask7)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 28;
								continue;
							}
							goto IL_0baf;
						}
						case 10:
						{
							ET.EventSystem eventSystem5 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene5 = ((Entity)(self)).ClientScene();
							Evt_ShowUIPanel evt_ShowUIPanel5 = new Evt_ShowUIPanel
							{
								PanelName = panelName
							};
							TraceRt.ViewEnter((45488159));
							ETTask eTTask6 = ((ET.EventSystem)(eventSystem5)).PublishAsync((Scene)(scene5), (evt_ShowUIPanel5));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask6)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0338;
						}
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05dc;
						case 21:
							num2 = ((text == "CultivationDayEntryPanel") ? 4 : 3);
							continue;
						case 26:
							num = (<>1__state = 7);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 27:
						{
							ET.EventSystem eventSystem4 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene4 = ((Entity)(self)).ClientScene();
							Evt_ShowUIPanel<CultivationDayEntryParam> evt_ShowUIPanel4 = new Evt_ShowUIPanel<CultivationDayEntryParam>
							{
								PanelName = panelName,
								p1 = cultivationDayEntryParam
							};
							TraceRt.ViewEnter((513441459));
							ETTask eTTask5 = ((ET.EventSystem)(eventSystem4)).PublishAsync((Scene)(scene4), (evt_ShowUIPanel4));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask5)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 38;
								continue;
							}
							goto IL_0576;
						}
						case 38:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 20:
							p = Color.black;
							goto IL_09fb;
						case 25:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0576;
						case 43:
						{
							((ETTask)(eTTask)).GetResult();
							ET.EventSystem eventSystem3 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene3 = ((Entity)(self)).ClientScene();
							Evt_ShowUIPanel<string, string, string, bool> evt_ShowUIPanel3 = new Evt_ShowUIPanel<string, string, string, bool>
							{
								PanelName = panelName,
								p1 = ((DungeonComponent)(<dungeonComp>5__2)).GetTeamName((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0),
								p2 = Lang.GetText((((DungeonComponent)(<dungeonComp>5__2)).GetMatchRegionTextID()), (((byte)(0))) != 0),
								p3 = Lang.GetText((((DungeonComponent)(<dungeonComp>5__2)).GetMatchNameTextID()), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
								p4 = ((byte)(0) != 0)
							};
							TraceRt.ViewEnter((ExprUtility.Xor((1219384840), (1267496583))));
							ETTask eTTask4 = ((ET.EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_ShowUIPanel3));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask4)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_0cfd;
						}
						case 33:
							num2 = ((text == "LoadingAnimationPanel") ? 7 : 0);
							continue;
						case 19:
							num = (<>1__state = 5);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 37:
							screenTransitionParam = openParam as ScreenTransitionParam;
							if (screenTransitionParam != null)
							{
								num2 = 46;
								continue;
							}
							goto IL_0464;
						case 17:
						{
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = ((Entity)(self)).ClientScene();
							Evt_ShowUIPanel evt_ShowUIPanel2 = new Evt_ShowUIPanel
							{
								PanelName = panelName
							};
							TraceRt.ViewEnter((220725757));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 26;
								continue;
							}
							goto IL_0a9c;
						}
						case 31:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0803;
						case 46:
							if (!string.IsNullOrEmpty(((ScreenTransitionParam)(screenTransitionParam)).Color))
							{
								num2 = 32;
								continue;
							}
							goto IL_09aa;
						case 7:
							<dungeonComp>5__2 = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0803;
						case 4:
							if (openParam != null)
							{
								num2 = 41;
								continue;
							}
							goto IL_0af4;
						case 32:
							if (!UnityEngine.ColorUtility.TryParseHtmlString((string)(((ScreenTransitionParam)(screenTransitionParam)).Color), out *(Color*)((UIntPtr)(&p))))
							{
								goto IL_09aa;
							}
							goto IL_09fb;
						case 34:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a84;
						case 0:
							num2 = ((!(text == "PureWhitePanel")) ? 21 : 6);
							continue;
						case 47:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0338;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a84;
						default:
							UILoadingComponentSystem.PlayLoadingOpenSoundEffect((UILoadingComponent)(self), (string)(panelName));
							text = panelName;
							num2 = ((text == "BlackScreenLoadingPanel") ? 11 : 33);
							continue;
						case 41:
							cultivationDayEntryParam = openParam as CultivationDayEntryParam;
							if (cultivationDayEntryParam != null)
							{
								num2 = 27;
								continue;
							}
							goto IL_0af4;
						case 42:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a84;
						case 23:
							num = (<>1__state = 6);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 35:
							((ETTask)(eTTask)).GetResult();
							goto IL_0a84;
						case 18:
							{
								<dungeonComp>5__2 = null;
								Log.LogInfo((string)("[Loading] 目标界面 {0} 结束打开"), (string)(panelName));
								break;
							}
							IL_02bc:
							num2 = 34;
							continue;
							IL_0a9c:
							num2 = 8;
							continue;
							IL_0af4:
							num2 = 10;
							continue;
							IL_0cfd:
							num2 = 35;
							continue;
							IL_09aa:
							num2 = 20;
							continue;
							IL_0803:
							num2 = 43;
							continue;
							IL_0a84:
							num2 = 18;
							continue;
							IL_09fb:
							num2 = 36;
							continue;
							IL_0576:
							num2 = 30;
							continue;
							IL_0baf:
							num2 = 5;
							continue;
							IL_0338:
							num2 = 40;
							continue;
							IL_05dc:
							num2 = 39;
							continue;
							IL_0c89:
							num2 = 42;
							continue;
							IL_0464:
							num2 = 17;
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
		private struct <ShowLoading>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadingOptions options;

			public UILoadingComponent self;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 21 : 2);
					object obj2 = default;
					object obj = default;
					int num3 = default;
					string uIPath = default;
					object obj12 = default;
					object obj14 = default;
					int num15 = default;
					int num17 = default;
					int num10 = default;
					int num8 = default;
					object obj8 = default;
					object obj6 = default;
					string uIPath3 = default;
					ETTask eTTask = default;
					object obj3 = default;
					object obj4 = default;
					int num4 = default;
					int num5 = default;
					int num6 = default;
					System.Action action = default;
					while (true)
					{
						object obj9;
						object obj10;
						int num12;
						int num13;
						object obj5;
						object obj7;
						int num7;
						int num9;
						int num11;
						switch (num2)
						{
						case 7:
							obj9 = obj2;
							obj10 = obj;
							num12 = num3;
							num13 = 0;
							goto IL_060c;
						case 18:
						{
							((SceneComponent)(((Entity)(((Entity)(self)).ClientScene())).GetComponent<SceneComponent>())).SetIsLoading((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							string uIPath2 = self.LoadingOptions.UIPath;
							int level = self.LoadingOptions.Level;
							if (!self.LoadingOptions.DisableWaitHide)
							{
								num3 = level;
								obj = uIPath2;
								obj2 = "[Loading] 目标界面 {0} 开始打开, 级别：{1}，是否等待关闭：{2}，最小循环时间：{3} 毫秒";
								num2 = 5;
							}
							else
							{
								num3 = level;
								obj = uIPath2;
								obj2 = "[Loading] 目标界面 {0} 开始打开, 级别：{1}，是否等待关闭：{2}，最小循环时间：{3} 毫秒";
								num2 = 7;
							}
							continue;
						}
						default:
							uIPath = options.UIPath;
							num2 = ((!string.IsNullOrEmpty(uIPath)) ? 11 : 12);
							continue;
						case 13:
						{
							object obj11 = obj12;
							object obj13 = obj14;
							int num14 = num15;
							int num16 = num17;
							if (!self.ShouldWaitMinLoop)
							{
								num10 = num16;
								num8 = num14;
								obj8 = obj13;
								obj6 = obj11;
								num2 = 24;
							}
							else
							{
								num10 = num16;
								num8 = num14;
								obj8 = obj13;
								obj6 = obj11;
								num2 = 20;
							}
							continue;
						}
						case 15:
							UILoadingComponentSystem.MarkLoadingPanelClosed((string)(uIPath3));
							goto IL_0397;
						case 19:
							((ETTask)(UILoadingComponentSystem.CreateMinLoopWaitTask((UILoadingComponent)(self)))).Coroutine();
							goto IL_01b2;
						case 16:
							num2 = ((uIPath == self.LoadingOptions.UIPath) ? 1 : 10);
							continue;
						case 8:
							self.LoadingState = (ELoadingState)3;
							goto IL_01b2;
						case 27:
							uIPath3 = self.LoadingOptions.UIPath;
							UILoadingComponentSystem.Reset((UILoadingComponent)(self));
							UILoadingComponentSystem.SetLoadingOptions((UILoadingComponent)(self), (options));
							UILoadingComponentSystem.MarkLoadingPanelAlive((string)(uIPath));
							if (!string.IsNullOrEmpty(uIPath3))
							{
								num2 = 23;
								continue;
							}
							goto IL_0397;
						case 5:
							obj9 = obj2;
							obj10 = obj;
							num12 = num3;
							num13 = (self.ShouldWaitHide ? 1 : 0);
							goto IL_060c;
						case 9:
							num2 = ((!string.IsNullOrEmpty(self.LoadingOptions.UIPath)) ? 22 : 6);
							continue;
						case 0:
							Log.LogInfo((string)("[Loading] 目标界面 {0} 无法打开，目标级别 {1} 小于等于当前界面 {2} 的级别 {3}"), (string)(uIPath), (ELoadingLevel)(options.Level), (string)(self.LoadingOptions.UIPath), (ELoadingLevel)(self.LoadingOptions.Level));
							break;
						case 11:
							if (self.LoadingState != ELoadingState.Idle)
							{
								num2 = 9;
								continue;
							}
							goto IL_02eb;
						case 12:
							Log.LogInfo((string)("[Loading] 目标界面无法打开，名称为空"));
							break;
						case 1:
							self.LoadingOptions.Level = options.Level;
							Log.LogInfo((string)("[Loading] 目标界面 {0} 无需重复打开，当前级别 {1} 提升至目标级别 {2}，维持当前状态 {3}"), (string)(uIPath), (ELoadingLevel)(self.LoadingOptions.Level), (ELoadingLevel)(options.Level), (ELoadingState)((int)self.LoadingState));
							break;
						case 24:
							obj5 = obj6;
							obj7 = obj8;
							num7 = num8;
							num9 = num10;
							num11 = 0;
							goto IL_0648;
						case 22:
							num2 = ((options.Level > self.LoadingOptions.Level) ? 16 : 0);
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							self.LoadingState = (ELoadingState)2;
							num2 = ((!self.ShouldWaitMinLoop) ? 8 : 19);
							continue;
						case 20:
							obj5 = obj6;
							obj7 = obj8;
							num7 = num8;
							num9 = num10;
							num11 = self.MinLoopWaitTime;
							goto IL_0648;
						case 26:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 14:
							Log.LogInfo((string)(obj3), (string)(obj4), (ELoadingLevel)(num4), (((byte)num5)) != 0, (num6));
							self.LoadingState = (ELoadingState)(1);
							eTTask = ((ETTask)(UILoadingComponentSystem.OpenLoading((UILoadingComponent)(self), (string)(uIPath), (options.Param)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 26;
								continue;
							}
							goto IL_02df;
						case 21:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02df;
						case 23:
							if (uIPath3 != uIPath)
							{
								num2 = 15;
								continue;
							}
							goto IL_0397;
						case 4:
							break;
						case 17:
							action();
							break;
						case 25:
						{
							System.Action loadingShowedCallback = options.LoadingShowedCallback;
							if (loadingShowedCallback == null)
							{
								action = loadingShowedCallback;
								num2 = 4;
							}
							else
							{
								action = loadingShowedCallback;
								num2 = 17;
							}
							continue;
						}
						case 6:
							Log.LogInfo((string)("[Loading] 目标界面 {0} 允许打开，当前界面名称为空，但处于 {1} 状态，重置非法数据"), (string)(uIPath), (ELoadingState)((int)self.LoadingState));
							goto IL_02eb;
						case 10:
							{
								Log.LogInfo((string)("[Loading] 目标界面 {0} 允许打开，目标级别 {1} 大于当前界面 {2} 的级别 {3}，强制覆盖"), (string)(uIPath), (ELoadingLevel)(options.Level), (string)(self.LoadingOptions.UIPath), (ELoadingLevel)(self.LoadingOptions.Level));
								goto IL_02eb;
							}
							IL_02df:
							num2 = 3;
							continue;
							IL_01b2:
							num2 = 25;
							continue;
							IL_0648:
							num6 = num11;
							num5 = num9;
							num4 = num7;
							obj4 = obj7;
							obj3 = obj5;
							num2 = 14;
							continue;
							IL_0397:
							num2 = 18;
							continue;
							IL_02eb:
							num2 = 27;
							continue;
							IL_060c:
							num17 = num13;
							num15 = num12;
							obj14 = obj10;
							obj12 = obj9;
							num2 = 13;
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

		private static readonly HashSet<string> SAliveLoadingPanels = new HashSet<string>();

		public static bool HasAliveLoadingPanel()
		{
			return ((HashSet<string>)(SAliveLoadingPanels)).Count > 0;
		}

		private static void MarkLoadingPanelAlive(string panelName)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent2 = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((default));
					return;
				case 5:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 0;
					}
					else
					{
						scene = clientScene;
						num = 6;
					}
					break;
				}
				case 6:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 1;
					}
					else
					{
						eventDispatcherComponent2 = eventDispatcherComponent;
						num = 4;
					}
					break;
				}
				case 2:
				{
					bool flag = ((HashSet<string>)(SAliveLoadingPanels)).Count == 0;
					if (((HashSet<string>)(SAliveLoadingPanels)).Add((string)(panelName)) && flag)
					{
						num = 5;
						break;
					}
					return;
				}
				default:
					if (string.IsNullOrEmpty(panelName))
					{
						return;
					}
					num = 2;
					break;
				case 0:
					return;
				case 1:
					return;
				}
			}
		}

		private static void MarkLoadingPanelClosed(string panelName)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			Scene scene = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(panelName))
					{
						return;
					}
					num = 5;
					break;
				case 4:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((default));
					return;
				case 0:
					if (((HashSet<string>)(SAliveLoadingPanels)).Count == 0)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					return;
				case 7:
				{
					EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 4;
					}
					break;
				}
				case 2:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 7;
					}
					break;
				}
				case 6:
					return;
				case 5:
					if (!((HashSet<string>)(SAliveLoadingPanels)).Remove((string)(panelName)))
					{
						return;
					}
					num = 0;
					break;
				}
			}
		}

		[EntitySystem]
		private static void Awake(this UILoadingComponent self)
		{
			UILoadingComponentSystem.Reset((UILoadingComponent)(self));
		}

		[AsyncStateMachine(typeof(<ShowLoading>d__9))]
		private unsafe static ETTask ShowLoading(this UILoadingComponent self, LoadingOptions options)
		{
			<ShowLoading>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.options = options;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.<ShowLoading>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenLoading>d__10))]
		private unsafe static ETTask OpenLoading(this UILoadingComponent self, string panelName, object openParam = null)
		{
			<OpenLoading>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.panelName = panelName;
			obj.openParam = openParam;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.<OpenLoading>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideLoading>d__11))]
		private unsafe static ETTask HideLoading(this UILoadingComponent self, int loadingLevel, bool forceClose = false)
		{
			<HideLoading>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.loadingLevel = loadingLevel;
			obj.forceClose = forceClose;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.<HideLoading>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseLoading>d__12))]
		private unsafe static ETTask CloseLoading(this UILoadingComponent self, string panelName)
		{
			<CloseLoading>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.panelName = panelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.<CloseLoading>d__12*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CreateMinLoopWaitTask>d__13))]
		private unsafe static ETTask CreateMinLoopWaitTask(this UILoadingComponent self)
		{
			<CreateMinLoopWaitTask>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(UILoadingComponentSystem.<CreateMinLoopWaitTask>d__13*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static bool HasLoading(this UILoadingComponent self)
		{
			return (uint)self.LoadingState > (uint)(0);
		}

		public unsafe static bool IsLoadingCoverVisible(this UILoadingComponent self)
		{
			int num;
			if (self != null)
			{
				num = 13;
				goto IL_000b;
			}
			goto IL_0218;
			IL_0218:
			num = 9;
			goto IL_000b;
			IL_000b:
			PanelMgr panelMgr2 = default;
			string uIPath = default;
			ScreenTransitionParam screenTransitionParam = default;
			Color color = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 3:
					num3 = (((((PanelMgr)(panelMgr2)).HasOpened((string)(uIPath), (((byte)(1))) != 0) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_025c;
				case 14:
					if (UnityEngine.ColorUtility.TryParseHtmlString((string)(((ScreenTransitionParam)(screenTransitionParam)).Color), out *(Color*)((UIntPtr)(&color))))
					{
						num = 12;
						continue;
					}
					goto IL_010e;
				default:
					if (!((Entity)(self)).IsDisposed)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					num3 = 1;
					goto IL_025c;
				case 11:
					screenTransitionParam = self.LoadingOptions.Param as ScreenTransitionParam;
					if (screenTransitionParam != null)
					{
						num = 16;
						continue;
					}
					goto IL_010e;
				case 5:
					if (!(uIPath != "ScreenTransitionPanel"))
					{
						num = 11;
						continue;
					}
					goto IL_010e;
				case 0:
					uIPath = self.LoadingOptions.UIPath;
					if (!string.IsNullOrEmpty(uIPath))
					{
						num = 6;
						continue;
					}
					goto IL_0154;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return ((!(color.a >= 1908845755)) ? 1 : 0) == 0;
				case 8:
					if (self.LoadingState != (ELoadingState)3)
					{
						break;
					}
					goto IL_022e;
				case 7:
					if (self.LoadingState != (ELoadingState)2)
					{
						num = 8;
						continue;
					}
					goto IL_022e;
				case 9:
					return (byte)(0) != 0;
				case 16:
					if (!string.IsNullOrEmpty(((ScreenTransitionParam)(screenTransitionParam)).Color))
					{
						num = 14;
						continue;
					}
					goto IL_010e;
				case 10:
				{
					PanelMgr panelMgr = YIUIFramework.Singleton<PanelMgr>.Inst;
					if (panelMgr == null)
					{
						panelMgr2 = panelMgr;
						num = 1;
					}
					else
					{
						panelMgr2 = panelMgr;
						num = 3;
					}
					continue;
				}
				case 6:
					if (!(uIPath == "MiniLoadingPanel"))
					{
						num = 10;
						continue;
					}
					goto IL_0154;
				case 4:
					if (num2 == 0)
					{
						num = 5;
						continue;
					}
					goto IL_0154;
				case 15:
					{
						return (byte)(1) != 0;
					}
					IL_025c:
					num2 = num3;
					num = 4;
					continue;
					IL_010e:
					num = 15;
					continue;
					IL_022e:
					num = 0;
					continue;
					IL_0154:
					num = 2;
					continue;
				}
				break;
			}
			goto IL_0218;
		}

		public static void TrimDynamicFontAtlasesIfCovered(this UILoadingComponent self)
		{
			if (self == null)
			{
				return;
			}
						goto __obf_state_338_default;
			__obf_state_338_1:
				if (self.LoadingState != (ELoadingState)3)
				{
					return;
				}
				goto IL_0026;
			__obf_state_338_default:
				if (self.LoadingState != (ELoadingState)2)
				{
					goto __obf_state_338_1;
				}
				goto IL_0026;
			__obf_state_338_2:
				if (self.LoadingOptions.Level >= 4)
				{
					goto __obf_state_338_3;
				}
				return;
			__obf_state_338_3:
				{
					TMPDynamicFontCleaner.TrimExpandedAtlases();
					return;
				}
			IL_0026:
				goto __obf_state_338_2;


		}

		private static void SetLoadingOptions(this UILoadingComponent self, LoadingOptions options)
		{
			int num = 2;
			CLoadingPanelSetting cLoadingPanelSetting = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					self.ShouldWaitHide = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					self.ShouldWaitMinLoop = (byte)(1) != 0;
					self.MinLoopWaitTime = ((TbLoadingCONST)(((Tables)(CfgManager.tables)).TbLoadingCONST)).LoadingDefautWaitTime;
					return;
				case 3:
					self.ShouldWaitHide = ((CLoadingPanelSetting)(cLoadingPanelSetting)).IgnoreHideWait == 0;
					self.ShouldWaitMinLoop = ((CLoadingPanelSetting)(cLoadingPanelSetting)).IgnoreMinTimeWait == 0;
					self.MinLoopWaitTime = ((CLoadingPanelSetting)(cLoadingPanelSetting)).MinWaitTime;
					if (self.ShouldWaitMinLoop)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					if (self.MinLoopWaitTime == 0)
					{
						num = 0;
						break;
					}
					return;
				default:
					self.LoadingOptions = options;
					cLoadingPanelSetting = ((TBLoadingPanelSetting)(((Tables)(CfgManager.tables)).TBLoadingPanelSetting)).GetOrDefault((string)(options.UIPath));
					num = ((cLoadingPanelSetting != null) ? 3 : 4);
					break;
				case 0:
					self.MinLoopWaitTime = ((TbLoadingCONST)(((Tables)(CfgManager.tables)).TbLoadingCONST)).LoadingDefautWaitTime;
					return;
				}
			}
		}

		private static void Reset(this UILoadingComponent self)
		{
			int num = 1;
			ETCancellationToken eTCancellationToken = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = 2;
					break;
				case 3:
					((ETCancellationToken)(eTCancellationToken)).Cancel();
					goto case 0;
				default:
				{
					ETCancellationToken minLoopWaitToken = self.MinLoopWaitToken;
					if (minLoopWaitToken == null)
					{
						eTCancellationToken = minLoopWaitToken;
						num = 0;
					}
					else
					{
						eTCancellationToken = minLoopWaitToken;
						num = 3;
					}
					break;
				}
				case 2:
					self.MinLoopWaitToken = null;
					self.MinLoopWaitTime = 0;
					self.ShouldWaitMinLoop = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					self.ShouldWaitHide = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					self.LoadingState = (ELoadingState)(0);
					self.LoadingOptions = default;
					return;
				}
			}
		}

		public static string GetCurLoadingPanelName(this UILoadingComponent self)
		{
			return self.LoadingOptions.UIPath;
		}

		private static void PlayLoadingOpenSoundEffect(this UILoadingComponent self, string panelName)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 7:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30085), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				case 6:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30084), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				default:
					num = ((!(panelName == "DayNightLoadingPanel")) ? 3 : 2);
					break;
				case 4:
					num = ((!(panelName == "CultivationDayEntryPanel")) ? 1 : 6);
					break;
				case 3:
					num = ((!(panelName == "DayNightSwitchPanel")) ? 4 : 7);
					break;
				case 2:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((1634552522), (1634549579))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				case 1:
					if (panelName == "ScheduleTransitionPanel")
					{
						num = 0;
						break;
					}
					return;
				case 0:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30083), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				}
			}
		}

		private static void PlayLoadingCloseSoundEffect(this UILoadingComponent self, string panelName)
		{
						goto __obf_state_339_default;
			__obf_state_339_3:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30086), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				return;
			__obf_state_339_default:
				if (!(panelName == "DayNightLoadingPanel"))
				{
					goto __obf_state_339_1;
				}
				goto IL_0084;
			__obf_state_339_0:
				if (panelName == "CultivationDayEntryPanel")
				{
					goto IL_0084;
				}
				return;
			__obf_state_339_1:
				{
					if (!(panelName == "DayNightSwitchPanel"))
					{
						goto __obf_state_339_0;
					}
					goto IL_0084;
				}
			IL_0084:
				goto __obf_state_339_3;


		}
	}
}
