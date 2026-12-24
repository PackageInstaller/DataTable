namespace VGame.Function.Lobby
{
	[SystemDomainHandler(ESystemDomainCategory.Base, ESystemDomainType.Lobby)]
	public class LobbyDomainHandler : SwitchableSystemDomainHandler<LobbyComponent>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPostprocess>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SystemDomainSwitchContext context;

			public LobbyDomainHandler <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyDomainHandler lobbyDomainHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 5:
							if (!((SystemStoryComponent)(((Entity)(((SwitchableSystemDomainHandler<LobbyComponent>)(lobbyDomainHandler)).Owner)).SystemStoryComp())).HasStoryToPlay((((context.PrevSceneType == (ESceneType)2) ? ((byte)1) : ((byte)0))) != 0))
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 0:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<LobbyComponent>)(lobbyDomainHandler)).Owner)).ClientScene();
							Evt_HomePanel evt_HomePanel = new Evt_HomePanel
							{
								PanelName = "LobbyPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((-802036181), (-420166184))));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_HomePanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						default:
						{
							PanelOpenOptions panelOpenOptions = context.PanelOpenOptions;
							if (!((PanelOpenOptions*)((nint)(&panelOpenOptions)))->IsValid)
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0037;
						}
						}
						num2 = 4;
						continue;
						end_IL_0037:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEnterPreprocess>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyDomainHandler <>4__this;

			public SystemDomainSwitchContext context;

			private PanelOpenOptions <targetPanel>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyDomainHandler lobbyDomainHandler = <>4__this;
				try
				{
					int num2 = num switch
					{
						2 => 13, 
						0 => 11, 
						1 => 16, 
						_ => 6, 
					};
					ETTask eTTask = default;
					SystemStoryComponent systemStoryComponent = default;
					bool flag3 = default;
					List<LogicStartArgs> list = default;
					List<SystemStoryItem> list2 = default;
					Scene scene2 = default;
					ETTask eTTask2 = default;
					int num5 = default;
					int num4 = default;
					List<SystemStoryItem> list3 = default;
					while (true)
					{
						int num3;
						List<SystemStoryItem> list4;
						switch (num2)
						{
						case 20:
							num2 = ((!((PanelOpenOptions*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <targetPanel>5__2)))->IsValid) ? 4 : 19);
							continue;
						case 22:
							if (((PanelOpenOptions*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <targetPanel>5__2)))->IsValid)
							{
								num2 = 14;
								continue;
							}
							goto end_IL_0037;
						case 14:
							eTTask = ((ETTask)(((LobbyDomainHandler)(lobbyDomainHandler)).ShowLobbyPanelsAsync((<targetPanel>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_02c1;
						case 4:
							num3 = (((((SystemStoryComponent)(systemStoryComponent)).HasStoryToPlay(((flag3 ? ((byte)1) : ((byte)0))) != 0) ? 1 : 0) == 0) ? 1 : 0);
							break;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025c;
						case 23:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02c1;
						case 3:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((TimerComponent)(Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_0113;
						case 0:
							list = new List<LogicStartArgs>();
							if (list2.Count > (1))
							{
								num2 = 10;
								continue;
							}
							goto IL_0338;
						default:
							scene2 = ((Entity)(((SwitchableSystemDomainHandler<LobbyComponent>)(lobbyDomainHandler)).Owner)).ClientScene();
							<targetPanel>5__2 = context.PanelOpenOptions;
							systemStoryComponent = ((Entity)(scene2)).SystemStoryComp();
							flag3 = context.PrevSceneType == (ESceneType)2;
							if (!<targetPanel>5__2.SkipEnterStory)
							{
								num2 = 1;
								continue;
							}
							list4 = new List<SystemStoryItem>();
							goto IL_05d1;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0244;
						case 7:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 17;
								continue;
							}
							goto IL_025c;
						case 1:
							list4 = ((SystemStoryComponent)(systemStoryComponent)).GetStoryToPlayList(((flag3 ? ((byte)1) : ((byte)0))) != 0);
							goto IL_05d1;
						case 21:
						{
							bool flag = (byte)num5 != 0;
							bool flag2 = ((LobbyComponent)(((SwitchableSystemDomainHandler<LobbyComponent>)(lobbyDomainHandler)).Owner)).TryCreateFirstDisplayWaiter((List<SystemStoryItem>)(list2), ((<targetPanel>5__2.SkipEnterStory ? ((byte)1) : ((byte)0))) != 0, out *(ETTask*)((UIntPtr)(&eTTask2)));
							((SystemStoryComponent)(systemStoryComponent)).RegisterAndRaiseLobbyEnterStoryNotifications((List<SystemStoryItem>)(list2), ((flag ? ((byte)1) : ((byte)0))) != 0, ((<targetPanel>5__2.SkipEnterStory ? ((byte)1) : ((byte)0))) != 0);
							if (flag2)
							{
								num2 = 7;
								continue;
							}
							goto IL_0244;
						}
						case 2:
							if (num4 >= list2.Count)
							{
								goto IL_0338;
							}
							num2 = 18;
							continue;
						case 10:
							num4 = 1;
							goto IL_05c5;
						case 15:
							list2 = list3;
							if (list2.Count > 0)
							{
								num2 = 0;
								continue;
							}
							goto IL_03f6;
						case 18:
							list.Add(new LogicStartArgs(((SystemStoryItem)(list2[num4])).LogicId, (ESystemType)(0), 0, ExprUtility.Multiply((-1691519837), (0)), null, null, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0));
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_05c5;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 16:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0113;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 19:
							num3 = 1;
							break;
						case 9:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = scene2;
							Evt_PreloadStoryResources evt_PreloadStoryResources = new Evt_PreloadStoryResources
							{
								LogicArgsList = list
							};
							TraceRt.ViewEnter((ExprUtility.Add((365474158), (-313790697))));
							((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_PreloadStoryResources));
							TraceRt.ViewExit();
							goto IL_03f6;
						}
						case 17:
							{
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_03f6:
							num2 = 20;
							continue;
							IL_05c5:
							num2 = 2;
							continue;
							IL_025c:
							num2 = 3;
							continue;
							IL_0244:
							num2 = 22;
							continue;
							IL_05d1:
							list3 = list4;
							num2 = 15;
							continue;
							IL_02c1:
							num2 = 12;
							continue;
							IL_0338:
							num2 = 9;
							continue;
							IL_0113:
							num2 = 5;
							continue;
						}
						num5 = num3;
						num2 = 21;
						continue;
						end_IL_0037:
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
					<targetPanel>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<targetPanel>5__2 = default;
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
		private struct <OnResume>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyDomainHandler <>4__this;

			public SystemDomainSwitchContext context;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyDomainHandler lobbyDomainHandler = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == (1)) ? 0 : 4);
							continue;
						case 7:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((LobbyDomainHandler)(lobbyDomainHandler)).ShowLobbyPanelsAsync((context.PanelOpenOptions)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0060;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0060;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0072;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = ((Entity)(((SwitchableSystemDomainHandler<LobbyComponent>)(lobbyDomainHandler)).Owner)).ClientScene();
							TraceRt.ViewEnter((302384993));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0072;
						}
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0060:
							num2 = 6;
							continue;
							IL_0072:
							num2 = 7;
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenLobbyTargetAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public object[] parameters;

			public Scene clientScene;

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
					int num2 = ((num == 0) ? 13 : 4);
					ETTask eTTask = default;
					object obj = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 13:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012e;
						case 11:
							obj = parameters[0];
							if (obj is int)
							{
								num2 = 12;
								continue;
							}
							goto IL_00f6;
						case 7:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = clientScene;
							Evt_ShowUIPanelWithOptions evt_ShowUIPanelWithOptions = new Evt_ShowUIPanelWithOptions
							{
								Options = new PanelOpenOptions
								{
									PanelName = panelName,
									Parameters = parameters
								}
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((370045157), (-1664702838))));
							((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_ShowUIPanelWithOptions));
							TraceRt.ViewExit();
							break;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c8;
						case 10:
						{
							EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
							Scene scene3 = clientScene;
							Evt_ShowUIPanel evt_ShowUIPanel2 = new Evt_ShowUIPanel
							{
								PanelName = panelName
							};
							TraceRt.ViewEnter((96631514));
							ETTask eTTask3 = ((EventSystem)(eventSystem3)).PublishAsync((Scene)(scene3), (evt_ShowUIPanel2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00c8;
						}
						default:
							num2 = ((num != (1)) ? 5 : 3);
							continue;
						case 9:
							((ETTask)(eTTask)).GetResult();
							break;
						case 12:
						{
							int p = (int)obj;
							EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
							Scene scene2 = clientScene;
							Evt_ShowUIPanel<int> evt_ShowUIPanel = new Evt_ShowUIPanel<int>
							{
								PanelName = panelName,
								p1 = p
							};
							TraceRt.ViewEnter((379776139));
							ETTask eTTask2 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_ShowUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_012e;
						}
						case 1:
							if (parameters != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0078;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							if (parameters.Length == (1))
							{
								num2 = 11;
								continue;
							}
							goto IL_00f6;
						case 2:
							if (parameters.Length > 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_0078;
						case 5:
							if (parameters != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00f6;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00c8:
							num2 = 0;
							continue;
							IL_0078:
							num2 = 10;
							continue;
							IL_00f6:
							num2 = 1;
							continue;
							IL_012e:
							num2 = 9;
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
		private struct <ShowLobbyPanelsAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbyDomainHandler <>4__this;

			public PanelOpenOptions targetPanel;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LobbyDomainHandler lobbyDomainHandler = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 8);
					ETTask eTTask = default;
					Scene scene2 = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == (1)) ? 2 : 6);
							continue;
						case 0:
							((ETTask)(eTTask)).GetResult();
							break;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0068;
						case 6:
							scene2 = ((Entity)(((SwitchableSystemDomainHandler<LobbyComponent>)(lobbyDomainHandler)).Owner)).ClientScene();
							num2 = ((!((PanelOpenOptions*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPanel)))->IsValid) ? 7 : 5);
							continue;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f4;
						case 5:
							eTTask = ((ETTask)(LobbyDomainHandler.OpenLobbyTargetAsync((Scene)(scene2), (string)(targetPanel.PanelName), (targetPanel.Parameters)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0068;
						case 7:
						{
							EventSystem eventSystem = Singleton<EventSystem>.Instance;
							Scene scene = scene2;
							Evt_HomePanel evt_HomePanel = new Evt_HomePanel
							{
								PanelName = "LobbyPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Multiply((-827722493), (1652842528))));
							ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_HomePanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01f4;
						}
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0068:
							num2 = 4;
							continue;
							IL_01f4:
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

		[AsyncStateMachine(typeof(<OnEnterPreprocess>d__0))]
		protected unsafe override ETTask OnEnterPreprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPreprocess>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyDomainHandler.<OnEnterPreprocess>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnResume>d__1))]
		protected unsafe override ETTask OnResume(SystemDomainSwitchContext context)
		{
			<OnResume>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyDomainHandler.<OnResume>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterPostprocess>d__2))]
		protected unsafe override ETTask OnEnterPostprocess(SystemDomainSwitchContext context)
		{
			<OnEnterPostprocess>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.context = context;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyDomainHandler.<OnEnterPostprocess>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowLobbyPanelsAsync>d__3))]
		private unsafe ETTask ShowLobbyPanelsAsync(PanelOpenOptions targetPanel)
		{
			<ShowLobbyPanelsAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetPanel = targetPanel;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyDomainHandler.<ShowLobbyPanelsAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenLobbyTargetAsync>d__4))]
		private unsafe static ETTask OpenLobbyTargetAsync(Scene clientScene, string panelName, object[] parameters)
		{
			<OpenLobbyTargetAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.panelName = panelName;
			obj.parameters = parameters;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyDomainHandler.<OpenLobbyTargetAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
