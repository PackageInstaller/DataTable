using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HDCOOGJKKBO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class JEJOJMIPOLK
	{
		public bool KPJMJDBIFAE;

		private int LDMIDNKDJKJ;

		public int LDGIGHCJCIM;

		public int IADMKIPHCDO;

		public Dictionary<uint, (uint oldLevel, uint newLevel)> HCPJEBLNBIP = new Dictionary<uint, (uint, uint)>();

		public List<(int id, int num)> GCLMOCACKOK = new List<(int, int)>();

		public (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) GPGEOHDFEAP;

		public (int level, bool limitMaxLv, bool maxLv, int lvExp, int lvUpExp) CAMAOABLGAD;

		public APDLGFBNGBI.KNNDFOAOGCB CLDCIEDKJKI;

		private static uint OGELOHDENEC(uint GOLBJICPKEE)
		{
			_ = 4;
			/*Error near IL_0001: Invalid field token*/;
		}

		public static JEJOJMIPOLK GHMPEKMPECH(DBIADKJGBHE BHEKFOOEJFF)
		{
			JEJOJMIPOLK jEJOJMIPOLK = new JEJOJMIPOLK();
			jEJOJMIPOLK.LDMIDNKDJKJ = BHEKFOOEJFF.LDGIGHCJCIM;
			jEJOJMIPOLK.LDGIGHCJCIM = BHEKFOOEJFF.JAJFNHGFEDC;
			RepeatedField<HKFJCDFKNEE> repeatedField = BHEKFOOEJFF.PIIDNCONMFJ;
			uint iADMKIPHCDO = 0u;
			if (repeatedField != null)
			{
				foreach (HKFJCDFKNEE item5 in repeatedField)
				{
					uint key = item5.OMPKIALFHKL;
					uint num = item5.HHBDKMMJLOC;
					uint num2 = item5.MIJAPCNLCFN;
					iADMKIPHCDO = num2 - num;
					uint item = OGELOHDENEC(num);
					uint item2 = OGELOHDENEC(num2);
					jEJOJMIPOLK.HCPJEBLNBIP.Add(key, (item, item2));
				}
			}
			jEJOJMIPOLK.IADMKIPHCDO = (int)iADMKIPHCDO;
			bool kPJMJDBIFAE = BHEKFOOEJFF.OFCHBADIANN == NGGGPEKFGBN.DarkovFinishWin;
			jEJOJMIPOLK.KPJMJDBIFAE = kPJMJDBIFAE;
			RepeatedField<GFMHELGNDJN> repeatedField2 = BHEKFOOEJFF.FJAMJGDPNMH;
			if (repeatedField2 != null)
			{
				foreach (GFMHELGNDJN item6 in repeatedField2)
				{
					foreach (FCCBPBKGKCN item7 in item6.OLDCFFCHHMK)
					{
						int item3 = item7.BJHIGAPDGBP;
						int item4 = item7.DNKINNAGKKE;
						jEJOJMIPOLK.GCLMOCACKOK.Add((item3, item4));
					}
				}
			}
			jEJOJMIPOLK.CLDCIEDKJKI = APDLGFBNGBI.KNNDFOAOGCB.GHMPEKMPECH(BHEKFOOEJFF);
			jEJOJMIPOLK.HHOEDCHECDG();
			return jEJOJMIPOLK;
		}

		private void HHOEDCHECDG()
		{
			GPGEOHDFEAP = DNGPEKOHODC.BPFMKFIILKJ(LDMIDNKDJKJ);
			CAMAOABLGAD = DNGPEKOHODC.BPFMKFIILKJ(LDMIDNKDJKJ + LDGIGHCJCIM);
		}
	}

	public class PJDMEKGAEFO : global::LKIEDBJHDOG<HDCOOGJKKBO>
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HDCOOGJKKBO> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			_ = (JEJOJMIPOLK)LCHDHKPOFMB;
			FFFGAJGEOLP.GIHKAGKCKEL.OEBJEIPIFFL();
		}

		public PJDMEKGAEFO()
		{
			//IL_0004: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[(uint)/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}
	}

	public class HJGLJGLJCPD : global::LKIEDBJHDOG<HDCOOGJKKBO>
	{
		public HJGLJGLJCPD()
		{
			//IL_0004: Invalid comparison between Unknown and F4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[(uint)/*Error near IL_0003: Stack underflow*/])
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HDCOOGJKKBO> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			FFFGAJGEOLP.GIHKAGKCKEL.PBFMBGPHDML();
			FFFGAJGEOLP.GIHKAGKCKEL.IFFCEFLLGJD(ECACABAAFDJ: true);
		}
	}

	private string MELALGMGEJO = "Next";

	private string JEGFBNDEBNN = "FadeIn";

	private JEJOJMIPOLK IOMDIIOAGPK;

	private global::KNKMJFCBJNF<HDCOOGJKKBO> FFFGAJGEOLP;

	private float FLHAKGGMMGI;

	private float NEBCDGGKCNO = 1f;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Button ENIHGNMFCMH;

	private LuaBindingNew HDBGMBJLMOJ;

	private LuaBindingNew IPCEAKKBMGL;

	private MFEPGLABGKH JJNCGNKCMFB;

	private NKDBOKOMHPP AKDCPPPEEEO;

	public void PBFMBGPHDML()
	{
		KNLOEPNJDIK.SetTrigger(MELALGMGEJO);
		AKDCPPPEEEO.AMBDFHAIBCE(IOMDIIOAGPK.GPGEOHDFEAP, IOMDIIOAGPK.CAMAOABLGAD, IOMDIIOAGPK.LDGIGHCJCIM);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public void FHMJGAGJHKO()
	{
		JEJOJMIPOLK iOMDIIOAGPK = IOMDIIOAGPK;
		if (iOMDIIOAGPK.KPJMJDBIFAE)
		{
			JJNCGNKCMFB.OGGCIBGBFGL(HOMJKCMHFCE.OEFJKLGKDEC(2025042));
			JJNCGNKCMFB.DCPKOOEEGKP(HOMJKCMHFCE.OEFJKLGKDEC(2025043));
			AKDCPPPEEEO.PBDPJEKKMCN(iOMDIIOAGPK.CLDCIEDKJKI);
		}
		else
		{
			JJNCGNKCMFB.OGGCIBGBFGL(HOMJKCMHFCE.OEFJKLGKDEC(2025049));
			JJNCGNKCMFB.DCPKOOEEGKP(HOMJKCMHFCE.OEFJKLGKDEC(2025050));
			AKDCPPPEEEO.MFJKODOFINF();
		}
		(int, bool, bool, int, int) gPGEOHDFEAP = IOMDIIOAGPK.GPGEOHDFEAP;
		AKDCPPPEEEO.BPDNOCHHGAC(gPGEOHDFEAP.Item1, gPGEOHDFEAP.Item3, gPGEOHDFEAP.Item2);
		(int, bool, bool, int, int) cAMAOABLGAD = IOMDIIOAGPK.CAMAOABLGAD;
		AKDCPPPEEEO.MLOAMGLJKDB(cAMAOABLGAD.Item1);
		AKDCPPPEEEO.EIDJPJBIIHA(ECACABAAFDJ: false);
		int iADMKIPHCDO = IOMDIIOAGPK.IADMKIPHCDO;
		AKDCPPPEEEO.OHJGIEDKEME(iADMKIPHCDO);
		foreach (KeyValuePair<uint, (uint, uint)> item3 in IOMDIIOAGPK.HCPJEBLNBIP)
		{
			uint key = item3.Key;
			uint item = item3.Value.Item1;
			uint item2 = item3.Value.Item2;
			if (item != item2)
			{
				AKDCPPPEEEO.AOKKALNKEJI(key, item, item2);
			}
		}
		List<(int, int)> gCLMOCACKOK = IOMDIIOAGPK.GCLMOCACKOK;
		AKDCPPPEEEO.JHHHKOENFAM(gCLMOCACKOK);
	}

	public void OEBJEIPIFFL()
	{
		JJNCGNKCMFB.AGHHMENBCAK(IDJOLHPECMD: true);
		AKDCPPPEEEO.AGHHMENBCAK(IDJOLHPECMD: false);
		KNLOEPNJDIK.SetTrigger(JEGFBNDEBNN);
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public HDCOOGJKKBO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JJNCGNKCMFB.MHEEICBDOEE();
		AKDCPPPEEEO.MHEEICBDOEE();
		AGAKLCLLJEN.IHDPIKDLLLP(ENIHGNMFCMH, MNHEJLIKPGH);
		ANONFFFAHIH.GCOIBHGFMOC(CBDAOOCJGCJ.Settlement);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ENIHGNMFCMH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Next");
		HDBGMBJLMOJ = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mTran_StepOne");
		IPCEAKKBMGL = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mTran_StepTwo");
		JJNCGNKCMFB = new MFEPGLABGKH(HDBGMBJLMOJ.transform);
		AKDCPPPEEEO = new NKDBOKOMHPP(IPCEAKKBMGL.transform);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		AKDCPPPEEEO.FJFODENCHCM(IOMDIIOAGPK.CLDCIEDKJKI.OJFHACJPLFB, IOMDIIOAGPK.CLDCIEDKJKI.CNIOEGCCLPJ);
	}

	protected override void CBNHIAGIGNK()
	{
		/*Error: stloc 114 (out-of-bounds)*/;
		_ = (uint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xBB*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		IOMDIIOAGPK = MMCIMBBDCPD.CEGOMBCLFEM as JEJOJMIPOLK;
		FFFGAJGEOLP = global::KNKMJFCBJNF<HDCOOGJKKBO>.CPHAJOBJLKL("UIESSettlementEndPanel", this, null, new PJDMEKGAEFO(), new HJGLJGLJCPD());
		AGAKLCLLJEN.IBMAIAPBOFM(ENIHGNMFCMH, MNHEJLIKPGH);
		FHMJGAGJHKO();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (IOMDIIOAGPK.KPJMJDBIFAE)
		{
			CGBMGEDJEOK.FHDBJEBELGP(230);
		}
		CGBMGEDJEOK.HOJGFFBKCPA(9000001);
		ANONFFFAHIH.KNENHEMPCIB(CBDAOOCJGCJ.Settlement);
		FFFGAJGEOLP.Start<PJDMEKGAEFO>(IOMDIIOAGPK);
	}

	public void MNHEJLIKPGH()
	{
		if (FFFGAJGEOLP.LNIBOOHEIAD == null)
		{
			if (Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false) == null)
			{
				OBBAHOMKLNP();
			}
		}
		else if (FFFGAJGEOLP.LNIBOOHEIAD is PJDMEKGAEFO)
		{
			FFFGAJGEOLP.OBOONDNMPED<HJGLJGLJCPD>();
		}
		else if (FFFGAJGEOLP.LNIBOOHEIAD is HJGLJGLJCPD && !(FLHAKGGMMGI + NEBCDGGKCNO > Time.realtimeSinceStartup) && Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false) == null && !Singleton<FFCPJMPJBKK>.Instance.LCAPOJKKDMC())
		{
			OBBAHOMKLNP();
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		AKDCPPPEEEO.FJFODENCHCM(IOMDIIOAGPK.CLDCIEDKJKI.OJFHACJPLFB, IOMDIIOAGPK.CLDCIEDKJKI.CNIOEGCCLPJ);
	}

	public void IFFCEFLLGJD(bool ECACABAAFDJ)
	{
		if (ECACABAAFDJ)
		{
			FLHAKGGMMGI = Time.realtimeSinceStartup;
		}
		AKDCPPPEEEO.AGHHMENBCAK(IDJOLHPECMD: true);
	}
}
