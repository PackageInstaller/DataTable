namespace VGame.YIUI.CultivationSettlement
{
	public sealed class CultivationSettlement_FinalSettlementView : CultivationSettlement_FinalSettlementViewBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AfterOpen>d__9 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_FinalSettlementView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementView cultivationSettlement_FinalSettlementView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 3 : 1);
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
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_008f;
							default:
								list.Add(((CultivationSettlement_FinalSettlementView)(cultivationSettlement_FinalSettlementView)).<>n__0());
								list.Add(((CultivationSettlement_FinalSettlementView)(cultivationSettlement_FinalSettlementView)).PlayItemShowAnim());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_008f;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_008f:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									num2 = 0;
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<__taskList>5__2 = default;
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

			public CultivationSettlement_FinalSettlementView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementView cultivationSettlement_FinalSettlementView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b4;
						default:
							eTTask = ((ETTask)(((CultivationSettlement_FinalSettlementView)(cultivationSettlement_FinalSettlementView)).PlayHideAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b4;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00b4:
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
		private struct <OnOpen>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationSettlement_FinalSettlementView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementView cultivationSettlement_FinalSettlementView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (((CultivationSettlementComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp())).ShouldShowSettleReward())
							{
								num2 = 3;
								continue;
							}
							goto IL_00d3;
						case 3:
							((CultivationSettlement_FinalSettlementView)(cultivationSettlement_FinalSettlementView)).BuildData();
							goto IL_00d3;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((YIUILoopScroll<FinalSettlementItemData, CultivationSettlement_FinalSettlementItem>)(cultivationSettlement_FinalSettlementView._loop)).SetDataRefresh((IList<FinalSettlementItemData>)(cultivationSettlement_FinalSettlementView._data));
							eTTask = ((ETTask)(((CultivationSettlement_FinalSettlementView)(cultivationSettlement_FinalSettlementView)).AfterOpen())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00df;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00d3:
							num2 = 4;
							continue;
							IL_00df:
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
		private struct <OnOpenTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_FinalSettlementView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementView cultivationSettlement_FinalSettlementView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30226), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 0 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((CultivationSettlement_FinalSettlementView)(cultivationSettlement_FinalSettlementView)).<>n__0());
								list.Add(((YIUI_CultivationSettlementComponent)(cultivationSettlement_FinalSettlementView.yiuiCmp)).PlayPendingBgShow());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_011e;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_011e;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_011e:
								num2 = 2;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_01e9;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_01e9:
							num2 = 0;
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <PlayHideAnimation>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_FinalSettlementView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementView cultivationSettlement_FinalSettlementView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 2 : 1);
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
							default:
								list.Add(((CultivationSettlement_FinalSettlementView)(cultivationSettlement_FinalSettlementView)).<>n__1());
								list.Add(((CultivationSettlement_FinalSettlementView)(cultivationSettlement_FinalSettlementView)).PlayItemHideAnim());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0092;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0092;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									((YIUI_CultivationSettlementComponent)(cultivationSettlement_FinalSettlementView.yiuiCmp)).ExecuteSequence();
									break;
								}
								IL_0092:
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
									goto IL_0194;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0194:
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
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <PlayItemHideAnim>d__15 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_FinalSettlementView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementView cultivationSettlement_FinalSettlementView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__taskList>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num != 0) ? 8 : 2);
						ETTask eTTask = default;
						CultivationSettlement_FinalSettlementItem cultivationSettlement_FinalSettlementItem = default;
						int num3 = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_0183;
							case 4:
								list.Add(((CultivationSettlement_FinalSettlementItem)(cultivationSettlement_FinalSettlementItem)).PlayHideAnim());
								goto IL_0177;
							case 5:
								num2 = ((num3 >= ((Transform)(((YIUILoopScroll<FinalSettlementItemData, CultivationSettlement_FinalSettlementItem>)(cultivationSettlement_FinalSettlementView._loop)).Content)).childCount) ? 1 : 0);
								continue;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0183;
							case 0:
								cultivationSettlement_FinalSettlementItem = ((YIUILoopScroll<FinalSettlementItemData, CultivationSettlement_FinalSettlementItem>)(cultivationSettlement_FinalSettlementView._loop)).GetItemByIndex((num3), (((byte)(1))) != 0);
								if (cultivationSettlement_FinalSettlementItem != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_0177;
							case 7:
								num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_013b;
							default:
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_013b;
							case 6:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_013b:
								num2 = 5;
								continue;
								IL_0177:
								num2 = 7;
								continue;
								IL_0183:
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
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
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
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<__taskList>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__taskList>5__2 = default;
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
		private struct <PlayItemShowAnim>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationSettlement_FinalSettlementView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationSettlement_FinalSettlementView cultivationSettlement_FinalSettlementView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00db;
						default:
							eTTask = ((ETTask)(((YIUILoopScroll<FinalSettlementItemData, CultivationSettlement_FinalSettlementItem>)(cultivationSettlement_FinalSettlementView._loop)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00db;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00db:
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

		private YIUI_CultivationSettlementComponent yiuiCmp;

		private List<FinalSettlementItemData> _data = new List<FinalSettlementItemData>();

		private YIUILoopScroll<FinalSettlementItemData, CultivationSettlement_FinalSettlementItem> _loop;

		private const int Play_ui_system_script_common_end_result = 30226;

		protected override void Initialize()
		{
			yiuiCmp = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationSettlementComponent>();
			_loop = new YIUILoopScroll<FinalSettlementItemData, CultivationSettlement_FinalSettlementItem>(((CultivationSettlement_FinalSettlementViewBase)(this)).u_ComLoopScrollVerticalLoopVerticalScrollRect, ItemRender);
		}

		private void ItemRender(int index, FinalSettlementItemData data, CultivationSettlement_FinalSettlementItem item, bool select)
		{
			((CultivationSettlement_FinalSettlementItem)(item)).SetData((FinalSettlementItemData)(data));
		}

		protected override void OnDestroy()
		{
			_data.Clear();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__7))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void BuildDataTest()
		{
			int num = 25;
			int num2 = default;
			int num5 = default;
			List<cfg.Cultivation.CInquiryTask> list5 = default;
			int num7 = default;
			int num4 = default;
			List<CItemConf> list7 = default;
			int num10 = default;
			int num3 = default;
			List<ReflectionBriefCardData> list = default;
			List<CItemConf> list2 = default;
			int num8 = default;
			int num9 = default;
			List<int> list6 = default;
			List<ItemData> list3 = default;
			int num6 = default;
			List<cfg.Board.CBoard> list4 = default;
			while (true)
			{
				int num11;
				switch (num)
				{
				case 20:
					if (num2 >= num5)
					{
						goto IL_0368;
					}
					num = 8;
					break;
				case 7:
				{
					FinalSettlementItemData_Normal item5 = new FinalSettlementItemData_Normal(Lang.GetText((((cfg.Cultivation.CInquiryTask)(list5[num7])).InquiryTextID), (((byte)(0))) != 0));
					_data.Add(item5);
					num7 += 1;
					goto IL_00b1;
				}
				case 18:
					if (num4 >= list7.Count)
					{
						goto IL_030c;
					}
					num = 32;
					break;
				case 3:
					if (ItemHelper.GetChessCfgByItemID((((CItemConf)(list7[num4])).Id)) != null)
					{
						num = 12;
						break;
					}
					goto IL_05e2;
				case 23:
					num10 = num3;
					num7 = 0;
					goto IL_00b1;
				case 5:
					if (list.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_0097;
				case 2:
					if (list2.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 24;
						break;
					}
					goto IL_0368;
				case 11:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_04cc;
				case 31:
					num3 = ((list5.Count >= 3) ? 3 : list5.Count);
					num = 23;
					break;
				case 27:
					num11 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0687;
				case 0:
					num8 = 13001;
					num9 = 0;
					goto IL_0318;
				case 24:
					if (list2.Count >= 4)
					{
						num = 27;
						break;
					}
					num11 = list2.Count;
					goto IL_0687;
				default:
					_data.Clear();
					list5 = ((cfg.Cultivation.TbInquiryTask)(((Tables)(CfgManager.tables)).TbInquiryTask)).DataList;
					if (list5 != null)
					{
						num = 30;
						break;
					}
					goto IL_00bd;
				case 15:
					if (num9 < 5)
					{
						num = 29;
						break;
					}
					goto IL_041c;
				case 6:
					if (num7 < num10)
					{
						num = 7;
						break;
					}
					goto IL_00bd;
				case 9:
					list = new List<ReflectionBriefCardData>();
					list7 = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).DataList;
					if (list7 != null)
					{
						num = 16;
						break;
					}
					goto IL_030c;
				case 19:
				{
					FinalSettlementItemData_ComplexCoreBox item6 = new FinalSettlementItemData_ComplexCoreBox(list6);
					_data.Add(item6);
					return;
				}
				case 1:
					list3 = new List<ItemData>();
					list2 = ((TbItemConf)(((Tables)(CfgManager.tables)).TbItemConf)).DataList;
					if (list2 != null)
					{
						num = 2;
						break;
					}
					goto IL_0368;
				case 29:
					list6.Add(num8);
					num8 = ExprUtility.Add((num8), (1));
					num9 += 1;
					goto IL_0318;
				case 16:
					if (list7.Count > 0)
					{
						num = 22;
						break;
					}
					goto IL_030c;
				case 21:
					if (list3.Count > 0)
					{
						num = 14;
						break;
					}
					goto IL_027a;
				case 26:
					num5 = num6;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02f4;
				case 30:
					if (list5.Count > 0)
					{
						num = 31;
						break;
					}
					goto IL_00bd;
				case 32:
					if (list.Count <= 5)
					{
						num = 3;
						break;
					}
					goto IL_030c;
				case 13:
					list6 = new List<int>();
					list4 = ((cfg.Board.TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).DataList;
					if (list4 != null)
					{
						num = 17;
						break;
					}
					goto IL_041c;
				case 10:
				{
					ReflectionBriefCardData item4 = new ReflectionBriefCardData
					{
						ChessID = ((CItemConf)(list7[num4])).Id,
						Level = (1)
					};
					list.Add(item4);
					goto IL_05e2;
				}
				case 22:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_04cc;
				case 12:
					if (list.Count < 5)
					{
						num = 10;
						break;
					}
					goto IL_05e2;
				case 28:
					if (list6.Count > 0)
					{
						num = 19;
						break;
					}
					return;
				case 14:
				{
					FinalSettlementItemData_ComplexGoods item3 = new FinalSettlementItemData_ComplexGoods(list3);
					_data.Add(item3);
					goto IL_027a;
				}
				case 17:
					if (list4.Count > 0)
					{
						num = 0;
						break;
					}
					goto IL_041c;
				case 8:
				{
					ItemData itemData = new ItemData();
					((ItemData)(itemData)).ItemID = (((CItemConf)(list2[num2])).Id);
					((ItemData)(itemData)).Count = (1);
					ItemData item2 = itemData;
					list3.Add(item2);
					num2 += 1;
					goto IL_02f4;
				}
				case 4:
					{
						FinalSettlementItemData_ComplexCards item = new FinalSettlementItemData_ComplexCards(list);
						_data.Add(item);
						goto IL_0097;
					}
					IL_030c:
					num = 5;
					break;
					IL_0368:
					num = 21;
					break;
					IL_04cc:
					num = 18;
					break;
					IL_02f4:
					num = 20;
					break;
					IL_027a:
					num = 13;
					break;
					IL_00b1:
					num = 6;
					break;
					IL_0097:
					num = 1;
					break;
					IL_041c:
					num = 28;
					break;
					IL_00bd:
					num = 9;
					break;
					IL_05e2:
					num = 11;
					break;
					IL_0318:
					num = 15;
					break;
					IL_0687:
					num6 = num11;
					num = 26;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<AfterOpen>d__9))]
		private unsafe ETTask AfterOpen()
		{
			<AfterOpen>d__9 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__10))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__10 obj = default;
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

		private void BuildData()
		{
			List<int> list = default;
			object obj = default;
			CultivationSettlementComponent cultivationSettlementComponent = default;
			CultivationCycleSettleData cultivationCycleSettleData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					list = (List<int>)obj;
					if (list != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					if (list.Count > 0)
					{
						num = 1;
						continue;
					}
					break;
				default:
					_data.Clear();
					cultivationSettlementComponent = ((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).SettlementComp();
					cultivationCycleSettleData = ((CultivationSettlementComponent)(cultivationSettlementComponent)).GetCycleData();
					obj = cultivationCycleSettleData?.AchievedInvestigateTaskList;
					num = 0;
					continue;
				case 1:
				{
					List<int>.Enumerator enumerator = list.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0143:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_00be;
								}
								int current = enumerator.Current;
								FinalSettlementItemData_Normal item = new FinalSettlementItemData_Normal(Lang.GetText((((cfg.Cultivation.CInquiryTask)(((cfg.Cultivation.TbInquiryTask)(((Tables)(CfgManager.tables)).TbInquiryTask)).GetOrDefault((current)))).InquiryTextID), (((byte)(0))) != 0));
								_data.Add(item);
								goto IL_0143;
								continue;
								end_IL_00be:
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
					break;
				}
				}
				break;
			}
			object obj2 = cultivationCycleSettleData?.UnlockedChessList;
			num = 2;
			List<ReflectionBriefCardData> list4 = default;
			List<ItemData> list2 = default;
			List<int> list3 = default;
			object obj3 = default;
						goto __obf_state_726_default;
			__obf_state_726_default:
				list4 = (List<ReflectionBriefCardData>)obj2;
				if (list4 != null)
				{
					goto __obf_state_726_8;
				}
				goto IL_02d4;
			__obf_state_726_3:
				{
					FinalSettlementItemData_ComplexCards item3 = new FinalSettlementItemData_ComplexCards(list4);
					_data.Add(item3);
					goto IL_02d4;
				}
			__obf_state_726_1:
				list2 = ((CultivationSettlementComponent)(cultivationSettlementComponent)).GetSettleRewards();
				if (list2 != null)
				{
					goto __obf_state_726_0;
				}
				goto IL_02b6;
			__obf_state_726_5:
				{
					FinalSettlementItemData_ComplexCoreBox item4 = new FinalSettlementItemData_ComplexCoreBox(list3);
					_data.Add(item4);
					return;
				}
			__obf_state_726_8:
				if (list4.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_726_3;
				}
				goto IL_02d4;
			__obf_state_726_0:
				if (list2.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_726_7;
				}
				goto IL_02b6;
			__obf_state_726_6:
				if (list3.Count > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_726_5;
				}
				return;
			__obf_state_726_4:
				list3 = (List<int>)obj3;
				if (list3 != null)
				{
					goto __obf_state_726_6;
				}
				return;
			__obf_state_726_7:
				{
					FinalSettlementItemData_ComplexGoods item2 = new FinalSettlementItemData_ComplexGoods(list2);
					_data.Add(item2);
					goto IL_02b6;
				}
			IL_02b6:
				obj3 = cultivationCycleSettleData?.UnlockedCellBoxList;
				goto __obf_state_726_4;
			IL_02d4:
				goto __obf_state_726_1;


		}

		[AsyncStateMachine(typeof(<PlayHideAnimation>d__13))]
		private unsafe ETTask PlayHideAnimation()
		{
			<PlayHideAnimation>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayItemShowAnim>d__14))]
		private unsafe ETTask PlayItemShowAnim()
		{
			<PlayItemShowAnim>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayItemHideAnim>d__15))]
		private unsafe ETTask PlayItemHideAnim()
		{
			<PlayItemHideAnim>d__15 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
