namespace VGame.YIUI.Lobby
{
	public abstract class LobbyPanelBase : BasePanel
	{
		public enum ECollect
		{
			normal,
			select
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OnEventClickAssessAction>d__574 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 2);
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
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e2;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e2;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e2:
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
		private struct <OnEventClickCloseAction>d__571 : IAsyncStateMachine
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
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0044;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0044;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0044:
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
		private struct <OnEventClickCollectAction>d__572 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 3 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00e8;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e8;
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00e8:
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
		private struct <OnEventClickGrowthAction>d__573 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 2 : 3);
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
							goto IL_00c9;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00c9;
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
							IL_00c9:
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
		private struct <OnEventDormitoryClickAction>d__565 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 0);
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
							goto IL_0090;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0090;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0090:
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
		private struct <OnEventMatchClickAction>d__562 : IAsyncStateMachine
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
							goto IL_00d4;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d4;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d4:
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
		private struct <OnEventMusicClickAction>d__564 : IAsyncStateMachine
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
							goto IL_00d1;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00d1;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00d1:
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
		private struct <OnEventPassClickAction>d__567 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 0 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_00cc;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cc;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cc:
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
		private struct <OnEventPushClickAction>d__566 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 2);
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
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_008f;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_008f;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_008f:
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
		private struct <OnEventSeasonScriptClickAction>d__563 : IAsyncStateMachine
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
					int num2 = ((num == 0) ? 1 : 3);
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00df;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00df:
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
		private struct <OnEventShopClickAction>d__568 : IAsyncStateMachine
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
					int num2 = ((num != 0) ? 0 : 1);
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
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0087;
						default:
							eTTask = ((ETTask)(ETTask.CompletedTask)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0087;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0087:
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

		public const string PkgName = "Lobby";

		public const string ResName = "LobbyPanel";

		public const string ResLoadPath = "VGameUI/Lobby/Prefabs/LobbyPanel.prefab";

		public static string Item_BtnCollect = "VGameUI/Lobby/Prefabs/DependentRes/Items/Item_BtnCollect.prefab";

		public static string Item_InteractiveGuidance = "VGameUI/Lobby/Prefabs/DependentRes/Items/Item_InteractiveGuidance.prefab";

		public override EWindowOption WindowOption => (EWindowOption)ExprUtility.Multiply((-1691519837), (0));

		public override EPanelLayer Layer => (EPanelLayer)3;

		public override EPanelOption PanelOption => (EPanelOption)36;

		public override EPanelStackOption StackOption => (EPanelStackOption)2;

		public override int Priority => 0;

		public override EUICategory Category => (EUICategory)ExprUtility.Multiply((-1691519837), (0));

		protected override float CachePanelTime => -649406715;

		public override bool PanelUseNewTransition => (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public override EPanelCoverType PanelCoverType => (EPanelCoverType)ExprUtility.Xor((-2097817526), (-2097817525));

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIButton u_ComBtn_clickCloseUIButton { get; private set; }

		public RectTransform u_ComTipsRectTransform { get; private set; }

		public Animator u_ComTipsAnimator { get; private set; }

		public RectTransform u_ComTimeRectTransform { get; private set; }

		public TextMeshProUGUI u_ComNextTimelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComAllTimelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComTimeOverRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTimeOverTextMeshProUGUI { get; private set; }

		public UIButton u_ComBtn_timeUIButton { get; private set; }

		public TextMeshProUGUI u_ComW_LabelTextMeshProUGUI { get; private set; }

		public RectTransform u_ComBtn_AddRectTransform { get; private set; }

		public UIButton u_ComBtn_AddUIButton { get; private set; }

		public RectTransform u_ComW_MatchBtnRectTransform { get; private set; }

		public UIButton u_ComW_MatchBtnUIButton { get; private set; }

		public TextMeshProUGUI u_ComMatchTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLockRectTransform { get; private set; }

		public UIAnimationAdapter u_ComLockUIAnimationAdapter_3 { get; private set; }

		public UIAnimationAdapter u_ComItem_CommonLockUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_12 { get; private set; }

		public RectTransform u_ComW_SeasonScriptBtnRectTransform { get; private set; }

		public UIButton u_ComW_SeasonScriptBtnUIButton { get; private set; }

		public TextMeshProUGUI u_ComSeasonTextTextMeshProUGUI { get; private set; }

		public RectTransform u_ComW_KeepSeasonScriptBtnRectTransform { get; private set; }

		public UIButton u_ComW_KeepSeasonScriptBtnUIButton { get; private set; }

		public RectTransform u_ComPanel_CommissionTipsRectTransform { get; private set; }

		public VGameRedDotBindMultiple u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_10 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_5 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter_3 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_4 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter_5 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter_6 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubble_4UIAnimationAdapter { get; private set; }

		public Image u_ComW_TimeBtnImage { get; private set; }

		public UIButton u_ComW_TimeBtnUIButton { get; private set; }

		public RawImage u_ComIconRawImage { get; private set; }

		public TextMeshProUGUI u_ComTextTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTextScriptsNameTextMeshProUGUI { get; private set; }

		public RectTransform u_ComGroup_particle_TipsRectTransform { get; private set; }

		public CanvasGroup u_ComGgCanvasGroup { get; private set; }

		public GenericDotweenCarousel u_ComW_CdGroupGenericDotweenCarousel { get; private set; }

		public Image u_ComCdbg_1Image { get; private set; }

		public Image u_ComCdbg_2Image { get; private set; }

		public Image u_ComCdbg_3Image { get; private set; }

		public RectTransform u_ComBtn_PassRectTransform { get; private set; }

		public UIButton u_ComBtn_PassUIButton { get; private set; }

		public RectTransform u_ComBtn_ShopRectTransform { get; private set; }

		public UIButton u_ComBtn_ShopUIButton { get; private set; }

		public RectTransform u_ComBtn_ActivityRectTransform { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_7 { get; private set; }

		public RectTransform u_ComMusicBoxRectTransform { get; private set; }

		public UIButton u_ComMusicBoxUIButton { get; private set; }

		public RectTransform u_ComBtn_PushRectTransform { get; private set; }

		public UIButton u_ComBtn_PushUIButton { get; private set; }

		public TextMeshProUGUI u_ComPushTxt01TextMeshProUGUI { get; private set; }

		public RectTransform u_ComLockRectTransform_1 { get; private set; }

		public UIAnimationAdapter u_ComLockUIAnimationAdapter_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_CommonLockUIAnimationAdapter_2 { get; private set; }

		public VGameRedDotBindMultiple u_ComVGameRedDotBindMultiple_PushVGameRedDotBindMultiple { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_2 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_6 { get; private set; }

		public UIStateBinder u_ComCollect { get; private set; }

		public RectTransform u_ComLockRectTransform_2 { get; private set; }

		public UIAnimationAdapter u_ComLockUIAnimationAdapter_2 { get; private set; }

		public UIAnimationAdapter u_ComItem_CommonLockUIAnimationAdapter_3 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_11 { get; private set; }

		public RectTransform u_ComBtn_DormitoryRectTransform { get; private set; }

		public UIButton u_ComBtn_DormitoryUIButton { get; private set; }

		public UIStateBinder u_ComBtn_DormitoryUIStateBinder { get; private set; }

		public TextMeshProUGUI u_ComDormTxt01TextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_3 { get; private set; }

		public VGameRedDotBindMultiple u_ComVGameRedDotBindMultipleVGameRedDotBindMultiple { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubble_1UIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubble_1UIAnimationAdapter_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_1 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_9 { get; private set; }

		public TextMeshProUGUI u_ComTxt_LvTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_LvNumTextMeshProUGUI { get; private set; }

		public VGameRedDotBindMultiple u_ComVGameRedDotBindMultiple_AssessVGameRedDotBindMultiple { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointUIAnimationAdapter_8 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter_2 { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComItem_RedPointBubbleUIAnimationAdapter_4 { get; private set; }

		public RectTransform u_ComLockRectTransform_3 { get; private set; }

		public UIAnimationAdapter u_ComLockUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_LvNum_1TextMeshProUGUI { get; private set; }

		public UIAnimationAdapter u_ComItem_CommonLockUIAnimationAdapter_1 { get; private set; }

		public VGameRedDotBindMultiple u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple { get; private set; }

		public YIUIMatchUIElementSlot u_ComSlot_CollectYIUIMatchUIElementSlot { get; private set; }

		public YIUIPrefabSlot u_ComSlot_Collect_1YIUIPrefabSlot { get; private set; }

		public YIUIMatchUIElementSlot u_ComNode_TopYIUIMatchUIElementSlot { get; private set; }

		public HeaderLobby u_UIHeaderLobby { get; private set; }

		public Item_InteractiveGuidance u_UIItem_InteractiveGuidance_Right { get; private set; }

		public Item_InteractiveGuidance u_UIItem_InteractiveGuidance_Left { get; private set; }

		public List<Item_InteractiveGuidance> Item_InteractiveGuidanceList { get; private set; }

		public UITaskEventP0 u_EventMatchClick { get; private set; }

		protected UITaskEventHandleP0 u_EventMatchClickHandle { get; private set; }

		public UITaskEventP0 u_EventSeasonScriptClick { get; private set; }

		protected UITaskEventHandleP0 u_EventSeasonScriptClickHandle { get; private set; }

		public UITaskEventP0 u_EventMusicClick { get; private set; }

		protected UITaskEventHandleP0 u_EventMusicClickHandle { get; private set; }

		public UITaskEventP0 u_EventDormitoryClick { get; private set; }

		protected UITaskEventHandleP0 u_EventDormitoryClickHandle { get; private set; }

		public UITaskEventP0 u_EventPushClick { get; private set; }

		protected UITaskEventHandleP0 u_EventPushClickHandle { get; private set; }

		public UITaskEventP0 u_EventPassClick { get; private set; }

		protected UITaskEventHandleP0 u_EventPassClickHandle { get; private set; }

		public UITaskEventP0 u_EventShopClick { get; private set; }

		protected UITaskEventHandleP0 u_EventShopClickHandle { get; private set; }

		public UIEventP0 u_EventClickEnergy { get; private set; }

		protected UIEventHandleP0 u_EventClickEnergyHandle { get; private set; }

		public UIEventP0 u_EventClickTime { get; private set; }

		protected UIEventHandleP0 u_EventClickTimeHandle { get; private set; }

		public UITaskEventP0 u_EventClickClose { get; private set; }

		protected UITaskEventHandleP0 u_EventClickCloseHandle { get; private set; }

		public UITaskEventP0 u_EventClickCollect { get; private set; }

		protected UITaskEventHandleP0 u_EventClickCollectHandle { get; private set; }

		public UITaskEventP0 u_EventClickGrowth { get; private set; }

		protected UITaskEventHandleP0 u_EventClickGrowthHandle { get; private set; }

		public UITaskEventP0 u_EventClickAssess { get; private set; }

		protected UITaskEventHandleP0 u_EventClickAssessHandle { get; private set; }

		public UIEventP0 u_EventActivity { get; private set; }

		protected UIEventHandleP0 u_EventActivityHandle { get; private set; }

		public UIEventP0 u_EventBanner1 { get; private set; }

		protected UIEventHandleP0 u_EventBanner1Handle { get; private set; }

		public UIEventP0 u_EventBanner2 { get; private set; }

		protected UIEventHandleP0 u_EventBanner2Handle { get; private set; }

		public UIEventP0 u_EventBanner3 { get; private set; }

		protected UIEventHandleP0 u_EventBanner3Handle { get; private set; }

		public UIEventP0 u_EventBannerHit { get; private set; }

		protected UIEventHandleP0 u_EventBannerHitHandle { get; private set; }

		public override void GetDependentRes(List<string> lstRes, ParamVo paramVo)
		{
			lstRes.Add(Item_BtnCollect);
			lstRes.Add(Item_InteractiveGuidance);
		}

		protected sealed override void UIBind()
		{
			((LobbyPanelBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((LobbyPanelBase)(this)).u_ComBtn_clickCloseUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_clickCloseUIButton")));
			((LobbyPanelBase)(this)).u_ComTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTipsRectTransform")));
			((LobbyPanelBase)(this)).u_ComTipsAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTipsAnimator")));
			((LobbyPanelBase)(this)).u_ComTimeRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTimeRectTransform")));
			((LobbyPanelBase)(this)).u_ComNextTimelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComNextTimelTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComAllTimelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComAllTimelTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComTimeOverRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTimeOverRectTransform")));
			((LobbyPanelBase)(this)).u_ComTimeOverTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTimeOverTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComBtn_timeUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_timeUIButton")));
			((LobbyPanelBase)(this)).u_ComW_LabelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComW_LabelTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComBtn_AddRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_AddRectTransform")));
			((LobbyPanelBase)(this)).u_ComBtn_AddUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_AddUIButton")));
			((LobbyPanelBase)(this)).u_ComW_MatchBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_MatchBtnRectTransform")));
			((LobbyPanelBase)(this)).u_ComW_MatchBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_MatchBtnUIButton")));
			((LobbyPanelBase)(this)).u_ComMatchTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComMatchTextTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComLockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform")));
			((LobbyPanelBase)(this)).u_ComLockUIAnimationAdapter_3 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLockUIAnimationAdapter_3")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComLockUIAnimationAdapter_3;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((LobbyPanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CommonLockUIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((LobbyPanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_12 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_12")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_12;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((LobbyPanelBase)(this)).u_ComW_SeasonScriptBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_SeasonScriptBtnRectTransform")));
			((LobbyPanelBase)(this)).u_ComW_SeasonScriptBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_SeasonScriptBtnUIButton")));
			((LobbyPanelBase)(this)).u_ComSeasonTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComSeasonTextTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComW_KeepSeasonScriptBtnRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComW_KeepSeasonScriptBtnRectTransform")));
			((LobbyPanelBase)(this)).u_ComW_KeepSeasonScriptBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_KeepSeasonScriptBtnUIButton")));
			((LobbyPanelBase)(this)).u_ComPanel_CommissionTipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComPanel_CommissionTipsRectTransform")));
			((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple = (VGameRedDotBindMultiple)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindMultiple>((string)("u_ComVGameRedDotBindMultiple_SeasonScriptVGameRedDotBindMultiple")));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_10 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_10")));
			UIAnimationAdapter[] array4 = new UIAnimationAdapter[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_10;
			((UIBase)(this)).AddExtraAnimAdapter((array4));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_5 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_5")));
			UIAnimationAdapter[] array5 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array5[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_5;
			((UIBase)(this)).AddExtraAnimAdapter((array5));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_3 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter_3")));
			UIAnimationAdapter[] array6 = new UIAnimationAdapter[1];
			array6[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_3;
			((UIBase)(this)).AddExtraAnimAdapter((array6));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_4 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_4")));
			UIAnimationAdapter[] array7 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array7[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_4;
			((UIBase)(this)).AddExtraAnimAdapter((array7));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_5 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter_5")));
			UIAnimationAdapter[] array8 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array8[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_5;
			((UIBase)(this)).AddExtraAnimAdapter((array8));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_6 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter_6")));
			UIAnimationAdapter[] array9 = new UIAnimationAdapter[1];
			array9[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_6;
			((UIBase)(this)).AddExtraAnimAdapter((array9));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubble_4UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubble_4UIAnimationAdapter")));
			UIAnimationAdapter[] array10 = new UIAnimationAdapter[1];
			array10[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubble_4UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array10));
			((LobbyPanelBase)(this)).u_ComW_TimeBtnImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComW_TimeBtnImage")));
			((LobbyPanelBase)(this)).u_ComW_TimeBtnUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComW_TimeBtnUIButton")));
			((LobbyPanelBase)(this)).u_ComIconRawImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComIconRawImage")));
			((LobbyPanelBase)(this)).u_ComTextTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComTextScriptsNameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTextScriptsNameTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComGroup_particle_TipsRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComGroup_particle_TipsRectTransform")));
			((LobbyPanelBase)(this)).u_ComGgCanvasGroup = (CanvasGroup)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasGroup>((string)("u_ComGgCanvasGroup")));
			((LobbyPanelBase)(this)).u_ComW_CdGroupGenericDotweenCarousel = (GenericDotweenCarousel)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<GenericDotweenCarousel>((string)("u_ComW_CdGroupGenericDotweenCarousel")));
			((LobbyPanelBase)(this)).u_ComCdbg_1Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCdbg_1Image")));
			((LobbyPanelBase)(this)).u_ComCdbg_2Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCdbg_2Image")));
			((LobbyPanelBase)(this)).u_ComCdbg_3Image = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComCdbg_3Image")));
			((LobbyPanelBase)(this)).u_ComBtn_PassRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_PassRectTransform")));
			((LobbyPanelBase)(this)).u_ComBtn_PassUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PassUIButton")));
			((LobbyPanelBase)(this)).u_ComBtn_ShopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ShopRectTransform")));
			((LobbyPanelBase)(this)).u_ComBtn_ShopUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_ShopUIButton")));
			((LobbyPanelBase)(this)).u_ComBtn_ActivityRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_ActivityRectTransform")));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_7 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_7")));
			UIAnimationAdapter[] array11 = new UIAnimationAdapter[1];
			array11[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_7;
			((UIBase)(this)).AddExtraAnimAdapter((array11));
			((LobbyPanelBase)(this)).u_ComMusicBoxRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMusicBoxRectTransform")));
			((LobbyPanelBase)(this)).u_ComMusicBoxUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMusicBoxUIButton")));
			((LobbyPanelBase)(this)).u_ComBtn_PushRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_PushRectTransform")));
			((LobbyPanelBase)(this)).u_ComBtn_PushUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_PushUIButton")));
			((LobbyPanelBase)(this)).u_ComPushTxt01TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPushTxt01TextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComLockRectTransform_1 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform_1")));
			((LobbyPanelBase)(this)).u_ComLockUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLockUIAnimationAdapter_1")));
			UIAnimationAdapter[] array12 = new UIAnimationAdapter[1];
			array12[0] = ((LobbyPanelBase)(this)).u_ComLockUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array12));
			((LobbyPanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CommonLockUIAnimationAdapter_2")));
			UIAnimationAdapter[] array13 = new UIAnimationAdapter[1];
			array13[0] = ((LobbyPanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array13));
			((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_PushVGameRedDotBindMultiple = (VGameRedDotBindMultiple)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindMultiple>((string)("u_ComVGameRedDotBindMultiple_PushVGameRedDotBindMultiple")));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_2")));
			UIAnimationAdapter[] array14 = new UIAnimationAdapter[1];
			array14[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array14));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_6 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_6")));
			UIAnimationAdapter[] array15 = new UIAnimationAdapter[1];
			array15[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_6;
			((UIBase)(this)).AddExtraAnimAdapter((array15));
			((LobbyPanelBase)(this)).u_ComCollect = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCollect")));
			((LobbyPanelBase)(this)).u_ComLockRectTransform_2 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform_2")));
			((LobbyPanelBase)(this)).u_ComLockUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLockUIAnimationAdapter_2")));
			UIAnimationAdapter[] array16 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array16[0] = ((LobbyPanelBase)(this)).u_ComLockUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array16));
			((LobbyPanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter_3 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CommonLockUIAnimationAdapter_3")));
			UIAnimationAdapter[] array17 = new UIAnimationAdapter[1];
			array17[0] = ((LobbyPanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter_3;
			((UIBase)(this)).AddExtraAnimAdapter((array17));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_11 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_11")));
			UIAnimationAdapter[] array18 = new UIAnimationAdapter[1];
			array18[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_11;
			((UIBase)(this)).AddExtraAnimAdapter((array18));
			((LobbyPanelBase)(this)).u_ComBtn_DormitoryRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComBtn_DormitoryRectTransform")));
			((LobbyPanelBase)(this)).u_ComBtn_DormitoryUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComBtn_DormitoryUIButton")));
			((LobbyPanelBase)(this)).u_ComBtn_DormitoryUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBtn_DormitoryUIStateBinder")));
			((LobbyPanelBase)(this)).u_ComDormTxt01TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDormTxt01TextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_3 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_3")));
			UIAnimationAdapter[] array19 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array19[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_3;
			((UIBase)(this)).AddExtraAnimAdapter((array19));
			((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultipleVGameRedDotBindMultiple = (VGameRedDotBindMultiple)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindMultiple>((string)("u_ComVGameRedDotBindMultipleVGameRedDotBindMultiple")));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter")));
			UIAnimationAdapter[] array20 = new UIAnimationAdapter[1];
			array20[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array20));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter_1")));
			UIAnimationAdapter[] array21 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array21[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array21));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubble_1UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubble_1UIAnimationAdapter")));
			UIAnimationAdapter[] array22 = new UIAnimationAdapter[1];
			array22[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubble_1UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array22));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubble_1UIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubble_1UIAnimationAdapter_1")));
			UIAnimationAdapter[] array23 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array23[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubble_1UIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array23));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_1")));
			UIAnimationAdapter[] array24 = new UIAnimationAdapter[1];
			array24[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array24));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_9 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_9")));
			UIAnimationAdapter[] array25 = new UIAnimationAdapter[1];
			array25[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_9;
			((UIBase)(this)).AddExtraAnimAdapter((array25));
			((LobbyPanelBase)(this)).u_ComTxt_LvTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LvTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComTxt_LvNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LvNumTextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_AssessVGameRedDotBindMultiple = (VGameRedDotBindMultiple)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindMultiple>((string)("u_ComVGameRedDotBindMultiple_AssessVGameRedDotBindMultiple")));
			((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_8 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointUIAnimationAdapter_8")));
			UIAnimationAdapter[] array26 = new UIAnimationAdapter[1];
			array26[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointUIAnimationAdapter_8;
			((UIBase)(this)).AddExtraAnimAdapter((array26));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_2 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter_2")));
			UIAnimationAdapter[] array27 = new UIAnimationAdapter[1];
			array27[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_2;
			((UIBase)(this)).AddExtraAnimAdapter((array27));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter")));
			UIAnimationAdapter[] array28 = new UIAnimationAdapter[1];
			array28[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array28));
			((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_4 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_RedPointBubbleUIAnimationAdapter_4")));
			UIAnimationAdapter[] array29 = new UIAnimationAdapter[1];
			array29[0] = ((LobbyPanelBase)(this)).u_ComItem_RedPointBubbleUIAnimationAdapter_4;
			((UIBase)(this)).AddExtraAnimAdapter((array29));
			((LobbyPanelBase)(this)).u_ComLockRectTransform_3 = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLockRectTransform_3")));
			((LobbyPanelBase)(this)).u_ComLockUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComLockUIAnimationAdapter")));
			UIAnimationAdapter[] array30 = new UIAnimationAdapter[1];
			array30[ExprUtility.Multiply((-1691519837), (0))] = ((LobbyPanelBase)(this)).u_ComLockUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array30));
			((LobbyPanelBase)(this)).u_ComTxt_LvNum_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_LvNum_1TextMeshProUGUI")));
			((LobbyPanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter_1 = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_CommonLockUIAnimationAdapter_1")));
			UIAnimationAdapter[] array31 = new UIAnimationAdapter[1];
			array31[0] = ((LobbyPanelBase)(this)).u_ComItem_CommonLockUIAnimationAdapter_1;
			((UIBase)(this)).AddExtraAnimAdapter((array31));
			((LobbyPanelBase)(this)).u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple = (VGameRedDotBindMultiple)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<VGameRedDotBindMultiple>((string)("u_ComVGameRedDotBindMultiple_LeftBtnGroupVGameRedDotBindMultiple")));
			((LobbyPanelBase)(this)).u_ComSlot_CollectYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComSlot_CollectYIUIMatchUIElementSlot")));
			((LobbyPanelBase)(this)).u_ComSlot_Collect_1YIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_Collect_1YIUIPrefabSlot")));
			((LobbyPanelBase)(this)).u_ComNode_TopYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComNode_TopYIUIMatchUIElementSlot")));
			((LobbyPanelBase)(this)).u_EventMatchClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventMatchClick")));
			((LobbyPanelBase)(this)).u_EventMatchClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventMatchClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventMatchClickAction))));
			((LobbyPanelBase)(this)).u_EventSeasonScriptClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventSeasonScriptClick")));
			((LobbyPanelBase)(this)).u_EventSeasonScriptClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventSeasonScriptClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventSeasonScriptClickAction))));
			((LobbyPanelBase)(this)).u_EventMusicClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventMusicClick")));
			((LobbyPanelBase)(this)).u_EventMusicClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventMusicClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventMusicClickAction))));
			((LobbyPanelBase)(this)).u_EventDormitoryClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventDormitoryClick")));
			((LobbyPanelBase)(this)).u_EventDormitoryClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventDormitoryClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventDormitoryClickAction))));
			((LobbyPanelBase)(this)).u_EventPushClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventPushClick")));
			((LobbyPanelBase)(this)).u_EventPushClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventPushClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventPushClickAction))));
			((LobbyPanelBase)(this)).u_EventPassClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventPassClick")));
			((LobbyPanelBase)(this)).u_EventPassClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventPassClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventPassClickAction))));
			((LobbyPanelBase)(this)).u_EventShopClick = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventShopClick")));
			((LobbyPanelBase)(this)).u_EventShopClickHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventShopClick)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventShopClickAction))));
			((LobbyPanelBase)(this)).u_EventClickEnergy = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickEnergy")));
			((LobbyPanelBase)(this)).u_EventClickEnergyHandle = (UIEventHandleP0)(((UIEventP0)(((LobbyPanelBase)(this)).u_EventClickEnergy)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickEnergyAction))));
			((LobbyPanelBase)(this)).u_EventClickTime = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickTime")));
			((LobbyPanelBase)(this)).u_EventClickTimeHandle = (UIEventHandleP0)(((UIEventP0)(((LobbyPanelBase)(this)).u_EventClickTime)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickTimeAction))));
			((LobbyPanelBase)(this)).u_EventClickClose = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickClose")));
			((LobbyPanelBase)(this)).u_EventClickCloseHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventClickClose)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickCloseAction))));
			((LobbyPanelBase)(this)).u_EventClickCollect = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickCollect")));
			((LobbyPanelBase)(this)).u_EventClickCollectHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventClickCollect)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickCollectAction))));
			((LobbyPanelBase)(this)).u_EventClickGrowth = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickGrowth")));
			((LobbyPanelBase)(this)).u_EventClickGrowthHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventClickGrowth)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickGrowthAction))));
			((LobbyPanelBase)(this)).u_EventClickAssess = (UITaskEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UITaskEventP0>((string)("u_EventClickAssess")));
			((LobbyPanelBase)(this)).u_EventClickAssessHandle = (UITaskEventHandleP0)(((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventClickAssess)).Add((UITaskEventDelegate)(new UITaskEventDelegate(OnEventClickAssessAction))));
			((LobbyPanelBase)(this)).u_EventActivity = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventActivity")));
			((LobbyPanelBase)(this)).u_EventActivityHandle = (UIEventHandleP0)(((UIEventP0)(((LobbyPanelBase)(this)).u_EventActivity)).Add((UIEventDelegate)(new UIEventDelegate(OnEventActivityAction))));
			((LobbyPanelBase)(this)).u_EventBanner1 = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBanner1")));
			((LobbyPanelBase)(this)).u_EventBanner1Handle = (UIEventHandleP0)(((UIEventP0)(((LobbyPanelBase)(this)).u_EventBanner1)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBanner1Action))));
			((LobbyPanelBase)(this)).u_EventBanner2 = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBanner2")));
			((LobbyPanelBase)(this)).u_EventBanner2Handle = (UIEventHandleP0)(((UIEventP0)(((LobbyPanelBase)(this)).u_EventBanner2)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBanner2Action))));
			((LobbyPanelBase)(this)).u_EventBanner3 = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBanner3")));
			((LobbyPanelBase)(this)).u_EventBanner3Handle = (UIEventHandleP0)(((UIEventP0)(((LobbyPanelBase)(this)).u_EventBanner3)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBanner3Action))));
			((LobbyPanelBase)(this)).u_EventBannerHit = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventBannerHit")));
			((LobbyPanelBase)(this)).u_EventBannerHitHandle = (UIEventHandleP0)(((UIEventP0)(((LobbyPanelBase)(this)).u_EventBannerHit)).Add((UIEventDelegate)(new UIEventDelegate(OnEventBannerHitAction))));
			((LobbyPanelBase)(this)).u_UIHeaderLobby = (HeaderLobby)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<HeaderLobby>((string)("HeaderLobby")));
			((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Right = (Item_InteractiveGuidance)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_InteractiveGuidance>((string)("Item_InteractiveGuidance_Right")));
			((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Left = (Item_InteractiveGuidance)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_InteractiveGuidance>((string)("Item_InteractiveGuidance_Left")));
			((LobbyPanelBase)(this)).Item_InteractiveGuidanceList = (List<Item_InteractiveGuidance>)(new List<Item_InteractiveGuidance>(2)
			{
				((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Right,
				((LobbyPanelBase)(this)).u_UIItem_InteractiveGuidance_Left
			});
		}

		protected sealed override void UnUIBind()
		{
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventMatchClick)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventMatchClickHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventSeasonScriptClick)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventSeasonScriptClickHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventMusicClick)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventMusicClickHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventDormitoryClick)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventDormitoryClickHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventPushClick)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventPushClickHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventPassClick)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventPassClickHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventShopClick)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventShopClickHandle));
			((UIEventP0)(((LobbyPanelBase)(this)).u_EventClickEnergy)).Remove((UIEventHandleP0)(((LobbyPanelBase)(this)).u_EventClickEnergyHandle));
			((UIEventP0)(((LobbyPanelBase)(this)).u_EventClickTime)).Remove((UIEventHandleP0)(((LobbyPanelBase)(this)).u_EventClickTimeHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventClickClose)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventClickCloseHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventClickCollect)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventClickCollectHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventClickGrowth)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventClickGrowthHandle));
			((UITaskEventP0)(((LobbyPanelBase)(this)).u_EventClickAssess)).Remove((UITaskEventHandleP0)(((LobbyPanelBase)(this)).u_EventClickAssessHandle));
			((UIEventP0)(((LobbyPanelBase)(this)).u_EventActivity)).Remove((UIEventHandleP0)(((LobbyPanelBase)(this)).u_EventActivityHandle));
			((UIEventP0)(((LobbyPanelBase)(this)).u_EventBanner1)).Remove((UIEventHandleP0)(((LobbyPanelBase)(this)).u_EventBanner1Handle));
			((UIEventP0)(((LobbyPanelBase)(this)).u_EventBanner2)).Remove((UIEventHandleP0)(((LobbyPanelBase)(this)).u_EventBanner2Handle));
			((UIEventP0)(((LobbyPanelBase)(this)).u_EventBanner3)).Remove((UIEventHandleP0)(((LobbyPanelBase)(this)).u_EventBanner3Handle));
			((UIEventP0)(((LobbyPanelBase)(this)).u_EventBannerHit)).Remove((UIEventHandleP0)(((LobbyPanelBase)(this)).u_EventBannerHitHandle));
		}

		[AsyncStateMachine(typeof(<OnEventMatchClickAction>d__562))]
		protected unsafe virtual ETTask OnEventMatchClickAction()
		{
			<OnEventMatchClickAction>d__562 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventSeasonScriptClickAction>d__563))]
		protected unsafe virtual ETTask OnEventSeasonScriptClickAction()
		{
			<OnEventSeasonScriptClickAction>d__563 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventMusicClickAction>d__564))]
		protected unsafe virtual ETTask OnEventMusicClickAction()
		{
			<OnEventMusicClickAction>d__564 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventDormitoryClickAction>d__565))]
		protected unsafe virtual ETTask OnEventDormitoryClickAction()
		{
			<OnEventDormitoryClickAction>d__565 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventPushClickAction>d__566))]
		protected unsafe virtual ETTask OnEventPushClickAction()
		{
			<OnEventPushClickAction>d__566 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventPassClickAction>d__567))]
		protected unsafe virtual ETTask OnEventPassClickAction()
		{
			<OnEventPassClickAction>d__567 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventShopClickAction>d__568))]
		protected unsafe virtual ETTask OnEventShopClickAction()
		{
			<OnEventShopClickAction>d__568 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventClickEnergyAction()
		{
		}

		protected virtual void OnEventClickTimeAction()
		{
		}

		[AsyncStateMachine(typeof(<OnEventClickCloseAction>d__571))]
		protected unsafe virtual ETTask OnEventClickCloseAction()
		{
			<OnEventClickCloseAction>d__571 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventClickCollectAction>d__572))]
		protected unsafe virtual ETTask OnEventClickCollectAction()
		{
			<OnEventClickCollectAction>d__572 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventClickGrowthAction>d__573))]
		protected unsafe virtual ETTask OnEventClickGrowthAction()
		{
			<OnEventClickGrowthAction>d__573 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEventClickAssessAction>d__574))]
		protected unsafe virtual ETTask OnEventClickAssessAction()
		{
			<OnEventClickAssessAction>d__574 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected virtual void OnEventActivityAction()
		{
		}

		protected virtual void OnEventBanner1Action()
		{
		}

		protected virtual void OnEventBanner2Action()
		{
		}

		protected virtual void OnEventBanner3Action()
		{
		}

		protected virtual void OnEventBannerHitAction()
		{
		}

		public virtual void ApplyStateCollect(ECollect stateEnum)
		{
			((UIStateBinder)(((LobbyPanelBase)(this)).u_ComCollect)).ApplyState(((int)stateEnum));
		}
	}
}
