namespace VGame.Battle.API
{
	public static class SystemDomainChangeHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <GotoDomainAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ESystemDomainType domainType;

			public string loadingPanelName;

			public PanelOpenOptions panelOptions;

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
					int num2 = ((num == 0) ? 0 : 11);
					ETTask eTTask = default;
					SystemDomainSwitchOptions systemDomainSwitchOptions = default;
					ESceneType eSceneType = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemDomainChangeHelper.<GotoDomainAsync>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 4:
							num2 = (SystemDomainUtil.IsDomainBelongToScene((ESystemDomainType)((int)domainType), (ESceneType)(3)) ? 2 : 1);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fc;
						case 5:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num != (1)) ? 9 : 7);
							continue;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemDomainChangeHelper.<GotoDomainAsync>d__2*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 3:
							systemDomainSwitchOptions = new SystemDomainSwitchOptions
							{
								DomainType = domainType,
								LoadingPanelName = loadingPanelName,
								PanelOpenOptions = panelOptions
							};
							eSceneType = ((SceneComponent)(((Entity)(clientScene)).GetComponent<SceneComponent>())).GetCurrentSceneType();
							num2 = (SystemDomainUtil.IsDomainBelongToScene((ESystemDomainType)((int)domainType), (ESceneType)((int)eSceneType)) ? 12 : 4);
							continue;
						case 9:
							num2 = ((domainType != (ESystemDomainType)-1) ? 3 : 13);
							continue;
						case 10:
							((ETTask)(eTTask)).GetResult();
							break;
						case 2:
							eTTask = ((ETTask)(SceneChangeHelper.GotoLobbyAsync((Scene)(clientScene), (systemDomainSwitchOptions), (Func<ETTask>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00fc;
						case 13:
							Log.LogError((string)("[System][Domain] 系统类型 {0} 非法，无法切换"), (ESystemDomainType)((int)domainType));
							break;
						case 12:
							eTTask = ((ETTask)(((EventSystem)(Singleton<EventSystem>.Instance)).PublishAsync((Scene)(clientScene), (new Evt_SwitchSystemDomain
							{
								Options = systemDomainSwitchOptions
							})))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_014f;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014f;
						case 1:
							{
								Log.LogError((string)("[System][Domain] 系统不属于当前场景且无法自动切换场景，系统类型：{0}，场景类型：{1}"), (ESystemDomainType)((int)domainType), (ESceneType)((int)eSceneType));
								break;
							}
							IL_014f:
							num2 = 5;
							continue;
							IL_00fc:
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
		private struct <GotoLobbyAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			public string loadingPanelName;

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
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_011c;
						default:
							eTTask = ((ETTask)(SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(ExprUtility.Xor((-2097817526), (-2097817525))), (string)(loadingPanelName), (default)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_011c;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemDomainChangeHelper.<GotoLobbyAsync>d__0*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_011c:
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
		private struct <GotoLobbyAsync>d__1 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Scene clientScene;

			public string loadingPanelName;

			public PanelOpenOptions panelOptions;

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
						default:
							eTTask = ((ETTask)(SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(1), (string)(loadingPanelName), (panelOptions)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008a;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref *(SystemDomainChangeHelper.<GotoLobbyAsync>d__1*)((UIntPtr)Unsafe.AsPointer(ref this)));
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008a;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008a:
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

		[AsyncStateMachine(typeof(<GotoLobbyAsync>d__0))]
		public unsafe static ETTask GotoLobbyAsync(Scene clientScene, string loadingPanelName = "")
		{
			<GotoLobbyAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.loadingPanelName = loadingPanelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemDomainChangeHelper.<GotoLobbyAsync>d__0*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoLobbyAsync>d__1))]
		public unsafe static ETTask GotoLobbyAsync(Scene clientScene, PanelOpenOptions panelOptions, string loadingPanelName = "")
		{
			<GotoLobbyAsync>d__1 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.panelOptions = panelOptions;
			obj.loadingPanelName = loadingPanelName;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemDomainChangeHelper.<GotoLobbyAsync>d__1*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<GotoDomainAsync>d__2))]
		public unsafe static ETTask GotoDomainAsync(Scene clientScene, ESystemDomainType domainType, string loadingPanelName = "", PanelOpenOptions panelOptions = default(PanelOpenOptions))
		{
			<GotoDomainAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clientScene = clientScene;
			obj.domainType = domainType;
			obj.loadingPanelName = loadingPanelName;
			obj.panelOptions = panelOptions;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SystemDomainChangeHelper.<GotoDomainAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
