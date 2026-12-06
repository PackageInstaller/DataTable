using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BFHCCGNGHIP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private enum DDPKGCECIOF
	{
		Guild,
		Player
	}

	private SortedDictionary<string, List<JMPDKMGJHGP>> CDDOMJHKDMH = new SortedDictionary<string, List<JMPDKMGJHGP>>(new GCEIAEGPCHK());

	private SortedDictionary<string, List<JMPDKMGJHGP>> KPPPPNFJBBP = new SortedDictionary<string, List<JMPDKMGJHGP>>(new GCEIAEGPCHK());

	private List<string> OEAGGGOIGFH = new List<string>();

	private List<string> EIOJMHMECJM = new List<string>();

	private DDPKGCECIOF EAOGDGHJFIM;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private SuperChatScrollerController CMKMNMPAKDE;

	private RectTransform NFKIDPLLFGA;

	private Button CABBDBPDENN;

	private Button OJOLLKNKCCF;

	private Animator KNLOEPNJDIK;

	private void OCCHFPGJFDH(LoopListViewItem2ForChat HHHJCFCCJIP)
	{
		NDDAGEDEKII iMBDBDFDNLH = new NDDAGEDEKII(HHHJCFCCJIP.transform);
		HHHJCFCCJIP.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		IDPEMHDODPO();
		EGGFJFLAIGI();
		CMKMNMPAKDE.FNDPOPNPFMI = OCCHFPGJFDH;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
		{
			EAOGDGHJFIM = DDPKGCECIOF.Guild;
		}
		else
		{
			EAOGDGHJFIM = DDPKGCECIOF.Player;
		}
		LANGPACDPED(EAOGDGHJFIM);
		BKLNOBHICGJ();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mSuperGridScrollerController_GrpList");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		CABBDBPDENN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Guild");
		OJOLLKNKCCF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Player");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(200014u, FKHLBFBIBCD);
		Singleton<MessageSystemEx>.Instance.AddListener(200015u, FKHLBFBIBCD);
	}

	private void LANGPACDPED(DDPKGCECIOF PNAABFMFOBI)
	{
		KNLOEPNJDIK.SetTrigger("Switch");
		EAOGDGHJFIM = PNAABFMFOBI;
		switch (EAOGDGHJFIM)
		{
		case DDPKGCECIOF.Guild:
			NFKIDPLLFGA.KJKHOEOBEPE(CDDOMJHKDMH.Count == 0);
			CMKMNMPAKDE.NDHGHLJMJKB = CDDOMJHKDMH.Count;
			CABBDBPDENN.interactable = false;
			OJOLLKNKCCF.interactable = true;
			break;
		case DDPKGCECIOF.Player:
			NFKIDPLLFGA.KJKHOEOBEPE(KPPPPNFJBBP.Count == 0);
			CMKMNMPAKDE.NDHGHLJMJKB = KPPPPNFJBBP.Count;
			CABBDBPDENN.interactable = true;
			OJOLLKNKCCF.interactable = false;
			break;
		}
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public BFHCCGNGHIP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(CABBDBPDENN).onClick = MCFHEBJJONF;
		MHCKECCEIAH.DCCGIKDBLPO(OJOLLKNKCCF).onClick = GIHOCMHMIPJ;
		CABBDBPDENN.GetComponent<Animator>().SetBool("Lock", Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0);
		OJOLLKNKCCF.GetComponent<Animator>().SetBool("Lock", value: true);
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

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(200014u, FKHLBFBIBCD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(200015u, FKHLBFBIBCD);
	}

	private void EGGFJFLAIGI()
	{
		KPPPPNFJBBP.Clear();
		EIOJMHMECJM.Clear();
		RepeatedField<JMPDKMGJHGP> gAKLDEGMJIJ = Singleton<DJPFBGFCPHG>.Instance.GAKLDEGMJIJ;
		for (int i = 0; i < gAKLDEGMJIJ.Count; i++)
		{
			string text = BGOLELMCJCK.IADBJOLNGPB(gAKLDEGMJIJ[i].NMDEIGADJOP.KBHCBAHHAOO);
			if (KPPPPNFJBBP.TryGetValue(text, out var value))
			{
				value.Add(gAKLDEGMJIJ[i]);
				continue;
			}
			List<JMPDKMGJHGP> list = new List<JMPDKMGJHGP>();
			list.Add(gAKLDEGMJIJ[i]);
			KPPPPNFJBBP.Add(text, list);
			EIOJMHMECJM.Add(text);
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

	private void IDPEMHDODPO()
	{
		CDDOMJHKDMH.Clear();
		OEAGGGOIGFH.Clear();
		RepeatedField<JMPDKMGJHGP> pFNNHMHAEMI = Singleton<DJPFBGFCPHG>.Instance.PFNNHMHAEMI;
		for (int i = 0; i < pFNNHMHAEMI.Count; i++)
		{
			string text = BGOLELMCJCK.IADBJOLNGPB(pFNNHMHAEMI[i].NMDEIGADJOP.KBHCBAHHAOO);
			if (CDDOMJHKDMH.TryGetValue(text, out var value))
			{
				value.Add(pFNNHMHAEMI[i]);
				continue;
			}
			List<JMPDKMGJHGP> list = new List<JMPDKMGJHGP>();
			list.Add(pFNNHMHAEMI[i]);
			CDDOMJHKDMH.Add(text, list);
			OEAGGGOIGFH.Add(text);
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
	}

	private void GIHOCMHMIPJ(GameObject PJIBLJBPEAO)
	{
		LANGPACDPED(DDPKGCECIOF.Player);
	}

	private void FPACMHCIAJP(GameObject PJIBLJBPEAO)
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopListViewItem2ForChat HHHJCFCCJIP)
	{
		NDDAGEDEKII obj = HHHJCFCCJIP.DMLAAAJAFLL as NDDAGEDEKII;
		List<JMPDKMGJHGP> value = null;
		string empty = string.Empty;
		if (EAOGDGHJFIM == DDPKGCECIOF.Guild)
		{
			empty = OEAGGGOIGFH.get_Item(JFDBEBMJNEE);
			CDDOMJHKDMH.TryGetValue(empty, out value);
		}
		else
		{
			empty = EIOJMHMECJM.get_Item(JFDBEBMJNEE);
			KPPPPNFJBBP.TryGetValue(empty, out value);
		}
		obj.PKBKGFGNFBL(JFDBEBMJNEE, empty, value);
	}

	private void FKHLBFBIBCD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIGuildWarHuntReportPanel);
		}
		OBBAHOMKLNP();
	}

	private void MCFHEBJJONF(GameObject PJIBLJBPEAO)
	{
		if (Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() == 0)
		{
			CBLHNAADKHA.PMIEOFEPIJN();
		}
		else
		{
			LANGPACDPED(DDPKGCECIOF.Guild);
		}
	}
}
