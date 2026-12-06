using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IOGLFGOFJBN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private readonly List<MHJIIPMGNOD.NJCKIIOFOJA> JHDGFPINPLC = new List<MHJIIPMGNOD.NJCKIIOFOJA>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private SuperGridScrollerController CMKMNMPAKDE;

	public IOGLFGOFJBN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		BLNADMDHGNK();
	}

	private void BLNADMDHGNK()
	{
		JHDGFPINPLC.Clear();
		JHDGFPINPLC.AddRange(from data in Singleton<MHJIIPMGNOD>.Instance.OFMMEOABMPN()
			orderby data.DCNCKLOKFJM == PNJFNFMIEAA.Received
			select data);
		CMKMNMPAKDE.NDHGHLJMJKB = JHDGFPINPLC.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void BAPLPIKFMKH()
	{
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
		CMKMNMPAKDE.FNDPOPNPFMI = KFPHNKPNIPP;
		CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new HOEEADFIKMO(OIAPNLFMIFI.HEBBAPGFALO);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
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

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		HOEEADFIKMO hOEEADFIKMO = OIAPNLFMIFI.DMLAAAJAFLL as HOEEADFIKMO;
		if (JFDBEBMJNEE < JHDGFPINPLC.Count)
		{
			hOEEADFIKMO.PKBKGFGNFBL(JHDGFPINPLC.get_Item(JFDBEBMJNEE), JFDBEBMJNEE);
			hOEEADFIKMO.AGHHMENBCAK(IDJOLHPECMD: true);
		}
		else
		{
			hOEEADFIKMO.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}
}
