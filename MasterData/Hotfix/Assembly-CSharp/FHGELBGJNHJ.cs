using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FHGELBGJNHJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BMKCDKLIGHE
	{
		public string GOLAOIABNFD;

		public string LFGKLDPELDJ;

		public List<IHDEDJNAGHI> LAHOJABDJGG;

		public bool HKIHKNCCDII;

		public static BMKCDKLIGHE GHMPEKMPECH()
		{
			BMKCDKLIGHE bMKCDKLIGHE = new BMKCDKLIGHE();
			bMKCDKLIGHE.GOLAOIABNFD = OAPJEDFGEFL.AJADEGGNPFD();
			bMKCDKLIGHE.LFGKLDPELDJ = HOMJKCMHFCE.OEFJKLGKDEC(2014017);
			LKPKEOCIFAI.HIDHLEPJIGK.ForcePreLoadAll();
			List<GFPGADKMNJM> list = LKPKEOCIFAI.HIDHLEPJIGK.GetList();
			List<IHDEDJNAGHI> list2 = new List<IHDEDJNAGHI>();
			int num = 0;
			foreach (GFPGADKMNJM item in list)
			{
				int num2 = LBKIEKEGODH.BHMFFFOAFPP(item.IHCHOJFOAAJ);
				num += num2;
				if (num2 > 0)
				{
					IHDEDJNAGHI iHDEDJNAGHI = new IHDEDJNAGHI();
					iHDEDJNAGHI.MOLMKCBPIAH = item.LOFOELMBDBM.EFBNCCHMFCE;
					iHDEDJNAGHI.PLOJGEPEHHL = num2;
					iHDEDJNAGHI.DLNMMODBIIJ = DMAIBPDOCDD.EEHCBCKHNHE?.DEBIEJODFLI(item.IHCHOJFOAAJ) ?? 0;
					iHDEDJNAGHI.GPCAEFFCAME = APCFNMEIDEM.CJNGONEAOEM("Handbook", item.HJANMMINPGN);
					iHDEDJNAGHI.IEHIOEDNFAH = item.HDLBLNMJEIF;
					list2.Add(iHDEDJNAGHI);
				}
			}
			list2.Sort((IHDEDJNAGHI x, IHDEDJNAGHI y) => x.IEHIOEDNFAH.CompareTo(y.IEHIOEDNFAH));
			bMKCDKLIGHE.LAHOJABDJGG = list2;
			int num3 = LBKIEKEGODH.BAPAIHDFGJK(DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>().ILBMFDOIADL ?? 0);
			bMKCDKLIGHE.HKIHKNCCDII = num3 == num;
			return bMKCDKLIGHE;
		}

		public BMKCDKLIGHE()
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

	public class IHDEDJNAGHI
	{
		public Sprite GPCAEFFCAME;

		public string MOLMKCBPIAH;

		public int DLNMMODBIIJ;

		public int PLOJGEPEHHL;

		public uint IEHIOEDNFAH;

		public IHDEDJNAGHI()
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

	private LuaBindingNew EBPOFLJGDIC;

	private Button DFKHKPJCBEP;

	private Text MDPHBEDHNFI;

	private Text BALPIFAECBK;

	private ScrollListChild PCPEKKAJAMJ;

	private Button GDAFPBPJKPG;

	private RectTransform MAEKIAIHGCF;

	public static void PGGIPMNNIKI()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESMapExploreDialog, BMKCDKLIGHE.GHMPEKMPECH());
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
		BMKCDKLIGHE bMKCDKLIGHE = MMCIMBBDCPD.CEGOMBCLFEM as BMKCDKLIGHE;
		AGAKLCLLJEN.MEGBENKDIPG(MDPHBEDHNFI, bMKCDKLIGHE.GOLAOIABNFD);
		AGAKLCLLJEN.MEGBENKDIPG(BALPIFAECBK, bMKCDKLIGHE.LFGKLDPELDJ);
		foreach (IHDEDJNAGHI item in bMKCDKLIGHE.LAHOJABDJGG)
		{
			MHGHPJBDMID mHGHPJBDMID = new MHGHPJBDMID(PCPEKKAJAMJ.JBJILGPFMHJ());
			mHGHPJBDMID.HACMGHNIMIE(item.GPCAEFFCAME);
			mHGHPJBDMID.MHCBHMHCEJC(item.MOLMKCBPIAH);
			mHGHPJBDMID.EFNODPDPDBH(item.DLNMMODBIIJ, item.PLOJGEPEHHL);
		}
		AGAKLCLLJEN.FPNPPHIPMGF(MAEKIAIHGCF, !bMKCDKLIGHE.HKIHKNCCDII);
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = GPHNFJHIPEF;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(DFKHKPJCBEP).onClick = null;
		PCPEKKAJAMJ.PNIJEOPHBEE();
	}

	public FHGELBGJNHJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		PCPEKKAJAMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mChild_ItemRoot");
		MAEKIAIHGCF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MaxTip");
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	private void GPHNFJHIPEF(GameObject BPNAMLNEDMJ)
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
}
