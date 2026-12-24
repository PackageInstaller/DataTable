namespace VGame.YIUI.NewbieGuideFacePopStyle
{
	[PanelEvent]
	public sealed class NewbieGuideFacePopStylePanel : NewbieGuideFacePopStylePanelBase, IYIUIOpen<NewbieGuideFacePopStyleData>, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <>c__DisplayClass14_0
		{
			public List<string> imageList;

			public HashSet<string> atlases;
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AfterOpen>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 4);
					int num3 = default;
					ETTask eTTask = default;
					List<ETTask> list = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num3 = ((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).GetBgMaskDelayMs();
							if (num3 > 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_025e;
						case 7:
							if ((UnityEngine.Object)(((NewbieGuideFacePopStylePanelBase)(newbieGuideFacePopStylePanel)).u_ComNode_TutorialCultivationTipsRectTransform) != (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							goto IL_025e;
						default:
							if (num != (1))
							{
								num2 = 1;
								continue;
							}
							break;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((num3), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00d6;
						case 6:
							((ETTask)(eTTask)).GetResult();
							((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(newbieGuideFacePopStylePanel)).u_ComNode_TutorialCultivationTipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							goto IL_025e;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00d6;
						case 0:
							{
								((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(newbieGuideFacePopStylePanel)).u_ComNode_TutorialCultivationTipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
								((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30017), (HashSet<ulong>)(null), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (GameObject)(null), (-1));
								<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
								break;
							}
							IL_025e:
							num2 = 0;
							continue;
							IL_00d6:
							num2 = 6;
							continue;
						}
						break;
					}
					try
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_031e;
							case 4:
								list.Add(((Animator)(((NewbieGuideFacePopStylePanelBase)(newbieGuideFacePopStylePanel)).u_ComNewbieGuideFacePopStylePanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0));
								list.Add(((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).PlayShowAnimForIndex((newbieGuideFacePopStylePanel._selectedIndex)));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_031e;
							default:
								num2 = ((num != (1)) ? 4 : 3);
								continue;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_031e:
								num2 = 1;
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
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__tasks>5__2 = default;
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
		private struct <OnCloseTween>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0151;
							default:
								list.Add(((Animator)(((NewbieGuideFacePopStylePanelBase)(newbieGuideFacePopStylePanel)).u_ComNewbieGuideFacePopStylePanelAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (0), (((byte)(0))) != 0));
								list.Add(((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).PlayHideAnimForIndex((newbieGuideFacePopStylePanel._selectedIndex)));
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0151;
							case 0:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0151:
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
									goto IL_01ed;
								}
								break;
							case 1:
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01ed:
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
					<__tasks>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__tasks>5__2 = default;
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
		private struct <OnEventCloseAction>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (newbieGuideFacePopStylePanel._guideResultSent)
							{
								goto end_IL_0034;
							}
							num2 = 3;
							continue;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (newbieGuideFacePopStylePanel._switchBusy)
							{
								goto end_IL_0034;
							}
							num2 = 4;
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 6:
							((ETTask)(eTTask)).GetResult();
							((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).FireGuideFinish();
							goto end_IL_0034;
						case 4:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_common_guide_end"), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							num2 = ((newbieGuideFacePopStylePanel._selectedIndex != newbieGuideFacePopStylePanel._dataList.Count - (1)) ? 2 : 1);
							continue;
						case 2:
							((ETTask)(((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).SwitchToPageAsync((newbieGuideFacePopStylePanel._selectedIndex + ExprUtility.Xor((-2097817526), (-2097817525)))))).Coroutine();
							goto end_IL_0034;
						case 3:
							newbieGuideFacePopStylePanel._guideResultSent = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							eTTask = ((ETTask)(((BasePanel)(newbieGuideFacePopStylePanel)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							break;
						}
						num2 = 6;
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
		private struct <OnOpen>d__8 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			public NewbieGuideFacePopStyleData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 10);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(((NewbieGuideFacePopStylePanelBase)(newbieGuideFacePopStylePanel)).u_ComNode_TutorialCultivationTipsRectTransform) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							goto IL_024b;
						case 8:
							((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(newbieGuideFacePopStylePanel)).u_ComNode_TutorialCultivationTipsRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							goto IL_024b;
						case 9:
							((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).Update();
							eTTask = ((ETTask)(((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).AfterOpen())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0117;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							if (((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).GetBgMaskDelayMs() > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_024b;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0208;
						case 5:
							newbieGuideFacePopStylePanel._guideResultSent = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							newbieGuideFacePopStylePanel._data = data;
							((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).BuildDataList();
							eTTask = ((ETTask)(((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).PrePareImage())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0208;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 5 : 7);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0117;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_024b:
							num2 = 9;
							continue;
							IL_0117:
							num2 = 4;
							continue;
							IL_0208:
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
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayHideAnimForIndex>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			public int index;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					NewbieGuideFacePopStyleItem newbieGuideFacePopStyleItem = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							newbieGuideFacePopStyleItem = ((YIUILoopScroll<NewbieGuideFacePopStyleItemData, NewbieGuideFacePopStyleItem>)(newbieGuideFacePopStylePanel._scroll)).GetItemByIndex((index), (((byte)(1))) != 0);
							if (newbieGuideFacePopStyleItem != null)
							{
								num2 = 2;
								break;
							}
							goto end_IL_0037;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0054;
						case 2:
							{
								eTTask = ((ETTask)(((NewbieGuideFacePopStyleItem)(newbieGuideFacePopStyleItem)).PlayHideAnim())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									break;
								}
								goto IL_0054;
							}
							IL_0054:
							num2 = 1;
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
		private struct <PlayShowAnimAsync>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 0);
					NewbieGuideFacePopStyleItem newbieGuideFacePopStyleItem = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							newbieGuideFacePopStyleItem = ((YIUILoopScroll<NewbieGuideFacePopStyleItemData, NewbieGuideFacePopStyleItem>)(newbieGuideFacePopStylePanel._scroll)).GetItemByIndex((newbieGuideFacePopStylePanel._selectedIndex), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if (newbieGuideFacePopStyleItem == null)
							{
								break;
							}
							num2 = 3;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((NewbieGuideFacePopStyleItem)(newbieGuideFacePopStyleItem)).UpdateAsync((NewbieGuideFacePopStyleItemData)(newbieGuideFacePopStylePanel._dataList[newbieGuideFacePopStylePanel._selectedIndex]));
							eTTask = ((ETTask)(((NewbieGuideFacePopStyleItem)(newbieGuideFacePopStyleItem)).PlayShowAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_008a;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008a;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008a:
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
		private struct <PlayShowAnimForIndex>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			public int index;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					NewbieGuideFacePopStyleItem newbieGuideFacePopStyleItem = default;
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
							newbieGuideFacePopStyleItem = ((YIUILoopScroll<NewbieGuideFacePopStyleItemData, NewbieGuideFacePopStyleItem>)(newbieGuideFacePopStylePanel._scroll)).GetItemByIndex((index), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if (newbieGuideFacePopStyleItem != null)
							{
								num2 = 3;
								break;
							}
							goto end_IL_0034;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012a;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 3:
							{
								eTTask = ((ETTask)(((NewbieGuideFacePopStyleItem)(newbieGuideFacePopStyleItem)).PlayShowAnim())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									break;
								}
								goto IL_012a;
							}
							IL_012a:
							num2 = 4;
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
		private struct <PrePareImage>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			private <>c__DisplayClass14_0 <>8__1;

			private object <>u__1;

			private HashSet<string>.Enumerator <>7__wrap1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				try
				{
					int num2;
					if (num != 0)
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								goto end_IL_0034;
							}
							if (num != (1))
							{
								num2 = 1;
								continue;
							}
							goto IL_02b6;
							continue;
							end_IL_0034:
							break;
						}
						((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).SetPageButtonsActive((((byte)(0))) != 0);
						<>8__1.imageList = new List<string>();
						<>8__1.atlases = new HashSet<string>();
						List<NewbieGuideFacePopStyleItemData>.Enumerator enumerator = newbieGuideFacePopStylePanel._dataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00d9:
								num2 = 1;
								while (true)
								{
									switch (num2)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00bd;
										}
										num2 = 0;
										continue;
									}
									NewbieGuideFacePopStyleItemData current = enumerator.Current;
									CollectImage((string)(current.IconPath), ref <>8__1);
									CollectImage((string)(current.ImagePath), ref <>8__1);
									goto IL_00d9;
									continue;
									end_IL_00bd:
									break;
								}
								break;
							}
						}
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num < 0)
									{
										goto IL_0166;
									}
									break;
								case 0:
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									break;
								}
								break;
								IL_0166:
								num2 = 0;
							}
						}
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask)(ResUtils.LoadListAssetsAsync<Sprite>((List<string>)(<>8__1.imageList), (string)("NewbieGuideFacePopStylePanel")))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_020a;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto IL_02a9;
						default:
							if (<>8__1.imageList.Count > 0)
							{
								num2 = 3;
								continue;
							}
							goto IL_02a9;
						case 5:
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_020a;
							}
							IL_020a:
							num2 = 2;
							continue;
							IL_02a9:
							num2 = 5;
							continue;
						}
						break;
					}
					<>7__wrap1 = <>8__1.atlases.GetEnumerator();
					goto IL_02b6;
					IL_02b6:
					try
					{
						num2 = 5;
						ETTask<SpriteAtlas> eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask2 = ((ETTask<SpriteAtlas>)(SpriteLoader.LoadAtlasForOwnerAsync((string)(((HashSet<string>.Enumerator*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>7__wrap1)))->Current), (UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(newbieGuideFacePopStylePanel)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect)))).GetAwaiter();
								if (!((ETTask<SpriteAtlas>)(eTTask2)).IsCompleted)
								{
									num2 = 3;
									break;
								}
								goto IL_0388;
							case 4:
								if (!((HashSet<string>.Enumerator*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>7__wrap1)))->MoveNext())
								{
									goto end_IL_02bd;
								}
								num2 = 2;
								break;
							case 0:
								((ETTask<SpriteAtlas>)(eTTask2)).GetResult();
								goto IL_02f5;
							case 1:
								eTTask2 = (ETTask<SpriteAtlas>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0388;
							default:
								if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									goto IL_02f5;
								}
								num2 = 1;
								break;
							case 3:
								{
									num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
									<>u__1 = eTTask2;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
									return;
								}
								IL_02f5:
								num2 = 4;
								break;
								IL_0388:
								num2 = 0;
								break;
							}
							continue;
							end_IL_02bd:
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
								((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
					switch (0)
					{
					default:
						<>7__wrap1 = default;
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
					<>8__1 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<>8__1 = default;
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
		private struct <SwitchToPageAsync>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public NewbieGuideFacePopStylePanel <>4__this;

			public int targetIndex;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				NewbieGuideFacePopStylePanel newbieGuideFacePopStylePanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 8 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0255;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((ETTask)(eTTask)).GetResult();
							newbieGuideFacePopStylePanel._selectedIndex = targetIndex;
							((YIUILoopScroll<NewbieGuideFacePopStyleItemData, NewbieGuideFacePopStyleItem>)(newbieGuideFacePopStylePanel._scroll)).ScrollToCellImmediately((newbieGuideFacePopStylePanel._selectedIndex));
							((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).SetPageButtonsActive((((byte)(0))) != 0);
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-632548267), (-632528617))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							eTTask = ((ETTask)(((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).PlayShowAnimAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_01b2;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 7);
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b2;
						case 1:
							if (targetIndex >= 0)
							{
								num2 = 10;
								continue;
							}
							break;
						case 7:
							if (newbieGuideFacePopStylePanel._dataList == null)
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
						{
							int selectedIndex = newbieGuideFacePopStylePanel._selectedIndex;
							eTTask = ((ETTask)(((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).PlayHideAnimForIndex((selectedIndex)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0255;
						}
						case 10:
							if (targetIndex >= newbieGuideFacePopStylePanel._dataList.Count)
							{
								break;
							}
							num2 = 2;
							continue;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((NewbieGuideFacePopStylePanel)(newbieGuideFacePopStylePanel)).UpdatePageButton();
								break;
							}
							IL_0255:
							num2 = 4;
							continue;
							IL_01b2:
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

		private NewbieGuideFacePopStyleData _data;

		private const int Play_ui_common_guide_pop = 30017;

		private const int Play_ui_common_guide_next = 30018;

		private const int Play_ui_common_click = 9999;

		private const string Play_ui_common_guide_end = "Play_ui_common_guide_end";

		private bool _switchBusy;

		private bool _guideResultSent;

		private YIUILoopScroll<NewbieGuideFacePopStyleItemData, NewbieGuideFacePopStyleItem> _scroll;

		private List<NewbieGuideFacePopStyleItemData> _dataList;

		private int _selectedIndex;

		private int _maxselectIndex;

		private List<int> _playAnimShowList = new List<int>();

		protected override void Initialize()
		{
			_scroll = new YIUILoopScroll<NewbieGuideFacePopStyleItemData, NewbieGuideFacePopStyleItem>(((NewbieGuideFacePopStylePanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, ListItemRenderer);
			((NewbieGuideFacePopStylePanelBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect.canDrag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_dataList = new List<NewbieGuideFacePopStyleItemData>();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		public unsafe ETTask<bool> OnOpen(NewbieGuideFacePopStyleData data)
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private int GetBgMaskDelayMs()
		{
						goto __obf_state_500_default;
			__obf_state_500_3:
				if (_data.Config != null)
				{
					goto __obf_state_500_0;
				}
				goto IL_005b;
			__obf_state_500_default:
				if (_data != null)
				{
					goto __obf_state_500_3;
				}
				goto IL_005b;
			__obf_state_500_2:
				return 0;
			__obf_state_500_0:
				{
					return ((CTutorialTipsConf)(_data.Config)).BgMaskDelayMs;
				}
			IL_005b:
				goto __obf_state_500_2;


		}

		[AsyncStateMachine(typeof(<AfterOpen>d__10))]
		private unsafe ETTask AfterOpen()
		{
			<AfterOpen>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__11))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
						goto __obf_state_501_default;
			__obf_state_501_1:
				if (!((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(this)).u_ComNode_TutorialCultivationTipsRectTransform)).gameObject)).activeSelf)
				{
					goto __obf_state_501_0;
				}
				return;
			__obf_state_501_2:
				_selectedIndex = ExprUtility.Multiply((-1691519837), (0));
				if ((UnityEngine.Object)(((NewbieGuideFacePopStylePanelBase)(this)).u_ComNode_TutorialCultivationTipsRectTransform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_501_1;
				}
				return;
			__obf_state_501_5:
				if (_data != null)
				{
					goto __obf_state_501_4;
				}
				goto IL_009b;
			__obf_state_501_4:
				_guideResultSent = (byte)(1) != 0;
				((NewbieGuideFacePopStylePanel)(this)).FireGuideFinish();
				goto IL_009b;
			__obf_state_501_0:
				((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(this)).u_ComNode_TutorialCultivationTipsRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
				return;
			__obf_state_501_default:
				{
					if (!_guideResultSent)
					{
						goto __obf_state_501_5;
					}
					goto IL_009b;
				}
			IL_009b:
				goto __obf_state_501_2;


		}

		private void FireGuideFinish()
		{
			int num = 0;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = YIUIComponent.EventDispatcher;
					if (eventDispatcherComponent == null)
					{
						return;
					}
					break;
				case 1:
					((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_NewbieGuideNotifyFinish
					{
						GuideID = _data.GuideID,
						StepID = _data.StepID
					}));
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<PrePareImage>d__14))]
		private unsafe ETTask PrePareImage()
		{
			<PrePareImage>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventPageUpAction()
		{
						goto __obf_state_502_default;
			__obf_state_502_default:
				if (_selectedIndex > 0)
				{
					goto __obf_state_502_0;
				}
				return;
			__obf_state_502_0:
				if (!_switchBusy)
				{
					goto __obf_state_502_1;
				}
				return;
			__obf_state_502_1:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((9999), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((ETTask)(((NewbieGuideFacePopStylePanel)(this)).SwitchToPageAsync((_selectedIndex - (1))))).Coroutine();
				return;


		}

		protected override void OnEventPageDownAction()
		{
						goto __obf_state_503_default;
			__obf_state_503_1:
				if (_switchBusy)
				{
					return;
				}
				goto __obf_state_503_2;
			__obf_state_503_default:
				if (_selectedIndex >= _dataList.Count - ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					return;
				}
				goto __obf_state_503_1;
			__obf_state_503_2:
				((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((ExprUtility.Xor((-440005752), (-439997305))), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
				((ETTask)(((NewbieGuideFacePopStylePanel)(this)).SwitchToPageAsync((_selectedIndex + (1))))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<OnEventCloseAction>d__17))]
		protected unsafe override ETTask OnEventCloseAction()
		{
			<OnEventCloseAction>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ListItemRenderer(int index, NewbieGuideFacePopStyleItemData data, NewbieGuideFacePopStyleItem item, bool select)
		{
			((NewbieGuideFacePopStyleItem)(item)).Update((NewbieGuideFacePopStyleItemData)(data));
		}

		private void Update()
		{
			((YIUILoopScroll<NewbieGuideFacePopStyleItemData, NewbieGuideFacePopStyleItem>)(_scroll)).SetDataRefresh((IList<NewbieGuideFacePopStyleItemData>)(_dataList));
			((NewbieGuideFacePopStylePanel)(this)).UpdatePageButton();
		}

		private void UpdatePageButton()
		{
			((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(this)).u_ComBtn_PageUpUIButton)).gameObject)).Active((((_selectedIndex > 0) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(this)).u_ComBtn_PageDownUIButton)).gameObject)).Active((((_selectedIndex < ExprUtility.Subtract((_dataList.Count), (1))) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(this)).u_ComTxt_TipsTextMeshProUGUI)).gameObject)).Active((((_selectedIndex == ExprUtility.Subtract((_dataList.Count), (ExprUtility.Xor((-2097817526), (-2097817525))))) ? ((byte)1) : ((byte)0))) != 0);
			_switchBusy = (byte)(0) != 0;
			AutoTestUiLock.Set(((_switchBusy ? ((byte)1) : ((byte)0))) != 0);
		}

		private void SetPageButtonsActive(bool active)
		{
			((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(this)).u_ComBtn_PageUpUIButton)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((NewbieGuideFacePopStylePanelBase)(this)).u_ComBtn_PageDownUIButton)).gameObject)).Active(((active ? ((byte)1) : ((byte)0))) != 0);
			_switchBusy = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			AutoTestUiLock.Set(((_switchBusy ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<PlayShowAnimAsync>d__27))]
		private unsafe ETTask PlayShowAnimAsync()
		{
			<PlayShowAnimAsync>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnimForIndex>d__28))]
		private unsafe ETTask PlayShowAnimForIndex(int index)
		{
			<PlayShowAnimForIndex>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnimForIndex>d__29))]
		private unsafe ETTask PlayHideAnimForIndex(int index)
		{
			<PlayHideAnimForIndex>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.index = index;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SwitchToPageAsync>d__30))]
		private unsafe ETTask SwitchToPageAsync(int targetIndex)
		{
			<SwitchToPageAsync>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.targetIndex = targetIndex;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BuildDataList()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_data != null)
					{
						break;
					}
					return;
				case 0:
				{
					_dataList.Clear();
					List<TutorialCard>.Enumerator enumerator = ((CTutorialTipsConf)(_data.Config)).CardList.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							TutorialCard current = enumerator.Current;
							NewbieGuideFacePopStyleItemData newbieGuideFacePopStyleItemData = new NewbieGuideFacePopStyleItemData();
							newbieGuideFacePopStyleItemData.IconPath = ((NewbieGuideFacePopStylePanel)(this)).BuildTexturePath((string)(((TutorialCard)(current)).IconPath));
							newbieGuideFacePopStyleItemData.ImagePath = ((NewbieGuideFacePopStylePanel)(this)).BuildTexturePath((string)(((TutorialCard)(current)).ImagePath));
							newbieGuideFacePopStyleItemData.DescriptionTextId = ((TutorialCard)(current)).DescriptionTextID;
							newbieGuideFacePopStyleItemData.TitleTextId = ((TutorialCard)(current)).TitleTextID;
							newbieGuideFacePopStyleItemData.Index = ExprUtility.Add((((TutorialCard)(current)).Index), (1)).ToString();
							_dataList.Add(newbieGuideFacePopStyleItemData);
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
				num = 0;
			}
		}

		private string BuildTexturePath(string rawPath)
		{
			int num = 2;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(rawPath))
					{
						return string.Empty;
					}
					num = 4;
					break;
				case 0:
					if (!text.StartsWith("Textures/"))
					{
						num = 3;
						break;
					}
					return text;
				case 4:
					text = rawPath.Replace("\\", "/");
					num = (text.Contains("/") ? 0 : 1);
					break;
				case 1:
					Log.Error((string)(ZString.Format((string)("[FacePopupDataConverter] 图片路径配置错误，必须包含文件夹路径（如：FacePopOperations/test_pop_1.png），当前路径：{0}"), (string)(rawPath))));
					return null;
				case 3:
					return ZString.Concat((string)("Textures/"), (string)(text));
				}
			}
		}
	}
}
