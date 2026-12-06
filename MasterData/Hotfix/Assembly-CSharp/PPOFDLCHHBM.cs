using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PPOFDLCHHBM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private int NKIPCGKANJB;

	private List<GLHEEMAHMHA> FPMAMMPFBMA;

	private GLHEEMAHMHA AFCKJJDCLMN;

	private int AKIAOKHAPHL;

	private List<MNHDMEHGBAF> KFPIMDGINID;

	private MNHDMEHGBAF IAAIFCMMKHM;

	private FPIBPFIJOGD KEFGOMNPHNE;

	private DFKBBCHAHNA FOIJFPKMJKI;

	private KPLLMNJCMPI CJDGECDGIIG;

	private bool GIPIEKABMIK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DIPELDNAGKI;

	private Text DCLHIBHKHKB;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild HELHNKHPJAG;

	private Image GCLAMIDCKEG;

	private GFButton IIPDOHCAOFB;

	private LuaBindingNew HGKBFBCMMBE;

	private LuaBindingNew HEHDGPINEGG;

	private LuaBindingNew MIAKGPHKDLN;

	private void PKBKGFGNFBL()
	{
		uint num = LKPKEOCIFAI.BJMMMPMHJKI.GCJAKECHCHL;
		uint num2 = LKPKEOCIFAI.GJLHJFLIMKG.GetDataById(num).HJIEKEMOAPE;
		Sprite sprite = APCFNMEIDEM.JDOODAFMHIC(num2);
		GCLAMIDCKEG.sprite = sprite;
		int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L);
		DIPELDNAGKI.text = num3.ToString();
	}

	private void BKLNOBHICGJ()
	{
		if (!GIPIEKABMIK)
		{
			GIPIEKABMIK = true;
			Singleton<MessageSystemEx>.Instance.AddListener(HNINAMFNFNN.ItemProductUpdate, MDNEFBCHJNB);
			Singleton<MessageSystemEx>.Instance.AddListener(5000u, EINEAMBNHAB);
		}
	}

	private void MODICEEOPPK()
	{
		if (GIPIEKABMIK)
		{
			GIPIEKABMIK = false;
			Singleton<MessageSystemEx>.Instance.RemoveListener(HNINAMFNFNN.ItemProductUpdate, MDNEFBCHJNB);
			Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, EINEAMBNHAB);
		}
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(NLHEFBAELJH.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIControlRoomResPanel);
		};
		ButtonEventTriggerListener.GMBACJEEACH(MKFMPMFFOLA.gameObject).onClick = (GameObject go) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(IIPDOHCAOFB.gameObject).onClick = (GameObject go) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIControlRoomGashaponPanel);
		};
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		KFPIMDGINID?.Clear();
		KFPIMDGINID = null;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		PKBKGFGNFBL();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (IAAIFCMMKHM != null)
		{
			IAAIFCMMKHM.LKOLLIOIEBI();
		}
		AKHFMIBBBKO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DIPELDNAGKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Number");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HELHNKHPJAG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabList");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		IIPDOHCAOFB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Gashapon");
		HGKBFBCMMBE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLuaBindingNew_Stamina");
		HEHDGPINEGG = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLuaBindingNew_Produce");
		MIAKGPHKDLN = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mLuaBindingNew_Recovery");
	}

	private void EINEAMBNHAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (BFNMHCFDELN == APPKLJPNHMB.Show && DKMPBDOFJNA.PGLIFEADPLM != null)
		{
			uint kOKKEMABOMA = (uint)DKMPBDOFJNA.PGLIFEADPLM;
			IAAIFCMMKHM?.EINEAMBNHAB(kOKKEMABOMA);
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		KEFGOMNPHNE.AGHHMENBCAK(IDJOLHPECMD: false);
		FOIJFPKMJKI.AGHHMENBCAK(IDJOLHPECMD: false);
		CJDGECDGIIG.AGHHMENBCAK(IDJOLHPECMD: false);
		JANJCJEIHJC(NKIPCGKANJB);
		PKBKGFGNFBL();
	}

	private void AKHFMIBBBKO()
	{
		for (int i = 0; i < FPMAMMPFBMA.Count; i++)
		{
			GLHEEMAHMHA gLHEEMAHMHA = FPMAMMPFBMA.get_Item(i);
			gLHEEMAHMHA.LIECKMJFODD(HAGLNLAFGNA: false);
			switch (i)
			{
			case 0:
			{
				bool hAGLNLAFGNA2 = Math.Abs(Singleton<MAIACLPCDLN>.Instance.JEBBAEPALAM - 1f) < 1E-07f;
				gLHEEMAHMHA.LIECKMJFODD(hAGLNLAFGNA2);
				break;
			}
			case 1:
			{
				bool hAGLNLAFGNA = Math.Abs(Singleton<MAIACLPCDLN>.Instance.ICOPOABFOBM - 1f) < 1E-07f;
				gLHEEMAHMHA.LIECKMJFODD(hAGLNLAFGNA);
				break;
			}
			}
		}
	}

	private void BIOACNIEHNH(int JFDBEBMJNEE)
	{
		if (IAAIFCMMKHM != null)
		{
			IAAIFCMMKHM.AGHHMENBCAK(IDJOLHPECMD: false);
			IAAIFCMMKHM.FALCDMCOLAO();
		}
		IAAIFCMMKHM = KFPIMDGINID.get_Item(JFDBEBMJNEE);
		IAAIFCMMKHM.AGHHMENBCAK(IDJOLHPECMD: true);
		IAAIFCMMKHM.HEIOIBOCHLK();
		DCLHIBHKHKB.text = IAAIFCMMKHM.NJNINFDJEBH();
	}

	private void CIBHKKGJLFC()
	{
		if (KFPIMDGINID == null)
		{
			KFPIMDGINID = new List<MNHDMEHGBAF>();
			if (KEFGOMNPHNE == null)
			{
				KEFGOMNPHNE = new FPIBPFIJOGD(HGKBFBCMMBE.transform, this);
			}
			if (FOIJFPKMJKI == null)
			{
				FOIJFPKMJKI = new DFKBBCHAHNA(HEHDGPINEGG.transform, this);
			}
			if (CJDGECDGIIG == null)
			{
				CJDGECDGIIG = new KPLLMNJCMPI(MIAKGPHKDLN.transform, this);
			}
			KFPIMDGINID.Add(KEFGOMNPHNE);
			KFPIMDGINID.Add(FOIJFPKMJKI);
			KFPIMDGINID.Add(CJDGECDGIIG);
		}
	}

	public void CNIMLKOEGDB()
	{
		if (IAAIFCMMKHM != null)
		{
			DCLHIBHKHKB.text = IAAIFCMMKHM.NJNINFDJEBH();
		}
	}

	private void JANJCJEIHJC(int OFIODIIEEBC)
	{
		AKIAOKHAPHL = OFIODIIEEBC;
		AFCKJJDCLMN?.LIFGEAPPCNK(HAGLNLAFGNA: true);
		AFCKJJDCLMN = FPMAMMPFBMA.get_Item(OFIODIIEEBC);
		AFCKJJDCLMN?.LIFGEAPPCNK(HAGLNLAFGNA: false);
		BIOACNIEHNH(AKIAOKHAPHL);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		PCPANOLKFGF();
		DFCLAJHAKPH();
		CIBHKKGJLFC();
		BKLNOBHICGJ();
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

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		PKBKGFGNFBL();
	}

	private void MDNEFBCHJNB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (BFNMHCFDELN == APPKLJPNHMB.Show)
		{
			IAAIFCMMKHM?.MOEEEKONKLD();
		}
	}

	private void DFCLAJHAKPH()
	{
		List<uint> list = new List<uint> { 400109u, 400110u, 400111u };
		FPMAMMPFBMA = new List<GLHEEMAHMHA>();
		for (int i = 0; i < 3; i++)
		{
			uint iPHIGCPAMGO = list.get_Item(i);
			Transform transform = HELHNKHPJAG.transform;
			Transform iIHMKDNGOAA = ((transform.childCount <= i + 1) ? HELHNKHPJAG.GHHMGPGKEBD() : transform.GetChild(i + 1));
			GLHEEMAHMHA gLHEEMAHMHA = new GLHEEMAHMHA(iIHMKDNGOAA);
			gLHEEMAHMHA.PKBKGFGNFBL(HOMJKCMHFCE.OEFJKLGKDEC((int)iPHIGCPAMGO), JANJCJEIHJC, i);
			FPMAMMPFBMA.Add(gLHEEMAHMHA);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		AFCKJJDCLMN?.LIFGEAPPCNK(HAGLNLAFGNA: true);
		if (IAAIFCMMKHM != null)
		{
			IAAIFCMMKHM.AGHHMENBCAK(IDJOLHPECMD: false);
			IAAIFCMMKHM.FALCDMCOLAO();
			IAAIFCMMKHM = null;
		}
		MODICEEOPPK();
	}

	public PPOFDLCHHBM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			NKIPCGKANJB = Convert.ToInt32(BLBAOLKJKLI.CEGOMBCLFEM);
		}
	}
}
