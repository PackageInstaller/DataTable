namespace VGame.YIUI.CharacterDetails
{
	public sealed class BattleStarsView : BattleStarsViewBase, ICharacterDetailSubView
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideStyleViewComponent>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStarsView battleStarsView = <>4__this;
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
							goto IL_004d;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_004d;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(((BattleStarsViewBase)(battleStarsView)).u_UIStyleViewComponent)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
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
		private struct <OnCloseTween>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStarsView battleStarsView = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 9, 
						1 => 10, 
						2 => 15, 
						_ => 0, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 4:
							if (battleStarsView._isRightPartShow)
							{
								num2 = 12;
								break;
							}
							goto IL_027f;
						case 12:
							battleStarsView._isLeftPartShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							battleStarsView._isRightPartShow = (byte)(0) != 0;
							eTTask = ((ETTask)(((BattleStarsView)(battleStarsView)).PlayHideAnim((HideAllHash)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0080;
						case 14:
							num2 = (battleStarsView._isLeftPartShow ? 2 : 3);
							break;
						case 3:
							if (battleStarsView._isRightPartShow)
							{
								num2 = 11;
								break;
							}
							goto end_IL_0034;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020f;
						case 15:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a9;
						case 6:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0080;
						case 13:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 8:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							((ETTask)(eTTask)).GetResult();
							goto end_IL_0034;
						case 11:
							battleStarsView._isRightPartShow = (byte)(0) != 0;
							eTTask = ((ETTask)(((BattleStarsView)(battleStarsView)).PlayHideAnim((HideRightHash)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								break;
							}
							goto IL_00a9;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							battleStarsView._isLeftPartShow = (byte)(0) != 0;
							eTTask = ((ETTask)(((BattleStarsView)(battleStarsView)).PlayHideAnim((HideLeftHash)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								break;
							}
							goto IL_020f;
						default:
							{
								if (battleStarsView._isLeftPartShow)
								{
									num2 = 4;
									break;
								}
								goto IL_027f;
							}
							IL_027f:
							num2 = 14;
							break;
							IL_00a9:
							num2 = 1;
							break;
							IL_020f:
							num2 = 13;
							break;
							IL_0080:
							num2 = 7;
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
		private struct <OnOpen>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public BattleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStarsView battleStarsView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e5;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00e5;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								((BattleStarsView)(battleStarsView)).IsFullLevelReview = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
								((ResistanceStats_Small)(((BattleStarsViewBase)(battleStarsView)).u_UIResistanceStats)).SetText((string)(Lang.GetText((300875), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0)));
								((BattleStarsView)(battleStarsView)).Update();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_00e5:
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
		private struct <OnOpenTween>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStarsView battleStarsView = <>4__this;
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
							goto IL_0056;
						default:
							battleStarsView._isLeftPartShow = (byte)(1) != 0;
							battleStarsView._isRightPartShow = (byte)(1) != 0;
							eTTask = ((ETTask)(((BattleStarsView)(battleStarsView)).PlayShowAnim((ShowAllHash)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0056;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0056:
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
		private struct <OpenTips>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncVoidMethodBuilder <>t__builder;

			public RectTransform rect;

			public string desc;

			public string name;

			private void MoveNext()
			{
				try
				{
					switch (0)
					{
					default:
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_SmallTipsPanel, RectTransform, string, string>((RectTransform)(rect), (string)(desc), (string)(name), (EWindowOpenOption)(0)))).Coroutine();
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception exception = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<>t__builder.SetException(exception);
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<>t__builder.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				<>t__builder.SetStateMachine(stateMachine);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PlayHideAnim>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleStarsView <>4__this;

			public int Hash;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStarsView battleStarsView = <>4__this;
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
						int num2 = ((num == 0) ? 1 : 3);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((Animator)(((BattleStarsViewBase)(battleStarsView)).u_ComBattleStarsViewAnimator)).PlayAndWaitAnimation((Hash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (0), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0));
								list.Add(((BattleStarsView)(battleStarsView)).HideStyleViewComponent());
								if (((BattleStarsView)(battleStarsView))._panel != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_0140;
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0158;
							case 0:
								list.Add(((Panel_Back)(((CharacterDetailsPanelBase)(((BattleStarsView)(battleStarsView))._panel)).u_UIPanel_Back)).PlayHideAnim());
								goto IL_0140;
							case 4:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0158;
							case 5:
								if (((CharacterDetailsPanelBase)(((BattleStarsView)(battleStarsView))._panel)).u_UIPanel_Back != null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0140;
							case 6:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0140:
								num2 = 2;
								continue;
								IL_0158:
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
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_026d;
								}
								break;
							case 0:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_026d:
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
		private struct <PlayShowAnim>d__30 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleStarsView <>4__this;

			public int Hash;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStarsView battleStarsView = <>4__this;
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
						int num2 = ((num == 0) ? 0 : 6);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								if (((CharacterDetailsPanelBase)(((BattleStarsView)(battleStarsView))._panel)).u_UIPanel_Back != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_0095;
							case 5:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 4:
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 5;
									continue;
								}
								goto IL_00a7;
							case 1:
								list.Add(((Panel_Back)(((CharacterDetailsPanelBase)(((BattleStarsView)(battleStarsView))._panel)).u_UIPanel_Back)).PlayShowAnim());
								goto IL_0095;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00a7;
							default:
								list.Add(((Animator)(((BattleStarsViewBase)(battleStarsView)).u_ComBattleStarsViewAnimator)).PlayAndWaitAnimation((Hash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0));
								list.Add(((BattleStarsView)(battleStarsView)).ShowStyleViewComponent());
								if (((BattleStarsView)(battleStarsView))._panel != null)
								{
									num2 = 3;
									continue;
								}
								goto IL_0095;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0095:
								num2 = 4;
								continue;
								IL_00a7:
								num2 = 2;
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
									goto IL_0258;
								}
								break;
							case 1:
								((IDisposable)<__taskList>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0258:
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
		private struct <ShowStyleViewComponent>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public BattleStarsView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStarsView battleStarsView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0050;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((UIBase)(((BattleStarsViewBase)(battleStarsView)).u_UIStyleViewComponent)).SetActive((((byte)(1))) != 0);
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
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
		private struct <WaitCharacterSwitchPanelDisplay>d__35 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool active;

			public BattleStarsView <>4__this;

			public bool changeSubView;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				BattleStarsView battleStarsView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = ((ETTask)(((Animator)(((BattleStarsViewBase)(battleStarsView)).u_ComBattleStarsViewAnimator)).PlayAndWaitAnimation((HideLeftHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_029f;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 10);
							continue;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_034d;
						case 11:
							((ETTask)(eTTask)).GetResult();
							break;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							num2 = (active ? 13 : 14);
							continue;
						case 9:
							((ETTask)(eTTask)).GetResult();
							goto IL_030f;
						case 2:
							((GameObject)(((UnityEngine.Component)(((BattleStarsViewBase)(battleStarsView)).u_ComLeftPanelRectTransform)).gameObject)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							break;
						case 6:
							eTTask = ((ETTask)(((Animator)(((BattleStarsViewBase)(battleStarsView)).u_ComBattleStarsViewAnimator)).PlayAndWaitAnimation((ShowLeftHash), (1913848805), (1908845755), (0), (0), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_034d;
						case 1:
							battleStarsView._isLeftPartShow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (changeSubView)
							{
								num2 = 0;
								continue;
							}
							goto IL_030f;
						case 13:
							if (battleStarsView._isLeftPartShow)
							{
								num2 = 1;
								continue;
							}
							break;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 14:
							if (!battleStarsView._isLeftPartShow)
							{
								num2 = 12;
								continue;
							}
							break;
						case 12:
							((GameObject)(((UnityEngine.Component)(((BattleStarsViewBase)(battleStarsView)).u_ComLeftPanelRectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
							battleStarsView._isLeftPartShow = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							if (changeSubView)
							{
								num2 = 6;
								continue;
							}
							break;
						case 7:
							{
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_029f;
							}
							IL_034d:
							num2 = 11;
							continue;
							IL_030f:
							num2 = 2;
							continue;
							IL_029f:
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

		public static string Item_StyleCardSmall_1 = "VGameUI/Common/Prefabs/Item/Item_StyleCardSmall_1.prefab";

		public static string Item_SkillCard_1 = "VGameUI/Common/Prefabs/Item/Item_SkillCard_1.prefab";

		private YIUI_CharacterDetailsComponent _characterDetailsComponent;

		private (int battleCharacterID, int styleID) _selectStyle;

		private List<Item_StyleCardSmall_1> _styleComponents = new List<Item_StyleCardSmall_1>();

		private List<BattleCharacterStyleData> _styleDataList = new List<BattleCharacterStyleData>();

		private YIUILoopScroll<BattleCharacterStyleSkillData, Item_SkillCard_1> _skillLoopScroll;

		private List<BattleCharacterStyleSkillData> _skillDataList = new List<BattleCharacterStyleSkillData>();

		private static readonly int ShowAllHash = Animator.StringToHash((string)("UI_BattleStarsView"));

		private static readonly int ShowLeftHash = Animator.StringToHash((string)("Show_L"));

		private static readonly int ShowRightHash = Animator.StringToHash((string)("Show_R"));

		private static readonly int HideAllHash = Animator.StringToHash((string)("UI_BattleStarsView_Hide"));

		private static readonly int HideLeftHash = Animator.StringToHash((string)("Hide_L"));

		private static readonly int HideRightHash = Animator.StringToHash((string)("Hide_R"));

		private const int AgainstTitleTextId = 300875;

		private bool _isLeftPartShow;

		private bool _isRightPartShow;

		private bool _isFullLevelReview;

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
			switch (0)
			{
			}
			_characterDetailsComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CharacterDetailsComponent>();
			List<Item_ResistCard>.Enumerator enumerator = ((ResistanceStats_SmallBase)(((BattleStarsViewBase)(this)).u_UIResistanceStats)).Item_ResistCardList.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0092:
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
							goto end_IL_0052;
						}
						((Item_ResistCardBase)(enumerator.Current)).u_ComItem_ResistCardYIUIButton.btnAudioId = 30060;
						goto IL_0092;
						continue;
						end_IL_0052:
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
			((StyleViewComponent)(((BattleStarsViewBase)(this)).u_UIStyleViewComponent)).InitSetting((((byte)(0))) != 0, (StyleViewType)(2), (Button)(((UnityEngine.Component)(((BattleStarsViewBase)(this)).u_ComClose_StyleViewRectTransform)).GetComponent<Button>()), (Action<int, int>)(new Action<int, int>(OnStyleChange)));
			((BattleStarsView)(this)).RegisterEvent();
		}

		protected override void OnDestroy()
		{
			((BattleStarsView)(this)).UnRegisterEvent();
		}

		[AsyncStateMachine(typeof(<OnOpen>d__24))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__27))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__28))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHideAnim>d__29))]
		private unsafe ETTask PlayHideAnim(int Hash)
		{
			<PlayHideAnim>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.Hash = Hash;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayShowAnim>d__30))]
		private unsafe ETTask PlayShowAnim(int Hash)
		{
			<PlayShowAnim>d__30 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.Hash = Hash;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateStyleViewComponent()
		{
			((StyleViewComponent)(((BattleStarsViewBase)(this)).u_UIStyleViewComponent)).SetData((((BattleStarsView)(this)).IpCharacterData.BattleCharacterID), (TeamSaveData)(null), (VGame.Battle.Model.TeamExtraBuildData)(null), (2147483647), (0), ((_isFullLevelReview ? ((byte)1) : ((byte)0))) != 0, (IList<int>)(null));
		}

		private void OnStyleChange(int battleCharacterID, int styleID)
		{
			CharacterDetailsUtil.ShowStyleTips((battleCharacterID), (styleID), (cfg.ip_character.IPCharacterEnum)((int)((BattleStarsView)(this)).IpCharacterData.IP));
		}

		[AsyncStateMachine(typeof(<ShowStyleViewComponent>d__33))]
		private unsafe ETTask ShowStyleViewComponent()
		{
			<ShowStyleViewComponent>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideStyleViewComponent>d__34))]
		private unsafe ETTask HideStyleViewComponent()
		{
			<HideStyleViewComponent>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<WaitCharacterSwitchPanelDisplay>d__35))]
		public unsafe ETTask WaitCharacterSwitchPanelDisplay(bool active, bool changeSubView = true)
		{
			<WaitCharacterSwitchPanelDisplay>d__35 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.active = active;
			obj.changeSubView = changeSubView;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventCloseTipsAction()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}

		private void Update()
		{
			((BattleStarsView)(this)).UpdateSelectedCharacter();
		}

		private void UpdateSelectedCharacter()
		{
			((BattleStarsView)(this)).UpdateNameAndIcon();
			((BattleStarsView)(this)).UpdateResistance();
			((BattleStarsView)(this)).UpdateStyleViewComponent();
		}

		private void UpdateResistance()
		{
			switch (0)
			{
			}
			BattleCharacterData battleCharacterData = null;
			int num = ExprUtility.Multiply((-1691519837), (0));
			List<BattleCharacterData>.Enumerator enumerator = ((BattleStarsView)(this)).IpCharacterData.BattleCharacters.GetEnumerator();
			try
			{
				BattleCharacterData current = default;
				Dictionary<int, int> dictionary = default;
				int num4 = default;
				while (true)
				{
					IL_0087:
					int num2 = 1;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 4:
							num3 = 0;
							break;
						default:
							goto IL_0092;
						case 3:
						{
							battleCharacterData = current;
							Dictionary<int, int> attributes = ((BattleStarsView)(this)).IpCharacterData.Attributes;
							if (attributes == null)
							{
								dictionary = attributes;
								num2 = 4;
							}
							else
							{
								dictionary = attributes;
								num2 = 0;
							}
							continue;
						}
						case 2:
							num = num4;
							goto end_IL_0053;
						case 0:
							num3 = dictionary.GetValueOrDefault(ExprUtility.Xor((-2097817526), (-2097817525)));
							break;
						case 1:
							if (enumerator.MoveNext())
							{
								num2 = 5;
								continue;
							}
							goto end_IL_0053;
						}
						num4 = num3;
						num2 = 2;
						continue;
						IL_0092:
						current = enumerator.Current;
						if (current.CharacterID == ((BattleStarsView)(this)).IpCharacterData.BattleCharacterID)
						{
							num2 = 3;
							continue;
						}
						goto IL_0087;
						continue;
						end_IL_0053:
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
			if (battleCharacterData != null)
			{
				switch (0)
				{
				}
				((ResistanceStats_Small)(((BattleStarsViewBase)(this)).u_UIResistanceStats)).SetInfo((BattleCharacterData)(battleCharacterData), (num), (Action<RectTransform, string, string>)(new Action<RectTransform, string, string>(OpenTips)));
			}
		}

		[AsyncStateMachine(typeof(<OpenTips>d__40))]
		private void OpenTips(RectTransform rect, string name, string desc)
		{
			<OpenTips>d__40 stateMachine = default;
			stateMachine.<>t__builder = AsyncVoidMethodBuilder.Create();
			stateMachine.rect = rect;
			stateMachine.name = name;
			stateMachine.desc = desc;
			stateMachine.<>1__state = -1;
			stateMachine.<>t__builder.Start(ref stateMachine);
		}

		private void UpdateNameAndIcon()
		{
			int num = 0;
			CCharacter cCharacter = default;
			while (true)
			{
				switch (num)
				{
				default:
					cCharacter = ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetCharacterById((((BattleStarsView)(this)).IpCharacterData.BattleCharacterID));
					if (cCharacter == null)
					{
						return;
					}
					break;
				case 1:
					((TMP_Text)(((BattleStarsViewBase)(this)).u_ComTxt_NameTextMeshProUGUI)).SetText((string)(((CUnit)(cCharacter)).Name), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((ETTask)(((Image)(((BattleStarsViewBase)(this)).u_ComIcon_CharacterImage)).SetCharacterIconByID((((BattleStarsView)(this)).IpCharacterData.BattleCharacterID), (((byte)(0))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (ECharacterIconSize)(1)))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private void OnCharacterIncreaseSuccess(Evt_UI_OnCharacterDetialsChange evt)
		{
			((BattleStarsView)(this)).Update();
		}

		private void OnCharacterUnlockSuccess(Evt_UI_CharacterUnlocked evt)
		{
			((BattleStarsView)(this)).Update();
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

		private void OnUpdateCharacterFullLevelInfo(UpdateCharacterFullLevelInfo fullLevelInfo)
		{
			((BattleStarsView)(this)).IsFullLevelReview = ((fullLevelInfo.Full ? ((byte)1) : ((byte)0))) != 0;
			((StyleViewComponent)(((BattleStarsViewBase)(this)).u_UIStyleViewComponent)).SetForceUnlockAll(((fullLevelInfo.Full ? ((byte)1) : ((byte)0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((default));
		}
	}
}
