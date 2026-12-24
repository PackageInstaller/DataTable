namespace VGame.YIUI.MonoUI.Phone
{
	public class ScanView_Mono : VGameMonoUIBase
	{
		public enum EScan
		{
			Default,
			UnRecognized,
			CanRecognize,
			Recognizing
		}

		public enum EProcess
		{
			Star,
			Scan,
			ShowPhoto
		}

		public enum EGuidanceArrow
		{
			Hide,
			Show
		}

		public enum EScanBtn
		{
			Default,
			Identifying
		}

		public enum EPictureType
		{
			ShowHorizontalPicture,
			ShowVerticalPicture
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoScanRecognizeAsync>d__89 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView_Mono <>4__this;

			private SyncScanObjectInfo <matched>5__2;

			private bool <photoFlow>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView_Mono scanView_Mono = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 4);
					ref <DoScanRecognizeAsync>d__89 reference2 = default;
					ETTask eTTask = default;
					ref <DoScanRecognizeAsync>d__89 reference3 = default;
					int num4 = default;
					while (true)
					{
						ref <DoScanRecognizeAsync>d__89 reference;
						int num3;
						switch (num2)
						{
						case 14:
							((ScanView_Mono)(scanView_Mono)).ScanObject((<matched>5__2));
							break;
						case 13:
							scanView_Mono._holdAnimGen = ExprUtility.Add((scanView_Mono._holdAnimGen), (1));
							if (!scanView_Mono._photoMode)
							{
								reference2 = ref this;
								num2 = 11;
							}
							else
							{
								reference2 = ref this;
								num2 = 9;
							}
							continue;
						case 4:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02ed;
						case 10:
							((ScanView_Mono)(scanView_Mono)).ResetScanPress((((byte)(0))) != 0);
							break;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_035d;
						case 11:
							reference = ref reference2;
							num3 = ((<matched>5__2.LongPressType == ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
							goto IL_04ef;
						case 1:
							scanView_Mono._photoOrientation = (EPhotoOrientation)<matched>5__2.PhotoOrientation;
							goto IL_0392;
						case 20:
							scanView_Mono._scanLocked = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							eTTask = ((ETTask)(((ScanView_Mono)(scanView_Mono)).ShowPhotoAsync((<matched>5__2)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 15;
								continue;
							}
							goto IL_035d;
						case 6:
							scanView_Mono._photoTex = ((ScanView_Mono)(scanView_Mono)).CapturePhoto((string)(scanView_Mono._photoTag), ((scanView_Mono._photoMode ? ((byte)1) : ((byte)0))) != 0);
							goto IL_0259;
						case 17:
							num2 = ((!((ScanView_Mono)(scanView_Mono)).TryRecognizeScanObject(out <matched>5__2)) ? 10 : 13);
							continue;
						default:
							num2 = ((num == ExprUtility.Xor((-2097817526), (-2097817525))) ? 5 : 17);
							continue;
						case 16:
							if (!((VGameMonoUIBase)(scanView_Mono)).ActiveSelf)
							{
								break;
							}
							num2 = 21;
							continue;
						case 19:
							reference3.<photoFlow>5__3 = (byte)num4 != 0;
							if (<photoFlow>5__3)
							{
								num2 = 12;
								continue;
							}
							goto IL_0259;
						case 9:
							reference = ref reference2;
							num3 = 1;
							goto IL_04ef;
						case 12:
							if (!scanView_Mono._photoMode)
							{
								num2 = 1;
								continue;
							}
							goto IL_0392;
						case 21:
							num2 = (<photoFlow>5__3 ? 20 : 14);
							continue;
						case 15:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 18:
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_photograph_recognition_success"), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							if ((UnityEngine.Object)(scanView_Mono.u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 7;
								continue;
							}
							goto IL_031a;
						case 7:
							eTTask = ((ETTask)(((UIAnimationAdapter)(scanView_Mono.u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_RecognizeSuccess"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_02ed;
						case 8:
							((ETTask)(eTTask)).GetResult();
							goto IL_031a;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0392:
							num2 = 6;
							continue;
							IL_031a:
							num2 = 16;
							continue;
							IL_04ef:
							num4 = num3;
							reference3 = ref reference;
							num2 = 19;
							continue;
							IL_035d:
							num2 = 3;
							continue;
							IL_02ed:
							num2 = 8;
							continue;
							IL_0259:
							num2 = 18;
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
		private struct <PhotoClickCloseAsync>d__91 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView_Mono scanView_Mono = <>4__this;
				try
				{
					int num2 = num switch
					{
						0 => 9, 
						1 => 0, 
						2 => 8, 
						_ => 14, 
					};
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							eTTask = ((ETTask)(((UIAnimationAdapter)(scanView_Mono.u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_PhotoToAlbum"), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 12;
								continue;
							}
							goto IL_018d;
						case 6:
							num = (<>1__state = 2);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							if ((UnityEngine.Object)(scanView_Mono.u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							goto IL_0181;
						case 10:
							num2 = (scanView_Mono._photoMode ? 7 : 11);
							continue;
						case 5:
							((ETTask)(eTTask)).GetResult();
							goto IL_0181;
						case 12:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0294;
						case 7:
							eTTask = ((ETTask)(((ScanView_Mono)(scanView_Mono)).PlayCloseAndHide())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0294;
						case 3:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							eTTask = ((ETTask)(((ScanView_Mono)(scanView_Mono)).RestoreScanAndBackToChat())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_02eb;
						case 9:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_018d;
						case 8:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_02eb;
						case 4:
							if (!((VGameMonoUIBase)(scanView_Mono)).ActiveSelf)
							{
								break;
							}
							num2 = 10;
							continue;
						case 11:
							((ScanView_Mono)(scanView_Mono)).ScanObject((scanView_Mono._photoMatched));
							break;
						case 13:
							{
								((ETTask)(eTTask)).GetResult();
								((ScanView_Mono)(scanView_Mono)).ScanObject((scanView_Mono._photoMatched));
								break;
							}
							IL_018d:
							num2 = 5;
							continue;
							IL_02eb:
							num2 = 13;
							continue;
							IL_0181:
							num2 = 4;
							continue;
							IL_0294:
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
		private struct <PlayCloseAndHide>d__125 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView_Mono scanView_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 5 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							((ETTask)(eTTask)).GetResult();
							goto IL_0190;
						case 5:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0184;
						case 4:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 0:
							eTTask = ((ETTask)(((UIAnimationAdapter)(scanView_Mono.u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_CameraHide"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_0184;
						default:
							if ((UnityEngine.Object)(scanView_Mono.u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
							{
								num2 = 0;
								continue;
							}
							goto IL_0190;
						case 1:
							{
								((VGameMonoUIBase)(scanView_Mono)).SetActive((((byte)(0))) != 0);
								break;
							}
							IL_0190:
							num2 = 1;
							continue;
							IL_0184:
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
		private struct <PlayHoldStartChain>d__122 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView_Mono <>4__this;

			private int <gen>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView_Mono scanView_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 7 : 3);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
							if (!scanView_Mono._isScanPressing)
							{
								break;
							}
							num2 = 6;
							continue;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							<gen>5__2 = (scanView_Mono._holdAnimGen += 1);
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_system_photograph_click"), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(scanView_Mono.u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_HoldStart"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0216;
						default:
							if (!(UnityEngine.Object)(scanView_Mono.u_ComScanViewUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								num2 = 1;
								continue;
							}
							break;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0216;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (((VGameMonoUIBase)(scanView_Mono)).ActiveSelf)
							{
								num2 = 0;
								continue;
							}
							break;
						case 0:
							if (<gen>5__2 == scanView_Mono._holdAnimGen)
							{
								num2 = 4;
								continue;
							}
							break;
						case 6:
							{
								((ETTask)(((UIAnimationAdapter)(scanView_Mono.u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_HoldLoop"), (((byte)(0))) != 0, (0), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Coroutine();
								break;
							}
							IL_0216:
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
		private struct <PlayScanShowAnimation>d__120 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView_Mono scanView_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 10 : 5);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 9:
							if ((UnityEngine.Object)(scanView_Mono.u_ComScanViewUIAnimationAdapter) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 4;
							continue;
						case 4:
							if (scanView_Mono._playOpenAnim)
							{
								num2 = 0;
								continue;
							}
							goto IL_00e7;
						default:
							num2 = ((num != ExprUtility.Xor((-2097817526), (-2097817525))) ? 9 : 6);
							continue;
						case 6:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_006c;
						case 7:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 10:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00f3;
						case 0:
							((ScanView_Mono)(scanView_Mono)).ApplyStateProcess((ScanView_Mono.EProcess)(0));
							eTTask = ((ETTask)(((UIAnimationAdapter)(scanView_Mono.u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_AppShow"), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00f3;
						case 8:
							((ScanView_Mono)(scanView_Mono)).ApplyStateProcess((ScanView_Mono.EProcess)(ExprUtility.Xor((-2097817526), (-2097817525))));
							scanView_Mono._guideArrowIdleTime = 1913848805;
							((ScanView_Mono)(scanView_Mono)).SetGuidanceNodeVisible((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_photograph_ready"), ((ulong)(0)), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							eTTask = ((ETTask)(((UIAnimationAdapter)(scanView_Mono.u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_CameraShow"), (((byte)(1))) != 0, (0), (((byte)(1))) != 0, (ExprUtility.Multiply((-1691519837), (0))), (ETCancellationToken)(null), (1913848805), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_006c;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 2:
							((ETTask)(eTTask)).GetResult();
							if (!((VGameMonoUIBase)(scanView_Mono)).ActiveSelf)
							{
								break;
							}
							goto IL_00e7;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								((VGameMonoUIBase)(scanView_Mono)).ActiveSelf;
								break;
							}
							IL_00e7:
							num2 = 8;
							continue;
							IL_00f3:
							num2 = 2;
							continue;
							IL_006c:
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
		private struct <RestoreScanAndBackToChat>d__92 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView_Mono <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView_Mono scanView_Mono = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 3 : 2);
					ETTask eTTask = default;
					Phone_Mono phone_Mono2 = default;
					while (true)
					{
						switch (num2)
						{
						case 4:
						{
							((ETTask)(eTTask)).GetResult();
							Phone_Mono phone_Mono = Phone_Mono.Instance;
							if ((object)phone_Mono == null)
							{
								phone_Mono2 = phone_Mono;
								num2 = 5;
							}
							else
							{
								phone_Mono2 = phone_Mono;
								num2 = 1;
							}
							continue;
						}
						case 0:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 1:
							((Phone_Mono)(phone_Mono2)).BackToChatFromScan();
							break;
						default:
							eTTask = ((ETTask)(((ScanView_Mono)(scanView_Mono)).RestoreScanMove())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0081;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0081;
						case 5:
							break;
							IL_0081:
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
		private struct <RestoreScanMove>d__110 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView_Mono <>4__this;

			private TweenerCore<float, float, FloatOptions> <tweener>5__2;

			private TaskAwaiter <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView_Mono CS$<>8__locals10 = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 6 : 2);
					Tweener restoreScanMoveTweener = default;
					TaskAwaiter taskAwaiter = default;
					while (true)
					{
						switch (num2)
						{
						case 7:
							if (((Tween)(restoreScanMoveTweener)).active)
							{
								num2 = 9;
								continue;
							}
							goto IL_0174;
						case 12:
							restoreScanMoveTweener = CS$<>8__locals10._restoreScanMoveTweener;
							if (restoreScanMoveTweener != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0174;
						case 1:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 10:
							if (Mathf.Approximately((CS$<>8__locals10._scanMoveOffset), (1913848805)))
							{
								goto end_IL_0034;
							}
							num2 = 8;
							continue;
						case 3:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							break;
						default:
							num2 = ((num != (1)) ? 12 : 3);
							continue;
						case 2:
							taskAwaiter = <>u__1;
							<>u__1 = default;
							num = (<>1__state = -1);
							goto IL_02f7;
						case 8:
							<tweener>5__2 = ((TweenerCore<float, float, FloatOptions>)(((TweenerCore<float, float, FloatOptions>)(DOTween.To((DOGetter<float>)((DOGetter<float>)(() => CS$<>8__locals10._scanMoveOffset)), (DOSetter<float>)((DOSetter<float>)((float v) =>
							{
								float num4 = default;
																goto __obf_state_1187_default;
								__obf_state_1187_0:
									((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_ScanMove
									{
										Offset = num4
									}));
									((ScanView_Mono)(CS$<>8__locals10)).RefreshScanUVRect();
									return;
								__obf_state_1187_default:
									num4 = ExprUtility.Subtract((v), (CS$<>8__locals10._scanMoveOffset));
									CS$<>8__locals10._scanMoveOffset = v;
									if (Mathf.Approximately((num4), (1913848805)))
									{
										return;
									}
									goto __obf_state_1187_0;


							})), (1913848805), (1908845755)))).SetEase((Ease)(6)))).SetUpdate((((byte)(1))) != 0);
							CS$<>8__locals10._restoreScanMoveTweener = <tweener>5__2;
							taskAwaiter = ((Tween)(<tweener>5__2)).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 11;
								continue;
							}
							break;
						case 11:
							num = (<>1__state = ExprUtility.Xor((-2097817526), (-2097817525)));
							<>u__1 = taskAwaiter;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref taskAwaiter, ref this);
							return;
						case 4:
							taskAwaiter.GetResult();
							if (CS$<>8__locals10._restoreScanMoveTweener == <tweener>5__2)
							{
								num2 = 0;
								continue;
							}
							goto end_IL_0034;
						case 9:
							taskAwaiter = ((Tween)(restoreScanMoveTweener)).AsyncWaitForCompletion().GetAwaiter();
							if (!taskAwaiter.IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_02f7;
						case 0:
							CS$<>8__locals10._scanMoveOffset = 1913848805;
							CS$<>8__locals10._restoreScanMoveTweener = null;
							goto end_IL_0034;
						case 5:
							{
								taskAwaiter.GetResult();
								goto end_IL_0034;
							}
							IL_02f7:
							num2 = 5;
							continue;
							IL_0174:
							num2 = 10;
							continue;
						}
						num2 = 4;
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
					<tweener>5__2 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<tweener>5__2 = null;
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
		private struct <ShowPhotoAsync>d__90 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public ScanView_Mono <>4__this;

			public SyncScanObjectInfo matched;

			private VGame.Core.Pool.PooledObject<List<ETTask>> <__tasks>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				ScanView_Mono scanView_Mono = <>4__this;
				try
				{
					List<ETTask> list = default;
					int num2;
					if (num != 0)
					{
						num2 = 2;
						Image image2 = default;
						Image image3 = default;
						ScanView_Mono scanView_Mono3 = default;
						bool flag = default;
						ScanView_Mono scanView_Mono4 = default;
						int num4 = default;
						while (true)
						{
							ScanView_Mono scanView_Mono2;
							int num3;
							Image image;
							switch (num2)
							{
							case 4:
								if ((UnityEngine.Object)(scanView_Mono._photoTex) != (UnityEngine.Object)(null))
								{
									num2 = 6;
									continue;
								}
								goto IL_0258;
							case 8:
								image2 = image3;
								if ((UnityEngine.Object)(image2) != (UnityEngine.Object)(null))
								{
									num2 = 4;
									continue;
								}
								goto IL_0258;
							case 6:
								scanView_Mono._photoSprite = Sprite.Create((Texture2D)(scanView_Mono._photoTex), (new Rect(1913848805, 1913848805, ((UnityEngine.Texture)(scanView_Mono._photoTex)).width, ((UnityEngine.Texture)(scanView_Mono._photoTex)).height)), (new Vector2(1671585825, 1671585825)));
								((Image)(image2)).sprite = (Sprite)(scanView_Mono._photoSprite);
								goto IL_0258;
							case 3:
								scanView_Mono2 = scanView_Mono3;
								num3 = 1;
								goto IL_0285;
							case 1:
								break;
							default:
								scanView_Mono._photoMatched = matched;
								((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(ExprUtility.Multiply((-1691519837), (0))), (string)("Play_ui_system_photograph_shutter"), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
								flag = scanView_Mono._photoOrientation == (EPhotoOrientation)(0);
								if (!flag)
								{
									scanView_Mono3 = scanView_Mono;
									num2 = 3;
								}
								else
								{
									scanView_Mono3 = scanView_Mono;
									num2 = 5;
								}
								continue;
							case 0:
								image = scanView_Mono.u_ComVerticalPhotoImage;
								goto IL_0295;
							case 7:
								((ScanView_Mono)(scanView_Mono4)).ApplyStatePictureType((ScanView_Mono.EPictureType)(num4));
								((ScanView_Mono)(scanView_Mono)).ApplyStateProcess((ScanView_Mono.EProcess)(2));
								if (flag)
								{
									image = scanView_Mono.u_ComHorizontalPhotoImage;
									goto IL_0295;
								}
								num2 = 0;
								continue;
							case 5:
								{
									scanView_Mono2 = scanView_Mono3;
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_0285;
								}
								IL_0295:
								image3 = image;
								num2 = 8;
								continue;
								IL_0258:
								num2 = 1;
								continue;
								IL_0285:
								num4 = num3;
								scanView_Mono4 = scanView_Mono2;
								num2 = 7;
								continue;
							}
							break;
						}
						<__tasks>5__2 = VGame.Core.Pool.ListPool<ETTask>.Get(out list);
					}
					try
					{
						num2 = ((num != 0) ? 5 : 4);
						ETTask eTTask = default;
						while (true)
						{
							switch (num2)
							{
							case 2:
								num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
								<>u__1 = eTTask;
								((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
								return;
							case 0:
								list.Add(((UIAnimationAdapter)(scanView_Mono.u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_PhotoShow"), (((byte)(1))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0));
								goto IL_0401;
							default:
								if ((UnityEngine.Object)(scanView_Mono.u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
								{
									num2 = 0;
									continue;
								}
								goto IL_0401;
							case 3:
								list.Add(((ScanView_Mono)(scanView_Mono)).RestoreScanMove());
								eTTask = ((ETTask)(ETTaskHelper.WaitAll((List<ETTask>)(list)))).GetAwaiter();
								if (!((ETTask)(eTTask)).IsCompleted)
								{
									num2 = 2;
									continue;
								}
								goto IL_0383;
							case 4:
								eTTask = (ETTask)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0383;
							case 1:
								{
									((ETTask)(eTTask)).GetResult();
									break;
								}
								IL_0401:
								num2 = 3;
								continue;
								IL_0383:
								num2 = 1;
								continue;
							}
							break;
						}
					}
					finally
					{
						num2 = 0;
						while (true)
						{
							switch (num2)
							{
							default:
								if (num < 0)
								{
									goto IL_0459;
								}
								break;
							case 1:
								((IDisposable)<__tasks>5__2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
							break;
							IL_0459:
							num2 = 1;
						}
					}
					num2 = 0;
					while (true)
					{
						switch (num2)
						{
						default:
							<__tasks>5__2 = default;
							if (((VGameMonoUIBase)(scanView_Mono)).ActiveSelf)
							{
								goto IL_04a7;
							}
							break;
						case 1:
							scanView_Mono._photoShowing = (byte)(1) != 0;
							break;
						}
						break;
						IL_04a7:
						num2 = 1;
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

		public const string ResPath = "VGameUI/Phone_New/Prefabs/ScanView_Mono.prefab";

		public const string PkgName = "Phone";

		public const string ResName = "ScanView";

		public UIStateBinder u_ComScan;

		public UIAnimationAdapter u_ComScanViewUIAnimationAdapter;

		public UIStateBinder u_ComProcess;

		public UIStateBinder u_ComGuidanceArrow;

		public RectTransform u_ComScanViewPanelRectTransform;

		public RawImage u_ComRenderimgRawImage;

		public DragCallback u_ComDragBtnDragCallback;

		public RectTransform u_ComScanBtnImage;

		public UIStateBinder u_ComScanBtn;

		public Image u_ComSlider_ProgressImage;

		public TextMeshProUGUI u_ComText_FriendNameTextMeshProUGUI;

		public RectTransform u_ComAlbumTargetRectTransform;

		public UIStateBinder u_ComPictureType;

		public Image u_ComHorizontalPhotoImage;

		public Image u_ComVerticalPhotoImage;

		public UIButton u_ComPhotoCloseUIButton;

		public RectTransform u_ComPanel_StartRectTransform;

		public RectTransform u_ComNode_GudianceRectTransform;

		private const string AnimAppShow = "ScanView_AppShow";

		private const string AnimCameraShow = "ScanView_CameraShow";

		private const string AnimHoldStart = "ScanView_HoldStart";

		private const string SfxPhotographReady = "Play_ui_system_photograph_ready";

		private const string SfxPhotographClick = "Play_ui_system_photograph_click";

		private const string SfxPhotographFocusing = "Play_ui_system_photograph_focusing";

		private const string SfxPhotographShutter = "Play_ui_system_photograph_shutter";

		private const string SfxPhotographRecognitionSuccess = "Play_ui_system_photograph_recognition_success";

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

		private Rect _scanUVRect = new Rect(1913848805, 1913848805, 1908845755, 1908845755);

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

		private bool _hasTargetInFrame;

		private bool _guidanceVisible;

		private float _guideArrowIdleTime = 943836882;

		private bool _playOpenAnim = (byte)(1) != 0;

		private int _holdAnimGen;

		public override void GetDependentRes(List<string> lstRes)
		{
		}

		public void ApplyStateScan(EScan stateEnum)
		{
			((UIStateBinder)(u_ComScan)).ApplyState(((int)stateEnum));
		}

		public void ApplyStateProcess(EProcess stateEnum)
		{
			((UIStateBinder)(u_ComProcess)).ApplyState(((int)stateEnum));
		}

		public void ApplyStateGuidanceArrow(EGuidanceArrow stateEnum)
		{
			((UIStateBinder)(u_ComGuidanceArrow)).ApplyState(((int)stateEnum));
		}

		public void ApplyStateScanBtn(EScanBtn stateEnum)
		{
			((UIStateBinder)(u_ComScanBtn)).ApplyState(((int)stateEnum));
		}

		public void ApplyStatePictureType(EPictureType stateEnum)
		{
			((UIStateBinder)(u_ComPictureType)).ApplyState(((int)stateEnum));
		}

		private void LateUpdate()
		{
			((ScanView_Mono)(this)).OnUpdate();
		}

		public void OnUpdate()
		{
			((ScanView_Mono)(this)).RefreshScanUVRect();
			((ScanView_Mono)(this)).UpdateScanPress();
			((ScanView_Mono)(this)).UpdateTargetAcquireState();
			((ScanView_Mono)(this)).UpdateGuideArrowIdle();
		}

		protected override void UIBind()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((UnityEngine.Events.UnityEvent)(((Button)(u_ComPhotoCloseUIButton)).onClick)).AddListener((UnityAction)(new UnityAction(OnEventEvt_PhotoShowCloseAction)));
					return;
				}
				if ((UnityEngine.Object)(u_ComPhotoCloseUIButton) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void Initialize()
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_SyncScanObject>)(new Action<Evt_SyncScanObject>(OnEvt_SyncScanObject)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ScanObjectRecognizeFailed>)(new Action<Evt_ScanObjectRecognizeFailed>(OnEvt_ScanObjectRecognizeFailed)), (((byte)(0))) != 0);
			((ScanView_Mono)(this)).ApplyStateScan((ScanView_Mono.EScan)(ExprUtility.Multiply((-1691519837), (0))));
			((ScanView_Mono)(this)).CreateScanCamera();
			((ScanView_Mono)(this)).InitScanDragHandler();
			((ScanView_Mono)(this)).InitScanPressHandler();
		}

		protected override void OnDestroy()
		{
			int num = 2;
			EventDispatcherComponent eventDispatcherComponent = default;
			Tweener tweener = default;
			object obj2 = default;
			Scene scene = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 6:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_SyncScanObject>)(new Action<Evt_SyncScanObject>(OnEvt_SyncScanObject)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ScanObjectRecognizeFailed>)(new Action<Evt_ScanObjectRecognizeFailed>(OnEvt_ScanObjectRecognizeFailed)));
					goto IL_00a2;
				case 3:
				{
					Tweener restoreScanMoveTweener = _restoreScanMoveTweener;
					if (restoreScanMoveTweener == null)
					{
						tweener = restoreScanMoveTweener;
						num = 8;
					}
					else
					{
						tweener = restoreScanMoveTweener;
						num = 5;
					}
					break;
				}
				case 0:
					eventDispatcherComponent = (EventDispatcherComponent)obj2;
					if (eventDispatcherComponent != null)
					{
						num = 6;
						break;
					}
					goto IL_00a2;
				case 4:
					obj = ((Entity)(scene)).GetComponent<EventDispatcherComponent>();
					goto IL_00fb;
				case 8:
					num = 1;
					break;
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
						num = 4;
					}
					break;
				}
				case 7:
					obj = null;
					goto IL_00fb;
				case 5:
					((Tween)(tweener)).Kill((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					goto case 8;
				case 1:
					{
						_restoreScanMoveTweener = null;
						((ScanView_Mono)(this)).ResetScanPress((((byte)(0))) != 0);
						_scanObjectList.Clear();
						_sceneScanObjects.Clear();
						_moveLeftMax = 0;
						_moveRightMax = 0;
						_scanMoveOffset = 1913848805;
						_scanLocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						_photoMode = (byte)(0) != 0;
						_photoTag = null;
						_photoOrientation = (EPhotoOrientation)(0);
						_photoShowing = (byte)(0) != 0;
						((ScanView_Mono)(this)).ClearPhotoTexture();
						_hasTargetInFrame = (byte)(0) != 0;
						((ScanView_Mono)(this)).DestroyScanCamera();
						((VGameMonoUIBase)(this)).OnDestroy();
						return;
					}
					IL_00fb:
					obj2 = obj;
					num = 0;
					break;
					IL_00a2:
					num = 3;
					break;
				}
			}
		}

		private void ClearPhotoTexture()
		{
						goto __obf_state_1188_default;
			__obf_state_1188_0:
				UnityEngine.Object.Destroy((UnityEngine.Object)(_photoSprite));
				_photoSprite = null;
				goto IL_004f;
			__obf_state_1188_default:
				if ((UnityEngine.Object)(_photoSprite) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1188_0;
				}
				goto IL_004f;
			__obf_state_1188_2:
				if ((UnityEngine.Object)(_photoTex) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1188_1;
				}
				return;
			__obf_state_1188_1:
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(_photoTex));
					_photoTex = null;
					return;
				}
			IL_004f:
				goto __obf_state_1188_2;


		}

		private void CreateScanCamera()
		{
						goto __obf_state_1189_default;
			__obf_state_1189_default:
				_mainCamera = ((UICameraMgr)(UICameraMgr.Instance)).GetMainCamera();
				if ((UnityEngine.Object)(_mainCamera) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1189_2;
				}
				goto IL_0022;
			__obf_state_1189_2:
				UnityEngine.Debug.LogError(("[ScanView] 主相机不存在，无法进行识物判定"));
				goto IL_0022;
			__obf_state_1189_0:
				{
					((ScanView_Mono)(this)).ShowBlackScan();
					return;
				}
			IL_0022:
				goto __obf_state_1189_0;


		}

		private void DestroyScanCamera()
		{
						goto __obf_state_1190_default;
			__obf_state_1190_default:
				if ((UnityEngine.Object)(u_ComRenderimgRawImage) != (UnityEngine.Object)(null))
				{
					goto __obf_state_1190_2;
				}
				goto IL_0037;
			__obf_state_1190_2:
				((RawImage)(u_ComRenderimgRawImage)).texture = (UnityEngine.Texture)(null);
				goto IL_0037;
			__obf_state_1190_0:
				{
					_scanTexture = null;
					_scanTextureName = null;
					_mainCamera = null;
					return;
				}
			IL_0037:
				goto __obf_state_1190_0;


		}

		private void ApplyScanTexture(string textureName)
		{
			int num = 10;
			Tables tables2 = default;
			cfg.common.Texture texture2 = default;
			Texture2D texture2D = default;
			string text = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					cfg.common.Texture texture = ((TbTexture)(((Tables)(tables2)).TbTexture)).GetByName((string)(textureName));
					if (texture == null)
					{
						texture2 = texture;
						num = 7;
					}
					else
					{
						texture2 = texture;
						num = 14;
					}
					break;
				}
				case 7:
					obj2 = null;
					goto IL_02c1;
				case 15:
					texture2D = ((ALoader)(((LoaderComponent)(ET.Singleton<LoaderComponent>.Instance)).Get((string)("ScanView_Mono"), (((byte)(1))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).Load<Texture2D>((string)(text));
					num = ((UnityEngine.Object)(texture2D) == (UnityEngine.Object)(null) ? 1 : 5);
					break;
				case 12:
					obj2 = null;
					goto IL_02c1;
				case 4:
				{
					Tables tables = CfgManager.tables;
					if (tables == null)
					{
						tables2 = tables;
						num = 12;
					}
					else
					{
						tables2 = tables;
						num = 3;
					}
					break;
				}
				case 11:
					UnityEngine.Debug.LogWarning(("[ScanView] 识物节点未配置展示图(scanTextureName)，识物画面显示黑屏"));
					((ScanView_Mono)(this)).ShowBlackScan();
					return;
				case 14:
					obj2 = ((cfg.common.Texture)(texture2)).Path;
					goto IL_02c1;
				case 6:
					if (_scanTextureName == textureName)
					{
						num = 0;
						break;
					}
					goto IL_00f7;
				default:
					if (!(UnityEngine.Object)(u_ComRenderimgRawImage) == (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					return;
				case 13:
					UnityEngine.Debug.LogError(("[ScanView] 识物展示图未在大图表(TbTexture)中配置 name=" + textureName + "，识物画面显示黑屏"));
					((ScanView_Mono)(this)).ShowBlackScan();
					return;
				case 0:
					((ScanView_Mono)(this)).RefreshScanUVRect();
					return;
				case 8:
					if ((UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_00f7;
				case 9:
					num = ((!string.IsNullOrEmpty(textureName)) ? 8 : 11);
					break;
				case 2:
					text = (string)obj;
					num = ((!string.IsNullOrWhiteSpace(text)) ? 15 : 13);
					break;
				case 1:
				{
					string[] array = new string[5];
					array[0] = "[ScanView] 识物展示图加载失败 name=";
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = textureName;
					array[2] = " path=";
					array[3] = text;
					array[4] = "，识物画面显示黑屏";
					UnityEngine.Debug.LogError((string.Concat(array)));
					((ScanView_Mono)(this)).ShowBlackScan();
					return;
				}
				case 5:
					{
						_scanTexture = texture2D;
						_scanTextureName = textureName;
						((GameObject)(((UnityEngine.Component)(u_ComRenderimgRawImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						((Graphic)(u_ComRenderimgRawImage)).material = (Material)(null);
						((RawImage)(u_ComRenderimgRawImage)).texture = (UnityEngine.Texture)(_scanTexture);
						((ScanView_Mono)(this)).RefreshScanUVRect();
						return;
					}
					IL_02c1:
					obj = obj2;
					num = 2;
					break;
					IL_00f7:
					num = 4;
					break;
				}
			}
		}

		private void ShowBlackScan()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_scanTexture = null;
					_scanTextureName = null;
					if ((UnityEngine.Object)(u_ComRenderimgRawImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((GameObject)(((UnityEngine.Component)(u_ComRenderimgRawImage)).gameObject)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					((Graphic)(u_ComRenderimgRawImage)).material = (Material)(null);
					((RawImage)(u_ComRenderimgRawImage)).texture = (UnityEngine.Texture)(Texture2D.blackTexture);
					((ScanView_Mono)(this)).RefreshScanUVRect();
					return;
				}
				num = 0;
			}
		}

		private void RefreshScanUVRect()
		{
			int num = 9;
			RectTransform rectTransform2 = default;
			ScanView_Mono scanView_Mono2 = default;
			int num6 = default;
			float num4 = default;
			Vector3 vector = default;
			Vector3[] worldCornersCache = default;
			float num2 = default;
			float num5 = default;
			float num3 = default;
			while (true)
			{
				RectTransform rectTransform;
				ScanView_Mono scanView_Mono;
				Vector3[] array;
				switch (num)
				{
				case 0:
					rectTransform = rectTransform2;
					scanView_Mono = scanView_Mono2;
					array = new Vector3[4];
					goto IL_0297;
				case 3:
					num6 += 1;
					goto IL_00eb;
				case 8:
					num4 = vector.x;
					goto IL_008e;
				case 11:
					rectTransform = ((Graphic)(u_ComRenderimgRawImage)).rectTransform;
					scanView_Mono = this;
					array = _worldCornersCache;
					if (array == null)
					{
						worldCornersCache = array;
						scanView_Mono2 = scanView_Mono;
						rectTransform2 = rectTransform;
						num = 0;
						break;
					}
					goto IL_0297;
				case 12:
					if (vector.x < num2)
					{
						num = 1;
						break;
					}
					goto IL_00b0;
				case 5:
					num5 = vector.y;
					goto IL_0261;
				default:
					if ((UnityEngine.Object)(u_ComRenderimgRawImage) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 15;
					break;
				case 7:
					vector = ((Camera)(_mainCamera)).WorldToViewportPoint((_worldCornersCache[num6]));
					if (!(vector.z <= 1913848805))
					{
						num = 12;
						break;
					}
					return;
				case 15:
					if ((UnityEngine.Object)(_mainCamera) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 11;
					break;
				case 1:
					num2 = vector.x;
					goto IL_00b0;
				case 16:
				{
					RectTransform rectTransform3 = rectTransform2;
					scanView_Mono2._worldCornersCache = worldCornersCache;
					((RectTransform)(rectTransform3)).GetWorldCorners((_worldCornersCache));
					num2 = 198212703;
					num3 = 198212703;
					num4 = -1069793968;
					num5 = -1069793968;
					num6 = 0;
					goto IL_00eb;
				}
				case 4:
					if (vector.y < num3)
					{
						num = 2;
						break;
					}
					goto IL_0073;
				case 2:
					num3 = vector.y;
					goto IL_0073;
				case 14:
					if (vector.y > num5)
					{
						num = 5;
						break;
					}
					goto IL_0261;
				case 6:
					if (vector.x > num4)
					{
						num = 8;
						break;
					}
					goto IL_008e;
				case 13:
					num = ((num6 >= 4) ? 10 : 7);
					break;
				case 10:
					{
						_scanViewportRect = new Rect(num2, num3, Mathf.Max((1913848805), (ExprUtility.Subtract((num4), (num2)))), Mathf.Max((1913848805), (num5 - num3)));
						_scanUVRect = ((ScanView_Mono)(this)).ViewportRectToTextureUV((_scanViewportRect));
						((RawImage)(u_ComRenderimgRawImage)).uvRect = (_scanUVRect);
						return;
					}
					IL_00b0:
					num = 6;
					break;
					IL_0297:
					worldCornersCache = array;
					scanView_Mono2 = scanView_Mono;
					rectTransform2 = rectTransform;
					num = 16;
					break;
					IL_0073:
					num = 14;
					break;
					IL_008e:
					num = 4;
					break;
					IL_00eb:
					num = 13;
					break;
					IL_0261:
					num = 3;
					break;
				}
			}
		}

		private unsafe Rect ViewportRectToTextureUV(Rect r)
		{
			int num = 4;
			float num4 = default;
			float num5 = default;
			float num7 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				float num6;
				switch (num)
				{
				case 2:
					if (num4 < num5)
					{
						num = 6;
						break;
					}
					goto IL_012c;
				case 1:
					num5 = num7;
					num2 = 1908845755;
					num3 = 1908845755;
					num = ((!(num4 > num5)) ? 2 : 0);
					break;
				default:
					num4 = (float)((Camera)(_mainCamera)).pixelWidth / (float)Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (((Camera)(_mainCamera)).pixelHeight));
					if ((UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					num6 = num4;
					goto IL_0138;
				case 3:
					num6 = (float)((UnityEngine.Texture)(_scanTexture)).width / (float)Mathf.Max((1), (((UnityEngine.Texture)(_scanTexture)).height));
					goto IL_0138;
				case 0:
					num3 = num5 / num4;
					goto IL_012c;
				case 6:
					num2 = num4 / num5;
					goto IL_012c;
				case 5:
					{
						return new Rect(ExprUtility.Add((1671585825), (ExprUtility.Subtract((((Rect*)((nint)(&r)))->x), (1671585825)) * num2)), 1671585825 + (((Rect*)((nint)(&r)))->y - 1671585825) * num3, ((Rect*)((nint)(&r)))->width * num2, ((Rect*)((nint)(&r)))->height * num3);
					}
					IL_0138:
					num7 = num6;
					num = 1;
					break;
					IL_012c:
					num = 5;
					break;
				}
			}
		}

		private void OnEvt_SyncScanObject(Evt_SyncScanObject evt)
		{
						goto __obf_state_1191_default;
			__obf_state_1191_default:
				_scanObjectList.Clear();
				if (evt.ScanObjects != null)
				{
					goto __obf_state_1191_2;
				}
				goto IL_001a;
			__obf_state_1191_2:
				_scanObjectList.AddRange(evt.ScanObjects);
				goto IL_001a;
			__obf_state_1191_0:
				{
					_moveLeftMax = evt.LeftMax;
					_moveRightMax = evt.RightMax;
					_scanMoveOffset = 1913848805;
					_scanLocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((ScanView_Mono)(this)).CollectSceneScanObjects();
					((ScanView_Mono)(this)).ApplyScanTexture((string)(evt.TextureName));
					return;
				}
			IL_001a:
				goto __obf_state_1191_0;


		}

		private void OnEvt_ScanObjectRecognizeFailed(Evt_ScanObjectRecognizeFailed evt)
		{
			_scanLocked = (byte)(0) != 0;
			((ScanView_Mono)(this)).ResetScanPress((((byte)(0))) != 0);
		}

		private void CollectSceneScanObjects()
		{
			ScanObjectId scanObjectId = default;
			ScanObjectId[] array = default;
			int num2 = default;
			int key = default;
			List<ScanObjectId> value = default;
						goto __obf_state_1192_default;
			__obf_state_1192_4:
				scanObjectId = array[num2];
				if (!(UnityEngine.Object)(scanObjectId) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1192_1;
				}
				goto IL_00c4;
			__obf_state_1192_8:
				if (num2 >= array.Length)
				{
					return;
				}
				goto __obf_state_1192_4;
			__obf_state_1192_1:
				key = ((ScanObjectId)(scanObjectId)).ObjectId;
				if (!_sceneScanObjects.TryGetValue(key, out value))
				{
					goto __obf_state_1192_7;
				}
				goto IL_0058;
			__obf_state_1192_5:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0038;
			__obf_state_1192_6:
				value.Add(scanObjectId);
				goto IL_00c4;
			__obf_state_1192_default:
				_sceneScanObjects.Clear();
				if (_scanObjectList.Count == 0)
				{
					return;
				}
				goto __obf_state_1192_0;
			__obf_state_1192_7:
				value = new List<ScanObjectId>();
				_sceneScanObjects[key] = value;
				goto IL_0058;
			__obf_state_1192_3:
				num2 += 1;
				goto IL_0038;
			__obf_state_1192_0:
				{
					array = UnityEngine.Object.FindObjectsOfType<ScanObjectId>();
					if (array == null)
					{
						return;
					}
					goto __obf_state_1192_5;
				}
			IL_00c4:
				goto __obf_state_1192_3;
			IL_0038:
				goto __obf_state_1192_8;
			IL_0058:
				goto __obf_state_1192_6;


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
			int num = 7;
			int num3 = default;
			SyncScanObjectInfo syncScanObjectInfo = default;
			List<ScanObjectId> value = default;
			ScanObjectId scanObjectId = default;
			int num2 = default;
			float num4 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((num3 >= _scanObjectList.Count) ? 11 : 14);
					break;
				case 14:
					syncScanObjectInfo = _scanObjectList[num3];
					if (_sceneScanObjects.TryGetValue(syncScanObjectInfo.ObjectId, out value) && value != null)
					{
						num = 1;
						break;
					}
					goto IL_0058;
				case 8:
					scanObjectId = value[num2];
					if (!(UnityEngine.Object)(scanObjectId) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_0113;
				case 5:
					matched = syncScanObjectInfo;
					return (byte)(1) != 0;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00ef;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00ef;
				default:
					matched = default;
					if (!(UnityEngine.Object)(_mainCamera) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00fb;
				case 10:
					((ScanView_Mono)(this)).RefreshScanUVRect();
					num4 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).PhoneScanRecognizeRatio;
					num3 = 0;
					goto IL_00c4;
				case 3:
					if (((ScanView_Mono)(this)).GetColliderInViewRatio((ScanObjectId)(scanObjectId)) >= num4)
					{
						num = 5;
						break;
					}
					goto IL_0113;
				case 0:
					return (byte)(0) != 0;
				case 4:
					if (_scanObjectList.Count != 0)
					{
						num = 10;
						break;
					}
					goto IL_00fb;
				case 12:
					num3 += 1;
					goto IL_00c4;
				case 9:
					if (num2 < value.Count)
					{
						num = 8;
						break;
					}
					goto IL_0058;
				case 13:
					if (((GameObject)(((UnityEngine.Component)(scanObjectId)).gameObject)).activeInHierarchy)
					{
						num = 3;
						break;
					}
					goto IL_0113;
				case 11:
					{
						return (byte)(0) != 0;
					}
					IL_0113:
					num = 6;
					break;
					IL_00c4:
					num = 2;
					break;
					IL_0058:
					num = 12;
					break;
					IL_00fb:
					num = 0;
					break;
					IL_00ef:
					num = 9;
					break;
				}
			}
		}

		private unsafe float GetColliderInViewRatio(ScanObjectId scanObj)
		{
			int num = 7;
			float y = default;
			Vector3 vector = default;
			Vector3 vector3 = default;
			Vector3 vector2 = default;
			int num6 = default;
			int num5 = default;
			int num7 = default;
			int num3 = default;
			BoxCollider boxCollider = default;
			Collider collider = default;
			Vector3 vector5 = default;
			float x = default;
			Transform transform = default;
			object obj = default;
			Vector3 vector8 = default;
			Vector3 vector6 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				object obj2;
				Vector3 vector4;
				switch (num)
				{
				case 5:
					y = vector.y - vector3.y + ExprUtility.Multiply((vector2.y), (num6)) / (float)num5;
					num7 = 0;
					goto IL_00c0;
				case 1:
					if (num3 <= 0)
					{
						return 1913848805;
					}
					num = 3;
					break;
				case 4:
					num5 = Mathf.Max((1), (3));
					boxCollider = collider as BoxCollider;
					if (!(UnityEngine.Object)(boxCollider) != (UnityEngine.Object)(null))
					{
						obj2 = null;
						goto IL_048d;
					}
					num = 6;
					break;
				case 14:
				{
					float z = ExprUtility.Add((ExprUtility.Subtract((vector.z), (vector3.z))), (ExprUtility.Divide((ExprUtility.Multiply((vector2.z), (num7))), (num5))));
					vector5 = new Vector3(x, y, z);
					if (!(UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
					{
						vector4 = vector5;
						goto IL_049b;
					}
					num = 21;
					break;
				}
				case 18:
					transform = (Transform)obj;
					num = ((!(UnityEngine.Object)(boxCollider) != (UnityEngine.Object)(null)) ? 9 : 8);
					break;
				case 2:
					num6 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_019e;
				case 10:
					num = ((num6 > num5) ? 16 : 5);
					break;
				case 6:
					obj2 = ((UnityEngine.Component)(boxCollider)).transform;
					goto IL_048d;
				case 0:
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00c0;
				case 19:
				{
					Vector3 vector7 = vector8;
					num3 += 1;
					vector6 = ((Camera)(_mainCamera)).WorldToViewportPoint((vector7));
					if (vector6.z > 1913848805)
					{
						num = 17;
						break;
					}
					goto IL_020c;
				}
				case 17:
					if (((Rect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _scanViewportRect)))->Contains((new Vector2(vector6.x, vector6.y))))
					{
						num = 15;
						break;
					}
					goto IL_020c;
				case 20:
					num = ((num4 <= num5) ? 11 : 1);
					break;
				case 8:
					vector = ((BoxCollider)(boxCollider)).center;
					vector2 = ((BoxCollider)(boxCollider)).size;
					goto IL_0429;
				case 12:
					vector3 = (vector2) * (1671585825);
					num2 = 0;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0200;
				case 21:
					vector4 = ((Transform)(transform)).TransformPoint((vector5));
					goto IL_049b;
				case 16:
					num4 += 1;
					goto IL_0200;
				case 13:
					num = ((num7 > num5) ? 2 : 14);
					break;
				default:
					collider = ((ScanObjectId)(scanObj)).CachedCollider;
					if (!(UnityEngine.Object)(collider) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return 1913848805;
				case 11:
					x = ExprUtility.Add((ExprUtility.Subtract((vector.x), (vector3.x))), (ExprUtility.Divide((vector2.x * (float)num4), (num5))));
					num6 = 0;
					goto IL_019e;
				case 15:
					num2 += 1;
					goto IL_020c;
				case 9:
				{
					Bounds bounds = ((Collider)(collider)).bounds;
					vector = ((Bounds*)((nint)(&bounds)))->center;
					vector2 = ((Bounds*)((nint)(&bounds)))->size;
					goto IL_0429;
				}
				case 3:
					{
						return ExprUtility.Divide((num2), (num3));
					}
					IL_019e:
					num = 10;
					break;
					IL_0200:
					num = 20;
					break;
					IL_0429:
					num = 12;
					break;
					IL_048d:
					obj = obj2;
					num = 18;
					break;
					IL_00c0:
					num = 13;
					break;
					IL_049b:
					vector8 = vector4;
					num = 19;
					break;
					IL_020c:
					num = 0;
					break;
				}
			}
		}

		private void DoScanRecognize()
		{
			((ETTask)(((ScanView_Mono)(this)).DoScanRecognizeAsync())).Coroutine();
		}

		[AsyncStateMachine(typeof(<DoScanRecognizeAsync>d__89))]
		private unsafe ETTask DoScanRecognizeAsync()
		{
			<DoScanRecognizeAsync>d__89 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<ShowPhotoAsync>d__90))]
		private unsafe ETTask ShowPhotoAsync(SyncScanObjectInfo matched)
		{
			<ShowPhotoAsync>d__90 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.matched = matched;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PhotoClickCloseAsync>d__91))]
		private unsafe ETTask PhotoClickCloseAsync()
		{
			<PhotoClickCloseAsync>d__91 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RestoreScanAndBackToChat>d__92))]
		private unsafe ETTask RestoreScanAndBackToChat()
		{
			<RestoreScanAndBackToChat>d__92 obj = default;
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
			((ScanView_Mono)(this)).ClearPhotoTexture();
			_scanLocked = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((ScanView_Mono)(this)).ResetScanPress((((byte)(0))) != 0);
			((ScanView_Mono)(this)).BeginScanShow();
		}

		public void EnterScanMode(bool playOpenAnim = true)
		{
			_photoMode = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_photoTag = null;
			_photoOrientation = (EPhotoOrientation)(0);
			_photoShowing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			_playOpenAnim = playOpenAnim;
			_scanLocked = (byte)(0) != 0;
			((ScanView_Mono)(this)).ResetScanPress((((byte)(0))) != 0);
			((ScanView_Mono)(this)).BeginScanShow();
		}

		private unsafe Texture2D CapturePhoto(string tag, bool saveToCache = true)
		{
			int num;
			if (saveToCache)
			{
				num = 9;
				goto IL_0009;
			}
			goto IL_0325;
			IL_0325:
			num = 3;
			goto IL_0009;
			IL_0009:
			UnityEngine.Texture texture = default;
			Texture2D texture2D3 = default;
			int num3 = default;
			int num8 = default;
			int num6 = default;
			int num7 = default;
			int num4 = default;
			int num2 = default;
			int num5 = default;
			int num11 = default;
			while (true)
			{
				int num9;
				Texture2D texture2D2;
				int num10;
				switch (num)
				{
				case 4:
					num9 = ((UnityEngine.Texture)(_scanTexture)).height;
					goto IL_03a0;
				case 6:
					texture = texture2D3;
					((ScanView_Mono)(this)).RefreshScanUVRect();
					num = ((UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null) ? 11 : 7);
					continue;
				case 10:
					num3 = num8;
					num6 = 0;
					num7 = 0;
					num4 = num2;
					num5 = num3;
					if (_photoOrientation == (EPhotoOrientation)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						continue;
					}
					goto IL_02ad;
				case 1:
					num2 = num11;
					num = ((UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null) ? 4 : 12);
					continue;
				case 2:
				{
					Rect scanUVRect = _scanUVRect;
					float num12 = Mathf.Clamp01((((Rect*)((nint)(&scanUVRect)))->xMin));
					float num13 = Mathf.Clamp01((((Rect*)((nint)(&scanUVRect)))->yMin));
					float num14 = Mathf.Clamp01((((Rect*)((nint)(&scanUVRect)))->xMax));
					float num15 = Mathf.Clamp01((((Rect*)((nint)(&scanUVRect)))->yMax));
					num6 = Mathf.Clamp((Mathf.RoundToInt((num12 * (float)num2))), (0), (Mathf.Max((ExprUtility.Multiply((-1691519837), (0))), (num2 - (1)))));
					num7 = Mathf.Clamp((Mathf.RoundToInt((ExprUtility.Multiply((num13), (num3))))), (ExprUtility.Multiply((-1691519837), (0))), (Mathf.Max((0), (num3 - (1)))));
					num4 = Mathf.Clamp((Mathf.RoundToInt(((num14 - num12) * (float)num2))), (1), (ExprUtility.Subtract((num2), (num6))));
					num5 = Mathf.Clamp((Mathf.RoundToInt(((num15 - num13) * (float)num3))), (1), (num3 - num7));
					goto IL_02ad;
				}
				case 5:
					texture2D2 = Texture2D.blackTexture;
					goto IL_0384;
				case 11:
					num10 = ((UnityEngine.Texture)(_scanTexture)).width;
					goto IL_0392;
				case 12:
					num9 = Mathf.Max((ExprUtility.Xor((-2097817526), (-2097817525))), (Screen.height));
					goto IL_03a0;
				case 7:
					num10 = Mathf.Max((1), (Screen.width));
					goto IL_0392;
				case 3:
					if ((UnityEngine.Object)(_scanTexture) != (UnityEngine.Object)(null))
					{
						texture2D2 = _scanTexture;
						goto IL_0384;
					}
					num = 5;
					continue;
				case 8:
					UnityEngine.Debug.LogError(("[识物拍照] 拍照 tag 为空，无法保存"));
					return null;
				case 0:
					{
						Texture2D texture2D = null;
						RenderTexture renderTexture = null;
						RenderTexture renderTexture2 = RenderTexture.active;
						try
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									renderTexture = RenderTexture.GetTemporary((num2), (num3), (0), (RenderTextureFormat)(0), (RenderTextureReadWrite)(0));
									Graphics.Blit((UnityEngine.Texture)(texture), (RenderTexture)(renderTexture));
									RenderTexture.active = (RenderTexture)(renderTexture);
									texture2D = new Texture2D(num4, num5, (TextureFormat)(4), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
									((Texture2D)(texture2D)).ReadPixels((new Rect(num6, num7, num4, num5)), (0), (ExprUtility.Multiply((-1691519837), (0))));
									((Texture2D)(texture2D)).Apply();
									if (saveToCache)
									{
										num = 1;
										break;
									}
									goto IL_04cf;
								case 1:
								{
									byte[] array = ((Texture2D)(texture2D)).EncodeToPNG();
									PhoneScanPhotoCache.Save((string)(tag), (array));
									goto IL_04cf;
								}
								case 0:
									{
										return texture2D;
									}
									IL_04cf:
									num = 0;
									break;
								}
							}
						}
						catch (Exception ex)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									UnityEngine.Object.Destroy((UnityEngine.Object)(texture2D));
									goto IL_0510;
								default:
								{
									Exception arg = ex;
									UnityEngine.Debug.LogError(($"[识物拍照] 截图失败 tag={tag} err={arg}"));
									if ((UnityEngine.Object)(texture2D) != (UnityEngine.Object)(null))
									{
										num = 0;
										break;
									}
									goto IL_0510;
								}
								case 2:
									{
										return null;
									}
									IL_0510:
									num = 2;
									break;
								}
							}
						}
						finally
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									RenderTexture.active = (RenderTexture)(renderTexture2);
									if ((UnityEngine.Object)(renderTexture) != (UnityEngine.Object)(null))
									{
										goto IL_0593;
									}
									break;
								case 0:
									RenderTexture.ReleaseTemporary((RenderTexture)(renderTexture));
									break;
								}
								break;
								IL_0593:
								num = 0;
							}
						}
					}
					IL_03a0:
					num8 = num9;
					num = 10;
					continue;
					IL_02ad:
					num = 0;
					continue;
					IL_0392:
					num11 = num10;
					num = 1;
					continue;
					IL_0384:
					texture2D3 = texture2D2;
					num = 6;
					continue;
				}
				if (!string.IsNullOrEmpty(tag))
				{
					break;
				}
				num = 8;
			}
			goto IL_0325;
		}

		private void InitScanPressHandler()
		{
			EventTrigger eventTrigger = default;
			GameObject gameObject = default;
						goto __obf_state_1193_default;
			__obf_state_1193_default:
				if (!(UnityEngine.Object)(u_ComScanBtn) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1193_2;
				}
				return;
			__obf_state_1193_0:
				eventTrigger = ((GameObject)(gameObject)).AddComponent<EventTrigger>();
				goto IL_0087;
			__obf_state_1193_2:
				gameObject = ((UnityEngine.Component)(u_ComScanBtn)).gameObject;
				eventTrigger = ((GameObject)(gameObject)).GetComponent<EventTrigger>();
				if ((UnityEngine.Object)(eventTrigger) == (UnityEngine.Object)(null))
				{
					goto __obf_state_1193_0;
				}
				goto IL_0087;
			__obf_state_1193_1:
				{
					((EventTrigger)(eventTrigger)).triggers.Clear();
					((ScanView_Mono)(this)).AddScanPressTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(2), (UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(OnScanBtnPointerDown)));
					((ScanView_Mono)(this)).AddScanPressTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(3), (UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(OnScanBtnPointerUp)));
					((ScanView_Mono)(this)).AddScanPressTrigger((EventTrigger)(eventTrigger), (EventTriggerType)(ExprUtility.Xor((-2097817526), (-2097817525))), (UnityAction<BaseEventData>)(new UnityAction<BaseEventData>(OnScanBtnPointerUp)));
					((ScanView_Mono)(this)).ResetScanPress((((byte)(0))) != 0);
					return;
				}
			IL_0087:
				goto __obf_state_1193_1;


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
			int num = 5;
			SyncScanObjectInfo syncScanObjectInfo = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((Image)(u_ComSlider_ProgressImage)).fillAmount = (_scanPressProgress);
					goto IL_009f;
				case 2:
					num = ((!((ScanView_Mono)(this)).TryRecognizeScanObject(out syncScanObjectInfo)) ? 1 : 4);
					break;
				case 1:
					((ScanView_Mono)(this)).ResetScanPress((((byte)(0))) != 0);
					return;
				default:
					((ScanView_Mono)(this)).NotifyGuideArrowOperate();
					if (_scanLocked)
					{
						return;
					}
					num = 2;
					break;
				case 4:
					_scanPressFallback = (byte)(0) != 0;
					_isScanPressing = (byte)(1) != 0;
					_scanPressTriggered = (byte)(0) != 0;
					if ((UnityEngine.Object)(u_ComSlider_ProgressImage) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_009f;
				case 0:
					{
						((ScanView_Mono)(this)).ApplyStateScanBtn((ScanView_Mono.EScanBtn)(1));
						((ScanView_Mono)(this)).ApplyStateScan((ScanView_Mono.EScan)(3));
						((ETTask)(((ScanView_Mono)(this)).PlayHoldStartChain())).Coroutine();
						return;
					}
					IL_009f:
					num = 0;
					break;
				}
			}
		}

		private void OnScanBtnPointerUp(BaseEventData eventData)
		{
						goto __obf_state_1194_default;
			__obf_state_1194_default:
				if (_scanPressTriggered)
				{
					return;
				}
				goto __obf_state_1194_0;
			__obf_state_1194_0:
				{
					bool isScanPressing = _isScanPressing;
					((ScanView_Mono)(this)).ResetScanPress((((byte)(1))) != 0);
					if (isScanPressing)
					{
						goto __obf_state_1194_2;
					}
					return;
				}
			__obf_state_1194_2:
				((ScanView_Mono)(this)).PlayHoldCancel();
				return;


		}

		private void UpdateScanPress()
		{
			int num = 1;
			ScanView_Mono scanView_Mono2 = default;
			float num2 = default;
			ScanView_Mono scanView_Mono = default;
			float scanPressProgress = default;
			while (true)
			{
				ScanView_Mono scanView_Mono3;
				float num3;
				switch (num)
				{
				case 3:
					if (_scanPressProgress >= 1908845755)
					{
						num = 10;
						continue;
					}
					return;
				case 13:
					if (!_scanPressFallback)
					{
						return;
					}
					num = 4;
					continue;
				case 4:
					_scanPressProgress = Mathf.Max((1913848805), (_scanPressProgress - ExprUtility.Divide((Time.deltaTime), (1671585825))));
					if ((UnityEngine.Object)(u_ComSlider_ProgressImage) != (UnityEngine.Object)(null))
					{
						num = 5;
						continue;
					}
					goto IL_00f3;
				case 5:
					((Image)(u_ComSlider_ProgressImage)).fillAmount = (_scanPressProgress);
					goto IL_00f3;
				case 12:
					_scanPressFallback = (byte)(0) != 0;
					return;
				case 10:
					_scanPressTriggered = (byte)(1) != 0;
					((ScanView_Mono)(this)).DoScanRecognize();
					return;
				case 11:
					scanView_Mono3 = scanView_Mono2;
					num3 = Mathf.Clamp01((_scanPressProgress + Time.deltaTime / num2));
					break;
				case 0:
					if (!(_scanPressProgress <= 1913848805))
					{
						return;
					}
					num = 12;
					continue;
				case 8:
					scanView_Mono3 = scanView_Mono2;
					num3 = 1908845755;
					break;
				case 6:
					num2 = Mathf.Max((1913848805), (ExprUtility.Divide((((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).PhoneScanPressTime), (474423589))));
					if (!(num2 > 1913848805))
					{
						scanView_Mono2 = this;
						num = 8;
					}
					else
					{
						scanView_Mono2 = this;
						num = 11;
					}
					continue;
				default:
					if (_scanPressTriggered)
					{
						return;
					}
					num = 2;
					continue;
				case 9:
					((Image)(u_ComSlider_ProgressImage)).fillAmount = (_scanPressProgress);
					goto IL_0073;
				case 2:
					num = (_isScanPressing ? 6 : 13);
					continue;
				case 7:
					{
						scanView_Mono._scanPressProgress = scanPressProgress;
						if ((UnityEngine.Object)(u_ComSlider_ProgressImage) != (UnityEngine.Object)(null))
						{
							num = 9;
							continue;
						}
						goto IL_0073;
					}
					IL_0073:
					num = 3;
					continue;
					IL_00f3:
					num = 0;
					continue;
				}
				scanPressProgress = num3;
				scanView_Mono = scanView_Mono3;
				num = 7;
			}
		}

		private void ResetScanPress(bool playFallback = false)
		{
			int num = 6;
			ScanView_Mono scanView_Mono3 = default;
			ScanView_Mono scanView_Mono = default;
			int scanPressFallback = default;
			while (true)
			{
				ScanView_Mono scanView_Mono4;
				int num2;
				ScanView_Mono scanView_Mono2;
				switch (num)
				{
				case 5:
					scanView_Mono4 = scanView_Mono3;
					num2 = 0;
					goto IL_015e;
				case 4:
					((Image)(u_ComSlider_ProgressImage)).fillAmount = (1913848805);
					goto IL_0069;
				case 0:
					scanView_Mono4 = scanView_Mono3;
					num2 = ((_scanPressProgress > 1913848805) ? 1 : 0);
					goto IL_015e;
				default:
					_isScanPressing = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_scanPressTriggered = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					_holdAnimGen = ExprUtility.Add((_holdAnimGen), (ExprUtility.Xor((-2097817526), (-2097817525))));
					scanView_Mono2 = this;
					if (playFallback)
					{
						scanView_Mono3 = scanView_Mono2;
						num = 7;
						break;
					}
					goto IL_0152;
				case 3:
					_scanPressProgress = 1913848805;
					if ((UnityEngine.Object)(u_ComSlider_ProgressImage) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_0069;
				case 7:
					scanView_Mono2 = scanView_Mono3;
					if (((VGameMonoUIBase)(this)).ActiveSelf)
					{
						scanView_Mono3 = scanView_Mono2;
						num = 0;
						break;
					}
					goto IL_0152;
				case 2:
					scanView_Mono._scanPressFallback = (byte)scanPressFallback != 0;
					if (!_scanPressFallback)
					{
						num = 3;
						break;
					}
					goto IL_0069;
				case 1:
					{
						((ScanView_Mono)(this)).ApplyStateScanBtn((ScanView_Mono.EScanBtn)(0));
						((ScanView_Mono)(this)).RefreshScanState();
						return;
					}
					IL_0069:
					num = 1;
					break;
					IL_015e:
					scanPressFallback = num2;
					scanView_Mono = scanView_Mono4;
					num = 2;
					break;
					IL_0152:
					scanView_Mono3 = scanView_Mono2;
					num = 5;
					break;
				}
			}
		}

		private void InitScanDragHandler()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(u_ComDragBtnDragCallback) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((DragCallback)(u_ComDragBtnDragCallback)).SetOnDrag((Action<PointerEventData>)(new Action<PointerEventData>(OnScanDrag)));
					return;
				}
				num = 0;
			}
		}

		private void OnScanDrag(PointerEventData eventData)
		{
			float x = default;
						goto __obf_state_1195_default;
			__obf_state_1195_2:
				x = ((PointerEventData)(eventData)).delta.x;
				if (!Mathf.Approximately((x), (1913848805)))
				{
					goto __obf_state_1195_0;
				}
				return;
			__obf_state_1195_0:
				((ScanView_Mono)(this)).MoveScan((x));
				return;
			__obf_state_1195_default:
				((ScanView_Mono)(this)).NotifyGuideArrowOperate();
				if (_scanLocked)
				{
					return;
				}
				goto __obf_state_1195_2;


		}

		private void MoveScan(float deltaX)
		{
			int num = 1;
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
				case 0:
					_scanMoveOffset = num2;
					((EventDispatcherComponent)(YIUIComponent.EventDispatcher)).FireEvent((new Evt_ScanMove
					{
						Offset = num3
					}));
					((ScanView_Mono)(this)).RefreshScanUVRect();
					((ScanView_Mono)(this)).RefreshScanState();
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<RestoreScanMove>d__110))]
		public unsafe ETTask RestoreScanMove()
		{
			<RestoreScanMove>d__110 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private unsafe void RefreshScanState()
		{
			int num = 0;
			ScanView_Mono scanView_Mono3 = default;
			SyncScanObjectInfo syncScanObjectInfo = default;
			ScanView_Mono scanView_Mono = default;
			int num2 = default;
			while (true)
			{
				ScanView_Mono scanView_Mono2;
				int num3;
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(u_ComScanBtn) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 3;
					break;
				case 1:
					scanView_Mono2 = scanView_Mono3;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0090;
				case 3:
					if (!((ScanView_Mono)(this)).TryRecognizeScanObject(out syncScanObjectInfo))
					{
						scanView_Mono3 = this;
						num = 1;
					}
					else
					{
						scanView_Mono3 = this;
						num = 4;
					}
					break;
				case 4:
					scanView_Mono2 = scanView_Mono3;
					num3 = 2;
					goto IL_0090;
				case 2:
					{
						((ScanView_Mono)(scanView_Mono)).ApplyStateScan((ScanView_Mono.EScan)(num2));
						return;
					}
					IL_0090:
					num2 = num3;
					scanView_Mono = scanView_Mono2;
					num = 2;
					break;
				}
			}
		}

		private void BeginScanShow()
		{
			_hasTargetInFrame = (byte)(0) != 0;
			_guideArrowIdleTime = 943836882;
			_guidanceVisible = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((ScanView_Mono)(this)).ApplyStateGuidanceArrow((ScanView_Mono.EGuidanceArrow)(ExprUtility.Multiply((-1691519837), (0))));
			((ETTask)(((ScanView_Mono)(this)).PlayScanShowAnimation())).Coroutine();
		}

		private void SetGuidanceNodeVisible(bool visible)
		{
			int num = 1;
			ScanView_Mono scanView_Mono3 = default;
			ScanView_Mono scanView_Mono = default;
			int num2 = default;
			while (true)
			{
				ScanView_Mono scanView_Mono2;
				int num3;
				switch (num)
				{
				case 3:
					scanView_Mono2 = scanView_Mono3;
					num3 = 0;
					goto IL_0079;
				case 4:
					_guidanceVisible = visible;
					if (!visible)
					{
						scanView_Mono3 = this;
						num = 3;
					}
					else
					{
						scanView_Mono3 = this;
						num = 0;
					}
					break;
				case 0:
					scanView_Mono2 = scanView_Mono3;
					num3 = 1;
					goto IL_0079;
				default:
					if (_guidanceVisible != visible)
					{
						num = 4;
						break;
					}
					return;
				case 2:
					{
						((ScanView_Mono)(scanView_Mono)).ApplyStateGuidanceArrow((ScanView_Mono.EGuidanceArrow)(num2));
						return;
					}
					IL_0079:
					num2 = num3;
					scanView_Mono = scanView_Mono2;
					num = 2;
					break;
				}
			}
		}

		private void NotifyGuideArrowOperate()
		{
			int num = 0;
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
				case 1:
					_guideArrowIdleTime = 1913848805;
					((ScanView_Mono)(this)).SetGuidanceNodeVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void UpdateGuideArrowIdle()
		{
			int num = 9;
			while (true)
			{
				switch (num)
				{
				case 2:
					((ScanView_Mono)(this)).SetGuidanceNodeVisible((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 5:
					num = ((!_hasTargetInFrame) ? 1 : 2);
					break;
				case 7:
					num = ((!_scanLocked) ? 5 : 4);
					break;
				case 0:
					num = ((!_isScanPressing) ? 7 : 3);
					break;
				case 3:
					_guideArrowIdleTime = 1913848805;
					((ScanView_Mono)(this)).SetGuidanceNodeVisible((((byte)(0))) != 0);
					return;
				case 6:
					((ScanView_Mono)(this)).SetGuidanceNodeVisible((((byte)(1))) != 0);
					return;
				default:
					if (_guideArrowIdleTime < 1913848805)
					{
						return;
					}
					num = 0;
					break;
				case 8:
				{
					_guideArrowIdleTime += Time.deltaTime;
					float num2 = Mathf.Max((1913848805), ((float)((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).PhoneScanWaitGuideTime / 474423589));
					if (_guideArrowIdleTime >= num2)
					{
						num = 6;
						break;
					}
					return;
				}
				case 4:
					((ScanView_Mono)(this)).SetGuidanceNodeVisible((((byte)(0))) != 0);
					return;
				case 1:
					if (!_guidanceVisible)
					{
						num = 8;
						break;
					}
					return;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayScanShowAnimation>d__120))]
		private unsafe ETTask PlayScanShowAnimation()
		{
			<PlayScanShowAnimation>d__120 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<PlayHoldStartChain>d__122))]
		private unsafe ETTask PlayHoldStartChain()
		{
			<PlayHoldStartChain>d__122 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void PlayHoldCancel()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ETTask)(((UIAnimationAdapter)(u_ComScanViewUIAnimationAdapter)).Play((string)("ScanView_HoldCancel"), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				}
				if ((UnityEngine.Object)(u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private unsafe void UpdateTargetAcquireState()
		{
			int num = 11;
			UIAnimationAdapter uIAnimationAdapter3 = default;
			object obj = default;
			ScanView_Mono scanView_Mono2 = default;
			bool flag = default;
			SyncScanObjectInfo syncScanObjectInfo = default;
			UIAnimationAdapter uIAnimationAdapter2 = default;
			ScanView_Mono scanView_Mono = default;
			int num2 = default;
			while (true)
			{
				ScanView_Mono scanView_Mono3;
				int num3;
				UIAnimationAdapter uIAnimationAdapter;
				string text;
				switch (num)
				{
				case 3:
					((ETTask)(((UIAnimationAdapter)(uIAnimationAdapter3)).Play((string)(obj), (((byte)(0))) != 0, (0), (((byte)(0))) != 0, (0), (ETCancellationToken)(null), (1913848805), (((byte)(0))) != 0))).Coroutine();
					return;
				case 0:
					scanView_Mono3 = scanView_Mono2;
					num3 = 2;
					goto IL_0256;
				case 5:
					flag = ((ScanView_Mono)(this)).TryRecognizeScanObject(out syncScanObjectInfo);
					if (flag == _hasTargetInFrame)
					{
						return;
					}
					num = 7;
					break;
				case 2:
					if ((UnityEngine.Object)(u_ComScanViewUIAnimationAdapter) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					return;
				case 1:
					if (!flag)
					{
						scanView_Mono2 = this;
						num = 4;
					}
					else
					{
						scanView_Mono2 = this;
						num = 0;
					}
					break;
				case 12:
					((VGameAudioManager)(VGameAudioManager.Instance)).Play((SoundType)(0), (string)("Play_ui_system_photograph_focusing"), ((ulong)ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0, (null), (-1), (-1), (GameObject)(null), (string)(null), (((byte)(1))) != 0);
					goto IL_01eb;
				case 13:
				{
					UIAnimationAdapter uIAnimationAdapter4 = u_ComScanViewUIAnimationAdapter;
					if (!flag)
					{
						uIAnimationAdapter2 = uIAnimationAdapter4;
						num = 8;
					}
					else
					{
						uIAnimationAdapter2 = uIAnimationAdapter4;
						num = 10;
					}
					break;
				}
				case 4:
					scanView_Mono3 = scanView_Mono2;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0256;
				default:
					if (((VGameMonoUIBase)(this)).ActiveSelf)
					{
						num = 6;
						break;
					}
					return;
				case 6:
					if (_scanLocked)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					_hasTargetInFrame = flag;
					if (!_isScanPressing)
					{
						num = 1;
						break;
					}
					goto IL_0121;
				case 9:
					((ScanView_Mono)(scanView_Mono)).ApplyStateScan((ScanView_Mono.EScan)(num2));
					goto IL_0121;
				case 8:
					uIAnimationAdapter = uIAnimationAdapter2;
					text = "ScanView_TargetLost";
					goto IL_027f;
				case 10:
					{
						uIAnimationAdapter = uIAnimationAdapter2;
						text = "ScanView_TargetAcquire";
						goto IL_027f;
					}
					IL_027f:
					obj = text;
					uIAnimationAdapter3 = uIAnimationAdapter;
					num = 3;
					break;
					IL_0121:
					if (flag)
					{
						num = 12;
						break;
					}
					goto IL_01eb;
					IL_0256:
					num2 = num3;
					scanView_Mono = scanView_Mono3;
					num = 9;
					break;
					IL_01eb:
					num = 2;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<PlayCloseAndHide>d__125))]
		public unsafe ETTask PlayCloseAndHide()
		{
			<PlayCloseAndHide>d__125 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void OnEventEvt_PhotoShowCloseAction()
		{
			int num = 0;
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
				case 1:
					_photoShowing = (byte)(0) != 0;
					((ETTask)(((ScanView_Mono)(this)).PhotoClickCloseAsync())).Coroutine();
					return;
				}
				num = 1;
			}
		}
	}
}
