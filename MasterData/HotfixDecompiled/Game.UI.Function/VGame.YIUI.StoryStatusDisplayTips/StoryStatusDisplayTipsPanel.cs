namespace VGame.YIUI.StoryStatusDisplayTips
{
	[PanelEvent]
	public sealed class StoryStatusDisplayTipsPanel : StoryStatusDisplayTipsPanelBase, IYIUIOpen<List<StoryStatusDisplayTipsItemData>>, IYIUIOpen, IYIUIOpen<int>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnOpen>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public StoryStatusDisplayTipsPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				StoryStatusDisplayTipsPanel storyStatusDisplayTipsPanel = <>4__this;
				bool flag;
				try
				{
					switch (0)
					{
					default:
					{
						List<StoryStatusDisplayTipsItemData> list = ((StoryStatusDisplayTipsPanel)(storyStatusDisplayTipsPanel)).SearchStatusChange();
						storyStatusDisplayTipsPanel.m_StoryStatusDisplayTipsItemUI = new YIUILoopScroll<StoryStatusDisplayTipsItemData, StoryStatusDisplayTipsItem>(((StoryStatusDisplayTipsPanelBase)(storyStatusDisplayTipsPanel)).u_ComLoopScrollVerticalLoopVerticalScrollRect, storyStatusDisplayTipsPanel.StoryStatusDisplayTipsItemItemRenderer);
						((YIUILoopScroll<StoryStatusDisplayTipsItemData, StoryStatusDisplayTipsItem>)(storyStatusDisplayTipsPanel.m_StoryStatusDisplayTipsItemUI)).SetDataRefresh((IList<StoryStatusDisplayTipsItemData>)(list));
						flag = (byte)(1) != 0;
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
		private struct <OnOpen>d__7 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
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
							goto IL_0098;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0098;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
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
		private struct <OnOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public List<StoryStatusDisplayTipsItemData> p1;

			public StoryStatusDisplayTipsPanel <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				StoryStatusDisplayTipsPanel storyStatusDisplayTipsPanel = <>4__this;
				bool flag;
				try
				{
					switch (0)
					{
					default:
						StoryStatusDisplayTipsPanel.SearchStatusChange((List<StoryStatusDisplayTipsItemData>)(p1));
						storyStatusDisplayTipsPanel.m_StoryStatusDisplayTipsItemUI = new YIUILoopScroll<StoryStatusDisplayTipsItemData, StoryStatusDisplayTipsItem>(((StoryStatusDisplayTipsPanelBase)(storyStatusDisplayTipsPanel)).u_ComLoopScrollVerticalLoopVerticalScrollRect, storyStatusDisplayTipsPanel.StoryStatusDisplayTipsItemItemRenderer);
						((YIUILoopScroll<StoryStatusDisplayTipsItemData, StoryStatusDisplayTipsItem>)(storyStatusDisplayTipsPanel.m_StoryStatusDisplayTipsItemUI)).SetDataRefresh((IList<StoryStatusDisplayTipsItemData>)(p1));
						flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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

		private YIUILoopScroll<StoryStatusDisplayTipsItemData, StoryStatusDisplayTipsItem> m_StoryStatusDisplayTipsItemUI;

		private IYIUIOpen<int> _iyiuiOpenImplementation;

		protected override void Initialize()
		{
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

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private List<StoryStatusDisplayTipsItemData> SearchStatusChange()
		{
			return new List<StoryStatusDisplayTipsItemData>
			{
				new StoryStatusDisplayTipsItemData
				{
					storyStatusDisplayTipsName = "星瞳",
					storyStatusDisplayID = ExprUtility.Multiply((-1691519837), (0))
				},
				new StoryStatusDisplayTipsItemData
				{
					storyStatusDisplayTipsName = "星瞳",
					storyStatusDisplayID = 10001
				}
			};
		}

		[AsyncStateMachine(typeof(<OnOpen>d__9))]
		public unsafe ETTask<bool> OnOpen(List<StoryStatusDisplayTipsItemData> p1)
		{
			<OnOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.p1 = p1;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void SearchStatusChange(List<StoryStatusDisplayTipsItemData> p1)
		{
			int num = 7;
			int num2 = default;
			string text = default;
			List<string> list = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 += 1;
					goto IL_01b0;
				case 11:
				{
					StoryStatusDisplayTipsItemData storyStatusDisplayTipsItemData = new StoryStatusDisplayTipsItemData();
					storyStatusDisplayTipsItemData.storyStatusDisplayTipsName = text;
					storyStatusDisplayTipsItemData.storyStatusDisplayID = ExprUtility.Multiply((-1691519837), (0));
					p1.Insert(0, storyStatusDisplayTipsItemData);
					return;
				}
				case 4:
					list.Add(p1[num2].storyStatusDisplayTipsName);
					goto IL_0154;
				case 1:
					if (!list.Contains(p1[num2].storyStatusDisplayTipsName))
					{
						num = 4;
						break;
					}
					goto IL_0154;
				case 10:
					num = ((num3 >= list.Count) ? 0 : 3);
					break;
				case 8:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00c5;
				case 12:
					text += list[num3];
					goto IL_0208;
				case 2:
					text = text + list[num3] + "、";
					goto IL_0208;
				case 0:
					if (text != "")
					{
						num = 11;
						break;
					}
					return;
				case 6:
					text = "";
					num3 = 0;
					goto IL_00c5;
				case 9:
					num = ((num2 < p1.Count) ? 1 : 6);
					break;
				case 3:
					num = ((num3 != p1.Count - ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 12);
					break;
				default:
					{
						list = new List<string>();
						num2 = 0;
						goto IL_01b0;
					}
					IL_01b0:
					num = 9;
					break;
					IL_0154:
					num = 5;
					break;
					IL_0208:
					num = 8;
					break;
					IL_00c5:
					num = 10;
					break;
				}
			}
		}

		private void StoryStatusDisplayTipsItemItemRenderer(int index, StoryStatusDisplayTipsItemData data, StoryStatusDisplayTipsItem item, bool select)
		{
			((StoryStatusDisplayTipsItem)(item)).UpdateStoryStatusDisplayTipsItemData((StoryStatusDisplayTipsItemData)(data));
		}

		[AsyncStateMachine(typeof(<OnOpen>d__12))]
		public unsafe ETTask<bool> OnOpen(int p5)
		{
			<OnOpen>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
