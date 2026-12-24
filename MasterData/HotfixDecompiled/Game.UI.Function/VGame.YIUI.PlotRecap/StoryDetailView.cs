namespace VGame.YIUI.PlotRecap
{
	public sealed class StoryDetailView : StoryDetailViewBase
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<OnGoToBase>b__46_0>d : IAsyncStateMachine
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
						int num2 = ((num == 0) ? 0 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00be;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<PlotRecapPanel>((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_00be;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00be:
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

			public static readonly <>c <>9 = new <>c();

			public static Func<ETTask> <>9__46_0;

			[AsyncStateMachine(typeof(<<OnGoToBase>b__46_0>d))]
			internal unsafe ETTask <OnGoToBase>b__46_0()
			{
				<<OnGoToBase>b__46_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass33_0
		{
			public List<Node> nodes;

			internal int <BuildDisplayList>b__0(int a, int b)
			{
				int num = 1;
				StoryRefNode storyRefNode = default;
				StoryRefNode storyRefNode2 = default;
				while (true)
				{
					switch (num)
					{
					default:
					{
						storyRefNode = (StoryRefNode)nodes[a];
						storyRefNode2 = (StoryRefNode)nodes[b];
						int num2 = storyRefNode.StoryLevel.CompareTo(storyRefNode2.StoryLevel);
						if (num2 == 0)
						{
							break;
						}
						return num2;
					}
					case 0:
						return storyRefNode.storyId.CompareTo(storyRefNode2.storyId);
					}
					num = 0;
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass39_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<OpenPlotInfoPopup>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public MessageBoxStyle style;

				public <>c__DisplayClass39_0 <>4__this;

				public Func<ETTask> close;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass39_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 6 : 1);
						ETTask eTTask = default;
						EventDispatcherComponent eventDispatcherComponent2 = default;
						Scene scene = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 5:
								break;
							case 0:
								break;
							case 7:
								((EventDispatcherComponent)(eventDispatcherComponent2)).FireEvent((new Evt_PlotRecapPlayReviewStory
								{
									StoryId = obj.data.StoryId,
									BranchId = -1,
									BeforePlayCallback = obj.<>4__this.RecordReplayStartIndexFromViewport,
									ClosePopupCallback = close
								}));
								break;
							case 3:
							{
								EventDispatcherComponent eventDispatcherComponent = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
								if (eventDispatcherComponent == null)
								{
									eventDispatcherComponent2 = eventDispatcherComponent;
									num2 = 0;
								}
								else
								{
									eventDispatcherComponent2 = eventDispatcherComponent;
									num2 = 7;
								}
								continue;
							}
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0074;
							case 2:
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
									num2 = 3;
								}
								continue;
							}
							default:
								num2 = ((style == (MessageBoxStyle)(1)) ? 2 : 9);
								continue;
							case 9:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 8;
									continue;
								}
								goto IL_0074;
							case 4:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0074:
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

			public PersonalStoryDisplayData data;

			public StoryDetailView <>4__this;

			[AsyncStateMachine(typeof(<<OpenPlotInfoPopup>b__0>d))]
			internal unsafe ETTask <OpenPlotInfoPopup>b__0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<OpenPlotInfoPopup>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <FadeContentAsync>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryDetailView <>4__this;

			public float from;

			public int durationMs;

			public float to;

			private CanvasGroup <cg>5__2;

			private int <elapsed>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryDetailView storyDetailView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 10 : 5);
					ETTask eTTask = default;
					float num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							((ETTask)(eTTask)).GetResult();
							<elapsed>5__3 = ExprUtility.Add((<elapsed>5__3), (16));
							num3 = ExprUtility.Divide((<elapsed>5__3), (durationMs));
							if (num3 > 1908845755)
							{
								num3 = 1908845755;
							}
							num2 = 6;
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0252;
						case 14:
							<elapsed>5__3 = 0;
							goto IL_0368;
						case 2:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_02b7;
						case 1:
							num2 = ((<elapsed>5__3 < durationMs) ? 13 : 11);
							continue;
						case 6:
							((CanvasGroup)(<cg>5__2)).alpha = (ExprUtility.Add((from), (ExprUtility.Multiply((to - from), (num3)))));
							goto IL_0368;
						case 13:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0252;
						case 3:
							<cg>5__2 = ((StoryDetailView)(storyDetailView)).GetContentCanvasGroup();
							num2 = ((!(UnityEngine.Object)(<cg>5__2) == (UnityEngine.Object)(null)) ? 12 : 2);
							continue;
						case 4:
							((CanvasGroup)(<cg>5__2)).alpha = (to);
							break;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02b7;
						case 12:
							((CanvasGroup)(<cg>5__2)).alpha = (from);
							num2 = ((durationMs > ExprUtility.Multiply((-1691519837), (0))) ? 14 : 4);
							continue;
						default:
							num2 = ((num != (1)) ? 3 : 8);
							continue;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							((ETTask)(eTTask)).GetResult();
							break;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 11:
							{
								((CanvasGroup)(<cg>5__2)).alpha = (to);
								break;
							}
							IL_0252:
							num2 = 7;
							continue;
							IL_02b7:
							num2 = 15;
							continue;
							IL_0368:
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
					<cg>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<cg>5__2 = null;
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
		private struct <LoadStoryTree>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph> <>t__builder;

			public int id;

			private string <path>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VGame.Model.StoryTreeGraph storyTreeGraph;
				try
				{
					switch (0)
					{
					default:
						try
						{
							int num2 = ((num != 0) ? 5 : 2);
							ETTask eTTask = default;
							VGame.Model.StoryTreeGraph storyTreeGraph2 = default;
							while (true)
							{
								VGame.Model.StoryTreeGraph storyTreeGraph3;
								switch (num2)
								{
								case 2:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0193;
								case 1:
									storyTreeGraph3 = storyTreeGraph2;
									Log.LogError((string)("[StoryDetailView] 剧情树载入失败: id={0}, path={1}"), (id), (string)(<path>5__2));
									goto IL_01b9;
								case 3:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									<path>5__2 = PathUtil.GetStoryTreePath((id));
									DialogueUtil.AddAsyncLoadTask((string)(<path>5__2));
									eTTask = ((ETTask)(DialogueUtil.StartLoadTaskAsync())).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 3;
										continue;
									}
									goto IL_0193;
								case 0:
								{
									((ETTask)(eTTask)).GetResult();
									string text = <path>5__2;
									TraceRt.ViewEnter((228672846));
									storyTreeGraph3 = GraphFactory.CreateGraph<VGame.Model.StoryTreeGraph>((string)(text));
									TraceRt.ViewExit();
									if (storyTreeGraph3 == null)
									{
										storyTreeGraph2 = storyTreeGraph3;
										num2 = 1;
										continue;
									}
									goto IL_01b9;
								}
								case 4:
									{
										storyTreeGraph = storyTreeGraph2;
										break;
									}
									IL_0193:
									num2 = 0;
									continue;
									IL_01b9:
									storyTreeGraph2 = storyTreeGraph3;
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
								Log.Error((Exception)(ex));
								storyTreeGraph = null;
								break;
							}
						}
						break;
					}
				}
				catch (Exception ex2)
				{
					switch (0)
					{
					}
					Exception ex3 = ex2;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex3));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((VGame.Model.StoryTreeGraph)(storyTreeGraph));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryDetailView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryDetailView storyDetailView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((StoryDetailView)(storyDetailView)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00f0;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f0;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f0:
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
		private struct <OnGoToBase>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryDetailView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryDetailView storyDetailView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					PersonalStoryDisplayData pendingStoryData = default;
					ETTask eTTask = default;
					object obj2 = default;
					Func<ETTask> func2 = default;
					LobbyDisplayRequest lobbyDisplayRequest = default;
					cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory = default;
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = default;
					int num4 = default;
					while (true)
					{
						int num3;
						object obj;
						Func<ETTask> func;
						switch (num2)
						{
						case 12:
							Log.LogError((string)(ZString.Format((string)("[StoryDetailView] 剧情 {0} 取不到所属角色，无法指定大厅替代物"), (pendingStoryData.StoryId))));
							goto IL_0100;
						case 13:
							if (pendingStoryData.IP != cfg.ip_character.IPCharacterEnum.None)
							{
								num3 = (int)pendingStoryData.IP;
								goto IL_026f;
							}
							num2 = 9;
							continue;
						case 5:
							num3 = 0;
							goto IL_026f;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d1;
						case 7:
							eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)(obj2), (Func<ETTask>)(func2), (LobbyDisplayRequest)(lobbyDisplayRequest)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_00d1;
						case 9:
						{
							cfg.ip_character.CCharacterPersonalStory cCharacterPersonalStory2 = DormitoryComponentSystem.FindPersonalStoryByStoryID((pendingStoryData.StoryId));
							if (cCharacterPersonalStory2 == null)
							{
								cCharacterPersonalStory = cCharacterPersonalStory2;
								num2 = 5;
							}
							else
							{
								cCharacterPersonalStory = cCharacterPersonalStory2;
								num2 = 1;
							}
							continue;
						}
						case 10:
							obj = obj2;
							func = (<>c.<>9__46_0 = [AsyncStateMachine(typeof(<>c.<<OnGoToBase>b__46_0>d))] () =>
							{
								<>c.<<OnGoToBase>b__46_0>d obj3 = default;
								obj3.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj3.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Start(ref obj3);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Task;
							});
							goto IL_028d;
						case 6:
							obj = "CommonLoadingPanel";
							func = <>c.<>9__46_0;
							if (func == null)
							{
								func2 = func;
								obj2 = obj;
								num2 = 10;
								continue;
							}
							goto IL_028d;
						case 0:
							iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)num4;
							num2 = ((iPCharacterEnum == cfg.ip_character.IPCharacterEnum.None) ? 12 : 2);
							continue;
						default:
							pendingStoryData = storyDetailView._pendingStoryData;
							lobbyDisplayRequest = null;
							if (pendingStoryData != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_0100;
						case 11:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num3 = (int)((cfg.ip_character.CCharacterPersonalStory)(cCharacterPersonalStory)).IPID;
							goto IL_026f;
						case 2:
							lobbyDisplayRequest = LobbyDisplayRequest.ForStoryAvatar((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum), (pendingStoryData.StoryId));
							goto IL_0100;
						case 8:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
							num2 = 8;
							continue;
							IL_028d:
							func2 = func;
							obj2 = obj;
							num2 = 7;
							continue;
							IL_0100:
							num2 = 6;
							continue;
							IL_026f:
							num4 = num3;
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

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
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0049;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0049;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0049:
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
		private struct <OpenPlotInfoPopup>d__39 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PersonalStoryDisplayData data;

			public StoryDetailView <>4__this;

			private <>c__DisplayClass39_0 <>8__1;

			private string <title>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 16);
					PersonalStoryDisplayData personalStoryDisplayData3 = default;
					ref <OpenPlotInfoPopup>d__39 reference4 = default;
					object value = default;
					ref <OpenPlotInfoPopup>d__39 reference6 = default;
					ref <OpenPlotInfoPopup>d__39 reference2 = default;
					PersonalStoryDisplayData personalStoryDisplayData2 = default;
					string description = default;
					object obj7 = default;
					CBasic cBasic = default;
					object obj6 = default;
					ETTask eTTask = default;
					ETTask<List<int>> eTTask2 = default;
					Scene clientScene = default;
					object obj4 = default;
					ref <OpenPlotInfoPopup>d__39 reference = default;
					object obj = default;
					while (true)
					{
						object obj5;
						object obj2;
						ref <OpenPlotInfoPopup>d__39 reference3;
						object obj3;
						string text;
						ref <OpenPlotInfoPopup>d__39 reference5;
						string text2;
						switch (num2)
						{
						case 9:
							obj5 = personalStoryDisplayData3.Icon;
							goto IL_0571;
						case 10:
							obj2 = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).GetOrDefault((<>8__1.data.StoryId));
							goto IL_0539;
						case 13:
							if (<>8__1.data == null)
							{
								obj2 = null;
								goto IL_0539;
							}
							num2 = 10;
							continue;
						case 22:
						{
							ref <OpenPlotInfoPopup>d__39 reference7 = ref reference4;
							if (!string.IsNullOrEmpty((string)value))
							{
								reference6 = ref reference7;
								num2 = 2;
							}
							else
							{
								reference6 = ref reference7;
								num2 = 21;
							}
							continue;
						}
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 17);
							continue;
						case 1:
							reference3 = ref reference2;
							obj3 = personalStoryDisplayData2.StoryTitle;
							goto IL_04fd;
						case 8:
						{
							description = (string)obj7;
							PersonalStoryDisplayData personalStoryDisplayData4 = <>8__1.data;
							if (personalStoryDisplayData4 == null)
							{
								personalStoryDisplayData3 = personalStoryDisplayData4;
								num2 = 12;
							}
							else
							{
								personalStoryDisplayData3 = personalStoryDisplayData4;
								num2 = 9;
							}
							continue;
						}
						case 7:
							cBasic = (CBasic)obj6;
							if (((CBasic)(cBasic)).StoryTitle > 0)
							{
								num2 = 19;
								continue;
							}
							text = string.Empty;
							goto IL_0547;
						case 2:
							reference5 = ref reference6;
							text2 = <>8__1.data.StoryTitle;
							goto IL_0529;
						case 21:
							reference5 = ref reference6;
							text2 = "剧情回顾";
							goto IL_0529;
						case 19:
							text = Lang.GetText((((CBasic)(cBasic)).StoryDes), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_0547;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04d1;
						case 12:
							obj5 = null;
							goto IL_0571;
						case 0:
							((ETTask<List<int>>)(eTTask2)).GetResult();
							goto IL_00ed;
						case 14:
							if (<>8__1.data != null)
							{
								num2 = 6;
								continue;
							}
							goto IL_00ed;
						case 18:
							reference3 = ref reference2;
							obj3 = null;
							goto IL_04fd;
						case 6:
							eTTask2 = ((ETTask<List<int>>)(((PlotRecapComponent)(((Entity)(clientScene)).PlotRecapComp())).RequestStoryReadNodesAsync((<>8__1.data.StoryId), (<>8__1.data.StoryId)))).GetAwaiter();
							if (!((ETTask<List<int>>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0264;
						case 23:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 20:
						{
							string icon = (string)obj4;
							PlotRecapPopupData plotRecapPopupData = new PlotRecapPopupData
							{
								Title = <title>5__2,
								Style = (MessageBoxStyle)7,
								PopupState = (CommonPopupState)(1),
								Mode = (PlotRecapPopupData.EContentMode)(0),
								Icon = icon,
								Description = description,
								OkLabel = Lang.GetText((300739), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0),
								Callback = [AsyncStateMachine(typeof(<>c__DisplayClass39_0.<<OpenPlotInfoPopup>b__0>d))] (MessageBoxStyle style, Func<ETTask> close) =>
								{
									<>c__DisplayClass39_0.<<OpenPlotInfoPopup>b__0>d obj8 = default;
									obj8.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj8.<>4__this = <>8__1;
									obj8.style = style;
									obj8.close = close;
									obj8.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj8.<>t__builder)))->Start(ref obj8);
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj8.<>t__builder)))->Task;
								}
							};
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPopupPanel, PlotRecapPopupData>((PlotRecapPopupData)(plotRecapPopupData), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 23;
								continue;
							}
							goto IL_04d1;
						}
						case 17:
						{
							<>8__1 = new <>c__DisplayClass39_0();
							<>8__1.data = data;
							<>8__1.<>4__this = <>4__this;
							PersonalStoryDisplayData personalStoryDisplayData = <>8__1.data;
							if (personalStoryDisplayData == null)
							{
								personalStoryDisplayData2 = personalStoryDisplayData;
								reference2 = ref this;
								num2 = 18;
							}
							else
							{
								personalStoryDisplayData2 = personalStoryDisplayData;
								reference2 = ref this;
								num2 = 1;
							}
							continue;
						}
						case 5:
							reference.<title>5__2 = (string)obj;
							clientScene = YIUIComponent.ClientScene;
							if (clientScene != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_00ed;
						case 16:
							eTTask2 = (ETTask<List<int>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0264;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 15:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_04fd:
							value = obj3;
							reference4 = ref reference3;
							num2 = 22;
							continue;
							IL_0264:
							num2 = 0;
							continue;
							IL_0571:
							obj4 = obj5;
							num2 = 20;
							continue;
							IL_00ed:
							num2 = 13;
							continue;
							IL_04d1:
							num2 = 15;
							continue;
							IL_0529:
							obj = text2;
							reference = ref reference5;
							num2 = 5;
							continue;
							IL_0547:
							obj7 = text;
							num2 = 8;
							continue;
							IL_0539:
							obj6 = obj2;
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
					<>8__1 = null;
					<title>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = null;
				<title>5__2 = null;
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
		private struct <OpenUnlockPopup>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public string content;

			public string title;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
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
							string content = this.content;
							PopupData popupData = new PopupData
							{
								Title = title,
								Style = (MessageBoxStyle)(1),
								PopupState = (CommonPopupState)(1),
								UIType = typeof(UnlockPopupItem),
								ContentPrefabPath = "VGameUI/PlotRecap/Prefabs/DependentRes/UnlockPopupItem.prefab",
								DependentItems = new List<string> { "VGameUI/PlotRecap/Prefabs/DependentRes/UnlockPopupItem.prefab" },
								SetupUIAction = (object ui) =>
								{
									int num3 = 1;
									UnlockPopupItem unlockPopupItem = default;
									while (true)
									{
										switch (num3)
										{
										default:
											unlockPopupItem = ui as UnlockPopupItem;
											if (unlockPopupItem == null)
											{
												return;
											}
											break;
										case 0:
											((UnlockPopupItem)(unlockPopupItem)).SetLockedText((string)(content));
											return;
										}
										num3 = 0;
									}
								}
							};
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0186;
						}
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0186;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0186:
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
		private struct <PlayDisappearAsync>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryDetailView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryDetailView storyDetailView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 11);
					ETTask eTTask = default;
					CommonStoryItem commonStoryItem = default;
					int num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						case 0:
							((UIBase)(commonStoryItem)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(1), (0));
							((ETTask)(((UIBase)(commonStoryItem)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (0)))).Coroutine();
							goto IL_0102;
						case 2:
							num3 += 1;
							goto IL_0176;
						case 9:
							eTTask = ((ETTask)(((StoryDetailView)(storyDetailView)).FadeContentAsync((1908845755), (1913848805), (150)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_02fc;
						case 14:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							commonStoryItem = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(storyDetailView._loopScroll)).GetItemByIndex((num3), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							if (commonStoryItem != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0102;
						case 12:
							eTTask = ((ETTask)(((StoryDetailView)(storyDetailView)).FadeContentAsync((1908845755), (1913848805), (150)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_00a1;
						case 6:
							num2 = ((storyDetailView._loopScroll == null) ? 9 : 1);
							continue;
						default:
							num2 = ((num != (1)) ? 6 : 8);
							continue;
						case 13:
							((ETTask)(eTTask)).GetResult();
							break;
						case 1:
							num3 = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(storyDetailView._loopScroll)).ItemStart;
							goto IL_0176;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num2 = ((num3 >= ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(storyDetailView._loopScroll)).ItemEnd) ? 12 : 4);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02fc;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a1:
							num2 = 3;
							continue;
							IL_02fc:
							num2 = 13;
							continue;
							IL_0176:
							num2 = 5;
							continue;
							IL_0102:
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
		private struct <RestoreContentAlphaNextFrameAsync>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public StoryDetailView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				StoryDetailView storyDetailView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e5;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((StoryDetailView)(storyDetailView)).RestoreContentAlpha();
								break;
							}
							IL_00e5:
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

		private const int StoryReviewTextID = 300739;

		private readonly List<PersonalStoryDisplayData> _allNodeData = new List<PersonalStoryDisplayData>();

		private PersonalStoryDisplayData _pendingStoryData;

		private bool _deferRestoreOnNextReplay;

		private bool _itemRootsHiddenForCache;

		private bool _contentRootHiddenForCache;

		private const int InvalidReplayStartIndex = -1;

		private int _replayStartIndex = -1;

		private YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem> _loopScroll;

		private const int ContentHideMs = 150;

		public bool HasCachedContent => _allNodeData.Count > 0;

		protected override void Initialize()
		{
			_loopScroll = new YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>(((StoryDetailViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, StoryItemRenderer);
			((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).SetOnClickInfo((string)("u_EventClick"), (YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>.OnClickItemEvent)(new YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>.OnClickItemEvent(OnStoryItemClick)));
			((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).SetDataRefresh((IList<PersonalStoryDisplayData>)(_allNodeData));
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

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__15))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayDisappearAsync>d__16))]
		public unsafe ETTask PlayDisappearAsync()
		{
			<PlayDisappearAsync>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CanvasGroup GetContentCanvasGroup()
		{
			int num = 0;
			CanvasGroup canvasGroup;
			RectTransform rectTransform = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					canvasGroup = ((UnityEngine.Component)(rectTransform)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					break;
				default:
					if ((UnityEngine.Object)(((StoryDetailViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					obj = null;
					goto IL_00c7;
				case 3:
					rectTransform = (RectTransform)obj2;
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return null;
					}
					num = 2;
					continue;
				case 1:
					canvasGroup = ((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).AddComponent<CanvasGroup>();
					break;
				case 4:
					{
						obj = ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((StoryDetailViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect)).content;
						goto IL_00c7;
					}
					IL_00c7:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			return canvasGroup;
		}

		private void RestoreContentAlpha()
		{
			int num = 1;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				switch (num)
				{
				default:
					canvasGroup = ((StoryDetailView)(this)).GetContentCanvasGroup();
					if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<FadeContentAsync>d__20))]
		private unsafe ETTask FadeContentAsync(float from, float to, int durationMs)
		{
			<FadeContentAsync>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.from = from;
			obj.to = to;
			obj.durationMs = durationMs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RenderList(VGame.Model.StoryTreeGraph graph, HashSet<int> unlockedIds)
		{
			_deferRestoreOnNextReplay = (byte)(1) != 0;
			((StoryDetailView)(this)).HideContentRootForCache();
			((StoryDetailView)(this)).BindList((VGame.Model.StoryTreeGraph)(graph), (HashSet<int>)(unlockedIds));
			((StoryDetailView)(this)).ReplayAppearAnims();
		}

		public void BindList(VGame.Model.StoryTreeGraph graph, HashSet<int> unlockedIds)
		{
			((StoryDetailView)(this)).BuildDisplayList((VGame.Model.StoryTreeGraph)(graph), (HashSet<int>)(unlockedIds), (List<PersonalStoryDisplayData>)(_allNodeData));
			((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).SetDataRefresh((IList<PersonalStoryDisplayData>)(_allNodeData));
		}

		public void ClearCachedContent()
		{
			int num = 0;
			YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(yIUILoopScroll)).SetDataRefresh((IList<PersonalStoryDisplayData>)(_allNodeData));
					return;
				}
				_allNodeData.Clear();
				YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem> loopScroll = _loopScroll;
				if (loopScroll == null)
				{
					yIUILoopScroll = loopScroll;
					num = 1;
				}
				else
				{
					yIUILoopScroll = loopScroll;
					num = 2;
				}
			}
		}

		public void ReplayAppearAnims()
		{
			int num = 9;
			YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem> yIUILoopScroll = default;
			while (true)
			{
				switch (num)
				{
				default:
					((ETTask)(((BaseView)(this)).PlayOpenAnim())).Coroutine();
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((StoryDetailView)(this)).EnsureContentRootVisible();
					if (_itemRootsHiddenForCache)
					{
						num = 7;
						break;
					}
					goto IL_0132;
				case 4:
					((ETTask)(((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(yIUILoopScroll)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)(0))) != 0))).Coroutine();
					goto case 6;
				case 7:
					((StoryDetailView)(this)).SetVisibleItemRootsActive((((byte)(1))) != 0);
					_itemRootsHiddenForCache = (byte)(0) != 0;
					goto IL_0132;
				case 8:
					((StoryDetailView)(this)).PrepareVisibleItemsInitHide();
					goto IL_0104;
				case 6:
					num = 1;
					break;
				case 3:
					_deferRestoreOnNextReplay = (byte)(0) != 0;
					((ETTask)(((StoryDetailView)(this)).RestoreContentAlphaNextFrameAsync())).Coroutine();
					return;
				case 1:
					num = (_deferRestoreOnNextReplay ? 3 : 2);
					break;
				case 0:
					if (_deferRestoreOnNextReplay)
					{
						num = 8;
						break;
					}
					goto IL_0104;
				case 5:
				{
					YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem> loopScroll = _loopScroll;
					if (loopScroll == null)
					{
						yIUILoopScroll = loopScroll;
						num = 6;
					}
					else
					{
						yIUILoopScroll = loopScroll;
						num = 4;
					}
					break;
				}
				case 2:
					{
						((StoryDetailView)(this)).RestoreContentAlpha();
						return;
					}
					IL_0132:
					num = 0;
					break;
					IL_0104:
					num = 5;
					break;
				}
			}
		}

		public void RestoreCachedVisibleNoReplay()
		{
						goto __obf_state_394_default;
			__obf_state_394_default:
				((ETTask)(((BaseView)(this)).PlayOpenAnim())).Coroutine();
				((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
				((StoryDetailView)(this)).EnsureContentRootVisible();
				if (_itemRootsHiddenForCache)
				{
					goto __obf_state_394_0;
				}
				goto IL_0022;
			__obf_state_394_0:
				((StoryDetailView)(this)).SetVisibleItemRootsActive((((byte)(1))) != 0);
				_itemRootsHiddenForCache = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				goto IL_0022;
			__obf_state_394_1:
				{
					((StoryDetailView)(this)).RestoreContentAlpha();
					return;
				}
			IL_0022:
				goto __obf_state_394_1;


		}

		public void ReplayAppearAnimsFromRecordedIndex()
		{
			int num = 1;
			int num3 = default;
			CommonStoryItem commonStoryItem = default;
			GameObject gameObject = default;
			int num2 = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((StoryDetailView)(this)).RestoreContentAlpha();
					_replayStartIndex = -1;
					return;
				case 6:
					num3 = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart;
					goto IL_01c5;
				case 13:
					((UIBase)(commonStoryItem)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0));
					((ETTask)(((UIBase)(commonStoryItem)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
					goto case 17;
				case 8:
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					goto case 17;
				case 16:
					num = ((num2 >= ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemEnd) ? 10 : 18);
					break;
				case 0:
					num3 = Mathf.Clamp((num3), (((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart), (((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemEnd - ExprUtility.Xor((-2097817526), (-2097817525))));
					num2 = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart;
					goto IL_02d6;
				case 3:
					num2 += 1;
					goto IL_02d6;
				case 15:
					((UIAnimationAdapter)(uIAnimationAdapter2)).SampleInitHide();
					goto case 4;
				case 5:
				{
					UIAnimationAdapter uIAnimationAdapter = ((CommonStoryItemBase)(commonStoryItem)).u_ComUIAnimationAdapter;
					if ((object)uIAnimationAdapter == null)
					{
						uIAnimationAdapter2 = uIAnimationAdapter;
						num = 4;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter;
						num = 15;
					}
					break;
				}
				case 17:
					num = 3;
					break;
				case 14:
				{
					GameObject ownerGameObject = commonStoryItem.OwnerGameObject;
					if ((object)ownerGameObject == null)
					{
						gameObject = ownerGameObject;
						num = 17;
					}
					else
					{
						gameObject = ownerGameObject;
						num = 8;
					}
					break;
				}
				case 9:
					num3 = _replayStartIndex;
					if (num3 == -1)
					{
						num = 6;
						break;
					}
					goto IL_01c5;
				case 2:
					if (((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart >= ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemEnd)
					{
						goto IL_00e8;
					}
					num = 9;
					break;
				case 18:
					commonStoryItem = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (commonStoryItem != null)
					{
						num = 19;
						break;
					}
					goto case 17;
				case 4:
					num = 13;
					break;
				case 19:
					num = ((num2 >= num3) ? 5 : 14);
					break;
				case 12:
					((StoryDetailView)(this)).SetVisibleItemRootsActive((((byte)(1))) != 0);
					_itemRootsHiddenForCache = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_029e;
				default:
					((ETTask)(((BaseView)(this)).PlayOpenAnim())).Coroutine();
					((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((StoryDetailView)(this)).EnsureContentRootVisible();
					if (_itemRootsHiddenForCache)
					{
						num = 12;
						break;
					}
					goto IL_029e;
				case 11:
					if (_loopScroll != null)
					{
						num = 2;
						break;
					}
					goto IL_00e8;
				case 10:
					{
						_deferRestoreOnNextReplay = (byte)(0) != 0;
						_replayStartIndex = -1;
						((StoryDetailView)(this)).RestoreContentAlpha();
						return;
					}
					IL_029e:
					num = 11;
					break;
					IL_02d6:
					num = 16;
					break;
					IL_00e8:
					num = 7;
					break;
					IL_01c5:
					num = 0;
					break;
				}
			}
		}

		public void HideContentRootForCache()
		{
			CanvasGroup canvasGroup = default;
			RectTransform rectTransform = default;
						goto __obf_state_395_default;
			__obf_state_395_1:
				canvasGroup = ((StoryDetailView)(this)).GetContentCanvasGroup();
				if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_395_4;
				}
				goto IL_0060;
			__obf_state_395_4:
				((CanvasGroup)(canvasGroup)).alpha = (1913848805);
				goto IL_0060;
			__obf_state_395_default:
				rectTransform = ((StoryDetailView)(this)).GetLoopContentRect();
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_395_2;
				}
				goto IL_003e;
			__obf_state_395_2:
				((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
				_contentRootHiddenForCache = (byte)(1) != 0;
				goto IL_003e;
			__obf_state_395_0:
				{
					_itemRootsHiddenForCache = ((StoryDetailView)(this)).SetVisibleItemRootsActive((((byte)(0))) != 0);
					return;
				}
			IL_0060:
				goto __obf_state_395_0;
			IL_003e:
				goto __obf_state_395_1;


		}

		public void PrepareHiddenForAppear()
		{
			((StoryDetailView)(this)).EnsureContentRootVisible();
			((StoryDetailView)(this)).RestoreContentAlpha();
		}

		private RectTransform GetLoopContentRect()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(((StoryDetailViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect) != (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 0:
					return ((UnityEngine.UI.YIUILoopScrollRect.LoopScrollRectBase)(((StoryDetailViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect)).content;
				}
				num = 0;
			}
		}

		private void EnsureContentRootVisible()
		{
			RectTransform rectTransform = default;
						goto __obf_state_396_default;
			__obf_state_396_0:
				((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				goto IL_001e;
			__obf_state_396_default:
				if (_contentRootHiddenForCache)
				{
					goto __obf_state_396_3;
				}
				return;
			__obf_state_396_3:
				rectTransform = ((StoryDetailView)(this)).GetLoopContentRect();
				if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_396_0;
				}
				goto IL_001e;
			__obf_state_396_1:
				{
					_contentRootHiddenForCache = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_001e:
				goto __obf_state_396_1;


		}

		private void BuildDisplayList(VGame.Model.StoryTreeGraph graph, HashSet<int> unlockedIds, List<PersonalStoryDisplayData> result)
		{
			int num = 1;
			StoryTreeGraph storyTreeGraph = default;
			<>c__DisplayClass33_0 obj3 = default;
			Dictionary<int, List<int>> dictionary = default;
			object obj2 = default;
			List<int> value = default;
			int current2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					storyTreeGraph = PlotTreeLayoutBuilder.BuildGraph((VGame.Model.StoryTreeGraph)(graph));
					obj3.nodes = storyTreeGraph.nodes;
					dictionary = new Dictionary<int, List<int>>();
					if (storyTreeGraph.storyChildren != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					obj3 = new <>c__DisplayClass33_0();
					result.Clear();
					if (graph != null)
					{
						num = 2;
						continue;
					}
					obj = null;
					goto IL_009e;
				case 3:
					if (obj2 == null)
					{
						return;
					}
					num = 4;
					continue;
				case 2:
					obj = ((Graph)(graph)).allNodes;
					goto IL_009e;
				case 0:
					{
						Dictionary<int, List<int>>.Enumerator enumerator = storyTreeGraph.storyChildren.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								default:
								{
									if (!enumerator.MoveNext())
									{
										break;
									}
									switch (0)
									{
									}
									KeyValuePair<int, List<int>> current = enumerator.Current;
									int key = current.Key;
									List<int>.Enumerator enumerator2 = current.Value.GetEnumerator();
									try
									{
										while (true)
										{
											IL_013a:
											num = 3;
											while (true)
											{
												switch (num)
												{
												case 1:
													value = (dictionary[current2] = new List<int>());
													goto IL_011f;
												default:
													current2 = enumerator2.Current;
													if (!dictionary.TryGetValue(current2, out value))
													{
														num = 1;
														continue;
													}
													goto IL_011f;
												case 3:
													if (!enumerator2.MoveNext())
													{
														goto end_IL_0106;
													}
													num = 2;
													continue;
												case 0:
													break;
													IL_011f:
													num = 0;
													continue;
												}
												value.Add(key);
												goto IL_013a;
												continue;
												end_IL_0106:
												break;
											}
											break;
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
											break;
										}
									}
									continue;
								}
								}
								break;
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
						break;
					}
					IL_009e:
					obj2 = obj;
					num = 3;
					continue;
				}
				break;
			}
			num = 3;
			int num3 = default;
			List<int> list2 = default;
			StoryRefNode storyRefNode2 = default;
			List<PersonalStoryDisplayData> list16 = default;
			PersonalStoryDisplayData personalStoryDisplayData25 = default;
			PersonalStoryDisplayData personalStoryDisplayData26 = default;
			object lockedTitle = default;
			CBasic cBasic = default;
			PersonalStoryDisplayData personalStoryDisplayData21 = default;
			PersonalStoryDisplayData personalStoryDisplayData19 = default;
			List<PersonalStoryDisplayData> list13 = default;
			List<PersonalStoryDisplayData> list10 = default;
			PersonalStoryDisplayData personalStoryDisplayData14 = default;
			PersonalStoryDisplayData personalStoryDisplayData15 = default;
			int status = default;
			PersonalStoryDisplayData personalStoryDisplayData4 = default;
			PersonalStoryDisplayData personalStoryDisplayData2 = default;
			List<PersonalStoryDisplayData> list4 = default;
			StoryRefNode storyRefNode = default;
			List<PersonalStoryDisplayData> list14 = default;
			PersonalStoryDisplayData personalStoryDisplayData23 = default;
			PersonalStoryDisplayData personalStoryDisplayData22 = default;
			object lockedText = default;
			bool flag = default;
			PersonalStoryDisplayData personalStoryDisplayData11 = default;
			PersonalStoryDisplayData personalStoryDisplayData12 = default;
			List<PersonalStoryDisplayData> list8 = default;
			int current3 = default;
			List<PersonalStoryDisplayData> list7 = default;
			PersonalStoryDisplayData personalStoryDisplayData9 = default;
			PersonalStoryDisplayData personalStoryDisplayData8 = default;
			List<PersonalStoryDisplayData> list6 = default;
			PersonalStoryDisplayData personalStoryDisplayData6 = default;
			PersonalStoryDisplayData personalStoryDisplayData7 = default;
			object storyTitle = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((num3 < obj3.nodes.Count) ? 5 : 1);
					break;
				default:
					list2 = new List<int>();
					num3 = 0;
					goto IL_02e6;
				case 0:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e6;
				case 6:
					if (storyRefNode2.storyId > 0)
					{
						num = 2;
						break;
					}
					goto IL_0270;
				case 5:
					storyRefNode2 = obj3.nodes[num3] as StoryRefNode;
					if (storyRefNode2 != null)
					{
						num = 6;
						break;
					}
					goto IL_0270;
				case 2:
					list2.Add(num3);
					goto IL_0270;
				case 1:
					{
						list2.Sort(obj3.<BuildDisplayList>b__0);
						List<int>.Enumerator enumerator2 = list2.GetEnumerator();
						try
						{
							while (true)
							{
								num = 12;
								while (true)
								{
									List<PersonalStoryDisplayData> list18;
									PersonalStoryDisplayData personalStoryDisplayData28;
									PersonalStoryDisplayData personalStoryDisplayData29;
									string text3;
									List<PersonalStoryDisplayData> list12;
									PersonalStoryDisplayData personalStoryDisplayData18;
									PersonalStoryDisplayData personalStoryDisplayData20;
									string text2;
									List<PersonalStoryDisplayData> list3;
									PersonalStoryDisplayData personalStoryDisplayData;
									PersonalStoryDisplayData personalStoryDisplayData3;
									string text;
									List<PersonalStoryDisplayData> list11;
									PersonalStoryDisplayData personalStoryDisplayData16;
									PersonalStoryDisplayData personalStoryDisplayData17;
									int num2;
									switch (num)
									{
									case 9:
									{
										List<PersonalStoryDisplayData> list15 = list16;
										PersonalStoryDisplayData personalStoryDisplayData24 = personalStoryDisplayData25;
										personalStoryDisplayData26.LockedTitle = (string)lockedTitle;
										if (((CBasic)(cBasic)).LockedText <= 0)
										{
											personalStoryDisplayData21 = personalStoryDisplayData24;
											personalStoryDisplayData19 = personalStoryDisplayData24;
											list13 = list15;
											num = 16;
										}
										else
										{
											personalStoryDisplayData21 = personalStoryDisplayData24;
											personalStoryDisplayData19 = personalStoryDisplayData24;
											list13 = list15;
											num = 3;
										}
										continue;
									}
									case 1:
									{
										List<PersonalStoryDisplayData> list9 = list10;
										PersonalStoryDisplayData personalStoryDisplayData13 = personalStoryDisplayData14;
										personalStoryDisplayData15.Status = (EnumVtuberPersonalStoryType)status;
										if (((CBasic)(cBasic)).StoryTitle <= 0)
										{
											personalStoryDisplayData4 = personalStoryDisplayData13;
											personalStoryDisplayData2 = personalStoryDisplayData13;
											list4 = list9;
											num = 13;
										}
										else
										{
											personalStoryDisplayData4 = personalStoryDisplayData13;
											personalStoryDisplayData2 = personalStoryDisplayData13;
											list4 = list9;
											num = 2;
										}
										continue;
									}
									case 8:
										Log.LogWarning((string)("[StoryDetailView] TBBasic 缺少 storyId={0} 的配置，跳过"), (storyRefNode.storyId));
										break;
									case 5:
									{
										List<PersonalStoryDisplayData> list17 = list14;
										PersonalStoryDisplayData personalStoryDisplayData27 = personalStoryDisplayData23;
										personalStoryDisplayData22.LockedText = (string)lockedText;
										personalStoryDisplayData27.ArchiveStoryId = ((CBasic)(cBasic)).StoryID;
										list17.Add(personalStoryDisplayData27);
										break;
									}
									case 10:
									{
										PersonalStoryDisplayData personalStoryDisplayData10 = new PersonalStoryDisplayData
										{
											StoryId = ((CBasic)(cBasic)).StoryID,
											IP = (cfg.ip_character.IPCharacterEnum)(0)
										};
										if (!flag)
										{
											personalStoryDisplayData11 = personalStoryDisplayData10;
											personalStoryDisplayData12 = personalStoryDisplayData10;
											list8 = result;
											num = 4;
										}
										else
										{
											personalStoryDisplayData11 = personalStoryDisplayData10;
											personalStoryDisplayData12 = personalStoryDisplayData10;
											list8 = result;
											num = 7;
										}
										continue;
									}
									case 15:
										if (!StoryDetailView.IsLockedBoundary((current3), (Dictionary<int, List<int>>)(dictionary), (List<Node>)(obj3.nodes), (HashSet<int>)(unlockedIds)))
										{
											break;
										}
										goto IL_0573;
									case 0:
										list18 = list7;
										personalStoryDisplayData28 = personalStoryDisplayData9;
										personalStoryDisplayData29 = personalStoryDisplayData8;
										text3 = Lang.GetText((((CBasic)(cBasic)).LockedTitle), (((byte)(0))) != 0);
										goto IL_06e8;
									case 14:
										list18 = list7;
										personalStoryDisplayData28 = personalStoryDisplayData9;
										personalStoryDisplayData29 = personalStoryDisplayData8;
										text3 = string.Empty;
										goto IL_06e8;
									case 12:
										if (enumerator2.MoveNext())
										{
											num = 6;
											continue;
										}
										return;
									case 17:
										cBasic = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).GetOrDefault((storyRefNode.storyId));
										num = ((cBasic != null) ? 10 : 8);
										continue;
									case 3:
										list12 = list13;
										personalStoryDisplayData18 = personalStoryDisplayData19;
										personalStoryDisplayData20 = personalStoryDisplayData21;
										text2 = Lang.GetText((((CBasic)(cBasic)).LockedText), (((byte)(0))) != 0);
										goto IL_0720;
									case 13:
										list3 = list4;
										personalStoryDisplayData = personalStoryDisplayData2;
										personalStoryDisplayData3 = personalStoryDisplayData4;
										text = string.Empty;
										goto IL_06b0;
									case 4:
										list11 = list8;
										personalStoryDisplayData16 = personalStoryDisplayData12;
										personalStoryDisplayData17 = personalStoryDisplayData11;
										num2 = 0;
										goto IL_0678;
									case 16:
										list12 = list13;
										personalStoryDisplayData18 = personalStoryDisplayData19;
										personalStoryDisplayData20 = personalStoryDisplayData21;
										text2 = string.Empty;
										goto IL_0720;
									case 7:
										list11 = list8;
										personalStoryDisplayData16 = personalStoryDisplayData12;
										personalStoryDisplayData17 = personalStoryDisplayData11;
										num2 = 2;
										goto IL_0678;
									default:
										current3 = enumerator2.Current;
										storyRefNode = (StoryRefNode)obj3.nodes[current3];
										flag = ((HashSet<int>)(unlockedIds)).Contains((storyRefNode.storyId));
										if (!flag)
										{
											num = 15;
											continue;
										}
										goto IL_0573;
									case 11:
									{
										List<PersonalStoryDisplayData> list5 = list6;
										PersonalStoryDisplayData personalStoryDisplayData5 = personalStoryDisplayData6;
										personalStoryDisplayData7.StoryTitle = (string)storyTitle;
										personalStoryDisplayData5.Icon = ((CBasic)(cBasic)).Icon;
										if (((CBasic)(cBasic)).LockedTitle <= ExprUtility.Multiply((-1691519837), (0)))
										{
											personalStoryDisplayData8 = personalStoryDisplayData5;
											personalStoryDisplayData9 = personalStoryDisplayData5;
											list7 = list5;
											num = 14;
										}
										else
										{
											personalStoryDisplayData8 = personalStoryDisplayData5;
											personalStoryDisplayData9 = personalStoryDisplayData5;
											list7 = list5;
											num = 0;
										}
										continue;
									}
									case 2:
										{
											list3 = list4;
											personalStoryDisplayData = personalStoryDisplayData2;
											personalStoryDisplayData3 = personalStoryDisplayData4;
											text = Lang.GetText((((CBasic)(cBasic)).StoryTitle), (((byte)(0))) != 0);
											goto IL_06b0;
										}
										IL_0573:
										num = 17;
										continue;
										IL_0678:
										status = num2;
										personalStoryDisplayData15 = personalStoryDisplayData17;
										personalStoryDisplayData14 = personalStoryDisplayData16;
										list10 = list11;
										num = 1;
										continue;
										IL_06b0:
										storyTitle = text;
										personalStoryDisplayData7 = personalStoryDisplayData3;
										personalStoryDisplayData6 = personalStoryDisplayData;
										list6 = list3;
										num = 11;
										continue;
										IL_0720:
										lockedText = text2;
										personalStoryDisplayData22 = personalStoryDisplayData20;
										personalStoryDisplayData23 = personalStoryDisplayData18;
										list14 = list12;
										num = 5;
										continue;
										IL_06e8:
										lockedTitle = text3;
										personalStoryDisplayData26 = personalStoryDisplayData29;
										personalStoryDisplayData25 = personalStoryDisplayData28;
										list16 = list18;
										num = 9;
										continue;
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
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_02e6:
					num = 4;
					break;
					IL_0270:
					num = 0;
					break;
				}
			}
		}

		private static bool IsLockedBoundary(int idx, Dictionary<int, List<int>> parents, List<Node> nodes, HashSet<int> unlockedIds)
		{
			int num = 3;
			List<int> value = default;
			StoryRefNode storyRefNode = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (value.Count == 0)
					{
						goto IL_0033;
					}
					num = 0;
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					if (parents.TryGetValue(idx, out value))
					{
						num = 2;
						break;
					}
					goto IL_0033;
				case 0:
					{
						List<int>.Enumerator enumerator = value.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00b0:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0083;
										}
										num = 1;
										continue;
									default:
									{
										int current = enumerator.Current;
										storyRefNode = nodes[current] as StoryRefNode;
										if (storyRefNode != null)
										{
											num = 3;
											continue;
										}
										break;
									}
									case 2:
										return (byte)(1) != 0;
									case 3:
										if (((HashSet<int>)(unlockedIds)).Contains((storyRefNode.storyId)))
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_00b0;
									continue;
									end_IL_0083:
									break;
								}
								break;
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
						return 0 switch
						{
							_ => (byte)(0) != 0, 
						};
					}
					IL_0033:
					num = 1;
					break;
				}
			}
		}

		private void StoryItemRenderer(int index, PersonalStoryDisplayData data, CommonStoryItem item, bool select)
		{
			((CommonStoryItem)(item)).UpdateData((PersonalStoryDisplayData)(data), (index), (_allNodeData.Count));
		}

		private void OnStoryItemClick(int index, PersonalStoryDisplayData data, CommonStoryItem item, bool select)
		{
			if (!select || data == null)
			{
				return;
			}
			int num = 4;
			int num9 = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 6:
					num5 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_01cc;
				case 1:
					num = ((num9 == 0) ? 2 : 0);
					continue;
				case 3:
					((StoryDetailView)(this)).SubmitClickRecapItemOss((data.StoryId));
					((ETTask)(((StoryDetailView)(this)).OpenPlotInfoPopup((PersonalStoryDisplayData)(data)))).Coroutine();
					return;
				case 5:
					((ETTask)(((StoryDetailView)(this)).OpenUnlockPopup((string)(data.LockedTitle), (string)(data.LockedText)))).Coroutine();
					return;
				case 0:
				{
					_pendingStoryData = data;
					Action<CommonPopupCallbackData> action = OnGoToBasePopupCallback;
					int num6 = 7;
					int num7 = ExprUtility.Xor((-2097817526), (-2097817525));
					int num8 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Multiply((1365415787), (-53602909))));
					UIHelper.ShowMessagePopup((string)("剧情可解锁，是否立即前往？"), (Action<CommonPopupCallbackData>)(action), (MessageBoxStyle)(num6), (string)("提示"), (string)("前往基地"), (string)("返回"), (((byte)num7)) != 0, (null), (CommonPopupState)(num8));
					TraceRt.ViewExit();
					return;
				}
				case 7:
					num5 = ((_allNodeData[index - ExprUtility.Xor((-2097817526), (-2097817525))].Status == (EnumVtuberPersonalStoryType)2) ? 1 : 0);
					goto IL_01cc;
				case 2:
					{
						int num2 = 5;
						int num3 = 1;
						int num4 = 0;
						TraceRt.ViewEnter((ExprUtility.Add((759737734), (-568101801))));
						UIHelper.ShowMessagePopup((string)("完成前序剧情后可开启该剧情"), (Action<CommonPopupCallbackData>)(null), (MessageBoxStyle)(num2), (string)("提示"), (string)("确定"), (string)("取 消"), (((byte)num3)) != 0, (null), (CommonPopupState)(num4));
						TraceRt.ViewExit();
						return;
					}
					IL_01cc:
					num9 = num5;
					num = 1;
					continue;
				}
				switch (data.Status)
				{
				default:
					return;
				case EnumVtuberPersonalStoryType.EVtuberPersonalStoryTypeDone:
					num = 3;
					break;
				case EnumVtuberPersonalStoryType.EVtuberPersonalStoryTypeUnwatch:
					num = ((index != 0) ? 7 : 6);
					break;
				case EnumVtuberPersonalStoryType.EVtuberPersonalStoryTypeLocked:
					num = 5;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadStoryTree>d__37))]
		private unsafe ETTask<VGame.Model.StoryTreeGraph> LoadStoryTree(int id)
		{
			<LoadStoryTree>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>.Create();
			obj.id = id;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenUnlockPopup>d__38))]
		private unsafe ETTask OpenUnlockPopup(string title, string content)
		{
			<OpenUnlockPopup>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.title = title;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenPlotInfoPopup>d__39))]
		private unsafe ETTask OpenPlotInfoPopup(PersonalStoryDisplayData data)
		{
			<OpenPlotInfoPopup>d__39 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestoreContentAlphaNextFrameAsync>d__40))]
		private unsafe ETTask RestoreContentAlphaNextFrameAsync()
		{
			<RestoreContentAlphaNextFrameAsync>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool SetVisibleItemRootsActive(bool active)
		{
			int num = 4;
			int num2 = default;
			CommonStoryItem commonStoryItem2 = default;
			GameObject gameObject = default;
			bool result = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
				{
					CommonStoryItem commonStoryItem = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (commonStoryItem == null)
					{
						commonStoryItem2 = commonStoryItem;
						num = 5;
					}
					else
					{
						commonStoryItem2 = commonStoryItem;
						num = 8;
					}
					break;
				}
				case 6:
					((GameObject)(gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					result = (byte)(1) != 0;
					goto IL_00d7;
				case 0:
					if (num2 < ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemEnd)
					{
						num = 7;
						break;
					}
					return result;
				case 9:
					result = (byte)(0) != 0;
					num2 = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart;
					goto IL_0060;
				case 2:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0060;
				case 5:
					obj = null;
					goto IL_0169;
				case 1:
					gameObject = (GameObject)obj2;
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00d7;
				case 8:
					obj = commonStoryItem2.OwnerGameObject;
					goto IL_0169;
				default:
					num = ((_loopScroll != null) ? 9 : 3);
					break;
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_00d7:
					num = 2;
					break;
					IL_0169:
					obj2 = obj;
					num = 1;
					break;
					IL_0060:
					num = 0;
					break;
				}
			}
		}

		private void PrepareVisibleItemsInitHide()
		{
			int num = 8;
			int num2 = default;
			CommonStoryItem commonStoryItem = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart;
					goto IL_0065;
				default:
					if (_loopScroll != null)
					{
						num = 4;
						break;
					}
					return;
				case 0:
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
						num = 1;
					}
					break;
				}
				case 5:
					if (num2 < ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemEnd)
					{
						num = 0;
						break;
					}
					return;
				case 3:
					((UIAnimationAdapter)(uIAnimationAdapter2)).SampleInitHide();
					goto case 2;
				case 1:
				{
					UIAnimationAdapter uIAnimationAdapter = ((CommonStoryItemBase)(commonStoryItem)).u_ComUIAnimationAdapter;
					if ((object)uIAnimationAdapter == null)
					{
						uIAnimationAdapter2 = uIAnimationAdapter;
						num = 2;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter;
						num = 3;
					}
					break;
				}
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0065;
				case 2:
				case 6:
					{
						num = 7;
						break;
					}
					IL_0065:
					num = 5;
					break;
				}
			}
		}

		private void RecordReplayStartIndexFromViewport()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart >= ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemEnd)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					_replayStartIndex = ((YIUILoopScroll<PersonalStoryDisplayData, CommonStoryItem>)(_loopScroll)).ItemStart;
					return;
				}
				_replayStartIndex = -1;
				if (_loopScroll == null)
				{
					return;
				}
				num = 0;
			}
		}

		private void SubmitClickRecapItemOss(int storyId)
		{
			int num = 0;
			PlotRecapComponent plotRecapComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					plotRecapComponent = ((Entity)(YIUIComponent.ClientScene)).PlotRecapComp();
					if (plotRecapComponent == null)
					{
						return;
					}
					break;
				case 1:
					((PlotRecapComponent)(plotRecapComponent)).SubmitClickRecapItemOss((storyId));
					return;
				}
				num = 1;
			}
		}

		private void OnGoToBasePopupCallback(CommonPopupCallbackData cb)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((ETTask)(((StoryDetailView)(this)).OnGoToBase())).Coroutine();
					return;
				}
				if (cb.style == (MessageBoxStyle)(1))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnGoToBase>d__46))]
		private unsafe ETTask OnGoToBase()
		{
			<OnGoToBase>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
