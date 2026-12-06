using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BGPOAOKIGIJ : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private MKKFBLBNOOI LDCPNIMIOBP;

	private RepeatedField<uint> DOJFFHFKHMA;

	private HPPHKKKPFKF MKIAKIDCMOJ;

	private readonly List<PAOLBLCIILB> LLKNPNFGOEP = new List<PAOLBLCIILB>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text MJMIPKLNPOA;

	private Button DFKHKPJCBEP;

	private Button GDAFPBPJKPG;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Text JHLCGCEPODD;

	public BGPOAOKIGIJ(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
	}

	private void FNDPOPNPFMI(LoopGridViewItem FJBGLHBOJJI)
	{
		KFLABBJMKAE iMBDBDFDNLH = new KFLABBJMKAE(FJBGLHBOJJI.HEBBAPGFALO);
		FJBGLHBOJJI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void FCHHKKICFOG(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void KHKKANLFDJI(GameObject PJIBLJBPEAO)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < (/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/))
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
		if (MMCIMBBDCPD.CEGOMBCLFEM != null)
		{
			LOKJCGHMLCP lOKJCGHMLCP = (LOKJCGHMLCP)MMCIMBBDCPD.CEGOMBCLFEM;
			if (lOKJCGHMLCP != null)
			{
				LDCPNIMIOBP = lOKJCGHMLCP.BFBOANGGIMC;
				DOJFFHFKHMA = lOKJCGHMLCP.PLPJCFCGJME;
			}
			else
			{
				Debug.LogError("param == null in UIControlFightScoresRewardDialog.OnInit()!");
			}
		}
		else
		{
			Debug.LogError("UIParam.UserData == null in UIControlFightScoresRewardDialog.OnInit()!");
		}
		JHLCGCEPODD.text = ((LDCPNIMIOBP.EJHLDJMMOCH + LDCPNIMIOBP.KPHNDBDKJAB == 0) ? "-" : (LDCPNIMIOBP.EJHLDJMMOCH + LDCPNIMIOBP.KPHNDBDKJAB).ToString());
		foreach (uint item in DOJFFHFKHMA)
		{
			LLKNPNFGOEP.Add(new PAOLBLCIILB(LDCPNIMIOBP.BJHIGAPDGBP, item));
		}
		ButtonEventTriggerListener.GMBACJEEACH(DFKHKPJCBEP.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < (/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0004: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0006: Stack underflow*/ < (/*Error near IL_0003: Stack underflow*/ & /*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		CMKMNMPAKDE.FNDPOPNPFMI = FNDPOPNPFMI;
		CMKMNMPAKDE.PLPAJEHLGFB = PLPAJEHLGFB;
		CMKMNMPAKDE.FHFAPLPACHG(DOJFFHFKHMA.Count);
		OOBMAFNFHCM(null);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		CMKMNMPAKDE.FNDPOPNPFMI = null;
		CMKMNMPAKDE.PLPAJEHLGFB = null;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		DFKHKPJCBEP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BgClose");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem FJBGLHBOJJI)
	{
		((KFLABBJMKAE)FJBGLHBOJJI.DMLAAAJAFLL).AGBIEHDPONB(LLKNPNFGOEP.get_Item(JFDBEBMJNEE));
	}

	private void ACMGMJDGJHH()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void OOBMAFNFHCM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MKIAKIDCMOJ = Singleton<JMFPODHBGBC>.Instance.AFEFBLCNOHI(LDCPNIMIOBP.BJHIGAPDGBP);
		MJMIPKLNPOA.text = ((MKIAKIDCMOJ.JNMBCMFDCOD == 0 && LDCPNIMIOBP.EJHLDJMMOCH + LDCPNIMIOBP.KPHNDBDKJAB == 0) ? "-" : MKIAKIDCMOJ.JNMBCMFDCOD.ToString());
		CMKMNMPAKDE.OOBMAFNFHCM();
	}
}
