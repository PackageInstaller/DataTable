namespace VGame.YIUI.DormStory
{
	public sealed class StoryView : StoryViewBase, IYIUIOpen<cfg.ip_character.IPCharacterEnum>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <_>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<_>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(storyView._loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0));
								list.Add(((VGame.YIUI.DormStory.StoryView)(storyView)).<>n__0());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_00fd;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00fd;
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00fd:
								num2 = 3;
								continue;
							}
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
									goto IL_01ab;
								}
								break;
							case 1:
								((IDisposable)<_>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01ab:
							num2 = 1;
						}
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<_>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<_>5__2 = default;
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
		private struct <OnGoToBase>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					PersonalStoryDisplayData pendingStoryData = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							SystemStoryUtil.SetPendingLobbyDisplayRequest((LobbyDisplayRequest)(LobbyDisplayRequest.ForStoryAvatar((cfg.ip_character.IPCharacterEnum)((int)pendingStoryData.IP), (pendingStoryData.StoryId))));
							goto IL_015c;
						case 3:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((ExprUtility.Multiply((1580000181), (-158244518))));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)("CommonLoadingPanel"));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00c9;
						}
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c9;
						default:
							pendingStoryData = storyView._pendingStoryData;
							if (pendingStoryData != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_015c;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_015c:
							num2 = 3;
							continue;
							IL_00c9:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryView <>4__this;

			public cfg.ip_character.IPCharacterEnum ip;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							storyView._itemsHiddenOnDisable = (byte)(0) != 0;
							storyView._ipCharacterEnum = ip;
							storyView._component.CurrentIP = ip;
							((VGame.YIUI.DormStory.StoryView)(storyView)).RefreshView();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00b6;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b6;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00b6:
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
		private struct <OnReviewStory>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PersonalStoryDisplayData data;

			public StoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 1);
					int num4 = default;
					ETTask eTTask = default;
					int num8 = default;
					int num6 = default;
					int num7 = default;
					while (true)
					{
						int num9;
						int num3;
						cfg.ip_character.IPCharacterEnum iPCharacterEnum;
						switch (num2)
						{
						case 5:
							num2 = ((data.ArchiveStoryId <= 0) ? 2 : 6);
							continue;
						default:
							if (data != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 6:
							num9 = data.ArchiveStoryId;
							goto IL_01c1;
						case 0:
							num3 = num4;
							iPCharacterEnum = storyView._ipCharacterEnum;
							goto IL_01eb;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
						{
							int num10 = num8;
							if (data.IP == cfg.ip_character.IPCharacterEnum.None)
							{
								num4 = num10;
								num2 = 0;
							}
							else
							{
								num4 = num10;
								num2 = 8;
							}
							continue;
						}
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0123;
						case 2:
							num9 = data.StoryId;
							goto IL_01c1;
						case 4:
						{
							int num5 = num6;
							cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = (cfg.ip_character.IPCharacterEnum)num7;
							eTTask = ((ETTask)(DormStoryReviewHelper.Play((num5), (cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2), (-1)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0123;
						}
						case 8:
							num3 = num4;
							iPCharacterEnum = data.IP;
							goto IL_01eb;
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_01c1:
							num8 = num9;
							num2 = 3;
							continue;
							IL_0123:
							num2 = 10;
							continue;
							IL_01eb:
							num7 = (int)iPCharacterEnum;
							num6 = num3;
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
		private struct <OnReviewStoryPopupCallback>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Func<ETTask> close;

			public MessageBoxStyle style;

			public StoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = ((ETTask)(((VGame.YIUI.DormStory.StoryView)(storyView)).OnReviewStory((PersonalStoryDisplayData)(storyView._pendingStoryData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_009a;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009a;
						default:
							num2 = ((num == (1)) ? 5 : 6);
							break;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (style == (MessageBoxStyle)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								num2 = 7;
								break;
							}
							goto end_IL_0034;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012b;
						case 6:
							eTTask = ((ETTask)(close())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								break;
							}
							goto IL_012b;
						case 1:
							{
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							}
							IL_009a:
							num2 = 0;
							break;
							IL_012b:
							num2 = 2;
							break;
						}
						continue;
						end_IL_0034:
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
		private struct <OpenReviewStoryPopup>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PersonalStoryDisplayData data;

			public StoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
						{
							PlotRecapPopupData plotRecapPopupData = new PlotRecapPopupData
							{
								Title = data.StoryTitle,
								Style = (MessageBoxStyle)7,
								PopupState = (CommonPopupState)(1),
								Mode = (PlotRecapPopupData.EContentMode)ExprUtility.Multiply((-1691519837), (0)),
								Icon = data.Icon,
								Description = data.StoryDes,
								ShowTitleIcon = ((byte)(0) != 0),
								OkLabel = "开启回忆",
								CancelLabel = "取消",
								Callback = storyView.OnReviewStoryPopupCallback
							};
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPopupPanel, PlotRecapPopupData>((PlotRecapPopupData)(plotRecapPopupData), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0164;
						}
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0164;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0164:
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
		private struct <PlayByAnimEventShow>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((UIBase)(storyView)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00e9;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e9;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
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
		private struct <ReplayOnEnableAsync>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							storyView._itemsHiddenOnDisable = (byte)(0) != 0;
							if (storyView._loopScroll != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							if (storyView._storyDatas.Count == 0)
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
							if (!((UIBase)(storyView)).ActiveSelf)
							{
								break;
							}
							num2 = 3;
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0162;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0162;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (storyView._itemsHiddenOnDisable)
							{
								num2 = 2;
								continue;
							}
							break;
						case 1:
							{
								((VGame.YIUI.DormStory.StoryView)(storyView)).SetVisibleItemsActive((((byte)(1))) != 0);
								((VGame.YIUI.DormStory.StoryView)(storyView)).PrepareVisibleItemsInitHide();
								((ETTask)(((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(storyView._loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_0162:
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
		private struct <ShowLockedStoryPopup>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PersonalStoryDisplayData data;

			public StoryView <>4__this;

			private List<int> <taskIds>5__2;

			private TaskComponent <taskComp>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryView storyView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 8 : 6);
					ETTask<bool> eTTask = default;
					string text2 = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							((ETTask<bool>)(eTTask)).GetResult();
							goto IL_007e;
						case 9:
							if (<taskComp>5__3 != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_007e;
						default:
							if (data.ServerTaskItems != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_006c;
						case 1:
							eTTask = ((ETTask<bool>)(((TaskComponent)(<taskComp>5__3)).RequestAndSyncTaskInfo((IList<int>)(<taskIds>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0183;
						case 10:
							text2 = VGame.YIUI.DormStory.StoryView.BuildUnlockConditionTextFromServer((List<PersonalStoryTaskItemData>)(data.ServerTaskItems), (string)(data.LockedText));
							goto IL_00e2;
						case 3:
							if (data.ServerTaskItems.Count > 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_006c;
						case 4:
							<taskIds>5__2 = VGame.YIUI.DormStory.StoryView.GetStoryUnlockTaskIds((data.StoryId));
							<taskComp>5__3 = ((Entity)(YIUIComponent.ClientScene)).TaskComp();
							if (<taskIds>5__2.Count > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 9;
								continue;
							}
							goto IL_007e;
						case 6:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0183;
						case 5:
							text2 = VGame.YIUI.DormStory.StoryView.BuildUnlockConditionText((List<int>)(<taskIds>5__2), (TaskComponent)(<taskComp>5__3), (string)(data.LockedText));
							<taskIds>5__2 = null;
							<taskComp>5__3 = null;
							goto IL_00e2;
						case 7:
							{
								string text = text2;
								Action<CommonPopupCallbackData> action = storyView.OnUnlockStoryPopupCallback;
								int num3 = 7;
								int num4 = 1;
								int num5 = ExprUtility.Multiply((-1691519837), (0));
								TraceRt.ViewEnter((ExprUtility.Xor((1760341351), (1812622659))));
								UIHelper.ShowMessagePopup((string)(text), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num3), (string)("提示"), (string)("前往养成"), (string)("取消"), (((byte)num4)) != 0, (null), (CommonPopupState)(num5));
								TraceRt.ViewExit();
								break;
							}
							IL_00e2:
							num2 = 7;
							continue;
							IL_0183:
							num2 = 0;
							continue;
							IL_007e:
							num2 = 5;
							continue;
							IL_006c:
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
		private struct <UnlockStoryCondition>d__34 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006e;
						default:
							eTTask = ((ETTask)(CultivationEntryUtil.TryEnterAsync((0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_006e;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_006e:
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

		private YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem> _loopScroll;

		private readonly List<PersonalStoryDisplayData> _storyDatas = new List<PersonalStoryDisplayData>();

		private cfg.ip_character.IPCharacterEnum _ipCharacterEnum;

		private const int HiddenFollowConditionTextId = 300733;

		private YIUI_DormStoryComponent _component;

		private PersonalStoryDisplayData _pendingStoryData;

		private bool _itemsHiddenOnDisable;

		public bool HasContent { get; private set; } = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		protected override void Initialize()
		{
			YIUIComponent instance = YIUIComponent.Instance;
			TraceRt.ViewEnter((156737842));
			YIUI_DormStoryComponent component = ((Entity)(instance)).GetOrAddComponent<YIUI_DormStoryComponent>();
			TraceRt.ViewExit();
			_component = component;
			_loopScroll = new YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>(((VGame.YIUI.DormStory.StoryViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, StoryItemRenderer);
			((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).SetOnClickInfo((string)("u_EventClick"), (YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>.OnClickItemEvent)(new YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>.OnClickItemEvent(OnStoryItemClick)));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(cfg.ip_character.IPCharacterEnum ip)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.ip = ip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_itemsHiddenOnDisable)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((VGame.YIUI.DormStory.StoryView)(this)).ReplayOnEnableAsync())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<ReplayOnEnableAsync>d__15))]
		private unsafe ETTask ReplayOnEnableAsync()
		{
			<ReplayOnEnableAsync>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnDisable()
		{
			_itemsHiddenOnDisable = ((VGame.YIUI.DormStory.StoryView)(this)).SetVisibleItemsActive((((byte)(0))) != 0);
		}

		protected override void OnDestroy()
		{
		}

		[AsyncStateMachine(typeof(<PlayByAnimEventShow>d__18))]
		public unsafe override ETTask PlayByAnimEventShow()
		{
			<PlayByAnimEventShow>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__19))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshView()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					CharacterComponent characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
					IPCharacterData iPCharacterData = ((YIUI_DormStoryComponent)(_component)).GetIPCharacterData((CharacterComponent)(characterComponent), (cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum));
					((YIUI_DormStoryComponent)(_component)).BuildDisplayList((cfg.ip_character.IPCharacterEnum)((int)_ipCharacterEnum), (IPCharacterData)(iPCharacterData), (List<PersonalStoryDisplayData>)(_storyDatas));
					((VGame.YIUI.DormStory.StoryView)(this)).SetVisibleItemsActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).SetDataRefresh((IList<PersonalStoryDisplayData>)(_storyDatas));
					((VGame.YIUI.DormStory.StoryView)(this)).NotifyPanelEmpty((((_storyDatas.Count == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					if (_storyDatas.Count == 0)
					{
						return;
					}
					break;
				}
				case 1:
					((ETTask)(((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private bool SetVisibleItemsActive(bool active)
		{
			int num = 9;
			int num2 = default;
			CommonStoryItem commonStoryItem = default;
			GameObject gameObject = default;
			object obj2 = default;
			bool result = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 8:
				{
					CommonStoryItem commonStoryItem2 = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (commonStoryItem2 == null)
					{
						commonStoryItem = commonStoryItem2;
						num = 6;
					}
					else
					{
						commonStoryItem = commonStoryItem2;
						num = 7;
					}
					break;
				}
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0085;
				case 2:
					gameObject = (GameObject)obj2;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_0090;
				case 6:
					obj = null;
					goto IL_0181;
				case 4:
					if (num2 < ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemEnd)
					{
						num = 8;
						break;
					}
					return result;
				default:
					num = ((_loopScroll != null) ? 5 : 1);
					break;
				case 0:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					result = (byte)(1) != 0;
					goto IL_0090;
				case 7:
					obj = commonStoryItem.OwnerGameObject;
					goto IL_0181;
				case 5:
					{
						result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						num2 = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart;
						goto IL_0085;
					}
					IL_0090:
					num = 3;
					break;
					IL_0085:
					num = 4;
					break;
					IL_0181:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		private void PrepareVisibleItemsInitHide()
		{
			int num = 2;
			CommonStoryItem commonStoryItem2 = default;
			UIAnimationAdapter uIAnimationAdapter = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					UIAnimationAdapter uIAnimationAdapter2 = ((CommonStoryItemBase)(commonStoryItem2)).u_ComUIAnimationAdapter;
					if ((object)uIAnimationAdapter2 == null)
					{
						uIAnimationAdapter = uIAnimationAdapter2;
						num = 6;
					}
					else
					{
						uIAnimationAdapter = uIAnimationAdapter2;
						num = 0;
					}
					break;
				}
				case 1:
					if (num2 >= ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemEnd)
					{
						return;
					}
					num = 3;
					break;
				default:
					num2 = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart;
					goto IL_00a6;
				case 3:
				{
					CommonStoryItem commonStoryItem = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (commonStoryItem == null)
					{
						commonStoryItem2 = commonStoryItem;
						num = 4;
					}
					else
					{
						commonStoryItem2 = commonStoryItem;
						num = 5;
					}
					break;
				}
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00a6;
				case 4:
				case 6:
					num = 7;
					break;
				case 0:
					{
						((UIAnimationAdapter)(uIAnimationAdapter)).SampleInitHide();
						goto case 4;
					}
					IL_00a6:
					num = 1;
					break;
				}
			}
		}

		private void NotifyPanelEmpty(bool empty)
		{
			int num = 0;
			DormStoryPanel dormStoryPanel = default;
			while (true)
			{
				switch (num)
				{
				default:
					((VGame.YIUI.DormStory.StoryView)(this)).HasContent = ((((empty ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0;
					dormStoryPanel = ((BaseView)(this)).Owner as DormStoryPanel;
					if (dormStoryPanel != null)
					{
						break;
					}
					return;
				case 1:
					((DormStoryPanel)(dormStoryPanel)).SetContentEmpty(((empty ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void StoryItemRenderer(int index, PersonalStoryDisplayData data, CommonStoryItem item, bool select)
		{
			((CommonStoryItem)(item)).UpdateData((PersonalStoryDisplayData)(data), (index), (_storyDatas.Count));
		}

		private void OnStoryItemClick(int index, PersonalStoryDisplayData data, CommonStoryItem item, bool select)
		{
			if (!select || data == null)
			{
				return;
			}
			int num = 0;
			int num9 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
				{
					int num6 = 5;
					int num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num8 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((325996345));
					UIHelper.ShowMessagePopup((string)("完成前序剧情后可开启该剧情"), (Action<CommonPopupCallbackData>)(null), (MessageBoxStyle)(num6), (string)("提示"), (string)("确定"), (string)("取 消"), (((byte)num7)) != 0, (null), (CommonPopupState)(num8));
					TraceRt.ViewExit();
					return;
				}
				case 5:
					num = ((num9 == 0) ? 3 : 7);
					continue;
				case 4:
					num2 = ((_storyDatas[index - ExprUtility.Xor((-2097817526), (-2097817525))].Status == (EnumVtuberPersonalStoryType)2) ? 1 : 0);
					goto IL_021d;
				case 1:
					_pendingStoryData = data;
					num = ((index == 0) ? 8 : 4);
					continue;
				case 7:
				{
					_pendingStoryData = data;
					Action<CommonPopupCallbackData> action = OnGoToBasePopupCallback;
					int num3 = 7;
					int num4 = 1;
					int num5 = 0;
					TraceRt.ViewEnter((302580837));
					UIHelper.ShowMessagePopup((string)("剧情可解锁，是否立即前往？"), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num3), (string)("提示"), (string)("前往基地"), (string)("返回"), (((byte)num4)) != 0, (null), (CommonPopupState)(num5));
					TraceRt.ViewExit();
					return;
				}
				case 6:
					_pendingStoryData = data;
					((ETTask)(((VGame.YIUI.DormStory.StoryView)(this)).OpenReviewStoryPopup((PersonalStoryDisplayData)(data)))).Coroutine();
					return;
				case 8:
					num2 = 1;
					goto IL_021d;
				case 2:
					{
						_pendingStoryData = data;
						((ETTask)(((VGame.YIUI.DormStory.StoryView)(this)).ShowLockedStoryPopup((PersonalStoryDisplayData)(data)))).Coroutine();
						return;
					}
					IL_021d:
					num9 = num2;
					num = 5;
					continue;
				}
				((ETTask)(((CommonStoryItem)(item)).PlayPressedAnimation())).Coroutine();
				switch (data.Status)
				{
				case EnumVtuberPersonalStoryType.EVtuberPersonalStoryTypeUnwatch:
					num = 1;
					break;
				default:
					return;
				case EnumVtuberPersonalStoryType.EVtuberPersonalStoryTypeDone:
					num = 6;
					break;
				case EnumVtuberPersonalStoryType.EVtuberPersonalStoryTypeLocked:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<OnGoToBase>d__26))]
		private unsafe ETTask OnGoToBase()
		{
			<OnGoToBase>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnReviewStory>d__27))]
		private unsafe ETTask OnReviewStory(PersonalStoryDisplayData data)
		{
			<OnReviewStory>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowLockedStoryPopup>d__28))]
		private unsafe ETTask ShowLockedStoryPopup(PersonalStoryDisplayData data)
		{
			<ShowLockedStoryPopup>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static string BuildUnlockConditionTextFromServer(List<PersonalStoryTaskItemData> tasks, string fallback)
		{
			int num;
			if (tasks != null)
			{
				num = 11;
				goto IL_000c;
			}
			goto IL_01e5;
			IL_01e5:
			num = 6;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			bool complete = default;
			string text7 = default;
			string text4 = default;
			string text5 = default;
			object obj2 = default;
			object obj = default;
			object result = default;
			while (true)
			{
				string text;
				string text6;
				string text3;
				switch (num)
				{
				case 4:
				{
					string text2 = VGame.YIUI.DormStory.StoryView.GetTaskDescription((tasks[0].TaskId));
					if (string.IsNullOrEmpty(text2))
					{
						num = 2;
						continue;
					}
					text = text2;
					goto IL_0221;
				}
				case 1:
					text6 = VGame.YIUI.DormStory.StoryView.GetTaskDescription((tasks[num2].TaskId));
					goto IL_022f;
				case 7:
					if (num2 < tasks.Count)
					{
						if (!complete)
						{
							text6 = text7;
							goto IL_022f;
						}
						num = 1;
						continue;
					}
					return text4;
				case 10:
					text5 = (string)obj2;
					if (string.IsNullOrEmpty(text5))
					{
						text5 = text7;
					}
					num = 8;
					continue;
				case 0:
					text4 = (string)obj;
					if (tasks.Count == (1))
					{
						return text4;
					}
					num = 5;
					continue;
				case 5:
					text7 = Lang.GetText((300733), (((byte)(0))) != 0);
					complete = tasks[0].Complete;
					num2 = 1;
					goto IL_00f5;
				case 12:
					return (string)result;
				case 6:
					text3 = fallback;
					if (text3 == null)
					{
						result = text3;
						num = 3;
						continue;
					}
					goto IL_0205;
				case 8:
					text4 = ZString.Format((string)("{0}\n{1}"), (string)(text4), (string)(text5));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00f5;
				case 9:
					text = string.Empty;
					goto IL_0221;
				case 3:
					text3 = string.Empty;
					goto IL_0205;
				case 2:
					{
						text = fallback;
						if (text == null)
						{
							obj = text;
							num = 9;
							continue;
						}
						goto IL_0221;
					}
					IL_0205:
					result = text3;
					num = 12;
					continue;
					IL_00f5:
					num = 7;
					continue;
					IL_022f:
					obj2 = text6;
					num = 10;
					continue;
					IL_0221:
					obj = text;
					num = 0;
					continue;
				}
				if (tasks.Count != 0)
				{
					num = 4;
					continue;
				}
				break;
			}
			goto IL_01e5;
		}

		private static List<int> GetStoryUnlockTaskIds(int storyId)
		{
			int num = 2;
			List<int> list = default;
			cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (list.Count == 0)
					{
						num = 6;
						continue;
					}
					break;
				default:
					list = new List<int>();
					cCharacterPersonalStory = ((cfg.ip_character.TbCharacterPersonalStory)(((Tables)(CfgManager.tables)).TbCharacterPersonalStory)).GetOrDefault((storyId));
					if (cCharacterPersonalStory == null)
					{
						return list;
					}
					num = 4;
					continue;
				case 7:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0080;
				case 8:
					num2 = 0;
					goto IL_0080;
				case 0:
					list.Add(((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).TaskIDs[num2]);
					goto IL_00a4;
				case 3:
					if (((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).TaskIDs[num2] > 0)
					{
						num = 0;
						continue;
					}
					goto IL_00a4;
				case 6:
					if (((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).TaskID > 0)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					if (((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).TaskIDs != null)
					{
						num = 8;
						continue;
					}
					goto IL_00e1;
				case 9:
					if (num2 >= ((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).TaskIDs.Count)
					{
						goto IL_00e1;
					}
					num = 3;
					continue;
				case 1:
					{
						list.Add(((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).TaskID);
						break;
					}
					IL_0080:
					num = 9;
					continue;
					IL_00e1:
					num = 5;
					continue;
					IL_00a4:
					num = 7;
					continue;
				}
				break;
			}
			return list;
		}

		private static string BuildUnlockConditionText(List<int> taskIds, TaskComponent taskComp, string fallback)
		{
			int num;
			if (taskIds != null)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_013f;
			IL_013f:
			num = 10;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			bool flag = default;
			string text2 = default;
			object result = default;
			object obj2 = default;
			string text6 = default;
			string text = default;
			object obj = default;
			while (true)
			{
				string text5;
				string text7;
				string text4;
				switch (num)
				{
				case 11:
					text5 = VGame.YIUI.DormStory.StoryView.GetTaskDescription((taskIds[num2]));
					goto IL_0234;
				case 3:
					flag = VGame.YIUI.DormStory.StoryView.IsStoryTaskDone((TaskComponent)(taskComp), (taskIds[0]));
					text2 = Lang.GetText((300733), (((byte)(0))) != 0);
					num2 = 1;
					goto IL_0113;
				case 10:
					text7 = fallback;
					if (text7 == null)
					{
						result = text7;
						num = 7;
						continue;
					}
					goto IL_020a;
				case 2:
					text4 = fallback;
					if (text4 == null)
					{
						obj2 = text4;
						num = 8;
						continue;
					}
					goto IL_0226;
				case 1:
					if (num2 < taskIds.Count)
					{
						if (!flag)
						{
							text5 = text2;
							goto IL_0234;
						}
						num = 11;
						continue;
					}
					return text6;
				case 0:
					text6 = (string)obj2;
					if (taskIds.Count == (1))
					{
						return text6;
					}
					num = 3;
					continue;
				case 7:
					text7 = string.Empty;
					goto IL_020a;
				case 9:
					return (string)result;
				case 8:
					text4 = string.Empty;
					goto IL_0226;
				case 4:
					text6 = ZString.Format((string)("{0}\n{1}"), (string)(text6), (string)(text));
					num2 += 1;
					goto IL_0113;
				case 6:
				{
					string text3 = VGame.YIUI.DormStory.StoryView.GetTaskDescription((taskIds[0]));
					if (string.IsNullOrEmpty(text3))
					{
						num = 2;
						continue;
					}
					text4 = text3;
					goto IL_0226;
				}
				case 5:
					{
						text = (string)obj;
						if (string.IsNullOrEmpty(text))
						{
							text = text2;
						}
						num = 4;
						continue;
					}
					IL_0113:
					num = 1;
					continue;
					IL_0226:
					obj2 = text4;
					num = 0;
					continue;
					IL_0234:
					obj = text5;
					num = 5;
					continue;
					IL_020a:
					result = text7;
					num = 9;
					continue;
				}
				if (taskIds.Count != 0)
				{
					num = 6;
					continue;
				}
				break;
			}
			goto IL_013f;
		}

		private static string GetTaskDescription(int taskId)
		{
			cfg.TaskConf.CTaskData cTaskData = default;
						goto __obf_state_697_default;
			__obf_state_697_2:
				if (((cfg.TaskConf.CTaskData)(cTaskData)).TextDescriptionID <= 0)
				{
					goto IL_0071;
				}
				goto __obf_state_697_1;
			__obf_state_697_default:
				cTaskData = ((cfg.TaskConf.TbTaskData)(((Tables)(CfgManager.tables)).TbTaskData)).GetOrDefault((taskId));
				if (cTaskData != null)
				{
					goto __obf_state_697_2;
				}
				goto IL_0071;
			__obf_state_697_1:
				{
					return Lang.GetText((((cfg.TaskConf.CTaskData)(cTaskData)).TextDescriptionID), (((byte)(0))) != 0);
				}
			IL_0071:
				return string.Empty;


		}

		private static bool IsStoryTaskDone(TaskComponent taskComp, int taskId)
		{
			object obj = taskComp?.TaskStatusMap;
			int num = 0;
			EnumTaskStatusType enumTaskStatusType = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					enumTaskStatusType = (EnumTaskStatusType)value;
					num = ((enumTaskStatusType != (EnumTaskStatusType)(1)) ? 2 : 5);
					break;
				default:
					if (obj != null)
					{
						num = 3;
						break;
					}
					goto IL_008c;
				case 4:
					return (byte)(0) != 0;
				case 3:
					if (taskComp.TaskStatusMap.TryGetValue(taskId, out value))
					{
						num = 1;
						break;
					}
					goto IL_008c;
				case 2:
					return enumTaskStatusType == (EnumTaskStatusType)2;
				case 5:
					{
						return (byte)(1) != 0;
					}
					IL_008c:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<UnlockStoryCondition>d__34))]
		private unsafe ETTask UnlockStoryCondition(PersonalStoryDisplayData data)
		{
			<UnlockStoryCondition>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenReviewStoryPopup>d__35))]
		private unsafe ETTask OpenReviewStoryPopup(PersonalStoryDisplayData data)
		{
			<OpenReviewStoryPopup>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnReviewStoryPopupCallback>d__36))]
		private unsafe ETTask OnReviewStoryPopupCallback(MessageBoxStyle style, Func<ETTask> close)
		{
			<OnReviewStoryPopupCallback>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.style = style;
			obj.close = close;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnGoToBasePopupCallback(CommonPopupCallbackData cb)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (cb.style == (MessageBoxStyle)(1))
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((VGame.YIUI.DormStory.StoryView)(this)).OnGoToBase())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void OnUnlockStoryPopupCallback(CommonPopupCallbackData cb)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((VGame.YIUI.DormStory.StoryView)(this)).UnlockStoryCondition((PersonalStoryDisplayData)(_pendingStoryData)))).Coroutine();
					return;
				}
				if (cb.style == (MessageBoxStyle)(1))
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
