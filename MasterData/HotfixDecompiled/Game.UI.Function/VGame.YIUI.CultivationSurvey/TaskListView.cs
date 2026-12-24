namespace VGame.YIUI.CultivationSurvey
{
	public sealed class TaskListView : TaskListViewBase, IYIUIOpen<List<TargetTaskItemData>>, IYIUIOpen
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<TargetTaskItemData> <>9__9_0;

			internal int <OnOpen>b__9_0(TargetTaskItemData a, TargetTaskItemData b)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!a.Finished)
						{
							return -1;
						}
						break;
					case 1:
						return ExprUtility.Xor((-2097817526), (-2097817525));
					}
					num = 1;
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventReturnMainAction>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TaskListView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TaskListView taskListView = <>4__this;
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
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00eb;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00eb;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((BaseView)(taskListView)).Close((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
								break;
							}
							IL_00eb:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__8 : IAsyncStateMachine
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
							goto IL_00cc;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cc;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00cc:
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

			public TaskListView <>4__this;

			public List<TargetTaskItemData> datas;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TaskListView taskListView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 10 : 3);
					int num3 = default;
					ETTask eTTask = default;
					int num4 = default;
					List<TargetTaskItemData> list2 = default;
					Comparison<TargetTaskItemData> comparison2 = default;
					while (true)
					{
						List<TargetTaskItemData> list;
						Comparison<TargetTaskItemData> comparison;
						switch (num2)
						{
						case 2:
							num3 = ExprUtility.Add((num3), (1));
							goto IL_0161;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_019d;
						case 8:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_019d;
						case 0:
							if (taskListView._datas[num4].Finished)
							{
								num2 = 2;
								continue;
							}
							goto IL_0161;
						case 9:
							list2.Sort(comparison2);
							num3 = 0;
							num4 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_00fc;
						case 6:
							num2 = ((num4 < taskListView._datas.Count) ? 0 : 7);
							continue;
						case 5:
							list = list2;
							comparison = (<>c.<>9__9_0 = (TargetTaskItemData a, TargetTaskItemData b) =>
							{
								int num5 = 0;
								while (true)
								{
									switch (num5)
									{
									default:
										if (!a.Finished)
										{
											return -1;
										}
										break;
									case 1:
										return ExprUtility.Xor((-2097817526), (-2097817525));
									}
									num5 = 1;
								}
							});
							goto IL_0257;
						case 1:
							num4 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_00fc;
						case 4:
							((ETTask)(eTTask)).GetResult();
							taskListView._datas = datas;
							list = taskListView._datas;
							comparison = <>c.<>9__9_0;
							if (comparison == null)
							{
								comparison2 = comparison;
								list2 = list;
								num2 = 5;
								continue;
							}
							goto IL_0257;
						case 7:
							{
								((TMP_Text)(((TaskListViewBase)(taskListView)).u_ComText_ProgressTextMeshProUGUI)).SetText((string)($"目标任务完成数量({num3}/{taskListView._datas.Count})"), (((byte)(1))) != 0);
								((YIUILoopScroll<TargetTaskItemData, TargetTaskItem>)(taskListView._loop)).SetDataRefresh((IList<TargetTaskItemData>)(taskListView._datas));
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_0257:
							comparison2 = comparison;
							list2 = list;
							num2 = 9;
							continue;
							IL_0161:
							num2 = 1;
							continue;
							IL_019d:
							num2 = 4;
							continue;
							IL_00fc:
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

		private List<TargetTaskItemData> _datas;

		private YIUILoopScroll<TargetTaskItemData, TargetTaskItem> _loop;

		private void RenderItem(int index, TargetTaskItemData data, TargetTaskItem item, bool select)
		{
			((TargetTaskItem)(item)).UpdateData((TargetTaskItemData)(data));
		}

		protected override void Initialize()
		{
			_loop = new YIUILoopScroll<TargetTaskItemData, TargetTaskItem>(((TaskListViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, RenderItem);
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

		[AsyncStateMachine(typeof(<OnOpen>d__8))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__8 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		public unsafe ETTask<bool> OnOpen(List<TargetTaskItemData> datas)
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.datas = datas;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventReturnMainAction>d__10))]
		protected unsafe override ETTask OnEventReturnMainAction()
		{
			<OnEventReturnMainAction>d__10 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
