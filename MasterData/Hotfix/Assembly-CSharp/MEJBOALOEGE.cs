using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MEJBOALOEGE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF, EMNLCOAIBBB
{
	public enum LABIIINGPLD
	{
		None,
		ChooseRoom,
		ChangeCloth,
		VowDetail
	}

	private List<LABIIINGPLD> DPNKPMOFPMM = new List<LABIIINGPLD>
	{
		LABIIINGPLD.VowDetail,
		LABIIINGPLD.ChangeCloth,
		LABIIINGPLD.ChooseRoom
	};

	private List<string> INAEOPECFBH = new List<string>
	{
		HOMJKCMHFCE.OEFJKLGKDEC(800809),
		HOMJKCMHFCE.OEFJKLGKDEC(810137),
		HOMJKCMHFCE.OEFJKLGKDEC(810135)
	};

	private List<PFBGKDLIOAP> MMACABJNDCI = new List<PFBGKDLIOAP>();

	private LABIIINGPLD ODNGJJIIAIG;

	private List<BIEKJCNGBCH> FOLAPMJLJJM = new List<BIEKJCNGBCH>();

	private int FLBLECPFGPC = -1;

	private int DHOHJMEDNII;

	private NELIENPPBMO AAMCAHEHNNK;

	private LGCNOGNCBND FPEMMHAEBAH;

	private ELFHGMIKNKC AIAGKLEGAHF;

	private ELFHGMIKNKC NDHBOKDNGJJ;

	private JPIJBBBOIMG PDHEMIGHAML;

	private uint OOCHCACGMAI;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild OHKBDCAIPGL;

	private ScrollListChild HBBDFHFLGKA;

	private ScrollListChild ICDNCCEABED;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController LIDFFHKLNIB;

	private ScrollListChild HBBLHALMBAJ;

	private Text EJJDJDFAAGH;

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BDOGKBAMMOJ bDOGKBAMMOJ = OIAPNLFMIFI.DMLAAAJAFLL as BDOGKBAMMOJ;
		bDOGKBAMMOJ.PKBKGFGNFBL(JFDBEBMJNEE, FOLAPMJLJJM.get_Item(JFDBEBMJNEE), HCKGODOBKLM);
		int num = Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.IndexOf(FOLAPMJLJJM.get_Item(JFDBEBMJNEE).EOICOPLMKAL.OMPKIALFHKL);
		bDOGKBAMMOJ.AELKNIINEAD(num > -1 && num < FHBNACNALEO.HMLAALELLIB);
		if (FLBLECPFGPC >= 0)
		{
			bDOGKBAMMOJ.GHFBIPNAGJM(FLBLECPFGPC != JFDBEBMJNEE);
		}
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		AAMCAHEHNNK?.CADMIGPKNIM();
	}

	private void BEOJOAGBIFJ()
	{
		if (ODNGJJIIAIG == LABIIINGPLD.ChangeCloth && FLBLECPFGPC >= 0 && FOLAPMJLJJM.Count > FLBLECPFGPC)
		{
			HBBLHALMBAJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			OHKBDCAIPGL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			HBBDFHFLGKA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			PDHEMIGHAML?.AGHHMENBCAK(IDJOLHPECMD: false);
			AAMCAHEHNNK?.AGHHMENBCAK(IDJOLHPECMD: false);
			FPEMMHAEBAH?.AGHHMENBCAK(IDJOLHPECMD: false);
			if (AAMCAHEHNNK == null)
			{
				AAMCAHEHNNK = new NELIENPPBMO(OHKBDCAIPGL.GHHMGPGKEBD());
			}
			AAMCAHEHNNK.BAJLNLEKDNB(() =>
			{
				AAMCAHEHNNK.LNGDOGGOGPE(FOLAPMJLJJM.get_Item(FLBLECPFGPC));
				AAMCAHEHNNK.LANGPACDPED(FOLAPMJLJJM.get_Item(FLBLECPFGPC).KIILDJHNEPC());
				AAMCAHEHNNK.LMGCMGJHMHP();
			});
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void ODHIGDKBJIN()
	{
		for (int i = 0; i < Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.Count; i++)
		{
			if (Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.get_Item(i) != null)
			{
				FOLAPMJLJJM.Add(Singleton<FHBNACNALEO>.Instance.IHGCCNLODPF.get_Item(i));
			}
		}
		for (int j = 0; j < FOLAPMJLJJM.Count; j++)
		{
			if (FOLAPMJLJJM.get_Item(j).EOICOPLMKAL.OMPKIALFHKL == OOCHCACGMAI)
			{
				DHOHJMEDNII = j;
				break;
			}
		}
		LIDFFHKLNIB.NDHGHLJMJKB = FOLAPMJLJJM.Count;
		LIDFFHKLNIB.OOBMAFNFHCM();
		AIAGKLEGAHF?.OFCHJEBIIKP();
		AIAGKLEGAHF = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object BPNAMLNEDMJ) =>
		{
			LIDFFHKLNIB.CHMBEHKCGJE(DHOHJMEDNII);
			NDHBOKDNGJJ?.OFCHJEBIIKP();
			NDHBOKDNGJJ = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object GACKLBCIBDH) =>
			{
				HCKGODOBKLM(DHOHJMEDNII);
			});
		});
	}

	private void HCKGODOBKLM(int JFDBEBMJNEE)
	{
		BDOGKBAMMOJ bDOGKBAMMOJ = LIDFFHKLNIB.LKJODPPBHEN(JFDBEBMJNEE).DMLAAAJAFLL as BDOGKBAMMOJ;
		bDOGKBAMMOJ.GHFBIPNAGJM(NMBFAHLNFFF: false);
		if (FLBLECPFGPC >= 0 && LIDFFHKLNIB.LKJODPPBHEN(FLBLECPFGPC) != null)
		{
			(LIDFFHKLNIB.LKJODPPBHEN(FLBLECPFGPC).DMLAAAJAFLL as BDOGKBAMMOJ).GHFBIPNAGJM(NMBFAHLNFFF: true);
		}
		FLBLECPFGPC = JFDBEBMJNEE;
		int num = Singleton<FHBNACNALEO>.Instance.GPLECCNCKMN.IndexOf(bDOGKBAMMOJ.IIMJAILPMKK.EOICOPLMKAL.OMPKIALFHKL);
		bool flag = num > -1 && num < FHBNACNALEO.HMLAALELLIB;
		PIGAFDEGIIK(flag);
		if (ODNGJJIIAIG == LABIIINGPLD.VowDetail && !flag)
		{
			DMPOBLPKHGM(MMACABJNDCI.get_Item(MMACABJNDCI.Count - 2));
		}
		PFKNHNLAGIM();
	}

	[CompilerGenerated]
	private void MIEPKJFHPDP(object GACKLBCIBDH)
	{
		HCKGODOBKLM(DHOHJMEDNII);
	}

	private void PIGAFDEGIIK(bool FJAKKELIFMG)
	{
		MMACABJNDCI.get_Item(DPNKPMOFPMM.IndexOf(LABIIINGPLD.VowDetail)).AGHHMENBCAK(FJAKKELIFMG);
	}

	[CompilerGenerated]
	private void HMADOIAMKCA()
	{
		FPEMMHAEBAH.LANGPACDPED(FOLAPMJLJJM.get_Item(FLBLECPFGPC).KIILDJHNEPC());
		AAMCAHEHNNK.LMGCMGJHMHP();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OHKBDCAIPGL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Skin");
		HBBDFHFLGKA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Vow");
		ICDNCCEABED = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_TopTab");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		LIDFFHKLNIB = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSGSC_ChrList");
		HBBLHALMBAJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Room");
		EJJDJDFAAGH = EBPOFLJGDIC.GMBACJEEACH<Text>("mTab_Name");
	}

	private void CNOHNAMNMAB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
	}

	private void NLKINJKDFMF()
	{
		for (int i = 0; i < DPNKPMOFPMM.Count; i++)
		{
			PFBGKDLIOAP pFBGKDLIOAP = new PFBGKDLIOAP(ICDNCCEABED.GHHMGPGKEBD());
			pFBGKDLIOAP.PKBKGFGNFBL(DPNKPMOFPMM.get_Item(i), DMPOBLPKHGM);
			MMACABJNDCI.Add(pFBGKDLIOAP);
		}
		DMPOBLPKHGM(MMACABJNDCI.get_Item(MMACABJNDCI.Count - 1));
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		AIAGKLEGAHF?.OFCHJEBIIKP();
		AIAGKLEGAHF = null;
		NDHBOKDNGJJ?.OFCHJEBIIKP();
		NDHBOKDNGJJ = null;
		PDHEMIGHAML?.MHEEICBDOEE();
		AAMCAHEHNNK?.MHEEICBDOEE();
		FPEMMHAEBAH?.MHEEICBDOEE();
	}

	[CompilerGenerated]
	private void BLHJCJCGJDM(object BPNAMLNEDMJ)
	{
		LIDFFHKLNIB.CHMBEHKCGJE(DHOHJMEDNII);
		NDHBOKDNGJJ?.OFCHJEBIIKP();
		NDHBOKDNGJJ = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object GACKLBCIBDH) =>
		{
			HCKGODOBKLM(DHOHJMEDNII);
		});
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

	public MEJBOALOEGE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
		OOCHCACGMAI = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}

	[CompilerGenerated]
	private void FCMDMLPGOHP()
	{
		PDHEMIGHAML.LANGPACDPED(FOLAPMJLJJM.get_Item(FLBLECPFGPC));
		AAMCAHEHNNK.LMGCMGJHMHP();
	}

	private void DMPOBLPKHGM(PFBGKDLIOAP OIAPNLFMIFI)
	{
		if (ODNGJJIIAIG != OIAPNLFMIFI.GMFNPIHCELL)
		{
			ODNGJJIIAIG = OIAPNLFMIFI.GMFNPIHCELL;
			for (int i = 0; i < MMACABJNDCI.Count; i++)
			{
				MMACABJNDCI.get_Item(i).GHFBIPNAGJM(ODNGJJIIAIG != MMACABJNDCI.get_Item(i).GMFNPIHCELL);
			}
			PFKNHNLAGIM();
		}
	}

	[CompilerGenerated]
	private void BLFGMCALHFA()
	{
		AAMCAHEHNNK.LMGCMGJHMHP();
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyChrDetailsDialog);
	}

	private void IEHMBOJDDEJ()
	{
		LIDFFHKLNIB.FNDPOPNPFMI = GMEFNBIMCGK;
		LIDFFHKLNIB.PLPAJEHLGFB = LHHHPBKIBJF;
		ODHIGDKBJIN();
	}

	private void DECLFKNEDFM()
	{
		if (ODNGJJIIAIG != LABIIINGPLD.ChooseRoom || FLBLECPFGPC < 0 || FOLAPMJLJJM.Count <= FLBLECPFGPC)
		{
			return;
		}
		HBBLHALMBAJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		OHKBDCAIPGL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HBBDFHFLGKA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		PDHEMIGHAML?.AGHHMENBCAK(IDJOLHPECMD: false);
		AAMCAHEHNNK?.AGHHMENBCAK(IDJOLHPECMD: false);
		FPEMMHAEBAH?.AGHHMENBCAK(IDJOLHPECMD: false);
		if (PDHEMIGHAML == null)
		{
			PDHEMIGHAML = new JPIJBBBOIMG(HBBLHALMBAJ.GHHMGPGKEBD());
		}
		if (AAMCAHEHNNK != null)
		{
			AAMCAHEHNNK.BAJLNLEKDNB(() =>
			{
				PDHEMIGHAML.LANGPACDPED(FOLAPMJLJJM.get_Item(FLBLECPFGPC));
				AAMCAHEHNNK.LMGCMGJHMHP();
			});
		}
		else
		{
			PDHEMIGHAML.LANGPACDPED(FOLAPMJLJJM.get_Item(FLBLECPFGPC));
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		FPEMMHAEBAH?.LKOLLIOIEBI();
	}

	private void MHJCHCHDCGF()
	{
		if (ODNGJJIIAIG != LABIIINGPLD.VowDetail || FLBLECPFGPC < 0 || FOLAPMJLJJM.Count <= FLBLECPFGPC)
		{
			return;
		}
		HBBLHALMBAJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		OHKBDCAIPGL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HBBDFHFLGKA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		PDHEMIGHAML?.AGHHMENBCAK(IDJOLHPECMD: false);
		AAMCAHEHNNK?.AGHHMENBCAK(IDJOLHPECMD: false);
		FPEMMHAEBAH?.AGHHMENBCAK(IDJOLHPECMD: false);
		if (FPEMMHAEBAH == null)
		{
			FPEMMHAEBAH = new LGCNOGNCBND(HBBDFHFLGKA.GHHMGPGKEBD());
		}
		if (AAMCAHEHNNK != null)
		{
			AAMCAHEHNNK.BAJLNLEKDNB(() =>
			{
				FPEMMHAEBAH.LANGPACDPED(FOLAPMJLJJM.get_Item(FLBLECPFGPC).KIILDJHNEPC());
				AAMCAHEHNNK.LMGCMGJHMHP();
			});
		}
		else
		{
			FPEMMHAEBAH.LANGPACDPED(FOLAPMJLJJM.get_Item(FLBLECPFGPC).KIILDJHNEPC());
		}
	}

	private void PFKNHNLAGIM()
	{
		int index = DPNKPMOFPMM.IndexOf(ODNGJJIIAIG);
		EJJDJDFAAGH.text = INAEOPECFBH.get_Item(index);
		switch (ODNGJJIIAIG)
		{
		case LABIIINGPLD.ChooseRoom:
			DECLFKNEDFM();
			break;
		case LABIIINGPLD.ChangeCloth:
			BEOJOAGBIFJ();
			break;
		case LABIIINGPLD.VowDetail:
			MHJCHCHDCGF();
			break;
		}
	}

	public void CHMBEHKCGJE(int JFDBEBMJNEE)
	{
		PDHEMIGHAML?.CHMBEHKCGJE(JFDBEBMJNEE);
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

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		if (AAMCAHEHNNK != null)
		{
			AAMCAHEHNNK?.BAJLNLEKDNB(() =>
			{
				AAMCAHEHNNK.LMGCMGJHMHP();
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyChrDetailsDialog);
			});
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UILobbyChrDetailsDialog);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NLKINJKDFMF();
		IEHMBOJDDEJ();
		CNOHNAMNMAB();
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xBC*/;
	}

	protected override bool HCDKEKMLENA()
	{
		if (PDHEMIGHAML == null)
		{
			return false;
		}
		return PDHEMIGHAML.ADFGNJDPJLC;
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		AAMCAHEHNNK?.CADMIGPKNIM();
	}

	[CompilerGenerated]
	private void OJJNIPCCIHB()
	{
		AAMCAHEHNNK.LNGDOGGOGPE(FOLAPMJLJJM.get_Item(FLBLECPFGPC));
		AAMCAHEHNNK.LANGPACDPED(FOLAPMJLJJM.get_Item(FLBLECPFGPC).KIILDJHNEPC());
		AAMCAHEHNNK.LMGCMGJHMHP();
	}
}
