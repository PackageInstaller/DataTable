namespace VGame.YIUI.CharacterDetails
{
	public sealed class CultivationStarsView : CultivationStarsViewBase, ICharacterDetailSubView
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Comparison<cfg.Cultivation.CCultivationStatus> <>9__44_0;

			internal int <UpdateAllStatus>b__44_0(cfg.Cultivation.CCultivationStatus a, cfg.Cultivation.CCultivationStatus b)
			{
				int num = 0;
				int num2 = default;
				int num3 = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((cfg.Cultivation.CCultivationStatus)(a)).ID.CompareTo(((cfg.Cultivation.CCultivationStatus)(b)).ID);
					case 2:
						return num2.CompareTo(num3);
					}
					num2 = GetPriority((cfg.Cultivation.CCultivationStatus)(a));
					num3 = GetPriority((cfg.Cultivation.CCultivationStatus)(b));
					num = ((num2 == num3) ? 1 : 2);
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideAnim>d__32 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStarsView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStarsView cultivationStarsView = <>4__this;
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
						int num2 = ((num == 0) ? 4 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 0:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_015a;
							default:
								list.Add(((CultivationStarsView)(cultivationStarsView)).HideAnimInternal());
								if (((CultivationStarsView)(cultivationStarsView))._panel != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0188;
							case 5:
								if (((CharacterDetailsPanelBase)(((CultivationStarsView)(cultivationStarsView))._panel)).u_UIPanel_Back != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_0188;
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_015a;
							case 3:
								list.Add(((Panel_Back)(((CharacterDetailsPanelBase)(((CultivationStarsView)(cultivationStarsView))._panel)).u_UIPanel_Back)).PlayHideAnim());
								goto IL_0188;
							case 6:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_015a:
								num2 = 6;
								continue;
								IL_0188:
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
								if (num < 0)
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
		private struct <HideAnimInternal>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStarsView cultivationStarsView = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 9, 
						2 => 5, 
						1 => 6, 
						_ => 3, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (cultivationStarsView._isRightPartShow)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0037;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01a4;
						case 10:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 13:
							num2 = ((!cultivationStarsView._isLeftPartShow) ? 1 : 14);
							break;
						case 11:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 8:
							cultivationStarsView._isRightPartShow = (byte)(0) != 0;
							eTTask = ((ETTask)(((Animator)(((CultivationStarsViewBase)(cultivationStarsView)).u_ComCultivationStarsViewAnimator)).PlayAndWaitAnimation((HideRightHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								break;
							}
							goto IL_027b;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_027b;
						case 0:
							cultivationStarsView._isLeftPartShow = (byte)(0) != 0;
							cultivationStarsView._isRightPartShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((Animator)(((CultivationStarsViewBase)(cultivationStarsView)).u_ComCultivationStarsViewAnimator)).PlayAndWaitAnimation((HideAllHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								break;
							}
							goto IL_0106;
						case 2:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 4:
							if (cultivationStarsView._isRightPartShow)
							{
								num2 = 0;
								break;
							}
							goto IL_036b;
						case 14:
							cultivationStarsView._isLeftPartShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							eTTask = ((ETTask)(((Animator)(((CultivationStarsViewBase)(cultivationStarsView)).u_ComCultivationStarsViewAnimator)).PlayAndWaitAnimation((HideLeftHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								break;
							}
							goto IL_01a4;
						default:
							if (cultivationStarsView._isLeftPartShow)
							{
								num2 = 4;
								break;
							}
							goto IL_036b;
						case 9:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0106;
							}
							IL_036b:
							num2 = 13;
							break;
							IL_01a4:
							num2 = 12;
							break;
							IL_0106:
							num2 = 2;
							break;
							IL_027b:
							num2 = 11;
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
		private struct <OnCloseTween>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStarsView cultivationStarsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((CultivationStarsView)(cultivationStarsView)).HideAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_004d;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_004d;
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
		private struct <OnOpen>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStarsView cultivationStarsView = <>4__this;
				bool flag;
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
							goto IL_00e5;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e5;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								((CultivationStarsView)(cultivationStarsView)).Update();
								flag = (byte)(1) != 0;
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
		private struct <OnOpenTween>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStarsView cultivationStarsView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cd;
						default:
							cultivationStarsView._isLeftPartShow = (byte)(1) != 0;
							cultivationStarsView._isRightPartShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							eTTask = ((ETTask)(((CultivationStarsView)(cultivationStarsView)).PlayShowAnim())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00cd;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cd:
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
		private struct <PlayShowAnim>d__31 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationStarsView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStarsView cultivationStarsView = <>4__this;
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
							case 4:
								list.Add(((Panel_Back)(((CharacterDetailsPanelBase)(((CultivationStarsView)(cultivationStarsView))._panel)).u_UIPanel_Back)).PlayShowAnim());
								goto IL_01cf;
							default:
								list.Add(((Animator)(((CultivationStarsViewBase)(cultivationStarsView)).u_ComCultivationStarsViewAnimator)).PlayAndWaitAnimation((ShowAllHash), (1913848805), (1908845755), (0), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
								if (((CultivationStarsView)(cultivationStarsView))._panel != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_01cf;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01db;
							case 5:
								if (((CharacterDetailsPanelBase)(((CultivationStarsView)(cultivationStarsView))._panel)).u_UIPanel_Back != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_01cf;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_01db;
							case 6:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01cf:
								num2 = 2;
								continue;
								IL_01db:
								num2 = 6;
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
								if (num < 0)
								{
									goto IL_0247;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0247:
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
		private struct <WaitCharacterSwitchPanelDisplay>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool active;

			public CultivationStarsView <>4__this;

			public bool changeSubView;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationStarsView cultivationStarsView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 9 : 14);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							cultivationStarsView._isLeftPartShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (changeSubView)
							{
								num2 = 3;
								continue;
							}
							goto IL_024c;
						case 0:
							if (cultivationStarsView._isLeftPartShow)
							{
								num2 = 7;
								continue;
							}
							goto end_IL_0037;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0037;
						case 1:
							eTTask = ((ETTask)(((Animator)(((CultivationStarsViewBase)(cultivationStarsView)).u_ComCultivationStarsViewAnimator)).PlayAndWaitAnimation((ShowLeftHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							break;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b8;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 11:
							((GameObject)(((UnityEngine.Component)(((CultivationStarsViewBase)(cultivationStarsView)).u_ComLeftPanelRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							goto end_IL_0037;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 2);
							continue;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 6:
							((ETTask)(eTTask)).GetResult();
							goto IL_024c;
						case 12:
							if (!cultivationStarsView._isLeftPartShow)
							{
								num2 = 10;
								continue;
							}
							goto end_IL_0037;
						case 2:
							num2 = ((!active) ? 12 : 0);
							continue;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							((GameObject)(((UnityEngine.Component)(((CultivationStarsViewBase)(cultivationStarsView)).u_ComLeftPanelRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							cultivationStarsView._isLeftPartShow = (byte)(1) != 0;
							if (changeSubView)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 3:
							{
								eTTask = ((ETTask)(((Animator)(((CultivationStarsViewBase)(cultivationStarsView)).u_ComCultivationStarsViewAnimator)).PlayAndWaitAnimation((HideLeftHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 13;
									continue;
								}
								goto IL_00b8;
							}
							IL_00b8:
							num2 = 6;
							continue;
							IL_024c:
							num2 = 11;
							continue;
						}
						num2 = 4;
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

		private CharacterComponent _characterComponent;

		private YIUI_CharacterDetailsComponent _characterDetailsComponent;

		private Dictionary<int, Item_Attribute> _attributeComponents = new Dictionary<int, Item_Attribute>();

		private List<Item_IncreaseMedal> _specialityComponents = new List<Item_IncreaseMedal>();

		private readonly List<CultivationCharacterStatusData> _statuses = new List<CultivationCharacterStatusData>();

		private PooledUIElementCollection<CultivationStatusBrief> _statusBriefs;

		private List<cfg.Cultivation.CCultivationStatus> statuses = new List<cfg.Cultivation.CCultivationStatus>();

		private RectTransform _statusDetailRect;

		private static readonly int ShowAllHash = Animator.StringToHash((string)("UI_CultivationStarsView"));

		private static readonly int ShowLeftHash = Animator.StringToHash((string)("Show_L"));

		private static readonly int ShowRightHash = Animator.StringToHash((string)("Show_R"));

		private static readonly int HideAllHash = Animator.StringToHash((string)("UI_CultivationStarsView_Hide"));

		private static readonly int HideLeftHash = Animator.StringToHash((string)("Hide_L"));

		private static readonly int HideRightHash = Animator.StringToHash((string)("Hide_R"));

		private static readonly int FullAnimHash = Animator.StringToHash((string)("UI_CultivationStarsView_Growth_Show"));

		private const int Play_ui_system_common_detail_pop = 30024;

		private bool _isLeftPartShow;

		private bool _isRightPartShow;

		private int statusIndex = -1;

		private RectTransform _ClickAttributeRect;

		private IPCharacterData IpCharacterData => ((YIUI_CharacterDetailsComponent)(_characterDetailsComponent)).IpCharacterData;

		private CharacterDetailsPanel _panel => ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<CharacterDetailsPanel>();

		protected override void Initialize()
		{
			_characterDetailsComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CharacterDetailsComponent>();
			((CultivationStarsView)(this)).InitAttributeComponents();
			((CultivationStarsView)(this)).InitSpecialityComponents();
			((CultivationStarsView)(this)).InitStatusComponent();
			((CultivationStarsView)(this)).RegisterEvent();
			_characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
			((CultivationStarsView)(this)).UnRegisterEvent();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__28))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__29))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__30))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__31))]
		private unsafe ETTask PlayShowAnim()
		{
			<PlayShowAnim>d__31 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideAnim>d__32))]
		private unsafe ETTask HideAnim()
		{
			<HideAnim>d__32 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideAnimInternal>d__33))]
		private unsafe ETTask HideAnimInternal()
		{
			<HideAnimInternal>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitCharacterSwitchPanelDisplay>d__34))]
		public unsafe ETTask WaitCharacterSwitchPanelDisplay(bool active, bool changeSubView = true)
		{
			<WaitCharacterSwitchPanelDisplay>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.active = active;
			obj.changeSubView = changeSubView;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void InitStatusComponent()
		{
			_statusBriefs = ((YIUIAsyncObjectPoolManager)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).AsyncPoolMgr)).CreateCollection<CultivationStatusBrief>((UIBase)(this), (4));
		}

		private void InitAttributeComponents()
		{
			_attributeComponents = new Dictionary<int, Item_Attribute>
			{
				{
					0,
					((CultivationStarsViewBase)(this)).u_UIItem_Attribute_1
				},
				{
					ExprUtility.Xor((-2097817526), (-2097817525)),
					((CultivationStarsViewBase)(this)).u_UIItem_Attribute_2
				},
				{
					2,
					((CultivationStarsViewBase)(this)).u_UIItem_Attribute_3
				}
			};
			((CultivationStarsView)(this)).SetAttributeComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void InitSpecialityComponents()
		{
			_specialityComponents = new List<Item_IncreaseMedal>
			{
				((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_0,
				((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_1,
				((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_2,
				((CultivationStarsViewBase)(this)).u_UIItem_IncreaseMedal_3
			};
			((CultivationStarsView)(this)).SetSpecialityComponentActive((((byte)(0))) != 0);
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
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						var (num3, _) = enumerator.Current;
						((CultivationStarsView)(this)).SetAttributeComponentActive((num3), ((active ? ((byte)1) : ((byte)0))) != 0);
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
			int num2 = default;
						goto __obf_state_855_default;
			__obf_state_855_default:
				num2 = 0;
				goto IL_0038;
			__obf_state_855_2:
				if (num2 < _specialityComponents.Count)
				{
					goto __obf_state_855_0;
				}
				return;
			__obf_state_855_0:
				{
					((CultivationStarsView)(this)).SetSpecialityComponentActive((num2), ((active ? ((byte)1) : ((byte)0))) != 0);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0038;
				}
			IL_0038:
				goto __obf_state_855_2;


		}

		private void SetAttributeComponentActive(int attributeType, bool active)
		{
			int num = 0;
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
				case 1:
					((UIBase)(value)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void SetSpecialityComponentActive(int index, bool active)
		{
						goto __obf_state_856_default;
			__obf_state_856_default:
				if (index >= 0)
				{
					goto __obf_state_856_2;
				}
				return;
			__obf_state_856_2:
				if (index >= _specialityComponents.Count)
				{
					return;
				}
				goto __obf_state_856_1;
			__obf_state_856_1:
				((UIBase)(_specialityComponents[index])).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void Update()
		{
			((CultivationStarsView)(this)).UpdateSelectedCharacter();
		}

		private void UpdateSelectedCharacter()
		{
			((CultivationStarsView)(this)).UpdateNameAndIcon();
			((CultivationStarsView)(this)).UpdateAttributes((Dictionary<int, int>)(((CultivationStarsView)(this)).IpCharacterData.Attributes));
			((CultivationStarsView)(this)).UpdateSpecialities((Dictionary<int, int>)(((CultivationStarsView)(this)).IpCharacterData.Specialities));
			((CultivationStarsView)(this)).UpdateAllStatus((cfg.ip_character.IPCharacterEnum)((int)((CultivationStarsView)(this)).IpCharacterData.IP), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
		}

		private void UpdateAllStatus(cfg.ip_character.IPCharacterEnum ip, bool fullReview = false, bool refreshComponents = true)
		{
			int num = 6;
			cfg.Cultivation.CCultivationStatus cCultivationStatus2 = default;
			int num4 = default;
			int num6 = default;
			cfg.Cultivation.CCultivationStatus cCultivationStatus = default;
			int num5 = default;
			cfg.Cultivation.CultivateStatusTypeCharacterExclusive cultivateStatusTypeCharacterExclusive = default;
			cfg.Cultivation.CCultivationStatus current = default;
			List<cfg.Cultivation.CCultivationStatus> list = default;
			Comparison<cfg.Cultivation.CCultivationStatus> comparison = default;
			while (true)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 3:
					num2 = ((CultivationStarsView)(this)).GetMaxStarLevel((cfg.ip_character.IPCharacterEnum)((int)ip));
					goto IL_01be;
				case 1:
					statuses.Add(cCultivationStatus2);
					goto IL_0183;
				default:
					statuses.Clear();
					num = ((!fullReview) ? 9 : 3);
					break;
				case 7:
				{
					int num9 = ((CultivationStarsView)(this)).ResolveInitStatusId(((fullReview ? ((byte)1) : ((byte)0))) != 0, (num4));
					cCultivationStatus2 = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((num9));
					if (cCultivationStatus2 != null)
					{
						num = 1;
						break;
					}
					goto IL_0183;
				}
				case 9:
					num2 = ((CultivationStarsView)(this)).IpCharacterData.Level;
					goto IL_01be;
				case 5:
				{
					int num7 = num6;
					int num8 = CultivationStarsView.GetUpgradeStatusId((cfg.ip_character.IPCharacterEnum)((int)ip), (num7), (((byte)(1))) != 0);
					cCultivationStatus = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).GetOrDefault((num8));
					if (cCultivationStatus != null)
					{
						num = 0;
						break;
					}
					goto IL_008d;
				}
				case 4:
					num4 = num5;
					if (!fullReview)
					{
						num = 10;
						break;
					}
					goto IL_013f;
				case 0:
					statuses.Add(cCultivationStatus);
					goto IL_008d;
				case 2:
					num3 = Mathf.Max((num4), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01cc;
				case 10:
					if (!((CultivationStarsView)(this)).IpCharacterData.Unlocked)
					{
						num = 2;
						break;
					}
					goto IL_013f;
				case 8:
					{
						List<cfg.Cultivation.CCultivationStatus>.Enumerator enumerator = ((cfg.Cultivation.TbCultivationStatus)(((Tables)(CfgManager.tables)).TbCultivationStatus)).DataList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0244:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (((cfg.Cultivation.CultivateStatusTypeCharacterExclusive)(cultivateStatusTypeCharacterExclusive)).CharacterId == ip)
										{
											num = 3;
											continue;
										}
										break;
									case 3:
										statuses.Add(current);
										break;
									default:
										current = enumerator.Current;
										cultivateStatusTypeCharacterExclusive = ((cfg.Cultivation.CCultivationStatus)(current)).StatusType as cfg.Cultivation.CultivateStatusTypeCharacterExclusive;
										if (cultivateStatusTypeCharacterExclusive != null)
										{
											num = 2;
											continue;
										}
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_0208;
									}
									goto IL_0244;
									continue;
									end_IL_0208:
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
						num = 3;
						while (true)
						{
							List<cfg.Cultivation.CCultivationStatus> list2;
							Comparison<cfg.Cultivation.CCultivationStatus> comparison2;
							switch (num)
							{
							case 1:
								list2 = list;
								comparison2 = (<>c.<>9__44_0 = (cfg.Cultivation.CCultivationStatus a, cfg.Cultivation.CCultivationStatus b) =>
								{
									int num10 = 0;
									int num11 = default;
									int num12 = default;
									while (true)
									{
										switch (num10)
										{
										case 1:
											return ((cfg.Cultivation.CCultivationStatus)(a)).ID.CompareTo(((cfg.Cultivation.CCultivationStatus)(b)).ID);
										default:
											num11 = GetPriority((cfg.Cultivation.CCultivationStatus)(a));
											num12 = GetPriority((cfg.Cultivation.CCultivationStatus)(b));
											num10 = ((num11 == num12) ? 1 : 2);
											break;
										case 2:
											return num11.CompareTo(num12);
										}
									}
								});
								goto IL_034e;
							case 2:
								((CultivationStarsView)(this)).UpdateStatusComponent();
								return;
							default:
								list2 = statuses;
								comparison2 = <>c.<>9__44_0;
								if (comparison2 == null)
								{
									comparison = comparison2;
									list = list2;
									num = 1;
									break;
								}
								goto IL_034e;
							case 0:
								{
									list.Sort(comparison);
									if (refreshComponents)
									{
										num = 2;
										break;
									}
									return;
								}
								IL_034e:
								comparison = comparison2;
								list = list2;
								num = 0;
								break;
							}
						}
					}
					IL_0183:
					num = 8;
					break;
					IL_01be:
					num5 = num2;
					num = 4;
					break;
					IL_013f:
					num3 = num4;
					goto IL_01cc;
					IL_01cc:
					num6 = num3;
					num = 5;
					break;
					IL_008d:
					num = 7;
					break;
				}
			}
		}

		private void UpdateStatusComponent()
		{
			switch (0)
			{
			default:
			{
				cfg.Cultivation.CCultivationStatus cCultivationStatus = null;
				List<cfg.Cultivation.CCultivationStatus> list = new List<cfg.Cultivation.CCultivationStatus>();
				List<cfg.Cultivation.CCultivationStatus>.Enumerator enumerator = statuses.GetEnumerator();
				int num;
				try
				{
					cfg.Cultivation.CCultivationStatus current = default;
					while (true)
					{
						IL_007d:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (((cfg.Cultivation.CCultivationStatus)(current)).StatusType is cfg.Cultivation.CultivateStatusTypeLeader)
								{
									num = 2;
									continue;
								}
								goto IL_00b6;
							default:
								current = enumerator.Current;
								if (cCultivationStatus == null)
								{
									num = 3;
									continue;
								}
								goto IL_00b6;
							case 2:
								cCultivationStatus = current;
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								goto end_IL_003a;
							case 0:
								{
									list.Add(current);
									break;
								}
								IL_00b6:
								num = 0;
								continue;
							}
							goto IL_007d;
							continue;
							end_IL_003a:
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
				num = ((cCultivationStatus == null) ? 0 : 1);
				while (true)
				{
					switch (num)
					{
					default:
						((UIBase)(((CultivationStarsViewBase)(this)).u_UIStatus)).SetActive((((byte)(1))) != 0);
						((CultivationStatusBrief)(((CultivationStarsViewBase)(this)).u_UIStatus)).UpdateCultivationStatus((cfg.Cultivation.CCultivationStatus)(cCultivationStatus));
						break;
					case 0:
						((UIBase)(((CultivationStarsViewBase)(this)).u_UIStatus)).SetActive((((byte)(0))) != 0);
						break;
					case 2:
						((ETTask<YIUIAsyncMatchResult>)(YIUIMatchUIElementHelper.MatchAsync((IReadOnlyList<cfg.Cultivation.CCultivationStatus>)(list), (PooledUIElementCollection<CultivationStatusBrief>)(_statusBriefs), (Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief, int>)(new Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief, int>(SetStatusBriefDataAction)), (RectTransform)(((CultivationStarsViewBase)(this)).u_ComSpecial_StatusRectTransform), (default)))).Coroutine();
						((CultivationStarsView)(this)).RefreshStatusGroupActive((((cCultivationStatus != null) ? ((byte)1) : ((byte)0))) != 0, (((list.Count > ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
						return;
					}
					num = 2;
				}
			}
			}
		}

		private void SetStatusBriefDataAction(cfg.Cultivation.CCultivationStatus data, CultivationStatusBrief item, int index)
		{
			((CultivationStatusBriefBase)(item)).u_ComCultivationStatusBriefUIButton.btnAudioId = 30024;
			((CultivationStatusBrief)(item)).SetCultivationStatusClick((Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief>)(new Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief>(ShowStatusDetail)));
			((CultivationStatusBrief)(item)).UpdateCultivationStatus((cfg.Cultivation.CCultivationStatus)(data));
		}

		private int ResolveInitStatusId(bool fullReview, int starLevel)
		{
			int num;
			if (!fullReview)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((CultivationStarsView)(this)).IpCharacterData.InitStatusId;
				case 0:
					return CultivationStarsView.GetUpgradeStatusId((cfg.ip_character.IPCharacterEnum)((int)((CultivationStarsView)(this)).IpCharacterData.IP), (starLevel), (((byte)(0))) != 0);
				}
				if (((CultivationStarsView)(this)).IpCharacterData.InitStatusId <= ExprUtility.Multiply((-1691519837), (0)))
				{
					break;
				}
				num = 1;
			}
			goto IL_0054;
		}

		private int GetMaxStarLevel(cfg.ip_character.IPCharacterEnum ip)
		{
			int num = 0;
			cfg.ip_character.CUpgradeIPCharacter cUpgradeIPCharacter = default;
			object obj = default;
			cfg.ip_character.UpgradeIPCharacterAttr current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					if (((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).UpgradeIPCharacterAttrList.Count == 0)
					{
						goto IL_0099;
					}
					num = 4;
					break;
				case 3:
					return ((CultivationStarsView)(this)).IpCharacterData.Level;
				case 2:
					if (obj != null)
					{
						num = 1;
						break;
					}
					goto IL_0099;
				default:
					cUpgradeIPCharacter = ((cfg.ip_character.TbUpgradeIPCharacter)(((Tables)(CfgManager.tables)).TbUpgradeIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cUpgradeIPCharacter == null)
					{
						obj2 = null;
						goto IL_00be;
					}
					num = 5;
					break;
				case 5:
					obj2 = ((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).UpgradeIPCharacterAttrList;
					goto IL_00be;
				case 4:
					{
						int num2 = 0;
						List<cfg.ip_character.UpgradeIPCharacterAttr>.Enumerator enumerator = ((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).UpgradeIPCharacterAttrList.GetEnumerator();
						try
						{
							while (true)
							{
								IL_013e:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00f2;
										}
										num = 2;
										continue;
									default:
										current = enumerator.Current;
										if (((cfg.ip_character.UpgradeIPCharacterAttr)(current)).Level > num2)
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										num2 = ((cfg.ip_character.UpgradeIPCharacterAttr)(current)).Level;
										break;
									}
									goto IL_013e;
									continue;
									end_IL_00f2:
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
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 0:
								return ((CultivationStarsView)(this)).IpCharacterData.Level;
							}
							if (num2 <= ExprUtility.Multiply((-1691519837), (0)))
							{
								num = 0;
								continue;
							}
							return num2;
						}
					}
					IL_0099:
					num = 3;
					break;
					IL_00be:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private static int GetUpgradeStatusId(cfg.ip_character.IPCharacterEnum ip, int starLevel, bool leader)
		{
			int num = 2;
			cfg.ip_character.CUpgradeIPCharacter cUpgradeIPCharacter = default;
			object obj2 = default;
			cfg.ip_character.UpgradeIPCharacterAttr current = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).UpgradeIPCharacterAttrList;
					goto IL_0092;
				case 4:
					return 0;
				case 3:
					num = ((obj2 != null) ? 0 : 4);
					break;
				default:
					cUpgradeIPCharacter = ((cfg.ip_character.TbUpgradeIPCharacter)(((Tables)(CfgManager.tables)).TbUpgradeIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)ip));
					if (cUpgradeIPCharacter != null)
					{
						num = 1;
						break;
					}
					obj = null;
					goto IL_0092;
				case 0:
					{
						int result = 0;
						int num2 = -1;
						List<cfg.ip_character.UpgradeIPCharacterAttr>.Enumerator enumerator = ((cfg.ip_character.CUpgradeIPCharacter)(cUpgradeIPCharacter)).UpgradeIPCharacterAttrList.GetEnumerator();
						try
						{
							while (true)
							{
								num = 4;
								while (true)
								{
									int num4;
									switch (num)
									{
									case 5:
										if (((cfg.ip_character.UpgradeIPCharacterAttr)(current)).Level >= num2)
										{
											num = 2;
											continue;
										}
										break;
									case 2:
										result = num5;
										num2 = ((cfg.ip_character.UpgradeIPCharacterAttr)(current)).Level;
										break;
									case 4:
										if (enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										return result;
									case 1:
										num4 = ((cfg.ip_character.UpgradeIPCharacterAttr)(current)).InitStatus;
										goto IL_01ab;
									case 6:
										num4 = ((cfg.ip_character.UpgradeIPCharacterAttr)(current)).LeaderStatus;
										goto IL_01ab;
									case 0:
										num5 = num3;
										if (num5 != 0)
										{
											num = 5;
											continue;
										}
										break;
									default:
										{
											current = enumerator.Current;
											if (((cfg.ip_character.UpgradeIPCharacterAttr)(current)).Level <= starLevel)
											{
												num = ((!leader) ? 1 : 6);
												continue;
											}
											break;
										}
										IL_01ab:
										num3 = num4;
										num = 0;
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_0092:
					obj2 = obj;
					num = 3;
					break;
				}
			}
		}

		private void RefreshStatusGroupActive(bool hasLeader, bool hasSpecial)
		{
			((GameObject)(((UnityEngine.Component)(((CultivationStarsViewBase)(this)).u_ComCaptain_SkillsRectTransform)).gameObject)).SetActive(((hasLeader ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationStarsViewBase)(this)).u_ComSpecial_StatusRectTransform)).gameObject)).SetActive(((hasSpecial ? ((byte)1) : ((byte)0))) != 0);
		}

		private void UpdateNameAndIcon()
		{
			int num = 0;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)((CultivationStarsView)(this)).IpCharacterData.IP));
					if (cIPCharacter == null)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(((CultivationStarsViewBase)(this)).u_ComTxt_NameTextMeshProUGUI)).text = (string)(ZString.Format((string)("{0}:常服"), (string)(((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name)));
					((ETTask)(((Image)(((CultivationStarsViewBase)(this)).u_ComIcon_CharacterImage)).SetCharacterIconByIP((cfg.ip_character.IPCharacterEnum)((int)((CultivationStarsView)(this)).IpCharacterData.IP), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(1)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void UpdateAttributes(Dictionary<int, int> attributes)
		{
			int num = 1;
			int num4 = default;
			Item_Attribute value = default;
			int num5 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CultivationStarsView)(this)).SetAttributeComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (attributes == null)
					{
						return;
					}
					break;
				case 0:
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
								case 2:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								case 0:
									((CultivationStarsView)(this)).SetAttributeComponentActive((num4), (((byte)(1))) != 0);
									((Item_Attribute)(value)).Update((cfg.Cultivation.EAttributeType)(num4), (num5), (Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(OnClickAttributeOrMedal)));
									break;
								default:
									(num4, num5) = enumerator.Current;
									if (_attributeComponents.TryGetValue(num4, out value))
									{
										num = 0;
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
				num = 0;
			}
		}

		private void UpdateSpecialities(Dictionary<int, int> specialities)
		{
			int num = 1;
			int num5 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((CultivationStarsView)(this)).SetSpecialityComponentActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (specialities == null)
					{
						return;
					}
					break;
				case 0:
				{
					int num2 = 0;
					Dictionary<int, int>.Enumerator enumerator = specialities.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
									break;
								default:
									(num5, num6) = enumerator.Current;
									if (num2 < _specialityComponents.Count)
									{
										num = 2;
										continue;
									}
									return;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							((CultivationStarsView)(this)).SetSpecialityComponentActive((num2), (((byte)(1))) != 0);
							((Item_IncreaseMedal)(_specialityComponents[num2])).Update((cfg.Cultivation.ESpecialityType)(num5), (num6), (Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(OnClickAttributeOrMedal)));
							num2 += ExprUtility.Xor((-2097817526), (-2097817525));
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

		private void OnUpdateCharacterFullLevelInfo(UpdateCharacterFullLevelInfo fullLevelInfo)
		{
			((CultivationStarsView)(this)).UpdateAttributes((Dictionary<int, int>)(fullLevelInfo.Attributes));
			((CultivationStarsView)(this)).UpdateSpecialities((Dictionary<int, int>)(fullLevelInfo.Specialities));
			((ETTask)(((Animator)(((CultivationStarsViewBase)(this)).u_ComCultivationStarsViewAnimator)).PlayAndWaitAnimation((FullAnimHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).Coroutine();
			((CultivationStarsView)(this)).UpdateAllStatus((cfg.ip_character.IPCharacterEnum)((int)((CultivationStarsView)(this)).IpCharacterData.IP), ((fullLevelInfo.Full ? ((byte)1) : ((byte)0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		protected override void OnEventCloseTipsAction()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		private void BindStatusButtonClick()
		{
			switch (0)
			{
			default:
			{
				((CultivationStatusBriefBase)(((CultivationStarsViewBase)(this)).u_UIStatus)).u_ComCultivationStatusBriefUIButton.btnAudioId = 30024;
				((CultivationStatusBrief)(((CultivationStarsViewBase)(this)).u_UIStatus)).SetCultivationStatusClick((Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief>)(new Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief>(ShowStatusDetail)));
				using IEnumerator<CultivationStatusBrief> enumerator = _statusBriefs.GetEnumerator();
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							return;
						}
						break;
					}
					CultivationStatusBrief current = enumerator.Current;
					((CultivationStatusBriefBase)(current)).u_ComCultivationStatusBriefUIButton.btnAudioId = 30024;
					((CultivationStatusBrief)(current)).SetCultivationStatusClick((Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief>)(new Action<cfg.Cultivation.CCultivationStatus, CultivationStatusBrief>(ShowStatusDetail)));
				}
			}
			}
		}

		private void UnBindStatusButtonClick()
		{
			switch (0)
			{
			default:
			{
				((CultivationStatusBrief)(((CultivationStarsViewBase)(this)).u_UIStatus)).RemoveAllClick();
				using IEnumerator<CultivationStatusBrief> enumerator = _statusBriefs.GetEnumerator();
				CultivationStatusBrief cultivationStatusBrief = default;
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
						{
							CultivationStatusBrief current = enumerator.Current;
							if (current == null)
							{
								cultivationStatusBrief = current;
								num = 1;
							}
							else
							{
								cultivationStatusBrief = current;
								num = 3;
							}
							continue;
						}
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 2;
							continue;
						case 3:
							((CultivationStatusBrief)(cultivationStatusBrief)).RemoveAllClick();
							break;
						case 1:
							break;
						}
						break;
					}
				}
			}
			}
		}

		private void ShowStatusDetail(cfg.Cultivation.CCultivationStatus data, CultivationStatusBrief brief)
		{
			((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_CommonStatusTipsPanel, Panel_CommonStatusTipsPanelData>((Panel_CommonStatusTipsPanelData)(new Panel_CommonStatusTipsPanelData
			{
				statusConf = data,
				target = brief.OwnerRectTransform
			}), (EWindowOpenOption)(0));
		}

		private void OnCloseExpTips(Evt_UI_CloseAllCharacterDetailTips evt)
		{
		}

		private void OnCharacterIncreaseSuccess(Evt_UI_OnCharacterDetialsChange evt)
		{
			((CultivationStarsView)(this)).Update();
		}

		private void OnClickAttributeOrMedal(RectTransform rectTransform, string name, string desc)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(rectTransform), (string)(desc), (string)(name), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private void RegisterEvent()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<UpdateCharacterFullLevelInfo>)(new Action<UpdateCharacterFullLevelInfo>(OnUpdateCharacterFullLevelInfo)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CloseAllCharacterDetailTips>)(new Action<Evt_UI_CloseAllCharacterDetailTips>(OnCloseExpTips)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_OnCharacterDetialsChange>)(new Action<Evt_UI_OnCharacterDetialsChange>(OnCharacterIncreaseSuccess)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((CultivationStarsView)(this)).BindStatusButtonClick();
		}

		private void UnRegisterEvent()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<UpdateCharacterFullLevelInfo>)(new Action<UpdateCharacterFullLevelInfo>(OnUpdateCharacterFullLevelInfo)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CloseAllCharacterDetailTips>)(new Action<Evt_UI_CloseAllCharacterDetailTips>(OnCloseExpTips)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_OnCharacterDetialsChange>)(new Action<Evt_UI_OnCharacterDetialsChange>(OnCharacterIncreaseSuccess)));
			((CultivationStarsView)(this)).UnBindStatusButtonClick();
		}
	}
}
