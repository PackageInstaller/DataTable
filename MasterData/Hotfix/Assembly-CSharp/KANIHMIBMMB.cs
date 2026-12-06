using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KANIHMIBMMB : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint LNELHJPOFHG;

	private HOGGPMENLJP AMCHEKPLMJO;

	private LuaBindingNew EBPOFLJGDIC;

	private Text CCCKGMCOKIN;

	private Text GNKBGIIPLIC;

	private Text DCLHIBHKHKB;

	private Text KPMLNHOGNHN;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild PKEPNPFENMG;

	private VirtualListEx DKJOPLEGCKK;

	private RectTransform LEIHMCAHKJO;

	private UIReplaceSkin KPBHDOLDGNH;

	protected override void FALCDMCOLAO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
		DKJOPLEGCKK.verticalNormalizedPosition = 1f;
		base.FALCDMCOLAO();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF EFAKEPODPEA)
	{
		ENFCILEAHFC dMLAAAJAFLL = Singleton<BNDNAEHHCIL>.Instance.GFBKOIDCMOM(JFDBEBMJNEE + 1);
		if (EFAKEPODPEA.DMLAAAJAFLL is HOGGPMENLJP hOGGPMENLJP)
		{
			hOGGPMENLJP.PKBKGFGNFBL(dMLAAAJAFLL);
		}
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		HOGGPMENLJP hOGGPMENLJP = new HOGGPMENLJP(FAALMOIFKAC.transform, FAALMOIFKAC, LNELHJPOFHG);
		return new OONLPLPJHMF
		{
			DNGMPHCIJAM = hOGGPMENLJP.IIOABMACGMK.gameObject,
			DMLAAAJAFLL = hOGGPMENLJP
		};
	}

	private void LLMMMGADMFI(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		BBAHFHJFANH();
	}

	private void KEKNMFBBJNK()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	public KANIHMIBMMB(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (!(BLBAOLKJKLI.CEGOMBCLFEM is DHNCHDIOEMO dHNCHDIOEMO))
		{
			LoggerHelper.Error("类型转换错误");
		}
		else
		{
			LNELHJPOFHG = dHNCHDIOEMO.HADLJHNHFNC;
		}
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 59 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 59 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		};
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		CCCKGMCOKIN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDeco");
		GNKBGIIPLIC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Ranking");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KPMLNHOGNHN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupportNum");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PKEPNPFENMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAvatar");
		DKJOPLEGCKK = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_GrpList");
		LEIHMCAHKJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mBtn_GrpRankOwn");
		KPBHDOLDGNH = EBPOFLJGDIC.GMBACJEEACH<UIReplaceSkin>("mUIReplaceSkin_WorldBossSupportRankDialog");
	}

	private void EKIFFOHJCLB()
	{
		DKJOPLEGCKK.ABEOKLHACPO = IMEGMNLEKDE;
		DKJOPLEGCKK.PLPAJEHLGFB = IBKHNIKNMJB;
		AMCHEKPLMJO = new HOGGPMENLJP(LEIHMCAHKJO.transform, LNELHJPOFHG);
		BBAHFHJFANH();
	}

	[CompilerGenerated]
	private void JFCCHCBANAI(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 59 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void BBAHFHJFANH()
	{
		DKJOPLEGCKK.NDHGHLJMJKB = Singleton<BNDNAEHHCIL>.Instance.MIBOHFFMAMN();
		DKJOPLEGCKK.OOBMAFNFHCM();
		uint iODEHIBODGP = Singleton<BNDNAEHHCIL>.Instance.BBBOGGOKHLB(LNELHJPOFHG);
		ENFCILEAHFC dMLAAAJAFLL = Singleton<BNDNAEHHCIL>.Instance.JHBONKLLAGA(iODEHIBODGP);
		AMCHEKPLMJO.PKBKGFGNFBL(dMLAAAJAFLL, NFPLPKGNGFH: true);
	}

	[CompilerGenerated]
	private void PFEJJAJKNFP(GameObject BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarg 59 (out-of-bounds)*/)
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
		PCPANOLKFGF();
		EKIFFOHJCLB();
		Singleton<MessageSystemEx>.Instance.AddListener(AFJBEEJGGLM.OnPlatformRankMsgReturned, LLMMMGADMFI);
		HFKAEGCLGKO.HODENJDBHLB(LNELHJPOFHG, KPBHDOLDGNH);
	}
}
