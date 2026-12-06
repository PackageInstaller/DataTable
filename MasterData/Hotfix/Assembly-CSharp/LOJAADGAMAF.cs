using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using MiniGames.Motorcycle;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOJAADGAMAF : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class CAOCJNKIKIE
	{
		public uint DJNFMGONDPM;

		public uint KDABBICNPDJ;

		public CAOCJNKIKIE(uint ALGICAGLJKD, uint DNFIFPEJNHB)
		{
			DJNFMGONDPM = ALGICAGLJKD;
			KDABBICNPDJ = DNFIFPEJNHB;
		}
	}

	[CompilerGenerated]
	private sealed class KOKGCMEGPPC
	{
		public LOJAADGAMAF _003C_003E4__this;

		public bool hasNewGun;

		public KOKGCMEGPPC()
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

		internal void ALOKMHOLONK(object O)
		{
			_003C_003E4__this.LCJBOPKNICI.KJKHOEOBEPE(hasNewGun);
		}
	}

	private uint DJNFMGONDPM;

	public static uint KDABBICNPDJ;

	private KCGABDGICPG EJHHACEDMEB;

	public FIIHKPPPKLA HODCKBLKPNL;

	private uint JGCHJNDCACB;

	public static IFHGDIKDEGJ LFEJAICLDNI;

	private List<ADFBDBFJBMD> OKNJLNKCBIC = new List<ADFBDBFJBMD>();

	private List<PCOIEMKJPAB> DIPGNKBCAPN = new List<PCOIEMKJPAB>();

	private KHPEGFKDONB DOGCCHEHBDP;

	private LPHOAMLFKBO BGKAMJBGKJB;

	private DAKLOAKEMHN FGJABKONFKB;

	private HJPAFCDCFJC JEAAIOJAIKG;

	private int AOLANLMLLOG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild NHGCAFMAPNM;

	private ScrollListChild GGIENCDOACG;

	private ScrollListChild KHFAMDPFPMI;

	private ScrollListChild GAJCGCHCEIH;

	private ScrollListChild IALLMOMEMCL;

	private RectTransform LCJBOPKNICI;

	private ScrollListChild EHLOINFHPOP;

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		if (AOLANLMLLOG == 0)
		{
			DOGCCHEHBDP?.AGHHMENBCAK(IDJOLHPECMD: false);
			DOGCCHEHBDP?.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		else if (AOLANLMLLOG == 1)
		{
			BGKAMJBGKJB?.AGHHMENBCAK(IDJOLHPECMD: false);
			BGKAMJBGKJB?.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		else if (AOLANLMLLOG == 2)
		{
			FGJABKONFKB?.AGHHMENBCAK(IDJOLHPECMD: false);
			FGJABKONFKB?.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		else if (AOLANLMLLOG == 3)
		{
			JEAAIOJAIKG?.AGHHMENBCAK(IDJOLHPECMD: false);
			JEAAIOJAIKG?.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		LEBPNPGNHAL(AOLANLMLLOG);
	}

	public void LEBPNPGNHAL(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE == 3 && !NIEFAACEEPN())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(530065));
			return;
		}
		AOLANLMLLOG = JFDBEBMJNEE;
		for (int i = 0; i < OKNJLNKCBIC.Count; i++)
		{
			OKNJLNKCBIC.get_Item(i).KBHKCIHMBBK(i == JFDBEBMJNEE);
		}
		NHGCAFMAPNM.KJKHOEOBEPE(JFDBEBMJNEE == 0);
		GGIENCDOACG.KJKHOEOBEPE(JFDBEBMJNEE == 1);
		KHFAMDPFPMI.KJKHOEOBEPE(JFDBEBMJNEE == 2);
		GAJCGCHCEIH.KJKHOEOBEPE(JFDBEBMJNEE == 3);
		switch (JFDBEBMJNEE)
		{
		case 0:
			if (DOGCCHEHBDP == null)
			{
				Transform iIHMKDNGOAA3 = NHGCAFMAPNM.GHHMGPGKEBD();
				DOGCCHEHBDP = new KHPEGFKDONB(iIHMKDNGOAA3);
				DKBEAICPIBB(iIHMKDNGOAA3);
			}
			DOGCCHEHBDP.PKBKGFGNFBL(this, LFEJAICLDNI);
			break;
		case 1:
			if (BGKAMJBGKJB == null)
			{
				Transform iIHMKDNGOAA2 = GGIENCDOACG.GHHMGPGKEBD();
				BGKAMJBGKJB = new LPHOAMLFKBO(iIHMKDNGOAA2);
				DKBEAICPIBB(iIHMKDNGOAA2);
			}
			BGKAMJBGKJB.PKBKGFGNFBL(this);
			break;
		case 2:
			if (FGJABKONFKB == null)
			{
				Transform iIHMKDNGOAA4 = KHFAMDPFPMI.GHHMGPGKEBD();
				FGJABKONFKB = new DAKLOAKEMHN(iIHMKDNGOAA4);
				DKBEAICPIBB(iIHMKDNGOAA4);
			}
			FGJABKONFKB.PKBKGFGNFBL(this, LFEJAICLDNI);
			break;
		case 3:
			if (JEAAIOJAIKG == null)
			{
				Transform iIHMKDNGOAA = GAJCGCHCEIH.GHHMGPGKEBD();
				JEAAIOJAIKG = new HJPAFCDCFJC(iIHMKDNGOAA);
				DKBEAICPIBB(iIHMKDNGOAA);
			}
			JEAAIOJAIKG.PKBKGFGNFBL();
			break;
		}
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private bool KNKJBCBNCEG(uint NAJIIMOICOE)
	{
		PLJKGHBCCNC dataById = LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(NAJIIMOICOE);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - HODCKBLKPNL.PJGLDKEOBNI;
		uint num2 = dataById.AONOBFFFPFK * 60;
		bool num3 = num >= 0 && num >= num2;
		bool flag = Singleton<GAIMAAJAEGN>.Instance.JBCLJKHDFHI(NAJIIMOICOE);
		return num3 & flag;
	}

	public bool NIEFAACEEPN()
	{
		foreach (uint item in LKPKEOCIFAI.DECDAEHLEBB.GetDataById(LFEJAICLDNI.KGGMGNODPBD).BJHIGAPDGBP)
		{
			if (LKPKEOCIFAI.JJHGCBJDOEL.GetDataById(item).PAPJDGEPNMB == 2 && KNKJBCBNCEG(item))
			{
				return true;
			}
		}
		return false;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA).onClick = FFIHABJCMFF;
		MLMKNPCIAIB(DCEIPOEGDNK.OnReceiveMotorcycleInfo, MJGKMDEEGLJ);
		MLMKNPCIAIB(OCCHHEPOCNL.ThemeActivitySubmoduleEnd, EDKKFGOPADF);
		if (MMCIMBBDCPD.CEGOMBCLFEM is CAOCJNKIKIE cAOCJNKIKIE)
		{
			DJNFMGONDPM = cAOCJNKIKIE.DJNFMGONDPM;
			KDABBICNPDJ = cAOCJNKIKIE.KDABBICNPDJ;
		}
		else
		{
			DJNFMGONDPM = 18001u;
			KDABBICNPDJ = 1801u;
		}
		EJHHACEDMEB = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		if (EJHHACEDMEB == null)
		{
			return;
		}
		MFNFLIEADHP dataById = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(EJHHACEDMEB.FNFIJGALEAC);
		if (dataById == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, uint> item in dataById.IHKPHLFBMKJ)
		{
			if (item.Key == MotorcycleGameManager.moduleId)
			{
				JGCHJNDCACB = item.Value;
				break;
			}
		}
		HODCKBLKPNL = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.HOADMGEFGNP[MotorcycleGameManager.moduleId]);
		if (HODCKBLKPNL != null)
		{
			long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (num >= HODCKBLKPNL.PJGLDKEOBNI && num < HODCKBLKPNL.DPNEGCDHJHI)
			{
				Singleton<GAIMAAJAEGN>.Instance.LLCOGEEMFGA(KDABBICNPDJ);
			}
			LFEJAICLDNI = LKPKEOCIFAI.KBLFLAJMEKK.GetDataById(JGCHJNDCACB);
			for (int i = 0; i < 4; i++)
			{
				ADFBDBFJBMD aDFBDBFJBMD = new ADFBDBFJBMD(IALLMOMEMCL.GHHMGPGKEBD());
				aDFBDBFJBMD.PKBKGFGNFBL(this, i);
				OKNJLNKCBIC.Add(aDFBDBFJBMD);
			}
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void EDKKFGOPADF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			throw /*Error near IL_0003: Stack underflow*/;
		}
		_ = 305275904;
		/*Error near IL_0022: Unknown opcode: 0xF8*/;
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DOGCCHEHBDP?.MHEEICBDOEE();
		BGKAMJBGKJB?.MHEEICBDOEE();
		FGJABKONFKB?.MHEEICBDOEE();
		JEAAIOJAIKG?.MHEEICBDOEE();
		PDAMNNPCIGP.IMKGPOMMNEO();
	}

	private void FFIHABJCMFF(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public LOJAADGAMAF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void GCDBPAGFKID()
	{
		KOKGCMEGPPC CS_0024_003C_003E8__locals5 = new KOKGCMEGPPC();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		List<uint> list = Singleton<GAIMAAJAEGN>.Instance.DPADONIHPJJ();
		CS_0024_003C_003E8__locals5.hasNewGun = list != null && list.Count > 0;
		if (CS_0024_003C_003E8__locals5.hasNewGun)
		{
			foreach (PCOIEMKJPAB item in DIPGNKBCAPN)
			{
				item.AGHHMENBCAK(IDJOLHPECMD: false);
			}
			for (int i = 0; i < list.Count; i++)
			{
				PCOIEMKJPAB pCOIEMKJPAB = null;
				if (i < DIPGNKBCAPN.Count)
				{
					pCOIEMKJPAB = DIPGNKBCAPN.get_Item(i);
				}
				else
				{
					pCOIEMKJPAB = new PCOIEMKJPAB(EHLOINFHPOP.GHHMGPGKEBD());
					DIPGNKBCAPN.Add(pCOIEMKJPAB);
				}
				pCOIEMKJPAB.AGHHMENBCAK(IDJOLHPECMD: true);
				pCOIEMKJPAB.PKBKGFGNFBL(list.get_Item(i));
			}
		}
		JMNKAHAFJKC(0.5f, (object O) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.LCJBOPKNICI.KJKHOEOBEPE(CS_0024_003C_003E8__locals5.hasNewGun);
		});
		Singleton<GAIMAAJAEGN>.Instance.ENOCFDDPMIC();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		NHGCAFMAPNM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Level_0");
		GGIENCDOACG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Talent_1");
		KHFAMDPFPMI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward_2");
		GAJCGCHCEIH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Ranking_3");
		IALLMOMEMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ListBtn");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		EHLOINFHPOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Tips");
	}

	public void OCNFPDPBFMF()
	{
		for (int i = 0; i < OKNJLNKCBIC.Count; i++)
		{
			OKNJLNKCBIC.get_Item(i).PKBKGFGNFBL(this, i);
		}
	}

	private void MJGKMDEEGLJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OCNFPDPBFMF();
		LEBPNPGNHAL(0);
		GCDBPAGFKID();
	}
}
