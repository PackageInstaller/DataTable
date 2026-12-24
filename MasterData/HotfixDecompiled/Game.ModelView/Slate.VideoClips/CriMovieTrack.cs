namespace Slate.VideoClips
{
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Icon(typeof(VideoPlayer))]
	public class CriMovieTrack : CutsceneTrack
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <SeekVideoToProgress>d__19 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public CriMovieTrack <>4__this;

			public float progress;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				CriMovieTrack criMovieTrack = <>4__this;
				try
				{
					int num2 = ((num == 0) ? 0 : 1);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							eTTask = ((ETTask<bool>)(((WwiseCriManaMovieController)(criMovieTrack.movieAgent.wwiseMovieController)).SeekToProgress((progress)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 4;
								continue;
							}
							goto IL_009d;
						default:
							if (((CriMovieTrack)(criMovieTrack)).HasVideoController)
							{
								num2 = 3;
								continue;
							}
							break;
						case 0:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_009d;
						case 4:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 2:
							{
								((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_009d:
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

		[HideInInspector]
		public CriManaMovieAgent movieAgent;

		public bool releaseCriAgentOnObjectDestroy;

		public bool releaseCriAgentOnObjectDisable;

		public bool skipLinearToSRGB;

		public bool HasVideoController
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
						num = ((!(movieAgent.moviePlayerName == ((CutsceneTrack)(this)).name)) ? 5 : 4);
						break;
					case 2:
						return (byte)(0) != 0;
					case 1:
						if (!(UnityEngine.Object)(movieAgent.wwiseMovieController) == (UnityEngine.Object)(null))
						{
							num = 3;
							break;
						}
						goto IL_0059;
					default:
						if (!(UnityEngine.Object)(movieAgent) == (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						goto IL_0059;
					case 4:
						return (byte)(1) != 0;
					case 5:
						{
							movieAgent = null;
							return (byte)(0) != 0;
						}
						IL_0059:
						num = 2;
						break;
					}
				}
			}
		}

		public bool IsVideoControllerActive
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((Behaviour)(movieAgent.wwiseMovieController)).isActiveAndEnabled;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = (((CriMovieTrack)(this)).HasVideoController ? 1 : 0);
				}
			}
		}

		public string VideoRelativePath
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!((CriMovieTrack)(this)).HasVideoController)
						{
							return null;
						}
						break;
					case 0:
						return movieAgent.wwiseMovieController.videoRelativePath;
					}
					num = 0;
				}
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						movieAgent.wwiseMovieController.videoRelativePath = value;
						return;
					}
					if (((CriMovieTrack)(this)).HasVideoController)
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		protected override void OnRootEnabled()
		{
			((CriMovieTrack)(this)).Enable();
		}

		protected override void OnRootDisabled()
		{
			((CriMovieTrack)(this)).Disable();
		}

		public double GetVideoTotalSeconds()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CriMovieTrack)(this)).HasVideoController)
					{
						return 1124146265;
					}
					break;
				case 1:
					return ((WwiseCriManaMovieController)(movieAgent.wwiseMovieController)).GetTotalDurationSeconds();
				}
				num = 1;
			}
		}

		public bool CanPlayVideo()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((WwiseCriManaMovieController)(movieAgent.wwiseMovieController)).CanPlay();
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num = ((!((CriMovieTrack)(this)).HasVideoController) ? 2 : 0);
			}
		}

		public void SetVideoLoop(bool loop)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					movieAgent.wwiseMovieController.VideoLoop = loop;
					return;
				}
				if (((CriMovieTrack)(this)).HasVideoController)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void SetAutoWwise(bool autoWwise)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					movieAgent.wwiseMovieController.AutoWwise = autoWwise;
					return;
				}
				if (((CriMovieTrack)(this)).HasVideoController)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public void SetWwisePlaybackData(bool loopWithVideo, int wwiseId)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CriMovieTrack)(this)).HasVideoController)
					{
						return;
					}
					break;
				case 0:
				{
					WwiseCriManaMovieController wwiseMovieController = movieAgent.wwiseMovieController;
					wwiseMovieController.LoopWithVideo = loopWithVideo;
					wwiseMovieController.AutoWwise = (byte)(0) != 0;
					((WwiseCriManaMovieController)(wwiseMovieController)).WwiseID = (wwiseId);
					wwiseMovieController.AutoPlay = (byte)(0) != 0;
					return;
				}
				}
				num = 0;
			}
		}

		public void LoadVideo()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CriMovieTrack)(this)).HasVideoController)
					{
						return;
					}
					break;
				case 1:
					((ETTask)(((WwiseCriManaMovieController)(movieAgent.wwiseMovieController)).LoadVideo())).Coroutine();
					return;
				}
				num = 1;
			}
		}

		[AsyncStateMachine(typeof(<SeekVideoToProgress>d__19))]
		public unsafe ETTask SeekVideoToProgress(float progress)
		{
			<SeekVideoToProgress>d__19 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.progress = progress;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(CriMovieTrack.<SeekVideoToProgress>d__19*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		public void RegisterVideoEventCallback(Action<CriManaMovieMaterial, Player.Status> callback)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CriMovieTrack)(this)).HasVideoController)
					{
						return;
					}
					break;
				case 1:
					((WwiseCriManaMovieController)(movieAgent.wwiseMovieController)).RegisterVideoEventCallback((Action<CriManaMovieMaterial, Player.Status>)(callback));
					return;
				}
				num = 1;
			}
		}

		public void UnRegisterVideoEventCallback(Action<CriManaMovieMaterial, Player.Status> callback)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CriMovieTrack)(this)).HasVideoController)
					{
						return;
					}
					break;
				case 0:
					((WwiseCriManaMovieController)(movieAgent.wwiseMovieController)).UnRegisterVideoEventCallback((Action<CriManaMovieMaterial, Player.Status>)(callback));
					return;
				}
				num = 0;
			}
		}

		public void PlayVideo(bool onlyVideo = false)
		{
			int num = 1;
			WwiseCriManaMovieController wwiseMovieController = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((CriMovieTrack)(this)).HasVideoController)
					{
						return;
					}
					num = 3;
					break;
				case 2:
					((WwiseCriManaMovieController)(wwiseMovieController)).Play();
					return;
				case 0:
					if ((UnityEngine.Object)(((WwiseCriManaMovieController)(wwiseMovieController)).movieController) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseMovieController)).movieController)).Play();
					return;
				case 3:
					wwiseMovieController = movieAgent.wwiseMovieController;
					num = ((!onlyVideo) ? 2 : 0);
					break;
				}
			}
		}

		public void PauseVideo(bool onlyVideo = false)
		{
			int num = 4;
			WwiseCriManaMovieController wwiseMovieController = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(((WwiseCriManaMovieController)(wwiseMovieController)).movieController) != (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					return;
				case 1:
					((WwiseCriManaMovieController)(wwiseMovieController)).Pause((((byte)(1))) != 0);
					return;
				case 3:
					((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseMovieController)).movieController)).Pause((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return;
				default:
					if (((CriMovieTrack)(this)).HasVideoController)
					{
						num = 0;
						break;
					}
					return;
				case 0:
					wwiseMovieController = movieAgent.wwiseMovieController;
					num = ((!onlyVideo) ? 1 : 2);
					break;
				}
			}
		}

		public void ResumeVideo(bool onlyVideo = false)
		{
			int num = 0;
			WwiseCriManaMovieController wwiseMovieController = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if ((UnityEngine.Object)(((WwiseCriManaMovieController)(wwiseMovieController)).movieController) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 2:
					wwiseMovieController = movieAgent.wwiseMovieController;
					num = (onlyVideo ? 4 : 3);
					break;
				default:
					if (((CriMovieTrack)(this)).HasVideoController)
					{
						num = 2;
						break;
					}
					return;
				case 1:
					((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseMovieController)).movieController)).Pause((((byte)(0))) != 0);
					return;
				case 3:
					((WwiseCriManaMovieController)(wwiseMovieController)).Resume((((byte)(1))) != 0);
					return;
				}
			}
		}

		public void StopVideo(bool onlyVideo = false)
		{
			int num = 1;
			WwiseCriManaMovieController wwiseMovieController = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if ((UnityEngine.Object)(((WwiseCriManaMovieController)(wwiseMovieController)).movieController) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 2:
					((WwiseCriManaMovieController)(wwiseMovieController)).Stop();
					return;
				case 3:
					wwiseMovieController = movieAgent.wwiseMovieController;
					num = (onlyVideo ? 0 : 2);
					break;
				default:
					if (((CriMovieTrack)(this)).HasVideoController)
					{
						num = 3;
						break;
					}
					return;
				case 4:
					((CriManaMovieMaterialBase)(((WwiseCriManaMovieController)(wwiseMovieController)).movieController)).Stop();
					return;
				}
			}
		}

		protected override bool OnInitialize()
		{
			return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		private void Enable()
		{
						goto __obf_state_431_default;
			__obf_state_431_2:
				movieAgent = ((CriManaMovieAgentMgr)(CriManaMovieAgentMgr.Instance)).GetAgent((string)(((CutsceneTrack)(this)).name), (((byte)(1))) != 0);
				if ((UnityEngine.Object)(movieAgent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_431_0;
			__obf_state_431_default:
				if (Application.isPlaying)
				{
					goto __obf_state_431_2;
				}
				return;
			__obf_state_431_0:
				((CriManaMovieAgent)(movieAgent)).Init();
				((CriManaMovieAgent)(movieAgent)).SetSkipLinearToSRGB(((skipLinearToSRGB ? ((byte)1) : ((byte)0))) != 0);
				movieAgent.delegateReleaseOnDisable = releaseCriAgentOnObjectDisable;
				movieAgent.delegateReleaseOnDestroy = releaseCriAgentOnObjectDestroy;
				return;


		}

		private void Disable()
		{
						goto __obf_state_432_default;
			__obf_state_432_3:
				if (movieAgent.delegateReleaseOnDestroy)
				{
					return;
				}
				goto __obf_state_432_2;
			__obf_state_432_4:
				if (movieAgent.delegateReleaseOnDisable)
				{
					return;
				}
				goto __obf_state_432_3;
			__obf_state_432_default:
				if (!Application.isPlaying)
				{
					return;
				}
				goto __obf_state_432_1;
			__obf_state_432_1:
				if ((UnityEngine.Object)(movieAgent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_432_4;
			__obf_state_432_2:
				((CriManaMovieAgentMgr)(CriManaMovieAgentMgr.Instance)).ReleaseAgent((CriManaMovieAgent)(movieAgent), (string)(((CutsceneTrack)(this)).name));
				movieAgent = null;
				return;


		}
	}
}
