using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KFAMNLMJDAD : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private FEJICKNEAGB OENDBOGDGJO;

	private List<uint> NILCCJAENGL = new List<uint>();

	private uint EFBNDKONPDI;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AMFPGGLMNAH;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button AHPKDCHMMLK;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController HCJADDNCAFI;

	private RectTransform MKHIDAGGAKH;

	private void KGEBJEPDMPI(int MKMECBCAONH)
	{
		if (MKMECBCAONH == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, ECAOBGBFAAL);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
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

	private void EDEHJLBAELB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		if (NILCCJAENGL.Count > AJHOHMNKFJH)
		{
			(MHKAFCPGLBK.DMLAAAJAFLL as MACDAIAEEFA).PKBKGFGNFBL(NILCCJAENGL.get_Item(AJHOHMNKFJH), ECAOBGBFAAL);
		}
	}

	private int JJLNMNFBLOP(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, MDLJCPCEJCM);
		PNJFNFMIEAA pNJFNFMIEAA2 = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, JNMGEKPDOCF);
		return pNJFNFMIEAA.CompareTo(pNJFNFMIEAA2);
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		NILCCJAENGL.Clear();
		Singleton<MessageSystemEx>.Instance.SendMessage(41609u, null);
	}

	private void JNONNIAKFHJ()
	{
		bool jLDANEKNAAH = false;
		if (EFBNDKONPDI == 1)
		{
			jLDANEKNAAH = Singleton<BMDIPEFJKEB>.Instance.KCNIJFGPIBM();
		}
		else if (EFBNDKONPDI == 2)
		{
			jLDANEKNAAH = Singleton<NBKALKLCGJC>.Instance.KCNIJFGPIBM();
		}
		AHPKDCHMMLK.KJKHOEOBEPE(jLDANEKNAAH);
		MKHIDAGGAKH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void OIEMOMDIECJ()
	{
		NILCCJAENGL = (from id in NILCCJAENGL
			orderby Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, id), id
			select id).ToList();
		HCJADDNCAFI.NDHGHLJMJKB = NILCCJAENGL.Count;
		HCJADDNCAFI.OOBMAFNFHCM();
		AEOAECHIEPL();
	}

	private void ECAOBGBFAAL()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_0007: ldloc 51 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void CIBHKKGJLFC()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ <= /*Error near IL_0007: ldloc 51 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000d: Stack underflow*/ < /*Error near IL_000d: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JOPOBCPDHCB();
		OENDBOGDGJO = LKPKEOCIFAI.EFACLCOKJHK.GetDataById(EFBNDKONPDI);
		HCJADDNCAFI.FNDPOPNPFMI = FNDPOPNPFMI;
		HCJADDNCAFI.PLPAJEHLGFB = EDEHJLBAELB;
		for (int i = 0; i < OENDBOGDGJO.BJHIGAPDGBP.Count; i++)
		{
			NILCCJAENGL.Add(OENDBOGDGJO.BJHIGAPDGBP[i]);
		}
		CIBHKKGJLFC();
	}

	private void HFOEMGOHLKL(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void FNDPOPNPFMI(LoopGridViewItem BPNAMLNEDMJ)
	{
		MACDAIAEEFA iMBDBDFDNLH = new MACDAIAEEFA(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void BECKCELCNCG(GameObject PJIBLJBPEAO)
	{
		RepeatedField<uint> repeatedField = OENDBOGDGJO.BJHIGAPDGBP;
		List<uint> list = new List<uint>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, repeatedField[i]) == PNJFNFMIEAA.CanReceive)
			{
				list.Add(repeatedField[i]);
			}
		}
		if (list.Count > 0)
		{
			Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, list.ToArray(), KGEBJEPDMPI);
		}
	}

	private void JOPOBCPDHCB()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = FPACMHCIAJP;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = BECKCELCNCG;
	}

	private void AEOAECHIEPL()
	{
		int num = 0;
		for (int i = 0; i < NILCCJAENGL.Count; i++)
		{
			if (Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.LobbyMiniGame, NILCCJAENGL.get_Item(i)) == PNJFNFMIEAA.Received)
			{
				num++;
			}
		}
		AMFPGGLMNAH.text = $"{num}/{NILCCJAENGL.Count}";
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		JNONNIAKFHJ();
	}

	public KFAMNLMJDAD(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		EFBNDKONPDI = Convert.ToUInt32(BLBAOLKJKLI.CEGOMBCLFEM);
	}
}
