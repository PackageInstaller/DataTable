namespace VGame.FunctionView
{
	public static class LobbyAvatarTransition
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public int avatarStoryID;

			public LobbySlotPlan plan;

			internal ETTask <Start>b__0(bool _)
			{
				return LobbyAvatarTransition.EnterAvatarStory((avatarStoryID));
			}

			internal ETTask <Start>b__1()
			{
				return LobbyAvatarTransition.EnterAvatarStoryDirectly((LobbySlotPlan)(plan), (avatarStoryID));
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public bool finished;

			internal void <PlayTransition>b__0(LogicFinishInfo _)
			{
				finished = (byte)(1) != 0;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public int activityPerformID;

			public int storyLogicID;

			public LobbySlotPlan plan;

			public int avatarSlotIndex;

			public int transitionLogicID;

			internal ETTask <StartActivityAsync>b__0(bool completed)
			{
				return LobbyAvatarTransition.EnterActivityStory((activityPerformID), (storyLogicID), ((completed ? ((byte)1) : ((byte)0))) != 0);
			}

			internal ETTask <StartActivityAsync>b__1()
			{
				return LobbyAvatarTransition.EnterActivityStoryDirectly((LobbySlotPlan)(plan), (activityPerformID), (storyLogicID), (((byte)(0))) != 0);
			}

			internal void <StartActivityAsync>b__2()
			{
				LobbyAvatarTransition.ReleaseActivityAvatarCutscene((avatarSlotIndex));
			}

			internal ETTask <StartActivityAsync>b__3(bool completed)
			{
				return LobbyAvatarTransition.FinishActivityTransitionAndReenterLobby((activityPerformID), (transitionLogicID), ((completed ? ((byte)1) : ((byte)0))) != 0);
			}

			internal ETTask <StartActivityAsync>b__4()
			{
				return LobbyAvatarTransition.FinishActivityTransitionAndReenterLobby((activityPerformID), (transitionLogicID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			}

			internal void <StartActivityAsync>b__5()
			{
				LobbyAvatarTransition.ReleaseActivityAvatarCutscene((avatarSlotIndex));
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseLobbyPanel>d__20 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_CloseUIPanel evt_CloseUIPanel = new Evt_CloseUIPanel
							{
								PanelName = "LobbyPanel"
							};
							TraceRt.ViewEnter((ExprUtility.Add((-518895925), (759925533))));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_CloseUIPanel));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0125;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0125;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0125:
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
		private struct <EnterActivityStory>d__5 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int activityPerformID;

			public bool transitionCompleted;

			public int storyLogicID;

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
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
						{
							int activityPerformID = this.activityPerformID;
							bool transitionCompleted = this.transitionCompleted;
							Log.LogInfo((string)(ZString.Format((string)("{0} 活动表演 {1} 进入跳转剧情 {2}"), (string)("[ActivityPerform]"), (activityPerformID), (storyLogicID))));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory(new LogicStartArgs(storyLogicID, (ESystemType)ExprUtility.Multiply((-1691519837), (0)), 0, 0, null, (LogicFinishInfo info) =>
							{
								LobbyAvatarTransition.OnActivityStoryFinished((activityPerformID), (info), ((transitionCompleted ? ((byte)1) : ((byte)0))) != 0);
							}, null, null, null, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0), new List<int>())
							{
								PlayMode = (EStoryPlayMode)ExprUtility.Xor((-2097817526), (-2097817525)),
								DisposeMode = (EStoryDisposeMode)2
							};
							TraceRt.ViewEnter((106272351));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PlayLogicStory));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0084;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0084;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0084:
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
		private struct <EnterActivityStoryDirectly>d__4 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbySlotPlan plan;

			public int activityPerformID;

			public int storyLogicID;

			public bool transitionCompleted;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 6 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0121;
						case 3:
							plan.AvatarTransitionRunning = (byte)(1) != 0;
							eTTask = ((ETTask)(LobbyAvatarTransition.CloseLobbyPanel())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0121;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = ((num != (1)) ? 3 : 1);
							continue;
						case 5:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(LobbyAvatarTransition.EnterActivityStory((activityPerformID), (storyLogicID), ((transitionCompleted ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_012c;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012c;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_012c:
							num2 = 0;
							continue;
							IL_0121:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnterAvatarStory>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int storyLogicID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						default:
						{
							Log.LogInfo((string)(ZString.Format((string)("{0} 进入角色剧情 {1}"), (string)("[StoryAvatar]"), (storyLogicID))));
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory(new LogicStartArgs(storyLogicID, (ESystemType)ExprUtility.Multiply((-1691519837), (0)), 0, 0, null, OnAvatarStoryFinished, null, null, null, (byte)(0) != 0), new List<int>())
							{
								PlayMode = (EStoryPlayMode)(1),
								DisposeMode = (EStoryDisposeMode)2
							};
							TraceRt.ViewEnter((252372857));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(clientScene), (evt_PlayLogicStory));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0049;
						}
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0049:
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
		private struct <EnterAvatarStoryDirectly>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LobbySlotPlan plan;

			public int avatarStoryID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0163;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0158;
						default:
							num2 = ((num != (1)) ? 6 : 1);
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(LobbyAvatarTransition.EnterAvatarStory((avatarStoryID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0158;
						case 6:
							plan.AvatarTransitionRunning = (byte)(1) != 0;
							eTTask = ((ETTask)(LobbyAvatarTransition.CloseLobbyPanel())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0163;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0158:
							num2 = 3;
							continue;
							IL_0163:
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
		private struct <FinishActivityTransitionAndReenterLobby>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int transitionLogicID;

			public int activityPerformID;

			public bool transitionCompleted;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					Scene clientScene = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							if (((Entity)(clientScene)).IsDisposed)
							{
								break;
							}
							num2 = 4;
							continue;
						case 4:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = clientScene;
							Evt_DisposeLogicStory evt_DisposeLogicStory = new Evt_DisposeLogicStory
							{
								LogicID = transitionLogicID
							};
							TraceRt.ViewEnter((256750035));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_DisposeLogicStory));
							TraceRt.ViewExit();
							ET.EventSystem eventSystem2 = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene2 = clientScene;
							Evt_DisposeLogicStory evt_DisposeLogicStory2 = new Evt_DisposeLogicStory
							{
								LogicID = ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID
							};
							TraceRt.ViewEnter((436455344));
							((ET.EventSystem)(eventSystem2)).Publish((Scene)(scene2), (evt_DisposeLogicStory2));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(LobbyAvatarTransition.ReenterLobbyAfterActivity((activityPerformID), ((transitionCompleted ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01bb;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bb;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01bb:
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
		private struct <FinishAvatarStoryAndReenterLobby>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int storyID;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					if (num == 0)
					{
						goto IL_00a4;
					}
					int num2 = 0;
					while (true)
					{
						switch (num2)
						{
						case 2:
							<scene>5__2 = YIUIComponent.ClientScene;
							if (<scene>5__2 != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0024;
						case 1:
							break;
						default:
							goto IL_0074;
						}
						break;
						IL_0074:
						if (num != (1))
						{
							num2 = 2;
							continue;
						}
						goto IL_0257;
					}
					if (!((Entity)(<scene>5__2)).IsDisposed)
					{
						goto IL_00a4;
					}
					goto end_IL_0024;
					IL_00a4:
					try
					{
						num2 = ((num != 0) ? 2 : 0);
						ETTask<bool> eTTask = default;
						DormitoryComponent dormitoryComponent = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = ((ETTask<bool>)(((DormitoryComponent)(dormitoryComponent)).ReportPersonalStoryWatched((storyID)))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_016a;
							case 4:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
								return;
							case 0:
								eTTask = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_016a;
							case 3:
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							default:
								{
									dormitoryComponent = ((Entity)(<scene>5__2)).DormitoryComp();
									if (dormitoryComponent != null)
									{
										num2 = 1;
										continue;
									}
									break;
								}
								IL_016a:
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
						default:
						{
							Exception ex2 = ex;
							Log.LogError((string)(ZString.Format((string)("{0} 角色剧情 {1} 上报观看完成异常：{2}"), (string)("[StoryAvatar]"), (storyID), (Exception)(ex2))));
							break;
						}
						}
					}
					num2 = 4;
					goto IL_0214;
					IL_0214:
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02bc;
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask2)), ref this);
							return;
						case 0:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = <scene>5__2;
							TraceRt.ViewEnter((173956707));
							ETTask eTTask3 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask2 = ((ETTask)(eTTask3)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02bc;
						}
						default:
							if (!((Entity)(<scene>5__2)).IsDisposed)
							{
								num2 = 0;
								continue;
							}
							break;
						case 3:
							{
								((ETTask)(eTTask2)).GetResult();
								break;
							}
							IL_02bc:
							num2 = 3;
							continue;
						}
						break;
					}
					goto end_IL_0024;
					IL_0257:
					num2 = 2;
					goto IL_0214;
					end_IL_0024:;
				}
				catch (Exception ex3)
				{
					switch (0)
					{
					}
					Exception ex4 = ex3;
					<>1__state = -2;
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex4));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<scene>5__2 = null;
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
		private struct <PlayTransition>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int transitionLogicID;

			public string nextDesc;

			public Func<ETTask> onUnplayable;

			public LobbySlotPlan plan;

			public System.Action onBeforePlay;

			private <>c__DisplayClass16_0 <>8__1;

			public Func<bool, ETTask> onFinished;

			private Scene <scene>5__2;

			private object <>u__1;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <>7__wrap2;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					ETTask eTTask = default;
					List<ETTask> list = default;
					int num2;
					StoryComponent storyComponent = default;
					switch (num)
					{
					case 0:
						num2 = 0;
						goto IL_0030;
					default:
						num2 = 3;
						goto IL_0030;
					case 1:
						try
						{
							num2 = 7;
							EventDispatcherComponent eventDispatcherComponent = default;
							while (true)
							{
								switch (num2)
								{
								case 5:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0283;
								default:
									num2 = ((num == (1)) ? 5 : 2);
									continue;
								case 2:
								{
									list.Add(LobbyAvatarTransition.CloseLobbyPanel());
									EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
									if (eventDispatcherComponent2 == null)
									{
										eventDispatcherComponent = eventDispatcherComponent2;
										num2 = 6;
									}
									else
									{
										eventDispatcherComponent = eventDispatcherComponent2;
										num2 = 1;
									}
									continue;
								}
								case 0:
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
									return;
								case 6:
									num2 = 3;
									continue;
								case 1:
									((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayCameraSettleEvent(1671585825)));
									goto case 6;
								case 3:
									list.Add(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((500), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_0283;
								case 4:
									{
										((ETTask)(eTTask)).GetResult();
										break;
									}
									IL_0283:
									num2 = 4;
									continue;
								}
								break;
							}
						}
						finally
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								case 1:
									((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
									break;
								default:
									if (num < ExprUtility.Multiply((-1691519837), (0)))
									{
										num2 = 1;
										continue;
									}
									break;
								}
								break;
							}
						}
						num2 = 1;
						break;
					case 4:
						num2 = 15;
						break;
					case 2:
						num2 = 11;
						break;
					case 3:
						{
							num2 = 17;
							break;
						}
						IL_0030:
						while (true)
						{
							switch (num2)
							{
							case 4:
								Log.LogError((string)(ZString.Format((string)("{0} 过渡剧情 {1} 无可播放剧情，直接进入 {2}"), (string)("[StoryAvatar]"), (transitionLogicID), (string)(nextDesc))));
								eTTask = ((ETTask)(onUnplayable())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_006a;
							case 1:
								((ETTask)(eTTask)).GetResult();
								goto end_IL_0030;
							case 5:
								if (((StoryComponent)(storyComponent)).GetStoryListFormLogicId((transitionLogicID)).Count == 0)
								{
									goto IL_00d5;
								}
								num2 = 2;
								continue;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_006a;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							default:
								<>8__1 = new <>c__DisplayClass16_0();
								<scene>5__2 = YIUIComponent.ClientScene;
								storyComponent = ((Entity)(<scene>5__2)).GetComponent<StoryComponent>();
								if (storyComponent != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_00d5;
							case 2:
								{
									Log.LogInfo((string)(ZString.Format((string)("{0} 进入过渡剧情 {1}，结束后进入 {2}"), (string)("[StoryAvatar]"), (transitionLogicID), (string)(nextDesc))));
									plan.AvatarTransitionRunning = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									<>7__wrap2 = VGame.Core.Pool.ListPool<ETTask>.Get(out *(List<ETTask>*)((UIntPtr)(&list)));
									break;
								}
								IL_00d5:
								num2 = 4;
								continue;
								IL_006a:
								num2 = 1;
								continue;
							}
							goto case 1;
							continue;
							end_IL_0030:
							break;
						}
						goto end_IL_0024;
					}
					EventDispatcherComponent eventDispatcherComponent3 = default;
					System.Action action2 = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0430;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0430;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0609;
						case 9:
							num2 = 8;
							break;
						case 0:
							((EventDispatcherComponent)(eventDispatcherComponent3)).Dispatch((default));
							goto case 3;
						case 13:
							Log.LogError((string)(ZString.Format((string)("{0} 过渡剧情 {1} 非正常结束（请检查是否有 Finish 节点）"), (string)("[StoryAvatar]"), (transitionLogicID))));
							if (LobbyAvatarTransition.IsInLobby((Scene)(<scene>5__2)))
							{
								num2 = 14;
								break;
							}
							goto end_IL_0430;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0848;
						case 14:
							eTTask = ((ETTask)(onFinished((byte)ExprUtility.Multiply((-1691519837), (0)) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								break;
							}
							goto IL_0609;
						case 5:
							action2();
							goto case 9;
						default:
						{
							<>7__wrap2 = default;
							EventDispatcherComponent eventDispatcherComponent4 = YIUIComponent.EventDispatcher;
							if (eventDispatcherComponent4 == null)
							{
								eventDispatcherComponent3 = eventDispatcherComponent4;
								num2 = 3;
							}
							else
							{
								eventDispatcherComponent3 = eventDispatcherComponent4;
								num2 = 0;
							}
							break;
						}
						case 18:
							((ETTask)(eTTask)).GetResult();
							num2 = (<>8__1.finished ? 6 : 13);
							break;
						case 8:
						{
							<>8__1.finished = (byte)(0) != 0;
							LogicStartArgs logicArgs = new LogicStartArgs(transitionLogicID, (ESystemType)(0), ExprUtility.Multiply((-1691519837), (0)), ExprUtility.Multiply((-1691519837), (0)), null, (LogicFinishInfo _) =>
							{
								<>8__1.finished = (byte)(1) != 0;
							}, null, null, null, (byte)(0) != 0);
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = <scene>5__2;
							Evt_PlayLogicStory evt_PlayLogicStory = new Evt_PlayLogicStory(logicArgs, new List<int>())
							{
								PlayMode = (EStoryPlayMode)(0),
								DisposeMode = (EStoryDisposeMode)(0)
							};
							TraceRt.ViewEnter((251017658));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (evt_PlayLogicStory));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_0848;
						}
						case 3:
							num2 = 2;
							break;
						case 2:
						{
							System.Action action = onBeforePlay;
							if (action == null)
							{
								action2 = action;
								num2 = 9;
							}
							else
							{
								action2 = action;
								num2 = 5;
							}
							break;
						}
						case 17:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_05f1;
						case 6:
							Log.LogInfo((string)(ZString.Format((string)("{0} 过渡剧情 {1} 结束，进入 {2}"), (string)("[StoryAvatar]"), (transitionLogicID), (string)(nextDesc))));
							eTTask = ((ETTask)(onFinished((byte)(1) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								break;
							}
							goto IL_05f1;
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 16:
							num = (<>1__state = 4);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							{
								num = (<>1__state = 3);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
								return;
							}
							IL_0848:
							num2 = 18;
							break;
							IL_05f1:
							num2 = 12;
							break;
							IL_0609:
							num2 = 7;
							break;
						}
						continue;
						end_IL_0430:
						break;
					}
					end_IL_0024:;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<>8__1 = null;
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>8__1 = null;
				<scene>5__2 = null;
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
		private struct <ReenterLobbyAfterActivity>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool allCompleted;

			public int activityPerformID;

			private Scene <scene>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 5 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num2 = ((!allCompleted) ? 8 : 13);
							continue;
						case 13:
							eTTask = ((ETTask)(LobbyAvatarTransition.ReportActivityPlayed((Scene)(<scene>5__2), (activityPerformID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_0099;
						case 1:
							if (!((Entity)(<scene>5__2)).IsDisposed)
							{
								num2 = 10;
								continue;
							}
							break;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							Log.LogWarning((string)(ZString.Format((string)("{0} 活动表演 {1} 剧情未全部正常播完，不上报已播放"), (string)("[ActivityPerform]"), (activityPerformID))));
							goto IL_0087;
						case 6:
							<scene>5__2 = YIUIComponent.ClientScene;
							if (<scene>5__2 != null)
							{
								num2 = 7;
								continue;
							}
							break;
						case 10:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene scene = <scene>5__2;
							TraceRt.ViewEnter((530473597));
							ETTask eTTask2 = ((ET.EventSystem)(eventSystem)).PublishAsync((Scene)(scene), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_028c;
						}
						case 7:
							if (((Entity)(<scene>5__2)).IsDisposed)
							{
								break;
							}
							num2 = 3;
							continue;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_028c;
						default:
							num2 = ((num == (1)) ? 0 : 6);
							continue;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_0087;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0099;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0099:
							num2 = 4;
							continue;
							IL_028c:
							num2 = 9;
							continue;
							IL_0087:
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
					<scene>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<scene>5__2 = null;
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
		private struct <ReportActivityPlayed>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int activityPerformID;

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
					int num2 = ((num == 0) ? 0 : 5);
					ETTask<bool> eTTask = default;
					CMainActivityPerformance cMainActivityPerformance = default;
					LobbyComponent lobbyComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0112;
						case 2:
							Log.LogError((string)(ZString.Format((string)("{0} 活动表演 {1} 上报已播放失败：大厅组件不存在"), (string)("[ActivityPerform]"), (activityPerformID))));
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							cMainActivityPerformance = ((TbMainActivityPerformance)(((Tables)(CfgManager.tables)).TbMainActivityPerformance)).GetOrDefault((activityPerformID));
							num2 = ((cMainActivityPerformance == null) ? 7 : 1);
							continue;
						case 7:
							Log.LogError((string)(ZString.Format((string)("{0} 活动表演 {1} 配置不存在，无法上报已播放"), (string)("[ActivityPerform]"), (activityPerformID))));
							break;
						case 1:
							lobbyComponent = ((Entity)(scene)).LobbyComp();
							num2 = ((lobbyComponent == null) ? 2 : 6);
							continue;
						case 6:
							eTTask = ((ETTask<bool>)(((LobbyComponent)(lobbyComponent)).ReportPlayed((CMainActivityPerformance)(cMainActivityPerformance)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0112;
						case 3:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0112:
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
		private struct <RequestActivityVideoKey>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public int activityPerformID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					ETTask<bool> eTTask = default;
					LobbyComponent lobbyComponent = default;
					CMainActivityPerformance cMainActivityPerformance = default;
					Scene scene = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 9:
							Log.LogError((string)(ZString.Format((string)("{0} 活动表演 {1} 申请视频密钥失败：大厅组件不存在"), (string)("[ActivityPerform]"), (activityPerformID))));
							flag = (byte)(0) != 0;
							break;
						case 2:
							Log.LogError((string)(ZString.Format((string)("{0} 活动表演 {1} 配置不存在，无法申请视频密钥"), (string)("[ActivityPerform]"), (activityPerformID))));
							flag = (byte)(0) != 0;
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							eTTask = ((ETTask<bool>)(((LobbyComponent)(lobbyComponent)).RequestActivityPerformVideoKey((CMainActivityPerformance)(cMainActivityPerformance)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00de;
						case 7:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							if (clientScene == null)
							{
								scene = clientScene;
								num2 = 5;
							}
							else
							{
								scene = clientScene;
								num2 = 10;
							}
							continue;
						}
						case 3:
							lobbyComponent = (LobbyComponent)obj2;
							num2 = ((lobbyComponent != null) ? 8 : 9);
							continue;
						default:
							cMainActivityPerformance = ((TbMainActivityPerformance)(((Tables)(CfgManager.tables)).TbMainActivityPerformance)).GetOrDefault((activityPerformID));
							num2 = ((cMainActivityPerformance != null) ? 7 : 2);
							continue;
						case 5:
							obj = null;
							goto IL_0230;
						case 10:
							obj = ((Entity)(scene)).LobbyComp();
							goto IL_0230;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00de;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0230:
							obj2 = obj;
							num2 = 3;
							continue;
							IL_00de:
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
		private struct <StartActivityAsync>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public int activityPerformID;

			public int storyLogicID;

			public LobbySlotPlan plan;

			public int transitionLogicID;

			private <>c__DisplayClass2_0 <>8__1;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 7 : 1);
					ETTask<bool> eTTask = default;
					Scene clientScene = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							if (!((Entity)(clientScene)).IsDisposed)
							{
								num2 = 10;
								continue;
							}
							goto IL_0306;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03b1;
						case 4:
							<>8__1.plan.AvatarTransitionRunning = (byte)(0) != 0;
							break;
						case 0:
							Log.LogInfo((string)(ZString.Format((string)("{0} 活动表演 {1} 未配置交互剧情，直接进入跳转剧情 {2}"), (string)("[ActivityPerform]"), (<>8__1.activityPerformID), (<>8__1.storyLogicID))));
							LobbyAvatarTransition.ReleaseActivityAvatarCutscene((<>8__1.avatarSlotIndex));
							((ETTask)(LobbyAvatarTransition.EnterActivityStoryDirectly((LobbySlotPlan)(<>8__1.plan), (<>8__1.activityPerformID), (<>8__1.storyLogicID), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
							break;
						case 5:
							num2 = ((<>8__1.transitionLogicID > 0) ? 9 : 0);
							continue;
						case 3:
						{
							bool flag = ((ETTask<bool>)(eTTask)).GetResult();
							clientScene = YIUIComponent.ClientScene;
							if (flag && clientScene != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_0306;
						}
						case 10:
							if (!LobbyAvatarTransition.IsInLobby((Scene)(clientScene)))
							{
								goto IL_0306;
							}
							num2 = 5;
							continue;
						default:
							<>8__1 = new <>c__DisplayClass2_0();
							<>8__1.activityPerformID = activityPerformID;
							<>8__1.storyLogicID = storyLogicID;
							<>8__1.plan = plan;
							<>8__1.transitionLogicID = transitionLogicID;
							<>8__1.avatarSlotIndex = LobbyAvatarTransition.FindActivityAvatarSlot();
							<>8__1.plan.AvatarTransitionRunning = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							eTTask = ((ETTask<bool>)(LobbyAvatarTransition.RequestActivityVideoKey((<>8__1.activityPerformID)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_03b1;
						case 8:
							((ETTask)(LobbyAvatarTransition.PlayTransition((LobbySlotPlan)(<>8__1.plan), (<>8__1.transitionLogicID), (Func<bool, ETTask>)((Func<bool, ETTask>)((bool completed) => LobbyAvatarTransition.EnterActivityStory((<>8__1.activityPerformID), (<>8__1.storyLogicID), ((completed ? ((byte)1) : ((byte)0))) != 0))), (Func<ETTask>)((Func<ETTask>)(() => LobbyAvatarTransition.EnterActivityStoryDirectly((LobbySlotPlan)(<>8__1.plan), (<>8__1.activityPerformID), (<>8__1.storyLogicID), (((byte)(0))) != 0))), (string)(ZString.Format((string)("活动表演 {0} 跳转剧情 {1}"), (<>8__1.activityPerformID), (<>8__1.storyLogicID))), (System.Action)((System.Action)(() =>
							{
								LobbyAvatarTransition.ReleaseActivityAvatarCutscene((<>8__1.avatarSlotIndex));
							}))))).Coroutine();
							break;
						case 9:
							num2 = ((<>8__1.storyLogicID > 0) ? 8 : 11);
							continue;
						case 11:
							{
								((ETTask)(LobbyAvatarTransition.PlayTransition((LobbySlotPlan)(<>8__1.plan), (<>8__1.transitionLogicID), (Func<bool, ETTask>)((Func<bool, ETTask>)((bool completed) => LobbyAvatarTransition.FinishActivityTransitionAndReenterLobby((<>8__1.activityPerformID), (<>8__1.transitionLogicID), ((completed ? ((byte)1) : ((byte)0))) != 0))), (Func<ETTask>)((Func<ETTask>)(() => LobbyAvatarTransition.FinishActivityTransitionAndReenterLobby((<>8__1.activityPerformID), (<>8__1.transitionLogicID), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))), (string)(ZString.Format((string)("活动表演 {0} 返回大厅"), (<>8__1.activityPerformID))), (System.Action)((System.Action)(() =>
								{
									LobbyAvatarTransition.ReleaseActivityAvatarCutscene((<>8__1.avatarSlotIndex));
								}))))).Coroutine();
								break;
							}
							IL_0306:
							num2 = 4;
							continue;
							IL_03b1:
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
					<>8__1 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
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

		private const string ActivityLogTag = "[ActivityPerform]";

		private const string LogTag = "[StoryAvatar]";

		private const float CameraSettleDuration = 0.5f;

		public static void StartActivity(LobbySlotPlan plan, int activityPerformID, int transitionLogicID, int storyLogicID)
		{
			if (plan == null)
			{
				return;
			}
						goto __obf_state_215_default;
			__obf_state_215_4:
				if (storyLogicID <= 0)
				{
					goto __obf_state_215_3;
				}
				goto IL_0036;
			__obf_state_215_0:
				if (plan.AvatarTransitionRunning)
				{
					return;
				}
				goto __obf_state_215_1;
			__obf_state_215_3:
				Log.LogError((string)(ZString.Format((string)("{0} 活动表演 {1} 未配置交互剧情与跳转剧情，忽略点击"), (string)("[ActivityPerform]"), (activityPerformID))));
				return;
			__obf_state_215_1:
				if (transitionLogicID <= 0)
				{
					goto __obf_state_215_4;
				}
				goto IL_0036;
			__obf_state_215_default:
				if (activityPerformID > 0)
				{
					goto __obf_state_215_0;
				}
				return;
			__obf_state_215_5:
				{
					((ETTask)(LobbyAvatarTransition.StartActivityAsync((LobbySlotPlan)(plan), (activityPerformID), (transitionLogicID), (storyLogicID)))).Coroutine();
					return;
				}
			IL_0036:
				goto __obf_state_215_5;


		}

		[AsyncStateMachine(typeof(<StartActivityAsync>d__2))]
		private unsafe static ETTask StartActivityAsync(LobbySlotPlan plan, int activityPerformID, int transitionLogicID, int storyLogicID)
		{
			<StartActivityAsync>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.plan = plan;
			obj.activityPerformID = activityPerformID;
			obj.transitionLogicID = transitionLogicID;
			obj.storyLogicID = storyLogicID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<StartActivityAsync>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RequestActivityVideoKey>d__3))]
		private unsafe static ETTask<bool> RequestActivityVideoKey(int activityPerformID)
		{
			<RequestActivityVideoKey>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.activityPerformID = activityPerformID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<RequestActivityVideoKey>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterActivityStoryDirectly>d__4))]
		private unsafe static ETTask EnterActivityStoryDirectly(LobbySlotPlan plan, int activityPerformID, int storyLogicID, bool transitionCompleted)
		{
			<EnterActivityStoryDirectly>d__4 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.plan = plan;
			obj.activityPerformID = activityPerformID;
			obj.storyLogicID = storyLogicID;
			obj.transitionCompleted = transitionCompleted;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<EnterActivityStoryDirectly>d__4*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterActivityStory>d__5))]
		private unsafe static ETTask EnterActivityStory(int activityPerformID, int storyLogicID, bool transitionCompleted)
		{
			<EnterActivityStory>d__5 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.activityPerformID = activityPerformID;
			obj.storyLogicID = storyLogicID;
			obj.transitionCompleted = transitionCompleted;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<EnterActivityStory>d__5*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe static int FindActivityAvatarSlot()
		{
			int num = 2;
			LobbySlotPlan lobbySlotPlan = default;
			int num2 = default;
			LobbySlotPlan.SlotData slotData = default;
			object obj2 = default;
			DisplayContext displayContext = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if (((LobbySlotPlan)(lobbySlotPlan)).TryGetSlot((num2), out *(LobbySlotPlan.SlotData*)((UIntPtr)(&slotData))))
					{
						num = 0;
						continue;
					}
					goto IL_0068;
				case 5:
					lobbySlotPlan = (LobbySlotPlan)obj2;
					if (lobbySlotPlan != null)
					{
						num = 3;
						continue;
					}
					goto IL_0068;
				case 3:
					if (((LobbySlotPlan)(lobbySlotPlan)).TryGetSlotByFlow<LobbyActivityPerformanceFlow>(out *(int*)((UIntPtr)(&num2))))
					{
						num = 1;
						continue;
					}
					goto IL_0068;
				case 4:
					obj = null;
					goto IL_00d3;
				case 6:
					obj = ((DisplayContext)(displayContext)).GetExtra<LobbySlotPlan>();
					goto IL_00d3;
				case 0:
					{
						if (!((LobbySlotPlan.SlotData*)((nint)(&slotData)))->IsStoryAvatar)
						{
							goto IL_0068;
						}
						return num2;
					}
					IL_00d3:
					obj2 = obj;
					num = 5;
					continue;
					IL_0068:
					return -1;
				}
				DisplayContext displayContext2 = DisplayUtility.GetActiveContext((Scene)(YIUIComponent.ClientScene));
				if (displayContext2 == null)
				{
					displayContext = displayContext2;
					num = 4;
				}
				else
				{
					displayContext = displayContext2;
					num = 6;
				}
			}
		}

		private static void ReleaseActivityAvatarCutscene(int avatarSlotIndex)
		{
			int num = 3;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (avatarSlotIndex < 0)
					{
						return;
					}
					num = 2;
					break;
				case 2:
				{
					Log.LogInfo((string)(ZString.Format((string)("{0} 跳转剧情开始，卸载活动替代物槽位 {1} 的 cutscene"), (string)("[ActivityPerform]"), (avatarSlotIndex))));
					EventDispatcherComponent eventDispatcherComponent2 = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent2 == null)
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 0;
					}
					else
					{
						eventDispatcherComponent = eventDispatcherComponent2;
						num = 1;
					}
					break;
				}
				case 0:
					return;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).Dispatch((new DisplayReleaseSlotCutsceneEvent(avatarSlotIndex)));
					return;
				}
			}
		}

		private static void OnActivityStoryFinished(int activityPerformID, LogicFinishInfo info, bool transitionCompleted)
		{
			Log.LogInfo((string)(ZString.Format((string)("{0} 活动表演 {1} 跳转剧情 {2} 播放结束，返回主界面"), (string)("[ActivityPerform]"), (activityPerformID), (info.LogicId))));
			((ETTask)(LobbyAvatarTransition.ReenterLobbyAfterActivity((activityPerformID), ((transitionCompleted ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<FinishActivityTransitionAndReenterLobby>d__9))]
		private unsafe static ETTask FinishActivityTransitionAndReenterLobby(int activityPerformID, int transitionLogicID, bool transitionCompleted)
		{
			<FinishActivityTransitionAndReenterLobby>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.activityPerformID = activityPerformID;
			obj.transitionLogicID = transitionLogicID;
			obj.transitionCompleted = transitionCompleted;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<FinishActivityTransitionAndReenterLobby>d__9*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReenterLobbyAfterActivity>d__10))]
		private unsafe static ETTask ReenterLobbyAfterActivity(int activityPerformID, bool allCompleted)
		{
			<ReenterLobbyAfterActivity>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.activityPerformID = activityPerformID;
			obj.allCompleted = allCompleted;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<ReenterLobbyAfterActivity>d__10*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReportActivityPlayed>d__11))]
		private unsafe static ETTask ReportActivityPlayed(Scene scene, int activityPerformID)
		{
			<ReportActivityPlayed>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.activityPerformID = activityPerformID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<ReportActivityPlayed>d__11*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static void Start(LobbySlotPlan plan, int avatarStoryID, int transitionLogicID)
		{
			int num = 2;
			<>c__DisplayClass14_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (obj.plan.AvatarTransitionRunning)
					{
						return;
					}
					num = 5;
					continue;
				case 1:
					if (obj.avatarStoryID <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 4;
					continue;
				case 0:
					Log.LogInfo((string)(ZString.Format((string)("{0} 角色剧情 {1} 未配置过渡剧情，直接进入"), (string)("[StoryAvatar]"), (obj.avatarStoryID))));
					((ETTask)(LobbyAvatarTransition.EnterAvatarStoryDirectly((LobbySlotPlan)(obj.plan), (obj.avatarStoryID)))).Coroutine();
					return;
				case 5:
					num = ((transitionLogicID <= 0) ? 0 : 3);
					continue;
				case 3:
					((ETTask)(LobbyAvatarTransition.PlayTransition((LobbySlotPlan)(obj.plan), (transitionLogicID), (Func<bool, ETTask>)(new Func<bool, ETTask>(obj.<Start>b__0)), (Func<ETTask>)(new Func<ETTask>(obj.<Start>b__1)), (string)(ZString.Format((string)("角色剧情 {0}"), (obj.avatarStoryID))), (System.Action)(null)))).Coroutine();
					return;
				}
				obj = new <>c__DisplayClass14_0();
				obj.avatarStoryID = avatarStoryID;
				obj.plan = plan;
				if (obj.plan != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<EnterAvatarStoryDirectly>d__15))]
		private unsafe static ETTask EnterAvatarStoryDirectly(LobbySlotPlan plan, int avatarStoryID)
		{
			<EnterAvatarStoryDirectly>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.plan = plan;
			obj.avatarStoryID = avatarStoryID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<EnterAvatarStoryDirectly>d__15*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayTransition>d__16))]
		private unsafe static ETTask PlayTransition(LobbySlotPlan plan, int transitionLogicID, Func<bool, ETTask> onFinished, Func<ETTask> onUnplayable, string nextDesc, System.Action onBeforePlay = null)
		{
			<PlayTransition>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.plan = plan;
			obj.transitionLogicID = transitionLogicID;
			obj.onFinished = onFinished;
			obj.onUnplayable = onUnplayable;
			obj.nextDesc = nextDesc;
			obj.onBeforePlay = onBeforePlay;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<PlayTransition>d__16*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<EnterAvatarStory>d__17))]
		private unsafe static ETTask EnterAvatarStory(int storyLogicID)
		{
			<EnterAvatarStory>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.storyLogicID = storyLogicID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<EnterAvatarStory>d__17*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void OnAvatarStoryFinished(LogicFinishInfo info)
		{
			Log.LogInfo((string)(ZString.Format((string)("{0} 角色剧情 {1} 播放结束，返回主界面"), (string)("[StoryAvatar]"), (info.LogicId))));
			((ETTask)(LobbyAvatarTransition.FinishAvatarStoryAndReenterLobby((info.LogicId)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<FinishAvatarStoryAndReenterLobby>d__19))]
		private unsafe static ETTask FinishAvatarStoryAndReenterLobby(int storyID)
		{
			<FinishAvatarStoryAndReenterLobby>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.storyID = storyID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<FinishAvatarStoryAndReenterLobby>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseLobbyPanel>d__20))]
		private unsafe static ETTask CloseLobbyPanel()
		{
			<CloseLobbyPanel>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LobbyAvatarTransition.<CloseLobbyPanel>d__20*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool IsInLobby(Scene scene)
		{
			object obj;
			if (scene == null)
			{
				obj = null;
				goto IL_0074;
			}
			int num = 3;
			goto IL_0008;
			IL_0008:
			SystemDomainComponent systemDomainComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					systemDomainComponent = (SystemDomainComponent)obj2;
					num = ((systemDomainComponent == null) ? 1 : 0);
					continue;
				case 0:
					return ((SystemDomainComponent)(systemDomainComponent)).IsDomainActive((ESystemDomainType)(ExprUtility.Xor((-2097817526), (-2097817525))));
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			obj = ((Entity)(scene)).SystemDomainComp();
			goto IL_0074;
			IL_0074:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}
	}
}
