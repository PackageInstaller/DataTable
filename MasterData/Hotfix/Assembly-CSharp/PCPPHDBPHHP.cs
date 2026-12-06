using System;
using System.Collections.Generic;
using CommonFrameWork;
using DarkSpace;
using GF2.Message;
using UnityEngine;

public class PCPPHDBPHHP : JIIDFEPFEID
{
	private Vector3 EGOIEJMOLJG;

	private Vector3 PHKPCLCBDEL;

	private HEBCIGFNFDA INALAJOHIGB;

	private BulletConfig FJIDPAEGPCN;

	private float KMFNIOKKHED;

	private float MOJBENPHPJG;

	private bool ODLJPABCGND;

	private List<OANIHDEJCNP> KPOGOJNMBEG;

	private void FMDNPOFOAAN(BDMBBEEBBJP JFOOMIGHDBP, int MNMPFGBEPLO, int CDNPBBCEPAO)
	{
		if (JFOOMIGHDBP.DIMLPEDMIBI.ILMDGPGDHBI(PIMILFHPNJI.ChestNode, out var DBJOIDADKOE))
		{
			new DNJBEJGCEKM(101035u, 0L, new DKGHIIBCMMF(MNMPFGBEPLO, DFOHHLDOJHC: false, DBJOIDADKOE.position)).LOICCCNFFCA();
			if (CDNPBBCEPAO != 0)
			{
				new DNJBEJGCEKM(101035u, 0L, new OMJMMCOALNI(CDNPBBCEPAO, LBFHNIPAJJH: false, DBJOIDADKOE.position)).LOICCCNFFCA();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1000004u, JFOOMIGHDBP, MNMPFGBEPLO);
		}
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (ODLJPABCGND)
		{
			return;
		}
		KMFNIOKKHED += PHLIBECGKMO;
		float num = ((!(KMFNIOKKHED < MOJBENPHPJG)) ? 1f : Mathf.Clamp01(KMFNIOKKHED / MOJBENPHPJG));
		switch (FJIDPAEGPCN.BulletRouteType)
		{
		case HDGFIKLJCIO.Line:
		{
			Vector3 position2 = Vector3.Lerp(PHKPCLCBDEL, EGOIEJMOLJG, num);
			if (INALAJOHIGB.MPLBMOBPADA(out var BPNAMLNEDMJ2))
			{
				BPNAMLNEDMJ2.transform.position = position2;
			}
			break;
		}
		case HDGFIKLJCIO.Curve:
		{
			float num2 = FJIDPAEGPCN.Curve.Evaluate(num);
			Vector3 position = Vector3.Lerp(PHKPCLCBDEL, EGOIEJMOLJG, num);
			position.y += num2;
			if (INALAJOHIGB.MPLBMOBPADA(out var BPNAMLNEDMJ))
			{
				BPNAMLNEDMJ.transform.position = position;
			}
			break;
		}
		}
		if (num >= 1f || BEECOFBHHJL >= 0.99f)
		{
			ODLJPABCGND = true;
			EILNODGKALP();
			FMDNPOFOAAN(HPEIKBOCHAI.CJFMKBOELMI, (int)FJIDPAEGPCN.DamagePercent, 0);
		}
	}

	protected override void HEDCNIKFCDC()
	{
		ODLJPABCGND = false;
		INALAJOHIGB = DMAIBPDOCDD.DABDNJPPGPF.ILOPAGHKMLE(FJIDPAEGPCN.BulletPath);
		if (HPEIKBOCHAI.MFNJDMDKFLP.DIMLPEDMIBI.MPLBMOBPADA(out var BPNAMLNEDMJ) && null != BPNAMLNEDMJ.GetComponent<DzEntityMono>())
		{
			if (HPEIKBOCHAI.MFNJDMDKFLP.DIMLPEDMIBI.ILMDGPGDHBI(FJIDPAEGPCN.StartLogicPoint, out var DBJOIDADKOE))
			{
				PHKPCLCBDEL = DBJOIDADKOE.position;
			}
		}
		else
		{
			PHKPCLCBDEL = HPEIKBOCHAI.MFNJDMDKFLP.DIMLPEDMIBI.EKJFIIHOJHE();
		}
		if (HPEIKBOCHAI.CJFMKBOELMI.DIMLPEDMIBI.MPLBMOBPADA(out var _) && null != BPNAMLNEDMJ.GetComponent<DzEntityMono>())
		{
			if (HPEIKBOCHAI.CJFMKBOELMI.DIMLPEDMIBI.ILMDGPGDHBI(FJIDPAEGPCN.EndLogicPoint, out var DBJOIDADKOE2))
			{
				EGOIEJMOLJG = DBJOIDADKOE2.position;
			}
		}
		else
		{
			EGOIEJMOLJG = HPEIKBOCHAI.CJFMKBOELMI.DIMLPEDMIBI.EKJFIIHOJHE();
		}
		if (INALAJOHIGB.MPLBMOBPADA(out var BPNAMLNEDMJ3))
		{
			BPNAMLNEDMJ3.transform.rotation = Quaternion.LookRotation(HPEIKBOCHAI.MFNJDMDKFLP.KFBECIBMOEF.JILALONNJLE.KEDKDBNFCJF);
		}
		if (FJIDPAEGPCN.PlayOnSurface)
		{
			EGOIEJMOLJG = DJNMCDNMBEA(PHKPCLCBDEL, EGOIEJMOLJG, HPEIKBOCHAI.CJFMKBOELMI);
		}
		float magnitude = (EGOIEJMOLJG - PHKPCLCBDEL).magnitude;
		MOJBENPHPJG = magnitude / FJIDPAEGPCN.Velocity;
		KMFNIOKKHED = 0f;
		FAPBOPGOAMP();
	}

	private void FAPBOPGOAMP()
	{
		foreach (DzEffectConfig fireEffect in FJIDPAEGPCN.FireEffectList)
		{
			LKODBJLPIEC lKODBJLPIEC = DMAIBPDOCDD.NBAOPNIFJJL.NKPLDDEDIKP();
			lKODBJLPIEC.OFODMNLFFGO(PHKPCLCBDEL);
			KPOGOJNMBEG.Add(DMAIBPDOCDD.NBAOPNIFJJL.ALKPHMHCNPG(fireEffect.EffectId, lKODBJLPIEC));
		}
	}

	public PCPPHDBPHHP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private Vector3 DJNMCDNMBEA(Vector3 CONEILLICCH, Vector3 IHGGDAAAJIO, BDMBBEEBBJP IEELGIJIDAL)
	{
		RaycastHit[] array = new RaycastHit[32];
		if (IEELGIJIDAL != null && IEELGIJIDAL.DIMLPEDMIBI != null)
		{
			Vector3 nNPJDFNAOIN = IHGGDAAAJIO - CONEILLICCH;
			int num = KBEBLHEANKM.PFFFIPBMDJH(CONEILLICCH, 10000f, KBEBLHEANKM.KAELPOHMDKC(), nNPJDFNAOIN, array);
			if (num > 0)
			{
				int num2 = Math.Min(num, array.Length);
				Transform parent = IEELGIJIDAL.DIMLPEDMIBI.FMFKPIGFEJD;
				for (int i = 0; i < num2; i++)
				{
					if (array[i].transform != null && array[i].transform.IsChildOf(parent))
					{
						return array[i].point;
					}
				}
			}
		}
		return IHGGDAAAJIO;
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		DMAIBPDOCDD.DABDNJPPGPF.KILOEBOMGKG(FJIDPAEGPCN.BulletPath, INALAJOHIGB);
		foreach (OANIHDEJCNP item in KPOGOJNMBEG)
		{
			DMAIBPDOCDD.NBAOPNIFJJL.DBNCPILBMEF(item.CGGKBCLLMFM);
		}
	}

	private void EILNODGKALP()
	{
		foreach (DzEffectConfig hitEffect in FJIDPAEGPCN.HitEffectList)
		{
			LKODBJLPIEC lKODBJLPIEC = DMAIBPDOCDD.NBAOPNIFJJL.NKPLDDEDIKP();
			lKODBJLPIEC.OFODMNLFFGO(EGOIEJMOLJG);
			KPOGOJNMBEG.Add(DMAIBPDOCDD.NBAOPNIFJJL.ALKPHMHCNPG(hitEffect.EffectId, lKODBJLPIEC));
		}
	}
}
