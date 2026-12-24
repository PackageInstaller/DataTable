namespace VGame.ModelView.UI
{
	[AddComponentMenu("YIUI/WwiseVideoPlayerController")]
	public class WwiseVideoPlayerController : MonoBehaviour
	{
		public bool AutoWwise = (byte)(1) != 0;

		[SerializeField]
		private int wwiseID;

		public bool LoopWithVideo = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private VideoPlayer _videoPlayer;

		private readonly HashSet<ulong> _sndInstances = new HashSet<ulong>();

		private bool _prepareFromMe;

		public int WwiseID
		{
			get
			{
				int num = 0;
				CVideoAudio cVideoAudio = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						string path = ((VideoPlayer)(_videoPlayer)).GetUrlRelative();
						CVideoAudio cVideoAudio2 = ((TbVideoAudio)(((Tables)(CfgManager.tables)).TbVideoAudio)).GetOrDefault((string)(System.IO.Path.ChangeExtension(path, null)));
						if (cVideoAudio2 == null)
						{
							cVideoAudio = cVideoAudio2;
							num = 2;
						}
						else
						{
							cVideoAudio = cVideoAudio2;
							num = 4;
						}
						break;
					}
					case 2:
						return 0;
					default:
						num = ((!AutoWwise) ? 3 : 1);
						break;
					case 3:
						return wwiseID;
					case 4:
						return ((CVideoAudio)(cVideoAudio)).SoundID;
					}
				}
			}
			set
			{
				wwiseID = value;
			}
		}

		public VideoPlayer VideoPlayer
		{
			get
			{
								goto __obf_state_1075_default;
				__obf_state_1075_2:
					_videoPlayer = ((UnityEngine.Component)(this)).GetComponent<VideoPlayer>();
					goto IL_0022;
				__obf_state_1075_default:
					if ((UnityEngine.Object)(_videoPlayer) == (UnityEngine.Object)(null))
					{
						goto __obf_state_1075_2;
					}
					goto IL_0022;
				__obf_state_1075_0:
					{
						return _videoPlayer;
					}
				IL_0022:
					goto __obf_state_1075_0;


			}
		}

		private void Awake()
		{
			((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).audioOutputMode = (VideoAudioOutputMode)(0);
			((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).prepareCompleted += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoPrepared));
			((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).loopPointReached += (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoEnded));
		}

		private void OnDestroy()
		{
			((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).prepareCompleted -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoPrepared));
			((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).loopPointReached -= (VideoPlayer.EventHandler)(new VideoPlayer.EventHandler(OnVideoEnded));
		}

		private void OnVideoEnded(VideoPlayer source)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((((WwiseVideoPlayerController)(this)).WwiseID), (HashSet<ulong>)(_sndInstances), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
					return;
				case 2:
					if (((VideoPlayer)(source)).isPrepared)
					{
						num = 3;
						continue;
					}
					goto IL_0025;
				case 4:
					if (LoopWithVideo)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					{
						((VideoPlayer)(source)).Prepare();
						((VideoPlayer)(source)).Play();
						goto IL_0025;
					}
					IL_0025:
					num = 1;
					continue;
				}
				((HashSet<ulong>)(_sndInstances)).Clear();
				if (((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).isLooping)
				{
					num = 4;
					continue;
				}
				return;
			}
		}

		private void OnVideoPrepared(VideoPlayer source)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					_prepareFromMe = (byte)(0) != 0;
					((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).Play((((WwiseVideoPlayerController)(this)).WwiseID), (HashSet<ulong>)(_sndInstances));
					return;
				}
				if (_prepareFromMe)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void RePlayWwise()
		{
			((VGameAudioManager)(VGameAudioManager.Instance)).PlaySound((((WwiseVideoPlayerController)(this)).WwiseID), (HashSet<ulong>)(_sndInstances), ((ulong)(0)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (GameObject)(null), (-1));
		}

		public void Play()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).Prepare();
					_prepareFromMe = (byte)(1) != 0;
					return;
				default:
					num = ((!((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).isPrepared) ? 0 : 1);
					break;
				case 1:
					((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).Play((((WwiseVideoPlayerController)(this)).WwiseID), (HashSet<ulong>)(_sndInstances));
					return;
				}
			}
		}

		public void Pause(bool clearWwise = false)
		{
			((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).Pause((HashSet<ulong>)(_sndInstances), ((clearWwise ? ((byte)1) : ((byte)0))) != 0);
		}

		public void Resume()
		{
			((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).Resume((HashSet<ulong>)(_sndInstances));
		}

		public void Stop()
		{
			((VideoPlayer)(((WwiseVideoPlayerController)(this)).VideoPlayer)).Stop((HashSet<ulong>)(_sndInstances));
		}
	}
}
