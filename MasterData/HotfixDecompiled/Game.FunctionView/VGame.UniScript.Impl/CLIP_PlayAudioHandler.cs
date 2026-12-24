namespace VGame.UniScript.Impl
{
	public class CLIP_PlayAudioHandler : AActionClipHandler<CLIP_PlayAudio>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Play>d__2 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CLIP_PlayAudio clip;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num != 0) ? 4 : 7);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							Log.Error((string)(ZString.Format((string)("CLIP_PlayAudio: 无法加载音频资源 {0}"), (string)(clip.AudioPath))));
							break;
						case 8:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							if (UnityEngine.Application.isPlaying)
							{
								num2 = 6;
								continue;
							}
							break;
						case 1:
							((ETTask)(eTTask)).GetResult();
							break;
						default:
							if ((UnityEngine.Object)(clip.audioClip) == (UnityEngine.Object)(null))
							{
								num2 = 2;
								continue;
							}
							goto IL_01ed;
						case 2:
							clip.audioClip = ((CLIP_PlayAudio)(clip)).LoadAssetAudio();
							if ((UnityEngine.Object)(clip.audioClip) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							goto IL_01ed;
						case 5:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync(((int)(((AudioClip)(clip.audioClip)).length * 474423589)), (ETCancellationToken)(null), (((byte)(0))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 8;
								continue;
							}
							goto IL_01f8;
						case 7:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_01f8;
						case 6:
							{
								AudioSource.PlayClipAtPoint((AudioClip)(clip.audioClip), (Vector3.zero), (clip.volume));
								if (clip.loop)
								{
									num2 = 5;
									continue;
								}
								break;
							}
							IL_01f8:
							num2 = 1;
							continue;
							IL_01ed:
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

		public override bool OnInitialize(CLIP_PlayAudio clip)
		{
			TraceRt.ViewEnter((450732974));
			bool result = ((AActionClipHandler<CLIP_PlayAudio>)(this)).OnInitialize((CLIP_PlayAudio)(clip));
			TraceRt.ViewExit();
			return result;
		}

		public override void OnEnter(CLIP_PlayAudio clip)
		{
			((ETTask)(((CLIP_PlayAudioHandler)(this)).Play((CLIP_PlayAudio)(clip)))).Coroutine();
		}

		[AsyncStateMachine(typeof(<Play>d__2))]
		private unsafe ETTask Play(CLIP_PlayAudio clip)
		{
			<Play>d__2 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.clip = clip;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CLIP_PlayAudioHandler.<Play>d__2*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public override void OnExit(CLIP_PlayAudio clip)
		{
			TraceRt.ViewEnter((ExprUtility.Xor((-684460487), (-563166017))));
			((AActionClipHandler<CLIP_PlayAudio>)(this)).OnExit((CLIP_PlayAudio)(clip));
			TraceRt.ViewExit();
		}

		public override void OnRootDestroyed(CLIP_PlayAudio clip)
		{
			TraceRt.ViewEnter((80315848));
			((AActionClipHandler<CLIP_PlayAudio>)(this)).OnRootDestroyed((CLIP_PlayAudio)(clip));
			TraceRt.ViewExit();
		}
	}
}
