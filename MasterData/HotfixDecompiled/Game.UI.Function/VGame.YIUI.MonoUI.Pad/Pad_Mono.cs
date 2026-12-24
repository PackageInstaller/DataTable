namespace VGame.YIUI.MonoUI.Pad
{
	public class Pad_Mono : VGameMonoUIBase
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <AutoDestroyAfterDisableAsync>d__43 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pad_Mono <>4__this;

			public int version;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 6 : 3);
					ETTask eTTask = default;
					TimerComponent timerComponent = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (!((GameObject)(((UnityEngine.Component)(pad_Mono)).gameObject)).activeInHierarchy)
							{
								num2 = 7;
								continue;
							}
							break;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(timerComponent)).WaitAsync((10000), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_0137;
						case 9:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							if (pad_Mono._disableAutoDestroyVersion != version)
							{
								break;
							}
							num2 = 4;
							continue;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if ((UnityEngine.Object)(pad_Mono) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 0;
							continue;
						case 4:
							if ((object)Pad_Mono.Instance != pad_Mono)
							{
								break;
							}
							num2 = 10;
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0137;
						case 0:
							if (!(UnityEngine.Object)(((UnityEngine.Component)(pad_Mono)).gameObject) == (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							break;
						case 7:
							if (pad_Mono._isDestroying)
							{
								break;
							}
							num2 = 8;
							continue;
						default:
							timerComponent = ET.Singleton<TimerComponent>.Instance;
							if (timerComponent != null)
							{
								num2 = 5;
								continue;
							}
							break;
						case 10:
							{
								Pad_Mono.DestroyPad();
								break;
							}
							IL_0137:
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
		private struct <CloseAsync>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pad_Mono <>4__this;

			public bool tween;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 1);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask)(((VGameMonoUIBase)(pad_Mono)).InternalCloseTween(((tween ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0059;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0059;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameMonoUIBase)(pad_Mono)).Opened = (((byte)(0))) != 0;
								((VGameMonoUIBase)(pad_Mono)).OnClose();
								break;
							}
							IL_0059:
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
		private struct <CloseCurrentViewAsync>d__47 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pad_Mono <>4__this;

			private VGameMonoUIBase <view>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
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
							goto IL_0104;
						case 3:
							pad_Mono._currentView = null;
							((VGameMonoUIBase)(<view>5__2)).Opened = (((byte)(0))) != 0;
							eTTask = ((ETTask)(((VGameMonoUIBase)(<view>5__2)).InternalCloseTween((((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_0104;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							<view>5__2 = pad_Mono._currentView;
							if (!(UnityEngine.Object)(<view>5__2) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						case 4:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameMonoUIBase)(<view>5__2)).OnClose();
								break;
							}
							IL_0104:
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
					<view>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<view>5__2 = null;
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
		private struct <OnCloseTween>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pad_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 3:
							pad_Mono._canClickClose = (byte)(0) != 0;
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30234), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
							((Pad_Mono)(pad_Mono)).PlayCameraAnim((string)(pad_Mono.padComponent.cameraEndAnim));
							if ((UnityEngine.Object)(pad_Mono.u_ComPad_1023Animator))
							{
								num2 = 9;
								continue;
							}
							goto IL_028c;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 3 : 8);
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0074;
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_028c;
						case 9:
							eTTask = ((ETTask)(((Animator)(pad_Mono.u_ComPad_1023Animator)).PlayAndWaitAnimation((((YIUI_PadComponent)(pad_Mono.padComponent)).endHash), (1913848805), (1908845755), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0074;
						case 4:
							((Pad_Mono)(pad_Mono)).ReturnCamera();
							eTTask = ((ETTask)(((Pad_Mono)(pad_Mono)).CloseCurrentViewAsync())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_006b;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006b;
						case 2:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_028c:
							num2 = 4;
							continue;
							IL_006b:
							num2 = 2;
							continue;
							IL_0074:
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
		private struct <OnOpen>d__44 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Pad_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 4 : 2);
					ETTask eTTask = default;
					Evt_OpenPadNew evt_OpenPadNew = default;
					ETTask<bool> eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							num2 = (PadOpenData.TryConsume(out evt_OpenPadNew) ? 7 : 8);
							continue;
						case 7:
							eTTask2 = ((ETTask<bool>)(((Pad_Mono)(pad_Mono)).OnOpen((evt_OpenPadNew)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_022a;
						default:
							num2 = ((num != (1)) ? 5 : 9);
							continue;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_021e;
						case 0:
							flag = ((ETTask<bool>)(eTTask2)).GetResult();
							break;
						case 8:
							eTTask = ((ETTask)(((Pad_Mono)(pad_Mono)).OpenViewAsync((EPadPanelViewEnum)(ExprUtility.Xor((-2097817526), (-2097817525))), (null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_021e;
						case 4:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_022a;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 6:
							{
								((ETTask)(eTTask)).GetResult();
								flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								break;
							}
							IL_021e:
							num2 = 6;
							continue;
							IL_022a:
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
		private struct <OnOpen>d__45 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public Evt_OpenPadNew args;

			public Pad_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 12 : 11);
					ETTask eTTask = default;
					EPadPanelViewEnum ePadPanelViewEnum = default;
					int num4 = default;
					while (true)
					{
						int num3;
						switch (num2)
						{
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							num2 = ((args.View != 0) ? 5 : 1);
							continue;
						case 10:
							((ETTask)(eTTask)).GetResult();
							goto IL_0115;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_007b;
						case 5:
							num3 = args.View;
							goto IL_02b7;
						default:
							num2 = ((num != (1)) ? 8 : 9);
							continue;
						case 2:
							ePadPanelViewEnum = (EPadPanelViewEnum)num4;
							num2 = (args.HasNewsGroup ? 4 : 3);
							continue;
						case 3:
							eTTask = ((ETTask)(((Pad_Mono)(pad_Mono)).OpenViewAsync((EPadPanelViewEnum)((int)ePadPanelViewEnum), (null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_007b;
						case 13:
							((ETTask)(eTTask)).GetResult();
							goto IL_0115;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_029f;
						case 4:
							eTTask = ((ETTask)(((Pad_Mono)(pad_Mono)).OpenViewAsync((EPadPanelViewEnum)((int)ePadPanelViewEnum), (args.NewsGroup)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_029f;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							num3 = ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_02b7;
						case 6:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_029f:
							num2 = 13;
							continue;
							IL_007b:
							num2 = 10;
							continue;
							IL_0115:
							num2 = 6;
							continue;
							IL_02b7:
							num4 = num3;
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
		private struct <OnOpenTween>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pad_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 5 : 6);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							((ETTask)(eTTask)).GetResult();
							goto IL_0082;
						case 4:
							eTTask = ((ETTask)(((Animator)(pad_Mono.u_ComPad_1023Animator)).PlayAndWaitAnimation((((YIUI_PadComponent)(pad_Mono.padComponent)).startHash), (1913848805), (1908845755), (0), (ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_013e;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_013e;
						case 2:
							if ((UnityEngine.Object)(pad_Mono.u_ComPad_1023Animator))
							{
								num2 = 4;
								continue;
							}
							goto IL_0082;
						case 3:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((Pad_Mono)(pad_Mono)).ChangeCamera();
							((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((30233), (HashSet<ulong>)(null), ((ulong)(0)), (((byte)(0))) != 0, (GameObject)(null), (-1));
							if (!((Pad_Mono)(pad_Mono)).PlayCameraAnim((string)(pad_Mono.padComponent.cameraStartAnim)))
							{
								num2 = 1;
								continue;
							}
							goto IL_0110;
						case 1:
							((Pad_Mono)(pad_Mono)).ReturnCamera();
							goto IL_0110;
						case 7:
							{
								pad_Mono._canClickClose = (byte)(1) != 0;
								break;
							}
							IL_013e:
							num2 = 0;
							continue;
							IL_0110:
							num2 = 2;
							continue;
							IL_0082:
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
		private struct <OpenAsync>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<Pad_Mono> <>t__builder;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono;
				try
				{
					int num2 = ((num == 0) ? 19 : 20);
					GameObject gameObject = default;
					ETTask<GameObject> eTTask = default;
					GameObject gameObject2 = default;
					Pad_Mono pad_Mono2 = default;
					ETTask eTTask2 = default;
					Camera camera = default;
					while (true)
					{
						switch (num2)
						{
						case 21:
							num2 = (AssetScopeBinder.Bind((UnityEngine.Component)(((GameObject)(gameObject)).transform), (s_lease)) ? 0 : 18);
							continue;
						case 1:
							eTTask = ((ETTask<GameObject>)(ResManager.InstantiatePrefabAsync((GameObject)(gameObject2), (Transform)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_02da;
						case 17:
							UnityEngine.Debug.LogError(("[Pad_Mono] 预制体上没有 Pad_Mono 组件 path=VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
							VGameMonoUIBase.DestroyUI((GameObject)(gameObject));
							Pad_Mono.ClearPreloadState();
							pad_Mono = null;
							break;
						default:
							num2 = ((num != (1)) ? 7 : 23);
							continue;
						case 5:
							((VGameMonoUIBase)(pad_Mono2)).SetActive((((byte)(1))) != 0);
							goto IL_02e6;
						case 2:
							gameObject2 = AssetCache.GetCachedAsset<GameObject>((string)("VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
							num2 = ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null) ? 10 : 1);
							continue;
						case 18:
							UnityEngine.Debug.LogError(("[Pad_Mono] 绑定资源作用域失败 path=VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
							Pad_Mono.ReleasePendingLease();
							UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
							pad_Mono = null;
							break;
						case 16:
							((VGameMonoUIBase)(Pad_Mono.Instance)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							pad_Mono = Pad_Mono.Instance;
							break;
						case 15:
							eTTask2 = ((ETTask)(Pad_Mono.PreloadAsync())).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 24;
								continue;
							}
							goto IL_025c;
						case 6:
							camera = Camera.main;
							if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
							{
								num2 = 12;
								continue;
							}
							goto IL_03a3;
						case 7:
							if ((UnityEngine.Object)(Pad_Mono.Instance) != (UnityEngine.Object)(null))
							{
								num2 = 16;
								continue;
							}
							if (!s_Preloaded)
							{
								num2 = 15;
								continue;
							}
							goto IL_0297;
						case 9:
							UnityEngine.Debug.LogError(("[Pad_Mono] 打开失败：预载未完成或已失败"));
							Pad_Mono.ReleasePendingLease();
							pad_Mono = null;
							break;
						case 22:
							gameObject = ((ETTask<GameObject>)(eTTask)).GetResult();
							num2 = ((UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null) ? 3 : 21);
							continue;
						case 19:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_025c;
						case 4:
							if (!pad_Mono2._openRequested)
							{
								num2 = 5;
								continue;
							}
							goto IL_02e6;
						case 10:
							UnityEngine.Debug.LogError(("[Pad_Mono] 打开失败，缓存中找不到资源 path=VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
							Pad_Mono.ReleasePendingLease();
							pad_Mono = null;
							break;
						case 13:
							((ETTask)(eTTask2)).GetResult();
							goto IL_0297;
						case 3:
							UnityEngine.Debug.LogError(("[Pad_Mono] 实例化失败 path=VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
							Pad_Mono.ReleasePendingLease();
							pad_Mono = null;
							break;
						case 0:
							pad_Mono2 = ((GameObject)(gameObject)).GetComponent<Pad_Mono>();
							num2 = (((object)pad_Mono2 != null) ? 6 : 17);
							continue;
						case 12:
							pad_Mono2._fovCompensation = CameraFovCompensation.Attach((Camera)(camera), (Transform)(((UnityEngine.Component)(pad_Mono2)).transform), (pad_Mono2.referenceFov));
							goto IL_03a3;
						case 11:
							num2 = ((!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_lease)))->IsValid) ? 9 : 2);
							continue;
						case 8:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<Pad_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 24:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<Pad_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 23:
							eTTask = (ETTask<GameObject>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02da;
						case 14:
							{
								pad_Mono = pad_Mono2;
								break;
							}
							IL_02da:
							num2 = 22;
							continue;
							IL_025c:
							num2 = 13;
							continue;
							IL_02e6:
							num2 = 14;
							continue;
							IL_0297:
							num2 = 11;
							continue;
							IL_03a3:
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
					((ETAsyncTaskMethodBuilder<Pad_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder<Pad_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult((Pad_Mono)(pad_Mono));
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<Pad_Mono>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <OpenOnEnableAsync>d__40 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Pad_Mono <>4__this;

			private ETTask <tweenTask>5__2;

			private bool <success>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 0 : 9);
					ETTask<bool> eTTask = default;
					ETTask eTTask2 = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01c5;
						default:
							num2 = ((num != (1)) ? 8 : 2);
							continue;
						case 2:
							eTTask2 = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ab;
						case 6:
							((ETTask)(eTTask2)).GetResult();
							num2 = (<success>5__3 ? 7 : 4);
							continue;
						case 8:
							pad_Mono._openRequested = (byte)(1) != 0;
							<tweenTask>5__2 = ((VGameMonoUIBase)(pad_Mono)).InternalOpenTween((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask<bool>)(((VGameMonoUIBase)(pad_Mono)).OnOpen())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_01c5;
						case 5:
						{
							bool flag = ((ETTask<bool>)(eTTask)).GetResult();
							<success>5__3 = flag;
							eTTask2 = ((ETTask)(<tweenTask>5__2)).GetAwaiter();
							if (!((ETTask)(eTTask2)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00ab;
						}
						case 1:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							((Pad_Mono)(pad_Mono)).Close((((byte)(0))) != 0);
							break;
						case 7:
							{
								((VGameMonoUIBase)(pad_Mono)).Opened = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
								break;
							}
							IL_00ab:
							num2 = 6;
							continue;
							IL_01c5:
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
					<>1__state = -2;
					<tweenTask>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<tweenTask>5__2 = null;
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
		private struct <OpenViewAsync>d__46 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public EPadPanelViewEnum viewEnum;

			public Pad_Mono <>4__this;

			public Evt_ShowNewsGroup? newsGroup;

			private VGameMonoUIBase <view>5__2;

			private ETTask <tweenTask>5__3;

			private bool <success>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				Pad_Mono pad_Mono = <>4__this;
				try
				{
					int num2 = num switch
					{
						1 => 16, 
						2 => 3, 
						3 => 9, 
						0 => 1, 
						_ => 10, 
					};
					ETTask<bool> eTTask2 = default;
					ETTask eTTask = default;
					PadNewsView_Mono padNewsView_Mono = default;
					PadNewsView_Mono padNewsView_Mono2 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
						{
							bool flag = ((ETTask<bool>)(eTTask2)).GetResult();
							<success>5__4 = flag;
							goto IL_017d;
						}
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_049c;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_04a8;
						case 3:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0195;
						case 19:
							((ETTask)(eTTask)).GetResult();
							if (<success>5__4)
							{
								num2 = 8;
								break;
							}
							goto end_IL_0037;
						case 15:
							padNewsView_Mono = <view>5__2 as PadNewsView_Mono;
							if ((object)padNewsView_Mono != null)
							{
								num2 = 23;
								break;
							}
							goto IL_03e0;
						case 21:
							eTTask2 = ((ETTask<bool>)(((VGameMonoUIBase)(<view>5__2)).OnOpen())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 14;
								break;
							}
							goto IL_0195;
						case 4:
							if ((object)pad_Mono._currentView != <view>5__2)
							{
								num2 = 17;
								break;
							}
							goto IL_0283;
						case 20:
							eTTask = ((ETTask)(<tweenTask>5__3)).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 11;
								break;
							}
							goto IL_049c;
						case 12:
							UnityEngine.Debug.LogError(($"[Pad_Mono] 未配置的子界面 {viewEnum}"));
							goto end_IL_0037;
						case 14:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 13:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 23:
							eTTask2 = ((ETTask<bool>)(((PadNewsView_Mono)(padNewsView_Mono)).OnOpen((newsGroup.Value)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask2)).IsCompleted)
							{
								num2 = 18;
								break;
							}
							goto IL_03ec;
						case 8:
							((VGameMonoUIBase)(<view>5__2)).Opened = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
							goto end_IL_0037;
						case 6:
							pad_Mono._curView = viewEnum;
							pad_Mono._currentView = <view>5__2;
							((VGameMonoUIBase)(<view>5__2)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							<tweenTask>5__3 = ((VGameMonoUIBase)(<view>5__2)).InternalOpenTween((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							if (newsGroup.HasValue)
							{
								num2 = 15;
								break;
							}
							goto IL_03e0;
						case 5:
							padNewsView_Mono2 = pad_Mono.u_UIPadNewsView;
							goto IL_01bd;
						case 16:
							eTTask2 = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_03ec;
						case 11:
							num = (<>1__state = 3);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if (viewEnum != (EPadPanelViewEnum)(1))
							{
								padNewsView_Mono2 = null;
								goto IL_01bd;
							}
							num2 = 5;
							break;
						case 2:
							<view>5__2 = padNewsView_Mono2;
							num2 = ((UnityEngine.Object)(<view>5__2) == (UnityEngine.Object)(null) ? 12 : 4);
							break;
						case 7:
							((ETTask)(eTTask)).GetResult();
							((VGameMonoUIBase)(pad_Mono._currentView)).OnClose();
							goto IL_0283;
						case 18:
							num = (<>1__state = 1);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 24:
						{
							bool flag = ((ETTask<bool>)(eTTask2)).GetResult();
							<success>5__4 = flag;
							goto IL_017d;
						}
						case 22:
							((VGameMonoUIBase)(pad_Mono._currentView)).Opened = (((byte)(0))) != 0;
							eTTask = ((ETTask)(((VGameMonoUIBase)(pad_Mono._currentView)).InternalCloseTween((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 13;
								break;
							}
							goto IL_04a8;
						case 17:
							{
								if ((UnityEngine.Object)(pad_Mono._currentView) != (UnityEngine.Object)(null))
								{
									num2 = 22;
									break;
								}
								goto IL_0283;
							}
							IL_03e0:
							num2 = 21;
							break;
							IL_017d:
							num2 = 20;
							break;
							IL_01bd:
							num2 = 2;
							break;
							IL_0195:
							num2 = 24;
							break;
							IL_03ec:
							num2 = 0;
							break;
							IL_04a8:
							num2 = 7;
							break;
							IL_0283:
							num2 = 6;
							break;
							IL_049c:
							num2 = 19;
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
					<view>5__2 = null;
					<tweenTask>5__3 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<view>5__2 = null;
				<tweenTask>5__3 = null;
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
		private struct <PreloadAsync>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			private AssetScopeBinder.LoaderLease <lease>5__2;

			private ALoader <loader>5__3;

			private VGame.Core.Pool.PooledObject<List<string>> <__deps>5__4;

			private VGame.Core.Pool.PooledObject<HashSet<string>> <__paths>5__5;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 8 : 1);
					ETTask eTTask = default;
					GameObject gameObject = default;
					List<string> list = default;
					HashSet<string> hashSet = default;
					int num3 = default;
					bool flag = default;
					VGameMonoUIBase vGameMonoUIBase = default;
					string text = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							<loader>5__3 = <lease>5__2.Loader;
							((ALoader)(<loader>5__3)).AddLoadTask<GameObject>((string)("VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
							eTTask = ((ETTask)(((ALoader)(<loader>5__3)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_012b;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_012b;
						case 4:
							<lease>5__2 = AssetScopeBinder.AcquireLoader((string)("MonoUI.Pad"));
							num2 = ((!((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <lease>5__2)))->IsValid) ? 5 : 2);
							continue;
						case 3:
							((ETTask)(eTTask)).GetResult();
							gameObject = AssetCache.GetCachedAsset<GameObject>((string)("VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
							num2 = ((!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null)) ? 7 : 9);
							continue;
						case 9:
							UnityEngine.Debug.LogError(("[Pad_Mono] Pad 预制体加载失败 path=VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
							AssetScopeBinder.Release((<lease>5__2));
							goto end_IL_002d;
						case 5:
							UnityEngine.Debug.LogError(("[Pad_Mono] 预载失败，loader 不可用"));
							goto end_IL_002d;
						case 7:
							<__deps>5__4 = VGame.Core.Pool.ListPool<string>.Get(out list);
							break;
						default:
							if (num == (1))
							{
								break;
							}
							if (s_Preloaded)
							{
								goto end_IL_002d;
							}
							num2 = 0;
							continue;
						case 0:
							{
								if (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_lease)))->IsValid)
								{
									Pad_Mono.ReleasePendingLease();
								}
								num2 = 4;
								continue;
							}
							IL_012b:
							num2 = 3;
							continue;
						}
						try
						{
							num2 = 0;
							while (true)
							{
								switch (num2)
								{
								default:
									if (num != ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										goto IL_02c0;
									}
									break;
								case 1:
									<__paths>5__5 = VGame.Core.Pool.HashSetPool<string>.Get(out hashSet);
									break;
								}
								break;
								IL_02c0:
								num2 = 1;
							}
							try
							{
								num2 = 7;
								while (true)
								{
									switch (num2)
									{
									case 3:
										((ETTask)(eTTask)).GetResult();
										goto IL_04a9;
									case 2:
										eTTask = (ETTask)<>u__1;
										<>u__1 = null;
										num = (<>1__state = -1);
										goto IL_046c;
									case 10:
										num3 += 1;
										goto IL_054e;
									case 1:
										num = (<>1__state = 1);
										<>u__1 = eTTask;
										((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
										return;
									case 8:
										if (num3 < list.Count)
										{
											num2 = 12;
											continue;
										}
										if (flag)
										{
											num2 = 6;
											continue;
										}
										goto IL_04a9;
									case 6:
										eTTask = ((ETTask)(((ALoader)(<loader>5__3)).StartLoadTaskAsync((Action<float>)(null)))).GetAwaiter();
										if (!((ETTask)(eTTask)).IsCompleted)
										{
											num2 = 1;
											continue;
										}
										goto IL_046c;
									case 0:
										((HashSet<string>)(hashSet)).Add((string)("VGameUI/Pad_New/Prefabs/PadRoot.prefab"));
										flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
										num3 = 0;
										goto IL_054e;
									default:
										num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 13 : 2);
										continue;
									case 11:
										((VGameMonoUIBase)(vGameMonoUIBase)).GetDependentRes((List<string>)(list));
										goto IL_0327;
									case 13:
										vGameMonoUIBase = ((GameObject)(gameObject)).GetComponent<VGameMonoUIBase>();
										if ((object)vGameMonoUIBase != null)
										{
											num2 = 11;
											continue;
										}
										goto IL_0327;
									case 12:
										text = list[num3];
										if (!string.IsNullOrEmpty(text))
										{
											num2 = 9;
											continue;
										}
										goto IL_0542;
									case 9:
										if (((HashSet<string>)(hashSet)).Add((string)(text)))
										{
											num2 = 5;
											continue;
										}
										goto IL_0542;
									case 5:
										((ALoader)(<loader>5__3)).AddLoadTask((string)(text));
										flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
										goto IL_0542;
									case 4:
										{
											s_lease = <lease>5__2;
											s_Preloaded = (byte)(1) != 0;
											break;
										}
										IL_04a9:
										num2 = 4;
										continue;
										IL_0542:
										num2 = 10;
										continue;
										IL_0327:
										num2 = 0;
										continue;
										IL_054e:
										num2 = 8;
										continue;
										IL_046c:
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
									case 0:
										((IDisposable)<__paths>5__5/*cast due to constrained. prefix*/).Dispose();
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
						finally
						{
							num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									((IDisposable)<__deps>5__4/*cast due to constrained. prefix*/).Dispose();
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
						break;
						continue;
						end_IL_002d:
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
					<lease>5__2 = default;
					<loader>5__3 = null;
					<__deps>5__4 = default;
					<__paths>5__5 = default;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<lease>5__2 = default;
				<loader>5__3 = null;
				<__deps>5__4 = default;
				<__paths>5__5 = default;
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

		public const string ResPath = "VGameUI/Pad_New/Prefabs/PadRoot.prefab";

		public const string PkgName = "Pad";

		public const string ResName = "Pad";

		public static string AdPictureItem = "VGameUI/Pad_New/Prefabs/DependentRes/AdPictureItem_Mono.prefab";

		public static string PictureItem = "VGameUI/Pad_New/Prefabs/DependentRes/PictureItem_Mono.prefab";

		public PadNewsView_Mono u_UIPadNewsView;

		public Animator u_ComPad_1023Animator;

		public BoxCollider padCollider;

		public float referenceFov = -954085569;

		private CameraFovCompensation _fovCompensation;

		private const string LoaderName = "MonoUI.Pad";

		private static bool s_Preloaded;

		private static AssetScopeBinder.LoaderLease s_lease;

		private YIUI_PadComponent padComponent;

		private VGameMonoUIBase _currentView;

		private EPadPanelViewEnum _curView = (EPadPanelViewEnum)(1);

		private bool _openRequested;

		private const long DisableAutoDestroyDelayMs = 10000L;

		private int _disableAutoDestroyVersion;

		private bool _isDestroying;

		private bool _canClickClose;

		private CinemachineVirtualCamera vCamera;

		private GameObject cameraRoot;

		private ALoader _cameraAnimLoader;

		private long _cameraAnimLoaderLeaseId;

		public static Pad_Mono Instance { get; private set; }

		private ALoader CameraAnimLoader
		{
			get
			{
				int num = 4;
				Pad_Mono pad_Mono2 = default;
				long cameraAnimLoaderLeaseId = default;
				Pad_Mono pad_Mono = default;
				ALoader aLoader = default;
				LoaderComponent loaderComponent = default;
				while (true)
				{
					Pad_Mono pad_Mono3;
					long num2;
					switch (num)
					{
					case 0:
						pad_Mono2._cameraAnimLoaderLeaseId = cameraAnimLoaderLeaseId;
						goto IL_004d;
					case 2:
						pad_Mono3 = pad_Mono;
						num2 = aLoader.LeaseId;
						goto IL_00e7;
					default:
						loaderComponent = ET.Singleton<LoaderComponent>.Instance;
						if (!((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(_cameraAnimLoader), (_cameraAnimLoaderLeaseId)))
						{
							num = 1;
							break;
						}
						goto IL_004d;
					case 5:
						pad_Mono3 = pad_Mono;
						num2 = 0;
						goto IL_00e7;
					case 1:
					{
						_cameraAnimLoader = ((LoaderComponent)(loaderComponent)).Get((string)("Pad"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
						ALoader cameraAnimLoader = _cameraAnimLoader;
						if (cameraAnimLoader == null)
						{
							aLoader = cameraAnimLoader;
							pad_Mono = this;
							num = 5;
						}
						else
						{
							aLoader = cameraAnimLoader;
							pad_Mono = this;
							num = 2;
						}
						break;
					}
					case 3:
						{
							return _cameraAnimLoader;
						}
						IL_00e7:
						cameraAnimLoaderLeaseId = num2;
						pad_Mono2 = pad_Mono3;
						num = 0;
						break;
						IL_004d:
						num = 3;
						break;
					}
				}
			}
		}

		public override void GetDependentRes(List<string> lstRes)
		{
			((VGameMonoUIBase)(this)).GetDependentRes((List<string>)(lstRes));
			Pad_Mono.StaticGetDependentRes((List<string>)(lstRes));
		}

		public static void StaticGetDependentRes(List<string> lstRes)
		{
			lstRes.Add(AdPictureItem);
			lstRes.Add(PictureItem);
		}

		private static void ClearPreloadState()
		{
			s_lease = default;
			s_Preloaded = (byte)(0) != 0;
		}

		private unsafe static void ReleasePendingLease()
		{
						goto __obf_state_1145_default;
			__obf_state_1145_0:
				AssetScopeBinder.Release((s_lease));
				goto IL_0022;
			__obf_state_1145_default:
				if (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_lease)))->IsValid)
				{
					goto __obf_state_1145_0;
				}
				goto IL_0022;
			__obf_state_1145_2:
				{
					Pad_Mono.ClearPreloadState();
					return;
				}
			IL_0022:
				goto __obf_state_1145_2;


		}

		[AsyncStateMachine(typeof(<PreloadAsync>d__21))]
		public unsafe static ETTask PreloadAsync()
		{
			<PreloadAsync>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenAsync>d__22))]
		public unsafe static ETTask<Pad_Mono> OpenAsync()
		{
			<OpenAsync>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<Pad_Mono>.Create();
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<Pad_Mono>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<Pad_Mono>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public unsafe static void DestroyPad()
		{
			LoaderComponent loaderComponent = default;
						goto __obf_state_1146_default;
			__obf_state_1146_4:
				Pad_Mono.Instance._isDestroying = (byte)(1) != 0;
				((Pad_Mono)(Pad_Mono.Instance)).CancelDisableAutoDestroy();
				VGameMonoUIBase.DestroyUI((VGameMonoUIBase)(Pad_Mono.Instance));
				loaderComponent = ET.Singleton<LoaderComponent>.Instance;
				if (((AssetScopeBinder.LoaderLease*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s_lease)))->IsValid && loaderComponent != null)
				{
					goto __obf_state_1146_2;
				}
				goto IL_00f3;
			__obf_state_1146_2:
				if (((LoaderComponent)(loaderComponent)).IsLeaseActive((ALoader)(s_lease.Loader), (s_lease.LeaseId)))
				{
					goto __obf_state_1146_1;
				}
				goto IL_00f3;
			__obf_state_1146_default:
				if ((UnityEngine.Object)(Pad_Mono.Instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1146_4;
				}
				Pad_Mono.ReleasePendingLease();
				goto IL_0127;
			__obf_state_1146_1:
				AssetScopeBinder.Release((s_lease));
				goto IL_00f3;
			__obf_state_1146_3:
				Pad_Mono.ClearPreloadState();
				goto IL_0127;
			__obf_state_1146_5:
				{
					Pad_Mono.Instance = (Pad_Mono)(null);
					return;
				}
			IL_00f3:
				goto __obf_state_1146_3;
			IL_0127:
				goto __obf_state_1146_5;


		}

		protected override void UIBind()
		{
		}

		protected override void Initialize()
		{
			Pad_Mono.Instance = (Pad_Mono)(this);
			_canClickClose = (byte)(0) != 0;
			padComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_PadComponent>();
		}

		private void Update()
		{
			Vector2 vector = default;
						goto __obf_state_1147_default;
			__obf_state_1147_2:
				vector = (Vector2)(Input.mousePosition);
				if (Pad_Mono.IsPointerOverUI((vector)))
				{
					return;
				}
				goto __obf_state_1147_3;
			__obf_state_1147_1:
				if (Input.GetMouseButtonDown((ExprUtility.Multiply((-1691519837), (0)))))
				{
					goto __obf_state_1147_2;
				}
				return;
			__obf_state_1147_default:
				if (!_canClickClose)
				{
					return;
				}
				goto __obf_state_1147_1;
			__obf_state_1147_3:
				if (!((Pad_Mono)(this)).IsPointerOnPad((vector)))
				{
					goto __obf_state_1147_4;
				}
				return;
			__obf_state_1147_4:
				((Pad_Mono)(this)).OnEventClickCloseAction();
				return;


		}

		private unsafe static bool IsPointerOverUI(Vector2 screenPosition)
		{
			int num = 1;
			UnityEngine.EventSystems.EventSystem eventSystem = default;
			List<RaycastResult> list = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventSystem = UnityEngine.EventSystems.EventSystem.current;
					num = ((UnityEngine.Object)(eventSystem) == (UnityEngine.Object)(null) ? 0 : 2);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
				{
					VGame.Core.Pool.PooledObject<List<RaycastResult>> pooledObject = VGame.Core.Pool.ListPool<RaycastResult>.Get(out list);
					try
					{
						num = 5;
						while (true)
						{
							switch (num)
							{
							case 1:
								num = ((num2 < list.Count) ? 0 : 4);
								break;
							case 2:
								return (byte)(1) != 0;
							case 0:
								num = ((list[num2].module is GraphicRaycaster) ? 2 : 3);
								break;
							case 3:
								num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
								goto IL_0127;
							default:
							{
								PointerEventData pointerEventData = new PointerEventData(eventSystem);
								((PointerEventData)(pointerEventData)).position = (screenPosition);
								PointerEventData pointerEventData2 = pointerEventData;
								((UnityEngine.EventSystems.EventSystem)(eventSystem)).RaycastAll((PointerEventData)(pointerEventData2), (List<RaycastResult>)(list));
								num2 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0127;
							}
							case 4:
								{
									return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								}
								IL_0127:
								num = 1;
								break;
							}
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		private unsafe bool IsPointerOnPad(Vector2 screenPosition)
		{
			int num = 5;
			UICameraMgr uICameraMgr = default;
			Camera camera = default;
			object obj2 = default;
			RaycastHit raycastHit = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 7:
					UnityEngine.Debug.LogError(("[Pad_Mono] 未配置 padCollider，无法判定 Pad 内/外点击"));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 3:
				{
					UICameraMgr uICameraMgr2 = UICameraMgr.Instance;
					if (uICameraMgr2 == null)
					{
						uICameraMgr = uICameraMgr2;
						num = 6;
					}
					else
					{
						uICameraMgr = uICameraMgr2;
						num = 1;
					}
					break;
				}
				case 2:
					return (byte)(1) != 0;
				case 6:
					obj = null;
					goto IL_00f7;
				default:
					num = ((!(UnityEngine.Object)(padCollider) == (UnityEngine.Object)(null)) ? 3 : 7);
					break;
				case 0:
					camera = (Camera)obj2;
					num = ((!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null)) ? 4 : 2);
					break;
				case 1:
					obj = ((UICameraMgr)(uICameraMgr)).GetMainCamera();
					goto IL_00f7;
				case 4:
					{
						Ray ray = ((Camera)(camera)).ScreenPointToRay(((Vector3)(screenPosition)));
						return ((Collider)(padCollider)).Raycast((ray), out raycastHit, (((Camera)(camera)).farClipPlane));
					}
					IL_00f7:
					obj2 = obj;
					num = 0;
					break;
				}
			}
		}

		protected override void OnEnable()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_isDestroying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((Pad_Mono)(this)).CancelDisableAutoDestroy();
					if (!_openRequested)
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((Pad_Mono)(this)).OpenOnEnableAsync())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		protected override void OnDisable()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_openRequested = (byte)(0) != 0;
					if (!_isDestroying)
					{
						break;
					}
					return;
				case 0:
					((Pad_Mono)(this)).ScheduleDisableAutoDestroy();
					return;
				}
				num = 0;
			}
		}

		protected override void OnDestroy()
		{
						goto __obf_state_1148_default;
			__obf_state_1148_0:
				vCamera = null;
				if ((UnityEngine.Object)(_fovCompensation))
				{
					goto __obf_state_1148_2;
				}
				goto IL_0050;
			__obf_state_1148_default:
				_isDestroying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				((Pad_Mono)(this)).CancelDisableAutoDestroy();
				if ((UnityEngine.Object)(cameraRoot))
				{
					goto __obf_state_1148_5;
				}
				goto IL_00d6;
			__obf_state_1148_6:
				_fovCompensation = null;
				if ((object)Pad_Mono.Instance == this)
				{
					goto __obf_state_1148_4;
				}
				goto IL_00a7;
			__obf_state_1148_5:
				UnityEngine.Object.Destroy((UnityEngine.Object)(cameraRoot));
				cameraRoot = null;
				goto IL_00d6;
			__obf_state_1148_4:
				Pad_Mono.Instance = (Pad_Mono)(null);
				goto IL_00a7;
			__obf_state_1148_2:
				UnityEngine.Object.Destroy((UnityEngine.Object)(((UnityEngine.Component)(_fovCompensation)).gameObject));
				goto IL_0050;
			__obf_state_1148_3:
				{
					((VGameMonoUIBase)(this)).OnDestroy();
					return;
				}
			IL_00a7:
				goto __obf_state_1148_3;
			IL_0050:
				goto __obf_state_1148_6;
			IL_00d6:
				goto __obf_state_1148_0;


		}

		[AsyncStateMachine(typeof(<OpenOnEnableAsync>d__40))]
		private unsafe ETTask OpenOnEnableAsync()
		{
			<OpenOnEnableAsync>d__40 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void CancelDisableAutoDestroy()
		{
			_disableAutoDestroyVersion += 1;
		}

		private void ScheduleDisableAutoDestroy()
		{
						goto __obf_state_1149_default;
			__obf_state_1149_default:
				if (!_isDestroying)
				{
					goto __obf_state_1149_0;
				}
				return;
			__obf_state_1149_0:
				if (ET.Singleton<TimerComponent>.Instance != null)
				{
					goto __obf_state_1149_2;
				}
				return;
			__obf_state_1149_2:
				((ETTask)(((Pad_Mono)(this)).AutoDestroyAfterDisableAsync((_disableAutoDestroyVersion += ExprUtility.Xor((-2097817526), (-2097817525)))))).Coroutine();
				return;


		}

		[AsyncStateMachine(typeof(<AutoDestroyAfterDisableAsync>d__43))]
		private unsafe ETTask AutoDestroyAfterDisableAsync(int version)
		{
			<AutoDestroyAfterDisableAsync>d__43 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.version = version;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__44))]
		public unsafe override ETTask<bool> OnOpen()
		{
			<OnOpen>d__44 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpen>d__45))]
		public unsafe ETTask<bool> OnOpen(Evt_OpenPadNew args)
		{
			<OnOpen>d__45 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OpenViewAsync>d__46))]
		public unsafe ETTask OpenViewAsync(EPadPanelViewEnum viewEnum, Evt_ShowNewsGroup? newsGroup = null)
		{
			<OpenViewAsync>d__46 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.viewEnum = viewEnum;
			obj.newsGroup = newsGroup;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<CloseCurrentViewAsync>d__47))]
		private unsafe ETTask CloseCurrentViewAsync()
		{
			<CloseCurrentViewAsync>d__47 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnOpenTween>d__48))]
		public unsafe override ETTask OnOpenTween()
		{
			<OnOpenTween>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnCloseTween>d__49))]
		public unsafe override ETTask OnCloseTween()
		{
			<OnCloseTween>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Close(bool tween = true)
		{
			((ETTask)(((Pad_Mono)(this)).CloseAsync(((tween ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
		}

		[AsyncStateMachine(typeof(<CloseAsync>d__51))]
		public unsafe ETTask CloseAsync(bool tween = true)
		{
			<CloseAsync>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.tween = tween;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private bool PlayCameraAnim(string animName)
		{
			int num = 5;
			ALoader aLoader = default;
			Transform transform = default;
			AnimancerComponent animancerComponent = default;
			AnimationClip animationClip = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					if (!(UnityEngine.Object)(cameraRoot) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0072;
				default:
					aLoader = ((Pad_Mono)(this)).CameraAnimLoader;
					if (aLoader != null)
					{
						num = 0;
						break;
					}
					goto IL_0072;
				case 1:
					((UnityEngine.Component)(transform)).GetOrAddComponent<Animator>();
					animancerComponent = ((UnityEngine.Component)(transform)).GetOrAddComponent<AnimancerComponent>();
					animationClip = ((ALoader)(aLoader)).Load<AnimationClip>((string)(animName));
					num = ((UnityEngine.Object)(animationClip) == (UnityEngine.Object)(null) ? 6 : 2);
					break;
				case 3:
					transform = ((Transform)(((GameObject)(cameraRoot)).transform)).Find((string)("PadCameraAnim"));
					num = ((UnityEngine.Object)(transform) == (UnityEngine.Object)(null) ? 4 : 1);
					break;
				case 2:
					{
						((AnimancerComponent)(animancerComponent)).Play((AnimationClip)(animationClip));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0072:
					num = 7;
					break;
				}
			}
		}

		private void ChangeCamera()
		{
			int num = 1;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				default:
					camera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
					if ((UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
				{
					cameraRoot = new GameObject();
					GameObject gameObject = new GameObject("PadCameraAnim");
					((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GameObject)(cameraRoot)).transform), (((byte)(0))) != 0);
					((Transform)(((GameObject)(cameraRoot)).transform)).SetParent((Transform)(((Transform)(((UnityEngine.Component)(camera)).transform)).parent), (((byte)(0))) != 0);
					((Transform)(((GameObject)(cameraRoot)).transform)).position = (((Transform)(((UnityEngine.Component)(camera)).transform)).position);
					((Transform)(((GameObject)(cameraRoot)).transform)).rotation = (((Transform)(((UnityEngine.Component)(camera)).transform)).rotation);
					vCamera = ((GameObject)(new GameObject())).AddComponent<CinemachineVirtualCamera>();
					((Transform)(((UnityEngine.Component)(vCamera)).transform)).SetParent((Transform)(((GameObject)(gameObject)).transform), (((byte)(0))) != 0);
					vCamera.m_Lens.FieldOfView = ((Camera)(camera)).fieldOfView;
					vCamera.m_Lens.NearClipPlane = ((Camera)(camera)).nearClipPlane;
					vCamera.m_Lens.FarClipPlane = ((Camera)(camera)).farClipPlane;
					((Transform)(((UnityEngine.Component)(vCamera)).transform)).localPosition = (Vector3.zero);
					((Transform)(((UnityEngine.Component)(vCamera)).transform)).localRotation = (Quaternion.identity);
					((CinemachineVirtualCameraBase)(vCamera)).Priority = (101);
					return;
				}
				}
				num = 0;
			}
		}

		private void ReturnCamera()
		{
						goto __obf_state_1150_default;
			__obf_state_1150_default:
				if ((UnityEngine.Object)(cameraRoot))
				{
					goto __obf_state_1150_1;
				}
				goto IL_004f;
			__obf_state_1150_1:
				UnityEngine.Object.Destroy((UnityEngine.Object)(cameraRoot));
				cameraRoot = null;
				goto IL_004f;
			__obf_state_1150_0:
				{
					vCamera = null;
					return;
				}
			IL_004f:
				goto __obf_state_1150_0;


		}

		public void OnEventClickCloseAction()
		{
			((Pad_Mono)(this)).Close((((byte)(1))) != 0);
		}
	}
}
