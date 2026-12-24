namespace VGame.YIUI.PlotRecap
{
	public sealed class PltoTreeView : PltoTreeViewBase
	{
		private struct SpawnedPlayItem
		{
			public UIBase UI;

			public int StoryLevel;

			public int StoryId;
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<PlotTreeLinkInstance> <>9__53_0;

			internal int <PlayAppearAnims>b__53_0(PlotTreeLinkInstance a, PlotTreeLinkInstance b)
			{
				return a.toStoryId.CompareTo(b.toStoryId);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass64_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<OpenPopUpInfoMix>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public MessageBoxStyle style;

				public <>c__DisplayClass64_0 <>4__this;

				public Func<ETTask> close;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass64_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 6 : 7);
						EventDispatcherComponent eventDispatcherComponent = default;
						Scene scene = default;
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 8:
								break;
							case 9:
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PlotRecapPlayReviewStory
								{
									StoryId = obj.data.StoryId,
									BranchId = -1,
									BeforePlayCallback = obj.<>4__this.RecordReplayStartLevelFromViewport,
									ClosePopupCallback = close
								}));
								break;
							case 1:
							{
								EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
								if (eventDispatcherComponent2 == null)
								{
									eventDispatcherComponent = eventDispatcherComponent2;
									num2 = 4;
								}
								else
								{
									eventDispatcherComponent = eventDispatcherComponent2;
									num2 = 9;
								}
								continue;
							}
							case 2:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								break;
							case 3:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0153;
							default:
								num2 = ((style != (MessageBoxStyle)(1)) ? 3 : 0);
								continue;
							case 7:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0153;
							case 0:
							{
								Scene clientScene = YIUIComponent.ClientScene;
								if (clientScene == null)
								{
									scene = clientScene;
									num2 = 8;
								}
								else
								{
									scene = clientScene;
									num2 = 1;
								}
								continue;
							}
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0153:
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

			public PlotTreeNodeData data;

			public PltoTreeView <>4__this;

			[AsyncStateMachine(typeof(<<OpenPopUpInfoMix>b__0>d))]
			internal unsafe ETTask <OpenPopUpInfoMix>b__0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<OpenPopUpInfoMix>b__0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>4__this = this;
				obj.style = style;
				obj.close = close;
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass65_0
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<OpenPlotInfoPopUp>b__0>d : IAsyncStateMachine
			{
				public int <>1__state;

				public ETAsyncTaskMethodBuilder <>t__builder;

				public <>c__DisplayClass65_0 <>4__this;

				public MessageBoxStyle style;

				public Func<ETTask> close;

				private object <>u__1;

				private unsafe void MoveNext()
				{
					switch (0)
					{
					}
					int num = <>1__state;
					<>c__DisplayClass65_0 obj = <>4__this;
					try
					{
						int num2 = ((num != 0) ? 6 : 1);
						ETTask eTTask = default;
						Scene scene = default;
						EventDispatcherComponent eventDispatcherComponent = default;
						int branchId = default;
						int num3 = default;
						Func<int> func = default;
						while (true)
						{
							int num4;
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0217;
							case 4:
								num4 = -1;
								goto IL_023f;
							case 2:
								break;
							case 7:
								break;
							case 11:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 9:
								eTTask = ((ETTask)(close())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 11;
									continue;
								}
								goto IL_0217;
							case 10:
							{
								EventDispatcherComponent eventDispatcherComponent2 = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
								if (eventDispatcherComponent2 == null)
								{
									eventDispatcherComponent = eventDispatcherComponent2;
									num2 = 2;
								}
								else
								{
									eventDispatcherComponent = eventDispatcherComponent2;
									num2 = 0;
								}
								continue;
							}
							case 12:
								branchId = num3;
								num2 = ((style == (MessageBoxStyle)(1)) ? 8 : 9);
								continue;
							case 3:
								num4 = func();
								goto IL_023f;
							case 8:
							{
								Scene clientScene = YIUIComponent.ClientScene;
								if (clientScene == null)
								{
									scene = clientScene;
									num2 = 7;
								}
								else
								{
									scene = clientScene;
									num2 = 10;
								}
								continue;
							}
							case 0:
								((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_PlotRecapPlayReviewStory
								{
									StoryId = obj.data.StoryId,
									BranchId = branchId,
									BeforePlayCallback = obj.<>4__this.RecordReplayStartLevelFromViewport,
									ClosePopupCallback = close
								}));
								break;
							default:
							{
								Func<int> getSelectedBranchId = obj.popupData.GetSelectedBranchId;
								if (getSelectedBranchId == null)
								{
									func = getSelectedBranchId;
									num2 = 4;
								}
								else
								{
									func = getSelectedBranchId;
									num2 = 3;
								}
								continue;
							}
							case 5:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_023f:
								num3 = num4;
								num2 = 12;
								continue;
								IL_0217:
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

			public PlotRecapPopupData popupData;

			public PlotTreeNodeData data;

			public PltoTreeView <>4__this;

			[AsyncStateMachine(typeof(<<OpenPlotInfoPopUp>b__0>d))]
			internal unsafe ETTask <OpenPlotInfoPopUp>b__0(MessageBoxStyle style, Func<ETTask> close)
			{
				<<OpenPlotInfoPopUp>b__0>d obj = default;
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
		private struct <FadeContentAsync>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PltoTreeView <>4__this;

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
				PltoTreeView pltoTreeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 12 : 8);
					ETTask eTTask = default;
					float num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							((CanvasGroup)(<cg>5__2)).alpha = (from);
							num2 = ((durationMs <= 0) ? 15 : 6);
							continue;
						case 13:
							((ETTask)(eTTask)).GetResult();
							break;
						case 1:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((16), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 14;
								continue;
							}
							goto IL_0244;
						case 10:
							((ETTask)(eTTask)).GetResult();
							<elapsed>5__3 += 16;
							num3 = (float)<elapsed>5__3 / (float)durationMs;
							if (num3 > 1908845755)
							{
								num3 = 1908845755;
							}
							num2 = 9;
							continue;
						case 6:
							<elapsed>5__3 = 0;
							goto IL_01ae;
						case 15:
							((CanvasGroup)(<cg>5__2)).alpha = (to);
							break;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0122;
						case 5:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0122;
						case 7:
							num2 = ((<elapsed>5__3 < durationMs) ? 1 : 11);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0244;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
							continue;
						case 0:
							<cg>5__2 = ((PltoTreeView)(pltoTreeView)).GetContentCanvasGroup();
							num2 = ((!(UnityEngine.Object)(<cg>5__2) == (UnityEngine.Object)(null)) ? 4 : 5);
							continue;
						case 9:
							((CanvasGroup)(<cg>5__2)).alpha = (ExprUtility.Add((from), (ExprUtility.Subtract((to), (from)) * num3)));
							goto IL_01ae;
						case 11:
							{
								((CanvasGroup)(<cg>5__2)).alpha = (to);
								break;
							}
							IL_01ae:
							num2 = 7;
							continue;
							IL_0244:
							num2 = 10;
							continue;
							IL_0122:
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
					<cg>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <GrowLink>d__61 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public GameObject go;

			public int delayFrame;

			public int version;

			public PltoTreeView <>4__this;

			public int growFrame;

			private UIBezierLine <line>5__2;

			private int <frameMs>5__3;

			private object <>u__1;

			private int <i>5__4;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PltoTreeView pltoTreeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 12 : 13);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 14:
							if (version != pltoTreeView._appearPlaybackVersion)
							{
								goto end_IL_0037;
							}
							num2 = 7;
							break;
						case 3:
							((UIBezierLine)(<line>5__2)).SetReveal((1913848805));
							goto IL_00b9;
						case 21:
							if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 4;
							break;
						case 17:
							((ETTask)(eTTask)).GetResult();
							goto IL_00dc;
						case 1:
							if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 2;
							break;
						case 15:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((<frameMs>5__3), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_038e;
						case 11:
							((ETTask)(eTTask)).GetResult();
							goto IL_034d;
						case 16:
							((UIBezierLine)(<line>5__2)).SetReveal((1908845755));
							goto end_IL_0037;
						case 22:
							((UIBezierLine)(<line>5__2)).SetReveal(((float)<i>5__4 / (float)growFrame));
							if (<i>5__4 < growFrame)
							{
								num2 = 15;
								break;
							}
							goto IL_034d;
						case 20:
						{
							int num3 = <i>5__4;
							<i>5__4 = num3 + (1);
							goto IL_047e;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (version == pltoTreeView._appearPlaybackVersion)
							{
								num2 = 1;
								break;
							}
							goto end_IL_0037;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
							{
								goto end_IL_0037;
							}
							num2 = 22;
							break;
						case 10:
							<frameMs>5__3 = 33;
							if (delayFrame > ExprUtility.Multiply((-1691519837), (0)))
							{
								num2 = 23;
								break;
							}
							goto IL_00dc;
						case 19:
							<i>5__4 = 1;
							goto IL_047e;
						case 8:
							if (<i>5__4 > growFrame)
							{
								goto end_IL_0037;
							}
							num2 = 14;
							break;
						default:
							num2 = ((num != (1)) ? 21 : 18);
							break;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_050d;
						case 4:
							<line>5__2 = ((GameObject)(go)).GetComponent<UIBezierLine>();
							if ((UnityEngine.Object)(<line>5__2) != (UnityEngine.Object)(null))
							{
								num2 = 3;
								break;
							}
							goto IL_00b9;
						case 23:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((delayFrame * <frameMs>5__3), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_050d;
						case 2:
							((GameObject)(go)).SetActive((((byte)(1))) != 0);
							if (!(UnityEngine.Object)(<line>5__2) == (UnityEngine.Object)(null))
							{
								num2 = 9;
								break;
							}
							goto end_IL_0037;
						case 9:
							num2 = ((growFrame <= 0) ? 16 : 19);
							break;
						case 18:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_038e;
							}
							IL_034d:
							num2 = 20;
							break;
							IL_050d:
							num2 = 17;
							break;
							IL_038e:
							num2 = 11;
							break;
							IL_00b9:
							num2 = 10;
							break;
							IL_00dc:
							num2 = 6;
							break;
							IL_047e:
							num2 = 8;
							break;
						}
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
					<line>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<line>5__2 = null;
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
		private struct <LoadStoryTree>d__49 : IAsyncStateMachine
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
							int num2 = ((num != 0) ? 2 : 3);
							VGame.Model.StoryTreeGraph storyTreeGraph2 = default;
							ETTask eTTask = default;
							while (true)
							{
								VGame.Model.StoryTreeGraph storyTreeGraph3;
								switch (num2)
								{
								case 0:
									storyTreeGraph3 = storyTreeGraph2;
									Log.LogError((string)("[PltoTreeView] 剧情树载入失败: id={0}, path={1}"), (id), (string)(<path>5__2));
									goto IL_01c5;
								case 5:
								{
									((ETTask)(eTTask)).GetResult();
									string text = <path>5__2;
									TraceRt.ViewEnter((ExprUtility.Xor((-1560847522), (-1409554805))));
									storyTreeGraph3 = GraphFactory.CreateGraph<VGame.Model.StoryTreeGraph>((string)(text));
									TraceRt.ViewExit();
									if (storyTreeGraph3 == null)
									{
										storyTreeGraph2 = storyTreeGraph3;
										num2 = 0;
										continue;
									}
									goto IL_01c5;
								}
								case 1:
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
										num2 = 1;
										continue;
									}
									goto IL_0189;
								case 3:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_0189;
								case 4:
									{
										storyTreeGraph = storyTreeGraph2;
										break;
									}
									IL_0189:
									num2 = 5;
									continue;
									IL_01c5:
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
					<>1__state = -2;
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
		private struct <OnCloseTween>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PltoTreeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PltoTreeView pltoTreeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f8;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PltoTreeView)(pltoTreeView)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00f8;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00f8:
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
		private struct <OnOpen>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public PltoTreeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PltoTreeView pltoTreeView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							pltoTreeView._scaleOpenAnimPlayedThisSession = (byte)(0) != 0;
							((PltoTreeView)(pltoTreeView)).HideScaleSlotForOpen();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_009f;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_009f:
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
		private struct <OpenPlotInfoPopUp>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotTreeNodeData data;

			public PltoTreeView <>4__this;

			private <>c__DisplayClass65_0 <>8__1;

			public PlotInfoPopUpViewBase.ETwomodes mode;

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
					int num2 = ((num == 0) ? 10 : 3);
					ref <OpenPlotInfoPopUp>d__65 reference2 = default;
					PersonalStoryDisplayData personalStoryDisplayData5 = default;
					PersonalStoryDisplayData personalStoryDisplayData7 = default;
					ETTask<List<int>> eTTask2 = default;
					ETTask eTTask = default;
					Scene clientScene = default;
					ref <OpenPlotInfoPopUp>d__65 reference3 = default;
					object obj = default;
					PersonalStoryDisplayData personalStoryDisplayData2 = default;
					PersonalStoryDisplayData personalStoryDisplayData3 = default;
					object storyTitle = default;
					while (true)
					{
						ref <OpenPlotInfoPopUp>d__65 reference;
						string text;
						PersonalStoryDisplayData personalStoryDisplayData4;
						PersonalStoryDisplayData personalStoryDisplayData6;
						string text2;
						switch (num2)
						{
						case 2:
							reference = ref reference2;
							text = "剧情回顾";
							goto IL_049a;
						case 5:
							personalStoryDisplayData4 = personalStoryDisplayData5;
							personalStoryDisplayData6 = personalStoryDisplayData7;
							text2 = string.Empty;
							goto IL_04ca;
						case 10:
							eTTask2 = (ETTask<List<int>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009f;
						case 11:
							reference = ref reference2;
							text = Lang.GetText((<>8__1.data.StoryTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_049a;
						case 4:
							<>8__1 = new <>c__DisplayClass65_0();
							<>8__1.data = data;
							<>8__1.<>4__this = <>4__this;
							if (<>8__1.data.StoryTitle <= 0)
							{
								reference2 = ref this;
								num2 = 2;
							}
							else
							{
								reference2 = ref this;
								num2 = 11;
							}
							continue;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						case 1:
							eTTask2 = ((ETTask<List<int>>)(((PlotRecapComponent)(((Entity)(clientScene)).PlotRecapComp())).RequestStoryReadNodesAsync((<>8__1.data.StoryId), (<>8__1.data.StoryId)))).GetAwaiter();
							if (!((ETTask<List<int>>)(eTTask2)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_009f;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
						{
							PersonalStoryDisplayData personalStoryDisplayData8 = new PersonalStoryDisplayData
							{
								StoryId = <>8__1.data.StoryId
							};
							if (<>8__1.data.StoryTitle <= 0)
							{
								personalStoryDisplayData7 = personalStoryDisplayData8;
								personalStoryDisplayData5 = personalStoryDisplayData8;
								num2 = 5;
							}
							else
							{
								personalStoryDisplayData7 = personalStoryDisplayData8;
								personalStoryDisplayData5 = personalStoryDisplayData8;
								num2 = 13;
							}
							continue;
						}
						case 12:
							reference3.<title>5__2 = (string)obj;
							clientScene = YIUIComponent.ClientScene;
							if (clientScene != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0190;
						case 8:
							((ETTask<List<int>>)(eTTask2)).GetResult();
							goto IL_0190;
						case 13:
							personalStoryDisplayData4 = personalStoryDisplayData5;
							personalStoryDisplayData6 = personalStoryDisplayData7;
							text2 = Lang.GetText((<>8__1.data.StoryTitle), (((byte)(0))) != 0);
							goto IL_04ca;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 15 : 4);
							continue;
						case 9:
						{
							PersonalStoryDisplayData personalStoryDisplayData = personalStoryDisplayData2;
							personalStoryDisplayData3.StoryTitle = (string)storyTitle;
							personalStoryDisplayData.Icon = <>8__1.data.Icon;
							PersonalStoryDisplayData displayData = personalStoryDisplayData;
							<>8__1.popupData = new PlotRecapPopupData
							{
								Title = <title>5__2,
								Style = (MessageBoxStyle)7,
								PopupState = (CommonPopupState)(1),
								Mode = (PlotRecapPopupData.EContentMode)ExprUtility.Xor((-2097817526), (-2097817525)),
								DisplayData = displayData,
								TwoMode = mode,
								ShowTitleIcon = ((byte)(1) != 0),
								OkLabel = Lang.GetText((300739), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)
							};
							<>8__1.popupData.Callback = [AsyncStateMachine(typeof(<>c__DisplayClass65_0.<<OpenPlotInfoPopUp>b__0>d))] (MessageBoxStyle style, Func<ETTask> close) =>
							{
								<>c__DisplayClass65_0.<<OpenPlotInfoPopUp>b__0>d obj2 = default;
								obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj2.<>4__this = <>8__1;
								obj2.style = style;
								obj2.close = close;
								obj2.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref obj2);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
							};
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPopupPanel, PlotRecapPopupData>((PlotRecapPopupData)(<>8__1.popupData), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0088;
						}
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_049a:
							obj = text;
							reference3 = ref reference;
							num2 = 12;
							continue;
							IL_0190:
							num2 = 14;
							continue;
							IL_009f:
							num2 = 8;
							continue;
							IL_04ca:
							storyTitle = text2;
							personalStoryDisplayData3 = personalStoryDisplayData6;
							personalStoryDisplayData2 = personalStoryDisplayData4;
							num2 = 9;
							continue;
							IL_0088:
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
		private struct <OpenPopUpInfoMix>d__64 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PlotTreeNodeData data;

			public PltoTreeView <>4__this;

			private <>c__DisplayClass64_0 <>8__1;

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
					int num2 = ((num != 0) ? 11 : 7);
					ETTask<List<int>> eTTask2 = default;
					int num4 = default;
					Scene clientScene = default;
					ref <OpenPopUpInfoMix>d__64 reference2 = default;
					object obj2 = default;
					ETTask eTTask = default;
					ref <OpenPopUpInfoMix>d__64 reference3 = default;
					object obj = default;
					CBasic cBasic = default;
					while (true)
					{
						string text;
						ref <OpenPopUpInfoMix>d__64 reference;
						string text2;
						int num3;
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 17:
							if (num4 <= 0)
							{
								text = string.Empty;
								goto IL_04ca;
							}
							num2 = 14;
							continue;
						default:
							num2 = ((num != (1)) ? 5 : 4);
							continue;
						case 13:
							eTTask2 = ((ETTask<List<int>>)(((PlotRecapComponent)(((Entity)(clientScene)).PlotRecapComp())).RequestStoryReadNodesAsync((<>8__1.data.StoryId), (<>8__1.data.StoryId)))).GetAwaiter();
							if (!((ETTask<List<int>>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0484;
						case 10:
							reference = ref reference2;
							text2 = "剧本名未找到";
							goto IL_04ac;
						case 5:
							<>8__1 = new <>c__DisplayClass64_0();
							<>8__1.data = data;
							<>8__1.<>4__this = <>4__this;
							if (<>8__1.data.StoryTitle <= 0)
							{
								reference2 = ref this;
								num2 = 10;
							}
							else
							{
								reference2 = ref this;
								num2 = 6;
							}
							continue;
						case 8:
						{
							string description = (string)obj2;
							string icon = <>8__1.data.Icon;
							PlotRecapPopupData plotRecapPopupData = new PlotRecapPopupData
							{
								Title = <title>5__2,
								Style = (MessageBoxStyle)7,
								PopupState = (CommonPopupState)(1),
								Mode = (PlotRecapPopupData.EContentMode)(0),
								Icon = icon,
								Description = description,
								ShowTitleIcon = ((byte)(1) != 0),
								OkLabel = Lang.GetText((300739), (((byte)(0))) != 0),
								Callback = [AsyncStateMachine(typeof(<>c__DisplayClass64_0.<<OpenPopUpInfoMix>b__0>d))] (MessageBoxStyle style, Func<ETTask> close) =>
								{
									<>c__DisplayClass64_0.<<OpenPopUpInfoMix>b__0>d obj3 = default;
									obj3.<>t__builder = ETAsyncTaskMethodBuilder.Create();
									obj3.<>4__this = <>8__1;
									obj3.style = style;
									obj3.close = close;
									obj3.<>1__state = -1;
									((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Start(ref obj3);
									return ((ETAsyncTaskMethodBuilder*)((nint)(&obj3.<>t__builder)))->Task;
								}
							};
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PlotRecapPopupPanel, PlotRecapPopupData>((PlotRecapPopupData)(plotRecapPopupData), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 16;
								continue;
							}
							goto IL_0478;
						}
						case 9:
							reference3.<title>5__2 = (string)obj;
							clientScene = YIUIComponent.ClientScene;
							if (clientScene != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_00ca;
						case 14:
							text = Lang.GetText((((CBasic)(cBasic)).StoryDes), (((byte)(0))) != 0);
							goto IL_04ca;
						case 7:
							eTTask2 = (ETTask<List<int>>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0484;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0478;
						case 12:
							((ETTask<List<int>>)(eTTask2)).GetResult();
							goto IL_00ca;
						case 6:
							reference = ref reference2;
							text2 = Lang.GetText((<>8__1.data.StoryTitle), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto IL_04ac;
						case 15:
							num3 = ((CBasic)(cBasic)).StoryTitle;
							goto IL_04bc;
						case 0:
							cBasic = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).GetOrDefault((<>8__1.data.StoryId));
							num2 = ((cBasic != null) ? 15 : 3);
							continue;
						case 3:
							num3 = 0;
							goto IL_04bc;
						case 16:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_04bc:
							num4 = num3;
							num2 = 17;
							continue;
							IL_0484:
							num2 = 12;
							continue;
							IL_00ca:
							num2 = 0;
							continue;
							IL_0478:
							num2 = 2;
							continue;
							IL_04ca:
							obj2 = text;
							num2 = 8;
							continue;
							IL_04ac:
							obj = text2;
							reference3 = ref reference;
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
					<>1__state = -2;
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
		private struct <OpenUnlockPopup>d__63 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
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
									UnlockPopupItem unlockPopupItem = default;
																		goto __obf_state_388_default;
									__obf_state_388_0:
										((UnlockPopupItem)(unlockPopupItem)).SetLockedText((string)(content));
										return;
									__obf_state_388_default:
										unlockPopupItem = ui as UnlockPopupItem;
										if (unlockPopupItem == null)
										{
											return;
										}
										goto __obf_state_388_0;


								}
							};
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<PopupPanel, PopupData>((PopupData)(popupData), (EWindowOpenOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0052;
						}
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0052;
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
		private struct <PlayDisappearAsync>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public PltoTreeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PltoTreeView pltoTreeView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 19 : 22);
					int num5 = default;
					PlotTreeTextItem plotTreeTextItem = default;
					int num4 = default;
					PlotTreePictureItem plotTreePictureItem = default;
					UIBezierLine uIBezierLine = default;
					GameObject go = default;
					ETTask eTTask = default;
					int num3 = default;
					ScaleItem scaleItem2 = default;
					while (true)
					{
						switch (num2)
						{
						case 15:
							num5 = ExprUtility.Add((num5), (1));
							goto IL_042a;
						case 0:
							((UIBase)(plotTreeTextItem)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (ExprUtility.Multiply((-1691519837), (0))));
							((ETTask)(((UIBase)(plotTreeTextItem)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
							goto IL_031a;
						case 12:
							plotTreeTextItem = pltoTreeView.m_SpawnedTextNodes[num4];
							if (plotTreeTextItem != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_031a;
						case 20:
							((UIBase)(plotTreePictureItem)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(1), (ExprUtility.Multiply((-1691519837), (0))));
							((ETTask)(((UIBase)(plotTreePictureItem)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(1), (ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
							goto IL_03f4;
						case 13:
							num5 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_042a;
						case 17:
							uIBezierLine = ((GameObject)(go)).GetComponent<UIBezierLine>();
							if ((UnityEngine.Object)(uIBezierLine) != (UnityEngine.Object)(null))
							{
								num2 = 16;
								continue;
							}
							goto IL_049e;
						case 2:
							((GameObject)(go)).SetActive((((byte)(0))) != 0);
							goto IL_03a1;
						case 11:
							eTTask = ((ETTask)(((PltoTreeView)(pltoTreeView)).FadeContentAsync((1908845755), (1913848805), (150)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0326;
						case 10:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							go = pltoTreeView.m_SpawnedLinks[num5].go;
							if (!(UnityEngine.Object)(go) == (UnityEngine.Object)(null))
							{
								num2 = 17;
								continue;
							}
							goto IL_03a1;
						case 1:
							num2 = ((num5 < pltoTreeView.m_SpawnedLinks.Count) ? 4 : 23);
							continue;
						case 9:
							num2 = ((num4 < pltoTreeView.m_SpawnedTextNodes.Count) ? 12 : 7);
							continue;
						case 3:
							plotTreePictureItem = pltoTreeView.m_SpawnedPictureNodes[num3];
							if (plotTreePictureItem != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_03f4;
						case 23:
							num4 = 0;
							goto IL_0469;
						case 6:
							((ETTask)(((BaseComponent)(scaleItem2)).PlayCloseAnim())).Coroutine();
							goto case 21;
						case 14:
							num3 += 1;
							goto IL_00ac;
						case 19:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0326;
						case 7:
							num3 = 0;
							goto IL_00ac;
						case 21:
							num2 = 13;
							continue;
						default:
						{
							ScaleItem scaleItem = ((PltoTreeViewBase)(pltoTreeView)).u_UIScaleItem;
							if (scaleItem == null)
							{
								scaleItem2 = scaleItem;
								num2 = 21;
							}
							else
							{
								scaleItem2 = scaleItem;
								num2 = 6;
							}
							continue;
						}
						case 5:
							num4 += 1;
							goto IL_0469;
						case 8:
							num2 = ((num3 < pltoTreeView.m_SpawnedPictureNodes.Count) ? 3 : 11);
							continue;
						case 16:
							((UIBezierLine)(uIBezierLine)).SetReveal((1913848805));
							goto IL_049e;
						case 18:
							{
								((ETTask)(eTTask)).GetResult();
								pltoTreeView._scaleOpenAnimPlayedThisSession = (byte)(0) != 0;
								((PltoTreeView)(pltoTreeView)).HideScaleSlotForOpen();
								((PltoTreeView)(pltoTreeView)).HideTreeStructureRoot();
								break;
							}
							IL_03a1:
							num2 = 15;
							continue;
							IL_049e:
							num2 = 2;
							continue;
							IL_00ac:
							num2 = 8;
							continue;
							IL_0469:
							num2 = 9;
							continue;
							IL_03f4:
							num2 = 14;
							continue;
							IL_042a:
							num2 = 1;
							continue;
							IL_031a:
							num2 = 5;
							continue;
							IL_0326:
							num2 = 18;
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
		private struct <PlayNodeShowWithVersion>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public UIBase ui;

			public int delayFrame;

			public int version;

			public PltoTreeView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				PltoTreeView pltoTreeView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 8);
					int num3 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							if (version != pltoTreeView._appearPlaybackVersion)
							{
								break;
							}
							num2 = 1;
							continue;
						case 7:
							num3 = ExprUtility.Add((-1712765078), (1712765111));
							if (delayFrame > 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_0182;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_0182;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0088;
						case 1:
							if (ui != null)
							{
								num2 = 2;
								continue;
							}
							break;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (ui == null)
							{
								break;
							}
							num2 = 7;
							continue;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((ExprUtility.Multiply((delayFrame), (num3))), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0088;
						case 2:
							{
								((UIBase)(ui)).SetAnimEventOverrideDelayFrame((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (0));
								((ETTask)(((UIBase)(ui)).PlayByAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (0)))).Coroutine();
								break;
							}
							IL_0182:
							num2 = 0;
							continue;
							IL_0088:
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

		private const int StoryReviewTextID = 300739;

		private readonly List<PlotTreeTextItem> m_SpawnedTextNodes = new List<PlotTreeTextItem>();

		private readonly List<PlotTreePictureItem> m_SpawnedPictureNodes = new List<PlotTreePictureItem>();

		private readonly List<PlotTreeLinkInstance> m_SpawnedLinks = new List<PlotTreeLinkInstance>();

		private readonly List<SpawnedPlayItem> m_SpawnedPlayOrder = new List<SpawnedPlayItem>();

		private const int NodeToLinkFrame = 5;

		private const int LinkGrowFrame = 5;

		private const int AnimFps = 30;

		private const int ContentHideMs = 150;

		private const int InvalidReplayStartLevel = int.MinValue;

		private int _replayStartLevel = -2147483648;

		private int _appearPlaybackVersion;

		private bool _scaleOpenAnimPlayedThisSession;

		private PlotTreeLinkStyle m_LinkStyle = PlotTreeLinkStyle.Default;

		private PlotRecapPanZoomController m_ZoomController;

		private RectTransform _firstNodeRect;

		public bool HasCachedContent
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return m_SpawnedPictureNodes.Count > 0;
					case 2:
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					num = ((m_SpawnedTextNodes.Count <= 0) ? 1 : 2);
				}
			}
		}

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
			int num = 0;
			PlotRecapPanZoomController plotRecapPanZoomController = default;
			ScaleItem scaleItem = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					((PlotRecapPanZoomController)(plotRecapPanZoomController)).Bind((PanZoomCanvas)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas));
					goto case 8;
				case 3:
				{
					ScaleItem scaleItem2 = ((PltoTreeViewBase)(this)).u_UIScaleItem;
					if (scaleItem2 == null)
					{
						scaleItem = scaleItem2;
						num = 5;
					}
					else
					{
						scaleItem = scaleItem2;
						num = 4;
					}
					break;
				}
				case 5:
					return;
				default:
					if ((UnityEngine.Object)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0074;
				case 2:
					((PlotRecapPanZoomController)(m_ZoomController)).OnContentMoveStateChanged += (Action<bool>)(new Action<bool>(OnContentMoveStateChanged));
					goto IL_0074;
				case 8:
					num = 6;
					break;
				case 6:
					if ((UnityEngine.Object)(m_ZoomController) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0074;
				case 1:
				{
					((PanZoomCanvas)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas)).OnScaleChanged += (Action<float>)(new Action<float>(OnPanZoomScaleChanged));
					((PltoTreeView)(this)).EnsureZoomController();
					PlotRecapPanZoomController zoomController = m_ZoomController;
					if ((object)zoomController == null)
					{
						plotRecapPanZoomController = zoomController;
						num = 8;
					}
					else
					{
						plotRecapPanZoomController = zoomController;
						num = 7;
					}
					break;
				}
				case 4:
					{
						((ScaleItem)(scaleItem)).BindStepCallback((System.Action)((System.Action)(() =>
						{
							int num2 = 0;
							PlotRecapPanZoomController plotRecapPanZoomController2 = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									return;
								default:
								{
									PlotRecapPanZoomController zoomController2 = m_ZoomController;
									if ((object)zoomController2 == null)
									{
										plotRecapPanZoomController2 = zoomController2;
										num2 = 1;
									}
									else
									{
										plotRecapPanZoomController2 = zoomController2;
										num2 = 2;
									}
									break;
								}
								case 2:
									((PlotRecapPanZoomController)(plotRecapPanZoomController2)).StepScale((-1));
									return;
								}
							}
						})), (System.Action)((System.Action)(() =>
						{
							int num2 = 1;
							PlotRecapPanZoomController plotRecapPanZoomController2 = default;
							while (true)
							{
								switch (num2)
								{
								case 2:
									return;
								default:
								{
									PlotRecapPanZoomController zoomController2 = m_ZoomController;
									if ((object)zoomController2 == null)
									{
										plotRecapPanZoomController2 = zoomController2;
										num2 = 2;
									}
									else
									{
										plotRecapPanZoomController2 = zoomController2;
										num2 = 0;
									}
									break;
								}
								case 0:
									((PlotRecapPanZoomController)(plotRecapPanZoomController2)).StepScale((ExprUtility.Xor((-2097817526), (-2097817525))));
									return;
								}
							}
						})));
						return;
					}
					IL_0074:
					num = 3;
					break;
				}
			}
		}

		protected override void OnDisable()
		{
						goto __obf_state_389_default;
			__obf_state_389_default:
				if ((UnityEngine.Object)(m_ZoomController) != (UnityEngine.Object)(null))
				{
					goto __obf_state_389_4;
				}
				goto IL_004f;
			__obf_state_389_2:
				((PanZoomCanvas)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas)).OnScaleChanged -= (Action<float>)(new Action<float>(OnPanZoomScaleChanged));
				goto IL_0094;
			__obf_state_389_0:
				if ((UnityEngine.Object)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas) != (UnityEngine.Object)(null))
				{
					goto __obf_state_389_2;
				}
				goto IL_0094;
			__obf_state_389_4:
				((PlotRecapPanZoomController)(m_ZoomController)).OnContentMoveStateChanged -= (Action<bool>)(new Action<bool>(OnContentMoveStateChanged));
				goto IL_004f;
			__obf_state_389_1:
				{
					_scaleOpenAnimPlayedThisSession = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					return;
				}
			IL_004f:
				goto __obf_state_389_0;
			IL_0094:
				goto __obf_state_389_1;


		}

		protected override void OnDestroy()
		{
		}

		private void EnsureZoomController()
		{
			PanZoomCanvas panZoomCanvas = default;
			GameObject gameObject = default;
						goto __obf_state_390_default;
			__obf_state_390_default:
				panZoomCanvas = ((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas;
				if ((UnityEngine.Object)(panZoomCanvas) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_390_1;
			__obf_state_390_4:
				m_ZoomController = ((GameObject)(gameObject)).AddComponent<PlotRecapPanZoomController>();
				return;
			__obf_state_390_1:
				gameObject = ((UnityEngine.Component)(panZoomCanvas)).gameObject;
				if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_390_5;
			__obf_state_390_5:
				if ((UnityEngine.Object)(m_ZoomController) == (UnityEngine.Object)(null))
				{
					goto __obf_state_390_2;
				}
				goto IL_00c9;
			__obf_state_390_2:
				m_ZoomController = ((GameObject)(gameObject)).GetComponent<PlotRecapPanZoomController>();
				goto IL_00c9;
			__obf_state_390_0:
				{
					if ((UnityEngine.Object)(m_ZoomController) == (UnityEngine.Object)(null))
					{
						goto __obf_state_390_4;
					}
					return;
				}
			IL_00c9:
				goto __obf_state_390_0;


		}

		[AsyncStateMachine(typeof(<OnOpen>d__23))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void ClearCachedContent()
		{
			((PltoTreeView)(this)).ClearNodes();
		}

		public void ReplayAppearAnims()
		{
			((UIBase)(this)).SetActive((((byte)(1))) != 0);
			((PltoTreeView)(this)).EnsureScaleSlotVisible();
			((PltoTreeView)(this)).ShowTreeStructureRoot();
			((PltoTreeView)(this)).ResetViewport();
			((PltoTreeView)(this)).PlayAppearAnims((-2147483648));
		}

		public void ReplayAppearAnimsFromRecordedLevel(bool keepViewport = true)
		{
						goto __obf_state_391_default;
			__obf_state_391_default:
				((UIBase)(this)).SetActive((((byte)(1))) != 0);
				((PltoTreeView)(this)).EnsureScaleSlotVisible();
				((PltoTreeView)(this)).ShowTreeStructureRoot();
				if (!keepViewport)
				{
					goto __obf_state_391_2;
				}
				goto IL_004b;
			__obf_state_391_2:
				((PltoTreeView)(this)).ResetViewport();
				goto IL_004b;
			__obf_state_391_1:
				{
					((PltoTreeView)(this)).PlayAppearAnims((_replayStartLevel));
					_replayStartLevel = -2147483648;
					return;
				}
			IL_004b:
				goto __obf_state_391_1;


		}

		public void PrepareMaskedForReplayAppear()
		{
			((PltoTreeView)(this)).HideTreeStructureRoot();
			((PltoTreeView)(this)).PrepareHiddenForAppear();
		}

		public void RestoreCachedVisibleNoReplay(bool keepViewport = false)
		{
			int num = 9;
			object obj2 = default;
			UIBezierLine uIBezierLine = default;
			GameObject go = default;
			ScaleItem scaleItem2 = default;
			int num2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(obj2) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					goto IL_01fa;
				case 0:
					uIBezierLine = ((GameObject)(go)).GetComponent<UIBezierLine>();
					if ((UnityEngine.Object)(uIBezierLine) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_00eb;
				case 4:
					((UIBezierLine)(uIBezierLine)).SetReveal((1908845755));
					goto IL_00eb;
				case 10:
					obj = scaleItem2.OwnerGameObject;
					break;
				case 6:
					((GameObject)(((PltoTreeViewBase)(this)).u_UIScaleItem.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					goto IL_01fa;
				case 7:
					((PltoTreeView)(this)).ResetViewport();
					goto IL_009e;
				case 12:
					num2 = 0;
					goto IL_011a;
				case 11:
					((GameObject)(go)).SetActive((((byte)(1))) != 0);
					goto IL_0205;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_011a;
				case 1:
					if (num2 < m_SpawnedLinks.Count)
					{
						num = 8;
						continue;
					}
					return;
				case 8:
					go = m_SpawnedLinks[num2].go;
					if (!(UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0205;
				default:
				{
					((UIBase)(this)).SetActive((((byte)(1))) != 0);
					((PltoTreeView)(this)).EnsureScaleSlotVisible();
					((PltoTreeView)(this)).ShowTreeStructureRoot();
					((PltoTreeView)(this)).RestoreContentAlpha();
					ScaleItem scaleItem = ((PltoTreeViewBase)(this)).u_UIScaleItem;
					if (scaleItem == null)
					{
						scaleItem2 = scaleItem;
						num = 5;
					}
					else
					{
						scaleItem2 = scaleItem;
						num = 10;
					}
					continue;
				}
				case 5:
					{
						obj = null;
						break;
					}
					IL_01fa:
					if (!keepViewport)
					{
						num = 7;
						continue;
					}
					goto IL_009e;
					IL_00eb:
					num = 11;
					continue;
					IL_009e:
					num = 12;
					continue;
					IL_0205:
					num = 3;
					continue;
					IL_011a:
					num = 1;
					continue;
				}
				obj2 = obj;
				num = 2;
			}
		}

		private void EnsureScaleSlotVisible()
		{
			int num = 10;
			object obj = default;
			object obj2 = default;
			YIUIPrefabSlot yIUIPrefabSlot = default;
			ScaleItem scaleItem4 = default;
			ScaleItem scaleItem2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 9:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00f4;
				case 3:
					_scaleOpenAnimPlayedThisSession = (byte)(1) != 0;
					return;
				case 12:
					if ((UnityEngine.Object)(obj2) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_0092;
				case 7:
					((GameObject)(((UnityEngine.Component)(yIUIPrefabSlot.rectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
					goto IL_0092;
				case 11:
					if (!_scaleOpenAnimPlayedThisSession)
					{
						num = 8;
						break;
					}
					return;
				case 1:
					obj3 = null;
					goto IL_01b7;
				case 2:
					obj3 = scaleItem4.OwnerGameObject;
					goto IL_01b7;
				default:
					yIUIPrefabSlot = ((PltoTreeViewBase)(this)).u_ComGameObjectYIUIPrefabSlot;
					obj2 = yIUIPrefabSlot?.rectTransform;
					num = 12;
					break;
				case 0:
					((GameObject)(((PltoTreeViewBase)(this)).u_UIScaleItem.OwnerGameObject)).SetActive((((byte)(1))) != 0);
					goto IL_00f4;
				case 5:
				{
					ScaleItem scaleItem3 = ((PltoTreeViewBase)(this)).u_UIScaleItem;
					if (scaleItem3 == null)
					{
						scaleItem4 = scaleItem3;
						num = 1;
					}
					else
					{
						scaleItem4 = scaleItem3;
						num = 2;
					}
					break;
				}
				case 4:
					num = 3;
					break;
				case 6:
					((ETTask)(((BaseComponent)(scaleItem2)).PlayOpenAnim())).Coroutine();
					goto case 4;
				case 8:
					{
						ScaleItem scaleItem = ((PltoTreeViewBase)(this)).u_UIScaleItem;
						if (scaleItem == null)
						{
							scaleItem2 = scaleItem;
							num = 4;
						}
						else
						{
							scaleItem2 = scaleItem;
							num = 6;
						}
						break;
					}
					IL_0092:
					num = 5;
					break;
					IL_00f4:
					num = 11;
					break;
					IL_01b7:
					obj = obj3;
					num = 9;
					break;
				}
			}
		}

		private void HideScaleSlotForOpen()
		{
			int num = 5;
			object obj3 = default;
			ScaleItem scaleItem = default;
			object obj = default;
			YIUIPrefabSlot yIUIPrefabSlot = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(obj3) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0075;
				case 7:
					obj2 = scaleItem.OwnerGameObject;
					goto IL_0126;
				case 4:
					((GameObject)(((PltoTreeViewBase)(this)).u_UIScaleItem.OwnerGameObject)).SetActive((((byte)(0))) != 0);
					goto IL_0075;
				case 6:
					obj2 = null;
					goto IL_0126;
				case 0:
					if ((UnityEngine.Object)(obj) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					yIUIPrefabSlot = ((PltoTreeViewBase)(this)).u_ComGameObjectYIUIPrefabSlot;
					obj = yIUIPrefabSlot?.rectTransform;
					num = 0;
					continue;
				case 2:
					{
						((GameObject)(((UnityEngine.Component)(yIUIPrefabSlot.rectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
						return;
					}
					IL_0075:
					num = 1;
					continue;
					IL_0126:
					obj3 = obj2;
					num = 3;
					continue;
				}
				ScaleItem scaleItem2 = ((PltoTreeViewBase)(this)).u_UIScaleItem;
				if (scaleItem2 == null)
				{
					scaleItem = scaleItem2;
					num = 6;
				}
				else
				{
					scaleItem = scaleItem2;
					num = 7;
				}
			}
		}

		public void HideTreeStructureRootForCache()
		{
			((PltoTreeView)(this)).HideTreeStructureRoot();
		}

		private unsafe void ResetViewport()
		{
			int num = 3;
			RectTransform rectTransform = default;
			ScaleItem scaleItem = default;
			PanZoomCanvas panZoomCanvas = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_005e;
				case 5:
				{
					ScaleItem scaleItem2 = ((PltoTreeViewBase)(this)).u_UIScaleItem;
					if (scaleItem2 == null)
					{
						scaleItem = scaleItem2;
						num = 4;
					}
					else
					{
						scaleItem = scaleItem2;
						num = 0;
					}
					break;
				}
				case 8:
					((PanZoomCanvas)(panZoomCanvas)).ScrollToLeftEdge();
					goto IL_0066;
				case 2:
				{
					Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds((Transform)(rectTransform), (Transform)(_firstNodeRect));
					((PanZoomCanvas)(panZoomCanvas)).ScrollToLeftEdgeFocusY((((Bounds*)((nint)(&bounds)))->center.y));
					goto IL_0066;
				}
				case 0:
					((ScaleItem)(scaleItem)).SetScalePercent((((PanZoomCanvas)(panZoomCanvas)).CurrentScale));
					goto case 4;
				case 4:
					num = 1;
					break;
				case 6:
					((PanZoomCanvas)(panZoomCanvas)).ResetView();
					((PanZoomCanvas)(panZoomCanvas)).RecalculateContentSize();
					rectTransform = ((PanZoomCanvas)(panZoomCanvas)).Content;
					if ((UnityEngine.Object)(_firstNodeRect) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_005e;
				default:
					panZoomCanvas = ((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas;
					if ((UnityEngine.Object)(panZoomCanvas) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 1:
					{
						((PltoTreeView)(this)).RefreshScaleButtons((((PanZoomCanvas)(panZoomCanvas)).CurrentScale));
						return;
					}
					IL_005e:
					num = 8;
					break;
					IL_0066:
					num = 5;
					break;
				}
			}
		}

		public void ResetScale()
		{
			int num = 2;
			PanZoomCanvas panZoomCanvas = default;
			ScaleItem scaleItem = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = 0;
					break;
				case 4:
				{
					((PanZoomCanvas)(panZoomCanvas)).ResetView();
					ScaleItem scaleItem2 = ((PltoTreeViewBase)(this)).u_UIScaleItem;
					if (scaleItem2 == null)
					{
						scaleItem = scaleItem2;
						num = 1;
					}
					else
					{
						scaleItem = scaleItem2;
						num = 3;
					}
					break;
				}
				case 3:
					((ScaleItem)(scaleItem)).SetScalePercent((((PanZoomCanvas)(panZoomCanvas)).CurrentScale));
					goto case 1;
				default:
					panZoomCanvas = ((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas;
					if ((UnityEngine.Object)(panZoomCanvas) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 4;
					break;
				case 0:
					((PltoTreeView)(this)).RefreshScaleButtons((((PanZoomCanvas)(panZoomCanvas)).CurrentScale));
					return;
				}
			}
		}

		private void RefreshScaleButtons(float scale)
		{
			int num = 1;
			PanZoomCanvas panZoomCanvas = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((PltoTreeViewBase)(this)).u_UIScaleItem == null)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					((ScaleItem)(((PltoTreeViewBase)(this)).u_UIScaleItem)).SetStepButtonState((((scale > ((PanZoomCanvas)(panZoomCanvas)).GetEffectiveMinScale() + 269102542) ? ((byte)1) : ((byte)0))) != 0, (((scale < ((PanZoomCanvas)(panZoomCanvas)).MaxScale - 269102542) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				panZoomCanvas = ((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas;
				if ((UnityEngine.Object)(panZoomCanvas) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = 2;
			}
		}

		public void PrepareHiddenForAppear()
		{
			int num = 2;
			int num3 = default;
			PlotTreePictureItem plotTreePictureItem2 = default;
			int num2 = default;
			GameObject go = default;
			int num4 = default;
			PlotTreeTextItem plotTreeTextItem = default;
			UIBezierLine uIBezierLine = default;
			while (true)
			{
				switch (num)
				{
				case 8:
				{
					PlotTreePictureItem plotTreePictureItem = m_SpawnedPictureNodes[num3];
					if (plotTreePictureItem == null)
					{
						plotTreePictureItem2 = plotTreePictureItem;
						num = 6;
					}
					else
					{
						plotTreePictureItem2 = plotTreePictureItem;
						num = 17;
					}
					break;
				}
				case 16:
					num2 = 0;
					goto IL_005f;
				case 10:
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00be;
				case 3:
					((GameObject)(go)).SetActive((((byte)(0))) != 0);
					goto IL_0176;
				case 1:
					num = ((num4 >= m_SpawnedTextNodes.Count) ? 0 : 7);
					break;
				case 7:
				{
					PlotTreeTextItem plotTreeTextItem2 = m_SpawnedTextNodes[num4];
					if (plotTreeTextItem2 == null)
					{
						plotTreeTextItem = plotTreeTextItem2;
						num = 11;
					}
					else
					{
						plotTreeTextItem = plotTreeTextItem2;
						num = 12;
					}
					break;
				}
				case 11:
					num = 14;
					break;
				case 4:
					if (num2 >= m_SpawnedLinks.Count)
					{
						return;
					}
					num = 15;
					break;
				case 9:
					uIBezierLine = ((GameObject)(go)).GetComponent<UIBezierLine>();
					if ((UnityEngine.Object)(uIBezierLine) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_01ad;
				case 0:
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00be;
				case 6:
					num = 10;
					break;
				case 14:
					num4 += 1;
					goto IL_0136;
				default:
					((PltoTreeView)(this)).RestoreContentAlpha();
					num4 = 0;
					goto IL_0136;
				case 12:
					((PlotTreeTextItem)(plotTreeTextItem)).SampleShowInitHide();
					goto case 11;
				case 15:
					go = m_SpawnedLinks[num2].go;
					if (!(UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0176;
				case 5:
					((UIBezierLine)(uIBezierLine)).SetReveal((1913848805));
					goto IL_01ad;
				case 17:
					((PlotTreePictureItem)(plotTreePictureItem2)).SampleShowInitHide();
					goto case 6;
				case 13:
					num = ((num3 < m_SpawnedPictureNodes.Count) ? 8 : 16);
					break;
				case 18:
					{
						num2 += 1;
						goto IL_005f;
					}
					IL_005f:
					num = 4;
					break;
					IL_0136:
					num = 1;
					break;
					IL_0176:
					num = 18;
					break;
					IL_01ad:
					num = 3;
					break;
					IL_00be:
					num = 13;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayDisappearAsync>d__38))]
		public unsafe ETTask PlayDisappearAsync()
		{
			<PlayDisappearAsync>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private CanvasGroup GetContentCanvasGroup()
		{
			int num = 2;
			CanvasGroup canvasGroup;
			RectTransform rectTransform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas) != (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					obj2 = null;
					goto IL_00c7;
				case 0:
					obj2 = ((PanZoomCanvas)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas)).Content;
					goto IL_00c7;
				case 3:
					canvasGroup = ((UnityEngine.Component)(rectTransform)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					canvasGroup = ((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).AddComponent<CanvasGroup>();
					break;
				case 1:
					{
						rectTransform = (RectTransform)obj;
						if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						return null;
					}
					IL_00c7:
					obj = obj2;
					num = 1;
					continue;
				}
				break;
			}
			return canvasGroup;
		}

		private void RestoreContentAlpha()
		{
			int num = 0;
			CanvasGroup canvasGroup = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CanvasGroup)(canvasGroup)).alpha = (1908845755);
					return;
				}
				canvasGroup = ((PltoTreeView)(this)).GetContentCanvasGroup();
				if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private CanvasGroup GetTreeRootCanvasGroup()
		{
			int num = 3;
			CanvasGroup canvasGroup;
			Transform transform = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = ((UnityEngine.Component)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas)).transform;
					goto IL_00c7;
				default:
					if ((UnityEngine.Object)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas) != (UnityEngine.Object)(null))
					{
						num = 1;
						continue;
					}
					obj2 = null;
					goto IL_00c7;
				case 4:
					canvasGroup = ((UnityEngine.Component)(transform)).GetComponent<CanvasGroup>();
					if ((UnityEngine.Object)(canvasGroup) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					canvasGroup = ((GameObject)(((UnityEngine.Component)(transform)).gameObject)).AddComponent<CanvasGroup>();
					break;
				case 2:
					{
						transform = (Transform)obj;
						if ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
						{
							return null;
						}
						num = 4;
						continue;
					}
					IL_00c7:
					obj = obj2;
					num = 2;
					continue;
				}
				break;
			}
			return canvasGroup;
		}

		private void HideTreeStructureRoot()
		{
			CanvasGroup canvasGroup = default;
						goto __obf_state_392_default;
			__obf_state_392_default:
				canvasGroup = ((PltoTreeView)(this)).GetTreeRootCanvasGroup();
				if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_392_2;
				}
				goto IL_0046;
			__obf_state_392_2:
				((CanvasGroup)(canvasGroup)).alpha = (1913848805);
				goto IL_0046;
			__obf_state_392_0:
				{
					((UIBase)(((PltoTreeViewBase)(this)).u_UIScaleItem)).SetActive((((byte)(0))) != 0);
					((UIBase)(((PltoTreeViewBase)(this)).u_UIItem_DropdownMenu)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
			IL_0046:
				goto __obf_state_392_0;


		}

		private void ShowTreeStructureRoot()
		{
			CanvasGroup canvasGroup = default;
						goto __obf_state_393_default;
			__obf_state_393_1:
				((CanvasGroup)(canvasGroup)).alpha = (1908845755);
				goto IL_001a;
			__obf_state_393_default:
				canvasGroup = ((PltoTreeView)(this)).GetTreeRootCanvasGroup();
				if ((UnityEngine.Object)(canvasGroup) != (UnityEngine.Object)(null))
				{
					goto __obf_state_393_1;
				}
				goto IL_001a;
			__obf_state_393_2:
				{
					((UIBase)(((PltoTreeViewBase)(this)).u_UIScaleItem)).SetActive((((byte)(1))) != 0);
					((UIBase)(((PltoTreeViewBase)(this)).u_UIItem_DropdownMenu)).SetActive((((byte)(1))) != 0);
					return;
				}
			IL_001a:
				goto __obf_state_393_2;


		}

		[AsyncStateMachine(typeof(<FadeContentAsync>d__44))]
		private unsafe ETTask FadeContentAsync(float from, float to, int durationMs)
		{
			<FadeContentAsync>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.from = from;
			obj.to = to;
			obj.durationMs = durationMs;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__45))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnPanZoomScaleChanged(float scale)
		{
			int num = 0;
			ScaleItem scaleItem = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = 2;
					continue;
				case 1:
					((ScaleItem)(scaleItem)).SetScalePercent((scale));
					goto case 3;
				case 2:
					((PltoTreeView)(this)).RefreshScaleButtons((scale));
					return;
				}
				ScaleItem scaleItem2 = ((PltoTreeViewBase)(this)).u_UIScaleItem;
				if (scaleItem2 == null)
				{
					scaleItem = scaleItem2;
					num = 3;
				}
				else
				{
					scaleItem = scaleItem2;
					num = 1;
				}
			}
		}

		public void RenderTree(VGame.Model.StoryTreeGraph graph, HashSet<int> unlockedIds, bool playAppear = true)
		{
			int num = 0;
			PlotTreeLayoutResult plotTreeLayoutResult = default;
			List<PlotTreeLinkInstance> list = default;
			int num2 = default;
			RectTransform rectTransform = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					Log.LogWarning((string)("[PltoTreeView] 剧情树无可显示节点"));
					return;
				case 5:
					Log.LogError((string)("[PltoTreeView] RenderTree 收到空剧情树数据"));
					return;
				case 2:
					plotTreeLayoutResult = PlotTreeLayoutBuilder.Build((VGame.Model.StoryTreeGraph)(graph), (HashSet<int>)(unlockedIds), (PlotTreeLayoutParams.Default));
					if (plotTreeLayoutResult.nodes != null)
					{
						num = 1;
						continue;
					}
					goto IL_00bc;
				case 1:
					if (plotTreeLayoutResult.nodes.Count != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00bc;
				case 3:
					{
						plotTreeLayoutResult.nodes.Sort(CompareLayoutPlayOrder);
						List<PlotNodeLayoutData>.Enumerator enumerator = plotTreeLayoutResult.nodes.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0120:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_010f;
										}
										num = 0;
										continue;
									}
									PlotNodeLayoutData current = enumerator.Current;
									((PltoTreeView)(this)).SpawnNode((current), (HashSet<int>)(unlockedIds));
									goto IL_0120;
									continue;
									end_IL_010f:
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
						num = 12;
						while (true)
						{
							object obj;
							switch (num)
							{
							default:
								if (!(UnityEngine.Object)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas) != (UnityEngine.Object)(null))
								{
									obj = null;
									goto IL_03cf;
								}
								num = 9;
								break;
							case 13:
								if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
								{
									num = 7;
									break;
								}
								goto IL_0338;
							case 9:
								obj = ((PanZoomCanvas)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas)).Content;
								goto IL_03cf;
							case 11:
								((GameObject)(list[num2].go)).SetActive((((byte)(0))) != 0);
								goto IL_0282;
							case 0:
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_01d7;
							case 5:
								((PltoTreeView)(this)).ResetViewport();
								num = (playAppear ? 6 : 3);
								break;
							case 10:
								rectTransform = (RectTransform)obj2;
								_firstNodeRect = PltoTreeView.FindFirstNodeRect((RectTransform)(rectTransform), (plotTreeLayoutResult));
								if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
								{
									num = 8;
									break;
								}
								goto IL_0338;
							case 4:
								m_SpawnedLinks.AddRange(list);
								goto IL_0338;
							case 8:
								list = PlotTreeLinkBuilder.Build((RectTransform)(rectTransform), (plotTreeLayoutResult), (m_LinkStyle));
								if (list != null)
								{
									num = 13;
									break;
								}
								goto IL_0338;
							case 2:
								num = ((num2 >= list.Count) ? 4 : 1);
								break;
							case 7:
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_01d7;
							case 6:
								((PltoTreeView)(this)).PlayAppearAnims((-2147483648));
								return;
							case 1:
								if ((UnityEngine.Object)(list[num2].go) != (UnityEngine.Object)(null))
								{
									num = 11;
									break;
								}
								goto IL_0282;
							case 3:
								{
									((PltoTreeView)(this)).PrepareMaskedForReplayAppear();
									return;
								}
								IL_0282:
								num = 0;
								break;
								IL_03cf:
								obj2 = obj;
								num = 10;
								break;
								IL_0338:
								num = 5;
								break;
								IL_01d7:
								num = 2;
								break;
							}
						}
					}
					IL_00bc:
					num = 4;
					continue;
				}
				((PltoTreeView)(this)).ShowTreeStructureRoot();
				((PltoTreeView)(this)).ClearNodes();
				if (graph != null)
				{
					if (unlockedIds == null)
					{
						unlockedIds = new HashSet<int>();
					}
					num = 2;
				}
				else
				{
					num = 5;
				}
			}
		}

		private static RectTransform FindFirstNodeRect(RectTransform content, PlotTreeLayoutResult layout)
		{
			int num = 1;
			int num2 = default;
			PlotNodeLayoutData plotNodeLayoutData2 = default;
			PlotNodeLayoutData plotNodeLayoutData = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0109;
				case 5:
					if (layout.nodes != null)
					{
						num = 4;
						break;
					}
					goto IL_0107;
				case 3:
					if (plotNodeLayoutData2.position.y > plotNodeLayoutData.position.y)
					{
						goto IL_00f0;
					}
					goto IL_0124;
				case 7:
					plotNodeLayoutData = layout.nodes[0];
					num2 = 1;
					goto IL_0109;
				default:
					if (!(UnityEngine.Object)(content) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0107;
				case 0:
					num = ((num2 < layout.nodes.Count) ? 9 : 2);
					break;
				case 6:
					if (plotNodeLayoutData2.storyLevel == plotNodeLayoutData.storyLevel)
					{
						num = 3;
						break;
					}
					goto IL_0124;
				case 9:
					plotNodeLayoutData2 = layout.nodes[num2];
					if (plotNodeLayoutData2.storyLevel >= plotNodeLayoutData.storyLevel)
					{
						num = 6;
						break;
					}
					goto IL_00f0;
				case 4:
					if (layout.nodes.Count != 0)
					{
						num = 7;
						break;
					}
					goto IL_0107;
				case 2:
					{
						return ((Transform)(content)).Find((string)($"Node_L{plotNodeLayoutData.storyLevel}_S{plotNodeLayoutData.storyId}")) as RectTransform;
					}
					IL_00f0:
					plotNodeLayoutData = plotNodeLayoutData2;
					goto IL_0124;
					IL_0124:
					num = 8;
					break;
					IL_0109:
					num = 0;
					break;
					IL_0107:
					return null;
				}
			}
		}

		[AsyncStateMachine(typeof(<LoadStoryTree>d__49))]
		private unsafe ETTask<VGame.Model.StoryTreeGraph> LoadStoryTree(int id)
		{
			<LoadStoryTree>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>.Create();
			obj.id = id;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<VGame.Model.StoryTreeGraph>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void SpawnNode(PlotNodeLayoutData layout, HashSet<int> unlockedIds)
		{
			int num = 8;
			PlotTreePictureItem plotTreePictureItem = default;
			PlotTreeNodeData plotTreeNodeData = default;
			PlotTreeNodeData plotTreeNodeData27 = default;
			PlotTreeNodeData plotTreeNodeData28 = default;
			object lockedTitle = default;
			CBasic cBasic = default;
			PlotTreeNodeData plotTreeNodeData25 = default;
			PlotTreeNodeData plotTreeNodeData23 = default;
			PlotTreeNodeData plotTreeNodeData9 = default;
			PlotTreeNodeData plotTreeNodeData7 = default;
			object lockedText = default;
			PlotTreeNodeData plotTreeNodeData31 = default;
			PlotTreeNodeData plotTreeNodeData32 = default;
			PlotTreeNodeData plotTreeNodeData55 = default;
			PlotTreeNodeData plotTreeNodeData54 = default;
			PlotTreeNodeData plotTreeNodeData20 = default;
			PlotTreeNodeData plotTreeNodeData19 = default;
			PlotTreeNodeData plotTreeNodeData34 = default;
			PlotTreeNodeData plotTreeNodeData36 = default;
			PlotTreeNodeData plotTreeNodeData42 = default;
			PlotTreeNodeData plotTreeNodeData44 = default;
			RectTransform rectTransform = default;
			object obj2 = default;
			PlotTreeTextItem plotTreeTextItem = default;
			PlotTreeNodeData plotTreeNodeData6 = default;
			PlotTreeNodeData plotTreeNodeData5 = default;
			PlotTreeNodeData plotTreeNodeData52 = default;
			PlotTreeNodeData plotTreeNodeData51 = default;
			object icon = default;
			PlotTreeNodeData plotTreeNodeData30 = default;
			PlotTreeNodeData plotTreeNodeData29 = default;
			int subscriptText = default;
			PlotTreeNodeData plotTreeNodeData48 = default;
			PlotTreeNodeData plotTreeNodeData49 = default;
			int storyTitle = default;
			PlotTreeNodeData plotTreeNodeData14 = default;
			PlotTreeNodeData plotTreeNodeData12 = default;
			PlotTreeNodeData plotTreeNodeData38 = default;
			PlotTreeNodeData plotTreeNodeData40 = default;
			int num5 = default;
			PlotTreeNodeData plotTreeNodeData16 = default;
			PlotTreeNodeData plotTreeNodeData18 = default;
			int num3 = default;
			PlotTreeNodeData plotTreeNodeData3 = default;
			PlotTreeNodeData plotTreeNodeData4 = default;
			int state = default;
			while (true)
			{
				PlotTreeNodeData plotTreeNodeData10;
				PlotTreeNodeData plotTreeNodeData8;
				string text;
				PlotTreeNodeData plotTreeNodeData56;
				PlotTreeNodeData plotTreeNodeData57;
				int num7;
				PlotTreeNodeData plotTreeNodeData45;
				PlotTreeNodeData plotTreeNodeData46;
				string text2;
				PlotTreeNodeData plotTreeNodeData33;
				PlotTreeNodeData plotTreeNodeData35;
				object obj3;
				PlotTreeNodeData plotTreeNodeData41;
				PlotTreeNodeData plotTreeNodeData43;
				int num6;
				object obj;
				PlotTreeNodeData plotTreeNodeData22;
				PlotTreeNodeData plotTreeNodeData24;
				int num4;
				PlotTreeNodeData plotTreeNodeData58;
				PlotTreeNodeData plotTreeNodeData59;
				int num8;
				PlotTreeNodeData plotTreeNodeData11;
				PlotTreeNodeData plotTreeNodeData13;
				int num2;
				switch (num)
				{
				case 19:
					((RectTransform)(plotTreePictureItem.OwnerRectTransform)).anchoredPosition = (layout.position);
					((UnityEngine.Object)(((UnityEngine.Component)(plotTreePictureItem.OwnerRectTransform)).gameObject)).name = (string)($"Node_L{layout.storyLevel}_S{layout.storyId}");
					((PlotTreePictureItem)(plotTreePictureItem)).UpdateData((PlotTreeNodeData)(plotTreeNodeData));
					((PlotTreePictureItem)(plotTreePictureItem)).SampleShowInitHide();
					m_SpawnedPictureNodes.Add(plotTreePictureItem);
					m_SpawnedPlayOrder.Add(new SpawnedPlayItem
					{
						UI = plotTreePictureItem,
						StoryLevel = layout.storyLevel,
						StoryId = layout.storyId
					});
					return;
				case 3:
				{
					PlotTreeNodeData plotTreeNodeData26 = plotTreeNodeData27;
					plotTreeNodeData28.LockedTitle = (string)lockedTitle;
					if (cBasic == null)
					{
						plotTreeNodeData25 = plotTreeNodeData26;
						plotTreeNodeData23 = plotTreeNodeData26;
						num = 33;
					}
					else
					{
						plotTreeNodeData25 = plotTreeNodeData26;
						plotTreeNodeData23 = plotTreeNodeData26;
						num = 31;
					}
					break;
				}
				case 12:
				{
					PlotTreeNodeData plotTreeNodeData21 = plotTreeNodeData9;
					plotTreeNodeData7.LockedText = (string)lockedText;
					plotTreeNodeData21.ClickAction = OnNodeClick;
					plotTreeNodeData = plotTreeNodeData21;
					num = ((!layout.isImportant) ? 25 : 32);
					break;
				}
				case 0:
					plotTreeNodeData10 = plotTreeNodeData31;
					plotTreeNodeData8 = plotTreeNodeData32;
					text = string.Empty;
					goto IL_0697;
				case 30:
					plotTreeNodeData56 = plotTreeNodeData55;
					plotTreeNodeData57 = plotTreeNodeData54;
					num7 = 0;
					goto IL_05cf;
				case 13:
					plotTreeNodeData45 = plotTreeNodeData20;
					plotTreeNodeData46 = plotTreeNodeData19;
					text2 = string.Empty;
					goto IL_0633;
				case 28:
					plotTreeNodeData33 = plotTreeNodeData34;
					plotTreeNodeData35 = plotTreeNodeData36;
					obj3 = ((CBasic)(cBasic)).Icon;
					goto IL_059d;
				case 21:
					plotTreeNodeData41 = plotTreeNodeData42;
					plotTreeNodeData43 = plotTreeNodeData44;
					num6 = 0;
					goto IL_0539;
				case 23:
					Log.Error((string)("[PltoTreeView] PanZoomCanvas / Content 未绑定"));
					return;
				case 1:
					rectTransform = (RectTransform)obj2;
					num = ((!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null)) ? 15 : 23);
					break;
				case 32:
					plotTreePictureItem = YIUIFactory.Instantiate<PlotTreePictureItem>((RectTransform)(rectTransform));
					if (plotTreePictureItem == null)
					{
						return;
					}
					num = 19;
					break;
				case 25:
					plotTreeTextItem = YIUIFactory.Instantiate<PlotTreeTextItem>((RectTransform)(rectTransform));
					if (plotTreeTextItem == null)
					{
						return;
					}
					num = 34;
					break;
				case 4:
					obj = ((PanZoomCanvas)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas)).Content;
					goto IL_050b;
				case 27:
				{
					PlotTreeNodeData plotTreeNodeData60 = new PlotTreeNodeData
					{
						StoryId = layout.storyId,
						StoryLevel = layout.storyLevel,
						IsImportant = layout.isImportant
					};
					if (cBasic == null)
					{
						plotTreeNodeData44 = plotTreeNodeData60;
						plotTreeNodeData42 = plotTreeNodeData60;
						num = 21;
					}
					else
					{
						plotTreeNodeData44 = plotTreeNodeData60;
						plotTreeNodeData42 = plotTreeNodeData60;
						num = 24;
					}
					break;
				}
				case 6:
					plotTreeNodeData56 = plotTreeNodeData55;
					plotTreeNodeData57 = plotTreeNodeData54;
					num7 = 1;
					goto IL_05cf;
				case 33:
					plotTreeNodeData22 = plotTreeNodeData23;
					plotTreeNodeData24 = plotTreeNodeData25;
					num4 = 0;
					goto IL_0665;
				case 5:
					plotTreeNodeData58 = plotTreeNodeData6;
					plotTreeNodeData59 = plotTreeNodeData5;
					num8 = 0;
					goto IL_0601;
				case 2:
					plotTreeNodeData58 = plotTreeNodeData6;
					plotTreeNodeData59 = plotTreeNodeData5;
					num8 = ((CBasic)(cBasic)).LockedTitle;
					goto IL_0601;
				case 10:
				{
					PlotTreeNodeData plotTreeNodeData53 = plotTreeNodeData52;
					plotTreeNodeData51.Icon = (string)icon;
					if (!((HashSet<int>)(unlockedIds)).Contains((layout.storyId)))
					{
						plotTreeNodeData54 = plotTreeNodeData53;
						plotTreeNodeData55 = plotTreeNodeData53;
						num = 30;
					}
					else
					{
						plotTreeNodeData54 = plotTreeNodeData53;
						plotTreeNodeData55 = plotTreeNodeData53;
						num = 6;
					}
					break;
				}
				case 9:
				{
					PlotTreeNodeData plotTreeNodeData50 = plotTreeNodeData30;
					plotTreeNodeData29.SubscriptText = subscriptText;
					if (cBasic == null)
					{
						plotTreeNodeData36 = plotTreeNodeData50;
						plotTreeNodeData34 = plotTreeNodeData50;
						num = 17;
					}
					else
					{
						plotTreeNodeData36 = plotTreeNodeData50;
						plotTreeNodeData34 = plotTreeNodeData50;
						num = 28;
					}
					break;
				}
				case 20:
				{
					PlotTreeNodeData plotTreeNodeData47 = plotTreeNodeData48;
					plotTreeNodeData49.StoryTitle = storyTitle;
					if (cBasic == null)
					{
						plotTreeNodeData14 = plotTreeNodeData47;
						plotTreeNodeData12 = plotTreeNodeData47;
						num = 11;
					}
					else
					{
						plotTreeNodeData14 = plotTreeNodeData47;
						plotTreeNodeData12 = plotTreeNodeData47;
						num = 22;
					}
					break;
				}
				case 24:
					plotTreeNodeData41 = plotTreeNodeData42;
					plotTreeNodeData43 = plotTreeNodeData44;
					num6 = ((CBasic)(cBasic)).StoryTitle;
					goto IL_0539;
				case 29:
					plotTreeNodeData45 = plotTreeNodeData20;
					plotTreeNodeData46 = plotTreeNodeData19;
					text2 = Lang.GetText((((CBasic)(cBasic)).LockedTitle), (((byte)(0))) != 0);
					goto IL_0633;
				case 18:
				{
					PlotTreeNodeData plotTreeNodeData37 = plotTreeNodeData38;
					PlotTreeNodeData plotTreeNodeData39 = plotTreeNodeData40;
					if (num5 <= 0)
					{
						plotTreeNodeData32 = plotTreeNodeData39;
						plotTreeNodeData31 = plotTreeNodeData37;
						num = 0;
					}
					else
					{
						plotTreeNodeData32 = plotTreeNodeData39;
						plotTreeNodeData31 = plotTreeNodeData37;
						num = 16;
					}
					break;
				}
				case 17:
					plotTreeNodeData33 = plotTreeNodeData34;
					plotTreeNodeData35 = plotTreeNodeData36;
					obj3 = null;
					goto IL_059d;
				case 16:
					plotTreeNodeData10 = plotTreeNodeData31;
					plotTreeNodeData8 = plotTreeNodeData32;
					text = Lang.GetText((((CBasic)(cBasic)).LockedText), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto IL_0697;
				case 11:
					plotTreeNodeData11 = plotTreeNodeData12;
					plotTreeNodeData13 = plotTreeNodeData14;
					num2 = 0;
					goto IL_056b;
				case 14:
					Log.LogWarning((string)("[PltoTreeView] TBBasic 缺少 storyId={0} 的配置，节点仍生成，文案走空"), (layout.storyId));
					goto IL_0366;
				case 15:
					cBasic = ((TBBasic)(((Tables)(CfgManager.tables)).TBBasic)).GetOrDefault((layout.storyId));
					if (cBasic == null)
					{
						num = 14;
						break;
					}
					goto IL_0366;
				default:
					if ((UnityEngine.Object)(((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					obj = null;
					goto IL_050b;
				case 31:
					plotTreeNodeData22 = plotTreeNodeData23;
					plotTreeNodeData24 = plotTreeNodeData25;
					num4 = ((CBasic)(cBasic)).LockedText;
					goto IL_0665;
				case 7:
				{
					PlotTreeNodeData plotTreeNodeData15 = plotTreeNodeData16;
					PlotTreeNodeData plotTreeNodeData17 = plotTreeNodeData18;
					if (num3 <= 0)
					{
						plotTreeNodeData19 = plotTreeNodeData17;
						plotTreeNodeData20 = plotTreeNodeData15;
						num = 13;
					}
					else
					{
						plotTreeNodeData19 = plotTreeNodeData17;
						plotTreeNodeData20 = plotTreeNodeData15;
						num = 29;
					}
					break;
				}
				case 22:
					plotTreeNodeData11 = plotTreeNodeData12;
					plotTreeNodeData13 = plotTreeNodeData14;
					num2 = ((CBasic)(cBasic)).SubscriptTextID;
					goto IL_056b;
				case 26:
				{
					PlotTreeNodeData plotTreeNodeData2 = plotTreeNodeData3;
					plotTreeNodeData4.State = (EPlotNodeState)state;
					if (cBasic == null)
					{
						plotTreeNodeData5 = plotTreeNodeData2;
						plotTreeNodeData6 = plotTreeNodeData2;
						num = 5;
					}
					else
					{
						plotTreeNodeData5 = plotTreeNodeData2;
						plotTreeNodeData6 = plotTreeNodeData2;
						num = 2;
					}
					break;
				}
				case 34:
					{
						((RectTransform)(plotTreeTextItem.OwnerRectTransform)).anchoredPosition = (layout.position);
						((UnityEngine.Object)(((UnityEngine.Component)(plotTreeTextItem.OwnerRectTransform)).gameObject)).name = (string)($"Node_L{layout.storyLevel}_S{layout.storyId}");
						((PlotTreeTextItem)(plotTreeTextItem)).UpdateData((PlotTreeNodeData)(plotTreeNodeData));
						((PlotTreeTextItem)(plotTreeTextItem)).SampleShowInitHide();
						m_SpawnedTextNodes.Add(plotTreeTextItem);
						m_SpawnedPlayOrder.Add(new SpawnedPlayItem
						{
							UI = plotTreeTextItem,
							StoryLevel = layout.storyLevel,
							StoryId = layout.storyId
						});
						return;
					}
					IL_0697:
					lockedText = text;
					plotTreeNodeData7 = plotTreeNodeData8;
					plotTreeNodeData9 = plotTreeNodeData10;
					num = 12;
					break;
					IL_0366:
					num = 27;
					break;
					IL_056b:
					subscriptText = num2;
					plotTreeNodeData29 = plotTreeNodeData13;
					plotTreeNodeData30 = plotTreeNodeData11;
					num = 9;
					break;
					IL_0539:
					storyTitle = num6;
					plotTreeNodeData49 = plotTreeNodeData43;
					plotTreeNodeData48 = plotTreeNodeData41;
					num = 20;
					break;
					IL_059d:
					icon = obj3;
					plotTreeNodeData51 = plotTreeNodeData35;
					plotTreeNodeData52 = plotTreeNodeData33;
					num = 10;
					break;
					IL_0633:
					lockedTitle = text2;
					plotTreeNodeData28 = plotTreeNodeData46;
					plotTreeNodeData27 = plotTreeNodeData45;
					num = 3;
					break;
					IL_0601:
					num3 = num8;
					plotTreeNodeData18 = plotTreeNodeData59;
					plotTreeNodeData16 = plotTreeNodeData58;
					num = 7;
					break;
					IL_0665:
					num5 = num4;
					plotTreeNodeData40 = plotTreeNodeData24;
					plotTreeNodeData38 = plotTreeNodeData22;
					num = 18;
					break;
					IL_05cf:
					state = num7;
					plotTreeNodeData4 = plotTreeNodeData57;
					plotTreeNodeData3 = plotTreeNodeData56;
					num = 26;
					break;
					IL_050b:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		private static int ComparePlayOrder(SpawnedPlayItem a, SpawnedPlayItem b)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = a.StoryLevel.CompareTo(b.StoryLevel);
					if (num2 == 0)
					{
						break;
					}
					return num2;
				}
				case 0:
					return a.StoryId.CompareTo(b.StoryId);
				}
				num = 0;
			}
		}

		private static int CompareLayoutPlayOrder(PlotNodeLayoutData a, PlotNodeLayoutData b)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
				{
					int num2 = a.storyLevel.CompareTo(b.storyLevel);
					if (num2 == 0)
					{
						break;
					}
					return num2;
				}
				case 0:
					return a.storyId.CompareTo(b.storyId);
				}
				num = 0;
			}
		}

		private void PlayAppearAnims(int startLevel = int.MinValue)
		{
			int num = 0;
			int num13 = default;
			int num9 = default;
			bool flag = default;
			List<PlotTreeLinkInstance> value3 = default;
			PlotTreeLinkInstance item = default;
			Dictionary<int, List<PlotTreeLinkInstance>> dictionary = default;
			Comparison<PlotTreeLinkInstance> comparison2 = default;
			List<PlotTreeLinkInstance> list2 = default;
			int num2 = default;
			int num10 = default;
			UIBase uI = default;
			SpawnedPlayItem spawnedPlayItem2 = default;
			PlotTreeTextItem plotTreeTextItem = default;
			HashSet<GameObject> hashSet = default;
			Dictionary<int, int> dictionary2 = default;
			int num3 = default;
			int num7 = default;
			int num11 = default;
			GameObject go2 = default;
			int storyLevel = default;
			List<PlotTreeLinkInstance> value2 = default;
			int num12 = default;
			int num8 = default;
			int num5 = default;
			int num4 = default;
			UIBezierLine uIBezierLine2 = default;
			int num6 = default;
			PlotTreePictureItem plotTreePictureItem = default;
			int value = default;
			UIBezierLine uIBezierLine = default;
			SpawnedPlayItem spawnedPlayItem = default;
			GameObject go = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num13 += 1;
					goto IL_0196;
				default:
					num9 = (_appearPlaybackVersion += 1);
					flag = ((startLevel == -2147483648) ? 1 : 0) == 0;
					num = (flag ? 2 : 9);
					break;
				case 6:
					value3.Add(item);
					goto IL_010a;
				case 9:
					((PltoTreeView)(this)).PrepareHiddenForAppear();
					goto IL_0051;
				case 5:
					value3 = new List<PlotTreeLinkInstance>();
					dictionary[item.fromStoryId] = value3;
					goto IL_018a;
				case 7:
					item = m_SpawnedLinks[num13];
					if (!(UnityEngine.Object)(item.go) == (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_010a;
				case 1:
					if (!dictionary.TryGetValue(item.fromStoryId, out value3))
					{
						num = 5;
						break;
					}
					goto IL_018a;
				case 8:
					num = ((num13 < m_SpawnedLinks.Count) ? 7 : 3);
					break;
				case 4:
					m_SpawnedPlayOrder.Sort(ComparePlayOrder);
					dictionary = new Dictionary<int, List<PlotTreeLinkInstance>>();
					num13 = 0;
					goto IL_0196;
				case 2:
					((PltoTreeView)(this)).RestoreContentAlpha();
					goto IL_0051;
				case 3:
					{
						Dictionary<int, List<PlotTreeLinkInstance>>.Enumerator enumerator = dictionary.GetEnumerator();
						try
						{
							while (true)
							{
								IL_01ff:
								num = 1;
								while (true)
								{
									List<PlotTreeLinkInstance> list;
									Comparison<PlotTreeLinkInstance> comparison;
									switch (num)
									{
									case 1:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										goto end_IL_01db;
									case 2:
										goto IL_0213;
									default:
										list = enumerator.Current.Value;
										comparison = <>c.<>9__53_0;
										if (comparison == null)
										{
											comparison2 = comparison;
											list2 = list;
											num = 0;
											continue;
										}
										break;
									case 0:
										list = list2;
										comparison = (<>c.<>9__53_0 = (PlotTreeLinkInstance a, PlotTreeLinkInstance b) => a.toStoryId.CompareTo(b.toStoryId));
										break;
									}
									comparison2 = comparison;
									list2 = list;
									num = 2;
									continue;
									IL_0213:
									list2.Sort(comparison2);
									goto IL_01ff;
									continue;
									end_IL_01db:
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
						num = 17;
						while (true)
						{
							switch (num)
							{
							case 33:
								num2 += 1;
								goto IL_0738;
							case 42:
								num10 += ExprUtility.Xor((-2097817526), (-2097817525));
								goto IL_0615;
							case 34:
								uI = spawnedPlayItem2.UI;
								plotTreeTextItem = uI as PlotTreeTextItem;
								num = ((plotTreeTextItem == null) ? 19 : 36);
								break;
							default:
								hashSet = new HashSet<GameObject>();
								dictionary2 = new Dictionary<int, int>(m_SpawnedPlayOrder.Count);
								num3 = 0;
								goto IL_07f8;
							case 32:
								num7 = 0;
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_03b9;
							case 28:
								if (num10 >= m_SpawnedLinks.Count)
								{
									goto IL_0aee;
								}
								num = 6;
								break;
							case 36:
								((PlotTreeTextItem)(plotTreeTextItem)).SampleShowInitHide();
								goto IL_0804;
							case 45:
								if (num2 < m_SpawnedPlayOrder.Count)
								{
									num = 9;
									break;
								}
								goto IL_03fe;
							case 14:
								num11 = 0;
								goto IL_0987;
							case 4:
								((GameObject)(go2)).SetActive((((byte)(0))) != 0);
								goto IL_04d3;
							case 9:
								if (m_SpawnedPlayOrder[num2].StoryLevel != storyLevel)
								{
									goto IL_03fe;
								}
								num = 24;
								break;
							case 11:
								num = ((num2 < m_SpawnedPlayOrder.Count) ? 49 : 1);
								break;
							case 22:
								if (num3 >= m_SpawnedPlayOrder.Count)
								{
									if (flag)
									{
										num = 29;
										break;
									}
									goto IL_0aee;
								}
								num = 15;
								break;
							case 13:
								if (num11 < value2.Count)
								{
									num = 38;
									break;
								}
								goto IL_0635;
							case 49:
								storyLevel = m_SpawnedPlayOrder[num2].StoryLevel;
								num12 = num2;
								goto IL_0738;
							case 38:
								((ETTask)(((PltoTreeView)(this)).GrowLink((GameObject)(value2[num11].go), (num8), (5), (num9)))).Coroutine();
								((HashSet<GameObject>)(hashSet)).Add((GameObject)(value2[num11].go));
								num11 += 1;
								goto IL_0987;
							case 8:
								num = ((num5 < m_SpawnedPlayOrder.Count) ? 25 : 5);
								break;
							case 27:
								num = ((spawnedPlayItem2.StoryLevel >= startLevel) ? 34 : 2);
								break;
							case 10:
								if (dictionary.TryGetValue(m_SpawnedPlayOrder[num4].StoryId, out value2))
								{
									num = 18;
									break;
								}
								goto IL_0635;
							case 39:
								((UIBezierLine)(uIBezierLine2)).SetReveal((1913848805));
								goto IL_038c;
							case 6:
								go2 = m_SpawnedLinks[num10].go;
								if (!(UnityEngine.Object)(go2) == (UnityEngine.Object)(null))
								{
									num = 35;
									break;
								}
								goto IL_04d3;
							case 23:
								uIBezierLine2 = ((GameObject)(go2)).GetComponent<UIBezierLine>();
								if ((UnityEngine.Object)(uIBezierLine2) != (UnityEngine.Object)(null))
								{
									num = 39;
									break;
								}
								goto IL_038c;
							case 29:
								num5 = 0;
								goto IL_07ec;
							case 47:
								num8 = num7 + 5;
								num4 = num12;
								goto IL_08bb;
							case 3:
								if (num6 < m_SpawnedLinks.Count)
								{
									num = 46;
									break;
								}
								return;
							case 40:
								num6 += 1;
								goto IL_08af;
							case 18:
								if (value2.Count != 0)
								{
									num = 14;
									break;
								}
								goto IL_0635;
							case 7:
								num = ((num4 >= num2) ? 48 : 10);
								break;
							case 19:
								plotTreePictureItem = uI as PlotTreePictureItem;
								if (plotTreePictureItem == null)
								{
									goto IL_0804;
								}
								num = 12;
								break;
							case 20:
								num5 = ExprUtility.Add((num5), (1));
								goto IL_07ec;
							case 2:
								PltoTreeView.ForceShowFinalState((UIBase)(spawnedPlayItem2.UI));
								goto IL_0804;
							case 35:
								if (dictionary2.TryGetValue(m_SpawnedLinks[num10].fromStoryId, out value))
								{
									num = 37;
									break;
								}
								goto IL_085f;
							case 31:
								uIBezierLine = ((GameObject)(go2)).GetComponent<UIBezierLine>();
								if ((UnityEngine.Object)(uIBezierLine) != (UnityEngine.Object)(null))
								{
									num = 43;
									break;
								}
								goto IL_0840;
							case 5:
								num10 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0615;
							case 44:
								if (storyLevel >= startLevel)
								{
									goto IL_0749;
								}
								goto IL_0a22;
							case 15:
							{
								SpawnedPlayItem spawnedPlayItem3 = m_SpawnedPlayOrder[num3];
								dictionary2[spawnedPlayItem3.StoryId] = spawnedPlayItem3.StoryLevel;
								num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_07f8;
							}
							case 16:
								((ETTask)(((PltoTreeView)(this)).PlayNodeShowWithVersion((UIBase)(spawnedPlayItem.UI), (num7), (num9)))).Coroutine();
								goto IL_0a22;
							case 1:
								num6 = 0;
								goto IL_08af;
							case 21:
								((ETTask)(((PltoTreeView)(this)).GrowLink((GameObject)(go), (num7), (5), (num9)))).Coroutine();
								goto IL_0768;
							case 37:
								if (value < startLevel)
								{
									num = 31;
									break;
								}
								goto IL_085f;
							case 43:
								((UIBezierLine)(uIBezierLine)).SetReveal((1908845755));
								goto IL_0840;
							case 30:
								((GameObject)(go2)).SetActive((((byte)(1))) != 0);
								((HashSet<GameObject>)(hashSet)).Add((GameObject)(go2));
								goto IL_04d3;
							case 48:
								num7 = num8 + 5;
								goto IL_03b9;
							case 46:
								go = m_SpawnedLinks[num6].go;
								if (!(UnityEngine.Object)(go) == (UnityEngine.Object)(null))
								{
									num = 0;
									break;
								}
								goto IL_0768;
							case 26:
								if (storyLevel < startLevel)
								{
									goto IL_03b9;
								}
								goto IL_08e2;
							case 25:
								spawnedPlayItem2 = m_SpawnedPlayOrder[num5];
								if (spawnedPlayItem2.UI != null)
								{
									num = 27;
									break;
								}
								goto IL_0804;
							case 41:
								num4 = ExprUtility.Add((num4), (1));
								goto IL_08bb;
							case 0:
								if (!((HashSet<GameObject>)(hashSet)).Contains((GameObject)(go)))
								{
									num = 21;
									break;
								}
								goto IL_0768;
							case 12:
								((PlotTreePictureItem)(plotTreePictureItem)).SampleShowInitHide();
								goto IL_0804;
							case 24:
								{
									spawnedPlayItem = m_SpawnedPlayOrder[num2];
									if (spawnedPlayItem.UI != null)
									{
										if (flag)
										{
											num = 44;
											break;
										}
										goto IL_0749;
									}
									goto IL_0a22;
								}
								IL_03b9:
								num = 11;
								break;
								IL_07f8:
								num = 22;
								break;
								IL_0768:
								num = 40;
								break;
								IL_0749:
								num = 16;
								break;
								IL_0a22:
								num = 33;
								break;
								IL_0840:
								num = 30;
								break;
								IL_085f:
								num = 23;
								break;
								IL_04d3:
								num = 42;
								break;
								IL_0987:
								num = 13;
								break;
								IL_08af:
								num = 3;
								break;
								IL_0738:
								num = 45;
								break;
								IL_08bb:
								num = 7;
								break;
								IL_07ec:
								num = 8;
								break;
								IL_03fe:
								if (flag)
								{
									num = 26;
									break;
								}
								goto IL_08e2;
								IL_038c:
								num = 4;
								break;
								IL_08e2:
								num = 47;
								break;
								IL_0804:
								num = 20;
								break;
								IL_0aee:
								num = 32;
								break;
								IL_0635:
								num = 41;
								break;
								IL_0615:
								num = 28;
								break;
							}
						}
					}
					IL_0051:
					num = 4;
					break;
					IL_010a:
					num = 10;
					break;
					IL_0196:
					num = 8;
					break;
					IL_018a:
					num = 6;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayNodeShowWithVersion>d__54))]
		private unsafe ETTask PlayNodeShowWithVersion(UIBase ui, int delayFrame, int version)
		{
			<PlayNodeShowWithVersion>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.ui = ui;
			obj.delayFrame = delayFrame;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void ForceShowFinalState(UIBase ui)
		{
			int num = 0;
			PlotTreePictureItem plotTreePictureItem = default;
			PlotTreeTextItem plotTreeTextItem = default;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((PlotTreePictureItem)(plotTreePictureItem)).SampleShowFinal();
					return;
				default:
					plotTreeTextItem = ui as PlotTreeTextItem;
					num = ((plotTreeTextItem == null) ? 4 : 2);
					break;
				case 6:
				{
					GameObject ownerGameObject = ui.OwnerGameObject;
					if ((object)ownerGameObject == null)
					{
						gameObject = ownerGameObject;
						num = 5;
					}
					else
					{
						gameObject = ownerGameObject;
						num = 3;
					}
					break;
				}
				case 4:
					plotTreePictureItem = ui as PlotTreePictureItem;
					num = ((plotTreePictureItem == null) ? 6 : 1);
					break;
				case 5:
					return;
				case 2:
					((PlotTreeTextItem)(plotTreeTextItem)).SampleShowFinal();
					return;
				case 3:
					((GameObject)(gameObject)).SetActive((((byte)(1))) != 0);
					return;
				}
			}
		}

		private void OnContentMoveStateChanged(bool isMoving)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PltoTreeView)(this)).HasCachedContent && isMoving)
					{
						break;
					}
					return;
				case 1:
					((PltoTreeView)(this)).CancelCurrentAppearPlayback();
					((PltoTreeView)(this)).ShowAllFinalStateForPan();
					return;
				}
				num = 1;
			}
		}

		private void ShowAllFinalStateForPan()
		{
			int num = 7;
			int num2 = default;
			GameObject go = default;
			UIBezierLine uIBezierLine = default;
			int num3 = default;
			SpawnedPlayItem spawnedPlayItem = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 1;
					break;
				case 8:
					((GameObject)(go)).SetActive((((byte)(1))) != 0);
					goto IL_0080;
				case 1:
					uIBezierLine = ((GameObject)(go)).GetComponent<UIBezierLine>();
					if ((UnityEngine.Object)(uIBezierLine) != (UnityEngine.Object)(null))
					{
						num = 4;
						continue;
					}
					goto IL_0171;
				case 2:
					if (num2 < m_SpawnedLinks.Count)
					{
						num = 0;
						continue;
					}
					return;
				default:
					((PltoTreeView)(this)).ShowTreeStructureRoot();
					((PltoTreeView)(this)).RestoreContentAlpha();
					num3 = 0;
					goto IL_00f3;
				case 5:
					num = ((num3 < m_SpawnedPlayOrder.Count) ? 11 : 9);
					continue;
				case 6:
					PltoTreeView.StopShowAnim((UIBase)(spawnedPlayItem.UI));
					PltoTreeView.ForceShowFinalState((UIBase)(spawnedPlayItem.UI));
					goto IL_0189;
				case 4:
					((UIBezierLine)(uIBezierLine)).SetReveal((1908845755));
					goto IL_0171;
				case 10:
					num3 += 1;
					goto IL_00f3;
				case 9:
					num2 = 0;
					break;
				case 11:
					spawnedPlayItem = m_SpawnedPlayOrder[num3];
					if (spawnedPlayItem.UI != null)
					{
						num = 6;
						continue;
					}
					goto IL_0189;
				case 0:
					{
						go = m_SpawnedLinks[num2].go;
						if (!(UnityEngine.Object)(go) == (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						goto IL_0080;
					}
					IL_0189:
					num = 10;
					continue;
					IL_0171:
					num = 8;
					continue;
					IL_00f3:
					num = 5;
					continue;
					IL_0080:
					num = 3;
					continue;
				}
				num = 2;
			}
		}

		private void CancelCurrentAppearPlayback()
		{
			_appearPlaybackVersion += ExprUtility.Xor((-2097817526), (-2097817525));
		}

		private static void StopShowAnim(UIBase ui)
		{
			int num = 3;
			PlotTreeTextItem plotTreeTextItem = default;
			PlotTreePictureItem plotTreePictureItem = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((PlotTreeTextItem)(plotTreeTextItem)).StopShowAnim();
					return;
				default:
					plotTreeTextItem = ui as PlotTreeTextItem;
					num = ((plotTreeTextItem != null) ? 2 : 0);
					break;
				case 0:
					plotTreePictureItem = ui as PlotTreePictureItem;
					if (plotTreePictureItem != null)
					{
						num = 1;
						break;
					}
					return;
				case 1:
					((PlotTreePictureItem)(plotTreePictureItem)).StopShowAnim();
					return;
				}
			}
		}

		private unsafe void RecordReplayStartLevelFromViewport()
		{
			int num = 20;
			int num3 = default;
			int storyLevel = default;
			int num4 = default;
			SpawnedPlayItem spawnedPlayItem = default;
			UIBase uIBase = default;
			int num6 = default;
			RectTransform rectTransform = default;
			object obj = default;
			PanZoomCanvas panZoomCanvas = default;
			RectTransform rectTransform2 = default;
			object obj4 = default;
			float num2 = default;
			object obj5 = default;
			while (true)
			{
				object obj6;
				object obj2;
				object obj3;
				switch (num)
				{
				case 7:
					num = ((num3 < m_SpawnedPlayOrder.Count) ? 6 : 3);
					break;
				case 1:
					if (storyLevel < num4)
					{
						num4 = storyLevel;
					}
					goto IL_0120;
				case 6:
				{
					spawnedPlayItem = m_SpawnedPlayOrder[num3];
					UIBase uI = spawnedPlayItem.UI;
					if (uI == null)
					{
						uIBase = uI;
						num = 15;
					}
					else
					{
						uIBase = uI;
						num = 13;
					}
					break;
				}
				case 0:
					_replayStartLevel = num6;
					return;
				case 8:
					storyLevel = spawnedPlayItem.StoryLevel;
					if (storyLevel > num6)
					{
						num6 = storyLevel;
					}
					num = 4;
					break;
				case 21:
					_replayStartLevel = num4;
					return;
				case 13:
					obj6 = uIBase.OwnerRectTransform;
					goto IL_03aa;
				case 11:
					rectTransform = (RectTransform)obj;
					if (!(UnityEngine.Object)(panZoomCanvas) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_0380;
					}
					num = 17;
					break;
				case 14:
					if (!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 10:
					num3 += 1;
					goto IL_0144;
				case 17:
					obj2 = ((UnityEngine.Component)(panZoomCanvas)).GetComponent<RectTransform>();
					goto IL_0380;
				case 19:
					if (num6 != -2147483648)
					{
						num = 0;
						break;
					}
					return;
				case 16:
					rectTransform2 = (RectTransform)obj4;
					if (!(UnityEngine.Object)(panZoomCanvas) == (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					return;
				default:
					_replayStartLevel = -2147483648;
					panZoomCanvas = ((PltoTreeViewBase)(this)).u_ComPanZoomCanvasPanZoomCanvas;
					if ((object)panZoomCanvas != null)
					{
						num = 12;
						break;
					}
					obj3 = null;
					goto IL_0372;
				case 18:
				{
					float num5 = Mathf.Max((240918158), (((PanZoomCanvas)(panZoomCanvas)).CurrentScale));
					Rect rect = ((RectTransform)(rectTransform2)).rect;
					num2 = ((0f - ((Rect*)((nint)(&rect)))->width) * 1671585825 - ((Transform)(rectTransform)).localPosition.x) / num5;
					num4 = 2147483647;
					num6 = -2147483648;
					num3 = 0;
					goto IL_0144;
				}
				case 15:
					obj6 = null;
					goto IL_03aa;
				case 3:
					num = ((num4 != ExprUtility.Multiply((1818923289), (1456587991))) ? 21 : 19);
					break;
				case 2:
					if (!(UnityEngine.Object)(obj5) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					goto IL_0120;
				case 5:
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 14;
						break;
					}
					return;
				case 12:
					obj3 = ((PanZoomCanvas)(panZoomCanvas)).Content;
					goto IL_0372;
				case 9:
					if (m_SpawnedPlayOrder.Count == 0)
					{
						return;
					}
					num = 18;
					break;
				case 4:
					{
						if (((RectTransform)(spawnedPlayItem.UI.OwnerRectTransform)).anchoredPosition.x >= num2 - 1908845755)
						{
							num = 1;
							break;
						}
						goto IL_0120;
					}
					IL_0380:
					obj4 = obj2;
					num = 16;
					break;
					IL_03aa:
					obj5 = obj6;
					num = 2;
					break;
					IL_0372:
					obj = obj3;
					num = 11;
					break;
					IL_0120:
					num = 10;
					break;
					IL_0144:
					num = 7;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<GrowLink>d__61))]
		private unsafe ETTask GrowLink(GameObject go, int delayFrame, int growFrame, int version)
		{
			<GrowLink>d__61 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.go = go;
			obj.delayFrame = delayFrame;
			obj.growFrame = growFrame;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnNodeClick(PlotTreeNodeData data)
		{
			if (data == null)
			{
				return;
			}
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((PltoTreeView)(this)).OpenPlotInfoPopUp((PlotTreeNodeData)(data), (PlotInfoPopUpViewBase.ETwomodes)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
					return;
				case 1:
					((ETTask)(((PltoTreeView)(this)).OpenPopUpInfoMix((PlotTreeNodeData)(data)))).Coroutine();
					return;
				case 4:
					num = (data.IsImportant ? 1 : 6);
					break;
				case 2:
					((PltoTreeView)(this)).SubmitClickRecapItemOss((data.StoryId));
					num = ((((TBBranch)(((Tables)(CfgManager.tables)).TBBranch)).GetOrDefault((data.StoryId)) != null) ? 0 : 4);
					break;
				case 3:
					((ETTask)(((PltoTreeView)(this)).OpenUnlockPopup((string)(data.LockedTitle), (string)(data.LockedText)))).Coroutine();
					return;
				default:
					num = ((data.State != EPlotNodeState.Locked) ? 2 : 3);
					break;
				case 6:
					((ETTask)(((PltoTreeView)(this)).OpenPlotInfoPopUp((PlotTreeNodeData)(data), (PlotInfoPopUpViewBase.ETwomodes)(ExprUtility.Xor((-2097817526), (-2097817525)))))).Coroutine();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<OpenUnlockPopup>d__63))]
		private unsafe ETTask OpenUnlockPopup(string title, string content)
		{
			<OpenUnlockPopup>d__63 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.title = title;
			obj.content = content;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenPopUpInfoMix>d__64))]
		private unsafe ETTask OpenPopUpInfoMix(PlotTreeNodeData data)
		{
			<OpenPopUpInfoMix>d__64 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenPlotInfoPopUp>d__65))]
		private unsafe ETTask OpenPlotInfoPopUp(PlotTreeNodeData data, PlotInfoPopUpViewBase.ETwomodes mode)
		{
			<OpenPlotInfoPopUp>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ClearNodes()
		{
			switch (0)
			{
			}
			_firstNodeRect = null;
			List<PlotTreeTextItem>.Enumerator enumerator = m_SpawnedTextNodes.GetEnumerator();
			try
			{
				PlotTreeTextItem plotTreeTextItem = default;
				object obj2 = default;
				while (true)
				{
					IL_0078:
					int num = 4;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 4:
							if (!enumerator.MoveNext())
							{
								goto end_IL_0035;
							}
							num = 0;
							continue;
						case 1:
							goto IL_005c;
						case 2:
							obj = null;
							break;
						default:
						{
							PlotTreeTextItem current = enumerator.Current;
							if (current == null)
							{
								plotTreeTextItem = current;
								num = 2;
							}
							else
							{
								plotTreeTextItem = current;
								num = 3;
							}
							continue;
						}
						case 3:
							obj = plotTreeTextItem.OwnerGameObject;
							break;
						}
						obj2 = obj;
						num = 1;
						continue;
						IL_005c:
						PltoTreeView.DetachAndDestroy((GameObject)(obj2));
						goto IL_0078;
						continue;
						end_IL_0035:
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
			switch (0)
			{
			}
			m_SpawnedTextNodes.Clear();
			List<PlotTreePictureItem>.Enumerator enumerator2 = m_SpawnedPictureNodes.GetEnumerator();
			try
			{
				PlotTreePictureItem plotTreePictureItem = default;
				object obj4 = default;
				while (true)
				{
					IL_013c:
					int num = 2;
					while (true)
					{
						object obj3;
						switch (num)
						{
						case 2:
							if (enumerator2.MoveNext())
							{
								num = 4;
								continue;
							}
							goto end_IL_0118;
						case 1:
							obj3 = null;
							break;
						case 0:
							obj3 = plotTreePictureItem.OwnerGameObject;
							break;
						case 3:
							goto IL_015e;
						default:
						{
							PlotTreePictureItem current2 = enumerator2.Current;
							if (current2 == null)
							{
								plotTreePictureItem = current2;
								num = 1;
							}
							else
							{
								plotTreePictureItem = current2;
								num = 0;
							}
							continue;
						}
						}
						obj4 = obj3;
						num = 3;
						continue;
						IL_015e:
						PltoTreeView.DetachAndDestroy((GameObject)(obj4));
						goto IL_013c;
						continue;
						end_IL_0118:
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
			switch (0)
			{
			}
			m_SpawnedPictureNodes.Clear();
			m_SpawnedPlayOrder.Clear();
			List<PlotTreeLinkInstance>.Enumerator enumerator3 = m_SpawnedLinks.GetEnumerator();
			try
			{
				while (true)
				{
					IL_021e:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator3.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_0206;
						}
						PltoTreeView.DetachAndDestroy((GameObject)(enumerator3.Current.go));
						goto IL_021e;
						continue;
						end_IL_0206:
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
					((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			m_SpawnedLinks.Clear();
		}

		private static void DetachAndDestroy(GameObject go)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(go) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((GameObject)(go)).SetActive((((byte)(0))) != 0);
					((Transform)(((GameObject)(go)).transform)).SetParent((Transform)(null), (((byte)(0))) != 0);
					UnityEngine.Object.Destroy((UnityEngine.Object)(go));
					return;
				}
				num = 0;
			}
		}

		private void SubmitClickRecapItemOss(int storyId)
		{
			int num = 1;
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
				case 0:
					((PlotRecapComponent)(plotRecapComponent)).SubmitClickRecapItemOss((storyId));
					return;
				}
				num = 0;
			}
		}
	}
}
