namespace VGame.YIUI.CultivationMain
{
	[PanelEvent]
	public sealed class CultivationMainPanel : CultivationMainPanelBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <CloseCurrentView>d__29 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 1 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007f;
						case 0:
							eTTask = ((ETTask)(((BaseView)(cultivationMainPanel.u_CurrentOpenView)).CloseAsync((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_007f;
						default:
							if (cultivationMainPanel.u_CurrentOpenView != null)
							{
								num2 = 0;
								continue;
							}
							break;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_007f:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HideHeader>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			public bool tween;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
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
							goto IL_0075;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((CultivationHeaderComp)(((CultivationMainPanelBase)(cultivationMainPanel)).u_UICultivationHeaderComp)).HideHeader(((tween ? ((byte)1) : ((byte)0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0075;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0075:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <HidePanel>d__33 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			private IInteractionBlockScope <block>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<block>5__2 = InteractionBlock.Acquire();
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00eb;
							default:
								eTTask = ((ETTask)(((BaseWindow)(cultivationMainPanel)).OnCloseTween())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_00eb;
							case 0:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00eb:
								num2 = 3;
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
									num2 = 0;
									continue;
								}
								break;
							case 2:
								<block>5__2.Dispose();
								break;
							case 0:
								if (<block>5__2 != null)
								{
									num2 = 2;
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
					<block>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<block>5__2 = null;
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
		private struct <OnCloseTween>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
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
						int num2 = ((num == 0) ? 0 : 1);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							default:
								list.Add(((CultivationMainPanel)(cultivationMainPanel)).HideHeader((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0));
								list.Add(((CultivationMainPanel)(cultivationMainPanel)).CloseCurrentView());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00fe;
							case 3:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00fe;
							case 2:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00fe:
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
		private struct <OnOpen>d__14 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 7);
					ETTask eTTask = default;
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
							goto IL_00bc;
						default:
							num2 = ((num != (1)) ? 1 : 6);
							continue;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_01e3;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01e3;
						case 3:
							((ETTask)(eTTask)).GetResult();
							((CultivationMainPanel)(cultivationMainPanel)).Update();
							eTTask = ((ETTask)(((CultivationMainPanel)(cultivationMainPanel)).PreloadDefaultView())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00bc;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)(1) != 0;
								break;
							}
							IL_01e3:
							num2 = 3;
							continue;
							IL_00bc:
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
		private struct <OnOpenTween>d__10 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			private IInteractionBlockScope <block>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__taskList>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<block>5__2 = InteractionBlock.Acquire();
					}
					try
					{
						List<ETTask> list = default;
						if (num != 0)
						{
							switch (0)
							{
							}
							<__taskList>5__3 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
						}
						try
						{
							int num2 = ((num == 0) ? 1 : 2);
							ETTask eTTask = default;
							while (true)
							{
								switch (num2)
								{
								case 1:
									eTTask = (ETTask)<>u__1;
									<>u__1 = null;
									num = (<>1__state = -1);
									goto IL_017c;
								case 0:
									num = (<>1__state = 0);
									<>u__1 = eTTask;
									((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
									return;
								default:
									list.Add(((CultivationMainPanel)(cultivationMainPanel)).OpenDefaultView());
									list.Add(((CultivationMainPanel)(cultivationMainPanel)).UpdateHeader());
									eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
									if (!((ETTask)(eTTask)).IsCompleted)
									{
										num2 = 0;
										continue;
									}
									goto IL_017c;
								case 3:
									{
										((ETTask)(eTTask)).GetResult();
										((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartDay2CalendarUnlockGuideId((System.Action)(new System.Action(CultivationHudUnlockUtil.RefreshHudAfterGuide)));
										((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).TryStartWatchSurveyGuide();
										break;
									}
									IL_017c:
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
									((IDisposable)<__taskList>5__3/*cast due to constrained. prefix*/).Dispose();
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
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (<block>5__2 != null)
								{
									num2 = 0;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 1;
									continue;
								}
								break;
							case 0:
								<block>5__2.Dispose();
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
					<block>5__2 = null;
					<__taskList>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<block>5__2 = null;
				<__taskList>5__3 = default;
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
		private struct <OpenDefaultView>d__28 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 5);
					ETTask<CultivationMainView> eTTask = default;
					ETTask<CultivationMainWatchView> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							eTTask = (ETTask<CultivationMainView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00b5;
						case 9:
							num2 = ((!((CultivationMainPanel)(cultivationMainPanel)).IsDefaultWatchView()) ? 4 : 8);
							break;
						case 1:
							((ETTask<CultivationMainView>)(eTTask)).GetResult();
							goto end_IL_0037;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 5:
							eTTask2 = (ETTask<CultivationMainWatchView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0169;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask2 = ((ETTask<CultivationMainWatchView>)(((BasePanel)(cultivationMainPanel)).OpenViewAsync<CultivationMainWatchView>())).GetAwaiter();
							if (!((ETTask<CultivationMainWatchView>)(eTTask2)).IsCompleted)
							{
								num2 = 0;
								break;
							}
							goto IL_0169;
						case 3:
							((ETTask<CultivationMainWatchView>)(eTTask2)).GetResult();
							goto end_IL_0037;
						case 4:
							eTTask = ((ETTask<CultivationMainView>)(((BasePanel)(cultivationMainPanel)).OpenViewAsync<CultivationMainView>())).GetAwaiter();
							if (!((ETTask<CultivationMainView>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								break;
							}
							goto IL_00b5;
						default:
							{
								num2 = ((num != (1)) ? 9 : 7);
								break;
							}
							IL_00b5:
							num2 = 1;
							break;
							IL_0169:
							num2 = 3;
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
		private struct <PreloadDefaultView>d__27 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 4);
					ETTask<CultivationMainWatchView> eTTask2 = default;
					ETTask<CultivationMainView> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 1);
							break;
						case 7:
							eTTask2 = (ETTask<CultivationMainWatchView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006d;
						case 6:
							((ETTask<CultivationMainView>)(eTTask)).GetResult();
							goto end_IL_0034;
						case 2:
							((ETTask<CultivationMainWatchView>)(eTTask2)).GetResult();
							goto end_IL_0034;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 0:
							eTTask = (ETTask<CultivationMainView>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0076;
						case 3:
							eTTask2 = ((ETTask<CultivationMainWatchView>)(((BasePanel)(cultivationMainPanel)).GetView<CultivationMainWatchView>())).GetAwaiter();
							if (!((ETTask<CultivationMainWatchView>)(eTTask2)).IsCompleted)
							{
								num2 = 9;
								break;
							}
							goto IL_006d;
						case 5:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask<CultivationMainView>)(((BasePanel)(cultivationMainPanel)).GetView<CultivationMainView>())).GetAwaiter();
							if (!((ETTask<CultivationMainView>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								break;
							}
							goto IL_0076;
						case 1:
							{
								num2 = (((CultivationMainPanel)(cultivationMainPanel)).IsDefaultWatchView() ? 3 : 8);
								break;
							}
							IL_006d:
							num2 = 2;
							break;
							IL_0076:
							num2 = 6;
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
		private struct <ShowPanel>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			private IInteractionBlockScope <block>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
				try
				{
					if (num != 0)
					{
						switch (0)
						{
						}
						<block>5__2 = InteractionBlock.Acquire();
					}
					try
					{
						int num2 = ((num != 0) ? 1 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 3:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(((BaseWindow)(cultivationMainPanel)).OnOpenTween())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0084;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0084;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0084:
								num2 = 0;
								continue;
							}
							break;
						}
					}
					finally
					{
						int num2 = 2;
						while (true)
						{
							switch (num2)
							{
							case 0:
								if (<block>5__2 != null)
								{
									num2 = 1;
									continue;
								}
								break;
							default:
								if (num < 0)
								{
									num2 = 0;
									continue;
								}
								break;
							case 1:
								<block>5__2.Dispose();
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
					<block>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<block>5__2 = null;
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
		private struct <UpdateHeader>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationMainPanel <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationMainPanel cultivationMainPanel = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0081;
						default:
						{
							HeaderCultivationViewData headerCultivationViewData = CultivationViewUtil.ConstructHeaderViewDataForMainPanel();
							headerCultivationViewData.ShowHomeButton = (CultivationHudUnlockUtil.IsNewbieFirstScript() ? 1 : 0) == 0;
							headerCultivationViewData.ShowBackButton = (byte)(0) != 0;
							eTTask = ((ETTask)(((CultivationHeaderComp)(((CultivationMainPanelBase)(cultivationMainPanel)).u_UICultivationHeaderComp)).ShowHeader((HeaderCultivationViewData)(headerCultivationViewData)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0081;
						}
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
							IL_0081:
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

		private bool scheduleFinish;

		private readonly List<(ECultivationStorySourceType Type, int LogicID, bool IsGuideStory)> _hidingStories = new List<(ECultivationStorySourceType, int, bool)>();

		private List<CultivationCharacterScheduleStatus> _statusComponents = new List<CultivationCharacterScheduleStatus>();

		private readonly Dictionary<int, Transform> _statusRoots = new Dictionary<int, Transform>();

		public bool IsStoryFrozen => _hidingStories.Count > 0;

		protected override void Initialize()
		{
			((CultivationMainPanel)(this)).InitStatusComponents();
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationEditingCharacterChanged>)(new Action<Evt_UI_CultivationEditingCharacterChanged>(OnEditingCharacterChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationLogicStoryPlayStart>)(new Action<Evt_CultivationLogicStoryPlayStart>(OnBubbleStoryStart)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationLogicStoryPlayEnd>)(new Action<Evt_CultivationLogicStoryPlayEnd>(OnBubbleStoryEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationBeforeGoToMatch>)(new Action<Evt_UI_CultivationBeforeGoToMatch>(OnBeforeGoToMatch)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnRefreshScheduleRewardBonus)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationUpdateLiveExtraCondition>)(new Action<Evt_UI_CultivationUpdateLiveExtraCondition>(OnRefreshLiveExtraCondition)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationScheduleFinish>)(new Action<Evt_UI_CultivationScheduleFinish>(OnScheduleFinish)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(OnNewbieGuideFinished)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
			((CultivationMainPanel)(this)).Reopen();
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(MonoUpdate)));
			((YIUI_CultivationMainComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>())).SetCharactersInteractTriggerEnable((((byte)(1))) != 0);
		}

		protected override void OnDisable()
		{
			YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(MonoUpdate)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationEditingCharacterChanged>)(new Action<Evt_UI_CultivationEditingCharacterChanged>(OnEditingCharacterChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationLogicStoryPlayStart>)(new Action<Evt_CultivationLogicStoryPlayStart>(OnBubbleStoryStart)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationLogicStoryPlayEnd>)(new Action<Evt_CultivationLogicStoryPlayEnd>(OnBubbleStoryEnd)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationBeforeGoToMatch>)(new Action<Evt_UI_CultivationBeforeGoToMatch>(OnBeforeGoToMatch)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnScheduleChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterPositionChanged>)(new Action<Evt_CultivationCharacterPositionChanged>(OnCharacterPositionChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationCharacterFormChanged>)(new Action<Evt_CultivationCharacterFormChanged>(OnCharacterFormChanged)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnRefreshScheduleRewardBonus)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationUpdateLiveExtraCondition>)(new Action<Evt_UI_CultivationUpdateLiveExtraCondition>(OnRefreshLiveExtraCondition)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_NewbieGuideFinished>)(new Action<Evt_NewbieGuideFinished>(OnNewbieGuideFinished)));
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 0;
			CultivationCharacterData current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.Type != (EGuideSpecialTargetType)(2008))
					{
						return;
					}
					break;
				case 1:
				{
					using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScriptComp())).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator();
					while (true)
					{
						num = 1;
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
							case 2:
								evt.Param = current.Position.ToString();
								return;
							}
							current = enumerator.Current;
							if (!((CultivationCharacterData)(current)).HasOverPressureStatus())
							{
								break;
							}
							num = 2;
						}
					}
				}
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
			_statusRoots.Clear();
		}

		protected override void OnOpenTweenStart()
		{
			((BasePanel)(this)).OnOpenTweenStart();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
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

		protected override void OnOpenTweenEnd()
		{
			((NewbieGuideComponent)(((Entity)(YIUIComponent.ClientScene)).NewbieGuideComp())).FireWait((string)("GuideCompleteKey_ExitCellBoxWaitMainPanelOpen"));
		}

		protected override void OnCloseTweenStart()
		{
			((BasePanel)(this)).OnCloseTweenStart();
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((default));
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__13))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__14))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__14 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 0;
			GraphicRaycaster graphicRaycaster = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Behaviour)(graphicRaycaster)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
					return;
				}
				((BaseWindow)(this)).OnClose();
				_hidingStories.Clear();
				graphicRaycaster = ((UnityEngine.Component)(OwnerRectTransform)).GetComponent<GraphicRaycaster>();
				if ((UnityEngine.Object)(graphicRaycaster) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void InitStatusComponents()
		{
			_statusComponents = new List<CultivationCharacterScheduleStatus>
			{
				((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus,
				((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_1,
				((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_2,
				((CultivationMainPanelBase)(this)).u_UICultivationCharacterScheduleStatus_3
			};
			((CultivationMainPanel)(this)).SetStatusComponentActive((((byte)(0))) != 0);
		}

		private void SetStatusComponentActive(bool active)
		{
			int num2 = default;
						goto __obf_state_782_default;
			__obf_state_782_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0041;
			__obf_state_782_2:
				if (num2 < _statusComponents.Count)
				{
					goto __obf_state_782_0;
				}
				return;
			__obf_state_782_0:
				{
					((CultivationMainPanel)(this)).SetStatusComponentActive((num2), ((active ? ((byte)1) : ((byte)0))) != 0);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0041;
				}
			IL_0041:
				goto __obf_state_782_2;


		}

		private void SetStatusComponentActive(int position, bool active)
		{
						goto __obf_state_783_default;
			__obf_state_783_1:
				if (position >= _statusComponents.Count)
				{
					return;
				}
				goto __obf_state_783_2;
			__obf_state_783_default:
				if (position >= 0)
				{
					goto __obf_state_783_1;
				}
				return;
			__obf_state_783_2:
				((UIBase)(_statusComponents[position])).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
				return;


		}

		private void Update()
		{
			((CultivationMainPanel)(this)).UpdateScheduleStatuses();
		}

		[AsyncStateMachine(typeof(<UpdateHeader>d__22))]
		private unsafe ETTask UpdateHeader()
		{
			<UpdateHeader>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideHeader>d__23))]
		private unsafe ETTask HideHeader(bool tween = false)
		{
			<HideHeader>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tween = tween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateScheduleStatuses()
		{
			int num = 3;
			CultivationScriptComponent cultivationScriptComponent = default;
			object obj2 = default;
			Scene scene = default;
			CultivationComponent cultivationComponent = default;
			CultivationCharacterData current = default;
			int position = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					if (((Entity)(cultivationScriptComponent)).IsDisposed)
					{
						return;
					}
					num = 8;
					break;
				case 0:
					obj = null;
					goto IL_010a;
				case 2:
					cultivationScriptComponent = (CultivationScriptComponent)obj2;
					if (cultivationScriptComponent == null)
					{
						return;
					}
					num = 5;
					break;
				case 7:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 0;
					}
					else
					{
						scene = clientScene;
						num = 4;
					}
					break;
				}
				case 4:
				{
					CultivationComponent cultivationComponent2 = ((Entity)(scene)).CultivationComp();
					if (cultivationComponent2 == null)
					{
						cultivationComponent = cultivationComponent2;
						num = 6;
					}
					else
					{
						cultivationComponent = cultivationComponent2;
						num = 1;
					}
					break;
				}
				case 6:
					obj = null;
					goto IL_010a;
				default:
					((CultivationMainPanel)(this)).SetStatusComponentActive((((byte)(0))) != 0);
					if (!scheduleFinish)
					{
						num = 7;
						break;
					}
					return;
				case 1:
					obj = ((CultivationComponent)(cultivationComponent)).ScriptComp();
					goto IL_010a;
				case 8:
					{
						using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCanScheduleCharacters().GetEnumerator();
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									position = current.Position;
									if (position < _statusComponents.Count)
									{
										num = 2;
										continue;
									}
									break;
								case 2:
									((CultivationMainPanel)(this)).SetStatusComponentActive((position), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
									((CultivationCharacterScheduleStatus)(_statusComponents[position])).Update((CultivationCharacterData)(current), (Action<CultivationCharacterScheduleStatus>)(new Action<CultivationCharacterScheduleStatus>(OpenCultivationScheduleTip)));
									break;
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
						}
					}
					IL_010a:
					obj2 = obj;
					num = 2;
					break;
				}
			}
		}

		private void Reopen()
		{
			((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).SetEditingCharacterPosition((-1), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (1));
			((CultivationMainPanel)(this)).UpdateScheduleStatuses();
			((CultivationMainPanel)(this)).UpdateStatusesPosition();
		}

		private bool IsDefaultWatchView()
		{
			int num = 1;
			CultivationComponent cultivationComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 2:
					return ((CultivationScheduleComponent)(((CultivationComponent)(cultivationComponent)).ScheduleComp())).IsSelectingWatchingCharacter();
				}
				cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
				num = ((!CultivationUtil.IsMatchScheduleType((cfg.Cultivation.EScheduleType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleType()))) ? 2 : 0);
			}
		}

		[AsyncStateMachine(typeof(<PreloadDefaultView>d__27))]
		private unsafe ETTask PreloadDefaultView()
		{
			<PreloadDefaultView>d__27 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenDefaultView>d__28))]
		private unsafe ETTask OpenDefaultView()
		{
			<OpenDefaultView>d__28 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseCurrentView>d__29))]
		private unsafe ETTask CloseCurrentView()
		{
			<CloseCurrentView>d__29 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnEditingCharacterChanged(Evt_UI_CultivationEditingCharacterChanged evt)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (evt.CharacterPosition == -1)
					{
						return;
					}
					num = 1;
					break;
				default:
					num = ((_hidingStories.Count > 0) ? 2 : 0);
					break;
				case 2:
					Log.LogWarning((string)("[Cultivation][PanelStack] CultivationMainPanel 忽略角色编辑切换，剧情冻结中，LogicID={0}"), (_hidingStories[_hidingStories.Count - (1)].LogicID));
					return;
				case 1:
					((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CultivationSchedulePanel, cfg.Cultivation.ECharacterScheduleType>((cfg.Cultivation.ECharacterScheduleType)(evt.ScheduleType), (EWindowOpenOption)(0)))).Coroutine();
					return;
				}
			}
		}

		private void OnBubbleStoryStart(Evt_CultivationLogicStoryPlayStart evt)
		{
						goto __obf_state_784_default;
			__obf_state_784_2:
				if (!CultivationStoryUtil.ShouldHideForStageStory((evt.LogicID)))
				{
					return;
				}
				goto IL_003e;
			__obf_state_784_3:
				if (!evt.IsGuideStory)
				{
					goto __obf_state_784_6;
				}
				goto IL_003e;
			__obf_state_784_4:
				if (evt.Type != (ECultivationStorySourceType)2)
				{
					return;
				}
				goto IL_008c;
			__obf_state_784_6:
				if (evt.Type == (ECultivationStorySourceType)2)
				{
					goto __obf_state_784_2;
				}
				goto IL_003e;
			__obf_state_784_0:
				if (evt.Type != (ECultivationStorySourceType)3)
				{
					goto __obf_state_784_4;
				}
				goto IL_008c;
			__obf_state_784_default:
				if (!evt.IsGuideStory)
				{
					goto __obf_state_784_0;
				}
				goto IL_008c;
			__obf_state_784_1:
				{
					_hidingStories.Add((evt.Type, evt.LogicID, evt.IsGuideStory));
					((GameObject)(((UnityEngine.Component)(((CultivationMainPanelBase)(this)).u_ComUI_CultivationMainRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					((ETTask)(((CultivationMainPanel)(this)).HidePanel())).Coroutine();
					return;
				}
			IL_003e:
				goto __obf_state_784_1;
			IL_008c:
				goto __obf_state_784_3;


		}

		private void OnBubbleStoryEnd(Evt_CultivationLogicStoryPlayEnd evt)
		{
						goto __obf_state_785_default;
			__obf_state_785_2:
				if (_hidingStories.Count <= 0)
				{
					goto __obf_state_785_0;
				}
				return;
			__obf_state_785_default:
				if (_hidingStories.Remove((evt.Type, evt.LogicID, evt.IsGuideStory)))
				{
					goto __obf_state_785_2;
				}
				return;
			__obf_state_785_0:
				((GameObject)(((UnityEngine.Component)(((CultivationMainPanelBase)(this)).u_ComUI_CultivationMainRectTransform)).gameObject)).Active((((byte)(1))) != 0);
				((ETTask)(((CultivationMainPanel)(this)).ShowPanel())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<HidePanel>d__33))]
		private unsafe ETTask HidePanel()
		{
			<HidePanel>d__33 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPanel>d__34))]
		private unsafe ETTask ShowPanel()
		{
			<ShowPanel>d__34 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnNewbieGuideFinished(Evt_NewbieGuideFinished evt)
		{
						goto __obf_state_786_default;
			__obf_state_786_default:
				if (!CultivationAssistGuideUtil.IsDayProtocolGuide((evt.GuideId)))
				{
					return;
				}
				goto __obf_state_786_3;
			__obf_state_786_2:
				if (!((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).HasOpened<CultivationSchedulePanel>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))
				{
					CultivationAssistGuideUtil.TryStartDayArrangementProtocolGuides();
				}
				return;
			__obf_state_786_0:
				if (u_CurrentOpenView is CultivationMainView)
				{
					goto __obf_state_786_2;
				}
				return;
			__obf_state_786_3:
				if (!((CultivationMainPanel)(this)).IsStoryFrozen)
				{
					goto __obf_state_786_0;
				}
				return;


		}

		private void MonoUpdate()
		{
			((CultivationMainPanel)(this)).UpdateStatusesPosition();
		}

		private void UpdateStatusesPosition()
		{
			int num = 0;
			CultivationComponent cultivationComponent2 = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			Scene scene = default;
			object obj2 = default;
			int position = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					obj = null;
					goto IL_00cd;
				case 3:
					obj = ((CultivationComponent)(cultivationComponent2)).ScriptComp();
					goto IL_00cd;
				case 1:
					if (!((Entity)(cultivationScriptComponent)).IsDisposed)
					{
						num = 6;
						break;
					}
					return;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 7;
					}
					else
					{
						scene = clientScene;
						num = 2;
					}
					break;
				}
				case 2:
				{
					CultivationComponent cultivationComponent = ((Entity)(scene)).CultivationComp();
					if (cultivationComponent == null)
					{
						cultivationComponent2 = cultivationComponent;
						num = 5;
					}
					else
					{
						cultivationComponent2 = cultivationComponent;
						num = 3;
					}
					break;
				}
				case 4:
					cultivationScriptComponent = (CultivationScriptComponent)obj2;
					if (cultivationScriptComponent != null)
					{
						num = 1;
						break;
					}
					return;
				case 7:
					obj = null;
					goto IL_00cd;
				case 6:
					{
						using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCanScheduleCharacters().GetEnumerator();
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 5:
									_statusRoots.TryAdd(position, null);
									if ((UnityEngine.Object)(_statusRoots[position]) == (UnityEngine.Object)(null))
									{
										num = 4;
										continue;
									}
									goto IL_01e3;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								case 4:
									_statusRoots[position] = ((CultivationMainPanel)(this)).GetStatusRoot((position));
									goto IL_01e3;
								case 3:
									((CultivationCharacterScheduleStatus)(_statusComponents[position])).UpdatePosition((Transform)(_statusRoots[position]));
									break;
								case 0:
									if ((UnityEngine.Object)(_statusRoots[position]) == (UnityEngine.Object)(null))
									{
										return;
									}
									num = 3;
									continue;
								default:
									{
										position = enumerator.Current.Position;
										if (position < _statusComponents.Count)
										{
											num = 5;
											continue;
										}
										break;
									}
									IL_01e3:
									num = 0;
									continue;
								}
								break;
							}
						}
					}
					IL_00cd:
					obj2 = obj;
					num = 4;
					break;
				}
			}
		}

		private Transform GetStatusRoot(int index)
		{
			int num = 0;
			GameObject gameObject = default;
			while (true)
			{
				switch (num)
				{
				default:
					gameObject = ((YIUI_CultivationMainComponent)(((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_CultivationMainComponent>())).GetCharacterModelByPosition((index));
					if ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						return null;
					}
					break;
				case 1:
					return ((Transform)(((GameObject)(gameObject)).transform)).Find((string)("Root/Bip01_Pelvis/Bip01_Spine/Bip01_Spine1/Bip01_Spine2/Bip01_Neck/Bip01_Head"));
				}
				num = 1;
			}
		}

		private void OnScheduleChanged(Evt_CultivationCharacterScheduleChanged evt)
		{
			CultivationMainView cultivationMainView = default;
						goto __obf_state_787_default;
			__obf_state_787_2:
				if ((evt).IsScheduleChanged((cfg.Cultivation.ECharacterScheduleType)(2)))
				{
					goto __obf_state_787_1;
				}
				return;
			__obf_state_787_1:
				((CultivationMainPanel)(this)).UpdateHeaderTeamData();
				return;
			__obf_state_787_default:
				((CultivationMainPanel)(this)).UpdateScheduleStatuses();
				cultivationMainView = u_CurrentOpenView as CultivationMainView;
				if (cultivationMainView != null)
				{
					goto __obf_state_787_0;
				}
				goto IL_0032;
			__obf_state_787_0:
				{
					((CultivationMainView)(cultivationMainView)).Update();
					goto IL_0032;
				}
			IL_0032:
				goto __obf_state_787_2;


		}

		private void UpdateHeaderTeamData()
		{
			var (addedFans, addedPoints) = ((CultivationScheduleComponent)(((CultivationComponent)(((Entity)(YIUIComponent.ClientScene)).CultivationComp())).ScheduleComp())).GetScheduledTeamRewards();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationAddedFansChanged
			{
				AddedFans = addedFans
			}));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_CultivationAddedPointsChanged
			{
				AddedPoints = addedPoints
			}));
		}

		private void OnBeforeGoToMatch(Evt_UI_CultivationBeforeGoToMatch evt)
		{
			((BasePanel)(this)).Close((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (EWindowCloseOption)(0));
			CultivationStoryUtil.CloseBubblePanel();
		}

		private void OnCharacterPositionChanged(Evt_CultivationCharacterPositionChanged evt)
		{
			_statusRoots.Clear();
			((CultivationMainPanel)(this)).UpdateScheduleStatuses();
			((CultivationMainPanel)(this)).UpdateStatusesPosition();
		}

		private void OnCharacterFormChanged(Evt_CultivationCharacterFormChanged evt)
		{
			_statusRoots.Clear();
			((CultivationMainPanel)(this)).UpdateScheduleStatuses();
			((CultivationMainPanel)(this)).UpdateStatusesPosition();
		}

		private void OnRefreshScheduleRewardBonus(Evt_UI_CultivationUpdateScheduleRewardBonus evt)
		{
			((CultivationMainPanel)(this)).UpdateHeaderTeamData();
		}

		private void OnRefreshLiveExtraCondition(Evt_UI_CultivationUpdateLiveExtraCondition evt)
		{
			((CultivationMainPanel)(this)).UpdateHeaderTeamData();
		}

		private void OpenCultivationScheduleTip(CultivationCharacterScheduleStatus item)
		{
			((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<Panel_CultivationScheduleTipPanel, Panel_CultivationScheduleTipPanelData>((Panel_CultivationScheduleTipPanelData)(new Panel_CultivationScheduleTipPanelData
			{
				character = ((CultivationCharacterScheduleStatus)(item)).Data,
				target = item.OwnerRectTransform,
				blockRoot = item.OwnerRectTransform,
				offset = CultivationConstants.ScheduleStatusScheduleTipShiftOverviewRight
			}), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
		}

		private void OnScheduleFinish(Evt_UI_CultivationScheduleFinish evt)
		{
			scheduleFinish = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public void RefreshMainViewByGuide()
		{
			int num = 1;
			CultivationMainView cultivationMainView = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationMainView = u_CurrentOpenView as CultivationMainView;
					if (cultivationMainView != null)
					{
						break;
					}
					return;
				case 0:
					((CultivationMainView)(cultivationMainView)).Update();
					return;
				}
				num = 0;
			}
		}
	}
}
