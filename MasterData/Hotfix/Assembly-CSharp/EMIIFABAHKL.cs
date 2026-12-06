using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EMIIFABAHKL : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private DANBANMBJHL DPOJDKCOLCA;

	private GAOIJNLAHEE OENDBOGDGJO;

	private List<uint> NILCCJAENGL = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text AMFPGGLMNAH;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController HCJADDNCAFI;

	private RectTransform MKHIDAGGAKH;

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NILCCJAENGL.Clear();
	}

	public EMIIFABAHKL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void EDEHJLBAELB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		if (NILCCJAENGL.Count > AJHOHMNKFJH)
		{
			(MHKAFCPGLBK.DMLAAAJAFLL as NEMPCAEDJHG).PKBKGFGNFBL(NILCCJAENGL.get_Item(AJHOHMNKFJH), ECAOBGBFAAL);
		}
	}

	private void CIBHKKGJLFC()
	{
		AMFPGGLMNAH.text = Singleton<BDFHNBHCONP>.Instance.LPCLHAAFECG.ToString();
		JNONNIAKFHJ();
		OIEMOMDIECJ();
	}

	private void OIEMOMDIECJ()
	{
		NILCCJAENGL.Sort(JJLNMNFBLOP);
		HCJADDNCAFI.NDHGHLJMJKB = NILCCJAENGL.Count;
		HCJADDNCAFI.OOBMAFNFHCM();
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = BECKCELCNCG;
	}

	private void KGEBJEPDMPI(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, ECAOBGBFAAL);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private int JJLNMNFBLOP(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Shootspace, MDLJCPCEJCM);
		PNJFNFMIEAA pNJFNFMIEAA2 = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Shootspace, JNMGEKPDOCF);
		return pNJFNFMIEAA.CompareTo(pNJFNFMIEAA2);
	}

	private void FNDPOPNPFMI(LoopGridViewItem BPNAMLNEDMJ)
	{
		NEMPCAEDJHG iMBDBDFDNLH = new NEMPCAEDJHG(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HCJADDNCAFI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTargetList");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
	}

	private void ECAOBGBFAAL()
	{
		JNONNIAKFHJ();
		OIEMOMDIECJ();
	}

	private void JNONNIAKFHJ()
	{
		bool jLDANEKNAAH = Singleton<BDFHNBHCONP>.Instance.KCNIJFGPIBM();
		AHPKDCHMMLK.KJKHOEOBEPE(jLDANEKNAAH);
		MKHIDAGGAKH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void BECKCELCNCG(GameObject PJIBLJBPEAO)
	{
		RepeatedField<uint> repeatedField = OENDBOGDGJO.BJHIGAPDGBP;
		List<uint> list = new List<uint>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Shootspace, repeatedField[i]) == PNJFNFMIEAA.CanReceive)
			{
				list.Add(repeatedField[i]);
			}
		}
		if (list.Count > 0)
		{
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Shootspace, list.ToArray(), KGEBJEPDMPI);
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		JNONNIAKFHJ();
	}

	private void HFOEMGOHLKL(DNJBEJGCEKM DKMPBDOFJNA)
	{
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

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		DPOJDKCOLCA = LKPKEOCIFAI.NLLCGKOLKID.GetDataById(Singleton<BDFHNBHCONP>.Instance.HALKIJFLACK);
		OENDBOGDGJO = LKPKEOCIFAI.GOPLMIHAJNJ.GetDataById(DPOJDKCOLCA.ACHCCCDNPPM);
		HCJADDNCAFI.FNDPOPNPFMI = FNDPOPNPFMI;
		HCJADDNCAFI.PLPAJEHLGFB = EDEHJLBAELB;
		for (int i = 0; i < OENDBOGDGJO.BJHIGAPDGBP.Count; i++)
		{
			NILCCJAENGL.Add(OENDBOGDGJO.BJHIGAPDGBP[i]);
		}
		CIBHKKGJLFC();
	}
}
