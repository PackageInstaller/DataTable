using System;
using CommonFrameWork;
using UnityEngine;

public class NAKHAENFFFN : NAJPGFAPCFK
{
	private enum CBAEPCLMGBK
	{
		None,
		Birth,
		Die,
		Result,
		Overlay
	}

	private enum MJAAEFNCAIG
	{
		Camera,
		AnimationPlay
	}

	private float HANPKNHMLMP;

	private MJAAEFNCAIG PFFEPKKDGOM;

	private static int MAGGOODKOPC(AMOLJFDNBBA KEHEMJICONB, CBAEPCLMGBK EPBHEGNPPCP)
	{
		if (KEHEMJICONB.KGBIFCPGPFN.Length > 0)
		{
			for (int i = 0; i < KEHEMJICONB.KGBIFCPGPFN.Length; i++)
			{
				if (KEHEMJICONB.KGBIFCPGPFN[i] == (int)EPBHEGNPPCP)
				{
					if (i >= KEHEMJICONB.JHJOFGBAFME.Length || i < 0)
					{
						NKPCJIMOOLG.HCACLDKOOCC($"数据读取超出上限！当前index{i},buffPerformId{KEHEMJICONB.BJHIGAPDGBP},battleBuffData.camera_time长度{KEHEMJICONB.JHJOFGBAFME.Length},battleBuffData.camera_time长度{KEHEMJICONB.JHJOFGBAFME.Length}");
					}
					return KEHEMJICONB.JHJOFGBAFME[i];
				}
			}
		}
		return 0;
	}

	public NAKHAENFFFN()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void Update()
	{
		HANPKNHMLMP -= Time.deltaTime;
	}

	public void Start(MLGCBFDMNPA LBAGFFMFJLC, GCENHIFKCIF NOKEFCCMOLA)
	{
		HANPKNHMLMP = 0f;
		PFFEPKKDGOM = MJAAEFNCAIG.Camera;
		AMOLJFDNBBA aMOLJFDNBBA = null;
		FEAOJHGABFL fEAOJHGABFL = null;
		switch (NOKEFCCMOLA.BMNIEEOHEIA)
		{
		case GCENHIFKCIF.LOMKAGNKDEP.AddBuff:
			aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(NOKEFCCMOLA.MGENFCLAJHM.MCECGOJNAPA);
			fEAOJHGABFL = LBAGFFMFJLC.DKOAFMOOAJI.PICEMFNAOGB(NOKEFCCMOLA.MGENFCLAJHM.GPNEDNDNELJ);
			HANPKNHMLMP = MAGGOODKOPC(aMOLJFDNBBA, CBAEPCLMGBK.Birth);
			break;
		case GCENHIFKCIF.LOMKAGNKDEP.RemoveBuff:
			aMOLJFDNBBA = LKPKEOCIFAI.CICLFFFIHLA(NOKEFCCMOLA.LLKMDLBHLIO.MCECGOJNAPA);
			fEAOJHGABFL = LBAGFFMFJLC.DKOAFMOOAJI.PICEMFNAOGB(NOKEFCCMOLA.LLKMDLBHLIO.GPNEDNDNELJ);
			if (aMOLJFDNBBA.NEGMJAKGHMH != 0)
			{
				HANPKNHMLMP = aMOLJFDNBBA.NEGMJAKGHMH;
				PFFEPKKDGOM = MJAAEFNCAIG.AnimationPlay;
			}
			else
			{
				HANPKNHMLMP = MAGGOODKOPC(aMOLJFDNBBA, CBAEPCLMGBK.Die);
			}
			break;
		}
		bool flag = fEAOJHGABFL != null && fEAOJHGABFL.GCHCFOFNLBB(PLGJGJFGKAP.RealInvisible) && !fEAOJHGABFL.CIPDHFAMGLP;
		IKLOPGBMBPM.OONAGIBANIC(NOKEFCCMOLA);
		if (PFFEPKKDGOM == MJAAEFNCAIG.Camera && (flag || Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto))
		{
			HANPKNHMLMP = 0f;
		}
		else if (HANPKNHMLMP > 0f)
		{
			HANPKNHMLMP /= 60f;
			if (PFFEPKKDGOM == MJAAEFNCAIG.Camera && fEAOJHGABFL != null && fEAOJHGABFL.BNFMIPDHKBK == Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG)
			{
				LBAGFFMFJLC.DBKDFKOEEIF.SendMessage(221037u, fEAOJHGABFL.BHHDFGNPJGE.DNDDFBCEICN, HANPKNHMLMP);
			}
		}
	}

	public static bool JNBJEFODFNO(GCENHIFKCIF NOKEFCCMOLA)
	{
		return NOKEFCCMOLA.BMNIEEOHEIA switch
		{
			GCENHIFKCIF.LOMKAGNKDEP.AddBuff => MAGGOODKOPC(LKPKEOCIFAI.CICLFFFIHLA(NOKEFCCMOLA.MGENFCLAJHM.MCECGOJNAPA), CBAEPCLMGBK.Birth) > 0, 
			GCENHIFKCIF.LOMKAGNKDEP.RemoveBuff => MAGGOODKOPC(LKPKEOCIFAI.CICLFFFIHLA(NOKEFCCMOLA.LLKMDLBHLIO.MCECGOJNAPA), CBAEPCLMGBK.Die) > 0, 
			GCENHIFKCIF.LOMKAGNKDEP.TriggerBuff => MAGGOODKOPC(LKPKEOCIFAI.CICLFFFIHLA(NOKEFCCMOLA.IPJGEMPJICC.MCECGOJNAPA), AJFOGMHMNKB((DMCBMMMKJEJ)NOKEFCCMOLA.IPJGEMPJICC.FIHAHJCKALH)) > 0, 
			_ => false, 
		};
	}

	private static CBAEPCLMGBK AJFOGMHMNKB(DMCBMMMKJEJ MBLDMOCLAII)
	{
		return MBLDMOCLAII switch
		{
			DMCBMMMKJEJ.eTriggerBirth => CBAEPCLMGBK.Birth, 
			DMCBMMMKJEJ.eTriggerDie => CBAEPCLMGBK.Die, 
			DMCBMMMKJEJ.eTriggerOverlay => CBAEPCLMGBK.Overlay, 
			DMCBMMMKJEJ.eTriggerResult => CBAEPCLMGBK.Result, 
			_ => throw new NotImplementedException($"不支持的相机类型！{MBLDMOCLAII}"), 
		};
	}

	public bool CHBHOPHEGHL()
	{
		return HANPKNHMLMP <= 0f;
	}
}
