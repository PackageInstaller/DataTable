namespace VGame.Battle.API
{
	public static class SceneChangeHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GoToSceneAsync>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			public SceneSwitchOptions options;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneChangeHelper.<GoToSceneAsync>d__5*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						default:
							eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_SwitchScene
							{
								Options = options
							})))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0098;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0098:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoBattleAsync>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleEntryData entry;

			public Func<ETTask> sceneCreated;

			public Func<ETTask> beforeCloseLoading;

			public string loadingPanelName;

			public EBattleLoadMode battleLoadMode;

			public Scene clientScene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					int num3 = default;
					ESceneType eSceneType = default;
					ESystemDomainType eSystemDomainType = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0224;
						default:
							num3 = ((BattleSetupData)(((BattleEntryData)(entry)).Setup)).SceneId;
							eSceneType = SceneUtil.GetSceneTypeByID((num3));
							num2 = ((eSceneType == (ESceneType)(4)) ? 7 : 4);
							continue;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneChangeHelper.<GotoBattleAsync>d__4*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 5:
							Log.LogError((string)("[Scene] 无法获取场景类型 {0} 对应的系统类型，请检查场景类型是否支持系统切换"), (ESceneType)((int)eSceneType));
							break;
						case 0:
						{
							SceneSwitchOptions sceneSwitchOptions = new SceneSwitchOptions
							{
								SceneID = num3,
								EntrySetup = new BattleSceneEntrySetup(entry),
								SceneCreated = sceneCreated,
								BeforeCloseLoading = beforeCloseLoading,
								LoadingPanelName = loadingPanelName,
								BattleLoadMode = battleLoadMode,
								DomainOptions = new SystemDomainSwitchOptions
								{
									DomainType = eSystemDomainType
								}
							};
							eTTask = ((ETTask)(SceneChangeHelper.GoToSceneAsync((Scene)(clientScene), (sceneSwitchOptions)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0224;
						}
						case 7:
							eSystemDomainType = SystemDomainUtil.GetDefaultDomainOfScene((ESceneType)((int)eSceneType));
							num2 = ((eSystemDomainType == (ESystemDomainType)-1) ? 5 : 0);
							continue;
						case 4:
							Log.LogError((string)("[Scene] 场景 ID {0} 对应的场景类型为 {1}，不是战斗场景，请检查场景配置是否正确"), (num3), (ESceneType)((int)eSceneType));
							break;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0224:
							num2 = 6;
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoBootAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int sceneID;

			public string loadingPanelName;

			public Scene clientScene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 1 : 2);
					ESceneType eSceneType = default;
					ESystemDomainType eSystemDomainType = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							Log.LogError((string)("[Scene] 无法获取场景类型 {0} 对应的场景配置"), (ESceneType)((int)eSceneType));
							goto IL_00ee;
						case 0:
						{
							SceneSwitchOptions sceneSwitchOptions = new SceneSwitchOptions
							{
								SceneID = sceneID,
								LoadingPanelName = loadingPanelName,
								DomainOptions = new SystemDomainSwitchOptions
								{
									DomainType = eSystemDomainType
								}
							};
							eTTask = ((ETTask)(SceneChangeHelper.GoToSceneAsync((Scene)(clientScene), (sceneSwitchOptions)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_005c;
						}
						case 7:
							eSystemDomainType = SystemDomainUtil.GetDefaultDomainOfScene((ESceneType)((int)eSceneType));
							num2 = ((eSystemDomainType == (ESystemDomainType)-1) ? 5 : 0);
							continue;
						case 5:
							Log.LogError((string)("[Scene] 无法获取场景类型 {0} 对应的系统类型，请检查场景类型是否支持系统切换"), (ESceneType)((int)eSceneType));
							break;
						default:
							eSceneType = SceneUtil.GetSceneTypeByID((sceneID));
							if (eSceneType == ESceneType.None)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ee;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneChangeHelper.<GotoBootAsync>d__0*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_005c;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00ee:
							num2 = 7;
							continue;
							IL_005c:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoLobbyAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ESystemDomainType domainType;

			public Scene clientScene;

			public string loadingPanelName;

			public Func<ETTask> beforeCloseLoading;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					ESceneType eSceneType = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneChangeHelper.<GotoLobbyAsync>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 5:
							Log.LogError((string)("[Scene] 无法获取场景类型 {0} 对应的系统类型，请检查场景类型是否支持系统切换"), (ESceneType)((int)eSceneType));
							break;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a0;
						case 7:
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(clientScene), (new SystemDomainSwitchOptions
							{
								DomainType = domainType,
								LoadingPanelName = loadingPanelName
							}), (Func<ETTask>)(beforeCloseLoading)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00a0;
						case 6:
							num2 = ((domainType == (ESystemDomainType)-1) ? 5 : 7);
							continue;
						case 0:
							domainType = SystemDomainUtil.GetDefaultDomainOfScene((ESceneType)((int)eSceneType));
							goto IL_01ab;
						default:
							eSceneType = (ESceneType)3;
							if (domainType == (ESystemDomainType)-1)
							{
								num2 = 0;
								continue;
							}
							goto IL_01ab;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01ab:
							num2 = 6;
							continue;
							IL_00a0:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoLobbyAsync>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> beforeCloseLoading;

			public SystemDomainSwitchOptions domainOptions;

			public Scene clientScene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					ESceneType eSceneType = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						default:
							eSceneType = (ESceneType)3;
							num3 = SceneUtil.GetSceneIdByType((ESceneType)((int)eSceneType));
							num2 = ((num3 == -1) ? 1 : 0);
							continue;
						case 1:
							Log.LogError((string)("[Scene] 无法获取场景类型 {0} 对应的场景 ID，请检查场景配置是否正确"), (ESceneType)((int)eSceneType));
							break;
						case 0:
						{
							SceneSwitchOptions sceneSwitchOptions = new SceneSwitchOptions
							{
								SceneID = num3,
								BeforeCloseLoading = beforeCloseLoading,
								LoadingPanelName = domainOptions.LoadingPanelName,
								DomainOptions = domainOptions
							};
							eTTask = ((ETTask)(SceneChangeHelper.GoToSceneAsync((Scene)(clientScene), (sceneSwitchOptions)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_009b;
						}
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneChangeHelper.<GotoLobbyAsync>d__3*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_009b:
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
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoLoginAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string loadingPanelName;

			public Scene clientScene;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ESceneType eSceneType = default;
					int num3 = default;
					ESystemDomainType eSystemDomainType = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							Log.LogError((string)("[Scene] 无法获取场景类型 {0} 对应的系统类型，请检查场景类型是否支持系统切换"), (ESceneType)((int)eSceneType));
							break;
						case 6:
						{
							SceneSwitchOptions sceneSwitchOptions = new SceneSwitchOptions
							{
								SceneID = num3,
								LoadingPanelName = loadingPanelName,
								DomainOptions = new SystemDomainSwitchOptions
								{
									DomainType = eSystemDomainType
								}
							};
							eTTask = ((ETTask)(SceneChangeHelper.GoToSceneAsync((Scene)(clientScene), (sceneSwitchOptions)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_010b;
						}
						case 0:
							Log.LogError((string)("[Scene] 无法获取场景类型 {0} 对应的场景 ID，请检查场景配置是否正确"), (ESceneType)((int)eSceneType));
							break;
						default:
							eSceneType = (ESceneType)2;
							num3 = SceneUtil.GetSceneIdByType((ESceneType)((int)eSceneType));
							num2 = ((num3 != -1) ? 7 : 0);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SceneChangeHelper.<GotoLoginAsync>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 7:
							eSystemDomainType = SystemDomainUtil.GetDefaultDomainOfScene((ESceneType)((int)eSceneType));
							num2 = ((eSystemDomainType == (ESystemDomainType)-1) ? 5 : 6);
							continue;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_010b:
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
					}
					Exception ex2 = ex;
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<GotoBootAsync>d__0))]
		public unsafe static ETTask GotoBootAsync(Scene clientScene, int sceneID, string loadingPanelName = "")
		{
			<GotoBootAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.sceneID = sceneID;
			obj.loadingPanelName = loadingPanelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeHelper.<GotoBootAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoLoginAsync>d__1))]
		public unsafe static ETTask GotoLoginAsync(Scene clientScene, string loadingPanelName = "")
		{
			<GotoLoginAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.loadingPanelName = loadingPanelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeHelper.<GotoLoginAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoLobbyAsync>d__2))]
		public unsafe static ETTask GotoLobbyAsync(Scene clientScene, ESystemDomainType domainType = ESystemDomainType.Lobby, string loadingPanelName = "", Func<ETTask> beforeCloseLoading = null)
		{
			<GotoLobbyAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.domainType = domainType;
			obj.loadingPanelName = loadingPanelName;
			obj.beforeCloseLoading = beforeCloseLoading;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeHelper.<GotoLobbyAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoLobbyAsync>d__3))]
		internal unsafe static ETTask GotoLobbyAsync(Scene clientScene, SystemDomainSwitchOptions domainOptions, Func<ETTask> beforeCloseLoading = null)
		{
			<GotoLobbyAsync>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.domainOptions = domainOptions;
			obj.beforeCloseLoading = beforeCloseLoading;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeHelper.<GotoLobbyAsync>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoBattleAsync>d__4))]
		public unsafe static ETTask GotoBattleAsync(Scene clientScene, BattleEntryData entry, Func<ETTask> sceneCreated = null, Func<ETTask> beforeCloseLoading = null, string loadingPanelName = "", EBattleLoadMode battleLoadMode = EBattleLoadMode.Full)
		{
			<GotoBattleAsync>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.entry = entry;
			obj.sceneCreated = sceneCreated;
			obj.beforeCloseLoading = beforeCloseLoading;
			obj.loadingPanelName = loadingPanelName;
			obj.battleLoadMode = battleLoadMode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeHelper.<GotoBattleAsync>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GoToSceneAsync>d__5))]
		private unsafe static ETTask GoToSceneAsync(Scene clientScene, SceneSwitchOptions options)
		{
			<GoToSceneAsync>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.options = options;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeHelper.<GoToSceneAsync>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
