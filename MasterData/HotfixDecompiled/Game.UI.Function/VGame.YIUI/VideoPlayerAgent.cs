namespace VGame.YIUI
{
	public class VideoPlayerAgent : MonoBehaviour
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Play>d__11 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public VideoPlayerAgent <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				VideoPlayerAgent videoPlayerAgent = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 4);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							break;
						case 1:
							eTTask = ((ETTask)(((TimerComponent)(ET.Singleton<TimerComponent>.Instance)).WaitAsync((50), (ETCancellationToken)(null), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 2;
								continue;
							}
							break;
						case 3:
							((ETTask)(eTTask)).GetResult();
							((RawImage)(videoPlayerAgent.outRawImage)).texture = (UnityEngine.Texture)(((VideoPlayer)(videoPlayerAgent.videoPlayer)).targetTexture);
							goto end_IL_0034;
						case 2:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						default:
							((WwiseVideoPlayerController)(videoPlayerAgent.wwiseVideoController)).Play();
							if ((UnityEngine.Object)(((RawImage)(videoPlayerAgent.outRawImage)).texture) == (UnityEngine.Object)(videoPlayerAgent.freezeFrameRT))
							{
								num2 = 1;
								continue;
							}
							goto end_IL_0034;
						}
						num2 = 3;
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

		public VideoPlayer videoPlayer;

		public WwiseVideoPlayerController wwiseVideoController;

		private System.Action _videoFinishedCallback;

		private System.Action _videoPreparedCallback;

		public bool autoPlay;

		public RawImage outRawImage;

		public RenderTexture freezeFrameRT;

		public void OnDestroy()
		{
			((VideoPlayer)(videoPlayer)).prepareCompleted -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnPrepareCompleted));
			((VideoPlayer)(videoPlayer)).loopPointReached -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoFinished));
			((VideoPlayer)(videoPlayer)).seekCompleted -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnSeekCompleted));
			((VideoPlayer)(videoPlayer)).errorReceived -= (VideoPlayer.ErrorEventHandler)(new VideoPlayer.ErrorEventHandler(OnVideoError));
			((VideoPlayerAgent)(this)).ReleaseRenderTexture((RenderTexture)(((VideoPlayer)(videoPlayer)).targetTexture));
			((VideoPlayerAgent)(this)).ReleaseRenderTexture((RenderTexture)(freezeFrameRT));
		}

		public void Init()
		{
			videoPlayer = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<VideoPlayer>();
			wwiseVideoController = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<WwiseVideoPlayerController>();
			((VideoPlayer)(videoPlayer)).prepareCompleted += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnPrepareCompleted));
			((VideoPlayer)(videoPlayer)).loopPointReached += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoFinished));
			((VideoPlayer)(videoPlayer)).seekCompleted += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnSeekCompleted));
			((VideoPlayer)(videoPlayer)).errorReceived += (VideoPlayer.ErrorEventHandler)(new VideoPlayer.ErrorEventHandler(OnVideoError));
			((VideoPlayer)(videoPlayer)).renderMode = (VideoRenderMode)(2);
			((VideoPlayer)(videoPlayer)).isLooping = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
			((VideoPlayer)(videoPlayer)).playOnAwake = (((byte)(0))) != 0;
		}

		public void SetUrl(string url, bool _autoPlay)
		{
			((VideoPlayer)(videoPlayer)).SetUrl((string)(url), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((VideoPlayer)(videoPlayer)).Prepare();
			autoPlay = _autoPlay;
		}

		public void SetRefRawImage(RawImage rawImage)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					outRawImage = rawImage;
					if ((UnityEngine.Object)(((RawImage)(outRawImage)).texture) != (UnityEngine.Object)(((VideoPlayer)(videoPlayer)).targetTexture))
					{
						break;
					}
					return;
				case 1:
					((RawImage)(outRawImage)).texture = (UnityEngine.Texture)(((VideoPlayer)(videoPlayer)).targetTexture);
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<Play>d__11))]
		public unsafe ETTask Play()
		{
			<Play>d__11 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void Pause()
		{
			((WwiseVideoPlayerController)(wwiseVideoController)).Pause((((byte)(0))) != 0);
		}

		public void Resume()
		{
						goto __obf_state_42_default;
			__obf_state_42_1:
				((RawImage)(outRawImage)).texture = (UnityEngine.Texture)(((VideoPlayer)(videoPlayer)).targetTexture);
				goto IL_003c;
			__obf_state_42_default:
				if ((UnityEngine.Object)(((RawImage)(outRawImage)).texture) == (UnityEngine.Object)(freezeFrameRT))
				{
					goto __obf_state_42_1;
				}
				goto IL_003c;
			__obf_state_42_0:
				{
					((WwiseVideoPlayerController)(wwiseVideoController)).Resume();
					return;
				}
			IL_003c:
				goto __obf_state_42_0;


		}

		public void Stop()
		{
			Graphics.Blit((UnityEngine.Texture)(((VideoPlayer)(videoPlayer)).targetTexture), (RenderTexture)(freezeFrameRT));
			((RawImage)(outRawImage)).texture = (UnityEngine.Texture)(freezeFrameRT);
			((WwiseVideoPlayerController)(wwiseVideoController)).Stop();
		}

		public void SetFinishCallback(System.Action callback)
		{
			_videoFinishedCallback = callback;
		}

		public void SetPreparedCallback(System.Action callback)
		{
			_videoPreparedCallback = callback;
		}

		private void OnVideoError(VideoPlayer source, string message)
		{
			VideoUtils.LogVideoError((string)(message), (string)(((VideoPlayer)(source)).url));
		}

		private void OnSeekCompleted(VideoPlayer source)
		{
		}

		private void OnVideoFinished(VideoPlayer source)
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					action();
					return;
				}
				((VideoPlayerAgent)(this)).Stop();
				((ETTask)(((VideoPlayerAgent)(this)).Play())).Coroutine();
				System.Action videoFinishedCallback = _videoFinishedCallback;
				if (videoFinishedCallback == null)
				{
					action = videoFinishedCallback;
					num = 0;
				}
				else
				{
					action = videoFinishedCallback;
					num = 2;
				}
			}
		}

		private void OnPrepareCompleted(VideoPlayer source)
		{
			int num = 9;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					return;
				case 10:
					((VideoPlayerAgent)(this)).NewRenderTexture();
					goto IL_0113;
				default:
					num = ((UnityEngine.Object)(((VideoPlayer)(videoPlayer)).targetTexture) != (UnityEngine.Object)(null) ? 6 : 10);
					break;
				case 4:
					num = (autoPlay ? 8 : 2);
					break;
				case 6:
					if (((VideoPlayer)(videoPlayer)).width == ((UnityEngine.Texture)(((VideoPlayer)(videoPlayer)).targetTexture)).width)
					{
						num = 1;
						break;
					}
					goto IL_00ca;
				case 5:
				{
					System.Action videoPreparedCallback = _videoPreparedCallback;
					if (videoPreparedCallback == null)
					{
						action = videoPreparedCallback;
						num = 7;
					}
					else
					{
						action = videoPreparedCallback;
						num = 3;
					}
					break;
				}
				case 2:
					((WwiseVideoPlayerController)(wwiseVideoController)).Pause((((byte)(0))) != 0);
					goto IL_00fd;
				case 0:
					((VideoPlayerAgent)(this)).NewRenderTexture();
					goto IL_0113;
				case 1:
					if (((VideoPlayer)(videoPlayer)).height != ((UnityEngine.Texture)(((VideoPlayer)(videoPlayer)).targetTexture)).height)
					{
						goto IL_00ca;
					}
					goto IL_0113;
				case 8:
					((ETTask)(((VideoPlayerAgent)(this)).Play())).Coroutine();
					goto IL_00fd;
				case 3:
					{
						action();
						return;
					}
					IL_00fd:
					num = 5;
					break;
					IL_0113:
					num = 4;
					break;
					IL_00ca:
					num = 0;
					break;
				}
			}
		}

		private void NewRenderTexture()
		{
			int num = 1;
			RenderTexture renderTexture = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((RawImage)(outRawImage)).texture = (UnityEngine.Texture)(renderTexture);
					return;
				}
				((VideoPlayerAgent)(this)).ReleaseRenderTexture((RenderTexture)(freezeFrameRT));
				freezeFrameRT = new RenderTexture((int)((VideoPlayer)(videoPlayer)).width, (int)((VideoPlayer)(videoPlayer)).height, 0, (RenderTextureFormat)(0));
				((UnityEngine.Object)(freezeFrameRT)).name = (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name + "_freezeFrameRT");
				renderTexture = new RenderTexture((int)((VideoPlayer)(videoPlayer)).width, (int)((VideoPlayer)(videoPlayer)).height, 0, (RenderTextureFormat)(0));
				((UnityEngine.Object)(renderTexture)).name = (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name);
				((RenderTexture)(renderTexture)).Create();
				((VideoPlayerAgent)(this)).ReleaseRenderTexture((RenderTexture)(((VideoPlayer)(videoPlayer)).targetTexture));
				((VideoPlayer)(videoPlayer)).targetTexture = (RenderTexture)(renderTexture);
				if ((UnityEngine.Object)(outRawImage) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private void ReleaseRenderTexture(RenderTexture rt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(rt) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((RenderTexture)(rt)).Release();
					UnityEngine.Object.Destroy((UnityEngine.Object)(rt));
					rt = null;
					return;
				}
				num = 1;
			}
		}
	}
}
