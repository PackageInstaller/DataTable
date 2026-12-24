namespace VGame.YIUI.Common
{
	public sealed class CultivationHeaderComp : CultivationHeaderCompBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DefaultHomeAction>d__13 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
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
							goto IL_0104;
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((397709026));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoLobbyAsync((Scene)(clientScene), (string)(""));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0104;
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
							IL_0104:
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
		private struct <DefaultReturnAction>d__12 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).CloseTopPanelInPanelStackAsync((((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0044;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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
		private struct <HideHeader>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool closeTween;

			public CultivationHeaderComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationHeaderComp cultivationHeaderComp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006a;
						default:
							if (closeTween)
							{
								num2 = 3;
								continue;
							}
							goto IL_0095;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_0095;
						case 3:
							eTTask = ((ETTask)(((CultivationHeaderComp)(cultivationHeaderComp)).PlayCloseAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_006a;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((UIBase)(cultivationHeaderComp)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_006a:
							num2 = 4;
							continue;
							IL_0095:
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
		private struct <PlayCloseAnimation>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationHeaderComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationHeaderComp cultivationHeaderComp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0134;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((Animator)(((CultivationHeaderCompBase)(cultivationHeaderComp)).u_ComHeaderCultivationViewAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.HideHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0134;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0134:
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
		private struct <PlayOpenAnimation>d__24 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationHeaderComp <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__list>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationHeaderComp cultivationHeaderComp = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<__list>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 2 : 1);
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
								list.Add(((Animator)(((CultivationHeaderCompBase)(cultivationHeaderComp)).u_ComHeaderCultivationViewAnimator)).PlayAndWaitAnimation((UIAnimNameDefine.ShowHash), (1913848805), (1908845755), (0), (0), (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								list.Add(((Item_DateInfoBoard)(((CultivationHeaderCompBase)(cultivationHeaderComp)).u_UIItem_DateInfoBoard)).PlayConditionShowAnim());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00cd;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_00cd;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_00cd:
								num2 = 0;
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
								((IDisposable)<__list>5__2/*cast due to constrained. prefix*/).Dispose();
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
					<__list>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<__list>5__2 = default;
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
		private struct <RefreshCoreBoxStarsNextFrame>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationHeaderComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationHeaderComp cultivationHeaderComp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							break;
						case 0:
							((CultivationHeaderComp)(cultivationHeaderComp)).RefreshCoreBoxStars();
							goto end_IL_0037;
						case 4:
							if (((GameObject)(cultivationHeaderComp.OwnerGameObject)).activeInHierarchy)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 1:
							if ((UnityEngine.Object)(cultivationHeaderComp.OwnerGameObject) != (UnityEngine.Object)(null))
							{
								num2 = 4;
								continue;
							}
							goto end_IL_0037;
						case 2:
							((ETTask)(eTTask)).GetResult();
							cultivationHeaderComp._coreBoxRefreshPending = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							if (cultivationHeaderComp._listenCoreBoxStars)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						}
						num2 = 2;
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
		private struct <ReturnBackAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationHeaderComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationHeaderComp cultivationHeaderComp = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 3);
					ETTask eTTask = default;
					Func<ETTask> func = default;
					ETTask eTTask2 = default;
					object obj2 = default;
					while (true)
					{
						object obj;
						switch (num2)
						{
						case 6:
							obj = null;
							goto IL_025b;
						case 9:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 8 : 4);
							continue;
						case 11:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0096;
						case 1:
							eTTask = ((ETTask)(((CultivationHeaderComp)(cultivationHeaderComp)).DefaultReturnAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								continue;
							}
							goto IL_0096;
						case 8:
						{
							Func<ETTask> backCallback = cultivationHeaderComp._backCallback;
							if (backCallback == null)
							{
								func = backCallback;
								num2 = 6;
							}
							else
							{
								func = backCallback;
								num2 = 7;
							}
							continue;
						}
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01b9;
						case 12:
							eTTask2 = (ETTask)obj2;
							num2 = ((eTTask2 != null) ? 2 : 1);
							continue;
						case 2:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01b9;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							obj = func();
							goto IL_025b;
						case 10:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0096:
							num2 = 10;
							continue;
							IL_01b9:
							num2 = 9;
							continue;
							IL_025b:
							obj2 = obj;
							num2 = 12;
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
		private struct <ReturnHomeAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationHeaderComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationHeaderComp cultivationHeaderComp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 6);
					ETTask eTTask2 = default;
					object obj = default;
					ETTask eTTask = default;
					Func<ETTask> func = default;
					while (true)
					{
						object obj2;
						switch (num2)
						{
						case 3:
							eTTask2 = (ETTask)obj;
							num2 = ((eTTask2 != null) ? 8 : 4);
							continue;
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018c;
						case 9:
						{
							ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
							Scene clientScene = YIUIComponent.ClientScene;
							TraceRt.ViewEnter((448670135));
							((ET.EventSystem)(eventSystem)).Publish((Scene)(clientScene), (default));
							TraceRt.ViewExit();
							Func<ETTask> homeCallback = cultivationHeaderComp._homeCallback;
							if (homeCallback == null)
							{
								func = homeCallback;
								num2 = 7;
							}
							else
							{
								func = homeCallback;
								num2 = 11;
							}
							continue;
						}
						case 5:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							num2 = ((num == (1)) ? 12 : 9);
							continue;
						case 11:
							obj2 = func();
							goto IL_02ae;
						case 7:
							obj2 = null;
							goto IL_02ae;
						case 10:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 10;
								continue;
							}
							goto IL_018c;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0168;
						case 4:
							eTTask = ((ETTask)(((CultivationHeaderComp)(cultivationHeaderComp)).DefaultHomeAction())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0168;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0168:
							num2 = 0;
							continue;
							IL_02ae:
							obj = obj2;
							num2 = 3;
							continue;
							IL_018c:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RunNavigationAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CultivationHeaderComp <>4__this;

			public Func<ETTask> callback;

			private int <blockCode>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationHeaderComp cultivationHeaderComp = <>4__this;
				try
				{
					if (num == 0)
					{
						goto IL_00d2;
					}
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (cultivationHeaderComp.headerCultivationViewData.NoInteractEvent)
							{
								goto end_IL_0037;
							}
							num2 = 3;
							continue;
						case 0:
							if (cultivationHeaderComp.headerCultivationViewData != null)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0037;
						case 3:
							<blockCode>5__2 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).BanLayerOptionHandover();
							cultivationHeaderComp._navigationPending = (byte)(1) != 0;
							break;
						default:
							if (!cultivationHeaderComp._navigationPending)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0037;
						}
						goto IL_00d2;
						continue;
						end_IL_0037:
						break;
					}
					goto end_IL_002b;
					IL_00d2:
					try
					{
						num2 = ((num == 0) ? 1 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0162;
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							default:
								eTTask = ((ETTask)(callback())).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0162;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0162:
								num2 = 3;
								continue;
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
								if (num < ExprUtility.Multiply((-1691519837), (0)))
								{
									goto IL_0216;
								}
								break;
							case 0:
								cultivationHeaderComp._navigationPending = (byte)(0) != 0;
								((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).RecoverLayerOptionHandover((<blockCode>5__2));
								break;
							}
							break;
							IL_0216:
							num2 = 0;
						}
					}
					end_IL_002b:;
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
		private struct <ShowHeader>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public HeaderCultivationViewData data;

			public CultivationHeaderComp <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CultivationHeaderComp cultivationHeaderComp = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = ((ETTask)(((CultivationHeaderComp)(cultivationHeaderComp)).PlayOpenAnimation())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a8;
						default:
							num2 = ((data == null) ? 0 : 8);
							continue;
						case 3:
							((CultivationHeaderComp)(cultivationHeaderComp)).DeregisterCoreBoxStarEvents();
							goto IL_009f;
						case 8:
							cultivationHeaderComp.headerCultivationViewData = data;
							((Animator)(((CultivationHeaderCompBase)(cultivationHeaderComp)).u_ComHeaderCultivationViewAnimator)).CancelCurrentAnimation();
							((UIBase)(cultivationHeaderComp)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((CultivationHeaderComp)(cultivationHeaderComp)).Update();
							((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(cultivationHeaderComp)).u_ComContainer_StarsRectTransform)).gameObject)).Active(((data.ShowCoreBoxStars ? ((byte)1) : ((byte)0))) != 0);
							num2 = (data.ShowCoreBoxStars ? 2 : 3);
							continue;
						case 2:
							((CultivationHeaderComp)(cultivationHeaderComp)).RegisterCoreBoxStarEvents();
							((CultivationHeaderComp)(cultivationHeaderComp)).RefreshCoreBoxStars();
							goto IL_009f;
						case 0:
							((CultivationHeaderComp)(cultivationHeaderComp)).DeregisterCoreBoxStarEvents();
							((UIBase)(cultivationHeaderComp)).SetActive((((byte)(0))) != 0);
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						case 7:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00a8:
							num2 = 7;
							continue;
							IL_009f:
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

		private HeaderCultivationViewData headerCultivationViewData;

		private Func<ETTask> _homeCallback;

		private Func<ETTask> _backCallback;

		private const string PointsColor = "<color=#FFC0CD>{0}</color>";

		private bool _listenCoreBoxStars;

		private bool _coreBoxRefreshPending;

		private bool _navigationPending;

		protected override void Initialize()
		{
			((UIBase)(this)).SetActive((((byte)(0))) != 0);
			((Panel_Back)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).SetClickHome((System.Action)(new System.Action(OnClickNavigationHome)));
			((Panel_Back)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(new System.Action(OnClickNavigationBack)));
			((Btn_Menu)(((Panel_BackBase)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).u_UIBtn_Menu)).SetOnClick((System.Action)(new System.Action(OnEventOpenMenuAction)));
			((CultivationHeaderComp)(this)).RegisterUpdateEvents();
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationStopListeningNotify>)(new Action<Evt_UI_CultivationStopListeningNotify>(OnStopListening)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		protected override void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_listenCoreBoxStars)
					{
						break;
					}
					return;
				case 1:
					((CultivationHeaderComp)(this)).QueueCoreBoxStarsRefresh();
					return;
				}
				num = 1;
			}
		}

		protected override void OnDestroy()
		{
			((CultivationHeaderComp)(this)).DeregisterUpdateEvents();
			((CultivationHeaderComp)(this)).DeregisterCoreBoxStarEvents();
			((Panel_Back)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).SetClickHome((System.Action)(null));
			((Panel_Back)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).SetClickBack((System.Action)(null));
			((Btn_Menu)(((Panel_BackBase)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).u_UIBtn_Menu)).RemoveClick((System.Action)(new System.Action(OnEventOpenMenuAction)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationStopListeningNotify>)(new Action<Evt_UI_CultivationStopListeningNotify>(OnStopListening)));
		}

		private void RegisterUpdateEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationFansChanged>)(new Action<Evt_CultivationFansChanged>(UpdateFans)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationAddedFansChanged>)(new Action<Evt_UI_CultivationAddedFansChanged>(UpdateAddedFans)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_CultivationPointsChanged>)(new Action<Evt_CultivationPointsChanged>(UpdatePoints)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_UI_CultivationAddedPointsChanged>)(new Action<Evt_UI_CultivationAddedPointsChanged>(UpdateAddedPoints)), (((byte)(0))) != 0);
		}

		private void DeregisterUpdateEvents()
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationFansChanged>)(new Action<Evt_CultivationFansChanged>(UpdateFans)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationAddedFansChanged>)(new Action<Evt_UI_CultivationAddedFansChanged>(UpdateAddedFans)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_CultivationPointsChanged>)(new Action<Evt_CultivationPointsChanged>(UpdatePoints)));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegisterEvent((Action<Evt_UI_CultivationAddedPointsChanged>)(new Action<Evt_UI_CultivationAddedPointsChanged>(UpdateAddedPoints)));
		}

		[AsyncStateMachine(typeof(<DefaultReturnAction>d__12))]
		private unsafe ETTask DefaultReturnAction()
		{
			<DefaultReturnAction>d__12 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<DefaultHomeAction>d__13))]
		private unsafe ETTask DefaultHomeAction()
		{
			<DefaultHomeAction>d__13 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnEventOpenMenuAction()
		{
						goto __obf_state_1214_default;
			__obf_state_1214_0:
				if (headerCultivationViewData.NoInteractEvent)
				{
					return;
				}
				goto __obf_state_1214_2;
			__obf_state_1214_default:
				if (headerCultivationViewData == null)
				{
					return;
				}
				goto __obf_state_1214_0;
			__obf_state_1214_2:
				((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CultivationMenuMainPanel>((EWindowOpenOption)(0)))).Coroutine();
				return;


		}

		protected override void OnEventClickFansAction()
		{
			((CultivationHeaderComp)(this)).ShowHeaderTips((RectTransform)(((CultivationHeaderCompBase)(this)).u_ComContainer_FansRectTransform), (ExprUtility.Xor((-1147461948), (-1147171537))), (300009), (((byte)(0))) != 0);
		}

		protected override void OnEventClickMoneyAction()
		{
			((CultivationHeaderComp)(this)).ShowHeaderTips((RectTransform)(((CultivationHeaderCompBase)(this)).u_ComContainer_MoneyRectTransform), (ExprUtility.Xor((-1553743249), (-1553510013))), (300010), (((byte)(0))) != 0);
		}

		protected override void OnEventClickStarAction()
		{
			((CultivationHeaderComp)(this)).ShowHeaderTips((RectTransform)(((CultivationHeaderCompBase)(this)).u_ComContainer_StarsRectTransform), (ExprUtility.Xor((451429579), (451730211))), (300064), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		private void ShowHeaderTips(RectTransform target, int titleId, int descId, bool singleDescriptionItem = false)
		{
			int num = 0;
			PanelMgr panelMgr4 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData6 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData5 = default;
			string text = default;
			PanelMgr panelMgr2 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData2 = default;
			Panel_SmallTipsPanelData panel_SmallTipsPanelData3 = default;
			object desc = default;
			while (true)
			{
				PanelMgr panelMgr5;
				Panel_SmallTipsPanelData panel_SmallTipsPanelData8;
				Panel_SmallTipsPanelData panel_SmallTipsPanelData7;
				string text2;
				switch (num)
				{
				case 1:
					panelMgr5 = panelMgr4;
					panel_SmallTipsPanelData8 = panel_SmallTipsPanelData6;
					panel_SmallTipsPanelData7 = panel_SmallTipsPanelData5;
					text2 = text;
					goto IL_00da;
				default:
					if (!headerCultivationViewData.NoInteractEvent)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					panelMgr5 = panelMgr4;
					panel_SmallTipsPanelData8 = panel_SmallTipsPanelData6;
					panel_SmallTipsPanelData7 = panel_SmallTipsPanelData5;
					text2 = Lang.ConvertPAndHTags((string)(text)).Replace("\r", string.Empty);
					goto IL_00da;
				case 3:
				{
					text = Lang.GetText((descId), (((byte)(0))) != 0);
					PanelMgr panelMgr3 = YIUIFramework.Singleton<PanelMgr>.Inst;
					Panel_SmallTipsPanelData panel_SmallTipsPanelData4 = new Panel_SmallTipsPanelData
					{
						target = target,
						title = Lang.GetText((titleId), (((byte)(0))) != 0)
					};
					if (!singleDescriptionItem)
					{
						panel_SmallTipsPanelData5 = panel_SmallTipsPanelData4;
						panel_SmallTipsPanelData6 = panel_SmallTipsPanelData4;
						panelMgr4 = panelMgr3;
						num = 1;
					}
					else
					{
						panel_SmallTipsPanelData5 = panel_SmallTipsPanelData4;
						panel_SmallTipsPanelData6 = panel_SmallTipsPanelData4;
						panelMgr4 = panelMgr3;
						num = 2;
					}
					break;
				}
				case 4:
					{
						PanelMgr panelMgr = panelMgr2;
						Panel_SmallTipsPanelData panel_SmallTipsPanelData = panel_SmallTipsPanelData2;
						panel_SmallTipsPanelData3.desc = (string)desc;
						panel_SmallTipsPanelData.corner = (TipsAlignCorner)6;
						panel_SmallTipsPanelData.dir = (TipsAlignDir)7;
						panel_SmallTipsPanelData.pivotOnVisualCorner = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						((ETTask)(((PanelMgr)(panelMgr)).OpenPanelAsync<Panel_SmallTipsPanel, Panel_SmallTipsPanelData>((Panel_SmallTipsPanelData)(panel_SmallTipsPanelData), (EWindowOpenOption)(0)))).Coroutine();
						return;
					}
					IL_00da:
					desc = text2;
					panel_SmallTipsPanelData3 = panel_SmallTipsPanelData7;
					panel_SmallTipsPanelData2 = panel_SmallTipsPanelData8;
					panelMgr2 = panelMgr5;
					num = 4;
					break;
				}
			}
		}

		private void OnClickNavigationHome()
		{
			((ETTask)(((CultivationHeaderComp)(this)).RunNavigationAsync((Func<ETTask>)(new Func<ETTask>(ReturnHomeAsync))))).Coroutine();
		}

		private void OnClickNavigationBack()
		{
			((ETTask)(((CultivationHeaderComp)(this)).RunNavigationAsync((Func<ETTask>)(new Func<ETTask>(ReturnBackAsync))))).Coroutine();
		}

		[AsyncStateMachine(typeof(<RunNavigationAsync>d__21))]
		private unsafe ETTask RunNavigationAsync(Func<ETTask> callback)
		{
			<RunNavigationAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.callback = callback;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReturnHomeAsync>d__22))]
		private unsafe ETTask ReturnHomeAsync()
		{
			<ReturnHomeAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ReturnBackAsync>d__23))]
		private unsafe ETTask ReturnBackAsync()
		{
			<ReturnBackAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayOpenAnimation>d__24))]
		private unsafe ETTask PlayOpenAnimation()
		{
			<PlayOpenAnimation>d__24 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayCloseAnimation>d__25))]
		private unsafe ETTask PlayCloseAnimation()
		{
			<PlayCloseAnimation>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void UpdateCommon(bool showHomeButton, bool showBackButton, Func<ETTask> homeCallback, Func<ETTask> backCallback, string title, string subTitle)
		{
			_homeCallback = homeCallback;
			_backCallback = backCallback;
			((GameObject)(((UnityEngine.Component)(((Panel_BackBase)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).u_ComBtn_HomeRectTransform)).gameObject)).Active(((showHomeButton ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Panel_BackBase)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).u_ComBtn_BackRectTransform)).gameObject)).Active(((showBackButton ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComContainer_LeftRectTransform)).gameObject)).Active(((headerCultivationViewData.ShowLeftPart ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComContainer_CenterRectTransform)).gameObject)).Active(((headerCultivationViewData.ShowCenterPart ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComContainer_RightRectTransform)).gameObject)).Active(((headerCultivationViewData.ShowRightPart ? ((byte)1) : ((byte)0))) != 0);
		}

		private void Update()
		{
			((Item_DateInfoBoard)(((CultivationHeaderCompBase)(this)).u_UIItem_DateInfoBoard)).Update((HeaderCultivationViewData)(headerCultivationViewData));
			((CultivationHeaderComp)(this)).UpdateFans((headerCultivationViewData.Fans));
			((CultivationHeaderComp)(this)).UpdateAddedFans((headerCultivationViewData.AddedFans));
			((CultivationHeaderComp)(this)).UpdatePoints((headerCultivationViewData.Points));
			((CultivationHeaderComp)(this)).UpdateAddedPoints((headerCultivationViewData.AddedPoints));
			((CultivationHeaderComp)(this)).ActiveComContainerMenu();
			((CultivationHeaderComp)(this)).UpdateCommon(((headerCultivationViewData.ShowHomeButton ? ((byte)1) : ((byte)0))) != 0, ((headerCultivationViewData.ShowBackButton ? ((byte)1) : ((byte)0))) != 0, (Func<ETTask>)(headerCultivationViewData.HomeCallback), (Func<ETTask>)(headerCultivationViewData.BackCallback), (string)(headerCultivationViewData.Title), (string)(headerCultivationViewData.SubTitle));
		}

		private void UpdateFans(int fans)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((fans < 10000) ? 0 : 2);
					break;
				case 0:
					((TMP_Text)(((CultivationHeaderCompBase)(this)).u_ComText_FansTextMeshProUGUI)).text = (string)(fans.ToString());
					((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComText_UnitRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				case 2:
					((TMP_Text)(((CultivationHeaderCompBase)(this)).u_ComText_FansTextMeshProUGUI)).text = (string)((fans).ToThousandFloorText());
					((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComText_UnitRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					return;
				}
			}
		}

		private void UpdateAddedFans(int addedFans)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComCoontainer_AddedFansRectTransform)).gameObject)).Active((((byte)(1))) != 0);
					((TMP_Text)(((CultivationHeaderCompBase)(this)).u_ComText_AddedFansTextMeshProUGUI)).text = (string)(ZString.Format((string)("+{0}"), (addedFans)));
					return;
				default:
					num = ((addedFans <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComCoontainer_AddedFansRectTransform)).gameObject)).Active((((byte)(0))) != 0);
					return;
				}
			}
		}

		private void UpdatePoints(int points)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("<color=#FFC0CD>{0}</color>"), (points));
					goto IL_0079;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = points.ToString();
					goto IL_0079;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0079:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					continue;
				}
				TextMeshProUGUI textMeshProUGUI4 = ((CultivationHeaderCompBase)(this)).u_ComText_MoneyTextMeshProUGUI;
				if (points >= ExprUtility.Multiply((-1691519837), (0)))
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
			}
		}

		private void UpdateAddedPoints(int addedPoints)
		{
			int num = 3;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				case 0:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("<color=#FFC0CD>{0}</color>"), (addedPoints));
					goto IL_00c1;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("+{0}"), (addedPoints));
					goto IL_00c1;
				case 2:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_00c1:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 2;
					continue;
				}
				((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComContainer_AddedMoneyRectTransform)).gameObject)).Active(((((uint)addedPoints > (uint)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
				TextMeshProUGUI textMeshProUGUI4 = ((CultivationHeaderCompBase)(this)).u_ComText_AddedMoneyTextMeshProUGUI;
				if (addedPoints >= ExprUtility.Multiply((-1691519837), (0)))
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 1;
				}
				else
				{
					textMeshProUGUI3 = textMeshProUGUI4;
					num = 0;
				}
			}
		}

		private unsafe void UpdateFans(Evt_CultivationFansChanged evt)
		{
			((CultivationHeaderComp)(this)).UpdateFans((((Evt_CultivationFansChanged*)((nint)(&evt)))->ChangeInfo.NextFans));
		}

		private void UpdateAddedFans(Evt_UI_CultivationAddedFansChanged evt)
		{
			((CultivationHeaderComp)(this)).UpdateAddedFans((evt.AddedFans));
		}

		private unsafe void UpdatePoints(Evt_CultivationPointsChanged evt)
		{
			((CultivationHeaderComp)(this)).UpdatePoints((((Evt_CultivationPointsChanged*)((nint)(&evt)))->ChangeInfo.NextPoints));
		}

		private void UpdateAddedPoints(Evt_UI_CultivationAddedPointsChanged evt)
		{
			((CultivationHeaderComp)(this)).UpdateAddedPoints((evt.AddedPoints));
		}

		private void RegisterCoreBoxStarEvents()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_listenCoreBoxStars)
					{
						return;
					}
					break;
				case 1:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnCoreBoxStarsChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnCoreBoxStarsChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UI_CultivationUpdateLiveExtraCondition>)(new Action<Evt_UI_CultivationUpdateLiveExtraCondition>(OnCoreBoxStarsChanged)), (((byte)(0))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_CultivationCharacterAttributesChanged>)(new Action<Evt_CultivationCharacterAttributesChanged>(OnCoreBoxStarsChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_AfterCloseBoardEditor>)(new Action<Evt_AfterCloseBoardEditor>(OnCoreBoxStarsChanged)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_AfterCloseStoreUpgrade>)(new Action<Evt_AfterCloseStoreUpgrade>(OnCoreBoxStarsChanged)), (((byte)(0))) != 0);
					_listenCoreBoxStars = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				}
				}
				num = 1;
			}
		}

		private void DeregisterCoreBoxStarEvents()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_listenCoreBoxStars)
					{
						return;
					}
					break;
				case 0:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationCharacterScheduleChanged>)(new Action<Evt_CultivationCharacterScheduleChanged>(OnCoreBoxStarsChanged)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UI_CultivationUpdateScheduleRewardBonus>)(new Action<Evt_UI_CultivationUpdateScheduleRewardBonus>(OnCoreBoxStarsChanged)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UI_CultivationUpdateLiveExtraCondition>)(new Action<Evt_UI_CultivationUpdateLiveExtraCondition>(OnCoreBoxStarsChanged)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_CultivationCharacterAttributesChanged>)(new Action<Evt_CultivationCharacterAttributesChanged>(OnCoreBoxStarsChanged)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_AfterCloseBoardEditor>)(new Action<Evt_AfterCloseBoardEditor>(OnCoreBoxStarsChanged)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_AfterCloseStoreUpgrade>)(new Action<Evt_AfterCloseStoreUpgrade>(OnCoreBoxStarsChanged)));
					_listenCoreBoxStars = (byte)(0) != 0;
					return;
				}
				}
				num = 0;
			}
		}

		private void OnCoreBoxStarsChanged<T>(T evt)
		{
			((CultivationHeaderComp)(this)).QueueCoreBoxStarsRefresh();
		}

		private void QueueCoreBoxStarsRefresh()
		{
						goto __obf_state_1215_default;
			__obf_state_1215_1:
				if (!((GameObject)(OwnerGameObject)).activeInHierarchy)
				{
					return;
				}
				goto __obf_state_1215_0;
			__obf_state_1215_default:
				if (!_coreBoxRefreshPending)
				{
					goto __obf_state_1215_1;
				}
				return;
			__obf_state_1215_0:
				_coreBoxRefreshPending = (byte)(1) != 0;
				((ETTask)(((CultivationHeaderComp)(this)).RefreshCoreBoxStarsNextFrame())).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<RefreshCoreBoxStarsNextFrame>d__40))]
		private unsafe ETTask RefreshCoreBoxStarsNextFrame()
		{
			<RefreshCoreBoxStarsNextFrame>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void RefreshCoreBoxStars()
		{
			int num = 4;
			CultivationComponent cultivationComponent = default;
			CultivationBattleComponent cultivationBattleComponent = default;
			int num2 = default;
			TextMeshProUGUI textMeshProUGUI3 = default;
			TextMeshProUGUI textMeshProUGUI = default;
			object obj = default;
			while (true)
			{
				TextMeshProUGUI textMeshProUGUI2;
				string text;
				switch (num)
				{
				default:
					cultivationComponent = ((Entity)(YIUIComponent.ClientScene)).CultivationComp();
					cultivationBattleComponent = ((CultivationComponent)(cultivationComponent)).BattleComp();
					if (cultivationBattleComponent == null)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					int num3;
					(num3, num2) = ((CultivationBattleComponent)(cultivationBattleComponent)).GetCoreBoxStarPreview(((CultivationUtil.IsScheduleArrangeStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(cultivationComponent)).GetScheduleStage())) ? ((byte)1) : ((byte)0))) != 0);
					((TMP_Text)(((CultivationHeaderCompBase)(this)).u_ComText_StarsTextMeshProUGUI)).text = (string)(num3.ToString());
					((GameObject)(((UnityEngine.Component)(((CultivationHeaderCompBase)(this)).u_ComCoontainer_AddedStarsRectTransform)).gameObject)).Active(((((uint)num2 > (uint)ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
					TextMeshProUGUI textMeshProUGUI4 = ((CultivationHeaderCompBase)(this)).u_ComText_AddedStarsTextMeshProUGUI;
					if (num2 >= 0)
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 2;
					}
					else
					{
						textMeshProUGUI3 = textMeshProUGUI4;
						num = 1;
					}
					break;
				}
				case 2:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("+{0}"), (num2));
					goto IL_0136;
				case 1:
					textMeshProUGUI2 = textMeshProUGUI3;
					text = ZString.Format((string)("<color=#FFC0CD>{0}</color>"), (num2));
					goto IL_0136;
				case 3:
					{
						((TMP_Text)(textMeshProUGUI)).text = (string)(obj);
						return;
					}
					IL_0136:
					obj = text;
					textMeshProUGUI = textMeshProUGUI2;
					num = 3;
					break;
				}
			}
		}

		private void OnStopListening(Evt_UI_CultivationStopListeningNotify evt)
		{
			((CultivationHeaderComp)(this)).DeregisterUpdateEvents();
			((CultivationHeaderComp)(this)).DeregisterCoreBoxStarEvents();
		}

		private void ActiveComContainerMenu()
		{
			FunctionUnlockComponent functionUnlockComponent = ((Entity)(YIUIComponent.ClientScene)).FunctionUnlockComp();
			((GameObject)(((UnityEngine.Component)(((Panel_BackBase)(((CultivationHeaderCompBase)(this)).u_UIPanel_Back)).u_ComSlot_MenuYIUIPrefabSlot)).gameObject)).Active(((((FunctionUnlockComponent)(functionUnlockComponent)).IsSystemUnlocked((ESystemType)(ExprUtility.Xor((597055633), (597055631)))) ? ((byte)1) : ((byte)0))) != 0);
		}

		[AsyncStateMachine(typeof(<ShowHeader>d__44))]
		public unsafe ETTask ShowHeader(HeaderCultivationViewData data)
		{
			<ShowHeader>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.data = data;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HideHeader>d__45))]
		public unsafe ETTask HideHeader(bool closeTween)
		{
			<HideHeader>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.closeTween = closeTween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
