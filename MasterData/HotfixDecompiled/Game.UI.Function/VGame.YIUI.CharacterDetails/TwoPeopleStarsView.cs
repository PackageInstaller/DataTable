namespace VGame.YIUI.CharacterDetails
{
	public sealed class TwoPeopleStarsView : TwoPeopleStarsViewBase, ICharacterDetailSubView
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideStyleViewComponent>d__42 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TwoPeopleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0056;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0056;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_UIStyleViewComponent)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0056:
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
		private struct <OnCloseTween>d__36 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TwoPeopleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 8, 
						0 => 6, 
						2 => 10, 
						_ => 1, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 12:
							twoPeopleStarsView._isRightPartShow = (byte)(0) != 0;
							eTTask = ((ETTask)(((TwoPeopleStarsView)(twoPeopleStarsView)).PlayHideAnim((HideRightHash)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_0271;
						case 15:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (twoPeopleStarsView._isLeftPartShow)
							{
								num2 = 13;
								continue;
							}
							goto IL_0108;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							num2 = ((!twoPeopleStarsView._isLeftPartShow) ? 2 : 9);
							continue;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0387;
						case 2:
							if (twoPeopleStarsView._isRightPartShow)
							{
								num2 = 12;
								continue;
							}
							break;
						case 11:
							((ETTask)(eTTask)).GetResult();
							break;
						case 5:
							twoPeopleStarsView._isLeftPartShow = (byte)(0) != 0;
							twoPeopleStarsView._isRightPartShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((TwoPeopleStarsView)(twoPeopleStarsView)).PlayHideAnim((HideAllHash)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0334;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0271;
						case 0:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							((ETTask)(eTTask)).GetResult();
							break;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0334;
						case 13:
							if (twoPeopleStarsView._isRightPartShow)
							{
								num2 = 5;
								continue;
							}
							goto IL_0108;
						case 9:
							twoPeopleStarsView._isLeftPartShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((TwoPeopleStarsView)(twoPeopleStarsView)).PlayHideAnim((HideLeftHash)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0387;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0271:
							num2 = 3;
							continue;
							IL_0334:
							num2 = 11;
							continue;
							IL_0108:
							num2 = 14;
							continue;
							IL_0387:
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
		private struct <OnOpen>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public TwoPeopleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00af;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00af;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((TwoPeopleStarsView)(twoPeopleStarsView)).IsFullLevelReview = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								((TwoPeopleStarsView)(twoPeopleStarsView)).Update();
								flag = (byte)(1) != 0;
								break;
							}
							IL_00af:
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
		private struct <OnOpenTween>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TwoPeopleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							twoPeopleStarsView._isLeftPartShow = (byte)(1) != 0;
							twoPeopleStarsView._isRightPartShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							eTTask = ((ETTask)(((TwoPeopleStarsView)(twoPeopleStarsView)).PlayShowAnim((ShowAllHash)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0050:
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
		private struct <PlayFullThenLoop>d__59 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TwoPeopleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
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
							goto IL_0147;
						default:
							eTTask = ((ETTask)(((Animator)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_ComTwoPeopleStarsViewAnimator)).PlayAndWaitAnimation((FullAnimHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0147;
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
							IL_0147:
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
		private struct <PlayHideAnim>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TwoPeopleStarsView <>4__this;

			public int Hash;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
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
						int num2 = ((num == 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								if (((CharacterDetailsPanelBase)(((TwoPeopleStarsView)(twoPeopleStarsView))._panel)).u_UIPanel_Back != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_00d3;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00dc;
							default:
								list.Add(((Animator)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_ComTwoPeopleStarsViewAnimator)).PlayAndWaitAnimation((Hash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								list.Add(((TwoPeopleStarsView)(twoPeopleStarsView)).HideStyleViewComponent());
								if (((TwoPeopleStarsView)(twoPeopleStarsView))._panel != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_00d3;
							case 6:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 6;
									continue;
								}
								goto IL_00dc;
							case 5:
								list.Add(((Panel_Back)(((CharacterDetailsPanelBase)(((TwoPeopleStarsView)(twoPeopleStarsView))._panel)).u_UIPanel_Back)).PlayHideAnim());
								goto IL_00d3;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00d3:
								num2 = 0;
								continue;
								IL_00dc:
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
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
		private struct <PlayShowAnim>d__38 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TwoPeopleStarsView <>4__this;

			public int Hash;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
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
						int num2 = ((num != 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_01ba;
							case 5:
								list.Add(((CharacterDetailsPanel)(((TwoPeopleStarsView)(twoPeopleStarsView))._panel)).ShowPnlBack());
								goto IL_00c6;
							default:
								list.Add(((Animator)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_ComTwoPeopleStarsViewAnimator)).PlayAndWaitAnimation((Hash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
								list.Add(((TwoPeopleStarsView)(twoPeopleStarsView)).ShowStyleViewComponent());
								if (((TwoPeopleStarsView)(twoPeopleStarsView))._panel != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_00c6;
							case 6:
								if (((CharacterDetailsPanelBase)(((TwoPeopleStarsView)(twoPeopleStarsView))._panel)).u_UIPanel_Back != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_00c6;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01ba;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01ba:
								num2 = 3;
								continue;
								IL_00c6:
								num2 = 4;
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
									goto IL_024e;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_024e:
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
		private struct <ShowStyleViewComponent>d__41 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public TwoPeopleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 2 : 3);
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
							((UIBase)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_UIStyleViewComponent)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_004d:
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
		private struct <WaitCharacterSwitchPanelDisplay>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool active;

			public TwoPeopleStarsView <>4__this;

			public bool changeSubView;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				TwoPeopleStarsView twoPeopleStarsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 10);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num2 = ((!active) ? 2 : 1);
							continue;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a1;
						case 2:
							if (!twoPeopleStarsView._isLeftPartShow)
							{
								num2 = 14;
								continue;
							}
							break;
						case 4:
							eTTask = ((ETTask)(((Animator)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_ComTwoPeopleStarsViewAnimator)).PlayAndWaitAnimation((ShowLeftHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02e4;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_007f;
						case 1:
							if (twoPeopleStarsView._isLeftPartShow)
							{
								num2 = 13;
								continue;
							}
							break;
						default:
							num2 = ((num != (1)) ? 6 : 7);
							continue;
						case 11:
							eTTask = ((ETTask)(((Animator)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_ComTwoPeopleStarsViewAnimator)).PlayAndWaitAnimation((HideLeftHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_00a1;
						case 9:
							((GameObject)(((UnityEngine.Component)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_ComLeftPanelRectTransform)).gameObject)).SetActive((((byte)(0))) != 0);
							break;
						case 14:
							((GameObject)(((UnityEngine.Component)(((TwoPeopleStarsViewBase)(twoPeopleStarsView)).u_ComLeftPanelRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							twoPeopleStarsView._isLeftPartShow = (byte)(1) != 0;
							if (changeSubView)
							{
								num2 = 4;
								continue;
							}
							break;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							twoPeopleStarsView._isLeftPartShow = (byte)(0) != 0;
							if (changeSubView)
							{
								num2 = 11;
								continue;
							}
							goto IL_007f;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02e4;
						case 0:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a1:
							num2 = 5;
							continue;
							IL_02e4:
							num2 = 12;
							continue;
							IL_007f:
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

		private YIUI_CharacterDetailsComponent _characterDetailsComponent;

		private Dictionary<int, Item_Attribute> _attributeComponents = new Dictionary<int, Item_Attribute>();

		private List<Item_IncreaseMedal> _specialityComponents = new List<Item_IncreaseMedal>();

		private List<Item_StyleCardSmall_1> _styleComponents = new List<Item_StyleCardSmall_1>();

		private (int battleCharacterID, int styleID) _selectStyle;

		private List<BattleCharacterStyleData> _styleDataList = new List<BattleCharacterStyleData>();

		private YIUILoopScroll<BattleCharacterStyleSkillData, Item_SkillCard_1> _skillLoopScroll;

		private List<BattleCharacterStyleSkillData> _skillDataList = new List<BattleCharacterStyleSkillData>();

		private static readonly int ShowAllHash = Animator.StringToHash((string)("UI_TwoPeopleStarsView"));

		private static readonly int ShowLeftHash = Animator.StringToHash((string)("Show_L"));

		private static readonly int ShowRightHash = Animator.StringToHash((string)("Show_R"));

		private static readonly int HideAllHash = Animator.StringToHash((string)("UI_TwoPeopleStarsView_Hide"));

		private static readonly int HideLeftHash = Animator.StringToHash((string)("Hide_L"));

		private static readonly int HideRightHash = Animator.StringToHash((string)("Hide_R"));

		private static readonly int LoopAllHash = Animator.StringToHash((string)("Loop"));

		private static readonly int LoopLeftHash = Animator.StringToHash((string)("Loop_L"));

		private static readonly int LoopRightHash = Animator.StringToHash((string)("Loop_R"));

		private static readonly int FullAnimHash = Animator.StringToHash((string)("UI_Growth_Show"));

		private bool _isLeftPartShow;

		private bool _isRightPartShow;

		private bool _isFullLevelReview;

		private const int Play_ui_battle_common_select_middle = 30060;

		private const int GrowthTitleID = 300019;

		private const int MedalTitleID = 300020;

		private const int StyleTitleID = 300021;

		private const int SkillTitleID = 300022;

		private IPCharacterData IpCharacterData => ((YIUI_CharacterDetailsComponent)(_characterDetailsComponent)).IpCharacterData;

		private CharacterDetailsPanel _panel => ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<CharacterDetailsPanel>();

		public bool IsFullLevelReview
		{
			get
			{
				return _isFullLevelReview;
			}
			private set
			{
				_isFullLevelReview = value;
				((YIUI_CharacterDetailsComponent)(_characterDetailsComponent)).IsFullReview = ((value ? ((byte)1) : ((byte)0))) != 0;
			}
		}

		protected override void Initialize()
		{
			_characterDetailsComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CharacterDetailsComponent>();
			((TwoPeopleStarsViewBase)(this)).u_ComImageUIButton.btnAudioId = 30015;
			((StyleViewComponent)(((TwoPeopleStarsViewBase)(this)).u_UIStyleViewComponent)).InitSetting((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (StyleViewType)(2), (Button)(((UnityEngine.Component)(((TwoPeopleStarsViewBase)(this)).u_ComClose_StyleViewRectTransform)).GetComponent<Button>()), (Action<int, int>)(new Action<int, int>(OnStyleChange)));
			((TwoPeopleStarsView)(this)).InitAttributeComponents();
			((TwoPeopleStarsView)(this)).InitSpecialityComponents();
			((TwoPeopleStarsView)(this)).InitText();
			((TwoPeopleStarsView)(this)).RegisterEvent();
		}

		protected override void OnDestroy()
		{
			((TwoPeopleStarsView)(this)).UnRegisterEvent();
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		[AsyncStateMachine(typeof(<OnOpen>d__34))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__35))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__36))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__36 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__37))]
		private unsafe ETTask PlayHideAnim(int Hash)
		{
			<PlayHideAnim>d__37 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.Hash = Hash;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__38))]
		private unsafe ETTask PlayShowAnim(int Hash)
		{
			<PlayShowAnim>d__38 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.Hash = Hash;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateStyleViewComponent()
		{
			((StyleViewComponent)(((TwoPeopleStarsViewBase)(this)).u_UIStyleViewComponent)).SetData((((TwoPeopleStarsView)(this)).IpCharacterData.BattleCharacterID), (TeamSaveData)(null), (VGame.Battle.Model.TeamExtraBuildData)(null), (ExprUtility.Multiply((1818923289), (1456587991))), (ExprUtility.Multiply((-1691519837), (0))), ((_isFullLevelReview ? ((byte)1) : ((byte)0))) != 0, (IList<int>)(null));
		}

		private void OnStyleChange(int battleCharacterID, int styleID)
		{
			CharacterDetailsUtil.ShowStyleTips((battleCharacterID), (styleID), (cfg.ip_character.IPCharacterEnum)((int)((TwoPeopleStarsView)(this)).IpCharacterData.IP));
		}

		[AsyncStateMachine(typeof(<ShowStyleViewComponent>d__41))]
		private unsafe ETTask ShowStyleViewComponent()
		{
			<ShowStyleViewComponent>d__41 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideStyleViewComponent>d__42))]
		private unsafe ETTask HideStyleViewComponent()
		{
			<HideStyleViewComponent>d__42 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitCharacterSwitchPanelDisplay>d__43))]
		public unsafe ETTask WaitCharacterSwitchPanelDisplay(bool active, bool changeSubView = true)
		{
			<WaitCharacterSwitchPanelDisplay>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.active = active;
			obj.changeSubView = changeSubView;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventOpenAction()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((cfg.ip_character.TbCharacterDetail)(((Tables)(CfgManager.tables)).TbCharacterDetail)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((TwoPeopleStarsView)(this)).IpCharacterData.IP)) == null)
					{
						return;
					}
					break;
				case 1:
					((GameObject)(OwnerGameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterIPDetailsPanel, cfg.ip_character.IPCharacterEnum>((cfg.ip_character.IPCharacterEnum)((int)((TwoPeopleStarsView)(this)).IpCharacterData.IP), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		protected override void OnEventCloseTipsAction()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		private void Update()
		{
			((TwoPeopleStarsView)(this)).UpdateLeftInfo();
			((TwoPeopleStarsView)(this)).UpdateRightInfo();
		}

		private void InitText()
		{
			((TMP_Text)(((TwoPeopleStarsViewBase)(this)).u_ComTxt_Growth_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300019)));
			((TMP_Text)(((TwoPeopleStarsViewBase)(this)).u_ComTxt_Medal_TitleTextMeshProUGUI)).text = (string)(YIUIL10N.GetText((300020)));
		}

		private void InitAttributeComponents()
		{
			_attributeComponents = new Dictionary<int, Item_Attribute>
			{
				{
					ExprUtility.Multiply((-1691519837), (0)),
					((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_1
				},
				{
					ExprUtility.Xor((-2097817526), (-2097817525)),
					((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_2
				},
				{
					2,
					((TwoPeopleStarsViewBase)(this)).u_UIItem_Attribute_3
				}
			};
			((TwoPeopleStarsView)(this)).SetAttributeComponentActive((((byte)(0))) != 0);
		}

		private void InitSpecialityComponents()
		{
			_specialityComponents = new List<Item_IncreaseMedal>
			{
				((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_0,
				((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_1,
				((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_2,
				((TwoPeopleStarsViewBase)(this)).u_UIItem_IncreaseMedal_3
			};
			((TwoPeopleStarsView)(this)).SetSpecialityComponentActive((((byte)(0))) != 0);
		}

		private void SetAttributeComponentActive(bool active)
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, Item_Attribute>.Enumerator enumerator = _attributeComponents.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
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
								return;
							}
							break;
						}
						var (num3, _) = enumerator.Current;
						((TwoPeopleStarsView)(this)).SetAttributeComponentActive((num3), ((active ? ((byte)1) : ((byte)0))) != 0);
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
		}

		private void SetSpecialityComponentActive(bool active)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					((TwoPeopleStarsView)(this)).SetSpecialityComponentActive((num2), ((active ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					break;
				case 2:
					if (num2 < _specialityComponents.Count)
					{
						num = 1;
						continue;
					}
					return;
				}
				num = 2;
			}
		}

		private void SetAttributeComponentActive(int attributeType, bool active)
		{
			int num = 1;
			Item_Attribute value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_attributeComponents.TryGetValue(attributeType, out value))
					{
						return;
					}
					break;
				case 0:
					((UIBase)(value)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void SetSpecialityComponentActive(int index, bool active)
		{
						goto __obf_state_857_default;
			__obf_state_857_default:
				if (index >= ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_857_0;
				}
				return;
			__obf_state_857_0:
				if (index < _specialityComponents.Count)
				{
					goto __obf_state_857_1;
				}
				return;
			__obf_state_857_1:
				((UIBase)(_specialityComponents[index])).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void UpdateLeftInfo()
		{
			((TwoPeopleStarsView)(this)).UpdateLeftIcon();
			((TwoPeopleStarsView)(this)).UpdateAttributes((Dictionary<int, int>)(((TwoPeopleStarsView)(this)).IpCharacterData.Attributes));
			((TwoPeopleStarsView)(this)).UpdateSpecialities((Dictionary<int, int>)(((TwoPeopleStarsView)(this)).IpCharacterData.Specialities));
		}

		private void UpdateLeftIcon()
		{
			((ETTask)(((Image)(((TwoPeopleStarsViewBase)(this)).u_ComLeftIcon_CharacterImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)((TwoPeopleStarsView)(this)).IpCharacterData.IP), (((byte)(0))) != 0, (((byte)(1))) != 0, (ECharacterIconSize)(1)))).Coroutine();
		}

		private void UpdateAttributes(Dictionary<int, int> attributes)
		{
			int num = 0;
			int num4 = default;
			Item_Attribute value = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((TwoPeopleStarsView)(this)).SetAttributeComponentActive((((byte)(0))) != 0);
					if (attributes == null)
					{
						return;
					}
					break;
				case 1:
				{
					Dictionary<int, int>.Enumerator enumerator = attributes.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 1:
									((TwoPeopleStarsView)(this)).SetAttributeComponentActive((num4), (((byte)(1))) != 0);
									((Item_Attribute)(value)).Update((cfg.Cultivation.EAttributeType)(num4), (num5), (Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(OnClickAttributeOrMedal)));
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								default:
									(num4, num5) = enumerator.Current;
									if (_attributeComponents.TryGetValue(num4, out value))
									{
										num = 1;
										continue;
									}
									break;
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private void UpdateSpecialities(Dictionary<int, int> specialities)
		{
			int num = 0;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((TwoPeopleStarsView)(this)).SetSpecialityComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (specialities == null)
					{
						return;
					}
					break;
				case 1:
				{
					int num2 = 0;
					Dictionary<int, int>.Enumerator enumerator = specialities.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								default:
									(num5, num6) = enumerator.Current;
									if (num2 < _specialityComponents.Count)
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							((TwoPeopleStarsView)(this)).SetSpecialityComponentActive((num2), (((byte)(1))) != 0);
							((Item_IncreaseMedal)(_specialityComponents[num2])).Update((cfg.Cultivation.ESpecialityType)(num5), (num6), (Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(OnClickAttributeOrMedal)));
							num2 += 1;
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
				num = 1;
			}
		}

		private void OnUpdateCharacterFullLevelInfo(UpdateCharacterFullLevelInfo fullLevelInfo)
		{
			((TwoPeopleStarsView)(this)).UpdateAttributes((Dictionary<int, int>)(fullLevelInfo.Attributes));
			((TwoPeopleStarsView)(this)).UpdateSpecialities((Dictionary<int, int>)(fullLevelInfo.Specialities));
			((TwoPeopleStarsView)(this)).IsFullLevelReview = ((fullLevelInfo.Full ? ((byte)1) : ((byte)0))) != 0;
			((StyleViewComponent)(((TwoPeopleStarsViewBase)(this)).u_UIStyleViewComponent)).SetForceUnlockAll(((fullLevelInfo.Full ? ((byte)1) : ((byte)0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
			((ETTask)(((TwoPeopleStarsView)(this)).PlayFullThenLoop())).Coroutine();
		}

		[AsyncStateMachine(typeof(<PlayFullThenLoop>d__59))]
		private unsafe ETTask PlayFullThenLoop()
		{
			<PlayFullThenLoop>d__59 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnCharacterIncreaseSuccess(Evt_UI_OnCharacterDetialsChange evt)
		{
			((TwoPeopleStarsView)(this)).Update();
		}

		private void OnCharacterUnlockSuccess(Evt_UI_CharacterUnlocked evt)
		{
			((TwoPeopleStarsView)(this)).Update();
		}

		private void UpdateRightInfo()
		{
			((TwoPeopleStarsView)(this)).UpdateRightIcon();
			((TwoPeopleStarsView)(this)).UpdateStyleViewComponent();
		}

		private void UpdateRightIcon()
		{
			((ETTask)(((Image)(((TwoPeopleStarsViewBase)(this)).u_ComRightIcon_CharacterImage)).SetCharacterIconByID((((TwoPeopleStarsView)(this)).IpCharacterData.BattleCharacterID), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(1)))).Coroutine();
		}

		private void OnClickAttributeOrMedal(RectTransform rectTransform, string name, string desc)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(rectTransform), (string)(desc), (string)(name), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private void RegisterEvent()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<UpdateCharacterFullLevelInfo>)(new Action<UpdateCharacterFullLevelInfo>(OnUpdateCharacterFullLevelInfo)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_OnCharacterDetialsChange>)(new Action<Evt_UI_OnCharacterDetialsChange>(OnCharacterIncreaseSuccess)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CharacterUnlocked>)(new Action<Evt_UI_CharacterUnlocked>(OnCharacterUnlockSuccess)), (((byte)(0))) != 0);
		}

		private void UnRegisterEvent()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<UpdateCharacterFullLevelInfo>)(new Action<UpdateCharacterFullLevelInfo>(OnUpdateCharacterFullLevelInfo)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_OnCharacterDetialsChange>)(new Action<Evt_UI_OnCharacterDetialsChange>(OnCharacterIncreaseSuccess)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CharacterUnlocked>)(new Action<Evt_UI_CharacterUnlocked>(OnCharacterUnlockSuccess)));
		}
	}
}
