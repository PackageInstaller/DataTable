namespace CriWare.CriTimeline.Mana
{
	public abstract class CriManaClipBase : PlayableAsset, ITimelineClipAsset
	{
		private struct MovieInfoStruct
		{
			public uint width;

			public uint height;

			public uint dispWidth;

			public uint dispHeight;

			public uint framerateN;

			public uint framerateD;

			public uint totalFrames;

			public CodecType _codecType;

			public CodecType _alphaCodecType;
		}

		public readonly Guid guid = Guid.NewGuid();

		public bool m_loopWithinClip;

		public bool m_useOnMemoryPlayback;

		public GCHandle gcHandle;

		[SerializeField]
		private double m_movieFrameRate;

		[SerializeField]
		private double m_clipDuration;

		public float m_fadeinDuration;

		public AnimationCurve m_fadeinCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		public float m_fadeoutDuration;

		public AnimationCurve m_fadeoutCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

		public bool m_fadeAudio = true;

		[NonSerialized]
		public TimelineClip m_clip;

		private MovieInfoStruct? m_movieInfoStruct;

		public abstract string MoviePath { get; }

		public abstract byte[] MovieData { get; }

		public abstract string MovieName { get; }

		public abstract int DataId { get; }

		public ClipCaps clipCaps => ClipCaps.Looping;

		public bool IsMovieInfoReady => m_movieInfoStruct.HasValue;

		public override double duration
		{
			get
			{
				if (!(m_clipDuration > 0.0))
				{
					return 10.0;
				}
				return m_clipDuration;
			}
		}

		private MovieInfoStruct? StructToMovieInfo(MovieInfo movieInfo)
		{
			if (movieInfo == null)
			{
				return null;
			}
			return new MovieInfoStruct
			{
				width = movieInfo.width,
				height = movieInfo.height,
				dispWidth = movieInfo.dispWidth,
				dispHeight = movieInfo.dispHeight,
				framerateN = movieInfo.framerateN,
				framerateD = movieInfo.framerateD,
				totalFrames = movieInfo.totalFrames,
				_codecType = movieInfo.codecType,
				_alphaCodecType = movieInfo.alphaCodecType
			};
		}

		public void ReplaceMovieInfo(MovieInfo movieInfo)
		{
			MovieInfoStruct? movieInfoStruct = StructToMovieInfo(movieInfo);
			if (movieInfo != null && !movieInfoStruct.Equals(m_movieInfoStruct))
			{
				m_movieInfoStruct = movieInfoStruct;
				m_movieFrameRate = (double)m_movieInfoStruct.Value.framerateN / (double)m_movieInfoStruct.Value.framerateD;
				m_clipDuration = (double)m_movieInfoStruct.Value.totalFrames * 1000.0 / (double)m_movieInfoStruct.Value.framerateN;
			}
		}

		public bool IsSameMovie(MovieInfo movieInfo)
		{
			if (!IsMovieInfoReady || movieInfo == null)
			{
				return false;
			}
			return StructToMovieInfo(movieInfo).Equals(m_movieInfoStruct);
		}

		public int GetSeekFrame(double seekTimeSec, bool loop)
		{
			if (m_movieInfoStruct.HasValue)
			{
				double num = seekTimeSec * m_movieFrameRate;
				num = (loop ? (num % (double)m_movieInfoStruct.Value.totalFrames) : Math.Min(num, m_movieInfoStruct.Value.totalFrames - 1));
				return (int)num;
			}
			return 0;
		}
	}
}
