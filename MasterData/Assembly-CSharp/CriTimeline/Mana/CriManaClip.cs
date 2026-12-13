using System;
using System.Runtime.InteropServices;
using CriMana;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriTimeline.Mana;

public class CriManaClip : PlayableAsset, ITimelineClipAsset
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

	public string m_moviePath = "";

	public TextAsset m_movieData;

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

	public CriManaBehaviour m_manaBehaviour = new CriManaBehaviour();

	private MovieInfoStruct? m_movieInfoStruct;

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

	private MovieInfoStruct? StructToMovieInfo(MovieInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return new MovieInfoStruct
		{
			width = _1.width,
			height = _1.height,
			dispWidth = _1.dispWidth,
			dispHeight = _1.dispHeight,
			framerateN = _1.framerateN,
			framerateD = _1.framerateD,
			totalFrames = _1.totalFrames,
			_codecType = _1.codecType,
			_alphaCodecType = _1.alphaCodecType
		};
	}

	public override Playable CreatePlayable(PlayableGraph _1, GameObject _1)
	{
		return ScriptPlayable<CriManaBehaviour>.Create(_1, m_manaBehaviour);
	}

	public void ReplaceMovieInfo(MovieInfo _1)
	{
		MovieInfoStruct? movieInfoStruct = StructToMovieInfo(_1);
		if (_1 != null && !movieInfoStruct.Equals(m_movieInfoStruct))
		{
			m_movieInfoStruct = movieInfoStruct;
			m_movieFrameRate = (double)m_movieInfoStruct.Value.framerateN / (double)m_movieInfoStruct.Value.framerateD;
			m_clipDuration = (double)m_movieInfoStruct.Value.totalFrames * 1000.0 / (double)m_movieInfoStruct.Value.framerateN;
		}
	}

	public bool IsSameMovie(MovieInfo _1)
	{
		if (!IsMovieInfoReady || _1 == null)
		{
			return false;
		}
		return StructToMovieInfo(_1).Equals(m_movieInfoStruct);
	}

	public int GetSeekFrame(double _1, bool _1)
	{
		if (m_movieInfoStruct.HasValue)
		{
			double num = _1 * m_movieFrameRate;
			num = (_1 ? (num % (double)m_movieInfoStruct.Value.totalFrames) : Math.Min(num, m_movieInfoStruct.Value.totalFrames - 1));
			return (int)num;
		}
		return 0;
	}
}
