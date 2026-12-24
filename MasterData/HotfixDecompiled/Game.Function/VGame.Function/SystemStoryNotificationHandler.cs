namespace VGame.Function
{
	[DelayedNotificationHandler]
	public class SystemStoryNotificationHandler : DelayedNotificationHandler<SystemStoryNotificationData>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Handle>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public SystemStoryNotificationData data;

			public SystemStoryNotificationHandler <>4__this;

			private SystemStoryItem <item>5__2;

			private Scene <scene>5__3;

			private SystemStoryComponent <systemStoryComp>5__4;

			private bool <lobbyStoryStopped>5__5;

			private object <>7__wrap5;

			private int <>7__wrap6;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				SystemStoryNotificationHandler systemStoryNotificationHandler = <>4__this;
				try
				{
					switch (0)
					{
					default:
						_ = 2;
						try
						{
							int num2 = 9;
							SystemStoryComponent systemStoryComponent = default;
							ETTask eTTask = default;
							object obj2 = default;
							SystemStoryComponent systemStoryComponent4 = default;
							Exception source = default;
							while (true)
							{
								switch (num2)
								{
								case 8:
									((SystemStoryItem)(<item>5__2)).Registered = (((byte)(0))) != 0;
									goto end_IL_0058;
								case 0:
									if (num != 2)
									{
										num2 = 3;
										continue;
									}
									num2 = 3;
									break;
								case 4:
									<scene>5__3 = SceneUtil.FirstClientScene();
									num2 = ((<scene>5__3 != null) ? 6 : 8);
									continue;
								default:
									if ((uint)num > (uint)(1))
									{
										num2 = 0;
										continue;
									}
									goto IL_022f;
								case 5:
									<lobbyStoryStopped>5__5 = (byte)(0) != 0;
									<>7__wrap5 = null;
									<>7__wrap6 = 0;
									goto IL_022f;
								case 6:
								{
									systemStoryNotificationHandler._playingItem = <item>5__2;
									systemStoryNotificationHandler._finished = (byte)(0) != 0;
									<systemStoryComp>5__4 = ((Entity)(<scene>5__3)).SystemStoryComp();
									SystemStoryComponent systemStoryComponent2 = <systemStoryComp>5__4;
									if (systemStoryComponent2 == null)
									{
										systemStoryComponent = systemStoryComponent2;
										num2 = 1;
									}
									else
									{
										systemStoryComponent = systemStoryComponent2;
										num2 = 7;
									}
									continue;
								}
								case 3:
									<item>5__2 = data.Item;
									if (<item>5__2 == null)
									{
										goto end_IL_0058;
									}
									num2 = 2;
									continue;
								case 7:
									((SystemStoryComponent)(systemStoryComponent)).SetPlayingLogicId((((SystemStoryItem)(<item>5__2)).LogicId));
									goto case 1;
								case 2:
									if (((SystemStoryItem)(<item>5__2)).Status != 0)
									{
										goto end_IL_0058;
									}
									num2 = 4;
									continue;
								case 1:
									{
										num2 = 5;
										continue;
									}
									IL_022f:
									try
									{
										num2 = ((num == 0) ? 7 : 6);
										while (true)
										{
											switch (num2)
											{
											case 7:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_029a;
											case 0:
											{
												EventSystem eventSystem2 = Singleton<EventSystem>.Instance;
												Scene scene2 = <scene>5__3;
												Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory(new LogicStartArgs(((SystemStoryItem)(<item>5__2)).LogicId, (ESystemType)(0), 0, ExprUtility.Multiply((-1691519837), (0)), systemStoryNotificationHandler.OnStoryFinish, systemStoryNotificationHandler.OnStoryLogicFinish, null, null, null, (byte)(0) != 0), null)
												{
													PlayMode = (EStoryPlayMode)(0),
													DisposeMode = (EStoryDisposeMode)(0)
												};
												TraceRt.ViewEnter((164682766));
												ETTask eTTask3 = ((EventSystem)(eventSystem2)).PublishAsync((Scene)(scene2), (evt_PlayLogicStory));
												TraceRt.ViewExit();
												eTTask = ((ETTask)(eTTask3)).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 1;
													continue;
												}
												goto IL_045c;
											}
											case 8:
												eTTask = (ETTask)<>u__1;
												<>u__1 = null;
												num = (<>1__state = -1);
												goto IL_045c;
											case 5:
												((ETTask)(eTTask)).GetResult();
												goto IL_026f;
											default:
												num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 8);
												continue;
											case 9:
												if (SystemStoryNotificationHandler.IsLobbyStoryRunning((Scene)(<scene>5__3)))
												{
													num2 = 2;
													continue;
												}
												goto IL_026f;
											case 1:
												num = (<>1__state = 1);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											case 4:
												num = (<>1__state = 0);
												<>u__1 = eTTask;
												((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
												return;
											case 2:
											{
												<lobbyStoryStopped>5__5 = (byte)(1) != 0;
												EventSystem eventSystem = Singleton<EventSystem>.Instance;
												Scene scene = <scene>5__3;
												TraceRt.ViewEnter((28022608));
												ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
												TraceRt.ViewExit();
												eTTask = ((ETTask)(eTTask2)).GetAwaiter();
												if (!((ETTask)(eTTask)).IsCompleted)
												{
													num2 = 4;
													continue;
												}
												goto IL_029a;
											}
											case 3:
												{
													((ETTask)(eTTask)).GetResult();
													break;
												}
												IL_029a:
												num2 = 5;
												continue;
												IL_045c:
												num2 = 3;
												continue;
												IL_026f:
												num2 = 0;
												continue;
											}
											break;
										}
									}
									catch (object obj)
									{
										obj2 = 0 switch
										{
											_ => <>7__wrap5 = obj, 
										};
									}
									num2 = 1;
									break;
								}
								while (true)
								{
									switch (num2)
									{
									case 14:
										eTTask = ((ETTask)(SystemStoryNotificationHandler.ReplayLobbyStory((Scene)(<scene>5__3)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 4;
											continue;
										}
										goto IL_072a;
									case 9:
										obj2 = <>7__wrap5;
										if (obj2 != null)
										{
											num2 = 0;
											continue;
										}
										goto IL_06d8;
									case 15:
										if (((SystemStoryItem)(<item>5__2)).Status == 0)
										{
											num2 = 5;
											continue;
										}
										goto IL_0691;
									case 3:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_072a;
									case 7:
										((ETTask)(eTTask)).GetResult();
										goto IL_0651;
									case 8:
										if (<lobbyStoryStopped>5__5)
										{
											num2 = 14;
											continue;
										}
										goto IL_0651;
									case 5:
										((SystemStoryItem)(<item>5__2)).Registered = (((byte)(0))) != 0;
										goto IL_0691;
									case 2:
										if (!systemStoryNotificationHandler._finished)
										{
											num2 = 15;
											continue;
										}
										goto IL_0691;
									case 11:
										((SystemStoryComponent)(systemStoryComponent4)).SetPlayingLogicId((0));
										goto case 10;
									case 12:
										throw obj2;
									default:
									{
										SystemStoryComponent systemStoryComponent3 = <systemStoryComp>5__4;
										if (systemStoryComponent3 == null)
										{
											systemStoryComponent4 = systemStoryComponent3;
											num2 = 10;
										}
										else
										{
											systemStoryComponent4 = systemStoryComponent3;
											num2 = 11;
										}
										continue;
									}
									case 10:
										num2 = 2;
										continue;
									case 6:
										ExceptionDispatchInfo.Capture(source).Throw();
										goto IL_06d8;
									case 0:
									{
										Exception obj3 = obj2 as Exception;
										if (obj3 == null)
										{
											source = obj3;
											num2 = 12;
										}
										else
										{
											source = obj3;
											num2 = 6;
										}
										continue;
									}
									case 4:
										num = (<>1__state = 2);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
										return;
									case 13:
										{
											<>7__wrap5 = null;
											<item>5__2 = null;
											<scene>5__3 = null;
											<systemStoryComp>5__4 = null;
											break;
										}
										IL_0691:
										num2 = 8;
										continue;
										IL_072a:
										num2 = 7;
										continue;
										IL_06d8:
										num2 = 13;
										continue;
										IL_0651:
										num2 = 9;
										continue;
									}
									break;
								}
								break;
								continue;
								end_IL_0058:
								break;
							}
						}
						finally
						{
							int num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_080f;
									}
									break;
								case 1:
									((DelayedNotificationHandler<SystemStoryNotificationData>)(systemStoryNotificationHandler)).Continue();
									break;
								}
								break;
								IL_080f:
								num2 = 1;
							}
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
		private struct <ReplayLobbyStory>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene scene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num == 0) ? 3 : 1);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								default:
									if (SystemStoryNotificationHandler.CanReplayLobbyStory((Scene)(this.scene)))
									{
										num2 = 0;
										continue;
									}
									break;
								case 0:
								{
									EventSystem eventSystem = Singleton<EventSystem>.Instance;
									Scene scene = this.scene;
									TraceRt.ViewEnter((315670389));
									ETTask eTTask2 = ((EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
									TraceRt.ViewExit();
									eTTask = ((ETTask)(eTTask2)).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 2;
										continue;
									}
									goto IL_00d2;
								}
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_00d2;
								case 4:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_00d2:
									num2 = 4;
									continue;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								Log.LogError((string)("[SystemStory] 系统剧情播放后重播大厅剧情失败：{0}"), (Exception)(ex2));
								break;
							}
							}
						}
						break;
					}
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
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

		private SystemStoryItem _playingItem;

		private bool _finished;

		[AsyncStateMachine(typeof(<Handle>d__2))]
		protected unsafe override ETTask Handle(DelayedNotificationComponent comp, SystemStoryNotificationData data)
		{
			<Handle>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemStoryNotificationHandler.<Handle>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReplayLobbyStory>d__3))]
		private unsafe static ETTask ReplayLobbyStory(Scene scene)
		{
			<ReplayLobbyStory>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemStoryNotificationHandler.<ReplayLobbyStory>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsLobbyStoryRunning(Scene scene)
		{
			int num = 0;
			StoryComponent storyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((StoryComponent)(storyComponent)).IsRunning((((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID));
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				storyComponent = ((Entity)(scene)).GetComponent<StoryComponent>();
				num = ((storyComponent != null) ? 1 : 2);
			}
		}

		private static bool CanReplayLobbyStory(Scene scene)
		{
			int num = 0;
			SystemDomainComponent systemDomainComponent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 3:
					return (((SystemDomainComponent)(systemDomainComponent)).IsSwitching ? 1 : 0) == 0;
				default:
					num = (((Entity)(scene)).IsDisposed ? 1 : 2);
					break;
				case 2:
					systemDomainComponent = ((Entity)(scene)).SystemDomainComp();
					if (systemDomainComponent != null)
					{
						num = 4;
						break;
					}
					goto IL_0083;
				case 4:
					if (((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(1)))
					{
						num = 3;
						break;
					}
					goto IL_0083;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0083:
					num = 5;
					break;
				}
			}
		}

		private void OnStoryLogicFinish(LogicFinishInfo obj)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((SystemStoryItem)(_playingItem)).Status != 0)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((ETTask<bool>)(((SystemStoryComponent)(((Entity)(SceneUtil.FirstClientScene())).SystemStoryComp())).SendSystemStoryStatusReq((SystemStoryItem)(_playingItem)))).Coroutine();
					return;
				}
				_finished = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				if (_playingItem != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void OnStoryFinish(StoryFinishInfo storyFinishInfo)
		{
						goto __obf_state_180_default;
			__obf_state_180_2:
				if (((SystemStoryItem)(_playingItem)).Status != 0)
				{
					return;
				}
				goto __obf_state_180_1;
			__obf_state_180_default:
				if (_playingItem != null)
				{
					goto __obf_state_180_2;
				}
				return;
			__obf_state_180_1:
				((ETTask<bool>)(((SystemStoryComponent)(((Entity)(SceneUtil.FirstClientScene())).SystemStoryComp())).SendSystemStoryCompleteStoryReq((((SystemStoryItem)(_playingItem)).ID), (((SystemStoryItem)(_playingItem)).LogicId), (storyFinishInfo.StoryId)))).Coroutine();
				return;


		}
	}
}
