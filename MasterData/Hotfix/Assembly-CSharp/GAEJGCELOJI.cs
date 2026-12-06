using System;
using Google.Protobuf.Collections;
using UnityEngine;

public static class GAEJGCELOJI
{
	private const float BMGJNKPPOCF = 0.01f;

	public static GLADPLIGBDG LCDPGLOIAGK(HNDKFHMLPJD OHOBGIGFMNL, Action JJKNCOLEFOO)
	{
		if (OHOBGIGFMNL == null)
		{
			return null;
		}
		CNEANJAGBHH cNEANJAGBHH = (CNEANJAGBHH)OHOBGIGFMNL.PAPJDGEPNMB;
		RepeatedField<int> repeatedField = OHOBGIGFMNL.OHONBAIHFMB;
		switch (cNEANJAGBHH)
		{
		case CNEANJAGBHH.DelayOnce:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new DKEOBHMMBPC(repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.Interval:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new BHBBPOGBKKM(repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.OnBulletHit:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new CFGPJOBEKOK((JPJJPPCBAON)repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.OnHitByBullet:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new JGMDJGNBNCH((JPJJPPCBAON)repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.OnBuffStack:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 2))
			{
				return null;
			}
			return new EKHLKIGKHFA((uint)repeatedField[0], repeatedField[1], JJKNCOLEFOO);
		case CNEANJAGBHH.OnBuffRemove:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new KEFBMNIOBDB((uint)repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.OnTriggerCollision:
		{
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 8))
			{
				return null;
			}
			int fJGNLLKNIHD = repeatedField[0];
			Vector3 mICLJJNHJEA = new Vector3(repeatedField[1], repeatedField[2], repeatedField[3]) * 0.01f;
			Vector3 mKEMAJFGGCH = new Vector3(repeatedField[4], repeatedField[5], repeatedField[6]) * 0.01f;
			GKLICMGGPHN ePNAJOFADGP = (GKLICMGGPHN)repeatedField[7];
			return new HKDNJOMJOKI((JJHIGFGHGMP)fJGNLLKNIHD, mICLJJNHJEA, mKEMAJFGGCH, ePNAJOFADGP, JJKNCOLEFOO);
		}
		case CNEANJAGBHH.OnElementProgressMax:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new FPGPBIKHFOG(repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.OnUseRecoverItem:
			return new PPGOJIFCHBD(JJKNCOLEFOO);
		case CNEANJAGBHH.OnKill:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new EGPILIGFJEO((JPJJPPCBAON)repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.OnAttributeChange:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 4))
			{
				return null;
			}
			return new FJIONIABBGK((GALDBLLJGCD)repeatedField[0], repeatedField[1], (LIAFBIKIECM)repeatedField[2], repeatedField[3], JJKNCOLEFOO);
		case CNEANJAGBHH.OnFatalDamage:
			return new PCOEPLHFIHE(JJKNCOLEFOO);
		case CNEANJAGBHH.OnUseActiveSkill:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new LNBLIJIJJBD((uint)repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.OnAimStateChange:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new MPJPFFIEAAA(repeatedField[0] != 0, JJKNCOLEFOO);
		case CNEANJAGBHH.OnEncounteredObstacle:
			return new PEFEOJHKJML(JJKNCOLEFOO);
		case CNEANJAGBHH.OnAnyElementProgressIncrease:
			return new DGCNACNAEGH(JJKNCOLEFOO);
		case CNEANJAGBHH.OnNearbyDeathCount:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 3))
			{
				return null;
			}
			return new OJNPCODNKEE((float)repeatedField[0] * 0.01f, repeatedField[1], (GKLICMGGPHN)repeatedField[2], JJKNCOLEFOO);
		case CNEANJAGBHH.OnMoveDistance:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new NBOGBMFMMCE((float)repeatedField[0] * 0.01f, JJKNCOLEFOO);
		case CNEANJAGBHH.OnTakeDamage:
			if (!JHALEJIMINO(OHOBGIGFMNL, repeatedField, 1))
			{
				return null;
			}
			return new JBGJDGOLBON((AHOBCJEFNJF)repeatedField[0], JJKNCOLEFOO);
		case CNEANJAGBHH.OnCure:
			return new OFJNGELIIFO(JJKNCOLEFOO);
		case CNEANJAGBHH.OnUseProjectileItem:
			return new KPOCNIPGNEI(JJKNCOLEFOO);
		case CNEANJAGBHH.OnShoot:
			return new BPLBDPHPFAK(JJKNCOLEFOO);
		case CNEANJAGBHH.OnBeforeDealDamage:
			return new HDADIOAMJEO(JJKNCOLEFOO);
		default:
			Debug.LogError($"TriggerConfigParser 未知触发类型 type={OHOBGIGFMNL.PAPJDGEPNMB} id={OHOBGIGFMNL.IHCHOJFOAAJ}");
			return null;
		}
	}

	private static bool JHALEJIMINO(HNDKFHMLPJD OHOBGIGFMNL, RepeatedField<int> PDHMIFOADMN, int CCFNJIAIHMB)
	{
		if (PDHMIFOADMN == null || PDHMIFOADMN.Count < CCFNJIAIHMB)
		{
			Debug.LogError($"TriggerConfigParser 参数不足 id={OHOBGIGFMNL.IHCHOJFOAAJ} type={OHOBGIGFMNL.PAPJDGEPNMB} 需要{CCFNJIAIHMB}个,实际{PDHMIFOADMN?.Count ?? 0}个");
			return false;
		}
		return true;
	}
}
