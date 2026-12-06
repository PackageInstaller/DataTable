using System.Collections.Generic;
using GF2.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public static class BMMDFPOMILL
{
	public static uint FAJJPGMEINL(JPIBEPHOMCD IJIGNHJKKIC, long MGCHOMNCHKJ)
	{
		if (IJIGNHJKKIC == null)
		{
			return 0u;
		}
		GEDOJPFMCMG gEDOJPFMCMG = IJIGNHJKKIC.FCEHIPINJJN(MGCHOMNCHKJ);
		if (gEDOJPFMCMG == null)
		{
			foreach (HCMEGELGGDA item in IJIGNHJKKIC.IJELEMFGGKK())
			{
				if (item.GPNEDNDNELJ == MGCHOMNCHKJ)
				{
					gEDOJPFMCMG = item;
					break;
				}
			}
		}
		if (gEDOJPFMCMG == null)
		{
			return 0u;
		}
		if (gEDOJPFMCMG is IMIPKEGHHMP { FOIFPEFLIJN: not null, FOIFPEFLIJN: var cEAEFDODDFO })
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(cEAEFDODDFO.LMDNLBCMGBO);
			if (dataById != null && dataById.JAIEIHPFGKG != 0)
			{
				Dictionary<uint, uint> dictionary = dataById.CLNBDIDKEEM(cEAEFDODDFO.HJAMBANEMFE);
				if (dictionary != null)
				{
					foreach (uint value in dictionary.Values)
					{
						HPFJCIFGOAF dataById2 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(value);
						if (dataById2 != null && dataById2.HPCJHAGGGNI == 2)
						{
							return dataById2.NLAPNGKEJNJ;
						}
					}
				}
			}
		}
		return 0u;
	}

	public static void EAFKFOIONPD(GameObject NALJIOEJJML, uint JACONMNICNN, uint NDJBNOBLPJJ)
	{
		EAFKFOIONPD(NALJIOEJJML, JACONMNICNN, null, NDJBNOBLPJJ);
	}

	private static void LOHFLALLNFC(GameObject IGGGAMCABOJ, int GBIBGBLNKHN)
	{
		MNJKDKHNFHM(IGGGAMCABOJ, GBIBGBLNKHN);
	}

	private static bool MNJKDKHNFHM(GameObject IGGGAMCABOJ, int GBIBGBLNKHN)
	{
		PlayableDirector component = IGGGAMCABOJ.GetComponent<PlayableDirector>();
		if (component == null || component.playableAsset == null)
		{
			return false;
		}
		bool result = false;
		foreach (PlayableBinding output in component.playableAsset.outputs)
		{
			if (!(output.sourceObject is TrackAsset trackAsset))
			{
				continue;
			}
			foreach (TimelineClip clip in trackAsset.GetClips())
			{
				if (clip.asset is LoadMiscEffectClip loadMiscEffectClip && loadMiscEffectClip.CurrentMiscId != GBIBGBLNKHN)
				{
					loadMiscEffectClip.NHDGEAMENKG(GBIBGBLNKHN);
					result = true;
				}
			}
		}
		return result;
	}

	private static void EAFKFOIONPD(GameObject NALJIOEJJML, uint JACONMNICNN, Dictionary<uint, uint> AFEFPPJKINJ, uint? NDJBNOBLPJJ)
	{
		if (NALJIOEJJML == null)
		{
			return;
		}
		ICMGGFJPHLD component = NALJIOEJJML.GetComponent<ICMGGFJPHLD>();
		if (component == null)
		{
			return;
		}
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(JACONMNICNN);
		if (dataById == null)
		{
			return;
		}
		if (dataById.NINIOLIDBLO != 0 && NDJBNOBLPJJ.HasValue)
		{
			AFEFPPJKINJ = dataById.CLNBDIDKEEM(NDJBNOBLPJJ.Value);
		}
		if (dataById.NINIOLIDBLO != 0 && AFEFPPJKINJ != null)
		{
			foreach (KeyValuePair<uint, uint> item in AFEFPPJKINJ)
			{
				HPFJCIFGOAF dataById2 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item.Value);
				if (dataById2 != null && dataById2.HPCJHAGGGNI == 2)
				{
					int gBIBGBLNKHN = (int)dataById2.NLAPNGKEJNJ;
					component.JJGCEIJEIPI(gBIBGBLNKHN);
					LOHFLALLNFC(NALJIOEJJML, gBIBGBLNKHN);
					return;
				}
			}
		}
		if (component.MEPOIMACGMM(out var GBIBGBLNKHN))
		{
			component.JJGCEIJEIPI(GBIBGBLNKHN);
			LOHFLALLNFC(NALJIOEJJML, GBIBGBLNKHN);
		}
	}

	public static void EAFKFOIONPD(GameObject NALJIOEJJML, uint JACONMNICNN, Dictionary<uint, uint> AFEFPPJKINJ)
	{
		EAFKFOIONPD(NALJIOEJJML, JACONMNICNN, AFEFPPJKINJ, null);
	}
}
