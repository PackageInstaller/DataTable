using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;

public class IJGDCNGANCO : KJHCBGLKHPJ, IAOOPEPOJDO, HJMBKBNJAML
{
	private string HGGENPIFEMD;

	private string AFEDEBELCEG;

	private string OENFMODDPAG;

	private string AIEDOIMCHJF;

	private string LELJJIPCNJL;

	private HEBCIGFNFDA OHPCDOGHLLA;

	private HEBCIGFNFDA OFJLBPOHJHM;

	private HEBCIGFNFDA CIBOLHPEDPB;

	private HEBCIGFNFDA AKKBBAKFIKK;

	private HEBCIGFNFDA LJNNDMEGLCL;

	private int AGJGCDIDOIH;

	private const float NMMIFANMMCJ = 4.38f;

	private const float MFLIJLOCBHG = -90f;

	private void HCHOEKNIIAB(GameObject OEHBJHOIKDN)
	{
		if (DIMLPEDMIBI.KEDJINKIKOB != null)
		{
			Transform parent = DIMLPEDMIBI.PECNJHLPLBO.transform.Find("Root_M");
			OEHBJHOIKDN.transform.SetParent(parent);
			OEHBJHOIKDN.transform.localScale = Vector3.one;
			OEHBJHOIKDN.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
			float y = 0.01f;
			OEHBJHOIKDN.transform.localPosition = new Vector3(0f, y, 0f);
			ALMAKCGEHGE();
		}
	}

	public override void Destroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000010u, MKBFMANMLJL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000045u, DADHLKICMNO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000046u, AGIJDOHHGLD);
		OHPCDOGHLLA = null;
		OFJLBPOHJHM = null;
		CIBOLHPEDPB = null;
		AKKBBAKFIKK = null;
		LJNNDMEGLCL = null;
	}

	private void BGLNBFFIDJO()
	{
		//IL_0050: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xBD*/;
		}
		if ((int)/*Error near IL_0052: Stack underflow*/ != (ushort)/*Error near IL_0050: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (uint.MaxValue > uint.MaxValue)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error near IL_0057: Unknown opcode: 0x24*/;
	}

	public IJGDCNGANCO()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(2000010u, MKBFMANMLJL);
		Singleton<MessageSystemEx>.Instance.AddListener(2000045u, DADHLKICMNO);
		Singleton<MessageSystemEx>.Instance.AddListener(2000046u, AGIJDOHHGLD);
	}

	private void MKBFMANMLJL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		float num = (float)DIMLPEDMIBI.MAOHHLJACDI.JJBHJHOIKJJ.LLJCOCNNEHL.OJPKHAAKDPM * 0.01f;
		float duration = (float)LKPKEOCIFAI.FNDKCHDODEH.DDPMPGNLIGA / 1000f;
		if (OHPCDOGHLLA.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			BPNAMLNEDMJ.transform.DOScale(Vector3.one * num / 4.38f, duration);
		}
	}

	private void ALMAKCGEHGE()
	{
		bool flag = ECIONBNMFJI(AGJGCDIDOIH, CKGMLKHKBNH.OverloadState) || ECIONBNMFJI(AGJGCDIDOIH, CKGMLKHKBNH.ShortCircuitState);
		OHPCDOGHLLA?.PCBBFPHFMNJ(!ECIONBNMFJI(AGJGCDIDOIH, CKGMLKHKBNH.ShortCircuitState));
		OFJLBPOHJHM?.PCBBFPHFMNJ(flag);
		CIBOLHPEDPB?.PCBBFPHFMNJ(ECIONBNMFJI(AGJGCDIDOIH, CKGMLKHKBNH.RunningState) && !flag);
		AKKBBAKFIKK?.PCBBFPHFMNJ(ECIONBNMFJI(AGJGCDIDOIH, CKGMLKHKBNH.OverloadState));
		LJNNDMEGLCL?.PCBBFPHFMNJ(ECIONBNMFJI(AGJGCDIDOIH, CKGMLKHKBNH.StandbyState) && !flag);
	}

	private void AGIJDOHHGLD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OHPCDOGHLLA.CBBBACEDFIK();
		OFJLBPOHJHM.CBBBACEDFIK();
		CIBOLHPEDPB.CBBBACEDFIK();
		AKKBBAKFIKK.CBBBACEDFIK();
		LJNNDMEGLCL.CBBBACEDFIK();
	}

	public void LBDLCCAFBDM(IKDBLFHJGFF IMKMEEMFBJP)
	{
		BGLNBFFIDJO();
	}

	public override void Init()
	{
	}

	public void HKNEPIEJNNK(IKDBLFHJGFF IMKMEEMFBJP)
	{
		GINOEKLFEFC();
	}

	private void MFBFGCBBBDP(GameObject OEHBJHOIKDN)
	{
		if (DIMLPEDMIBI.KEDJINKIKOB != null)
		{
			float num = (ECIONBNMFJI(AGJGCDIDOIH, CKGMLKHKBNH.UnactivatedState) ? ((float)LKPKEOCIFAI.FNDKCHDODEH.EBFCKOGICOI * 0.01f) : ((float)DIMLPEDMIBI.MAOHHLJACDI.JJBHJHOIKJJ.LLJCOCNNEHL.OJPKHAAKDPM * 0.01f));
			OEHBJHOIKDN.transform.SetParent(DIMLPEDMIBI.FMFKPIGFEJD);
			OEHBJHOIKDN.transform.localScale = Vector3.one * num / 4.38f;
			OEHBJHOIKDN.transform.localRotation = Quaternion.Euler(new Vector3(0f, -90f, 0f));
			float y = 0.01f;
			OEHBJHOIKDN.transform.localPosition = new Vector3(0f, y, 0f);
			ALMAKCGEHGE();
		}
	}

	private void GINOEKLFEFC()
	{
		HGGENPIFEMD = "Assets/ArtsResource/Effect/Effect_sum/scene_darkzone/dz_respond.prefab";
		AFEDEBELCEG = "Assets/ArtsResource/Effect/Effect_sum/scene_darkzone/dz_machinery_od.prefab";
		OENFMODDPAG = "Assets/ArtsResource/Effect/Effect_sum/scene_darkzone/dz_car_lightGreen.prefab";
		AIEDOIMCHJF = "Assets/ArtsResource/Effect/Effect_sum/scene_darkzone/dz_car_lightRed.prefab";
		LELJJIPCNJL = "Assets/ArtsResource/Effect/Effect_sum/scene_darkzone/dz_car_Yellow.prefab";
		OHPCDOGHLLA = new HEBCIGFNFDA(HGGENPIFEMD, MFBFGCBBBDP);
		OFJLBPOHJHM = new HEBCIGFNFDA(AFEDEBELCEG, HCHOEKNIIAB);
		CIBOLHPEDPB = new HEBCIGFNFDA(OENFMODDPAG, HCHOEKNIIAB);
		AKKBBAKFIKK = new HEBCIGFNFDA(AIEDOIMCHJF, HCHOEKNIIAB);
		LJNNDMEGLCL = new HEBCIGFNFDA(LELJJIPCNJL, HCHOEKNIIAB);
		OHPCDOGHLLA.CBBBACEDFIK();
		OFJLBPOHJHM.CBBBACEDFIK();
		CIBOLHPEDPB.CBBBACEDFIK();
		AKKBBAKFIKK.CBBBACEDFIK();
		LJNNDMEGLCL.CBBBACEDFIK();
	}

	public void PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		if (IPGDKGJKDNO.FJLCJIEGCKC.Equals(GNGCBBDALLC.EventState))
		{
			AGJGCDIDOIH = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			ALMAKCGEHGE();
		}
	}

	private void DADHLKICMNO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0050: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Unknown opcode: 0xBD*/;
		}
		if ((int)/*Error near IL_0052: Stack underflow*/ != (ushort)/*Error near IL_0050: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (uint.MaxValue > uint.MaxValue)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 7;
		/*Error near IL_0057: Unknown opcode: 0x24*/;
	}

	public bool ECIONBNMFJI(int DCNCKLOKFJM, CKGMLKHKBNH PLLGHJIBPNG)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
