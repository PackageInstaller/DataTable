using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KMONDOBFCNM
{
	public enum GNEMNJOFHEL
	{
		ToPurchase,
		ToReceive,
		ReceivedToday,
		AllReceived
	}

	private const int FLKEMMHOFDM = 7;

	private readonly List<HMMEEOBKMPD> CANOAFMBLPC = new List<HMMEEOBKMPD>();

	private List<FCPMDGCFGBM> AEHOBKJIEPP = new List<FCPMDGCFGBM>();

	private uint JACEJNKLMIA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild BAELEOIGFOD;

	private GFButton KLAODEHKLGD;

	private GFButton HHLCCPMCHCB;

	private RectTransform PFMJIOAODDE;

	private RectTransform MDJMMBLOMJP;

	private RectTransform KCLDFIKHLFL;

	private RectTransform GNKBEFFADIE;

	private Text HELGLFGLFHC;

	private Text CHIIKNKNFKH;

	private RectTransform KPLMBLGFGHB;

	private Text MCKDIJJNMLD;

	private Text DCCHBHJAAMK;

	public void MHEEICBDOEE()
	{
		CCBLBIPODME();
		BAELEOIGFOD.PNIJEOPHBEE();
		CANOAFMBLPC.Clear();
	}

	[CompilerGenerated]
	private void NBHDFHNGCFG(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			MFALCAHBGCH(4u);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	private void APNEBCDINBP()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1550u, EINKCLCILLJ);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BAELEOIGFOD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Content");
		KLAODEHKLGD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Purchase");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		PFMJIOAODDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Purcharse");
		MDJMMBLOMJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Receive");
		KCLDFIKHLFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WaitTomorrow");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		HELGLFGLFHC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_OriginPrice");
		CHIIKNKNFKH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RealPrice");
		KPLMBLGFGHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Discount");
		MCKDIJJNMLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Discount");
		DCCHBHJAAMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StateTip");
	}

	private void OJPFDNNDINJ()
	{
		for (int i = 0; i < CANOAFMBLPC.Count; i++)
		{
			HMMEEOBKMPD hMMEEOBKMPD = CANOAFMBLPC.get_Item(i);
			bool flag = i < AEHOBKJIEPP.Count;
			hMMEEOBKMPD.AGHHMENBCAK(flag);
			if (flag)
			{
				hMMEEOBKMPD.PKBKGFGNFBL(AEHOBKJIEPP.get_Item(i));
			}
		}
	}

	private GNEMNJOFHEL PKADIOLECPP()
	{
		PFBGLBBAPEP pFBGLBBAPEP = Singleton<MKEEOCNKMMM>.Instance.FCOOFKBHBLD;
		if (!pFBGLBBAPEP.HHLGGGNOPMC())
		{
			return GNEMNJOFHEL.ToPurchase;
		}
		if (AEHOBKJIEPP.Count > 0 && pFBGLBBAPEP.BDPKKHLPEFE(AEHOBKJIEPP.get_Item(AEHOBKJIEPP.Count - 1).NPFIMMGKEMM))
		{
			return GNEMNJOFHEL.AllReceived;
		}
		bool flag = false;
		foreach (FCPMDGCFGBM item in AEHOBKJIEPP)
		{
			if (pFBGLBBAPEP.DKDFJMPGGEJ(item.NPFIMMGKEMM))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return GNEMNJOFHEL.ReceivedToday;
		}
		return GNEMNJOFHEL.ToReceive;
	}

	private void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		if (AEHOBKJIEPP.Count == 0)
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (FCPMDGCFGBM item in AEHOBKJIEPP)
		{
			list.Add(item.NPFIMMGKEMM);
		}
		Singleton<MKEEOCNKMMM>.Instance.HHGAIKIMPPE(list, checked((int errorCode) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (int)(uint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xC5*/;
		}));
	}

	private void MFALCAHBGCH(uint PKLHLHFFCLD)
	{
		if (JACEJNKLMIA != 0)
		{
			uint oJJCIDHACML = 0u;
			JDJKFDGCPJN jDJKFDGCPJN = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(JACEJNKLMIA)?.HPMPLIADEDJ(0u);
			if (jDJKFDGCPJN != null)
			{
				oJJCIDHACML = jDJKFDGCPJN.EPGNAMCNAKN;
			}
			PELJFJFNCJG pELJFJFNCJG = new PELJFJFNCJG(0u, JACEJNKLMIA, PKLHLHFFCLD, oJJCIDHACML);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GachaProductPushLog, null, pELJFJFNCJG);
		}
	}

	private void OJHGBJLFOOI()
	{
		for (int i = 0; i < 7; i++)
		{
			HMMEEOBKMPD hMMEEOBKMPD = new HMMEEOBKMPD(BAELEOIGFOD.JBJILGPFMHJ());
			hMMEEOBKMPD.AGHHMENBCAK(IDJOLHPECMD: false);
			CANOAFMBLPC.Add(hMMEEOBKMPD);
		}
	}

	private void CCBLBIPODME()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1550u, EINKCLCILLJ);
	}

	private void LPPAJJGAGKC(GNEMNJOFHEL DCNCKLOKFJM)
	{
		PFMJIOAODDE.KJKHOEOBEPE(DCNCKLOKFJM == GNEMNJOFHEL.ToPurchase);
		MDJMMBLOMJP.KJKHOEOBEPE(DCNCKLOKFJM == GNEMNJOFHEL.ToReceive);
		KCLDFIKHLFL.KJKHOEOBEPE(DCNCKLOKFJM == GNEMNJOFHEL.ReceivedToday);
		GNKBEFFADIE.KJKHOEOBEPE(DCNCKLOKFJM == GNEMNJOFHEL.AllReceived);
		switch (DCNCKLOKFJM)
		{
		case GNEMNJOFHEL.ToPurchase:
			DCCHBHJAAMK.text = HOMJKCMHFCE.OEFJKLGKDEC(394141);
			break;
		case GNEMNJOFHEL.ToReceive:
		case GNEMNJOFHEL.ReceivedToday:
		case GNEMNJOFHEL.AllReceived:
			DCCHBHJAAMK.text = HOMJKCMHFCE.OEFJKLGKDEC(394134, Singleton<MKEEOCNKMMM>.Instance.FCOOFKBHBLD.KACAJBGENCH);
			break;
		}
	}

	private void EINKCLCILLJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FMLOJIJGJJI();
	}

	private void IHBFJJMOFCH()
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.KBAOOIEIGHE(JACEJNKLMIA);
		if (lDLDDKKCPLH == null)
		{
			LoggerHelper.Error($"[UITransRegressSign] 找不到回流签到商品 goodsId={JACEJNKLMIA}");
			return;
		}
		JDJKFDGCPJN jDJKFDGCPJN = lDLDDKKCPLH.HPMPLIADEDJ(0u);
		if (jDJKFDGCPJN == null || !jDJKFDGCPJN.CFACBHFGIJJ)
		{
			LoggerHelper.Error($"[UITransRegressSign] 商品 goodsId={JACEJNKLMIA} 未配置现金购买，跳过价格显示");
			return;
		}
		CHIIKNKNFKH.text = jDJKFDGCPJN.EHEDKCFBMOH;
		bool flag = jDJKFDGCPJN.FPBDBBMMKPM;
		HELGLFGLFHC.KJKHOEOBEPE(flag);
		KPLMBLGFGHB.KJKHOEOBEPE(flag);
		if (flag)
		{
			HELGLFGLFHC.text = jDJKFDGCPJN.BKBECLHOGIM;
			IJEJOMCEIAJ.MEIHNLPJNHI(MCKDIJJNMLD, lDLDDKKCPLH);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public KMONDOBFCNM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		OJHGBJLFOOI();
		HPEDFOGKOID();
		APNEBCDINBP();
	}

	private void HPEDFOGKOID()
	{
		ButtonEventTriggerListener.GMBACJEEACH(KLAODEHKLGD).onClick = NGACBOHPEEP;
		ButtonEventTriggerListener.GMBACJEEACH(HHLCCPMCHCB).onClick = OJCCDAKGFGH;
	}

	private void NGACBOHPEEP(GameObject PJIBLJBPEAO)
	{
		if (JACEJNKLMIA == 0)
		{
			return;
		}
		MFALCAHBGCH(3u);
		Singleton<OILGONAIODM>.Instance.ADCMFCCAMJK(JACEJNKLMIA, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				MFALCAHBGCH(4u);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	public void FMLOJIJGJJI()
	{
		LPPAJJGAGKC(PKADIOLECPP());
		foreach (HMMEEOBKMPD item in CANOAFMBLPC)
		{
			item.FMLOJIJGJJI();
		}
	}

	public void DGCCHHLIDGE(uint LBDGPDDJFGL)
	{
		JACEJNKLMIA = LBDGPDDJFGL;
		AEHOBKJIEPP.Clear();
		MIHNNHMNDNH dataById = LKPKEOCIFAI.GPCNKMBLCAP.GetDataById(LBDGPDDJFGL);
		if (dataById == null)
		{
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			AEHOBKJIEPP.Add(LKPKEOCIFAI.NAENBGFCNIA.GetDataById(dataById.BJHIGAPDGBP[i]));
		}
		AEHOBKJIEPP.Sort((FCPMDGCFGBM l, FCPMDGCFGBM r) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE5*/;
		});
		OJPFDNNDINJ();
		IHBFJJMOFCH();
		MFALCAHBGCH(1u);
	}
}
