using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFPJPCOMKPA : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class ACOPMFPINLN
	{
		public uint MJBLFKOOPJB;

		public bool MDBPGKKLLEG;

		public ACOPMFPINLN(uint PKKBGPMCCOA, bool EDBGJOMPJKN = false)
		{
			MJBLFKOOPJB = PKKBGPMCCOA;
			MDBPGKKLLEG = EDBGJOMPJKN;
		}
	}

	private ACOPMFPINLN EJFHMMNEHPP;

	private uint PKKBGPMCCOA;

	private PGHHLLCJJJH DBFNPPNBMAB;

	private List<uint> OPPOEIPJCPP = new List<uint>();

	private List<LAJIEEJDPAC> OELAPIEBNGG = new List<LAJIEEJDPAC>();

	private uint APNGBFFFEIG;

	private bool KNFHBMKMKGJ;

	private string LAHNGIBLOEF = "";

	private AJKNCHEJGEA PIGOEBAJFGD;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text PNDCIAEAIHM;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private Text LDIMAGLOLCN;

	private void EFICINCBBCD()
	{
		APNGBFFFEIG = 0u;
		foreach (KeyValuePair<uint, CFOGLNCPGHF> item in Singleton<NFEBLKDCHJI>.Instance.OAEIBMFIPKK(PKKBGPMCCOA))
		{
			CFOGLNCPGHF value = item.Value;
			if (value != null && value.BNGMEMKFBKJ != -1 && value.BNGMEMKFBKJ == value.LNCLHBOGGNB)
			{
				APNGBFFFEIG++;
			}
		}
		ALECGJNLLNK.text = APNGBFFFEIG.ToString();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (KNFHBMKMKGJ && LobbyHelper.PGNKHAHKBGE)
		{
			CFEJKMMBNJO();
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	private void LLDCBMDGKEF()
	{
		PIGOEBAJFGD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			INFPEFNEJMB jCOMFDOMCBJ = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ;
			if (jCOMFDOMCBJ == null && DBFNPPNBMAB == null)
			{
				if (PIGOEBAJFGD != null)
				{
					PIGOEBAJFGD?.OFCHJEBIIKP();
				}
				PIGOEBAJFGD = null;
				PNDCIAEAIHM.text = "";
				KNFHBMKMKGJ = true;
			}
			else
			{
				string text = "";
				if (jCOMFDOMCBJ != null)
				{
					text = NJLJGIPKOMP.DPNHHMCGAOC(jCOMFDOMCBJ.OILMIAFPGAC);
				}
				else if (DBFNPPNBMAB != null)
				{
					text = NJLJGIPKOMP.DPNHHMCGAOC(LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(DBFNPPNBMAB.OBEPKIONOOC).DPNEGCDHJHI);
				}
				if (!(LAHNGIBLOEF == text))
				{
					LAHNGIBLOEF = text;
					if (text == string.Empty)
					{
						if (PIGOEBAJFGD != null)
						{
							PIGOEBAJFGD?.OFCHJEBIIKP();
						}
						PIGOEBAJFGD = null;
						PNDCIAEAIHM.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802035L).NHIJNFCHPLL.EFBNCCHMFCE, string.Format(0 + HOMJKCMHFCE.OEFJKLGKDEC(50)));
						KNFHBMKMKGJ = true;
					}
					else
					{
						PNDCIAEAIHM.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802035L).NHIJNFCHPLL.EFBNCCHMFCE, LAHNGIBLOEF);
					}
				}
			}
		}, null, -1);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public GFPJPCOMKPA(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			EJFHMMNEHPP = BLBAOLKJKLI.CEGOMBCLFEM as ACOPMFPINLN;
		}
	}

	[CompilerGenerated]
	private void MDAJHMNFBJB(object BPHHALPPCME)
	{
		INFPEFNEJMB jCOMFDOMCBJ = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ;
		if (jCOMFDOMCBJ == null && DBFNPPNBMAB == null)
		{
			if (PIGOEBAJFGD != null)
			{
				PIGOEBAJFGD?.OFCHJEBIIKP();
			}
			PIGOEBAJFGD = null;
			PNDCIAEAIHM.text = "";
			KNFHBMKMKGJ = true;
			return;
		}
		string text = "";
		if (jCOMFDOMCBJ != null)
		{
			text = NJLJGIPKOMP.DPNHHMCGAOC(jCOMFDOMCBJ.OILMIAFPGAC);
		}
		else if (DBFNPPNBMAB != null)
		{
			text = NJLJGIPKOMP.DPNHHMCGAOC(LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(DBFNPPNBMAB.OBEPKIONOOC).DPNEGCDHJHI);
		}
		if (LAHNGIBLOEF == text)
		{
			return;
		}
		LAHNGIBLOEF = text;
		if (text == string.Empty)
		{
			if (PIGOEBAJFGD != null)
			{
				PIGOEBAJFGD?.OFCHJEBIIKP();
			}
			PIGOEBAJFGD = null;
			PNDCIAEAIHM.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802035L).NHIJNFCHPLL.EFBNCCHMFCE, string.Format(0 + HOMJKCMHFCE.OEFJKLGKDEC(50)));
			KNFHBMKMKGJ = true;
		}
		else
		{
			PNDCIAEAIHM.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802035L).NHIJNFCHPLL.EFBNCCHMFCE, LAHNGIBLOEF);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (PIGOEBAJFGD != null)
		{
			PIGOEBAJFGD?.OFCHJEBIIKP();
		}
		PIGOEBAJFGD = null;
		foreach (LAJIEEJDPAC item in OELAPIEBNGG)
		{
			item.MHEEICBDOEE();
		}
		OELAPIEBNGG.Clear();
		KNFHBMKMKGJ = false;
	}

	private void NNKNCLEHBGL()
	{
		INFPEFNEJMB jCOMFDOMCBJ = Singleton<ELCLECKEIGP>.Instance.JCOMFDOMCBJ;
		if (jCOMFDOMCBJ != null)
		{
			LAHNGIBLOEF = NJLJGIPKOMP.DPNHHMCGAOC(jCOMFDOMCBJ.OILMIAFPGAC);
			PNDCIAEAIHM.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802035L).NHIJNFCHPLL.EFBNCCHMFCE, LAHNGIBLOEF);
			LLDCBMDGKEF();
		}
		else if (DBFNPPNBMAB != null)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(DBFNPPNBMAB.OBEPKIONOOC);
			LAHNGIBLOEF = NJLJGIPKOMP.DPNHHMCGAOC(dataById.DPNEGCDHJHI);
			PNDCIAEAIHM.text = string.Format(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(802031L).NHIJNFCHPLL.EFBNCCHMFCE, LAHNGIBLOEF);
		}
		else
		{
			PNDCIAEAIHM.text = "";
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PNDCIAEAIHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tip");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	[CompilerGenerated]
	private void HMDBONNGILP(object BPNAMLNEDMJ)
	{
		_ = 7uL;
		/*Error near IL_0002: Invalid field token*/;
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

	private void CFEJKMMBNJO()
	{
		if (KNFHBMKMKGJ)
		{
			KOOODOBOGBA.OFPKOLFGBEM nCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.Default;
			if (EJFHMMNEHPP != null && EJFHMMNEHPP.MDBPGKKLLEG)
			{
				nCIOMIIICEK = KOOODOBOGBA.OFPKOLFGBEM.BattleUI;
			}
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(810073), HOMJKCMHFCE.OEFJKLGKDEC(802042), null, (object BPNAMLNEDMJ) =>
			{
				_ = 7uL;
				/*Error near IL_0002: Invalid field token*/;
			}, ONFDAMPJGNA: true, nCIOMIIICEK);
		}
	}

	private void CNIIGPCEEBF()
	{
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		foreach (uint item in OPPOEIPJCPP)
		{
			ABPEMDLFANE dataById = LKPKEOCIFAI.KMNOENAKACL.GetDataById(item);
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(num));
			LAJIEEJDPAC lAJIEEJDPAC = null;
			if (num < OELAPIEBNGG.Count)
			{
				lAJIEEJDPAC = OELAPIEBNGG.get_Item(num);
			}
			else
			{
				lAJIEEJDPAC = new LAJIEEJDPAC(transform2);
				OELAPIEBNGG.Add(lAJIEEJDPAC);
			}
			lAJIEEJDPAC.PKBKGFGNFBL(dataById);
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (EJFHMMNEHPP == null)
		{
			return;
		}
		PKKBGPMCCOA = EJFHMMNEHPP.MJBLFKOOPJB;
		DBFNPPNBMAB = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		CKDLGCHNLHI cKDLGCHNLHI = null;
		if (DBFNPPNBMAB != null)
		{
			cKDLGCHNLHI = LKPKEOCIFAI.BFPKKDJDPEM.GetDataById(DBFNPPNBMAB.KBGGNOBOFFE);
		}
		if (cKDLGCHNLHI != null)
		{
			foreach (uint item in cKDLGCHNLHI.NCJEBBJBGDG)
			{
				OPPOEIPJCPP.Add(item);
			}
		}
		CNIIGPCEEBF();
		NNKNCLEHBGL();
		EFICINCBBCD();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
	}
}
