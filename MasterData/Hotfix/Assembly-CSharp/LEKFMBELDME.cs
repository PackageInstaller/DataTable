using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class LEKFMBELDME : NIDNNLOIEEE, KHGLMFEDMKD, JCMIIHNGEBA, IAOOPEPOJDO
{
	public const uint PNLKMPMLPBJ = 402u;

	private bool JHGMLCNMIFL;

	private bool MLIBLMJMPMN;

	private bool MKEGJNEMMOG;

	private const int CAIENDKAGOB = 60;

	private const int BNMANJPLGJP = 300;

	private Transform HJFBPCHGGLP;

	private Transform CDCEGJIHJNL;

	private float KLKFDOIGEPM;

	private float PLNBBDBPFCI;

	private float OOIJJJPFGLH = 45f;

	private float EIHNINPMFAJ;

	private float KIFLDKEMDEC;

	private float HDHBKOOFGDE;

	private int KBNPJGNPMCF = 1;

	private float DNKPDBIFJJP = 30f;

	private float HMMMEOJMONM = 10f;

	private float JJMCIDMINJP;

	private bool LFGMGMKNEFE;

	public bool JJIGFMNEBLP;

	private Vector3 EHALGBPLEKO = Vector3.zero;

	private List<NOIBENINIII> PLDNADKNAIA = new List<NOIBENINIII>();

	public static bool JFAHOOGCILO = true;

	private HDPNPLCJOLL MFBILDNEGMP;

	private HDPNPLCJOLL LIEILKKDKMK;

	public event Action<uint> CGPFEIHBEDA;

	public void EPHDMPNNAAB(float HCBOLPJDEAL)
	{
		HMMMEOJMONM = HCBOLPJDEAL;
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		GNGCBBDALLC fJLCJIEGCKC = IPGDKGJKDNO.FJLCJIEGCKC;
		if (fJLCJIEGCKC == GNGCBBDALLC.StateChange)
		{
			uint num = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			HAAHKFCNJGC(402 == num);
		}
	}

	private HDPNPLCJOLL ALKPHMHCNPG(uint NDJODELPCEN, Vector3 HIBJHKBGELE)
	{
		OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(NDJODELPCEN);
		eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
		eFKLPICPEEE.OPADFCOKLIM = HIBJHKBGELE;
		return DMAIBPDOCDD.DFEEPCCOFGG.PADJHECFOCO(eFKLPICPEEE);
	}

	public override void LPGHBBNLIFA()
	{
		KIFLDKEMDEC = 0f;
		HDHBKOOFGDE = 0f;
	}

	public void FGEMEAAKNNJ(float PHLIBECGKMO)
	{
		if (!JHGMLCNMIFL)
		{
			return;
		}
		if (JJMCIDMINJP > 0f)
		{
			JJMCIDMINJP -= PHLIBECGKMO;
			if (JJMCIDMINJP <= 0f)
			{
				LFGMGMKNEFE = true;
				PLDNADKNAIA.Clear();
				JFIPJDHKONL(FACMABGMPMI: false);
			}
			return;
		}
		float num = KLKFDOIGEPM / 2f;
		HDHBKOOFGDE += (float)KBNPJGNPMCF * DNKPDBIFJJP * PHLIBECGKMO;
		if (HDHBKOOFGDE >= KIFLDKEMDEC + num)
		{
			HDHBKOOFGDE = KIFLDKEMDEC + num;
			KBNPJGNPMCF = -1;
		}
		else if (HDHBKOOFGDE <= KIFLDKEMDEC - num)
		{
			HDHBKOOFGDE = KIFLDKEMDEC - num;
			KBNPJGNPMCF = 1;
		}
		KHOMHJOLPKC(HDHBKOOFGDE);
		EHALGBPLEKO = PFKKKMDOOIM();
		if (LIEILKKDKMK.AFFJPPPMDLD())
		{
			LIEILKKDKMK.OJBADDCFKGM.IKFEKJOELCN(EHALGBPLEKO);
		}
		FPHGDKJCODL fPHGDKJCODL = new FPHGDKJCODL(EHALGBPLEKO, FMDDONDECMJ: PLNBBDBPFCI, MKEMAJFGGCH: Vector3.zero);
		bool flag = DMAIBPDOCDD.DDIEJIKCEEN.LKOGPJGLDIF(GAOIAFMJJNA.UnitCharacter, ref PLDNADKNAIA, fPHGDKJCODL);
		if (LFGMGMKNEFE)
		{
			LFGMGMKNEFE = false;
		}
		else if (flag && !JJIGFMNEBLP)
		{
			CGPFEIHBEDA?.Invoke(PLDNADKNAIA.get_Item(0).DECAHODEMEC);
			JJMCIDMINJP = HMMMEOJMONM;
			JFIPJDHKONL(FACMABGMPMI: true);
		}
	}

	public void CJINIBIHACP(int DHGMFPJDFNG, int KKLLNAOJDIL)
	{
		if (DHGMFPJDFNG == 0)
		{
			DHGMFPJDFNG = 60;
		}
		KLKFDOIGEPM = DHGMFPJDFNG;
		if (KKLLNAOJDIL == 0)
		{
			KKLLNAOJDIL = 300;
		}
		PLNBBDBPFCI = (float)KKLLNAOJDIL * 0.01f;
	}

	private void JFIPJDHKONL(bool FACMABGMPMI)
	{
		if (JJIGFMNEBLP != FACMABGMPMI)
		{
			JJIGFMNEBLP = FACMABGMPMI;
			if (JHGMLCNMIFL)
			{
				IDOCLMMMDFD();
			}
		}
	}

	public void OKGJPLHBPJC(KLEJAKJNEKA IMKMEEMFBJP)
	{
		if (IMKMEEMFBJP.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			HJFBPCHGGLP = NNHMLICPMJG(BPNAMLNEDMJ.transform, "FocusCamera");
			CDCEGJIHJNL = NNHMLICPMJG(BPNAMLNEDMJ.transform, "EffectPoint");
		}
		if (HJFBPCHGGLP == null)
		{
			HJFBPCHGGLP = DNCPDCJEAIG.DIMLPEDMIBI.FMFKPIGFEJD;
		}
		if (CDCEGJIHJNL == null)
		{
			CDCEGJIHJNL = DNCPDCJEAIG.DIMLPEDMIBI.FMFKPIGFEJD;
		}
		JJDKGFBKOHO(OOIJJJPFGLH);
		HAAHKFCNJGC(402 == DNCPDCJEAIG.EFNIKCHMADF.CAALNAJGKJO);
		HCHCCOBMPKJ(DMABCFMOFHP: true);
	}

	[Conditional("UNITY_EDITOR")]
	[Conditional("DEVELOPMENT_BUILD")]
	private static void GDGKDFECJPD(Vector3 OEKBDIEELED, float KKLLNAOJDIL, bool KFOLAJBBDIA)
	{
		if (JFAHOOGCILO && !(KKLLNAOJDIL <= 0f))
		{
			Color color = (KFOLAJBBDIA ? Color.red : Color.green);
			float num = (float)Math.PI / 12f;
			for (int i = 0; i < 24; i++)
			{
				float f = (float)i * num;
				float f2 = (float)(i + 1) * num;
				float num2 = Mathf.Cos(f) * KKLLNAOJDIL;
				float num3 = Mathf.Sin(f) * KKLLNAOJDIL;
				float num4 = Mathf.Cos(f2) * KKLLNAOJDIL;
				float num5 = Mathf.Sin(f2) * KKLLNAOJDIL;
				UnityEngine.Debug.DrawLine(OEKBDIEELED + new Vector3(num2, 0f, num3), OEKBDIEELED + new Vector3(num4, 0f, num5), color);
				UnityEngine.Debug.DrawLine(OEKBDIEELED + new Vector3(num2, num3, 0f), OEKBDIEELED + new Vector3(num4, num5, 0f), color);
				UnityEngine.Debug.DrawLine(OEKBDIEELED + new Vector3(0f, num2, num3), OEKBDIEELED + new Vector3(0f, num4, num5), color);
			}
		}
	}

	private void JIFJCJHEIFG()
	{
		if (MFBILDNEGMP.AFFJPPPMDLD())
		{
			MFBILDNEGMP.GCOIBHGFMOC();
			MFBILDNEGMP = default;
		}
		if (LIEILKKDKMK.AFFJPPPMDLD())
		{
			LIEILKKDKMK.GCOIBHGFMOC();
			LIEILKKDKMK = default;
		}
	}

	private HDPNPLCJOLL ALKPHMHCNPG(uint NDJODELPCEN, Transform HPJNLNJFDIB)
	{
		OCPKMAPNEAI eFKLPICPEEE = OCPKMAPNEAI.CPHAJOBJLKL(NDJODELPCEN);
		eFKLPICPEEE.IMJEPJKHLDA = OMJJHMKPEPB.Environment;
		eFKLPICPEEE.OPADFCOKLIM = HPJNLNJFDIB.position;
		eFKLPICPEEE.GFNPAGLLMBF = HPJNLNJFDIB;
		return DMAIBPDOCDD.DFEEPCCOFGG.PADJHECFOCO(eFKLPICPEEE);
	}

	public void LBDLCCAFBDM(KLEJAKJNEKA IMKMEEMFBJP)
	{
		HJFBPCHGGLP = null;
		CDCEGJIHJNL = null;
		HCHCCOBMPKJ(DMABCFMOFHP: false);
	}

	private void HAAHKFCNJGC(bool JDHOAKECOCE)
	{
		if (MLIBLMJMPMN != JDHOAKECOCE)
		{
			MLIBLMJMPMN = JDHOAKECOCE;
			CFFDNGHDHGO(MLIBLMJMPMN && MKEGJNEMMOG);
		}
	}

	public override void GCOIBHGFMOC()
	{
		CGPFEIHBEDA = null;
		JJIGFMNEBLP = false;
		JJMCIDMINJP = 0f;
		LFGMGMKNEFE = false;
		JIFJCJHEIFG();
	}

	private void HCHCCOBMPKJ(bool DMABCFMOFHP)
	{
		if (MKEGJNEMMOG != DMABCFMOFHP)
		{
			MKEGJNEMMOG = DMABCFMOFHP;
			CFFDNGHDHGO(MLIBLMJMPMN && MKEGJNEMMOG);
		}
	}

	private Transform NNHMLICPMJG(Transform NMMILDIJDLE, string AHEIGFLMOBP)
	{
		foreach (Transform item in NMMILDIJDLE)
		{
			if (item.name == AHEIGFLMOBP)
			{
				return item;
			}
			Transform transform2 = NNHMLICPMJG(item, AHEIGFLMOBP);
			if (transform2 != null)
			{
				return transform2;
			}
		}
		return null;
	}

	private void IDOCLMMMDFD()
	{
		if (MFBILDNEGMP.AFFJPPPMDLD())
		{
			MFBILDNEGMP.GCOIBHGFMOC();
			MFBILDNEGMP = default;
		}
		if (LIEILKKDKMK.AFFJPPPMDLD())
		{
			LIEILKKDKMK.GCOIBHGFMOC();
			LIEILKKDKMK = default;
		}
		if (JJIGFMNEBLP)
		{
			MFBILDNEGMP = ALKPHMHCNPG(1036u, CDCEGJIHJNL);
		}
		else
		{
			MFBILDNEGMP = ALKPHMHCNPG(1035u, CDCEGJIHJNL);
		}
	}

	private Vector3 PFKKKMDOOIM()
	{
		if (CDCEGJIHJNL == null)
		{
			return DNCPDCJEAIG.COAJIAIFHLN.EHHBOIHKAOJ;
		}
		Vector3 position = CDCEGJIHJNL.position;
		Vector3 vector = -CDCEGJIHJNL.up;
		if (vector.y >= -0.0001f)
		{
			return EHALGBPLEKO;
		}
		float num = (EIHNINPMFAJ - position.y) / vector.y;
		if (num < 0f)
		{
			return EHALGBPLEKO;
		}
		Vector3 result = position + vector * num;
		result.y = EIHNINPMFAJ;
		return result;
	}

	private void JJDKGFBKOHO(float HFDPEPLOOGA)
	{
		if (!(HJFBPCHGGLP == null))
		{
			Vector3 localEulerAngles = HJFBPCHGGLP.localEulerAngles;
			localEulerAngles.x = HFDPEPLOOGA;
			HJFBPCHGGLP.localEulerAngles = localEulerAngles;
		}
	}

	private void CFFDNGHDHGO(bool ECACABAAFDJ)
	{
		if (JHGMLCNMIFL != ECACABAAFDJ)
		{
			JHGMLCNMIFL = ECACABAAFDJ;
			if (JHGMLCNMIFL)
			{
				IDOCLMMMDFD();
			}
			else
			{
				JIFJCJHEIFG();
			}
		}
	}

	public void HKNEPIEJNNK(KLEJAKJNEKA IMKMEEMFBJP)
	{
	}

	private void KHOMHJOLPKC(float GNOCJFGCECL)
	{
		if (!(HJFBPCHGGLP == null))
		{
			Vector3 localEulerAngles = HJFBPCHGGLP.localEulerAngles;
			localEulerAngles.y = GNOCJFGCECL;
			HJFBPCHGGLP.localEulerAngles = localEulerAngles;
		}
	}
}
