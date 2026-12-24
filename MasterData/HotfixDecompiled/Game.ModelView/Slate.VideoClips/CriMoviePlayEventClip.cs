namespace Slate.VideoClips
{
	[Attachable(new System.Type[] { typeof(CriMovieTrack) })]
	[Name("播放视频")]
	public class CriMoviePlayEventClip : ActionClip
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Init>d__22 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriMoviePlayEventClip <>4__this;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				CriMoviePlayEventClip criMoviePlayEventClip = <>4__this;
				try
				{
					switch (0)
					{
					default:
						criMoviePlayEventClip._isInit = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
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
		private struct <OnEnterAsync>d__23 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriMoviePlayEventClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriMoviePlayEventClip criMoviePlayEventClip = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 4 : 2);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 1:
							((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).SetWwisePlaybackData(((criMoviePlayEventClip.wwiseData.LoopWithVideo ? ((byte)1) : ((byte)0))) != 0, (criMoviePlayEventClip.wwiseData.WwiseID));
							((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).SetVideoLoop(((criMoviePlayEventClip.videoLoop ? ((byte)1) : ((byte)0))) != 0);
							((CriMoviePlayEventClip)(criMoviePlayEventClip)).RegisterEvents();
							eTTask = ((ETTask)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).Play())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 0;
								continue;
							}
							goto IL_00fb;
						case 0:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						default:
							if ((UnityEngine.Object)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track) == (UnityEngine.Object)(null))
							{
								break;
							}
							num2 = 1;
							continue;
						case 2:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fb;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00fb:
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
		private struct <Play>d__25 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriMoviePlayEventClip <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriMoviePlayEventClip criMoviePlayEventClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 11 : 1);
					ETTask eTTask = default;
					Cutscene cutscene = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							if (!((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).IsVideoControllerActive)
							{
								break;
							}
							num2 = 4;
							continue;
						case 10:
							((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).SetVideoLoop(((criMoviePlayEventClip.videoLoop ? ((byte)1) : ((byte)0))) != 0);
							num2 = ((((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).VideoRelativePath != criMoviePlayEventClip.videoURL) ? 13 : 5);
							continue;
						case 9:
							((CriMoviePlayEventClip)(criMoviePlayEventClip)).PlayVideo((((byte)(0))) != 0);
							break;
						case 12:
							((ETTask)(eTTask)).GetResult();
							goto IL_0120;
						case 5:
							num2 = ((!((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).CanPlayVideo()) ? 6 : 0);
							continue;
						case 13:
							((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).VideoRelativePath = (string)(criMoviePlayEventClip.videoURL);
							criMoviePlayEventClip._preparing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).LoadVideo();
							break;
						case 0:
							cutscene = ((CriMoviePlayEventClip)(criMoviePlayEventClip)).GetCutscene();
							if ((UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
							{
								num2 = 8;
								continue;
							}
							break;
						case 2:
							eTTask = ((ETTask)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).Init())).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 7;
								continue;
							}
							goto IL_023a;
						default:
							if (!(UnityEngine.Object)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track) == (UnityEngine.Object)(null))
							{
								num2 = 3;
								continue;
							}
							break;
						case 11:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_023a;
						case 4:
							if (!criMoviePlayEventClip._isInit)
							{
								num2 = 2;
								continue;
							}
							goto IL_0120;
						case 7:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 8:
							if (((Cutscene)(cutscene)).playingDirection == Cutscene.PlayingDirection.Forwards)
							{
								num2 = 9;
								continue;
							}
							break;
						case 6:
							{
								criMoviePlayEventClip._preparing = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).LoadVideo();
								break;
							}
							IL_0120:
							num2 = 10;
							continue;
							IL_023a:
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
		private struct <SetVideoLocalTime>d__26 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriMoviePlayEventClip <>4__this;

			public float time;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriMoviePlayEventClip criMoviePlayEventClip = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask eTTask = default;
					float num4 = default;
					float num3 = default;
					while (true)
					{
						switch (num2)
						{
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00cb;
						case 2:
							criMoviePlayEventClip._videoSeeking = (byte)(1) != 0;
							num4 = ((CriMoviePlayEventClip)(criMoviePlayEventClip)).videoClipLength;
							if (num4 <= 1913848805)
							{
								break;
							}
							num2 = 4;
							continue;
						default:
							if (criMoviePlayEventClip._videoSeeking)
							{
								break;
							}
							num2 = 2;
							continue;
						case 4:
							num3 = ExprUtility.Divide((time), (num4));
							if (!(UnityEngine.Object)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track) == (UnityEngine.Object)(null))
							{
								num2 = 5;
								continue;
							}
							break;
						case 5:
							eTTask = ((ETTask)(((CriMovieTrack)(((CriMoviePlayEventClip)(criMoviePlayEventClip)).track)).SeekVideoToProgress((num3)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 6;
								continue;
							}
							goto IL_00cb;
						case 6:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 3:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_00cb:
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

		private bool _firstGUI;

		private bool _videoSeeking;

		private bool _isInit;

		public static string LoaderName = "VideoPlayeEventClip";

		[TextArea(1, 3)]
		public string videoURL;

		private bool _preparing;

		public bool videoLoop = (byte)(1) != 0;

		[ReadOnly]
		public float videoTotalTime;

		public bool stopOnRootDestroyed = (byte)(1) != 0;

		public VideoWwiseData wwiseData;

		public override bool isValid => (string.IsNullOrEmpty(videoURL) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

		public override string info => videoURL;

		private CriMovieTrack track => (CriMovieTrack)((Slate.ActionClip)(this)).parent;

		public float videoClipLength
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) != (UnityEngine.Object)(null))
						{
							return 1913848805;
						}
						break;
					case 1:
						return (float)((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).GetVideoTotalSeconds();
					}
					num = 1;
				}
			}
		}

		protected override bool OnInitialize()
		{
			((CriMoviePlayEventClip)(this)).Init();
			return (byte)(1) != 0;
		}

		protected override void OnRootDestroyed()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					((CriMoviePlayEventClip)(this)).UnRegisterEvents();
					if (stopOnRootDestroyed)
					{
						break;
					}
					return;
				case 1:
					((CriMoviePlayEventClip)(this)).StopVideo(((((wwiseData.StopOnTimelineEnd ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void RegisterEvents()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).RegisterVideoEventCallback((Action<CriManaMovieMaterial, Player.Status>)(new Action<CriManaMovieMaterial, Player.Status>(OnVideoEvent)));
					return;
				}
				num = 1;
			}
		}

		private void UnRegisterEvents()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).UnRegisterVideoEventCallback((Action<CriManaMovieMaterial, Player.Status>)(new Action<CriManaMovieMaterial, Player.Status>(OnVideoEvent)));
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Init>d__22))]
		private unsafe ETTask Init()
		{
			<Init>d__22 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CriMoviePlayEventClip.<Init>d__22*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<OnEnterAsync>d__23))]
		protected unsafe override ETTask OnEnterAsync()
		{
			<OnEnterAsync>d__23 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CriMoviePlayEventClip.<OnEnterAsync>d__23*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).SetAutoWwise((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((CriMoviePlayEventClip)(this)).PauseVideo((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				}
				num = 0;
			}
		}

		[AsyncStateMachine(typeof(<Play>d__25))]
		private unsafe ETTask Play()
		{
			<Play>d__25 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CriMoviePlayEventClip.<Play>d__25*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		[AsyncStateMachine(typeof(<SetVideoLocalTime>d__26))]
		private unsafe ETTask SetVideoLocalTime(float time)
		{
			<SetVideoLocalTime>d__26 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.time = time;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CriMoviePlayEventClip.<SetVideoLocalTime>d__26*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		private void OnVideoEvent(CriManaMovieMaterial controller, Player.Status status)
		{
						goto __obf_state_429_default;
			__obf_state_429_default:
				if (status == (Player.Status)9)
				{
					goto __obf_state_429_2;
				}
				return;
			__obf_state_429_2:
				if (_preparing)
				{
					goto __obf_state_429_0;
				}
				return;
			__obf_state_429_0:
				((CriMoviePlayEventClip)(this)).OnPrepareCompleted();
				return;


		}

		private void OnPrepareCompleted()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					_preparing = (byte)(0) != 0;
					if ((UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					videoTotalTime = (float)((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).GetVideoTotalSeconds();
					((CriMoviePlayEventClip)(this)).PlayVideo((((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private Cutscene GetCutscene()
		{
			return ((Slate.ActionClip)(this)).root as Cutscene;
		}

		private void PlayVideo(bool onlyVideo = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).PlayVideo(((onlyVideo ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void ResumeVideo(bool onlyVideo = false)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).ResumeVideo(((onlyVideo ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void PauseVideo(bool onlyVideo = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).PauseVideo(((onlyVideo ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		private void StopVideo(bool onlyVideo = false)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(((CriMoviePlayEventClip)(this)).track) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					((CriMovieTrack)(((CriMoviePlayEventClip)(this)).track)).StopVideo(((onlyVideo ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}
	}
}
