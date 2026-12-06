using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KLHPEMOJBBC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum IHEMPDMAKLB
	{
		Old,
		New
	}

	private List<AGOFPLGPKPD> BMBJIJDBBFA = new List<AGOFPLGPKPD>();

	private IHEMPDMAKLB CDMAKNJFINA;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Animator LFPFLPLHOIG;

	private RectTransform OBOEPKHJEBJ;

	private ScrollListChild PMCACAPKIJP;

	private List<EIOOJNIJIDC> OKPNDNHJHDJ(IHEMPDMAKLB GGFKMNJJDLE)
	{
		if (GGFKMNJJDLE != IHEMPDMAKLB.New)
		{
			return Singleton<KILGDGPEMBF>.Instance.FBGADLCOCNN;
		}
		return Singleton<KILGDGPEMBF>.Instance.JEAIAILEHOH;
	}

	private string NHMLMIGCNKF(IHEMPDMAKLB GGFKMNJJDLE)
	{
		if (GGFKMNJJDLE != IHEMPDMAKLB.New)
		{
			return HOMJKCMHFCE.OEFJKLGKDEC(310109);
		}
		return HOMJKCMHFCE.OEFJKLGKDEC(310110);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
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

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		(OIAPNLFMIFI.DMLAAAJAFLL as FKMANAPJDEN).PKBKGFGNFBL(JFDBEBMJNEE, OKPNDNHJHDJ(CDMAKNJFINA).get_Item(JFDBEBMJNEE));
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void HEIOIBOCHLK()
	{
		for (int i = 0; i < 2; i++)
		{
			if (i >= BMBJIJDBBFA.Count)
			{
				BMBJIJDBBFA.Add(new AGOFPLGPKPD(PMCACAPKIJP.GHHMGPGKEBD(), new FADFLBJMJCN
				{
					JGHOMMNALCB = i,
					BPNKIHNBAED = JANJCJEIHJC,
					MOLMKCBPIAH = NHMLMIGCNKF((IHEMPDMAKLB)i)
				}));
			}
			else
			{
				BMBJIJDBBFA.get_Item(i).LIFGEAPPCNK(NGADOECMJMP: true);
			}
		}
		JANJCJEIHJC((int)CDMAKNJFINA);
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		FKMANAPJDEN iMBDBDFDNLH = new FKMANAPJDEN(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		LFPFLPLHOIG = EBPOFLJGDIC.GMBACJEEACH<Animator>("mRoot_anima");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		PMCACAPKIJP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_TabBtn");
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		for (int i = 0; i < BMBJIJDBBFA.Count; i++)
		{
			BMBJIJDBBFA.get_Item(i).MHEEICBDOEE();
		}
		BMBJIJDBBFA.Clear();
	}

	private void MOPLJEPLHBA()
	{
		List<EIOOJNIJIDC> list = OKPNDNHJHDJ(CDMAKNJFINA);
		CMKMNMPAKDE.NDHGHLJMJKB = list.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
		OBOEPKHJEBJ.gameObject.JMHGAPHAOEO(list.Count <= 0);
		CMKMNMPAKDE.gameObject.JMHGAPHAOEO(list.Count > 0);
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		CDMAKNJFINA = (IHEMPDMAKLB)JFDBEBMJNEE;
		for (int i = 0; i < BMBJIJDBBFA.Count; i++)
		{
			BMBJIJDBBFA.get_Item(i).LIFGEAPPCNK(i != JFDBEBMJNEE);
		}
		MOPLJEPLHBA();
	}

	public KLHPEMOJBBC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		CMKMNMPAKDE.FNDPOPNPFMI = GMEFNBIMCGK;
		CMKMNMPAKDE.PLPAJEHLGFB = LONFKADMIAH;
	}
}
