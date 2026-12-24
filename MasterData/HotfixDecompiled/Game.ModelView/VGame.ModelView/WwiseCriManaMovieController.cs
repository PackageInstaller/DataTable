namespace VGame.ModelView
{
	[AddComponentMenu("YIUI/WwiseCriManaMovieController")]
	public class WwiseCriManaMovieController : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <DoEndLoopAsync>d__97 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public WwiseCriManaMovieController <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseCriManaMovieController wwiseCriManaMovieController = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 1 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							eTTask = ((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SeekToSeconds((wwiseCriManaMovieController._endLoopSeconds)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_010b;
						case 0:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							num2 = 4;
							continue;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_010b;
						case 4:
							{
								((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Resume((((byte)(0))) != 0);
								break;
							}
							IL_010b:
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
		private struct <LoadVideo>d__53 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public WwiseCriManaMovieController <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseCriManaMovieController wwiseCriManaMovieController = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 3 : 4);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							if (!((ETTask<bool>)(eTTask)).GetResult())
							{
								break;
							}
							num2 = 0;
							continue;
						default:
							if ((UnityEngine.Object)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 1:
							((WwiseCriManaMovieController)(wwiseCriManaMovieController)).ClearEndLoop();
							((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Stop();
							((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).player)).StopForSeek();
							eTTask = ((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).WaitWhileStatus((Player.Status)(0), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_0070;
						case 4:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0070;
						case 5:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							{
								((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).player)).SetDecryptionKey((((VideoManager)(VideoManager.Instance)).GetVideoSecretKey((string)(wwiseCriManaMovieController.videoRelativePath))));
								((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).player)).SetFile((CriFsBinder)(null), (string)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetVideoPath()), (Player.SetMode)(0));
								((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).player)).PrepareForRendering();
								break;
							}
							IL_0070:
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
		private struct <RePlay>d__54 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public WwiseCriManaMovieController <>4__this;

			public bool withAudio;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseCriManaMovieController wwiseCriManaMovieController = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 3 : 8);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_016c;
						default:
							eTTask = ((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SeekToFrame((0)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_016c;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							((WwiseCriManaMovieController)(wwiseCriManaMovieController)).ResumeVideoSound((((byte)(1))) != 0);
							goto IL_00ed;
						case 4:
							num2 = ((((HashSet<ulong>)(wwiseCriManaMovieController._sndInstances)).Count > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 5);
							continue;
						case 7:
							num2 = (((ETTask<bool>)(eTTask)).GetResult() ? 9 : 1);
							continue;
						case 9:
							((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).Play();
							if (withAudio)
							{
								num2 = 4;
								continue;
							}
							goto IL_00ed;
						case 1:
							flag = (byte)(0) != 0;
							break;
						case 5:
							((WwiseCriManaMovieController)(wwiseCriManaMovieController)).PlayVideoSound((-1));
							goto IL_00ed;
						case 2:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_00ed:
							num2 = 2;
							continue;
							IL_016c:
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
		private struct <Rewind>d__62 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public WwiseCriManaMovieController <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseCriManaMovieController wwiseCriManaMovieController = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 3);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							((WwiseCriManaMovieController)(wwiseCriManaMovieController)).StopVideoSound();
							eTTask = ((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SeekToFrame((ExprUtility.Multiply((-1691519837), (0)))))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							goto IL_0111;
						case 2:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0111;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0111:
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
		private struct <SeekToFrame>d__66 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public WwiseCriManaMovieController <>4__this;

			public int targetFrame;

			private CoroutineLock <seekLock>5__2;

			private bool <reuseAudio>5__3;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseCriManaMovieController wwiseCriManaMovieController = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask<CoroutineLock> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							if ((uint)(num - ExprUtility.Xor((-2097817526), (-2097817525))) > (uint)(1))
							{
								num2 = 4;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask<CoroutineLock>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00a8;
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<CoroutineLock>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
						{
							CoroutineLock coroutineLock = ((ETTask<CoroutineLock>)(eTTask)).GetResult();
							<seekLock>5__2 = coroutineLock;
							break;
						}
						case 4:
							{
								eTTask = ((ETTask<CoroutineLock>)(((CoroutineLockComponent)(ET.Singleton<CoroutineLockComponent>.Instance)).Wait((10), (((UnityEngine.Object)(wwiseCriManaMovieController)).GetInstanceID()), (0), (string)("SeekToFrame"), (507)))).GetAwaiter();
								if (!((ETTask<CoroutineLock>)(eTTask)).IsCompleted)
								{
									num2 = 3;
									continue;
								}
								goto IL_00a8;
							}
							IL_00a8:
							num2 = 1;
							continue;
						}
						break;
					}
					try
					{
						num2 = 3;
						ETTask<bool> eTTask2 = default;
						while (true)
						{
							switch (num2)
							{
							case 10:
								((WwiseCriManaMovieController)(wwiseCriManaMovieController)).PlayVideoSound((targetFrame));
								goto IL_0321;
							case 1:
								num = (<>1__state = 1);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 13:
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							case 8:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0279;
							case 2:
								((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Pause((((byte)(0))) != 0);
								eTTask2 = ((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).WaitWhileStatus((Player.Status)(5), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 15;
									continue;
								}
								goto IL_0201;
							case 4:
								eTTask2 = (ETTask<bool>)<>u__1;
								<>u__1 = null;
								num = (<>1__state = -1);
								goto IL_0201;
							case 14:
							{
								uint num3 = ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetTotalDurationFrames();
								targetFrame = (int)Math.Clamp(targetFrame, 0, num3);
								<reuseAudio>5__3 = ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SeekVideoSound((targetFrame));
								((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).player)).StopForSeek();
								eTTask2 = ((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).WaitWhileStatus((Player.Status)(ExprUtility.Multiply((-1691519837), (0))), (((byte)(0))) != 0))).GetAwaiter();
								if (!((ETTask<bool>)(eTTask2)).IsCompleted)
								{
									num2 = 1;
									continue;
								}
								goto IL_0279;
							}
							case 11:
								num2 = (((ETTask<bool>)(eTTask2)).GetResult() ? 9 : 6);
								continue;
							case 16:
								num2 = ((num != 2) ? 17 : 4);
								continue;
							case 0:
								flag = (byte)(1) != 0;
								break;
							case 12:
								if (targetFrame != 0)
								{
									num2 = 10;
									continue;
								}
								goto IL_0321;
							case 6:
								flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
								break;
							case 9:
								((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).player)).SetSeekPosition((targetFrame));
								((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).Play();
								if (!<reuseAudio>5__3)
								{
									num2 = 12;
									continue;
								}
								goto IL_0321;
							default:
								num2 = ((num != (1)) ? 16 : 8);
								continue;
							case 17:
								num2 = ((!((WwiseCriManaMovieController)(wwiseCriManaMovieController)).CanPlay()) ? 13 : 5);
								continue;
							case 5:
								num2 = ((targetFrame == ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetCurrentTimeFrame()) ? 0 : 14);
								continue;
							case 15:
								num = (<>1__state = 2);
								<>u__1 = eTTask2;
								((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask2)), ref this);
								return;
							case 7:
								{
									flag = ((ETTask<bool>)(eTTask2)).GetResult();
									break;
								}
								IL_0321:
								num2 = 2;
								continue;
								IL_0201:
								num2 = 7;
								continue;
								IL_0279:
								num2 = 11;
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
									num2 = 1;
									continue;
								}
								break;
							case 2:
								((IDisposable)<seekLock>5__2).Dispose();
								break;
							case 1:
								if (<seekLock>5__2 != null)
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
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<seekLock>5__2 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
				<seekLock>5__2 = null;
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
		private struct <SeekToProgress>d__67 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public WwiseCriManaMovieController <>4__this;

			public float progress;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseCriManaMovieController wwiseCriManaMovieController = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 3 : 2);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0114;
						default:
						{
							uint num3 = ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetTotalDurationFrames();
							int num4 = (int)ExprUtility.Multiply((progress), (num3));
							eTTask = ((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SeekToFrame((num4)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_0114;
						}
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 1:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_0114:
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
		private struct <SeekToSeconds>d__65 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public WwiseCriManaMovieController <>4__this;

			public double targetSeconds;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseCriManaMovieController wwiseCriManaMovieController = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					double num3 = default;
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 5:
							targetSeconds = ExprUtility.Add((num3), (targetSeconds));
							goto IL_005d;
						case 6:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							num2 = (((WwiseCriManaMovieController)(wwiseCriManaMovieController)).CanPlay() ? 7 : 2);
							continue;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01bf;
						case 2:
							flag = (byte)(0) != 0;
							break;
						case 1:
						{
							targetSeconds = Math.Clamp(targetSeconds, 1124146265, num3);
							int num4 = (int)(targetSeconds / num3 * (double)((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetTotalDurationFrames());
							eTTask = ((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SeekToFrame((num4)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01bf;
						}
						case 7:
							num3 = ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetTotalDurationSeconds();
							if (targetSeconds < 1124146265)
							{
								num2 = 5;
								continue;
							}
							goto IL_005d;
						case 3:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_005d:
							num2 = 1;
							continue;
							IL_01bf:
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
		private struct <WaitWhileStatus>d__93 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public WwiseCriManaMovieController <>4__this;

			public Player.Status status;

			public bool logicNegation;

			private float <startTime>5__2;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				WwiseCriManaMovieController wwiseCriManaMovieController = <>4__this;
				bool flag;
				try
				{
					int num2 = ((num != 0) ? 5 : 3);
					bool flag2 = default;
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 2:
							flag = (byte)(1) != 0;
							break;
						case 11:
							ET.Game.AddSingleton<TimerComponent>();
							goto IL_030d;
						case 8:
							flag2 = ((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).player)).status == status;
							if (logicNegation)
							{
								num2 = 10;
								continue;
							}
							goto IL_00dd;
						default:
							flag2 = ((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).player)).status == status;
							if (logicNegation)
							{
								num2 = 1;
								continue;
							}
							goto IL_02a2;
						case 0:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitFrameAsync((ETCancellationToken)(null)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_01f5;
						case 10:
							flag2 = (flag2 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							goto IL_00dd;
						case 4:
							((ETTask)(eTTask)).GetResult();
							if (Time.realtimeSinceStartup - <startTime>5__2 > -1492999995)
							{
								num2 = 9;
								continue;
							}
							goto IL_0284;
						case 12:
							if (ET.Singleton<TimerComponent>.Instance == null)
							{
								num2 = 11;
								continue;
							}
							goto IL_030d;
						case 3:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f5;
						case 9:
							Log.Error((string)(ZString.Format((string)("等待status:{1} 超时 url: {0}"), (string)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).GetVideoPath()), (string)(status.ToString()))));
							flag = (byte)(0) != 0;
							break;
						case 1:
							flag2 = (flag2 ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
							goto IL_02a2;
						case 13:
							<startTime>5__2 = Time.realtimeSinceStartup;
							goto IL_0284;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 7:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0284:
							num2 = 8;
							continue;
							IL_01f5:
							num2 = 4;
							continue;
							IL_00dd:
							num2 = ((!flag2) ? 0 : 7);
							continue;
							IL_02a2:
							num2 = ((!flag2) ? 12 : 2);
							continue;
							IL_030d:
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

		public string videoRelativePath;

		public bool VideoLoop;

		public bool AutoPlay = (byte)(1) != 0;

		public bool AutoWwise = (byte)(1) != 0;

		[SerializeField]
		private int wwiseID;

		public bool LoopWithVideo = (byte)(1) != 0;

		[HideInInspector]
		public bool VisibleWhenReady = (byte)(1) != 0;

		private CriManaMovieMaterial _movieController;

		private RawImage _rawImage;

		private readonly HashSet<ulong> _sndInstances = new HashSet<ulong>();

		private bool _inited;

		private bool _muted;

		private Action<CriManaMovieMaterial, Player.Status> _videoEvent;

		public const float MAX_WAIT_STATUS_TIME = 2f;

		private RenderTexture _tempRT;

		private double _endLoopSeconds;

		private ulong _moduleId = (ulong)130000;

		public bool LogPlayProgress = (byte)(1) != 0;

		private const float LogPlayProgressInterval = 5f;

		private float _nextLogPlayProgressTime;

		private int _cachedVideoTotalMs;

		private float _cachedVideoFps;

		private static readonly int SkipLinearToSRGBPropId = Shader.PropertyToID((string)("_SkipLinearToSRGB"));

		private const string SkipLinearToSRGBKeyword = "CRI_SKIP_LINEAR_TO_SRGB";

		private bool _skipLinearToSRGB;

		private Material _appliedMaterial;

		private static readonly int TransparencyPropId = Shader.PropertyToID((string)("_Transparency"));

		public int WwiseID
		{
			get
			{
				int num = 7;
				object obj2 = default;
				TbVideoAudio tbVideoAudio2 = default;
				TbVideoAudio tbVideoAudio3 = default;
				object path = default;
				CVideoAudio cVideoAudio = default;
				while (true)
				{
					TbVideoAudio tbVideoAudio;
					object obj;
					switch (num)
					{
					case 6:
					{
						TbVideoAudio tbVideoAudio4 = ((Tables)(CfgManager.tables)).TbVideoAudio;
						string text = videoRelativePath;
						if (text == null)
						{
							obj2 = text;
							tbVideoAudio2 = tbVideoAudio4;
							num = 4;
						}
						else
						{
							obj2 = text;
							tbVideoAudio2 = tbVideoAudio4;
							num = 1;
						}
						break;
					}
					case 2:
						return ExprUtility.Multiply((-1691519837), (0));
					case 5:
						return wwiseID;
					case 4:
						tbVideoAudio = tbVideoAudio2;
						obj = null;
						goto IL_00e5;
					default:
						num = ((!AutoWwise) ? 5 : 6);
						break;
					case 0:
					{
						CVideoAudio cVideoAudio2 = ((TbVideoAudio)(tbVideoAudio3)).GetOrDefault((string)(System.IO.Path.ChangeExtension((string)path, null)));
						if (cVideoAudio2 == null)
						{
							cVideoAudio = cVideoAudio2;
							num = 2;
						}
						else
						{
							cVideoAudio = cVideoAudio2;
							num = 3;
						}
						break;
					}
					case 1:
						tbVideoAudio = tbVideoAudio2;
						obj = ((string)obj2).Replace((char)(92), (char)47);
						goto IL_00e5;
					case 3:
						{
							return ((CVideoAudio)(cVideoAudio)).SoundID;
						}
						IL_00e5:
						path = obj;
						tbVideoAudio3 = tbVideoAudio;
						num = 0;
						break;
					}
				}
			}
			set
			{
				wwiseID = value;
			}
		}

		public CriManaMovieMaterial movieController
		{
			get
			{
				int num = 5;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(_movieController) == (UnityEngine.Object)(null))
						{
							num = 0;
							break;
						}
						goto IL_0058;
					case 1:
						_movieController = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<CriManaMovieControllerForUI>();
						goto IL_0058;
					case 0:
						_movieController = ((UnityEngine.Component)(this)).GetComponent<CriManaMovieMaterial>();
						if ((UnityEngine.Object)(_movieController) == (UnityEngine.Object)(null))
						{
							num = 2;
							break;
						}
						goto IL_0058;
					case 3:
						_movieController = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<CriManaMovieMaterial>();
						goto IL_0058;
					case 2:
						num = (((WwiseCriManaMovieController)(this)).IsForUI() ? 1 : 3);
						break;
					case 4:
						{
							return _movieController;
						}
						IL_0058:
						num = 4;
						break;
					}
				}
			}
		}

		public RawImage rawImage
		{
			get
			{
				CriManaMovieControllerForUI criManaMovieControllerForUI = default;
								goto __obf_state_1069_default;
				__obf_state_1069_4:
					((WwiseCriManaMovieController)(this)).rawImage = (RawImage)(((UnityEngine.Component)(this)).GetComponent<RawImage>());
					goto IL_005b;
				__obf_state_1069_2:
					if ((UnityEngine.Object)(_rawImage) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1069_4;
					}
					goto IL_005b;
				__obf_state_1069_default:
					if ((UnityEngine.Object)(_rawImage) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1069_0;
					}
					goto IL_005b;
				__obf_state_1069_3:
					((WwiseCriManaMovieController)(this)).rawImage = (RawImage)(criManaMovieControllerForUI.target as RawImage);
					goto IL_00c9;
				__obf_state_1069_0:
					criManaMovieControllerForUI = ((WwiseCriManaMovieController)(this)).movieController as CriManaMovieControllerForUI;
					if ((UnityEngine.Object)(criManaMovieControllerForUI) != (UnityEngine.Object)(null))
					{
						goto __obf_state_1069_3;
					}
					goto IL_00c9;
				__obf_state_1069_1:
					{
						return _rawImage;
					}
				IL_005b:
					goto __obf_state_1069_1;
				IL_00c9:
					goto __obf_state_1069_2;


			}
			set
			{
				int num = 0;
				CriManaMovieControllerForUI criManaMovieControllerForUI = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Graphic)(criManaMovieControllerForUI.target)).material = (Material)(((CriManaMovieMaterialBase)(criManaMovieControllerForUI)).material);
						return;
					case 2:
						criManaMovieControllerForUI.target = value;
						if ((UnityEngine.Object)(criManaMovieControllerForUI.target) != (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						return;
					}
					_rawImage = value;
					criManaMovieControllerForUI = ((WwiseCriManaMovieController)(this)).movieController as CriManaMovieControllerForUI;
					if ((UnityEngine.Object)(criManaMovieControllerForUI) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					return;
				}
			}
		}

		public bool IsEndLoopEnabled => ((_endLoopSeconds == 1124146265) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

		public ulong ModuleId
		{
			get
			{
				return _moduleId;
			}
			set
			{
				_moduleId = value;
			}
		}

		public bool IsMuted => _muted;

		private void Update()
		{
			int num = 6;
			float num2 = default;
			int num3 = default;
			int num4 = default;
			CriManaMovieMaterial criManaMovieMaterial = default;
			while (true)
			{
				int num5;
				switch (num)
				{
				case 14:
					_cachedVideoFps = num2;
					goto IL_008d;
				case 9:
					num5 = (int)((float)((WwiseCriManaMovieController)(this)).GetTotalDurationFrames() / num2 * 474423589);
					goto IL_01f8;
				case 13:
					_nextLogPlayProgressTime = 1913848805;
					return;
				case 2:
					num3 = num4;
					if (num3 > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 12;
						break;
					}
					goto IL_00af;
				default:
					criManaMovieMaterial = ((WwiseCriManaMovieController)(this)).movieController;
					if ((UnityEngine.Object)(criManaMovieMaterial) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_0098;
				case 1:
					((WwiseCriManaMovieController)(this)).ApplyMaterialProperties();
					goto IL_0098;
				case 4:
					num5 = 0;
					goto IL_01f8;
				case 10:
					num2 = ((WwiseCriManaMovieController)(this)).GetFramerate();
					if (num2 > 1913848805)
					{
						num = 14;
						break;
					}
					goto IL_008d;
				case 7:
					num = ((num2 > 1913848805) ? 9 : 4);
					break;
				case 3:
					num = ((!LogPlayProgress) ? 13 : 8);
					break;
				case 5:
					if ((UnityEngine.Object)(((CriManaMovieMaterialBase)(criManaMovieMaterial)).material) != (UnityEngine.Object)(_appliedMaterial))
					{
						num = 1;
						break;
					}
					goto IL_0098;
				case 12:
					_cachedVideoTotalMs = num3;
					goto IL_00af;
				case 11:
					if (((WwiseCriManaMovieController)(this)).CanPlay())
					{
						num = 10;
						break;
					}
					goto IL_00af;
				case 8:
					if (!(Time.unscaledTime < _nextLogPlayProgressTime))
					{
						num = 0;
						break;
					}
					return;
				case 0:
					{
						_nextLogPlayProgressTime = ExprUtility.Add((Time.unscaledTime), (-2146324607));
						((WwiseCriManaMovieController)(this)).LogPlayProgressNow((((byte)(0))) != 0);
						return;
					}
					IL_0098:
					num = 11;
					break;
					IL_008d:
					num = 7;
					break;
					IL_00af:
					num = 3;
					break;
					IL_01f8:
					num4 = num5;
					num = 2;
					break;
				}
			}
		}

		private unsafe void LogPlayProgressNow(bool isVideoEnd)
		{
			int num = 6;
			VGameSndInstance vGameSndInstance = default;
			IReadOnlyList<VGameSndInstance> readOnlyList = default;
			int num3 = default;
			bool flag = default;
			VGameAudioManager vGameAudioManager = default;
			int num4 = default;
			int num2 = default;
			int cachedVideoTotalMs = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					vGameSndInstance = readOnlyList[num3];
					if (vGameSndInstance != null)
					{
						num = 1;
						break;
					}
					goto IL_011d;
				case 13:
					flag = (byte)(1) != 0;
					((VGameAudioManager)(vGameAudioManager)).GetSourcePlayPosition((VGameSndInstance)(vGameSndInstance), out *(int*)((UIntPtr)(&num4)), (((byte)(1))) != 0);
					Log.Info((string)(ZString.Format((string)("[WwiseCriManaMovieController] video={0}/{1}ms, audio={2}/{3}ms, instanceId={4}, event={5}"), (num2), (cachedVideoTotalMs), (num4), (((VGameSndInstance)(vGameSndInstance)).totalDuration), (((VGameSndInstance)(vGameSndInstance)).instanceID), (string)(((VGameSndInstance)(vGameSndInstance)).cachedEvtName))));
					goto IL_011d;
				case 10:
					Log.Info((string)(ZString.Format((string)("[WwiseCriManaMovieController] video={0}/{1}ms, audio=none"), (num2), (cachedVideoTotalMs))));
					return;
				case 14:
					if (num3 >= readOnlyList.Count)
					{
						if (flag)
						{
							return;
						}
						num = 3;
					}
					else
					{
						num = 7;
					}
					break;
				case 5:
					cachedVideoTotalMs = _cachedVideoTotalMs;
					if (isVideoEnd)
					{
						num = 12;
						break;
					}
					goto IL_004f;
				case 1:
					if (((VGameSndInstance)(vGameSndInstance)).IsValid)
					{
						num = 0;
						break;
					}
					goto IL_011d;
				case 3:
					Log.Info((string)(ZString.Format((string)("[WwiseCriManaMovieController] video={0}/{1}ms, audio=none"), (num2), (cachedVideoTotalMs))));
					return;
				case 8:
					readOnlyList = ((VGameAudioManager)(vGameAudioManager)).AliveInstances;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num3 = 0;
					goto IL_01ff;
				default:
					num2 = 0;
					if (_cachedVideoFps > 1913848805)
					{
						num = 9;
						break;
					}
					goto IL_0058;
				case 11:
					if (((HashSet<ulong>)(_sndInstances)).Count != 0)
					{
						num = 8;
						break;
					}
					goto IL_0229;
				case 0:
					if (((HashSet<ulong>)(_sndInstances)).Contains((((VGameSndInstance)(vGameSndInstance)).instanceID)))
					{
						num = 13;
						break;
					}
					goto IL_011d;
				case 2:
					vGameAudioManager = VGameAudioManager.Instance;
					if (vGameAudioManager != null)
					{
						num = 11;
						break;
					}
					goto IL_0229;
				case 4:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_01ff;
				case 12:
					if (cachedVideoTotalMs > 0)
					{
						num2 = cachedVideoTotalMs;
					}
					goto IL_004f;
				case 9:
					{
						num2 = (int)((float)((WwiseCriManaMovieController)(this)).GetCurrentTimeFrame() / _cachedVideoFps * 474423589);
						goto IL_0058;
					}
					IL_004f:
					num = 2;
					break;
					IL_0229:
					num = 10;
					break;
					IL_011d:
					num = 4;
					break;
					IL_0058:
					num = 5;
					break;
					IL_01ff:
					num = 14;
					break;
				}
			}
		}

		private void Awake()
		{
			((WwiseCriManaMovieController)(this)).Init();
		}

		public void Init()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_inited)
					{
						return;
					}
					break;
				case 0:
				{
					_inited = (byte)(1) != 0;
					((WwiseCriManaMovieController)(this)).movieController.playOnStart = (byte)(0) != 0;
					((CriManaMovieMaterial)(((WwiseCriManaMovieController)(this)).movieController)).loop = (((byte)(0))) != 0;
					((WwiseCriManaMovieController)(this)).movieController.restartOnEnable = (byte)(0) != 0;
					((CriManaMovieMaterial)(((WwiseCriManaMovieController)(this)).movieController)).audioBaseConcatenation = (((byte)(1))) != 0;
					((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).maxFrameDrop = (CriManaMovieMaterialBase.MaxFrameDrop)(2);
					((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).SetAudioTrack((Player.AudioTrack)(0));
					Player player = ((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player;
					player.statusChangeCallback = (Player.StatusChangeCallback)Delegate.Combine(player.statusChangeCallback, new Player.StatusChangeCallback(OnVideoEvent));
					((WwiseCriManaMovieController)(this)).SetVideoVisible((((byte)(0))) != 0);
					return;
				}
				}
				num = 0;
			}
		}

		private void OnDestroy()
		{
			_inited = (byte)(0) != 0;
			_videoEvent = null;
		}

		public void SetVideoVisible(bool visible)
		{
			int num = 1;
			RawImage rawImage3 = default;
			Color color2 = default;
			RawImage rawImage = default;
			Color color = default;
			while (true)
			{
				RawImage rawImage4;
				Color color3;
				switch (num)
				{
				default:
					if (!(UnityEngine.Object)(((WwiseCriManaMovieController)(this)).rawImage) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					return;
				case 0:
					rawImage4 = rawImage3;
					color3 = new Color(color2.r, color2.g, color2.b, 1908845755);
					goto IL_00c9;
				case 3:
					rawImage4 = rawImage3;
					color3 = new Color(color2.r, color2.g, color2.b, 1913848805);
					goto IL_00c9;
				case 2:
				{
					color2 = ((Graphic)(((WwiseCriManaMovieController)(this)).rawImage)).color;
					RawImage rawImage2 = ((WwiseCriManaMovieController)(this)).rawImage;
					if (!visible)
					{
						rawImage3 = rawImage2;
						num = 3;
					}
					else
					{
						rawImage3 = rawImage2;
						num = 0;
					}
					break;
				}
				case 4:
					{
						((Graphic)(rawImage)).color = (color);
						return;
					}
					IL_00c9:
					color = color3;
					rawImage = rawImage4;
					num = 4;
					break;
				}
			}
		}

		public bool SetSkipLinearToSRGB(bool skip)
		{
			_skipLinearToSRGB = skip;
			return ((WwiseCriManaMovieController)(this)).ApplyMaterialProperties();
		}

		public bool ApplyMaterialProperties()
		{
			int num = 1;
			Material material4 = default;
			int num3 = default;
			float num4 = default;
			Material material3 = default;
			int num2 = default;
			Material material = default;
			CriManaMovieMaterial criManaMovieMaterial = default;
			while (true)
			{
				Material material5;
				int num5;
				float num6;
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					((Material)(material4)).SetFloat((num3), (num4));
					num = (_skipLinearToSRGB ? 4 : 9);
					break;
				case 2:
					material5 = material3;
					num5 = num2;
					num6 = 1913848805;
					goto IL_01c0;
				case 12:
				{
					Material material2 = material;
					int skipLinearToSRGBPropId = SkipLinearToSRGBPropId;
					if (!_skipLinearToSRGB)
					{
						num2 = skipLinearToSRGBPropId;
						material3 = material2;
						num = 2;
					}
					else
					{
						num2 = skipLinearToSRGBPropId;
						material3 = material2;
						num = 11;
					}
					break;
				}
				case 6:
					((CriManaMovieMaterialBase)(criManaMovieMaterial)).CreateMaterial();
					goto IL_004d;
				case 8:
					return (byte)(0) != 0;
				case 11:
					material5 = material3;
					num5 = num2;
					num6 = 1908845755;
					goto IL_01c0;
				case 9:
					((Material)(material)).DisableKeyword((string)("CRI_SKIP_LINEAR_TO_SRGB"));
					goto IL_00eb;
				case 0:
					material = ((CriManaMovieMaterialBase)(criManaMovieMaterial)).material;
					num = ((!(UnityEngine.Object)(material) == (UnityEngine.Object)(null)) ? 12 : 5);
					break;
				case 10:
					if ((UnityEngine.Object)(((CriManaMovieMaterialBase)(criManaMovieMaterial)).material) == (UnityEngine.Object)(null))
					{
						num = 6;
						break;
					}
					goto IL_004d;
				default:
					criManaMovieMaterial = ((WwiseCriManaMovieController)(this)).movieController;
					num = ((!(UnityEngine.Object)(criManaMovieMaterial) == (UnityEngine.Object)(null)) ? 10 : 8);
					break;
				case 4:
					((Material)(material)).EnableKeyword((string)("CRI_SKIP_LINEAR_TO_SRGB"));
					goto IL_00eb;
				case 7:
					{
						_appliedMaterial = material;
						return (byte)(1) != 0;
					}
					IL_01c0:
					num4 = num6;
					num3 = num5;
					material4 = material5;
					num = 3;
					break;
					IL_00eb:
					num = 7;
					break;
					IL_004d:
					num = 0;
					break;
				}
			}
		}

		public bool SetVideoAlpha(float alpha)
		{
			int num = 1;
			CriManaMovieMaterial criManaMovieMaterial = default;
			Material material = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 0:
					obj = ((CriManaMovieMaterialBase)(criManaMovieMaterial)).material;
					goto IL_009f;
				case 2:
					material = (Material)obj2;
					num = ((!(UnityEngine.Object)(material) == (UnityEngine.Object)(null)) ? 3 : 4);
					continue;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					obj = null;
					goto IL_009f;
				case 3:
					{
						((Material)(material)).SetFloat((TransparencyPropId), (1908845755 - Mathf.Clamp01((alpha))));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_009f:
					obj2 = obj;
					num = 2;
					continue;
				}
				CriManaMovieMaterial criManaMovieMaterial2 = ((WwiseCriManaMovieController)(this)).movieController;
				if ((object)criManaMovieMaterial2 == null)
				{
					criManaMovieMaterial = criManaMovieMaterial2;
					num = 5;
				}
				else
				{
					criManaMovieMaterial = criManaMovieMaterial2;
					num = 0;
				}
			}
		}

		public bool TryGetVideoAlpha(out float alpha)
		{
			int num = 2;
			Material material = default;
			object obj2 = default;
			CriManaMovieMaterial criManaMovieMaterial = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 1:
					material = (Material)obj2;
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
					{
						num = 0;
						continue;
					}
					goto IL_0058;
				case 0:
					if (((Material)(material)).HasFloat((TransparencyPropId)))
					{
						num = 4;
						continue;
					}
					goto IL_0058;
				case 6:
					obj = null;
					goto IL_00bd;
				case 5:
					obj = ((CriManaMovieMaterialBase)(criManaMovieMaterial)).material;
					goto IL_00bd;
				case 4:
					{
						alpha = 1908845755 - Mathf.Clamp01((((Material)(material)).GetFloat((TransparencyPropId))));
						return (byte)(1) != 0;
					}
					IL_00bd:
					obj2 = obj;
					num = 1;
					continue;
					IL_0058:
					num = 3;
					continue;
				}
				alpha = 1908845755;
				CriManaMovieMaterial criManaMovieMaterial2 = ((WwiseCriManaMovieController)(this)).movieController;
				if ((object)criManaMovieMaterial2 == null)
				{
					criManaMovieMaterial = criManaMovieMaterial2;
					num = 6;
				}
				else
				{
					criManaMovieMaterial = criManaMovieMaterial2;
					num = 5;
				}
			}
		}

		public void ResetVideoAlpha()
		{
			((WwiseCriManaMovieController)(this)).SetVideoAlpha((1908845755));
		}

		public void RegisterVideoEventCallback(Action<CriManaMovieMaterial, Player.Status> callback)
		{
			_videoEvent = (Action<CriManaMovieMaterial, Player.Status>)Delegate.Remove(_videoEvent, callback);
			_videoEvent = (Action<CriManaMovieMaterial, Player.Status>)Delegate.Combine(_videoEvent, callback);
		}

		public void UnRegisterVideoEventCallback(Action<CriManaMovieMaterial, Player.Status> callback)
		{
			_videoEvent = (Action<CriManaMovieMaterial, Player.Status>)Delegate.Remove(_videoEvent, callback);
		}

		[AsyncStateMachine(typeof(<LoadVideo>d__53))]
		public unsafe ETTask LoadVideo()
		{
			<LoadVideo>d__53 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseCriManaMovieController.<LoadVideo>d__53*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<RePlay>d__54))]
		public unsafe ETTask<bool> RePlay(bool withAudio = true)
		{
			<RePlay>d__54 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.withAudio = withAudio;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseCriManaMovieController.<RePlay>d__54*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Play()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).Play();
					num = ((((HashSet<ulong>)(_sndInstances)).Count <= 0) ? 1 : 2);
					break;
				case 2:
					((WwiseCriManaMovieController)(this)).ResumeVideoSound((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				case 1:
					((WwiseCriManaMovieController)(this)).PlayVideoSound((-1));
					return;
				}
			}
		}

		public void Pause(bool operateMusic = true)
		{
			((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).Pause((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((WwiseCriManaMovieController)(this)).PauseVideoSound(((operateMusic ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Resume(bool operateMusic = true)
		{
			((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).Pause((((byte)(0))) != 0);
			((WwiseCriManaMovieController)(this)).ResumeVideoSound(((operateMusic ? ((byte)1) : ((byte)0))) != 0);
		}

		public void SetMute(bool mute)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_muted == mute)
					{
						return;
					}
					break;
				case 1:
					_muted = mute;
					((WwiseCriManaMovieController)(this)).ApplyMuteVolume();
					return;
				}
				num = 1;
			}
		}

		private unsafe void ApplyMuteVolume()
		{
			int num = 1;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num3 = ((!_muted) ? 1908845755 : 1913848805);
					num = 0;
					break;
				default:
					if (((HashSet<ulong>)(_sndInstances)).Count != 0)
					{
						num = 2;
						break;
					}
					return;
				case 0:
				{
					float num2 = num3;
					HashSet<ulong>.Enumerator enumerator = _sndInstances.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							ulong num4 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->Current;
							((VGameAudioManager)(VGameAudioManager.Instance)).SetVolume((num4), (num2), ((ulong)-1));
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
		}

		[AsyncStateMachine(typeof(<Rewind>d__62))]
		public unsafe ETTask<bool> Rewind()
		{
			<Rewind>d__62 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseCriManaMovieController.<Rewind>d__62*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Stop()
		{
			((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).SetSeekPosition((0));
			((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).Stop();
			((WwiseCriManaMovieController)(this)).StopVideoSound();
		}

		public void SetPlaybackRate(float rate)
		{
			((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).SetSpeed((rate));
		}

		[AsyncStateMachine(typeof(<SeekToSeconds>d__65))]
		public unsafe ETTask<bool> SeekToSeconds(double targetSeconds)
		{
			<SeekToSeconds>d__65 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.targetSeconds = targetSeconds;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseCriManaMovieController.<SeekToSeconds>d__65*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SeekToFrame>d__66))]
		public unsafe ETTask<bool> SeekToFrame(int targetFrame)
		{
			<SeekToFrame>d__66 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.targetFrame = targetFrame;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseCriManaMovieController.<SeekToFrame>d__66*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SeekToProgress>d__67))]
		public unsafe ETTask<bool> SeekToProgress(float progress)
		{
			<SeekToProgress>d__67 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.progress = progress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseCriManaMovieController.<SeekToProgress>d__67*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void SkipForward(float seconds)
		{
		}

		public void SkipBackward(float seconds)
		{
		}

		private void PlayVideoSound(int seekToFrame = -1)
		{
			int num = 3;
			MovieInfo movieInfo = default;
			int num2 = default;
			float num3 = default;
			object obj2 = default;
			CriManaMovieMaterial criManaMovieMaterial = default;
			Player player2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 10:
					if (movieInfo.framerateD != 0)
					{
						num = 11;
						break;
					}
					goto IL_00ec;
				default:
					num2 = -1;
					if (seekToFrame >= 0)
					{
						num = 6;
						break;
					}
					goto IL_00ec;
				case 9:
					num2 = (int)ExprUtility.Multiply(((float)seekToFrame / num3), (474423589));
					goto IL_00ec;
				case 12:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((((WwiseCriManaMovieController)(this)).WwiseID), (HashSet<ulong>)(_sndInstances), (_moduleId), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (num2));
					if (seekToFrame < 0)
					{
						num = 5;
						break;
					}
					goto IL_0193;
				case 0:
					movieInfo = (MovieInfo)obj2;
					if (movieInfo != null)
					{
						num = 10;
						break;
					}
					goto IL_00ec;
				case 11:
					num3 = ExprUtility.Divide((movieInfo.framerateN), (movieInfo.framerateD));
					if (num3 > 1913848805)
					{
						num = 9;
						break;
					}
					goto IL_00ec;
				case 6:
				{
					CriManaMovieMaterial criManaMovieMaterial2 = ((WwiseCriManaMovieController)(this)).movieController;
					if ((object)criManaMovieMaterial2 == null)
					{
						criManaMovieMaterial = criManaMovieMaterial2;
						num = 1;
					}
					else
					{
						criManaMovieMaterial = criManaMovieMaterial2;
						num = 7;
					}
					break;
				}
				case 4:
					obj = ((Player)(player2)).movieInfo;
					goto IL_01ee;
				case 2:
					obj = null;
					goto IL_01ee;
				case 1:
					obj = null;
					goto IL_01ee;
				case 5:
					((WwiseCriManaMovieController)(this)).TriggerVideoMusic((((byte)(1))) != 0);
					goto IL_0193;
				case 7:
				{
					Player player = ((CriManaMovieMaterialBase)(criManaMovieMaterial)).player;
					if (player == null)
					{
						player2 = player;
						num = 2;
					}
					else
					{
						player2 = player;
						num = 4;
					}
					break;
				}
				case 8:
					{
						((WwiseCriManaMovieController)(this)).ApplyMuteVolume();
						return;
					}
					IL_01ee:
					obj2 = obj;
					num = 0;
					break;
					IL_0193:
					num = 8;
					break;
					IL_00ec:
					num = 12;
					break;
				}
			}
		}

		private unsafe void StopVideoSound()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					if (((HashSet<ulong>)(_sndInstances)).Count != 0)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((WwiseCriManaMovieController)(this)).TriggerVideoMusic((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (_muted)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
				{
					HashSet<ulong>.Enumerator enumerator = _sndInstances.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e0:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_0087;
								}
								ulong num2 = ((HashSet<ulong>.Enumerator*)((nint)(&enumerator)))->Current;
								((VGameAudioManager)(VGameAudioManager.Instance)).SetVolume((num2), (1908845755), ((ulong)-1));
								goto IL_00e0;
								continue;
								end_IL_0087:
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
					break;
				}
				}
				break;
			}
			switch (0)
			{
			}
			((VGameAudioManager)(VGameAudioManager.Instance)).StopSEF((IEnumerable<ulong>)(_sndInstances), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((HashSet<ulong>)(_sndInstances)).Clear();
		}

		private void PauseVideoSound(bool operateMusic = true)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PauseSounds((IEnumerable<ulong>)(_sndInstances), ((operateMusic ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ResumeVideoSound(bool operateMusic = true)
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).ResumeSounds((IEnumerable<ulong>)(_sndInstances), ((operateMusic ? ((byte)1) : ((byte)0))) != 0);
		}

		private bool IsVideoSoundAllAlive()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((VGameAudioManager)(VGameAudioManager.Instance)).AreAllInstancesAlive((IEnumerable<ulong>)(_sndInstances));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((VGameAudioManager.Instance != null) ? 1 : 0);
			}
		}

		private bool SeekVideoSound(int targetFrame)
		{
			int num = 0;
			float num3 = default;
			MovieInfo movieInfo = default;
			object obj = default;
			CriManaMovieMaterial criManaMovieMaterial2 = default;
			Player player = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 5:
					((WwiseCriManaMovieController)(this)).StopVideoSound();
					return (byte)(0) != 0;
				case 3:
					num3 = (float)movieInfo.framerateN / (float)movieInfo.framerateD;
					num = ((num3 <= 1913848805) ? 8 : 4);
					break;
				default:
					num = ((((HashSet<ulong>)(_sndInstances)).Count == 0) ? 2 : 9);
					break;
				case 8:
					return (byte)(0) != 0;
				case 1:
					movieInfo = (MovieInfo)obj;
					if (movieInfo != null)
					{
						num = 14;
						break;
					}
					goto IL_011a;
				case 6:
				{
					Player player2 = ((CriManaMovieMaterialBase)(criManaMovieMaterial2)).player;
					if (player2 == null)
					{
						player = player2;
						num = 11;
					}
					else
					{
						player = player2;
						num = 10;
					}
					break;
				}
				case 12:
					return (byte)(0) != 0;
				case 9:
					num = (((WwiseCriManaMovieController)(this)).IsVideoSoundAllAlive() ? 7 : 5);
					break;
				case 11:
					obj2 = null;
					goto IL_01bf;
				case 13:
					obj2 = null;
					goto IL_01bf;
				case 14:
					if (movieInfo.framerateD != 0)
					{
						num = 3;
						break;
					}
					goto IL_011a;
				case 10:
					obj2 = ((Player)(player)).movieInfo;
					goto IL_01bf;
				case 7:
				{
					CriManaMovieMaterial criManaMovieMaterial = ((WwiseCriManaMovieController)(this)).movieController;
					if ((object)criManaMovieMaterial == null)
					{
						criManaMovieMaterial2 = criManaMovieMaterial;
						num = 13;
					}
					else
					{
						criManaMovieMaterial2 = criManaMovieMaterial;
						num = 6;
					}
					break;
				}
				case 4:
					{
						int num2 = (int)((float)targetFrame / num3 * 474423589);
						((VGameAudioManager)(VGameAudioManager.Instance)).SeekToMs((IEnumerable<ulong>)(_sndInstances), (num2), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
						return (byte)(1) != 0;
					}
					IL_011a:
					num = 12;
					break;
					IL_01bf:
					obj = obj2;
					num = 1;
					break;
				}
			}
		}

		private void TriggerVideoMusic(bool videoOn)
		{
			int num = ((!videoOn) ? 5 : 2);
			CVideoMusic cVideoMusic = default;
			CVideoSignalTrigger cVideoSignalTrigger = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 3:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlayBGMList((List<AudioPlayInfo>)(((CVideoMusic)(cVideoMusic)).AudioList), (HashSet<ulong>)(_sndInstances));
					goto IL_005c;
				case 0:
					cVideoSignalTrigger = ((TbVideoSignalTrigger)(((Tables)(CfgManager.tables)).TbVideoSignalTrigger)).GetOrDefault((string)(System.IO.Path.ChangeExtension(videoRelativePath, null)));
					if (cVideoSignalTrigger != null)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
				{
					ET.EventSystem eventSystem = ET.Singleton<ET.EventSystem>.Instance;
					ET.Scene scene = SceneUtil.FirstClientScene();
					Evt_TriggerCultivationSignal evt_TriggerCultivationSignal = new Evt_TriggerCultivationSignal
					{
						signal = ((CVideoSignalTrigger)(cVideoSignalTrigger)).ESignal
					};
					TraceRt.ViewEnter((256918248));
					((ET.EventSystem)(eventSystem)).Publish((ET.Scene)(scene), (evt_TriggerCultivationSignal));
					TraceRt.ViewExit();
					return;
				}
				case 1:
				{
					SignalStateType signalStateType = (SignalStateType)num3;
					cVideoMusic = ((TbVideoMusic)(((Tables)(CfgManager.tables)).TbVideoMusic)).Get((string)(System.IO.Path.ChangeExtension(videoRelativePath, null)), (SignalStateType)((int)signalStateType));
					if (cVideoMusic != null)
					{
						num = 3;
						continue;
					}
					goto IL_005c;
				}
				default:
					num2 = 1;
					break;
				case 2:
					{
						num2 = 0;
						break;
					}
					IL_005c:
					num = 0;
					continue;
				}
				num3 = num2;
				num = 1;
			}
		}

		public bool CanPlay()
		{
			int num = 1;
			MovieInfo movieInfo = default;
			Player.Status status = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 2:
					if (movieInfo.totalFrames > (uint)ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 4;
						break;
					}
					goto IL_00a9;
				case 6:
					movieInfo = ((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).movieInfo;
					if (movieInfo != null)
					{
						num = 2;
						break;
					}
					goto IL_00a9;
				default:
					num = ((((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player == null) ? 7 : 3);
					break;
				case 9:
					if (status != (Player.Status)6)
					{
						num = 6;
						break;
					}
					goto IL_00db;
				case 8:
					if (status != (Player.Status)5)
					{
						num = 9;
						break;
					}
					goto IL_00db;
				case 3:
					status = ((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).status;
					if (status != (Player.Status)9)
					{
						num = 8;
						break;
					}
					goto IL_00db;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00db:
					num = 0;
					break;
					IL_00a9:
					num = 5;
					break;
				}
			}
		}

		public string GetVideoPath()
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!text.EndsWith(".usm"))
					{
						num = 4;
						break;
					}
					goto IL_0077;
				case 1:
					text = text.Replace(".mp4", ".usm");
					goto IL_0077;
				case 4:
					text = ZString.Concat((string)(text), (string)(".usm"));
					goto IL_0077;
				default:
					text = videoRelativePath;
					num = (text.EndsWith(".mp4") ? 1 : 3);
					break;
				case 2:
					{
						return VideoUtils.GetUrlForCri((string)(text));
					}
					IL_0077:
					num = 2;
					break;
				}
			}
		}

		public int GetVideoWidth()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (int)((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).movieInfo.width;
				}
				num = (((WwiseCriManaMovieController)(this)).CanPlay() ? 2 : 0);
			}
		}

		public int GetVideoHeight()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (int)((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).movieInfo.height;
				}
				num = (((WwiseCriManaMovieController)(this)).CanPlay() ? 2 : 1);
			}
		}

		public uint GetTotalDurationFrames()
		{
			return ((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).movieInfo.totalFrames;
		}

		public double GetTotalDurationSeconds()
		{
			return ExprUtility.Divide((((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).movieInfo.totalFrames), (((WwiseCriManaMovieController)(this)).GetFramerate()));
		}

		public string GetFormattedTotalTime()
		{
			return VideoUtils.FormatTime((((WwiseCriManaMovieController)(this)).GetTotalDurationSeconds()));
		}

		public int GetCurrentTimeFrame()
		{
			int num = 2;
			FrameInfo frameInfo = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return 0;
				default:
					num = ((!((WwiseCriManaMovieController)(this)).CanPlay()) ? 0 : 3);
					break;
				case 3:
				{
					FrameInfo frameInfo2 = ((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).frameInfo;
					if (frameInfo2 == null)
					{
						frameInfo = frameInfo2;
						num = 4;
					}
					else
					{
						frameInfo = frameInfo2;
						num = 1;
					}
					break;
				}
				case 1:
					return frameInfo.frameNo;
				}
			}
		}

		public double GetCurrentTimeSeconds()
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((WwiseCriManaMovieController)(this)).GetProgress();
					if (!((WwiseCriManaMovieController)(this)).CanPlay())
					{
						return 1124146265;
					}
					break;
				case 0:
					return ExprUtility.Multiply((num2), (((WwiseCriManaMovieController)(this)).GetTotalDurationSeconds()));
				}
				num = 0;
			}
		}

		public string GetFormattedCurrentTime()
		{
			return VideoUtils.FormatTime((((WwiseCriManaMovieController)(this)).GetCurrentTimeSeconds()));
		}

		public float GetProgress()
		{
			int num = 0;
			uint num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (float)((WwiseCriManaMovieController)(this)).GetCurrentTimeFrame() / (float)num2;
				}
				num2 = ((WwiseCriManaMovieController)(this)).GetTotalDurationFrames();
				if (num2 > (uint)(0))
				{
					num = 1;
					continue;
				}
				return 1913848805;
			}
		}

		public bool IsPaused()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).IsPaused();
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				num = ((!((WwiseCriManaMovieController)(this)).CanPlay()) ? 1 : 2);
			}
		}

		public float GetFramerate()
		{
			Player player = ((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player;
			return (float)((Player)(player)).movieInfo.framerateN / (float)((Player)(player)).movieInfo.framerateD;
		}

		public bool TryGetMovieTimeInfo(out double totalSeconds, out float framerate)
		{
			int num = 5;
			MovieInfo movieInfo = default;
			object obj2 = default;
			double num2 = default;
			Player player2 = default;
			CriManaMovieMaterial criManaMovieMaterial = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 8:
					if (movieInfo.framerateD == 0)
					{
						goto IL_00af;
					}
					num = 9;
					continue;
				case 3:
					movieInfo = (MovieInfo)obj2;
					if (movieInfo != null)
					{
						num = 11;
						continue;
					}
					goto IL_00af;
				case 9:
					num2 = (double)movieInfo.framerateN / (double)movieInfo.framerateD;
					num = ((!(num2 <= 1124146265)) ? 2 : 4);
					continue;
				case 0:
					obj = null;
					goto IL_015a;
				case 6:
					obj = ((Player)(player2)).movieInfo;
					goto IL_015a;
				case 1:
				{
					Player player = ((CriManaMovieMaterialBase)(criManaMovieMaterial)).player;
					if (player == null)
					{
						player2 = player;
						num = 0;
					}
					else
					{
						player2 = player;
						num = 6;
					}
					continue;
				}
				case 11:
					if (movieInfo.totalFrames != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00af;
				case 7:
					obj = null;
					goto IL_015a;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					{
						framerate = (float)num2;
						totalSeconds = ExprUtility.Divide((movieInfo.totalFrames), (num2));
						return (byte)(1) != 0;
					}
					IL_00af:
					num = 10;
					continue;
					IL_015a:
					obj2 = obj;
					num = 3;
					continue;
				}
				totalSeconds = 1124146265;
				framerate = 1913848805;
				CriManaMovieMaterial criManaMovieMaterial2 = ((WwiseCriManaMovieController)(this)).movieController;
				if ((object)criManaMovieMaterial2 == null)
				{
					criManaMovieMaterial = criManaMovieMaterial2;
					num = 7;
				}
				else
				{
					criManaMovieMaterial = criManaMovieMaterial2;
					num = 1;
				}
			}
		}

		public bool TryGetCurrentTimeSeconds(out double seconds)
		{
			int num = 6;
			object obj6 = default;
			object obj4 = default;
			object obj2 = default;
			MovieInfo movieInfo = default;
			object obj8 = default;
			FrameInfo frameInfo = default;
			object obj9 = default;
			CriManaMovieMaterial criManaMovieMaterial2 = default;
			object obj12 = default;
			object obj13 = default;
			double num2 = default;
			while (true)
			{
				object obj10;
				object obj7;
				object obj;
				object obj3;
				switch (num)
				{
				case 1:
				{
					object obj5 = obj6;
					if (obj5 == null)
					{
						obj4 = obj5;
						obj2 = obj5;
						num = 12;
					}
					else
					{
						obj4 = obj5;
						obj2 = obj5;
						num = 7;
					}
					break;
				}
				case 8:
					if (movieInfo.framerateD == 0)
					{
						goto IL_0122;
					}
					num = 11;
					break;
				case 10:
					obj10 = null;
					goto IL_018d;
				case 2:
					obj7 = ((Player)(obj8)).frameInfo;
					goto IL_01e1;
				case 3:
					frameInfo = (FrameInfo)obj9;
					if (movieInfo != null && frameInfo != null)
					{
						num = 8;
						break;
					}
					goto IL_0122;
				case 4:
					obj10 = ((CriManaMovieMaterialBase)(criManaMovieMaterial2)).player;
					goto IL_018d;
				case 13:
					return (byte)(0) != 0;
				case 12:
					obj = obj2;
					obj3 = null;
					goto IL_01b8;
				case 14:
				{
					object obj11 = obj12;
					movieInfo = (MovieInfo)obj13;
					if (obj11 == null)
					{
						obj8 = obj11;
						num = 5;
					}
					else
					{
						obj8 = obj11;
						num = 2;
					}
					break;
				}
				default:
				{
					seconds = 1124146265;
					CriManaMovieMaterial criManaMovieMaterial = ((WwiseCriManaMovieController)(this)).movieController;
					if ((object)criManaMovieMaterial == null)
					{
						criManaMovieMaterial2 = criManaMovieMaterial;
						num = 10;
					}
					else
					{
						criManaMovieMaterial2 = criManaMovieMaterial;
						num = 4;
					}
					break;
				}
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					obj7 = null;
					goto IL_01e1;
				case 11:
					num2 = (double)movieInfo.framerateN / (double)movieInfo.framerateD;
					num = ((num2 <= 1124146265) ? 13 : 0);
					break;
				case 7:
					obj = obj2;
					obj3 = ((Player)(obj4)).movieInfo;
					goto IL_01b8;
				case 0:
					{
						seconds = ExprUtility.Divide((frameInfo.frameNo), (num2));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_01e1:
					obj9 = obj7;
					num = 3;
					break;
					IL_018d:
					obj6 = obj10;
					num = 1;
					break;
					IL_01b8:
					obj13 = obj3;
					obj12 = obj;
					num = 14;
					break;
					IL_0122:
					num = 9;
					break;
				}
			}
		}

		private void OnVideoEvent(Player.Status status)
		{
			int num = 14;
			Action<CriManaMovieMaterial, Player.Status> action = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					((WwiseCriManaMovieController)(this)).SetVideoVisible((((byte)(1))) != 0);
					goto IL_011e;
				case 6:
					((ETTask)(((WwiseCriManaMovieController)(this)).DoEndLoopAsync())).Coroutine();
					goto IL_01d6;
				case 0:
					num = ((!AutoPlay) ? 11 : 16);
					break;
				case 4:
					((WwiseCriManaMovieController)(this)).LogPlayProgressNow((((byte)(1))) != 0);
					goto IL_01f0;
				case 8:
					num = ((!((WwiseCriManaMovieController)(this)).IsEndLoopEnabled) ? 13 : 6);
					break;
				case 10:
					if (LogPlayProgress)
					{
						num = 4;
						break;
					}
					goto IL_01f0;
				case 2:
					((WwiseCriManaMovieController)(this)).StopVideoSound();
					goto IL_01d6;
				case 13:
					if (!((WwiseCriManaMovieController)(this)).IsVideoSoundAllAlive())
					{
						num = 17;
						break;
					}
					goto IL_0264;
				case 7:
					num = ((!VideoLoop) ? 2 : 8);
					break;
				case 15:
					return;
				case 3:
				{
					Action<CriManaMovieMaterial, Player.Status> videoEvent = _videoEvent;
					if (videoEvent == null)
					{
						action = videoEvent;
						num = 15;
					}
					else
					{
						action = videoEvent;
						num = 5;
					}
					break;
				}
				case 1:
					((ETTask<bool>)(((WwiseCriManaMovieController)(this)).RePlay(((LoopWithVideo ? ((byte)1) : ((byte)0))) != 0))).Coroutine();
					goto IL_01d6;
				case 11:
					((Player)(((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(this)).movieController)).player)).Start();
					((WwiseCriManaMovieController)(this)).Pause((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					goto IL_01d6;
				case 17:
					((WwiseCriManaMovieController)(this)).StopVideoSound();
					goto IL_0264;
				case 16:
					((WwiseCriManaMovieController)(this)).Play();
					goto IL_01d6;
				default:
					switch (ExprUtility.Subtract(((int)status), (5)))
					{
					case 4:
						num = 12;
						goto end_IL_0007;
					case 1:
						num = 10;
						goto end_IL_0007;
					}
					goto IL_01d6;
				case 12:
					if (VisibleWhenReady)
					{
						num = 9;
						break;
					}
					goto IL_011e;
				case 5:
					{
						action(((WwiseCriManaMovieController)(this)).movieController, status);
						return;
					}
					IL_01d6:
					num = 3;
					break;
					IL_01f0:
					num = 7;
					break;
					IL_0264:
					num = 1;
					break;
					IL_011e:
					num = 0;
					break;
					end_IL_0007:
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<WaitWhileStatus>d__93))]
		public unsafe ETTask<bool> WaitWhileStatus(Player.Status status, bool logicNegation = false)
		{
			<WaitWhileStatus>d__93 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.<>4__this = this;
			obj.status = status;
			obj.logicNegation = logicNegation;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseCriManaMovieController.<WaitWhileStatus>d__93*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public bool IsForUI()
		{
			return (UnityEngine.Object)(((UnityEngine.Component)(this)).GetComponent<Graphic>()) != (UnityEngine.Object)(null);
		}

		public void SetEndLoop(double targetSeconds)
		{
			_endLoopSeconds = targetSeconds;
		}

		public void ClearEndLoop()
		{
			_endLoopSeconds = 1124146265;
		}

		[AsyncStateMachine(typeof(<DoEndLoopAsync>d__97))]
		private unsafe ETTask DoEndLoopAsync()
		{
			<DoEndLoopAsync>d__97 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(WwiseCriManaMovieController.<DoEndLoopAsync>d__97*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
