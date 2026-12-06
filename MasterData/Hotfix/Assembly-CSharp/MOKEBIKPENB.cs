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

public class MOKEBIKPENB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class IEHAKCDEDPA
	{
		public uint DJNFMGONDPM;

		public uint KDABBICNPDJ;

		public IEHAKCDEDPA(uint ALGICAGLJKD, uint DNFIFPEJNHB)
		{
			DJNFMGONDPM = ALGICAGLJKD;
			KDABBICNPDJ = DNFIFPEJNHB;
		}
	}

	private uint DJNFMGONDPM;

	private uint KDABBICNPDJ;

	private List<uint> DGLKKJELFOB = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text AMFPGGLMNAH;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController HCJADDNCAFI;

	private Text LDIMAGLOLCN;

	private void HLJGLJDHNLF()
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		MFNFLIEADHP dataById2 = LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FNFIJGALEAC);
		uint num = 0u;
		foreach (KeyValuePair<uint, uint> item in dataById2.IHKPHLFBMKJ)
		{
			if (item.Key == 3001)
			{
				num = item.Value;
				break;
			}
		}
		AMHPCAFPHAO dataById3 = LKPKEOCIFAI.BKOIMKMKLPN.GetDataById(num);
		OIJFLKHENML dataById4 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(dataById3.KOKKEMABOMA);
		if (dataById4 != null)
		{
			LDIMAGLOLCN.text = dataById4.LOFOELMBDBM.EFBNCCHMFCE;
		}
		uint num2 = dataById3.NNOIDBNBAEH;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.GEKOHCCEDMJ.GetDataById(num2)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			DGLKKJELFOB = repeatedField.ToList();
			HCJADDNCAFI.NDHGHLJMJKB = DGLKKJELFOB.Count;
			HCJADDNCAFI.OOBMAFNFHCM();
			uint num3 = Singleton<FDBHFFLALCK>.Instance.OOPABIJHGPA(KDABBICNPDJ)?.OOPCDMFNNIE ?? 0;
			AMFPGGLMNAH.text = num3.ToString();
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		HCJADDNCAFI = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpTargetList");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public MOKEBIKPENB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private void MBGMEPJPDIO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HLJGLJDHNLF();
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new FNHABDIGCEF(OIAPNLFMIFI.HEBBAPGFALO);
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		HLJGLJDHNLF();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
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

	private void EAIELJDFLDI()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(CFPODFFLANF.SimCafeTakeWarmUpReward, MBGMEPJPDIO);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EAIELJDFLDI();
		Singleton<MessageSystemEx>.Instance.AddListener(CFPODFFLANF.SimCafeTakeWarmUpReward, MBGMEPJPDIO);
		IEHAKCDEDPA iEHAKCDEDPA = MMCIMBBDCPD.CEGOMBCLFEM as IEHAKCDEDPA;
		DJNFMGONDPM = iEHAKCDEDPA.DJNFMGONDPM;
		KDABBICNPDJ = iEHAKCDEDPA.KDABBICNPDJ;
		SuperGridScrollerController hCJADDNCAFI = HCJADDNCAFI;
		hCJADDNCAFI.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(hCJADDNCAFI.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController hCJADDNCAFI2 = HCJADDNCAFI;
		hCJADDNCAFI2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(hCJADDNCAFI2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		HLJGLJDHNLF();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < DGLKKJELFOB.Count && OIAPNLFMIFI.DMLAAAJAFLL is FNHABDIGCEF fNHABDIGCEF)
		{
			uint aANMPNGHHHJ = DGLKKJELFOB.get_Item(JFDBEBMJNEE);
			fNHABDIGCEF.PKBKGFGNFBL(JFDBEBMJNEE, DJNFMGONDPM, KDABBICNPDJ, aANMPNGHHHJ);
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

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
