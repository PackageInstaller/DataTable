using System;
using System.Runtime.InteropServices;
using CriWare.CriMana;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Mana;

public abstract class CriManaClipBase : PlayableAsset, ITimelineClipAsset
{
	private struct PBNBJHAPDKL
	{
		public uint FGCMPAFPBJP;

		public uint KLCPEBDGJAM;

		public uint IOBNIOKFJGA;

		public uint INMJHGMCCGE;

		public uint EHKGOHJFMOM;

		public uint FCLFMAFMDNM;

		public uint FNKFCANHCLA;

		public CodecType PMHFJBGIOCN;

		public CodecType JFHDOOGKOIH;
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

	private PBNBJHAPDKL? m_movieInfoStruct;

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

	public int NCFIHHLJFME(double INBFJCPLLCJ, bool EIJJJNEBLLN)
	{
		if (m_movieInfoStruct.HasValue)
		{
			double num = INBFJCPLLCJ * m_movieFrameRate;
			num = (EIJJJNEBLLN ? (num % (double)m_movieInfoStruct.Value.FNKFCANHCLA) : Math.Min(num, m_movieInfoStruct.Value.FNKFCANHCLA - 1));
			return (int)num;
		}
		return 0;
	}

	private PBNBJHAPDKL? PCJDIFJBBFP(MovieInfo MEOPOEEEMLJ)
	{
		if (MEOPOEEEMLJ == null)
		{
			return null;
		}
		return new PBNBJHAPDKL
		{
			FGCMPAFPBJP = MEOPOEEEMLJ.width,
			KLCPEBDGJAM = MEOPOEEEMLJ.height,
			IOBNIOKFJGA = MEOPOEEEMLJ.dispWidth,
			INMJHGMCCGE = MEOPOEEEMLJ.dispHeight,
			EHKGOHJFMOM = MEOPOEEEMLJ.framerateN,
			FCLFMAFMDNM = MEOPOEEEMLJ.framerateD,
			FNKFCANHCLA = MEOPOEEEMLJ.totalFrames,
			PMHFJBGIOCN = MEOPOEEEMLJ.codecType,
			JFHDOOGKOIH = MEOPOEEEMLJ.alphaCodecType
		};
	}

	public bool IAADOJFFOCN(MovieInfo MEOPOEEEMLJ)
	{
		if (!IsMovieInfoReady || MEOPOEEEMLJ == null)
		{
			return false;
		}
		return PCJDIFJBBFP(MEOPOEEEMLJ).Equals(m_movieInfoStruct);
	}

	public void GMOLADNJBKC(MovieInfo MEOPOEEEMLJ)
	{
		PBNBJHAPDKL? movieInfoStruct = PCJDIFJBBFP(MEOPOEEEMLJ);
		if (MEOPOEEEMLJ != null && !movieInfoStruct.Equals(m_movieInfoStruct))
		{
			m_movieInfoStruct = movieInfoStruct;
			m_movieFrameRate = (double)m_movieInfoStruct.Value.EHKGOHJFMOM / (double)m_movieInfoStruct.Value.FCLFMAFMDNM;
			m_clipDuration = (double)m_movieInfoStruct.Value.FNKFCANHCLA * 1000.0 / (double)m_movieInfoStruct.Value.EHKGOHJFMOM;
		}
	}
}
