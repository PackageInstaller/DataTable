using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DNHBOFKLGFI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KODFCGLLJDL
	{
		public uint PKKBGPMCCOA;

		public KODFCGLLJDL(uint ILNPANNKKOB)
		{
			PKKBGPMCCOA = ILNPANNKKOB;
		}
	}

	private uint PKKBGPMCCOA;

	private List<uint> PLCAGMHNLFI = new List<uint>();

	private List<AAIPDFMDINK> FJCKKPPFOEF = new List<AAIPDFMDINK>();

	private MNFOJCIAPDF KFEEGFCGFDL;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MGCDCMJMBDC;

	private Text AEPFEKGHMFN;

	private Text NGEPFKOEING;

	private Text KILDEEGHNBB;

	private Text AOJLHNFJEGO;

	private Text LOHHCGPJGDK;

	private Text MDPHBEDHNFI;

	private Button GDAFPBPJKPG;

	private GFButton NJCKIDEJAKI;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform OPIAMCINHNL;

	private RectTransform HFGHFMJGDEH;

	private Button DFKHKPJCBEP;

	private RectTransform AMBBIFEDJAF;

	private Image LMOJAIEHJMC;

	[CompilerGenerated]
	private void BCCJPFICBNH(object ACCGGGPIHAM)
	{
		JLCIDIMLCKL(KFEEGFCGFDL);
	}

	private void DAMKHKPEJFA(GameObject PJIBLJBPEAO)
	{
		JGJNGOIAJJO();
	}

	private void JLCIDIMLCKL(MNFOJCIAPDF OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			RectTransform oPIAMCINHNL = OPIAMCINHNL;
			RectTransform hFGHFMJGDEH = HFGHFMJGDEH;
			RectTransform oIAPNLFMIFI = OIAPNLFMIFI.IIOABMACGMK.AJCPPGBMDJO();
			KBEBLHEANKM.NHIHGBJAPMN(oPIAMCINHNL, hFGHFMJGDEH, oIAPNLFMIFI);
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void JGJNGOIAJJO()
	{
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<NEKAKMKHKKP>(LODPNJFOIBN.UILobbyPartyPlotDetailsDialog) != null)
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyPartyPlotDetailsDialog);
			AMBBIFEDJAF.KJKHOEOBEPE(JLDANEKNAAH: false);
			KFEEGFCGFDL = null;
			DCAENPBLMJP();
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

	private void DCAENPBLMJP()
	{
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			FJCKKPPFOEF.get_Item(i).OIAPNLFMIFI.NKKEJDKGIKJ(FJCKKPPFOEF.get_Item(i).OIAPNLFMIFI == KFEEGFCGFDL);
		}
	}

	private void CFHIPHDPNFF(MNFOJCIAPDF OIAPNLFMIFI)
	{
		JGJNGOIAJJO();
		if (OIAPNLFMIFI.OLNJLCGMCGL)
		{
			PDOCNHDPILG.DLPJCGHFIBL(OIAPNLFMIFI.JBJLMBFMCAF);
			return;
		}
		KFEEGFCGFDL = OIAPNLFMIFI;
		DCAENPBLMJP();
		JLCIDIMLCKL(OIAPNLFMIFI);
		AMBBIFEDJAF.KJKHOEOBEPE(JLDANEKNAAH: true);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyPartyPlotDetailsDialog, new NEKAKMKHKKP.DOLEHFHJEMJ(OIAPNLFMIFI.PKKBGPMCCOA, OIAPNLFMIFI.OFJABDAKEHP));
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MGCDCMJMBDC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextDeco1");
		AEPFEKGHMFN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgTextDeco2");
		NGEPFKOEING = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgText1");
		KILDEEGHNBB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgText2");
		AOJLHNFJEGO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgText3");
		LOHHCGPJGDK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ImgText4");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		NJCKIDEJAKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GrpDetailsList");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		OPIAMCINHNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Viewport");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		AMBBIFEDJAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgClose");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = DAMKHKPEJFA;
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP).onClick = DAMKHKPEJFA;
		ButtonEventTriggerListener.GMBACJEEACH(NJCKIDEJAKI).onClick = DAMKHKPEJFA;
		PGHHLLCJJJH dataById = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		if (dataById == null)
		{
			return;
		}
		MDPHBEDHNFI.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
		INFPEFNEJMB iNFPEFNEJMB = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(PKKBGPMCCOA);
		if (iNFPEFNEJMB == null)
		{
			return;
		}
		KEBCNIKEMDF dataById2 = LKPKEOCIFAI.MDFGFLKABEF.GetDataById(PKKBGPMCCOA);
		if (dataById2 == null)
		{
			return;
		}
		PLCAGMHNLFI = dataById2.HLONONMPEDJ.ToList();
		for (int i = 0; i < PLCAGMHNLFI.Count; i++)
		{
			uint oFJABDAKEHP = PLCAGMHNLFI.get_Item(i);
			AAIPDFMDINK aAIPDFMDINK = new AAIPDFMDINK(FAALMOIFKAC.GHHMGPGKEBD());
			aAIPDFMDINK.PKBKGFGNFBL(this, PKKBGPMCCOA, oFJABDAKEHP, i, i == PLCAGMHNLFI.Count - 1, CFHIPHDPNFF);
			FJCKKPPFOEF.Add(aAIPDFMDINK);
			AOCNCHBALPK aOCNCHBALPK = iNFPEFNEJMB.JGEPCCONAPJ(oFJABDAKEHP);
			if (aOCNCHBALPK != null && aOCNCHBALPK.HKDJKMBBANP == AOCNCHBALPK.NNJBNKIHJJB.InProgress)
			{
				KFEEGFCGFDL = aAIPDFMDINK.OIAPNLFMIFI;
			}
		}
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object ACCGGGPIHAM) =>
		{
			JLCIDIMLCKL(KFEEGFCGFDL);
		});
		AMBBIFEDJAF.KJKHOEOBEPE(JLDANEKNAAH: false);
		LMOJAIEHJMC.sprite = APCFNMEIDEM.CBCCOEEJCOB("UIRes/Sprites/Lobby/Party/" + dataById.DJHKCIMONGH + "/Icon_LobbyParty_Y");
	}

	public void EAHNHAFKGJD()
	{
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			FJCKKPPFOEF.get_Item(i).OIAPNLFMIFI.EAHNHAFKGJD();
		}
	}

	public DNHBOFKLGFI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		if (MMCIMBBDCPD.CEGOMBCLFEM is KODFCGLLJDL kODFCGLLJDL)
		{
			PKKBGPMCCOA = kODFCGLLJDL.PKKBGPMCCOA;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		foreach (AAIPDFMDINK item in FJCKKPPFOEF)
		{
			item.Update();
		}
	}
}
