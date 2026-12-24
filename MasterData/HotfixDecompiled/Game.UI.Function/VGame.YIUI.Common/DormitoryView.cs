namespace VGame.YIUI.Common
{
	public sealed class DormitoryView : DormitoryViewBase, IYIUIOpen
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <<HomeFromCharacterUnlockPanel>b__46_0>d : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormitoryView dormitoryView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((BaseView)(dormitoryView)).CloseAsync((((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_020a;
						case 5:
							eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterUnlockPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_0176;
						case 2:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0176;
						default:
							num2 = ((num == (1)) ? 1 : 5);
							continue;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_020a;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0176:
							num2 = 3;
							continue;
							IL_020a:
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

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			[StructLayout(LayoutKind.Auto)]
			private struct <<BackFromCharacterUnlockPanel>b__45_0>d : IAsyncStateMachine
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
							case 0:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0059;
							default:
								eTTask = ((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).ClosePanelAsync<CharacterUnlockPanel>((((byte)(1))) != 0, (((byte)(0))) != 0, (EWindowCloseOption)(ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_0059;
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
								IL_0059:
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

			public static readonly <>c <>9 = new <>c();

			public static Comparison<IPCharacterData> <>9__28_0;

			public static Func<ETTask> <>9__45_0;

			internal int <BuildData>b__28_0(IPCharacterData x, IPCharacterData y)
			{
				return y.FavorLevel.CompareTo(x.FavorLevel);
			}

			[AsyncStateMachine(typeof(<<BackFromCharacterUnlockPanel>b__45_0>d))]
			internal unsafe ETTask <BackFromCharacterUnlockPanel>b__45_0()
			{
				<<BackFromCharacterUnlockPanel>b__45_0>d obj = default;
				obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
				obj.<>1__state = -1;
				((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
				return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <BackFromCharacterUnlockPanel>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool playAnyStory;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 2 : 5);
					ETTask eTTask = default;
					object obj2 = default;
					Func<ETTask> func = default;
					object obj = default;
					while (true)
					{
						object obj3;
						Func<ETTask> func2;
						switch (num2)
						{
						case 4:
							eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)(obj2), (Func<ETTask>)(func), (LobbyDisplayRequest)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_009b;
						case 1:
							obj3 = obj;
							func2 = <>c.<>9__45_0;
							if (func2 == null)
							{
								func = func2;
								obj2 = obj3;
								num2 = 6;
								continue;
							}
							goto IL_0173;
						case 6:
							obj3 = obj2;
							func2 = (<>c.<>9__45_0 = [AsyncStateMachine(typeof(<>c.<<BackFromCharacterUnlockPanel>b__45_0>d))] () =>
							{
								<>c.<<BackFromCharacterUnlockPanel>b__45_0>d obj4 = default;
								obj4.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj4.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj4.<>t__builder)))->Start(ref obj4);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj4.<>t__builder)))->Task;
							});
							goto IL_0173;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009b;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							obj = (playAnyStory ? "CommonLoadingPanel" : string.Empty);
							num2 = 1;
							continue;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0173:
							func = func2;
							obj2 = obj3;
							num2 = 4;
							continue;
							IL_009b:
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
		private struct <CloseWithCallback>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormitoryView dormitoryView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					ETTask eTTask = default;
					System.Action action = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
						{
							((ETTask)(eTTask)).GetResult();
							System.Action onClose = dormitoryView._onClose;
							if (onClose == null)
							{
								action = onClose;
								num2 = 2;
							}
							else
							{
								action = onClose;
								num2 = 4;
							}
							continue;
						}
						case 2:
							break;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0096;
						case 4:
							action();
							break;
						default:
							{
								eTTask = ((ETTask)(((BaseView)(dormitoryView)).CloseAsync((((byte)(1))) != 0))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 0;
									continue;
								}
								goto IL_0096;
							}
							IL_0096:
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
		private struct <HomeFromCharacterUnlockPanel>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public bool playAnyStory;

			public DormitoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormitoryView CS$<>8__locals1 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					object obj = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0057;
						case 2:
							eTTask = ((ETTask)(SystemStoryUtil.PlayLobbyStory((string)(obj), (Func<ETTask>)((Func<ETTask>)([AsyncStateMachine(typeof(<<HomeFromCharacterUnlockPanel>b__46_0>d))] () =>
							{
								<<HomeFromCharacterUnlockPanel>b__46_0>d obj2 = default;
								obj2.<>t__builder = ETAsyncTaskMethodBuilder.Create();
								obj2.<>4__this = CS$<>8__locals1;
								obj2.<>1__state = -1;
								((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Start(ref obj2);
								return ((ETAsyncTaskMethodBuilder*)((nint)(&obj2.<>t__builder)))->Task;
							})), (LobbyDisplayRequest)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0057;
						default:
							obj = ((!playAnyStory) ? string.Empty : "CommonLoadingPanel");
							num2 = 2;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0057:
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
		private struct <OnClickCharacterEvent>d__43 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 3 : 1);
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
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0103;
						default:
						{
							Scene clientScene = YIUIComponent.ClientScene;
							int num3 = 4;
							TraceRt.ViewEnter((502210997));
							ETTask eTTask2 = SystemDomainChangeHelper.GotoDomainAsync((Scene)(clientScene), (ESystemDomainType)(num3), (string)(""), (default));
							TraceRt.ViewExit();
							eTTask = ((ETTask)(eTTask2)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0103;
						}
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0103:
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
		private struct <OnCloseTween>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryView <>4__this;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <task>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormitoryView dormitoryView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						dormitoryView._showPoseVersion += ExprUtility.Xor((-2097817526), (-2097817525));
						dormitoryView._listShowPoseHeld = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						<task>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 3 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 1:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 3:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_01b8;
							default:
								list.Add(((YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>)(dormitoryView.u_UILoopScrollItem_BtnDormitory)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(ExprUtility.Xor((-2097817526), (-2097817525))), (((byte)(0))) != 0));
								list.Add(((DormitoryView)(dormitoryView)).<>n__1());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_01b8;
							case 0:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_01b8:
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
								((IDisposable)<task>5__2/*cast due to constrained. prefix*/).Dispose();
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<task>5__2 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<task>5__2 = default;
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
		private struct <OnEventSlot>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryView <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				DormitoryView CS$<>8__locals2 = <>4__this;
				try
				{
					switch (0)
					{
					default:
						((ETTask)(((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).OpenPanelAsync<CharacterUnlockPanel, Action<bool>, Action<bool>>((Action<bool>)((Action<bool>)((bool playAnyStory) =>
						{
							((ETTask)(((DormitoryView)(CS$<>8__locals2)).BackFromCharacterUnlockPanel(((playAnyStory ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
						})), (Action<bool>)((Action<bool>)((bool playAnyStory) =>
						{
							((ETTask)(((DormitoryView)(CS$<>8__locals2)).HomeFromCharacterUnlockPanel(((playAnyStory ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
						})), (EWindowOpenOption)(ExprUtility.Multiply((-1691519837), (0)))))).Coroutine();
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
		private struct <OnOpen>d__18 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public DormitoryView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormitoryView dormitoryView = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 1 : 5);
					EDifferentUIheights eDifferentUIheights = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((DormitoryViewBase)(dormitoryView)).ApplyStateDifferentUIheights((DormitoryViewBase.EDifferentUIheights)((int)eDifferentUIheights));
							((DormitoryView)(dormitoryView)).RefreshList();
							eTTask = ((ETTask)(((DormitoryView)(dormitoryView)).RefreshUnlockedCharacterDetailsAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_013a;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							dormitoryView._showPoseVersion += 1;
							dormitoryView._listShowPoseHeld = (byte)(0) != 0;
							eDifferentUIheights = (EDifferentUIheights)(0);
							if (((DormitoryView)(dormitoryView)).IsDormitoryMode())
							{
								num2 = 4;
								continue;
							}
							goto IL_00d2;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013a;
						case 4:
							eDifferentUIheights = (EDifferentUIheights)ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_00d2;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_013a:
							num2 = 2;
							continue;
							IL_00d2:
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
		private struct <OnOpenTween>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public DormitoryView <>4__this;

			private int <version>5__2;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <task>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				DormitoryView dormitoryView = <>4__this;
				try
				{
					List<ETTask> list = default;
					if (num != 0)
					{
						switch (0)
						{
						}
						<version>5__2 = dormitoryView._showPoseVersion;
						<task>5__3 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						int num2 = ((num == 0) ? 5 : 0);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 6:
								if ((UnityEngine.Object)(dormitoryView.OwnerGameObject) == (UnityEngine.Object)(null))
								{
									break;
								}
								num2 = 1;
								continue;
							case 3:
								((ETTask)(eTTask)).GetResult();
								if (<version>5__2 != dormitoryView._showPoseVersion)
								{
									break;
								}
								num2 = 6;
								continue;
							default:
								list.Add(((YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>)(dormitoryView.u_UILoopScrollItem_BtnDormitory)).PlayElementAnimEvent((UIAnimationAdapter.UIAnimEvent)(0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								list.Add(((DormitoryView)(dormitoryView)).<>n__0());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 4;
									continue;
								}
								goto IL_0193;
							case 4:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 1:
								if (!((GameObject)(dormitoryView.OwnerGameObject)).activeInHierarchy)
								{
									break;
								}
								num2 = 2;
								continue;
							case 5:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0193;
							case 2:
								{
									dormitoryView._listShowPoseHeld = (byte)(1) != 0;
									((DormitoryView)(dormitoryView)).HoldVisibleShowPose();
									break;
								}
								IL_0193:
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
								if (num < 0)
								{
									goto IL_0270;
								}
								break;
							case 0:
								((IDisposable)<task>5__3/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0270:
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
					<task>5__3 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<task>5__3 = default;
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
		private struct <RefreshUnlockedCharacterDetailsAsync>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private List<int> <ipList>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					CharacterComponent characterComponent = default;
					int num2;
					if (num != 0)
					{
						switch (0)
						{
						}
						characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
						<ipList>5__2 = new List<int>();
						IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator();
						try
						{
							while (true)
							{
								IL_00c1:
								num2 = 0;
								while (true)
								{
									switch (num2)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_0081;
										}
										num2 = 1;
										continue;
									}
									IPCharacterData current = enumerator.Current;
									<ipList>5__2.Add((int)current.IP);
									goto IL_00c1;
									continue;
									end_IL_0081:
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
								if (num < 0)
								{
									enumerator?.Dispose();
								}
								break;
							}
						}
						num2 = 0;
					}
					else
					{
						num2 = 4;
					}
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if (<ipList>5__2.Count == 0)
							{
								goto end_IL_0111;
							}
							num2 = 3;
							continue;
						case 5:
						{
							bool flag = ((ETTask<bool>)(eTTask)).GetResult();
							DormRedPointHelper.RefreshEntrance();
							if (flag)
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0111;
						}
						case 1:
							DormitoryView.NotifyCharacterDataChanged((List<int>)(<ipList>5__2));
							goto end_IL_0111;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							eTTask = ((ETTask<bool>)(((CharacterComponent)(characterComponent)).RequestCharacterDetailInfoList((List<int>)(<ipList>5__2)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						num2 = 5;
						continue;
						end_IL_0111:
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
					<ipList>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<ipList>5__2 = null;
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

		public const string GuideKeyClickLobbyDorm = "ClickLobbyDorm";

		public const string GuideKeyClickDormCharacter = "ClickDormCharacter";

		public const string GuideKeyOpenDormAwardList = "u_EventOnAwardList";

		public const string GuideKeyClaimDormFavor = "clickDormFavorClaim";

		private List<YIUI_Item_BtnDormitoryElementData> _allData = new List<YIUI_Item_BtnDormitoryElementData>();

		private YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory> u_UILoopScrollItem_BtnDormitory;

		private cfg.ip_character.IPCharacterEnum _selectedCharacter;

		private int _showPoseVersion;

		private bool _listShowPoseHeld;

		private Action<cfg.ip_character.IPCharacterEnum> _characterAction;

		private System.Action _addAction;

		private System.Action _onClose;

		private bool _autoCloseOnSelect = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private RectTransform _guideUnionRect;

		private readonly Vector3[] _guideUnionCorners = new Vector3[4];

		protected override void Initialize()
		{
			u_UILoopScrollItem_BtnDormitory = new YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>(((DormitoryViewBase)(this)).u_ComLoopScrollHorizontalLoopHorizontalScrollRect, u_UILoopScrollItem_BtnDormitoryItemRenderer);
		}

		protected override void OnEnable()
		{
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).RegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)), (((byte)(0))) != 0);
			YIUIUpdateHelper.ListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(TickGuideUnionRect)));
		}

		protected override void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((GameObject)(((UnityEngine.Component)(_guideUnionRect)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				YIUIUpdateHelper.UnListenUpdate((GameObject)(OwnerGameObject), (System.Action)(new System.Action(TickGuideUnionRect)));
				((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).UnRegisterEvent((Action<Evt_NewbieGuideFindTargetUI>)(new Action<Evt_NewbieGuideFindTargetUI>(OnFindGuideTarget)));
				if ((UnityEngine.Object)(_guideUnionRect) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		[AsyncStateMachine(typeof(<OnOpen>d__18))]
		protected unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__18 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RefreshUnlockedCharacterDetailsAsync>d__19))]
		private unsafe ETTask RefreshUnlockedCharacterDetailsAsync()
		{
			<RefreshUnlockedCharacterDetailsAsync>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static void NotifyCharacterDataChanged(List<int> ipList)
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			object obj2 = default;
			int num2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 5:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent != null)
					{
						num = 1;
						continue;
					}
					return;
				case 6:
					obj = null;
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_002a;
				case 4:
					if (num2 >= ipList.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					break;
				default:
				{
					Scene clientScene = YIUIComponent.ClientScene;
					if (clientScene == null)
					{
						scene = clientScene;
						num = 6;
					}
					else
					{
						scene = clientScene;
						num = 0;
					}
					continue;
				}
				case 3:
					{
						((EventDispatcherComponent)(eventDispatcherComponent)).FireEvent((new Evt_UI_DormitoryCharacterDataChanged
						{
							CharacterIP = (cfg.ip_character.IPCharacterEnum)ipList[num2],
							Mode = 0
						}));
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_002a;
					}
					IL_002a:
					num = 4;
					continue;
				}
				obj2 = obj;
				num = 5;
			}
		}

		private void RefreshList()
		{
			((DormitoryView)(this)).BuildData();
			((YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>)(u_UILoopScrollItem_BtnDormitory)).SetDataRefresh((IList<YIUI_Item_BtnDormitoryElementData>)(_allData));
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__22))]
		protected unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__23))]
		protected unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnClose()
		{
			int num = 1;
			LobbyPanel lobbyPanel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((LobbyPanel)(lobbyPanel)).ResetDormitoryBtnToNormal();
					return;
				}
				lobbyPanel = ((BaseView)(this)).Owner as LobbyPanel;
				if (lobbyPanel != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void Configure(cfg.ip_character.IPCharacterEnum selectedCharacter, Action<cfg.ip_character.IPCharacterEnum> characterAction, System.Action addAction, bool autoCloseOnSelect = true, System.Action onClose = null)
		{
			_selectedCharacter = selectedCharacter;
			_characterAction = characterAction;
			_addAction = addAction;
			_autoCloseOnSelect = autoCloseOnSelect;
			_onClose = onClose;
			((DormitoryViewBase)(this)).ApplyStateDifferentUIheights((DormitoryViewBase.EDifferentUIheights)(1));
		}

		public void ResetConfigure()
		{
			_selectedCharacter = (cfg.ip_character.IPCharacterEnum)ExprUtility.Multiply((-1691519837), (0));
			_characterAction = null;
			_addAction = null;
			_onClose = null;
			_autoCloseOnSelect = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((DormitoryViewBase)(this)).ApplyStateDifferentUIheights((DormitoryViewBase.EDifferentUIheights)(ExprUtility.Multiply((-1691519837), (0))));
		}

		public void RefreshData(cfg.ip_character.IPCharacterEnum selectedCharacter)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_selectedCharacter = selectedCharacter;
					if (!((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					break;
				case 1:
					((DormitoryView)(this)).RefreshList();
					return;
				}
				num = 1;
			}
		}

		private void BuildData()
		{
			switch (0)
			{
			default:
			{
				_allData.Clear();
				CharacterComponent characterComponent = ((Entity)(YIUIComponent.ClientScene)).CharacterComp();
				List<IPCharacterData> list = new List<IPCharacterData>();
				int num;
				using (IEnumerator<IPCharacterData> enumerator = ((CharacterComponent)(characterComponent)).GetUnlockedIPCharacters((Func<IPCharacterData, bool>)(null)).GetEnumerator())
				{
					while (true)
					{
						IL_0088:
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0059;
								}
								num = 1;
								continue;
							}
							IPCharacterData current = enumerator.Current;
							list.Add(current);
							goto IL_0088;
							continue;
							end_IL_0059:
							break;
						}
						break;
					}
				}
				num = 0;
				Comparison<IPCharacterData> comparison = default;
				List<IPCharacterData> list2 = default;
				IPCharacterData current2 = default;
				while (true)
				{
					List<IPCharacterData> list3;
					Comparison<IPCharacterData> comparison2;
					switch (num)
					{
					default:
						list3 = list;
						comparison2 = <>c.<>9__28_0;
						if (comparison2 == null)
						{
							comparison = comparison2;
							list2 = list3;
							num = 1;
							break;
						}
						goto IL_0104;
					case 1:
						list3 = list2;
						comparison2 = (<>c.<>9__28_0 = (IPCharacterData x, IPCharacterData y) => y.FavorLevel.CompareTo(x.FavorLevel));
						goto IL_0104;
					case 2:
						{
							list2.Sort(comparison);
							List<IPCharacterData>.Enumerator enumerator2 = list.GetEnumerator();
							try
							{
								while (true)
								{
									IL_014b:
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current2 = enumerator2.Current;
											if (current2.Unlocked)
											{
												num = 0;
												continue;
											}
											break;
										case 1:
											if (enumerator2.MoveNext())
											{
												num = 2;
												continue;
											}
											goto end_IL_012b;
										case 0:
											_allData.Add(new YIUI_Item_BtnDormitoryElementData
											{
												CharacterEnum = current2.IP,
												CharacterAction = HandleCharacterClick
											});
											break;
										}
										goto IL_014b;
										continue;
										end_IL_012b:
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									_allData.Add(new YIUI_Item_BtnDormitoryElementData
									{
										IsAddItem = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
										AddAction = HandleAddClick
									});
									return;
								}
								int num2 = ((CharacterComponent)(characterComponent)).GetTotalCharacterCount();
								if (_allData.Count < num2)
								{
									num = 0;
									continue;
								}
								return;
							}
						}
						IL_0104:
						comparison = comparison2;
						list2 = list3;
						num = 2;
						break;
					}
				}
			}
			}
		}

		public void u_UILoopScrollItem_BtnDormitoryItemRenderer(int index, YIUI_Item_BtnDormitoryElementData data, Item_BtnDormitory element, bool select)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 4:
					num3 = ((data.CharacterEnum == _selectedCharacter) ? 1 : 0);
					goto IL_00a8;
				case 3:
					if (_selectedCharacter != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 4;
						break;
					}
					goto IL_005d;
				case 5:
					num3 = 0;
					goto IL_00a8;
				case 1:
					((Item_BtnDormitory)(element)).HoldShowPose();
					return;
				default:
					if (!data.IsAddItem)
					{
						num = 3;
						break;
					}
					goto IL_005d;
				case 2:
					{
						bool flag = (byte)num2 != 0;
						((Item_BtnDormitory)(element)).UpdateData((YIUI_Item_BtnDormitoryElementData)(data), ((flag ? ((byte)1) : ((byte)0))) != 0);
						if (_listShowPoseHeld)
						{
							num = 1;
							break;
						}
						return;
					}
					IL_005d:
					num = 5;
					break;
					IL_00a8:
					num2 = num3;
					num = 2;
					break;
				}
			}
		}

		private void HoldVisibleShowPose()
		{
			int num = 2;
			YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory> yIUILoopScroll = default;
			int num2 = default;
			Item_BtnDormitory item_BtnDormitory2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Item_BtnDormitory item_BtnDormitory = ((YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>)(yIUILoopScroll)).GetItemByIndex((num2), (((byte)(0))) != 0);
					if (item_BtnDormitory == null)
					{
						item_BtnDormitory2 = item_BtnDormitory;
						num = 6;
					}
					else
					{
						item_BtnDormitory2 = item_BtnDormitory;
						num = 4;
					}
					continue;
				}
				case 6:
					num = 5;
					continue;
				case 4:
					((Item_BtnDormitory)(item_BtnDormitory2)).HoldShowPose();
					goto case 6;
				default:
					yIUILoopScroll = u_UILoopScrollItem_BtnDormitory;
					if (yIUILoopScroll == null)
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					if (num2 < ((YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>)(yIUILoopScroll)).ItemEnd)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					num2 = ((YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>)(yIUILoopScroll)).ItemStart;
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				num = 0;
			}
		}

		private void HandleCharacterClick(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					((DormitoryView)(this)).SubmitEnterLivingQuartersOss((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_NewbieGuideWaitEventNotify
					{
						Key = "ClickDormCharacter"
					}));
					num = ((_characterAction != null) ? 2 : 1);
					break;
				case 0:
					((ETTask)(((DormitoryView)(this)).CloseWithCallback())).Coroutine();
					return;
				case 2:
					_characterAction(ipCharacterEnum);
					if (!_autoCloseOnSelect)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					((DormitoryView)(this)).OnClickCharacterLobby((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
					return;
				}
			}
		}

		private void OnFindGuideTarget(Evt_NewbieGuideFindTargetUI evt)
		{
			int num = 0;
			RectTransform rectTransform = default;
			int num3 = default;
			int result = default;
			int num4 = default;
			int num2 = default;
			object obj2 = default;
			Item_BtnDormitory item_BtnDormitory = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					if (((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).activeInHierarchy)
					{
						num = 4;
						break;
					}
					return;
				case 18:
					if (!((GameObject)(((UnityEngine.Component)(_guideUnionRect)).gameObject)).activeSelf)
					{
						return;
					}
					num = 6;
					break;
				case 14:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					if (num3 == result)
					{
						num = 1;
						break;
					}
					goto IL_0277;
				case 1:
					num4 = num2;
					goto IL_0217;
				case 8:
					rectTransform = (RectTransform)obj2;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 11:
					if (!_allData[num2].IsAddItem)
					{
						num = 14;
						break;
					}
					goto IL_0277;
				case 6:
					evt.Result = _guideUnionRect;
					return;
				case 17:
					num3 = 0;
					num4 = -1;
					num2 = 0;
					goto IL_03eb;
				case 20:
					if (evt.Type != (EGuideSpecialTargetType)(220001))
					{
						return;
					}
					num = 19;
					break;
				case 22:
					if (!string.Equals(evt.Param, "all", (StringComparison)5))
					{
						num = 16;
						break;
					}
					goto IL_02c2;
				case 4:
					evt.Result = rectTransform;
					return;
				case 24:
				{
					Item_BtnDormitory item_BtnDormitory2 = ((YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>)(u_UILoopScrollItem_BtnDormitory)).GetItemByIndex((num4), (((byte)(0))) != 0);
					if (item_BtnDormitory2 == null)
					{
						item_BtnDormitory = item_BtnDormitory2;
						num = 23;
					}
					else
					{
						item_BtnDormitory = item_BtnDormitory2;
						num = 9;
					}
					break;
				}
				case 13:
					if (_allData[num2] != null)
					{
						num = 11;
						break;
					}
					goto IL_0277;
				case 3:
					if (result > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 17;
						break;
					}
					return;
				case 9:
					obj = item_BtnDormitory.OwnerRectTransform;
					goto IL_0413;
				case 5:
					if (!string.IsNullOrEmpty(evt.Param))
					{
						num = 22;
						break;
					}
					goto IL_02c2;
				case 19:
					if (!((UIBase)(this)).ActiveSelf)
					{
						return;
					}
					num = 12;
					break;
				case 10:
					if (num4 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 24;
						break;
					}
					return;
				case 21:
					if (_allData == null)
					{
						return;
					}
					num = 5;
					break;
				default:
					if ((UnityEngine.Object)(evt.Result) != (UnityEngine.Object)(null))
					{
						return;
					}
					num = 20;
					break;
				case 12:
					if (u_UILoopScrollItem_BtnDormitory != null)
					{
						num = 21;
						break;
					}
					return;
				case 15:
					num2 += 1;
					goto IL_03eb;
				case 23:
					obj = null;
					goto IL_0413;
				case 25:
					((DormitoryView)(this)).RefreshGuideUnionRect();
					if ((UnityEngine.Object)(_guideUnionRect) != (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					return;
				case 16:
					if (int.TryParse(evt.Param, out result))
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						if (num2 < _allData.Count)
						{
							num = 13;
							break;
						}
						goto IL_0217;
					}
					IL_02c2:
					num = 25;
					break;
					IL_03eb:
					num = 2;
					break;
					IL_0277:
					num = 15;
					break;
					IL_0413:
					obj2 = obj;
					num = 8;
					break;
					IL_0217:
					num = 10;
					break;
				}
			}
		}

		private void TickGuideUnionRect()
		{
						goto __obf_state_1216_default;
			__obf_state_1216_0:
				if (!((GameObject)(((UnityEngine.Component)(_guideUnionRect)).gameObject)).activeSelf)
				{
					return;
				}
				goto __obf_state_1216_2;
			__obf_state_1216_default:
				if (!(UnityEngine.Object)(_guideUnionRect) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1216_0;
				}
				return;
			__obf_state_1216_2:
				((DormitoryView)(this)).RefreshGuideUnionRect();
				return;


		}

		private void RefreshGuideUnionRect()
		{
			int num = 6;
			int num7 = default;
			Item_BtnDormitory item_BtnDormitory = default;
			Vector3 vector = default;
			float num4 = default;
			float num2 = default;
			RectTransform rectTransform2 = default;
			int num6 = default;
			float num5 = default;
			float num3 = default;
			object obj2 = default;
			bool flag = default;
			RectTransform ownerRectTransform = default;
			RectTransform rectTransform = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 13:
					if (!_allData[num7].IsAddItem)
					{
						num = 19;
						break;
					}
					goto IL_0155;
				case 19:
				{
					Item_BtnDormitory item_BtnDormitory2 = ((YIUILoopScroll<YIUI_Item_BtnDormitoryElementData, Item_BtnDormitory>)(u_UILoopScrollItem_BtnDormitory)).GetItemByIndex((num7), (((byte)(0))) != 0);
					if (item_BtnDormitory2 == null)
					{
						item_BtnDormitory = item_BtnDormitory2;
						num = 17;
					}
					else
					{
						item_BtnDormitory = item_BtnDormitory2;
						num = 24;
					}
					break;
				}
				case 7:
					((GameObject)(((UnityEngine.Component)(_guideUnionRect)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				case 25:
					if (vector.y < num4)
					{
						num = 1;
						break;
					}
					goto IL_036c;
				case 14:
					num2 = vector.x;
					goto IL_0183;
				case 24:
					obj = item_BtnDormitory.OwnerRectTransform;
					goto IL_047c;
				case 22:
					if (_allData == null)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					((RectTransform)(rectTransform2)).GetWorldCorners((_guideUnionCorners));
					num6 = 0;
					goto IL_0131;
				case 8:
					num5 = vector.y;
					goto IL_02cc;
				case 4:
					num3 = vector.x;
					goto IL_016b;
				case 0:
					rectTransform2 = (RectTransform)obj2;
					if (!(UnityEngine.Object)(rectTransform2) == (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					goto IL_0155;
				case 11:
					if (((GameObject)(((UnityEngine.Component)(rectTransform2)).gameObject)).activeInHierarchy)
					{
						num = 2;
						break;
					}
					goto IL_0155;
				case 15:
					if (_allData[num7] != null)
					{
						num = 13;
						break;
					}
					goto IL_0155;
				case 10:
					if (num7 < _allData.Count)
					{
						num = 15;
					}
					else
					{
						num = (flag ? 18 : 12);
					}
					break;
				case 1:
					num4 = vector.y;
					goto IL_036c;
				case 3:
					num2 = 198212703;
					num4 = 198212703;
					num3 = -1069793968;
					num5 = -1069793968;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num7 = 0;
					goto IL_0149;
				case 21:
					if (num6 < 4)
					{
						num = 16;
						break;
					}
					goto IL_0155;
				case 9:
					if (vector.y > num5)
					{
						num = 8;
						break;
					}
					goto IL_02cc;
				default:
					ownerRectTransform = OwnerRectTransform;
					if ((UnityEngine.Object)(ownerRectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 20;
					break;
				case 12:
					if ((UnityEngine.Object)(_guideUnionRect) != (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					return;
				case 5:
					flag = (byte)(1) != 0;
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0131;
				case 16:
					vector = ((Transform)(ownerRectTransform)).InverseTransformPoint((_guideUnionCorners[num6]));
					if (vector.x < num2)
					{
						num = 14;
						break;
					}
					goto IL_0183;
				case 23:
					num7 += 1;
					goto IL_0149;
				case 20:
					if (u_UILoopScrollItem_BtnDormitory == null)
					{
						return;
					}
					num = 22;
					break;
				case 18:
					rectTransform = ((DormitoryView)(this)).EnsureGuideUnionRect((RectTransform)(ownerRectTransform));
					if ((UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 26;
					break;
				case 27:
					if (vector.x > num3)
					{
						num = 4;
						break;
					}
					goto IL_016b;
				case 17:
					obj = null;
					goto IL_047c;
				case 26:
					{
						((GameObject)(((UnityEngine.Component)(rectTransform)).gameObject)).SetActive((((byte)(1))) != 0);
						((RectTransform)(rectTransform)).anchoredPosition = (new Vector2((num2 + num3) * 1671585825, (num4 + num5) * 1671585825));
						((RectTransform)(rectTransform)).sizeDelta = (new Vector2(num3 - num2, num5 - num4));
						return;
					}
					IL_02cc:
					num = 5;
					break;
					IL_0131:
					num = 21;
					break;
					IL_047c:
					obj2 = obj;
					num = 0;
					break;
					IL_0149:
					num = 10;
					break;
					IL_0155:
					num = 23;
					break;
					IL_0183:
					num = 25;
					break;
					IL_036c:
					num = 27;
					break;
					IL_016b:
					num = 9;
					break;
				}
			}
		}

		private RectTransform EnsureGuideUnionRect(RectTransform space)
		{
						goto __obf_state_1217_default;
			__obf_state_1217_4:
				if ((UnityEngine.Object)(((Transform)(_guideUnionRect)).parent) != (UnityEngine.Object)(space))
				{
					goto __obf_state_1217_0;
				}
				goto IL_0113;
			__obf_state_1217_0:
				((Transform)(_guideUnionRect)).SetParent((Transform)(space), (((byte)(0))) != 0);
				((RectTransform)(_guideUnionRect)).anchorMin = (((RectTransform)(space)).pivot);
				((RectTransform)(_guideUnionRect)).anchorMax = (((RectTransform)(space)).pivot);
				((RectTransform)(_guideUnionRect)).pivot = (new Vector2(1671585825, 1671585825));
				goto IL_0113;
			__obf_state_1217_3:
				{
					System.Type[] array = new System.Type[1];
					array[ExprUtility.Multiply((-1691519837), (0))] = typeof(RectTransform);
					GameObject gameObject = new GameObject("GuideDormCharacterUnion", array);
					_guideUnionRect = ((GameObject)(gameObject)).GetComponent<RectTransform>();
					goto IL_0129;
				}
			__obf_state_1217_default:
				if ((UnityEngine.Object)(_guideUnionRect) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1217_3;
				}
				goto IL_0129;
			__obf_state_1217_2:
				{
					return _guideUnionRect;
				}
			IL_0113:
				goto __obf_state_1217_2;
			IL_0129:
				goto __obf_state_1217_4;


		}

		private bool IsDormitoryMode()
		{
			return _characterAction != null;
		}

		private EDormOssEnterChannel GetOssEnterChannel()
		{
						goto __obf_state_1218_default;
			__obf_state_1218_default:
				if ((UnityEngine.Object)(((DormitoryViewBase)(this)).u_ComDifferentUIheights) == (UnityEngine.Object)(null))
				{
					return (EDormOssEnterChannel)2;
				}
				goto __obf_state_1218_2;
			__obf_state_1218_2:
				if (((UIStateBinder)(((DormitoryViewBase)(this)).u_ComDifferentUIheights)).CurrentState == (1))
				{
					goto __obf_state_1218_0;
				}
				return (EDormOssEnterChannel)2;
			__obf_state_1218_0:
				return (EDormOssEnterChannel)ExprUtility.Xor((-2097817526), (-2097817525));


		}

		private void SubmitEnterLivingQuartersOss(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			if (ipCharacterEnum == cfg.ip_character.IPCharacterEnum.None)
			{
				return;
			}
			DormitoryComponent dormitoryComponent = default;
						goto __obf_state_1219_default;
			__obf_state_1219_default:
				if (((DormitoryView)(this)).IsDormitoryMode())
				{
					goto __obf_state_1219_2;
				}
				goto IL_0066;
			__obf_state_1219_0:
				dormitoryComponent = ((Entity)(YIUIComponent.ClientScene)).DormitoryComp();
				if (dormitoryComponent == null)
				{
					return;
				}
				goto __obf_state_1219_1;
			__obf_state_1219_2:
				if (ipCharacterEnum == _selectedCharacter)
				{
					return;
				}
				goto IL_0066;
			__obf_state_1219_1:
				{
					((DormitoryComponent)(dormitoryComponent)).SubmitEnterLivingQuartersOss((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum), (EDormOssEnterChannel)((int)((DormitoryView)(this)).GetOssEnterChannel()));
					return;
				}
			IL_0066:
				goto __obf_state_1219_0;


		}

		private void HandleAddClick()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((DormitoryView)(this)).CloseWithCallback())).Coroutine();
					return;
				case 3:
					_addAction();
					if (!_autoCloseOnSelect)
					{
						return;
					}
					num = 0;
					break;
				default:
					num = ((_addAction != null) ? 3 : 1);
					break;
				case 1:
					((DormitoryView)(this)).OnClickAddLobby();
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<CloseWithCallback>d__40))]
		private unsafe ETTask CloseWithCallback()
		{
			<CloseWithCallback>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnClickCharacterLobby(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			((DormitoryComponent)(((Entity)(YIUIComponent.ClientScene)).DormitoryComp())).SetCurrentDormCharacter((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum));
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).FireEvent((new Evt_UI_UpdateCharaSelectDromEntra
			{
				IPCharacterEnum = ipCharacterEnum
			}));
			((ETTask)(((DormitoryView)(this)).OnClickCharacterEvent((cfg.ip_character.IPCharacterEnum)((int)ipCharacterEnum)))).Coroutine();
			((ETTask)(((BaseView)(this)).CloseAsync((((byte)(1))) != 0))).Coroutine();
		}

		private void OnClickAddLobby()
		{
			((ETTask)(((DormitoryView)(this)).OnEventSlot())).Coroutine();
			((ETTask)(((BaseView)(this)).CloseAsync((((byte)(1))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<OnClickCharacterEvent>d__43))]
		private unsafe ETTask OnClickCharacterEvent(cfg.ip_character.IPCharacterEnum ipCharacterEnum)
		{
			<OnClickCharacterEvent>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventSlot>d__44))]
		private unsafe ETTask OnEventSlot()
		{
			<OnEventSlot>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<BackFromCharacterUnlockPanel>d__45))]
		private unsafe ETTask BackFromCharacterUnlockPanel(bool playAnyStory)
		{
			<BackFromCharacterUnlockPanel>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.playAnyStory = playAnyStory;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<HomeFromCharacterUnlockPanel>d__46))]
		private unsafe ETTask HomeFromCharacterUnlockPanel(bool playAnyStory)
		{
			<HomeFromCharacterUnlockPanel>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.playAnyStory = playAnyStory;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventClickBgAction()
		{
			((ETTask)(((DormitoryView)(this)).CloseWithCallback())).Coroutine();
		}
	}
}
