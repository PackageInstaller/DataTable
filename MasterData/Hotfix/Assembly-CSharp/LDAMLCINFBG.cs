using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LDAMLCINFBG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private GHFEFGAOKDF JPCDKDEOKMG;

	private List<GHFEFGAOKDF> BHBPFJPLJJH = new List<GHFEFGAOKDF>();

	private int JFDBEBMJNEE;

	private int DDBABMLLKEI;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator ECGHONOLNHH;

	private Button DFKHKPJCBEP;

	private GFButton GDAFPBPJKPG;

	private Text ACHMCPDFFNM;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Image OLKINLKCMIE;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public LDAMLCINFBG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			JPCDKDEOKMG = BLBAOLKJKLI.CEGOMBCLFEM as GHFEFGAOKDF;
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ECGHONOLNHH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnim_Root");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Close");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		OLKINLKCMIE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CG");
	}

	[CompilerGenerated]
	private void DEODLKPEBJP(GameObject MDLJCPCEJCM)
	{
		ECGHONOLNHH.SetTrigger("Previous");
		NDHJMEADGPD.gameObject.SetActive(value: true);
		NMLPJKFKOEG.gameObject.SetActive(value: true);
		JFDBEBMJNEE--;
		if (JFDBEBMJNEE <= 0)
		{
			NDHJMEADGPD.gameObject.SetActive(value: false);
		}
		string fMEGPAFPPMG = BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH;
		if (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).CEFNODENJHB)
		{
			fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH + "_Male") : (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH + "_Female"));
		}
		OLKINLKCMIE.sprite = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
		ACHMCPDFFNM.text = BHBPFJPLJJH.get_Item(JFDBEBMJNEE).LOFOELMBDBM.EFBNCCHMFCE;
		if (JFDBEBMJNEE + 1 >= BHBPFJPLJJH.Count)
		{
			NMLPJKFKOEG.gameObject.SetActive(value: false);
		}
		if (JFDBEBMJNEE < 0)
		{
			NDHJMEADGPD.gameObject.SetActive(value: false);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GEODFLMPBKA();
		FAPICEEJJGF();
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

	public void GEODFLMPBKA()
	{
		string fMEGPAFPPMG = JPCDKDEOKMG.PAAGKCEAOCH;
		if (JPCDKDEOKMG.CEFNODENJHB)
		{
			fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (JPCDKDEOKMG.PAAGKCEAOCH + "_Male") : (JPCDKDEOKMG.PAAGKCEAOCH + "_Female"));
		}
		OLKINLKCMIE.sprite = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
		ACHMCPDFFNM.text = JPCDKDEOKMG.LOFOELMBDBM.EFBNCCHMFCE;
		for (int i = 0; i < LKPKEOCIFAI.ANKPKFIGANJ.Count; i++)
		{
			GHFEFGAOKDF dataById = LKPKEOCIFAI.ANKPKFIGANJ.GetDataById(i + 1);
			if (!HOMJKCMHFCE.LCKCNCHCODK(dataById.IHCHOJFOAAJ, HOMJKCMHFCE.AMIMOHLAOML.ChapterCg))
			{
				continue;
			}
			JAFFCABNAIL dataById2 = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(dataById.PAPNJOHELJJ);
			if (dataById2 != null)
			{
				JIOFPMCDBFC dataById3 = LKPKEOCIFAI.HIOEBCDMLDJ.GetDataById(dataById2.NPBGNICOHNH);
				if (dataById3 != null && Singleton<DMDCDBLCFBL>.Instance.PPHKFFEDLOE(dataById3.INBEPFFJIJG) && (dataById2.FJPEDDJOIPP == 0 || Singleton<DMDCDBLCFBL>.Instance.DKHCKIGJIFC(dataById2.FJPEDDJOIPP)))
				{
					BHBPFJPLJJH.Add(dataById);
				}
			}
		}
		for (int j = 0; j < BHBPFJPLJJH.Count; j++)
		{
			if (JPCDKDEOKMG.BJHIGAPDGBP == BHBPFJPLJJH.get_Item(j).BJHIGAPDGBP)
			{
				JFDBEBMJNEE = j;
			}
		}
		DDBABMLLKEI = BHBPFJPLJJH.Count;
		NDHJMEADGPD.gameObject.SetActive(JFDBEBMJNEE > 0);
		NMLPJKFKOEG.gameObject.SetActive(JFDBEBMJNEE < DDBABMLLKEI - 1);
	}

	[CompilerGenerated]
	private void DPJGJPELBCN(GameObject MDLJCPCEJCM)
	{
		ECGHONOLNHH.SetTrigger("Next");
		NDHJMEADGPD.gameObject.SetActive(value: true);
		NMLPJKFKOEG.gameObject.SetActive(value: true);
		JFDBEBMJNEE++;
		if (JFDBEBMJNEE >= DDBABMLLKEI)
		{
			NMLPJKFKOEG.gameObject.SetActive(value: false);
		}
		string fMEGPAFPPMG = BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH;
		if (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).CEFNODENJHB)
		{
			fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH + "_Male") : (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH + "_Female"));
		}
		OLKINLKCMIE.sprite = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
		ACHMCPDFFNM.text = BHBPFJPLJJH.get_Item(JFDBEBMJNEE).LOFOELMBDBM.EFBNCCHMFCE;
		if (JFDBEBMJNEE + 1 >= BHBPFJPLJJH.Count)
		{
			NMLPJKFKOEG.gameObject.SetActive(value: false);
		}
		if (JFDBEBMJNEE <= 0)
		{
			NDHJMEADGPD.gameObject.SetActive(value: false);
		}
	}

	public void FAPICEEJJGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP.gameObject).onClick = (GameObject x) =>
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE6*/;
		};
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			ECGHONOLNHH.SetTrigger("Previous");
			NDHJMEADGPD.gameObject.SetActive(value: true);
			NMLPJKFKOEG.gameObject.SetActive(value: true);
			JFDBEBMJNEE--;
			if (JFDBEBMJNEE <= 0)
			{
				NDHJMEADGPD.gameObject.SetActive(value: false);
			}
			string fMEGPAFPPMG = BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH;
			if (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).CEFNODENJHB)
			{
				fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH + "_Male") : (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH + "_Female"));
			}
			OLKINLKCMIE.sprite = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
			ACHMCPDFFNM.text = BHBPFJPLJJH.get_Item(JFDBEBMJNEE).LOFOELMBDBM.EFBNCCHMFCE;
			if (JFDBEBMJNEE + 1 >= BHBPFJPLJJH.Count)
			{
				NMLPJKFKOEG.gameObject.SetActive(value: false);
			}
			if (JFDBEBMJNEE < 0)
			{
				NDHJMEADGPD.gameObject.SetActive(value: false);
			}
		};
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
		{
			ECGHONOLNHH.SetTrigger("Next");
			NDHJMEADGPD.gameObject.SetActive(value: true);
			NMLPJKFKOEG.gameObject.SetActive(value: true);
			JFDBEBMJNEE++;
			if (JFDBEBMJNEE >= DDBABMLLKEI)
			{
				NMLPJKFKOEG.gameObject.SetActive(value: false);
			}
			string fMEGPAFPPMG = BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH;
			if (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).CEFNODENJHB)
			{
				fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH + "_Male") : (BHBPFJPLJJH.get_Item(JFDBEBMJNEE).PAAGKCEAOCH + "_Female"));
			}
			OLKINLKCMIE.sprite = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
			ACHMCPDFFNM.text = BHBPFJPLJJH.get_Item(JFDBEBMJNEE).LOFOELMBDBM.EFBNCCHMFCE;
			if (JFDBEBMJNEE + 1 >= BHBPFJPLJJH.Count)
			{
				NMLPJKFKOEG.gameObject.SetActive(value: false);
			}
			if (JFDBEBMJNEE <= 0)
			{
				NDHJMEADGPD.gameObject.SetActive(value: false);
			}
		};
	}
}
