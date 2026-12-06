using System;
using GF.DarKov.ECS;
using UnityEngine.Timeline;

public static class CJPCMJHBJDB
{
	private const double BNIABPCCJMA = 0.01;

	private static bool EMHGLHDPIDD(TrackAsset IHHBGAMECID, float AJKFCPJPDHH, out TrackAsset GAIOGPDGNFJ, out TimelineClip HGDIDGGEMJF)
	{
		GAIOGPDGNFJ = null;
		HGDIDGGEMJF = null;
		if (IHHBGAMECID == null)
		{
			return false;
		}
		foreach (TimelineClip clip in IHHBGAMECID.GetClips())
		{
			if (clip.end > (double)AJKFCPJPDHH)
			{
				GAIOGPDGNFJ = IHHBGAMECID;
				HGDIDGGEMJF = clip;
				return true;
			}
		}
		foreach (TrackAsset childTrack in IHHBGAMECID.GetChildTracks())
		{
			if (EMHGLHDPIDD(childTrack, AJKFCPJPDHH, out GAIOGPDGNFJ, out HGDIDGGEMJF))
			{
				return true;
			}
		}
		return false;
	}

	public static float CBMJGHKNCOJ(TimelineAsset FMDMOPMBGMK, float ILCDJPJKMIA = 999f)
	{
		if (FMDMOPMBGMK == null)
		{
			return ILCDJPJKMIA;
		}
		DarKovTimelineLimitTrack darKovTimelineLimitTrack = EONHBGDOPLB(FMDMOPMBGMK);
		if (darKovTimelineLimitTrack == null)
		{
			return ILCDJPJKMIA;
		}
		foreach (TimelineClip clip in darKovTimelineLimitTrack.GetClips())
		{
			if (clip.asset is DarKovTimelineLengthAsset)
			{
				return 999f;
			}
		}
		return ILCDJPJKMIA;
	}

	public static void LIKOCAHFGKE(TimelineAsset FMDMOPMBGMK)
	{
	}

	public static bool BLKKLBOILJH(TimelineAsset FMDMOPMBGMK, out string MMIMCGDGAMJ)
	{
		MMIMCGDGAMJ = string.Empty;
		if (FMDMOPMBGMK == null)
		{
			return true;
		}
		float num = CBMJGHKNCOJ(FMDMOPMBGMK);
		foreach (TrackAsset rootTrack in FMDMOPMBGMK.GetRootTracks())
		{
			if (!(rootTrack is DarKovTimelineLimitTrack) && EMHGLHDPIDD(rootTrack, num, out var GAIOGPDGNFJ, out var HGDIDGGEMJF))
			{
				MMIMCGDGAMJ = $"[DarKovSkill] 时间线配置失败，轨道[{GAIOGPDGNFJ.name}]上的Clip[{HGDIDGGEMJF.displayName}]结束时间{HGDIDGGEMJF.end:F2}s超过限制{num:F2}s";
				return false;
			}
		}
		return true;
	}

	private static bool FIPLHKIGKKC(TrackAsset IHHBGAMECID, float AJKFCPJPDHH, ref string DKMPBDOFJNA)
	{
		bool flag = false;
		foreach (TimelineClip clip in IHHBGAMECID.GetClips())
		{
			if (DIDIIBGDMOD(clip, AJKFCPJPDHH))
			{
				flag = true;
				if (string.IsNullOrEmpty(DKMPBDOFJNA))
				{
					DKMPBDOFJNA = $"[DarKovSkill] Clip[{clip.displayName}]超过限制，已自动收敛到 {AJKFCPJPDHH:F2}s 以内。";
				}
			}
		}
		foreach (TrackAsset childTrack in IHHBGAMECID.GetChildTracks())
		{
			flag |= FIPLHKIGKKC(childTrack, AJKFCPJPDHH, ref DKMPBDOFJNA);
		}
		return flag;
	}

	public static bool EBPIDPIBLJK(TimelineAsset FMDMOPMBGMK, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = string.Empty;
		if (FMDMOPMBGMK == null)
		{
			return false;
		}
		float aJKFCPJPDHH = CBMJGHKNCOJ(FMDMOPMBGMK);
		bool flag = false;
		foreach (TrackAsset rootTrack in FMDMOPMBGMK.GetRootTracks())
		{
			if (!(rootTrack is DarKovTimelineLimitTrack))
			{
				flag |= FIPLHKIGKKC(rootTrack, aJKFCPJPDHH, ref DKMPBDOFJNA);
			}
		}
		return flag;
	}

	private static DarKovTimelineLimitTrack EONHBGDOPLB(TimelineAsset FMDMOPMBGMK)
	{
		if (FMDMOPMBGMK == null)
		{
			return null;
		}
		foreach (TrackAsset rootTrack in FMDMOPMBGMK.GetRootTracks())
		{
			if (rootTrack is DarKovTimelineLimitTrack result)
			{
				return result;
			}
		}
		return null;
	}

	private static bool DIDIIBGDMOD(TimelineClip LPGLJLFKGKP, float AJKFCPJPDHH)
	{
		if (LPGLJLFKGKP == null || LPGLJLFKGKP.end <= (double)AJKFCPJPDHH)
		{
			return false;
		}
		double num = LPGLJLFKGKP.start;
		double num2 = Math.Max(0.0, (double)AJKFCPJPDHH - 0.01);
		if (num > num2)
		{
			num = num2;
		}
		double val = Math.Max(0.01, (double)AJKFCPJPDHH - num);
		double num3 = Math.Min(LPGLJLFKGKP.duration, val);
		if (num + num3 > (double)AJKFCPJPDHH)
		{
			num3 = Math.Max(0.01, (double)AJKFCPJPDHH - num);
		}
		LPGLJLFKGKP.start = num;
		LPGLJLFKGKP.duration = num3;
		return true;
	}

	public static bool HABBAMPOKFP(TrackAsset IHHBGAMECID, out string DKMPBDOFJNA)
	{
		DKMPBDOFJNA = string.Empty;
		if (IHHBGAMECID == null)
		{
			return false;
		}
		TimelineAsset timelineAsset = IHHBGAMECID.timelineAsset;
		if (timelineAsset == null)
		{
			return false;
		}
		float aJKFCPJPDHH = CBMJGHKNCOJ(timelineAsset);
		return FIPLHKIGKKC(IHHBGAMECID, aJKFCPJPDHH, ref DKMPBDOFJNA);
	}
}
