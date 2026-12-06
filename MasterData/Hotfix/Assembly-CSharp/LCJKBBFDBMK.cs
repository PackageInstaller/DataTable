using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LCJKBBFDBMK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private uint EBGHHMIKNKK;

	private int KFADOHJHCFD;

	private DNAENOMKKCH FNLICOBCANL;

	private bool IGADDFPFCKF;

	private MapField<uint, uint> POEDINDGEEO;

	private int AOAGHJHIFIN;

	private uint GGABHNCBJJA;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform LOAOHMCALCD;

	private Text MJMIPKLNPOA;

	private ScrollListChild LAFBFBGCBIP;

	private ScrollListChild JFAHKNOBLNL;

	private GFButton DBMNIHKPFEJ;

	private GFButton MFBAAJGJCAE;

	private RectTransform BPHOHGJFFDP;

	private Text IMKIHMAHPHJ;

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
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

	private void BECGLGNGOJH()
	{
		LOAOHMCALCD.gameObject.JMHGAPHAOEO(IGADDFPFCKF);
		MJMIPKLNPOA.text = KFADOHJHCFD.ToString();
		for (int i = 0; i < FNLICOBCANL.PLIAKHMANGH.Count; i++)
		{
			new HMDOOLELABM(LAFBFBGCBIP.GHHMGPGKEBD()).PKBKGFGNFBL(FNLICOBCANL.PLIAKHMANGH[i], AOAGHJHIFIN);
		}
		if (POEDINDGEEO == null || POEDINDGEEO.Count <= 0)
		{
			BPHOHGJFFDP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			uint num = FNLICOBCANL.PLIAKHMANGH[FNLICOBCANL.PLIAKHMANGH.Count - 1];
			MHGFGEGDNPI dataById = LKPKEOCIFAI.BAMJEADNKLG.GetDataById(num);
			if (AOAGHJHIFIN < dataById.JANBCAGKDBA)
			{
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(276029);
			}
			else
			{
				IMKIHMAHPHJ.text = HOMJKCMHFCE.OEFJKLGKDEC(276028);
			}
			return;
		}
		BPHOHGJFFDP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		foreach (KeyValuePair<uint, uint> item in POEDINDGEEO)
		{
			new MJHJCPICCOD(JFAHKNOBLNL.GHHMGPGKEBD()).OEFDOBHINHI(item.Key, (int)item.Value, 0L);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LOAOHMCALCD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewScore");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		LAFBFBGCBIP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Target");
		JFAHKNOBLNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSLC_Item");
		DBMNIHKPFEJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Again");
		MFBAAJGJCAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Finish");
		BPHOHGJFFDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hint");
		IMKIHMAHPHJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Empty");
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

	public LCJKBBFDBMK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		MPPFEBHFPMD mPPFEBHFPMD = BLBAOLKJKLI.CEGOMBCLFEM as MPPFEBHFPMD;
		EBGHHMIKNKK = mPPFEBHFPMD.GICFPAGICGE;
		KFADOHJHCFD = mPPFEBHFPMD.NNLCPNPGPOO;
		IGADDFPFCKF = mPPFEBHFPMD.FODBJDFHHJC;
		POEDINDGEEO = mPPFEBHFPMD.CDLGLPAMBLK;
		AOAGHJHIFIN = mPPFEBHFPMD.JPHBINHCMEL;
		GGABHNCBJJA = mPPFEBHFPMD.FHIJJKLFAHG;
	}

	private void NDAOBEOHOFP(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JAIIJHEMOBD>.Instance.CCJCDDDMHML(GGABHNCBJJA))
		{
			Singleton<JAIIJHEMOBD>.Instance.MNAAGFGOLPM();
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionSettlementDialog);
		Singleton<MessageSystemEx>.Instance.SendMessage(41202u, null);
	}

	private void MPCNKJNKGOL()
	{
		FNLICOBCANL = LKPKEOCIFAI.DANCCDPBNBH.GetDataById(EBGHHMIKNKK);
		MHCKECCEIAH.DCCGIKDBLPO(DBMNIHKPFEJ).onClick = NDAOBEOHOFP;
		MHCKECCEIAH.DCCGIKDBLPO(MFBAAJGJCAE).onClick = MMKEHECMLGO;
	}

	private void MMKEHECMLGO(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JAIIJHEMOBD>.Instance.CCJCDDDMHML(GGABHNCBJJA))
		{
			Singleton<JAIIJHEMOBD>.Instance.MNAAGFGOLPM();
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionSettlementDialog);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIAuditionGamePanel);
		Singleton<MessageSystemEx>.Instance.SendMessage(41203u, null);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MPCNKJNKGOL();
		BECGLGNGOJH();
	}
}
