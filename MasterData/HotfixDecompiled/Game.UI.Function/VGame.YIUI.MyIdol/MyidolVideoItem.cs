namespace VGame.YIUI.MyIdol
{
	public sealed class MyidolVideoItem : MyidolVideoItemBase
	{
		private ShortVideoCriMovieAgent _videoAgent;

		private int _videoIndex;

		private bool _isSelect;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public void SetVideoAgent(ShortVideoCriMovieAgent agent, int index)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Behaviour)(((MyidolVideoItemBase)(this)).u_ComVideoRawImage)).enabled = (((byte)(1))) != 0;
					((ShortVideoCriMovieAgent)(_videoAgent)).SetRefRawImage((RawImage)(((MyidolVideoItemBase)(this)).u_ComVideoRawImage));
					((ShortVideoCriMovieAgent)(_videoAgent)).SetPreparedCallback((System.Action)(new System.Action(OnVideoPrepared)));
					return;
				}
				_videoAgent = agent;
				_videoIndex = index;
				if ((UnityEngine.Object)(_videoAgent) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void Refresh(bool select)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((ShortVideoCriMovieAgent)(_videoAgent)).CanPlay())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((ShortVideoCriMovieAgent)(_videoAgent)).Resume();
					return;
				case 2:
					((ShortVideoCriMovieAgent)(_videoAgent)).Rewind();
					return;
				}
				_isSelect = select;
				if ((UnityEngine.Object)(_videoAgent) == (UnityEngine.Object)(null))
				{
					return;
				}
				num = (select ? 1 : 2);
			}
		}

		private void OnVideoPrepared()
		{
						goto __obf_state_524_default;
			__obf_state_524_2:
				((ShortVideoCriMovieAgent)(_videoAgent)).SetRefRawImage((RawImage)(((MyidolVideoItemBase)(this)).u_ComVideoRawImage));
				((Behaviour)(((MyidolVideoItemBase)(this)).u_ComVideoRawImage)).enabled = (((byte)(1))) != 0;
				if (_isSelect)
				{
					goto __obf_state_524_0;
				}
				return;
			__obf_state_524_default:
				if ((UnityEngine.Object)(_videoAgent) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_524_2;
			__obf_state_524_0:
				((ShortVideoCriMovieAgent)(_videoAgent)).Play();
				return;


		}

		public void SetAlpha(float alpha)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((CanvasGroup)(((MyidolVideoItemBase)(this)).u_ComShortVideoItemCanvasGroup)).alpha = (alpha);
					return;
				}
				if ((UnityEngine.Object)(((MyidolVideoItemBase)(this)).u_ComShortVideoItemCanvasGroup) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		public void PlayVideo()
		{
			int num = 0;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).Play();
					return;
				}
				ShortVideoCriMovieAgent videoAgent = _videoAgent;
				if ((object)videoAgent == null)
				{
					shortVideoCriMovieAgent = videoAgent;
					num = 2;
				}
				else
				{
					shortVideoCriMovieAgent = videoAgent;
					num = 1;
				}
			}
		}

		public void PauseVideo()
		{
			int num = 0;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).Pause();
					return;
				}
				ShortVideoCriMovieAgent videoAgent = _videoAgent;
				if ((object)videoAgent == null)
				{
					shortVideoCriMovieAgent = videoAgent;
					num = 1;
				}
				else
				{
					shortVideoCriMovieAgent = videoAgent;
					num = 2;
				}
			}
		}

		public void ResumeVideo()
		{
			int num = 1;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).Resume();
					return;
				}
				ShortVideoCriMovieAgent videoAgent = _videoAgent;
				if ((object)videoAgent == null)
				{
					shortVideoCriMovieAgent = videoAgent;
					num = 2;
				}
				else
				{
					shortVideoCriMovieAgent = videoAgent;
					num = 0;
				}
			}
		}

		public void RewindVideo()
		{
			int num = 1;
			ShortVideoCriMovieAgent shortVideoCriMovieAgent = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ShortVideoCriMovieAgent)(shortVideoCriMovieAgent)).Rewind();
					return;
				}
				ShortVideoCriMovieAgent videoAgent = _videoAgent;
				if ((object)videoAgent == null)
				{
					shortVideoCriMovieAgent = videoAgent;
					num = 2;
				}
				else
				{
					shortVideoCriMovieAgent = videoAgent;
					num = 0;
				}
			}
		}
	}
}
