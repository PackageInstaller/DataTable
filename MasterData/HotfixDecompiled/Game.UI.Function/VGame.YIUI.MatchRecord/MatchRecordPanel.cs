namespace VGame.YIUI.MatchRecord
{
	[PanelEvent]
	public sealed class MatchRecordPanel : MatchRecordPanelBase, IYIUIOpen<MatchRecordPanelMode>, IYIUIOpen, IYIUIOpen<MatchRecordPanelMode, int>, IYIUIOpen<MatchRecordPanelMode, int, List<MemoryCardBriefData>>, IYIUIOpen<MatchRecordPanelMode, int, List<MemoryCardBriefData>, int, int>, IYIUIOpen<MatchRecordPanelMode, int, Action<MemoryCardDetailData>, int>, IYIUIOpen<MatchRecordSelectParam>, IYIUIOpen<string>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnCloseTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 8);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 10 : 7);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0286;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a0;
						case 0:
							eTTask = ((ETTask)(((MatchRecordPanel)(matchRecordPanel)).<>n__0())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01a0;
						case 6:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							if (matchRecordPanel.view != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_027a;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (((UIBase)(matchRecordPanel.view)).ActiveSelf)
							{
								num2 = 4;
								continue;
							}
							goto IL_027a;
						case 4:
						{
							matchRecordPanel._viewHidByCloseTween = (byte)(1) != 0;
							ETTask[] array = new ETTask[2];
							array[0] = ((MatchRecordPanel)(matchRecordPanel)).<>n__0();
							array[1] = ((UIBase)(matchRecordPanel.view)).PlayByAnimEventHide();
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0286;
						}
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0286:
							num2 = 1;
							continue;
							IL_027a:
							num2 = 0;
							continue;
							IL_01a0:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordPanel <>4__this;

			public MatchRecordPanelMode mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 7);
					ETTask eTTask = default;
					ETTask<MatchRecordView> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bd;
						default:
							num2 = ((num != (1)) ? 1 : 6);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							((MatchRecordPanel)(matchRecordPanel)).ResetViewHideFlag();
							matchRecordPanel.currentMode = mode;
							eTTask2 = ((ETTask<MatchRecordView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<MatchRecordView, MatchRecordPanelMode>((MatchRecordPanelMode)((int)mode)))).GetAwaiter();
							if (!((ETTask<MatchRecordView>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_020c;
						case 7:
							eTTask2 = (ETTask<MatchRecordView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020c;
						case 3:
						{
							MatchRecordView view = ((ETTask<MatchRecordView>)(eTTask2)).GetResult();
							matchRecordPanel.view = view;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00bd;
						}
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_020c:
							num2 = 3;
							continue;
							IL_00bd:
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
		private struct <OnOpen>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordPanel <>4__this;

			public string mode;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 8 : 6);
					ETTask<MatchRecordView> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							eTTask2 = (ETTask<MatchRecordView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0073;
						case 11:
							eTTask2 = ((ETTask<MatchRecordView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<MatchRecordView, MatchRecordPanelMode>((MatchRecordPanelMode)((int)matchRecordPanel.currentMode)))).GetAwaiter();
							if (!((ETTask<MatchRecordView>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0073;
						case 3:
							if (mode == "Selection")
							{
								num2 = 5;
								continue;
							}
							goto IL_0104;
						case 5:
							matchRecordPanel.currentMode = (MatchRecordPanelMode)(1);
							goto IL_0104;
						case 4:
							matchRecordPanel.currentMode = (MatchRecordPanelMode)(0);
							goto IL_0104;
						case 10:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 1 : 0);
							continue;
						case 7:
						{
							MatchRecordView view = ((ETTask<MatchRecordView>)(eTTask2)).GetResult();
							matchRecordPanel.view = view;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_0123;
						}
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0123;
						case 0:
							((MatchRecordPanel)(matchRecordPanel)).ResetViewHideFlag();
							matchRecordPanel.currentMode = (MatchRecordPanelMode)ExprUtility.Multiply((-1691519837), (0));
							num2 = ((mode == "Browse") ? 4 : 3);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 9:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0104:
							num2 = 11;
							continue;
							IL_0123:
							num2 = 9;
							continue;
							IL_0073:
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
		private struct <OnOpen>d__16 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordPanel <>4__this;

			public MatchRecordPanelMode mode;

			public int scriptID;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					ETTask<MatchRecordView> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c7;
						case 7:
							((MatchRecordPanel)(matchRecordPanel)).ResetViewHideFlag();
							matchRecordPanel.currentMode = mode;
							eTTask2 = ((ETTask<MatchRecordView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<MatchRecordView, MatchRecordPanelMode, int>((MatchRecordPanelMode)((int)mode), (scriptID)))).GetAwaiter();
							if (!((ETTask<MatchRecordView>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0141;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							eTTask2 = (ETTask<MatchRecordView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0141;
						default:
							num2 = ((num == (1)) ? 5 : 7);
							continue;
						case 6:
						{
							MatchRecordView view = ((ETTask<MatchRecordView>)(eTTask2)).GetResult();
							matchRecordPanel.view = view;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00c7;
						}
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0141:
							num2 = 6;
							continue;
							IL_00c7:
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
		private struct <OnOpen>d__17 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordPanel <>4__this;

			public MatchRecordPanelMode mode;

			public int scriptID;

			public List<MemoryCardBriefData> selectedDatas;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask<MatchRecordView> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask2 = (ETTask<MatchRecordView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0149;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 2:
							((MatchRecordPanel)(matchRecordPanel)).ResetViewHideFlag();
							matchRecordPanel.currentMode = mode;
							eTTask2 = ((ETTask<MatchRecordView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<MatchRecordView, MatchRecordPanelMode, int, List<MemoryCardBriefData>>((MatchRecordPanelMode)((int)mode), (scriptID), (List<MemoryCardBriefData>)(selectedDatas)))).GetAwaiter();
							if (!((ETTask<MatchRecordView>)(eTTask2)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0149;
						default:
							num2 = ((num == (1)) ? 3 : 2);
							continue;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
						{
							MatchRecordView view = ((ETTask<MatchRecordView>)(eTTask2)).GetResult();
							matchRecordPanel.view = view;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0063;
						}
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0149:
							num2 = 4;
							continue;
							IL_0063:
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
		private struct <OnOpen>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordPanel <>4__this;

			public MatchRecordPanelMode mode;

			public int scriptID;

			public List<MemoryCardBriefData> selectedDatas;

			public int selectCount;

			public int maxSelectCount;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask<MatchRecordView> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							MatchRecordView view = ((ETTask<MatchRecordView>)(eTTask2)).GetResult();
							matchRecordPanel.view = view;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0074;
						}
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num != (1)) ? 1 : 6);
							continue;
						case 3:
							eTTask2 = (ETTask<MatchRecordView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b5;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 1:
							((MatchRecordPanel)(matchRecordPanel)).ResetViewHideFlag();
							matchRecordPanel.currentMode = mode;
							eTTask2 = ((ETTask<MatchRecordView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<MatchRecordView, MatchRecordPanelMode, int, List<MemoryCardBriefData>, int, int>((MatchRecordPanelMode)((int)mode), (scriptID), (List<MemoryCardBriefData>)(selectedDatas), (selectCount), (maxSelectCount)))).GetAwaiter();
							if (!((ETTask<MatchRecordView>)(eTTask2)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01b5;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01b5:
							num2 = 4;
							continue;
							IL_0074:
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
		private struct <OnOpen>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordPanel <>4__this;

			public MatchRecordPanelMode mode;

			public int scriptID;

			public Action<MemoryCardDetailData> action;

			public int storyId;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 7 : 2);
					ETTask<MatchRecordView> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask2 = (ETTask<MatchRecordView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0063;
						case 4:
						{
							MatchRecordView view = ((ETTask<MatchRecordView>)(eTTask2)).GetResult();
							matchRecordPanel.view = view;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0063;
						}
						case 6:
							((MatchRecordPanel)(matchRecordPanel)).ResetViewHideFlag();
							matchRecordPanel.currentMode = mode;
							eTTask2 = ((ETTask<MatchRecordView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<MatchRecordView, MatchRecordPanelMode, int, Action<MemoryCardDetailData>, int>((MatchRecordPanelMode)((int)mode), (scriptID), (Action<MemoryCardDetailData>)(action), (storyId)))).GetAwaiter();
							if (!((ETTask<MatchRecordView>)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008f;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 5 : 6);
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_0063:
							num2 = 3;
							continue;
							IL_008f:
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
		private struct <OnOpen>d__20 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordSelectParam param;

			public MatchRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 4);
					ETTask<MatchRecordView> eTTask2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 0:
							((MatchRecordPanel)(matchRecordPanel)).ResetViewHideFlag();
							matchRecordPanel.currentMode = param.Mode;
							eTTask2 = ((ETTask<MatchRecordView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<MatchRecordView, MatchRecordSelectParam>((MatchRecordSelectParam)(param)))).GetAwaiter();
							if (!((ETTask<MatchRecordView>)(eTTask2)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0105;
						default:
							num2 = ((num == (1)) ? 5 : 8);
							continue;
						case 2:
						{
							MatchRecordView view = ((ETTask<MatchRecordView>)(eTTask2)).GetResult();
							matchRecordPanel.view = view;
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0111;
						}
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num2 = ((param == null) ? 1 : 0);
							continue;
						case 3:
							eTTask2 = (ETTask<MatchRecordView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0105;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0111;
						case 1:
							Log.LogError((string)("[MatchRecordPanel] MatchRecordSelectParam 不能为空"));
							flag = (byte)(0) != 0;
							break;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0105:
							num2 = 2;
							continue;
							IL_0111:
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public MatchRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((MatchRecordPanel)(matchRecordPanel)).ResetViewHideFlag();
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b5;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b5;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00b5:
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
		private struct <OnOpenTween>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 9);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(((MatchRecordPanel)(matchRecordPanel)).<>n__1())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0273;
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							if (matchRecordPanel._viewHidByCloseTween)
							{
								num2 = 3;
								continue;
							}
							goto IL_00bd;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_014f;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0273;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							if (matchRecordPanel.view != null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00bd;
						default:
							num2 = ((num == (1)) ? 1 : 10);
							continue;
						case 8:
						{
							matchRecordPanel._viewHidByCloseTween = (byte)(0) != 0;
							ETTask[] array = new ETTask[2];
							array[ExprUtility.Multiply((-1691519837), (0))] = ((MatchRecordPanel)(matchRecordPanel)).<>n__1();
							array[1] = ((UIBase)(matchRecordPanel.view)).PlayByAnimEventShow();
							eTTask = ((ETTask)(ETTaskHelper.WaitAll((array)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_014f;
						}
						case 6:
							((ETTask)(eTTask)).GetResult();
							break;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0273:
							num2 = 7;
							continue;
							IL_00bd:
							num2 = 0;
							continue;
							IL_014f:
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
		private struct <OpenFindDeatilView>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MemoryCardBriefData data;

			public MatchRecordPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 4);
					ETTask<FindDetailsView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (data != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 1:
							if (((Entity)(YIUIComponent.ClientScene)).MemoryCardComp() != null)
							{
								num2 = 3;
								continue;
							}
							break;
						case 5:
							eTTask = ((ETTask<FindDetailsView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<FindDetailsView, MatchRecordPanelMode, MemoryCardBriefData>((MatchRecordPanelMode)((int)matchRecordPanel.currentMode), (MemoryCardBriefData)(data)))).GetAwaiter();
							if (!((ETTask<FindDetailsView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e0;
						case 2:
							((ETTask<FindDetailsView>)(eTTask)).GetResult();
							break;
						default:
							if (data != null)
							{
								num2 = 1;
								continue;
							}
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								eTTask = (ETTask<FindDetailsView>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00e0;
							}
							IL_00e0:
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
		private struct <OpenMemoryCardDetailView>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public MatchRecordPanel <>4__this;

			public MemoryCardBriefData data;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				MatchRecordPanel matchRecordPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask<MemoryCardDetailView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<MemoryCardDetailView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e9;
						default:
							eTTask = ((ETTask<MemoryCardDetailView>)(((BasePanel)(matchRecordPanel)).OpenViewAsync<MemoryCardDetailView, MemoryCardBriefData>((MemoryCardBriefData)(data)))).GetAwaiter();
							if (!((ETTask<MemoryCardDetailView>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e9;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask<MemoryCardDetailView>)(eTTask)).GetResult();
								break;
							}
							IL_00e9:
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

		private BaseView view;

		private MatchRecordPanelMode currentMode;

		private bool _viewHidByCloseTween;

		protected override void Initialize()
		{
			((Panel_Back)(((MatchRecordPanelBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickBack)));
		}

		private void OnClickBack()
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(0));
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

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__10))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnOpenTweenStart()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30130), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
			((BasePanel)(this)).OnOpenTweenStart();
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__12))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void ResetViewHideFlag()
		{
			_viewHidByCloseTween = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode)
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__15))]
		public unsafe ETTask<bool> OnOpen(string mode)
		{
			<OnOpen>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__16))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, int scriptID)
		{
			<OnOpen>d__16 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.scriptID = scriptID;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__17))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, int scriptID, List<MemoryCardBriefData> selectedDatas)
		{
			<OnOpen>d__17 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.scriptID = scriptID;
			obj.selectedDatas = selectedDatas;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, int scriptID, List<MemoryCardBriefData> selectedDatas, int selectCount, int maxSelectCount)
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.scriptID = scriptID;
			obj.selectedDatas = selectedDatas;
			obj.selectCount = selectCount;
			obj.maxSelectCount = maxSelectCount;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__19))]
		public unsafe ETTask<bool> OnOpen(MatchRecordPanelMode mode, int scriptID, Action<MemoryCardDetailData> action, int storyId)
		{
			<OnOpen>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.mode = mode;
			obj.scriptID = scriptID;
			obj.action = action;
			obj.storyId = storyId;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__20))]
		public unsafe ETTask<bool> OnOpen(MatchRecordSelectParam param)
		{
			<OnOpen>d__20 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.param = param;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenFindDeatilView>d__21))]
		public unsafe ETTask OpenFindDeatilView(MemoryCardBriefData data)
		{
			<OpenFindDeatilView>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenMemoryCardDetailView>d__22))]
		public unsafe ETTask OpenMemoryCardDetailView(MemoryCardBriefData data)
		{
			<OpenMemoryCardDetailView>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void CloseView(EMatchRecordPanelViewEnum panelMode)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (panelMode != (EMatchRecordPanelViewEnum)3)
					{
						return;
					}
					num = 1;
					break;
				default:
					num = ((panelMode != (EMatchRecordPanelViewEnum)2) ? 3 : 2);
					break;
				case 2:
					((ETTask<bool>)(((BasePanel)(this)).CloseViewAsync<FindDetailsView>((((byte)(1))) != 0))).Coroutine();
					return;
				case 1:
					((ETTask<bool>)(((BasePanel)(this)).CloseViewAsync<MemoryCardDetailView>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
					return;
				}
			}
		}
	}
}
