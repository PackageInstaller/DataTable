namespace VGame.YIUI
{
	public class ShortVideoCriMovieAgent : MonoBehaviour
	{
		public WwiseCriManaMovieController wwiseCriManaMovieController;

		private System.Action _videoFinishedCallback;

		private System.Action _videoPreparedCallback;

		public static bool AllAudioPaused;

		public bool IsMuted
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).IsMuted;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(wwiseCriManaMovieController) != (UnityEngine.Object)(null) ? 1 : 2);
				}
			}
		}

		public void Init()
		{
			((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<RawImage>();
			((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<CriManaMovieControllerForUI>();
			wwiseCriManaMovieController = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).AddComponent<WwiseCriManaMovieController>();
			wwiseCriManaMovieController.VisibleWhenReady = (byte)(0) != 0;
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Init();
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).RegisterVideoEventCallback((Action<CriManaMovieMaterial, Player.Status>)(new Action<CriManaMovieMaterial, Player.Status>(OnVideoEvent)));
			wwiseCriManaMovieController.VideoLoop = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			((CriManaMovieMaterial)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).movieController)).applyTargetAlpha = (((byte)(1))) != 0;
		}

		public void SetUrl(string url, bool _autoPlay)
		{
			wwiseCriManaMovieController.videoRelativePath = url;
			wwiseCriManaMovieController.AutoPlay = _autoPlay;
			((ETTask)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).LoadVideo())).Coroutine();
		}

		public void SetRefRawImage(RawImage image)
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).rawImage = (RawImage)(image);
		}

		public bool CanPlay()
		{
			return ((WwiseCriManaMovieController)(wwiseCriManaMovieController)).CanPlay();
		}

		public void RePlay()
		{
			((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).RePlay((((byte)(1))) != 0))).Coroutine();
		}

		public void Play()
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Play();
		}

		public void Stop()
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Stop();
		}

		public void Pause()
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Pause((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		public void Resume()
		{
			((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Play();
		}

		public void SetMute(bool mute)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(wwiseCriManaMovieController) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SetMute(((mute ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public void Rewind()
		{
			((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).Rewind())).Coroutine();
		}

		public void SeekToProgress(float percent)
		{
			((ETTask<bool>)(((WwiseCriManaMovieController)(wwiseCriManaMovieController)).SeekToProgress((percent)))).Coroutine();
		}

		public void SetFinishCallback(System.Action callback)
		{
			_videoFinishedCallback = callback;
		}

		public void SetPreparedCallback(System.Action callback)
		{
			_videoPreparedCallback = callback;
		}

		private void OnVideoEvent(CriManaMovieMaterial controller, Player.Status status)
		{
			int num = 4;
			System.Action action = default;
			System.Action action2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					System.Action videoFinishedCallback = _videoFinishedCallback;
					if (videoFinishedCallback == null)
					{
						action = videoFinishedCallback;
						num = 3;
					}
					else
					{
						action = videoFinishedCallback;
						num = 0;
					}
					break;
				}
				case 7:
				{
					System.Action videoPreparedCallback = _videoPreparedCallback;
					if (videoPreparedCallback == null)
					{
						action2 = videoPreparedCallback;
						num = 2;
					}
					else
					{
						action2 = videoPreparedCallback;
						num = 1;
					}
					break;
				}
				case 0:
					action();
					return;
				case 1:
					action2();
					return;
				case 2:
					return;
				default:
					num = ((status != (Player.Status)6) ? 6 : 5);
					break;
				case 3:
					return;
				case 6:
					if (status == (Player.Status)9)
					{
						num = 7;
						break;
					}
					return;
				}
			}
		}
	}
}
