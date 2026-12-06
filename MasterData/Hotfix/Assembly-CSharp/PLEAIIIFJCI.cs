using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLEAIIIFJCI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<NAOONIFAMML> GHMHHCLNAGH = new List<NAOONIFAMML>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform EGGFMCMCMOK;

	private Text MDPHBEDHNFI;

	private RectTransform IOEGJBHDJDP;

	private RectTransform OOMFNDCEKIO;

	private RectTransform OBOEPKHJEBJ;

	private SuperGridScrollerController AIDOPEPCGKL;

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mText_Content");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		IOEGJBHDJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTitle");
		OOMFNDCEKIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpList");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		AIDOPEPCGKL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mList");
	}

	public PLEAIIIFJCI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IMEGMNLEKDE(LoopGridViewItem OIAPNLFMIFI)
	{
		KABOJDHLFCJ iMBDBDFDNLH = new KABOJDHLFCJ(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < GHMHHCLNAGH.Count && FDMMKGKDJHI.DMLAAAJAFLL is KABOJDHLFCJ kABOJDHLFCJ)
		{
			NAOONIFAMML dMLAAAJAFLL = GHMHHCLNAGH.get_Item(JFDBEBMJNEE);
			kABOJDHLFCJ.PKBKGFGNFBL(dMLAAAJAFLL);
		}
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AIDOPEPCGKL.FNDPOPNPFMI = IMEGMNLEKDE;
		AIDOPEPCGKL.PLPAJEHLGFB = IBKHNIKNMJB;
		EAIELJDFLDI();
		JBPKCCPHNCO();
	}

	private void JBPKCCPHNCO()
	{
		GHMHHCLNAGH.Clear();
		GHMHHCLNAGH = Singleton<JALCBCMCHPM>.Instance.EGDBACDNIIO();
		OBOEPKHJEBJ.gameObject.KLCJCELOAKB(GHMHHCLNAGH.Count == 0);
		IOEGJBHDJDP.gameObject.KLCJCELOAKB(GHMHHCLNAGH.Count > 0);
		OOMFNDCEKIO.gameObject.KLCJCELOAKB(GHMHHCLNAGH.Count > 0);
		if (GHMHHCLNAGH.Count > 0)
		{
			AIDOPEPCGKL.NDHGHLJMJKB = GHMHHCLNAGH.Count;
			AIDOPEPCGKL.OOBMAFNFHCM();
		}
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
