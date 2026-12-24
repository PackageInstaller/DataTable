namespace VGame.YIUI.Phone
{
	public sealed class ScanView : ScanViewBase, IYIUIUpdate
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoScanRecognizeAsync>d__48 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView <>4__this;

			private SyncScanObjectInfo <matched>5__2;

			private bool <photoFlow>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView scanView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 10 : 6);
					ref <DoScanRecognizeAsync>d__48 reference = default;
					ref <DoScanRecognizeAsync>d__48 reference3 = default;
					int num4 = default;
					ETTask eTTask = default;
					while (true)
					{
						ref <DoScanRecognizeAsync>d__48 reference2;
						int num3;
						switch (num2)
						{
						case 3:
							reference2 = ref reference;
							num3 = 1;
							goto IL_0478;
						case 13:
							reference3.<photoFlow>5__3 = (byte)num4 != 0;
							if (<photoFlow>5__3)
							{
								num2 = 2;
								continue;
							}
							goto IL_00d8;
						case 19:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 15:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_RecognizeSuccess"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_00ad;
						case 14:
							scanView._photoTex = ((ScanView)(scanView)).CapturePhoto((string)(scanView._photoTag), ((scanView._photoMode ? ((byte)1) : ((byte)0))) != 0);
							goto IL_00d8;
						case 1:
							reference2 = ref reference;
							num3 = ((<matched>5__2.LongPressType == (1)) ? 1 : 0);
							goto IL_0478;
						case 4:
							((ScanView)(scanView)).ScanObject((<matched>5__2));
							break;
						case 0:
							((ScanView)(scanView)).ResetScanPress((((byte)(0))) != 0);
							break;
						case 9:
							scanView._photoOrientation = (EPhotoOrientation)<matched>5__2.PhotoOrientation;
							goto IL_0306;
						case 18:
							num2 = (<photoFlow>5__3 ? 16 : 4);
							continue;
						case 17:
							if ((UnityEngine.Object)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 15;
								continue;
							}
							goto IL_0281;
						default:
							num2 = ((num != (1)) ? 7 : 12);
							continue;
						case 7:
							num2 = ((!((ScanView)(scanView)).TryRecognizeScanObject(out <matched>5__2)) ? 0 : 20);
							continue;
						case 2:
							if (!scanView._photoMode)
							{
								num2 = 9;
								continue;
							}
							goto IL_0306;
						case 11:
							((ETTask)(eTTask)).GetResult();
							goto IL_0281;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00ad;
						case 8:
							if (((UIBase)(scanView)).ActiveSelf)
							{
								num2 = 18;
								continue;
							}
							break;
						case 20:
							scanView._holdAnimGen += 1;
							if (!scanView._photoMode)
							{
								reference = ref this;
								num2 = 1;
							}
							else
							{
								reference = ref this;
								num2 = 3;
							}
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0411;
						case 16:
							scanView._scanLocked = (byte)(1) != 0;
							eTTask = ((ETTask)(((ScanView)(scanView)).ShowPhotoAsync((<matched>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 19;
								continue;
							}
							goto IL_0411;
						case 21:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0306:
							num2 = 14;
							continue;
							IL_0411:
							num2 = 21;
							continue;
							IL_00ad:
							num2 = 11;
							continue;
							IL_0281:
							num2 = 8;
							continue;
							IL_0478:
							num4 = num3;
							reference3 = ref reference2;
							num2 = 13;
							continue;
							IL_00d8:
							num2 = 17;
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
		private struct <PhotoClickCloseAsync>d__50 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView scanView = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 7, 
						1 => 10, 
						2 => 2, 
						_ => 3, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_022c;
						case 4:
							((ETTask)(eTTask)).GetResult();
							goto IL_00b6;
						case 6:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_PhotoToAlbum"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 9;
								continue;
							}
							goto IL_00cf;
						case 13:
							if (((UIBase)(scanView)).ActiveSelf)
							{
								num2 = 14;
								continue;
							}
							break;
						case 11:
							eTTask = ((ETTask)(((ScanView)(scanView)).PlayCloseAndHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_022c;
						case 14:
							num2 = (scanView._photoMode ? 11 : 1);
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01ee;
						case 8:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ScanView)(scanView)).ScanObject((scanView._photoMatched));
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cf;
						case 9:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if ((UnityEngine.Object)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 6;
								continue;
							}
							goto IL_00b6;
						case 12:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((ScanView)(scanView)).RestoreScanAndBackToChat())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_01ee;
						case 5:
							{
								((ETTask)(eTTask)).GetResult();
								((ScanView)(scanView)).ScanObject((scanView._photoMatched));
								break;
							}
							IL_022c:
							num2 = 12;
							continue;
							IL_01ee:
							num2 = 5;
							continue;
							IL_00cf:
							num2 = 4;
							continue;
							IL_00b6:
							num2 = 13;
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
		private struct <PlayCloseAndHide>d__87 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView scanView = <>4__this;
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
							goto IL_00ae;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0093;
						case 3:
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_CameraHide"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ae;
						default:
							if ((UnityEngine.Object)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							goto IL_0093;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							{
								((UIBase)(scanView)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								break;
							}
							IL_00ae:
							num2 = 5;
							continue;
							IL_0093:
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
		private struct <PlayHoldStartChain>d__84 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView <>4__this;

			private int <gen>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView scanView = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							if (!scanView._isScanPressing)
							{
								break;
							}
							num2 = 1;
							continue;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							if (<gen>5__2 == scanView._holdAnimGen)
							{
								num2 = 6;
								continue;
							}
							break;
						case 0:
							((ETTask)(eTTask)).GetResult();
							if (!((UIBase)(scanView)).ActiveSelf)
							{
								break;
							}
							num2 = 2;
							continue;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a5;
						default:
							if ((UnityEngine.Object)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 5;
							continue;
						case 5:
							<gen>5__2 = (scanView._holdAnimGen = ExprUtility.Add((scanView._holdAnimGen), (1)));
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_HoldStart"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00a5;
						case 1:
							{
								((ETTask)(((UIAnimationAdapter)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_HoldLoop"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
								break;
							}
							IL_00a5:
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
		private struct <PlayScanShowAnimation>d__82 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView scanView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 9 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 4:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((ETTask)(eTTask)).GetResult();
							if (!((UIBase)(scanView)).ActiveSelf)
							{
								break;
							}
							goto IL_00b3;
						case 8:
							((ScanViewBase)(scanView)).ApplyStateProcess((ScanViewBase.EProcess)(1));
							scanView._guideArrowIdleTime = 1913848805;
							((ScanView)(scanView)).SetGuidanceNodeVisible((((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_CameraShow"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_00bf;
						case 3:
							((ScanViewBase)(scanView)).ApplyStateProcess((ScanViewBase.EProcess)(ExprUtility.Multiply((-1691519837), (0))));
							eTTask = ((ETTask)(((UIAnimationAdapter)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_AppShow"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_0299;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0299;
						case 2:
							if (!(UnityEngine.Object)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								num2 = 10;
								continue;
							}
							break;
						case 10:
							if (scanView._playOpenAnim)
							{
								num2 = 3;
								continue;
							}
							goto IL_00b3;
						default:
							num2 = ((num != (1)) ? 2 : 7);
							continue;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00bf;
						case 0:
							{
								((ETTask)(eTTask)).GetResult();
								((UIBase)(scanView)).ActiveSelf;
								break;
							}
							IL_00bf:
							num2 = 0;
							continue;
							IL_00b3:
							num2 = 8;
							continue;
							IL_0299:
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
		private struct <RestoreScanAndBackToChat>d__51 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView scanView = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 1);
					ETTask eTTask = default;
					object obj3 = default;
					object obj2 = default;
					while (true)
					{
						object obj4;
						switch (num2)
						{
						case 4:
							break;
						default:
							eTTask = ((ETTask)(((ScanView)(scanView)).RestoreScanMove())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_00df;
						case 3:
							obj4 = ((PanelMgr)(YIUIFramework.Singleton<PanelMgr>.Inst)).GetPanel<PhonePanel>();
							goto IL_0172;
						case 5:
							((ETTask)(eTTask)).GetResult();
							if (YIUIFramework.Singleton<PanelMgr>.Inst == null)
							{
								obj4 = null;
								goto IL_0172;
							}
							num2 = 3;
							continue;
						case 0:
							((PhonePanel)(obj3)).BackToChatFromScan();
							break;
						case 1:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00df;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 7:
							{
								object obj = obj2;
								if (obj == null)
								{
									obj3 = obj;
									num2 = 4;
								}
								else
								{
									obj3 = obj;
									num2 = 0;
								}
								continue;
							}
							IL_0172:
							obj2 = obj4;
							num2 = 7;
							continue;
							IL_00df:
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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <RestoreScanMove>d__69 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView <>4__this;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView CS$<>8__locals11 = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 4 : 1);
					TaskAwaiter taskAwaiter = default;
					Tweener tweener = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 6:
							num2 = 3;
							continue;
						default:
						{
							Tweener restoreScanMoveTweener = CS$<>8__locals11._restoreScanMoveTweener;
							if (restoreScanMoveTweener == null)
							{
								tweener = restoreScanMoveTweener;
								num2 = 6;
							}
							else
							{
								tweener = restoreScanMoveTweener;
								num2 = 7;
							}
							continue;
						}
						case 4:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_00ed;
						case 3:
							CS$<>8__locals11._restoreScanMoveTweener = null;
							if (!Mathf.Approximately((CS$<>8__locals11._scanMoveOffset), (1913848805)))
							{
								num2 = 5;
								continue;
							}
							break;
						case 7:
							((Tween)(tweener)).Kill((((byte)(0))) != 0);
							goto case 6;
						case 5:
							CS$<>8__locals11._restoreScanMoveTweener = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(DOTween.To((DOGetter<float>)((DOGetter<float>)(() => CS$<>8__locals11._scanMoveOffset)), (DOSetter<float>)((DOSetter<float>)((float v) =>
							{
								int num3 = 1;
								float num4 = default;
								while (true)
								{
									switch (num3)
									{
									default:
										num4 = ExprUtility.Subtract((v), (CS$<>8__locals11._scanMoveOffset));
										CS$<>8__locals11._scanMoveOffset = v;
										if (Mathf.Approximately((num4), (1913848805)))
										{
											return;
										}
										break;
									case 0:
										((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_ScanMove
										{
											Offset = num4
										}));
										((ScanView)(CS$<>8__locals11)).RefreshScanUVRect();
										return;
									}
									num3 = 0;
								}
							})), (1913848805), (1908845755)))).SetEase((Ease)(6)))).SetUpdate((((byte)(1))) != 0);
							taskAwaiter = ((Tween)(CS$<>8__locals11._restoreScanMoveTweener)).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00ed;
						case 2:
							{
								taskAwaiter.GetResult();
								CS$<>8__locals11._scanMoveOffset = 1913848805;
								CS$<>8__locals11._restoreScanMoveTweener = null;
								break;
							}
							IL_00ed:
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
		private struct <ShowPhotoAsync>d__49 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView <>4__this;

			public SyncScanObjectInfo matched;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView scanView = <>4__this;
				try
				{
					List<ETTask> list = default;
					int num2;
					if (num != 0)
					{
						num2 = 1;
						Image image = default;
						ScanView scanView2 = default;
						ScanView scanView4 = default;
						int num4 = default;
						bool flag = default;
						Image image2 = default;
						while (true)
						{
							ScanView scanView3;
							int num3;
							Image image3;
							switch (num2)
							{
							case 4:
								scanView._photoSprite = Sprite.Create((Texture2D)(scanView._photoTex), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(scanView._photoTex)).width, ((UnityEngine.Texture)(scanView._photoTex)).height)), (new Vector2(1671585825, 1671585825)));
								((Image)(image)).sprite = (Sprite)(scanView._photoSprite);
								goto IL_00eb;
							case 0:
								break;
							case 8:
								scanView3 = scanView2;
								num3 = ExprUtility.Multiply((-1691519837), (0));
								goto IL_0224;
							case 5:
								((ScanViewBase)(scanView4)).ApplyStatePictureType((ScanViewBase.EPictureType)(num4));
								((ScanViewBase)(scanView)).ApplyStateProcess((ScanViewBase.EProcess)(2));
								num2 = (flag ? 6 : 7);
								continue;
							case 3:
								if ((UnityEngine.Object)(scanView._photoTex) != (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								goto IL_00eb;
							case 9:
								scanView3 = scanView2;
								num3 = 1;
								goto IL_0224;
							case 7:
								image3 = ((ScanViewBase)(scanView)).u_ComVerticalPhotoImage;
								goto IL_0234;
							case 6:
								image3 = ((ScanViewBase)(scanView)).u_ComHorizontalPhotoImage;
								goto IL_0234;
							case 2:
								image = image2;
								if ((UnityEngine.Object)(image) != (UnityEngine.Object)(null))
								{
									num2 = 3;
									continue;
								}
								goto IL_00eb;
							default:
								{
									scanView._photoMatched = matched;
									flag = scanView._photoOrientation == (EPhotoOrientation)ExprUtility.Multiply((-1691519837), (0));
									if (!flag)
									{
										scanView2 = scanView;
										num2 = 9;
									}
									else
									{
										scanView2 = scanView;
										num2 = 8;
									}
									continue;
								}
								IL_00eb:
								num2 = 0;
								continue;
								IL_0234:
								image2 = image3;
								num2 = 2;
								continue;
								IL_0224:
								num4 = num3;
								scanView4 = scanView3;
								num2 = 5;
								continue;
							}
							break;
						}
						<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						num2 = ((num != 0) ? 0 : 2);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 4:
								list.Add(((UIAnimationAdapter)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_PhotoShow"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
								goto IL_0273;
							case 5:
								list.Add(((ScanView)(scanView)).RestoreScanMove());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_027c;
							default:
								if ((UnityEngine.Object)(((ScanViewBase)(scanView)).u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								goto IL_0273;
							case 1:
								num = (<>1__state = 0);
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 2:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_027c;
							case 3:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0273:
								num2 = 5;
								continue;
								IL_027c:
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
								if (num < 0)
								{
									goto IL_0415;
								}
								break;
							case 0:
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0415:
							num2 = 0;
						}
					}
					num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 0:
							scanView._photoShowing = (byte)(1) != 0;
							break;
						default:
							<__tasks>5__2 = default;
							if (((UIBase)(scanView)).ActiveSelf)
							{
								num2 = 0;
								continue;
							}
							break;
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

		private const string AnimAppShow = "ScanView_AppShow";

		private const string AnimCameraShow = "ScanView_CameraShow";

		private const string AnimHoldStart = "ScanView_HoldStart";

		private const string AnimHoldLoop = "ScanView_HoldLoop";

		private const string AnimHoldCancel = "ScanView_HoldCancel";

		private const string AnimRecognizeSuccess = "ScanView_RecognizeSuccess";

		private const string AnimCameraHide = "ScanView_CameraHide";

		private const string AnimTargetAcquire = "ScanView_TargetAcquire";

		private const string AnimTargetLost = "ScanView_TargetLost";

		private const string AnimPhotoShow = "ScanView_PhotoShow";

		private const string AnimPhotoToAlbum = "ScanView_PhotoToAlbum";

		private Camera _mainCamera;

		private Texture2D _scanTexture;

		private string _scanTextureName;

		private Vector3[] _worldCornersCache;

		private Rect _scanViewportRect = new Rect(1913848805, 1913848805, 1908845755, 1908845755);

		private readonly List<SyncScanObjectInfo> _scanObjectList = new List<SyncScanObjectInfo>();

		private int _moveLeftMax;

		private int _moveRightMax;

		private float _scanMoveOffset;

		private bool _scanLocked;

		private bool _photoMode;

		private string _photoTag;

		private EPhotoOrientation _photoOrientation;

		private Texture2D _photoTex;

		private Sprite _photoSprite;

		private bool _photoShowing;

		private SyncScanObjectInfo _photoMatched;

		private const float RestoreScanMoveDuration = 1f;

		private Tweener _restoreScanMoveTweener;

		private readonly Dictionary<int, List<ScanObjectId>> _sceneScanObjects = new Dictionary<int, List<ScanObjectId>>();

		[Tooltip("碰撞体每个轴向的等分段数，越大采样越精细")]
		private const int ScanSampleDivision = 3;

		private bool _isScanPressing;

		private bool _scanPressTriggered;

		private float _scanPressProgress;

		private const float ScanPressFallbackDurationSec = 0.5f;

		private bool _scanPressFallback;

		private static readonly Color ScanBtnHasTargetColor = Color.red;

		private Color _scanBtnDefaultColor;

		private bool _scanBtnDefaultColorInited;

		private bool _hasTargetInFrame;

		private bool _guidanceVisible;

		private float _guideArrowIdleTime = 943836882;

		private bool _playOpenAnim = (byte)(1) != 0;

		private int _holdAnimGen;

		public void OnUpdate()
		{
			((ScanView)(this)).RefreshScanUVRect();
			((ScanView)(this)).UpdateScanPress();
			((ScanView)(this)).UpdateTargetAcquireState();
			((ScanView)(this)).UpdateGuideArrowIdle();
		}

		protected override void Initialize()
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_SyncScanObject>)(new Action<Evt_SyncScanObject>(OnEvt_SyncScanObject)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ScanObjectRecognizeFailed>)(new Action<Evt_ScanObjectRecognizeFailed>(OnEvt_ScanObjectRecognizeFailed)), (((byte)(0))) != 0);
			((ScanViewBase)(this)).ApplyStateScan((ScanViewBase.EScan)(0));
			((ScanView)(this)).CreateScanCamera();
			((ScanView)(this)).InitScanDragHandler();
			((ScanView)(this)).InitScanPressHandler();
		}

		protected override void OnDestroy()
		{
			int num = 3;
			Tweener tweener = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_SyncScanObject>)(new Action<Evt_SyncScanObject>(OnEvt_SyncScanObject)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ScanObjectRecognizeFailed>)(new Action<Evt_ScanObjectRecognizeFailed>(OnEvt_ScanObjectRecognizeFailed)));
					Tweener restoreScanMoveTweener = _restoreScanMoveTweener;
					if (restoreScanMoveTweener == null)
					{
						tweener = restoreScanMoveTweener;
						num = 2;
					}
					else
					{
						tweener = restoreScanMoveTweener;
						num = 0;
					}
					break;
				}
				case 2:
					num = 1;
					break;
				case 0:
					((Tween)(tweener)).Kill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 2;
				case 1:
					_restoreScanMoveTweener = null;
					((ScanView)(this)).ResetScanPress((((byte)(0))) != 0);
					_scanObjectList.Clear();
					_sceneScanObjects.Clear();
					_moveLeftMax = ExprUtility.Multiply((-1691519837), (0));
					_moveRightMax = 0;
					_scanMoveOffset = 1913848805;
					_scanLocked = (byte)(0) != 0;
					_photoMode = (byte)(0) != 0;
					_photoTag = null;
					_photoOrientation = (EPhotoOrientation)(0);
					_photoShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((ScanView)(this)).ClearPhotoTexture();
					_hasTargetInFrame = (byte)(0) != 0;
					((ScanView)(this)).DestroyScanCamera();
					return;
				}
			}
		}

		private void ClearPhotoTexture()
		{
						goto __obf_state_416_default;
			__obf_state_416_0:
				if ((UnityEngine.Object)(_photoTex) != (UnityEngine.Object)(null))
				{
					goto __obf_state_416_3;
				}
				return;
			__obf_state_416_3:
				UnityEngine.Object.Destroy((UnityEngine.Object)(_photoTex));
				_photoTex = null;
				return;
			__obf_state_416_1:
				UnityEngine.Object.Destroy((UnityEngine.Object)(_photoSprite));
				_photoSprite = null;
				goto IL_0033;
			__obf_state_416_default:
				{
					if ((UnityEngine.Object)(_photoSprite) != (UnityEngine.Object)(null))
					{
						goto __obf_state_416_1;
					}
					goto IL_0033;
				}
			IL_0033:
				goto __obf_state_416_0;


		}

		private void CreateScanCamera()
		{
						goto __obf_state_417_default;
			__obf_state_417_default:
				_mainCamera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
				if ((UnityEngine.Object)(_mainCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_417_1;
				}
				goto IL_0049;
			__obf_state_417_1:
				UnityEngine.Debug.LogError(("[ScanView] 主相机不存在，无法进行识物判定"));
				goto IL_0049;
			__obf_state_417_2:
				{
					((ScanView)(this)).ShowBlackScan();
					return;
				}
			IL_0049:
				goto __obf_state_417_2;


		}

		private void DestroyScanCamera()
		{
						goto __obf_state_418_default;
			__obf_state_418_default:
				if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComRenderimgRawImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_418_2;
				}
				goto IL_005c;
			__obf_state_418_2:
				((RawImage)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).texture = (UnityEngine.Texture)(null);
				goto IL_005c;
			__obf_state_418_1:
				{
					_scanTexture = null;
					_scanTextureName = null;
					_mainCamera = null;
					return;
				}
			IL_005c:
				goto __obf_state_418_1;


		}

		private void ApplyScanTexture(string textureName)
		{
			int num = 7;
			string text = default;
			cfg.common.Texture texture = default;
			Tables tables2 = default;
			Texture2D texture2D = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					if ((UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0073;
				case 0:
					obj = null;
					goto IL_029d;
				case 2:
					if (_scanTextureName == textureName)
					{
						return;
					}
					goto IL_0073;
				case 4:
				{
					string[] array = new string[5];
					array[0] = "[ScanView] 识物展示图加载失败 name=";
					array[1] = textureName;
					array[2] = " path=";
					array[3] = text;
					array[ExprUtility.Add((2018297415), (-2018297411))] = "，识物画面显示黑屏";
					UnityEngine.Debug.LogError((string.Concat(array)));
					((ScanView)(this)).ShowBlackScan();
					return;
				}
				case 11:
					UnityEngine.Debug.LogError(("[ScanView] 识物展示图未在大图表(TbTexture)中配置 name=" + textureName + "，识物画面显示黑屏"));
					((ScanView)(this)).ShowBlackScan();
					return;
				case 8:
					obj = ((cfg.common.Texture)(texture)).Path;
					goto IL_029d;
				case 14:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 13;
					}
					else
					{
						tables2 = tables;
						num = 3;
					}
					break;
				}
				case 9:
					texture2D = ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("ScanView"), (((byte)(1))) != 0, (((byte)(0))) != 0))).Load<Texture2D>((string)(text));
					num = ((UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null) ? 4 : 10);
					break;
				default:
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComRenderimgRawImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 6;
					break;
				case 3:
				{
					cfg.common.Texture texture2 = ((TbTexture)(((Tables)(tables2)).TbTexture)).GetByName((string)(textureName));
					if (texture2 == null)
					{
						texture = texture2;
						num = 0;
					}
					else
					{
						texture = texture2;
						num = 8;
					}
					break;
				}
				case 5:
					UnityEngine.Debug.LogWarning(("[ScanView] 识物节点未配置展示图(scanTextureName)，识物画面显示黑屏"));
					((ScanView)(this)).ShowBlackScan();
					return;
				case 6:
					num = (string.IsNullOrEmpty(textureName) ? 5 : 1);
					break;
				case 12:
					text = (string)obj2;
					num = ((!string.IsNullOrWhiteSpace(text)) ? 9 : 11);
					break;
				case 13:
					obj = null;
					goto IL_029d;
				case 10:
					{
						_scanTexture = texture2D;
						_scanTextureName = textureName;
						((GameObject)(((UnityEngine.Component)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).gameObject)).SetActive((((byte)(1))) != 0);
						((Graphic)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).material = (Material)(null);
						((RawImage)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).texture = (UnityEngine.Texture)(_scanTexture);
						((ScanView)(this)).RefreshScanUVRect();
						return;
					}
					IL_0073:
					num = 14;
					break;
					IL_029d:
					obj2 = obj;
					num = 12;
					break;
				}
			}
		}

		private void ShowBlackScan()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					_scanTexture = null;
					_scanTextureName = null;
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComRenderimgRawImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Graphic)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).material = (Material)(null);
					((RawImage)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).texture = (UnityEngine.Texture)(Texture2D.blackTexture);
					((ScanView)(this)).RefreshScanUVRect();
					return;
				}
				num = 1;
			}
		}

		private void RefreshScanUVRect()
		{
			int num = 8;
			float num5 = default;
			Vector2 vector = default;
			float num6 = default;
			int num8 = default;
			ScanView scanView2 = default;
			Vector3[] worldCornersCache = default;
			RectTransform rectTransform = default;
			float num4 = default;
			float num7 = default;
			Camera camera = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				ScanView scanView;
				Vector3[] array;
				switch (num)
				{
				case 3:
					num5 = vector.y;
					goto IL_00d0;
				case 16:
					num6 = vector.x;
					goto IL_0114;
				default:
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComRenderimgRawImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 7;
					break;
				case 14:
					if (vector.y < num5)
					{
						num = 3;
						break;
					}
					goto IL_00d0;
				case 5:
					num = ((num8 < 4) ? 2 : 4);
					break;
				case 11:
					scanView2._worldCornersCache = worldCornersCache;
					((RectTransform)(rectTransform)).GetWorldCorners((_worldCornersCache));
					num4 = 198212703;
					num5 = 198212703;
					num6 = -1069793968;
					num7 = -1069793968;
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0184;
				case 9:
					num4 = vector.x;
					goto IL_0075;
				case 17:
					camera = (Camera)obj2;
					if (!(UnityEngine.Object)(camera) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					return;
				case 10:
					num7 = vector.y;
					goto IL_006c;
				case 0:
					obj = ((UICameraMgr)(UICameraMgr.Instance)).uiCamera;
					goto IL_02a4;
				case 7:
					rectTransform = ((Graphic)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).rectTransform;
					if (UICameraMgr.Instance != null)
					{
						num = 0;
						break;
					}
					obj = null;
					goto IL_02a4;
				case 13:
					scanView = scanView2;
					array = new Vector3[4];
					goto IL_02c2;
				case 2:
					vector = RectTransformUtility.WorldToScreenPoint((Camera)(camera), (_worldCornersCache[num8]));
					if (vector.x < num4)
					{
						num = 9;
						break;
					}
					goto IL_0075;
				case 12:
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0184;
				case 15:
					if (vector.y > num7)
					{
						num = 10;
						break;
					}
					goto IL_006c;
				case 1:
					if (vector.x > num6)
					{
						num = 16;
						break;
					}
					goto IL_0114;
				case 6:
					scanView = this;
					array = _worldCornersCache;
					if (array == null)
					{
						worldCornersCache = array;
						scanView2 = scanView;
						num = 13;
						break;
					}
					goto IL_02c2;
				case 4:
					{
						float num2 = Mathf.Max((1908845755), (Screen.width));
						float num3 = Mathf.Max((1908845755), (Screen.height));
						float x = num4 / num2;
						float y = ExprUtility.Divide((num5), (num3));
						float width = Mathf.Max((1913848805), (ExprUtility.Subtract((num6), (num4)) / num2));
						float height = Mathf.Max((1913848805), (ExprUtility.Subtract((num7), (num5)) / num3));
						_scanViewportRect = new Rect(x, y, width, height);
						((RawImage)(((ScanViewBase)(this)).u_ComRenderimgRawImage)).uvRect = (_scanViewportRect);
						return;
					}
					IL_0114:
					num = 14;
					break;
					IL_02c2:
					worldCornersCache = array;
					scanView2 = scanView;
					num = 11;
					break;
					IL_02a4:
					obj2 = obj;
					num = 17;
					break;
					IL_006c:
					num = 12;
					break;
					IL_00d0:
					num = 15;
					break;
					IL_0075:
					num = 1;
					break;
					IL_0184:
					num = 5;
					break;
				}
			}
		}

		private void OnEvt_SyncScanObject(Evt_SyncScanObject evt)
		{
						goto __obf_state_419_default;
			__obf_state_419_default:
				_scanObjectList.Clear();
				if (evt.ScanObjects != null)
				{
					goto __obf_state_419_1;
				}
				goto IL_004a;
			__obf_state_419_1:
				_scanObjectList.AddRange(evt.ScanObjects);
				goto IL_004a;
			__obf_state_419_0:
				{
					_moveLeftMax = evt.LeftMax;
					_moveRightMax = evt.RightMax;
					_scanMoveOffset = 1913848805;
					_scanLocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((ScanView)(this)).ApplyScanTexture((string)(evt.TextureName));
					((ScanView)(this)).CollectSceneScanObjects();
					return;
				}
			IL_004a:
				goto __obf_state_419_0;


		}

		private void OnEvt_ScanObjectRecognizeFailed(Evt_ScanObjectRecognizeFailed evt)
		{
			_scanLocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((ScanView)(this)).ResetScanPress((((byte)(0))) != 0);
		}

		private void CollectSceneScanObjects()
		{
			int num2 = default;
			ScanObjectId[] array = default;
			List<ScanObjectId> value = default;
			int key = default;
			ScanObjectId scanObjectId = default;
						goto __obf_state_420_default;
			__obf_state_420_0:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_420_4;
			__obf_state_420_default:
				_sceneScanObjects.Clear();
				if (_scanObjectList.Count == 0)
				{
					return;
				}
				goto __obf_state_420_3;
			__obf_state_420_7:
				num2 = 0;
				goto IL_00d9;
			__obf_state_420_5:
				value = new List<ScanObjectId>();
				_sceneScanObjects[key] = value;
				goto IL_00a3;
			__obf_state_420_2:
				num2 += 1;
				goto IL_00d9;
			__obf_state_420_3:
				array = UnityEngine.Object.FindObjectsOfType<ScanObjectId>();
				if (array == null)
				{
					return;
				}
				goto __obf_state_420_7;
			__obf_state_420_6:
				value.Add(scanObjectId);
				goto IL_0034;
			__obf_state_420_4:
				scanObjectId = array[num2];
				if (!(UnityEngine.Object)(scanObjectId) == (UnityEngine.Object)(null))
				{
					goto __obf_state_420_1;
				}
				goto IL_0034;
			__obf_state_420_1:
				{
					key = ((ScanObjectId)(scanObjectId)).ObjectId;
					if (!_sceneScanObjects.TryGetValue(key, out value))
					{
						goto __obf_state_420_5;
					}
					goto IL_00a3;
				}
			IL_00d9:
				goto __obf_state_420_0;
			IL_0034:
				goto __obf_state_420_2;
			IL_00a3:
				goto __obf_state_420_6;


		}

		private void ScanObject(SyncScanObjectInfo matched)
		{
			_scanLocked = (byte)(1) != 0;
			((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_ScanObjectRecognized
			{
				ObjectId = matched.ObjectId
			}));
		}

		private bool TryRecognizeScanObject(out SyncScanObjectInfo matched)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			ScanObjectId scanObjectId = default;
			float num4 = default;
			SyncScanObjectInfo syncScanObjectInfo = default;
			List<ScanObjectId> value = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0058;
				case 12:
					num2 = 0;
					goto IL_0058;
				case 0:
					if (_scanObjectList.Count == 0)
					{
						goto IL_004f;
					}
					num = 11;
					break;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num = ((num3 >= _scanObjectList.Count) ? 5 : 8);
					break;
				case 9:
					num3 += 1;
					goto IL_01d1;
				case 10:
					if (((ScanView)(this)).GetColliderInViewRatio((ScanObjectId)(scanObjectId)) >= num4)
					{
						num = 14;
						break;
					}
					goto IL_025d;
				case 11:
					((ScanView)(this)).RefreshScanUVRect();
					num4 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).PhoneScanRecognizeRatio;
					num3 = 0;
					goto IL_01d1;
				case 2:
					if (((GameObject)(((UnityEngine.Component)(scanObjectId)).gameObject)).activeInHierarchy)
					{
						num = 10;
						break;
					}
					goto IL_025d;
				case 8:
					syncScanObjectInfo = _scanObjectList[num3];
					if (_sceneScanObjects.TryGetValue(syncScanObjectInfo.ObjectId, out value) && value != null)
					{
						num = 12;
						break;
					}
					goto IL_01f9;
				case 14:
					matched = syncScanObjectInfo;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 6:
					scanObjectId = value[num2];
					if (!(UnityEngine.Object)(scanObjectId) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_025d;
				default:
					matched = default;
					if (!(UnityEngine.Object)(_mainCamera) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_004f;
				case 7:
					if (num2 < value.Count)
					{
						num = 6;
						break;
					}
					goto IL_01f9;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_01f9:
					num = 9;
					break;
					IL_004f:
					num = 4;
					break;
					IL_0058:
					num = 7;
					break;
					IL_025d:
					num = 13;
					break;
					IL_01d1:
					num = 1;
					break;
				}
			}
		}

		private unsafe float GetColliderInViewRatio(ScanObjectId scanObj)
		{
			int num = 19;
			Collider collider = default;
			int num6 = default;
			int num3 = default;
			int num5 = default;
			BoxCollider boxCollider = default;
			int num2 = default;
			Vector3 vector8 = default;
			Vector3 vector3 = default;
			float y = default;
			Vector3 vector = default;
			Vector3 vector4 = default;
			Vector3 vector2 = default;
			int num4 = default;
			float x = default;
			int num7 = default;
			Transform transform = default;
			Vector3 vector5 = default;
			object obj = default;
			while (true)
			{
				object obj2;
				Vector3 vector6;
				switch (num)
				{
				default:
					collider = ((ScanObjectId)(scanObj)).CachedCollider;
					if (!(UnityEngine.Object)(collider) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return 1913848805;
				case 15:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0277;
				case 5:
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						return 1913848805;
					}
					num = 18;
					break;
				case 12:
					num = ((num6 > num5) ? 3 : 16);
					break;
				case 0:
					obj2 = ((UnityEngine.Component)(boxCollider)).transform;
					goto IL_0469;
				case 21:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0310;
				case 17:
				{
					Vector3 vector7 = vector8;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					vector3 = ((Camera)(_mainCamera)).WorldToViewportPoint((vector7));
					if (vector3.z > 1913848805)
					{
						num = 1;
						break;
					}
					goto IL_0310;
				}
				case 11:
					y = ExprUtility.Subtract((vector.y), (vector4.y)) + vector2.y * (float)num4 / (float)num5;
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0277;
				case 6:
					num = ((num4 <= num5) ? 11 : 9);
					break;
				case 14:
					x = vector.x - vector4.x + vector2.x * (float)num7 / (float)num5;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c3;
				case 2:
					vector4 = (vector2) * (1671585825);
					num2 = 0;
					num3 = 0;
					num7 = 0;
					goto IL_0283;
				case 10:
					num = ((num7 > num5) ? 5 : 14);
					break;
				case 8:
					vector6 = ((Transform)(transform)).TransformPoint((vector5));
					goto IL_0477;
				case 4:
					num5 = Mathf.Max((1), (3));
					boxCollider = collider as BoxCollider;
					if ((UnityEngine.Object)(boxCollider) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					obj2 = null;
					goto IL_0469;
				case 7:
					transform = (Transform)obj;
					num = ((UnityEngine.Object)(boxCollider) != (UnityEngine.Object)(null) ? 13 : 20);
					break;
				case 13:
					vector = ((BoxCollider)(boxCollider)).center;
					vector2 = ((BoxCollider)(boxCollider)).size;
					goto IL_02a7;
				case 9:
					num7 += 1;
					goto IL_0283;
				case 16:
				{
					float z = ExprUtility.Add((vector.z - vector4.z), (ExprUtility.Divide((vector2.z * (float)num6), (num5))));
					vector5 = new Vector3(x, y, z);
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						vector6 = vector5;
						goto IL_0477;
					}
					num = 8;
					break;
				}
				case 3:
					num4 += 1;
					goto IL_00c3;
				case 1:
					if (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _scanViewportRect)))->Contains((new Vector2(vector3.x, vector3.y))))
					{
						num = 21;
						break;
					}
					goto IL_0310;
				case 20:
				{
					Bounds bounds = ((Collider)(collider)).bounds;
					vector = ((Bounds*)((nint)(&bounds)))->center;
					vector2 = ((Bounds*)((nint)(&bounds)))->size;
					goto IL_02a7;
				}
				case 18:
					{
						return (float)num2 / (float)num3;
					}
					IL_0277:
					num = 12;
					break;
					IL_02a7:
					num = 2;
					break;
					IL_0310:
					num = 15;
					break;
					IL_0469:
					obj = obj2;
					num = 7;
					break;
					IL_0477:
					vector8 = vector6;
					num = 17;
					break;
					IL_0283:
					num = 10;
					break;
					IL_00c3:
					num = 6;
					break;
				}
			}
		}

		private void DoScanRecognize()
		{
			((ETTask)(((ScanView)(this)).DoScanRecognizeAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<DoScanRecognizeAsync>d__48))]
		private unsafe ETTask DoScanRecognizeAsync()
		{
			<DoScanRecognizeAsync>d__48 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPhotoAsync>d__49))]
		private unsafe ETTask ShowPhotoAsync(SyncScanObjectInfo matched)
		{
			<ShowPhotoAsync>d__49 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.matched = matched;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PhotoClickCloseAsync>d__50))]
		private unsafe ETTask PhotoClickCloseAsync()
		{
			<PhotoClickCloseAsync>d__50 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestoreScanAndBackToChat>d__51))]
		private unsafe ETTask RestoreScanAndBackToChat()
		{
			<RestoreScanAndBackToChat>d__51 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void EnterPhotoMode(string photoTag, EPhotoOrientation photoOrientation = EPhotoOrientation.Horizontal, bool playOpenAnim = true)
		{
			_photoMode = (byte)(1) != 0;
			_photoTag = photoTag;
			_photoOrientation = photoOrientation;
			_photoShowing = (byte)(0) != 0;
			_playOpenAnim = playOpenAnim;
			((ScanView)(this)).ClearPhotoTexture();
			_scanLocked = (byte)(0) != 0;
			((ScanView)(this)).ResetScanPress((((byte)(0))) != 0);
			((ScanView)(this)).BeginScanShow();
		}

		public void EnterScanMode(bool playOpenAnim = true)
		{
			_photoMode = (byte)(0) != 0;
			_photoTag = null;
			_photoOrientation = (EPhotoOrientation)(0);
			_photoShowing = (byte)(0) != 0;
			_playOpenAnim = playOpenAnim;
			_scanLocked = (byte)(0) != 0;
			((ScanView)(this)).ResetScanPress((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((ScanView)(this)).BeginScanShow();
		}

		private unsafe Texture2D CapturePhoto(string tag, bool saveToCache = true)
		{
			int num;
			if (saveToCache)
			{
				num = 2;
				goto IL_000c;
			}
			goto IL_0174;
			IL_0174:
			num = 7;
			goto IL_000c;
			IL_000c:
			UnityEngine.Texture texture = default;
			Texture2D texture2D3 = default;
			int num3 = default;
			int num11 = default;
			int num6 = default;
			int num7 = default;
			int num4 = default;
			int num2 = default;
			int num5 = default;
			int num8 = default;
			while (true)
			{
				int num10;
				int num9;
				Texture2D texture2D2;
				switch (num)
				{
				case 12:
					num10 = ((UnityEngine.Texture)(_scanTexture)).height;
					goto IL_0369;
				case 1:
					num9 = ((UnityEngine.Texture)(_scanTexture)).width;
					goto IL_035b;
				case 4:
					num10 = Mathf.Max((1), (Screen.height));
					goto IL_0369;
				case 6:
					texture2D2 = Texture2D.blackTexture;
					goto IL_034d;
				case 8:
					texture = texture2D3;
					((ScanView)(this)).RefreshScanUVRect();
					num = ((!(UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null)) ? 0 : 1);
					continue;
				case 5:
					num3 = num11;
					num6 = 0;
					num7 = ExprUtility.Multiply((-1691519837), (0));
					num4 = num2;
					num5 = num3;
					if (_photoOrientation == (EPhotoOrientation)(1))
					{
						num = 10;
						continue;
					}
					goto IL_0180;
				case 3:
					UnityEngine.Debug.LogError(("[识物拍照] 拍照 tag 为空，无法保存"));
					return null;
				case 7:
					if (!(UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null))
					{
						num = 6;
						continue;
					}
					texture2D2 = _scanTexture;
					goto IL_034d;
				case 0:
					num9 = Mathf.Max((1), (Screen.width));
					goto IL_035b;
				case 10:
				{
					Rect scanViewportRect = _scanViewportRect;
					num6 = Mathf.Clamp((Mathf.RoundToInt((((Rect*)((nint)(&scanViewportRect)))->x * (float)num2))), (0), (Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (ExprUtility.Subtract((num2), (1))))));
					num7 = Mathf.Clamp((Mathf.RoundToInt((((Rect*)((nint)(&scanViewportRect)))->y * (float)num3))), (0), (Mathf.Max((0), (num3 - (1)))));
					num4 = Mathf.Clamp((Mathf.RoundToInt((((Rect*)((nint)(&scanViewportRect)))->width * (float)num2))), (1), (num2 - num6));
					num5 = Mathf.Clamp((Mathf.RoundToInt((ExprUtility.Multiply((((Rect*)((nint)(&scanViewportRect)))->height), (num3))))), (ExprUtility.Xor((-2097817526), (-2097817525))), (num3 - num7));
					goto IL_0180;
				}
				case 9:
					num2 = num8;
					num = ((!(UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null)) ? 4 : 12);
					continue;
				case 11:
					{
						Texture2D texture2D = null;
						RenderTexture renderTexture = null;
						RenderTexture renderTexture2 = RenderTexture.active;
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 2:
								{
									byte[] array = ((Texture2D)(texture2D)).EncodeToPNG();
									PhoneScanPhotoCache.Save((string)(tag), (array));
									goto IL_03ae;
								}
								default:
									renderTexture = RenderTexture.GetTemporary((num2), (num3), (0), (RenderTextureFormat)(0), (RenderTextureReadWrite)(ExprUtility.Multiply((-1691519837), (0))));
									Graphics.Blit((UnityEngine.Texture)(texture), (RenderTexture)(renderTexture));
									RenderTexture.active = (RenderTexture)(renderTexture);
									texture2D = new Texture2D(num4, num5, (TextureFormat)(4), (byte)(0) != 0);
									((Texture2D)(texture2D)).ReadPixels((new Rect(num6, num7, num4, num5)), (0), (0));
									((Texture2D)(texture2D)).Apply();
									if (saveToCache)
									{
										num = 2;
										break;
									}
									goto IL_03ae;
								case 0:
									{
										return texture2D;
									}
									IL_03ae:
									num = 0;
									break;
								}
							}
						}
						catch (Exception ex)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									UnityEngine.Object.Destroy((UnityEngine.Object)(texture2D));
									goto IL_04cd;
								default:
								{
									Exception arg = ex;
									UnityEngine.Debug.LogError(($"[识物拍照] 截图失败 tag={tag} err={arg}"));
									if ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null))
									{
										num = 1;
										break;
									}
									goto IL_04cd;
								}
								case 2:
									{
										return null;
									}
									IL_04cd:
									num = 2;
									break;
								}
							}
						}
						finally
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									RenderTexture.ReleaseTemporary((RenderTexture)(renderTexture));
									break;
								default:
									RenderTexture.active = (RenderTexture)(renderTexture2);
									if ((UnityEngine.Object)(renderTexture) != (UnityEngine.Object)(null))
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
					IL_034d:
					texture2D3 = texture2D2;
					num = 8;
					continue;
					IL_035b:
					num8 = num9;
					num = 9;
					continue;
					IL_0180:
					num = 11;
					continue;
					IL_0369:
					num11 = num10;
					num = 5;
					continue;
				}
				if (!string.IsNullOrEmpty(tag))
				{
					break;
				}
				num = 3;
			}
			goto IL_0174;
		}

		private void InitScanPressHandler()
		{
			EventTrigger eventTrigger = default;
			GameObject gameObject = default;
						goto __obf_state_421_default;
			__obf_state_421_default:
				if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComScanBtn) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_421_2;
			__obf_state_421_1:
				eventTrigger = ((GameObject)(gameObject)).AddComponent<EventTrigger>();
				goto IL_0090;
			__obf_state_421_2:
				gameObject = ((UnityEngine.Component)(((ScanViewBase)(this)).u_ComScanBtn)).gameObject;
				eventTrigger = ((GameObject)(gameObject)).GetComponent<EventTrigger>();
				if ((UnityEngine.Object)(eventTrigger) == (UnityEngine.Object)(null))
				{
					goto __obf_state_421_1;
				}
				goto IL_0090;
			__obf_state_421_3:
				{
					((EventTrigger)(eventTrigger)).triggers.Clear();
					((ScanView)(this)).AddScanPressTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(2), (UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(OnScanBtnPointerDown)));
					((ScanView)(this)).AddScanPressTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(3), (UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(OnScanBtnPointerUp)));
					((ScanView)(this)).AddScanPressTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(1), (UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(OnScanBtnPointerUp)));
					((ScanView)(this)).ResetScanPress((((byte)(0))) != 0);
					return;
				}
			IL_0090:
				goto __obf_state_421_3;


		}

		private void AddScanPressTrigger(EventTrigger trigger, EventTriggerType type, UnityAction<BaseEventData> callback)
		{
			EventTrigger.Entry entry = new EventTrigger.Entry
			{
				eventID = type
			};
			((UnityEvent<BaseEventData>)(entry.callback)).AddListener((UnityAction<BaseEventData>)(callback));
			((EventTrigger)(trigger)).triggers.Add(entry);
		}

		private unsafe void OnScanBtnPointerDown(BaseEventData eventData)
		{
			int num = 2;
			SyncScanObjectInfo syncScanObjectInfo = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					_scanPressFallback = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_isScanPressing = (byte)(1) != 0;
					_scanPressTriggered = (byte)(0) != 0;
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComSlider_ProgressImage) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					goto IL_0111;
				default:
					((ScanView)(this)).NotifyGuideArrowOperate();
					if (_scanLocked)
					{
						return;
					}
					num = 0;
					break;
				case 0:
					num = (((ScanView)(this)).TryRecognizeScanObject(out syncScanObjectInfo) ? 5 : 3);
					break;
				case 1:
					((Image)(((ScanViewBase)(this)).u_ComSlider_ProgressImage)).fillAmount = (_scanPressProgress);
					goto IL_0111;
				case 3:
					((ScanView)(this)).ResetScanPress((((byte)(0))) != 0);
					return;
				case 4:
					{
						((ScanViewBase)(this)).ApplyStateScanBtn((ScanViewBase.EScanBtn)(1));
						((ScanViewBase)(this)).ApplyStateScan((ScanViewBase.EScan)(3));
						((ETTask)(((ScanView)(this)).PlayHoldStartChain())).Coroutine();
						return;
					}
					IL_0111:
					num = 4;
					break;
				}
			}
		}

		private void OnScanBtnPointerUp(BaseEventData eventData)
		{
						goto __obf_state_422_default;
			__obf_state_422_0:
				((ScanView)(this)).PlayHoldCancel();
				return;
			__obf_state_422_default:
				if (_scanPressTriggered)
				{
					return;
				}
				goto __obf_state_422_1;
			__obf_state_422_1:
				{
					bool isScanPressing = _isScanPressing;
					((ScanView)(this)).ResetScanPress((((byte)(1))) != 0);
					if (isScanPressing)
					{
						goto __obf_state_422_0;
					}
					return;
				}


		}

		private void UpdateScanPress()
		{
			int num = 9;
			ScanView scanView = default;
			float num2 = default;
			ScanView scanView3 = default;
			float scanPressProgress = default;
			while (true)
			{
				ScanView scanView2;
				float num3;
				switch (num)
				{
				case 2:
					scanView2 = scanView;
					num3 = Mathf.Clamp01((_scanPressProgress + Time.deltaTime / num2));
					goto IL_0295;
				case 1:
					scanView3._scanPressProgress = scanPressProgress;
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComSlider_ProgressImage) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_019a;
				case 10:
					((Image)(((ScanViewBase)(this)).u_ComSlider_ProgressImage)).fillAmount = (_scanPressProgress);
					goto IL_019a;
				case 7:
					_scanPressTriggered = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					((ScanView)(this)).DoScanRecognize();
					return;
				default:
					if (!_scanPressTriggered)
					{
						num = 3;
						break;
					}
					return;
				case 0:
					if (!_scanPressFallback)
					{
						return;
					}
					num = 12;
					break;
				case 13:
					if (!(_scanPressProgress <= 1913848805))
					{
						return;
					}
					num = 11;
					break;
				case 12:
					_scanPressProgress = Mathf.Max((1913848805), (ExprUtility.Subtract((_scanPressProgress), (ExprUtility.Divide((Time.deltaTime), (1671585825))))));
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComSlider_ProgressImage) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_024a;
				case 11:
					_scanPressFallback = (byte)(0) != 0;
					return;
				case 5:
					scanView2 = scanView;
					num3 = 1908845755;
					goto IL_0295;
				case 3:
					num = ((!_isScanPressing) ? 0 : 8);
					break;
				case 6:
					((Image)(((ScanViewBase)(this)).u_ComSlider_ProgressImage)).fillAmount = (_scanPressProgress);
					goto IL_024a;
				case 8:
					num2 = Mathf.Max((1913848805), ((float)((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).PhoneScanPressTime / 474423589));
					if (!(num2 > 1913848805))
					{
						scanView = this;
						num = 5;
					}
					else
					{
						scanView = this;
						num = 2;
					}
					break;
				case 4:
					{
						if (_scanPressProgress >= 1908845755)
						{
							num = 7;
							break;
						}
						return;
					}
					IL_019a:
					num = 4;
					break;
					IL_024a:
					num = 13;
					break;
					IL_0295:
					scanPressProgress = num3;
					scanView3 = scanView2;
					num = 1;
					break;
				}
			}
		}

		private void ResetScanPress(bool playFallback = false)
		{
			int num = 3;
			ScanView scanView2 = default;
			ScanView scanView4 = default;
			int scanPressFallback = default;
			while (true)
			{
				ScanView scanView3;
				ScanView scanView;
				int num2;
				switch (num)
				{
				case 0:
					scanView3 = scanView2;
					if (((UIBase)(this)).ActiveSelf)
					{
						scanView2 = scanView3;
						num = 7;
						break;
					}
					goto IL_0153;
				default:
					_isScanPressing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_scanPressTriggered = (byte)(0) != 0;
					_holdAnimGen = ExprUtility.Add((_holdAnimGen), (1));
					scanView3 = this;
					if (playFallback)
					{
						scanView2 = scanView3;
						num = 0;
						break;
					}
					goto IL_0153;
				case 4:
					scanView = scanView2;
					num2 = 0;
					goto IL_015f;
				case 1:
					scanView4._scanPressFallback = (byte)scanPressFallback != 0;
					if (!_scanPressFallback)
					{
						num = 6;
						break;
					}
					goto IL_0120;
				case 2:
					((Image)(((ScanViewBase)(this)).u_ComSlider_ProgressImage)).fillAmount = (1913848805);
					goto IL_0120;
				case 6:
					_scanPressProgress = 1913848805;
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComSlider_ProgressImage) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0120;
				case 7:
					scanView = scanView2;
					num2 = ((_scanPressProgress > 1913848805) ? 1 : 0);
					goto IL_015f;
				case 5:
					{
						((ScanViewBase)(this)).ApplyStateScanBtn((ScanViewBase.EScanBtn)(0));
						((ScanView)(this)).RefreshScanState();
						return;
					}
					IL_0153:
					scanView2 = scanView3;
					num = 4;
					break;
					IL_0120:
					num = 5;
					break;
					IL_015f:
					scanPressFallback = num2;
					scanView4 = scanView;
					num = 1;
					break;
				}
			}
		}

		private void InitScanDragHandler()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComDragBtnDragCallback) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((DragCallback)(((ScanViewBase)(this)).u_ComDragBtnDragCallback)).SetOnDrag((Action<PointerEventData>)(new Action<PointerEventData>(OnScanDrag)));
					return;
				}
				num = 1;
			}
		}

		private void OnScanDrag(PointerEventData eventData)
		{
			float x = default;
						goto __obf_state_423_default;
			__obf_state_423_default:
				((ScanView)(this)).NotifyGuideArrowOperate();
				if (_scanLocked)
				{
					return;
				}
				goto __obf_state_423_1;
			__obf_state_423_1:
				x = ((PointerEventData)(eventData)).delta.x;
				if (!Mathf.Approximately((x), (1913848805)))
				{
					goto __obf_state_423_2;
				}
				return;
			__obf_state_423_2:
				((ScanView)(this)).MoveScan((x));
				return;


		}

		private void MoveScan(float deltaX)
		{
			int num = 0;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = Mathf.Clamp((_scanMoveOffset + deltaX), (-_moveLeftMax), (_moveRightMax));
					num3 = num2 - _scanMoveOffset;
					if (Mathf.Approximately((num3), (1913848805)))
					{
						return;
					}
					break;
				case 1:
					_scanMoveOffset = num2;
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_ScanMove
					{
						Offset = num3
					}));
					((ScanView)(this)).RefreshScanUVRect();
					((ScanView)(this)).RefreshScanState();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<RestoreScanMove>d__69))]
		public unsafe ETTask RestoreScanMove()
		{
			<RestoreScanMove>d__69 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void RefreshScanState()
		{
			int num = 1;
			ScanView scanView3 = default;
			SyncScanObjectInfo syncScanObjectInfo = default;
			ScanView scanView = default;
			int num2 = default;
			while (true)
			{
				ScanView scanView2;
				int num3;
				switch (num)
				{
				case 4:
					scanView2 = scanView3;
					num3 = 2;
					goto IL_00d9;
				default:
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComScanBtn) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 3:
					_scanBtnDefaultColorInited = (byte)(1) != 0;
					goto IL_006a;
				case 5:
					if (!((ScanView)(this)).TryRecognizeScanObject(out syncScanObjectInfo))
					{
						scanView3 = this;
						num = 0;
					}
					else
					{
						scanView3 = this;
						num = 4;
					}
					break;
				case 0:
					scanView2 = scanView3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d9;
				case 2:
					if (!_scanBtnDefaultColorInited)
					{
						num = 3;
						break;
					}
					goto IL_006a;
				case 6:
					{
						((ScanViewBase)(scanView)).ApplyStateScan((ScanViewBase.EScan)(num2));
						return;
					}
					IL_00d9:
					num2 = num3;
					scanView = scanView2;
					num = 6;
					break;
					IL_006a:
					num = 5;
					break;
				}
			}
		}

		private void BeginScanShow()
		{
			_hasTargetInFrame = (byte)(0) != 0;
			_guideArrowIdleTime = 943836882;
			_guidanceVisible = (byte)(0) != 0;
			((ScanViewBase)(this)).ApplyStateGuidanceArrow((ScanViewBase.EGuidanceArrow)(0));
			((ETTask)(((ScanView)(this)).PlayScanShowAnimation())).Coroutine();
		}

		private void SetGuidanceNodeVisible(bool visible)
		{
			int num = 0;
			ScanView scanView3 = default;
			ScanView scanView = default;
			int num2 = default;
			while (true)
			{
				ScanView scanView2;
				int num3;
				switch (num)
				{
				case 4:
					_guidanceVisible = visible;
					if (!visible)
					{
						scanView3 = this;
						num = 1;
					}
					else
					{
						scanView3 = this;
						num = 2;
					}
					break;
				default:
					if (_guidanceVisible == visible)
					{
						return;
					}
					num = 4;
					break;
				case 2:
					scanView2 = scanView3;
					num3 = 1;
					goto IL_0079;
				case 1:
					scanView2 = scanView3;
					num3 = 0;
					goto IL_0079;
				case 3:
					{
						((ScanViewBase)(scanView)).ApplyStateGuidanceArrow((ScanViewBase.EGuidanceArrow)(num2));
						return;
					}
					IL_0079:
					num2 = num3;
					scanView = scanView2;
					num = 3;
					break;
				}
			}
		}

		private void NotifyGuideArrowOperate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_guideArrowIdleTime < 1913848805)
					{
						return;
					}
					break;
				case 0:
					_guideArrowIdleTime = 1913848805;
					((ScanView)(this)).SetGuidanceNodeVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void UpdateGuideArrowIdle()
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					_guideArrowIdleTime += Time.deltaTime;
					float num2 = Mathf.Max((1913848805), ((float)((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).PhoneScanWaitGuideTime / 474423589));
					if (_guideArrowIdleTime >= num2)
					{
						num = 9;
						break;
					}
					return;
				}
				case 2:
					num = ((!_hasTargetInFrame) ? 0 : 5);
					break;
				case 5:
					((ScanView)(this)).SetGuidanceNodeVisible((((byte)(0))) != 0);
					return;
				default:
					if (!(_guideArrowIdleTime < 1913848805))
					{
						num = 8;
						break;
					}
					return;
				case 9:
					((ScanView)(this)).SetGuidanceNodeVisible((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 0:
					if (_guidanceVisible)
					{
						return;
					}
					num = 3;
					break;
				case 8:
					num = ((!_isScanPressing) ? 4 : 1);
					break;
				case 6:
					((ScanView)(this)).SetGuidanceNodeVisible((((byte)(0))) != 0);
					return;
				case 4:
					num = ((!_scanLocked) ? 2 : 6);
					break;
				case 1:
					_guideArrowIdleTime = 1913848805;
					((ScanView)(this)).SetGuidanceNodeVisible((((byte)(0))) != 0);
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayScanShowAnimation>d__82))]
		private unsafe ETTask PlayScanShowAnimation()
		{
			<PlayScanShowAnimation>d__82 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHoldStartChain>d__84))]
		private unsafe ETTask PlayHoldStartChain()
		{
			<PlayHoldStartChain>d__84 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayHoldCancel()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((ETTask)(((UIAnimationAdapter)(((ScanViewBase)(this)).u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_HoldCancel"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
					return;
				}
				num = 1;
			}
		}

		private unsafe void UpdateTargetAcquireState()
		{
			int num = 8;
			bool flag = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			ScanView scanView = default;
			SyncScanObjectInfo syncScanObjectInfo = default;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			object obj = default;
			ScanView scanView3 = default;
			int num3 = default;
			while (true)
			{
				ScanView scanView2;
				int num2;
				UIAnimationAdapter uIAnimationAdapter;
				string text;
				switch (num)
				{
				default:
					if (((UIBase)(this)).ActiveSelf)
					{
						num = 10;
						break;
					}
					return;
				case 11:
				{
					UIAnimationAdapter uIAnimationAdapter4 = ((ScanViewBase)(this)).u_ComScanViewUIAnimationAdapter;
					if (!flag)
					{
						uIAnimationAdapter2 = uIAnimationAdapter4;
						num = 1;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter4;
						num = 7;
					}
					break;
				}
				case 12:
					scanView2 = scanView;
					num2 = 2;
					goto IL_01c0;
				case 7:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "ScanView_TargetAcquire";
					goto IL_01e9;
				case 5:
					flag = ((ScanView)(this)).TryRecognizeScanObject(out syncScanObjectInfo);
					if (flag != _hasTargetInFrame)
					{
						num = 9;
						break;
					}
					return;
				case 6:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter3)).Play((string)(obj), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				case 0:
					((ScanViewBase)(scanView3)).ApplyStateScan((ScanViewBase.EScan)(num3));
					goto IL_0138;
				case 9:
					_hasTargetInFrame = flag;
					if (!_isScanPressing)
					{
						num = 3;
						break;
					}
					goto IL_0138;
				case 2:
					scanView2 = scanView;
					num2 = 1;
					goto IL_01c0;
				case 1:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "ScanView_TargetLost";
					goto IL_01e9;
				case 10:
					if (!_scanLocked)
					{
						num = 5;
						break;
					}
					return;
				case 4:
					if ((UnityEngine.Object)(((ScanViewBase)(this)).u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					return;
				case 3:
					{
						if (!flag)
						{
							scanView = this;
							num = 2;
						}
						else
						{
							scanView = this;
							num = 12;
						}
						break;
					}
					IL_01e9:
					obj = text;
					uIAnimationAdapter3 = uIAnimationAdapter;
					num = 6;
					break;
					IL_01c0:
					num3 = num2;
					scanView3 = scanView2;
					num = 0;
					break;
					IL_0138:
					num = 4;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayCloseAndHide>d__87))]
		public unsafe ETTask PlayCloseAndHide()
		{
			<PlayCloseAndHide>d__87 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnEventEvt_PhotoShowCloseAction()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!_photoShowing)
					{
						return;
					}
					break;
				case 0:
					_photoShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((ETTask)(((ScanView)(this)).PhotoClickCloseAsync())).Coroutine();
					return;
				}
				num = 0;
			}
		}
	}
}
