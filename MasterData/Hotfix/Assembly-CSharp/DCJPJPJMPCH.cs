using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DCJPJPJMPCH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IKBAPJDLNJL
	{
		public int INLLLLLKLDA;

		public List<uint> BLIFJGECOKJ;

		public IKBAPJDLNJL()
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
	}

	private int JFDBEBMJNEE;

	private List<uint> BLIFJGECOKJ;

	private Sprite PMMGGDNENDB;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator ECGHONOLNHH;

	private Button DFKHKPJCBEP;

	private GFButton GDAFPBPJKPG;

	private Text ACHMCPDFFNM;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private Image OLKINLKCMIE;

	private RectTransform MKGAEAEALML;

	private RectTransform EJGCIJONIMN;

	private GFButton GCJCMIONHLJ;

	private RectTransform EOPNBNLBOEJ;

	private RectTransform MLMBNPCKMNF;

	private void EJGBPOBICGA(GameObject ILBHDFODPJI)
	{
		ECGHONOLNHH.SetTrigger("Previous");
		JFDBEBMJNEE--;
		FKHCAEOLGDE();
		OOBMAFNFHCM();
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		NBJLFPDCGEO dataById = LKPKEOCIFAI.CGBMHPKFHMB.GetDataById(BLIFJGECOKJ.get_Item(JFDBEBMJNEE));
		string fMEGPAFPPMG = dataById.PAAGKCEAOCH;
		if (dataById.CEFNODENJHB != 0)
		{
			fMEGPAFPPMG = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD != 1) ? (dataById.PAAGKCEAOCH + "_Male") : (dataById.PAAGKCEAOCH + "_Female"));
		}
		if (PMMGGDNENDB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PMMGGDNENDB);
		}
		PMMGGDNENDB = Singleton<JIHMNDGPNMF>.Instance.FGLAHPHKOAM(fMEGPAFPPMG);
		OLKINLKCMIE.sprite = PMMGGDNENDB;
		ACHMCPDFFNM.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
		FDOBGAGLNAH();
	}

	private void NHJPAHAHKBO()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP.gameObject).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD.gameObject).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG.gameObject).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GCJCMIONHLJ.gameObject).onClick = null;
		Singleton<MessageSystemEx>.Instance.RemoveListener(9012u, JMMFKBAAGHE);
	}

	private void BFBDMFHFIJI(GameObject ILBHDFODPJI)
	{
		ECGHONOLNHH.SetTrigger("Previous");
		JFDBEBMJNEE++;
		FKHCAEOLGDE();
		OOBMAFNFHCM();
	}

	private void FAPICEEJJGF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = PMILMHECEJO;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP.gameObject).onClick = PMILMHECEJO;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD.gameObject).onClick = EJGBPOBICGA;
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG.gameObject).onClick = BFBDMFHFIJI;
		MHCKECCEIAH.DCCGIKDBLPO(GCJCMIONHLJ.gameObject).onClick = FHPGEPAHENI;
		Singleton<MessageSystemEx>.Instance.AddListener(9012u, JMMFKBAAGHE);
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MKGAEAEALML.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (MMCIMBBDCPD.CEGOMBCLFEM is IKBAPJDLNJL iKBAPJDLNJL)
		{
			JFDBEBMJNEE = iKBAPJDLNJL.INLLLLLKLDA;
			BLIFJGECOKJ = iKBAPJDLNJL.BLIFJGECOKJ;
		}
		if (BLIFJGECOKJ == null || BLIFJGECOKJ.Count <= 0)
		{
			OBBAHOMKLNP();
			return;
		}
		FAPICEEJJGF();
		JFDBEBMJNEE = Mathf.Clamp(JFDBEBMJNEE, 0, BLIFJGECOKJ.Count);
		FKHCAEOLGDE();
		OOBMAFNFHCM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		if (PMMGGDNENDB != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PMMGGDNENDB);
		}
		MKGAEAEALML.KJKHOEOBEPE(JLDANEKNAAH: false);
		NHJPAHAHKBO();
		base.FALCDMCOLAO();
	}

	private void FKHCAEOLGDE()
	{
		NDHJMEADGPD.KJKHOEOBEPE(JFDBEBMJNEE > 0);
		NMLPJKFKOEG.KJKHOEOBEPE(JFDBEBMJNEE + 1 < BLIFJGECOKJ.Count);
	}

	private void FHPGEPAHENI(GameObject ILBHDFODPJI)
	{
		uint iHCHOJFOAAJ = BLIFJGECOKJ.get_Item(JFDBEBMJNEE);
		if (Singleton<AccountNetCmdHandler>.Instance.JKCKOJMEAHE(iHCHOJFOAAJ))
		{
			Singleton<AccountNetCmdHandler>.Instance.KGMCFBHGJAF(iHCHOJFOAAJ);
		}
		else
		{
			Singleton<AccountNetCmdHandler>.Instance.LFCDCCDIMCJ(iHCHOJFOAAJ);
		}
	}

	public DCJPJPJMPCH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void FDOBGAGLNAH()
	{
		if (Singleton<AccountNetCmdHandler>.Instance.JFLEJFGMJMF())
		{
			EJGCIJONIMN.KJKHOEOBEPE(JLDANEKNAAH: true);
			MLMBNPCKMNF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			EJGCIJONIMN.KJKHOEOBEPE(JLDANEKNAAH: false);
			MLMBNPCKMNF.KJKHOEOBEPE(JLDANEKNAAH: true);
			EOPNBNLBOEJ.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.JKCKOJMEAHE(BLIFJGECOKJ.get_Item(JFDBEBMJNEE)));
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
		MKGAEAEALML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LoadingAction");
		EJGCIJONIMN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Rolling");
		GCJCMIONHLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Choose");
		EOPNBNLBOEJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgChoose");
		MLMBNPCKMNF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Choose");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PMILMHECEJO(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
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

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JMMFKBAAGHE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FDOBGAGLNAH();
	}
}
