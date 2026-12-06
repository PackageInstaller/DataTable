using System;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DGMBFGFJKOM : LCJIEFKDFPH
{
	public Transform DINGIBIDNNF;

	public Transform KMJIHGABOMM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text IOJBJAMMPDH;

	private Text LDIMAGLOLCN;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform NFKIDPLLFGA;

	private RectTransform PLJBPGHCCPJ;

	private RectTransform GFKAKJMGIHB;

	private RectTransform MICPKDGIMAK;

	private RectTransform BBLBDJPDKKI;

	private RectTransform IGECKJOHAGA;

	private RectTransform ONDHAEMLPBC;

	private Image IOOGPBENLHI;

	private Image EPKOJGCOCJN;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform HHACCHJFOGN => FAALMOIFKAC.transform;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	public new Transform OEABMBOGEFB => PLJBPGHCCPJ;

	public override void MHEEICBDOEE()
	{
	}

	public DGMBFGFJKOM(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementEggHuntInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		DINGIBIDNNF = NMMILDIJDLE;
		CABFAEFNFJI(KMJIHGABOMM);
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		if (OONDKLOOFHB.AKKIOHAPEMJ == EGAHAJMOIEO.Win)
		{
			IGECKJOHAGA.gameObject.SetActive(value: true);
			ONDHAEMLPBC.gameObject.SetActive(value: false);
			IOJBJAMMPDH.text = JPKBLHJDOAI.MEKONCAOKFG(PLIAKPIMEOB.CKODOHIKMIF);
			return;
		}
		IGECKJOHAGA.gameObject.SetActive(value: false);
		ONDHAEMLPBC.gameObject.SetActive(value: true);
		uint num = LKPKEOCIFAI.GKAMLPIDIHB.GetDataById(PLIAKPIMEOB.BJHIGAPDGBP).GNNMAIPDODC;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NKPKMHFODBA.GetDataById(num).BJHIGAPDGBP;
		int index = new System.Random().Next(repeatedField.Count);
		PBKOJNBKLBG dataById = LKPKEOCIFAI.FOCLBIEACDG.GetDataById(repeatedField[index]);
		LDIMAGLOLCN.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.ODABMLGKIBL);
		IOOGPBENLHI.sprite = APCFNMEIDEM.IIJIOGDLGDF(dataById.OAHHPBPBHIC);
		EPKOJGCOCJN.sprite = APCFNMEIDEM.IIJIOGDLGDF(dataById.OAHHPBPBHIC);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IOJBJAMMPDH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Target");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		PLJBPGHCCPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItemList");
		GFKAKJMGIHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRoot");
		MICPKDGIMAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTarget");
		BBLBDJPDKKI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTargetIcon");
		IGECKJOHAGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWin");
		ONDHAEMLPBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpFail");
		IOOGPBENLHI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon1");
		EPKOJGCOCJN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon2");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
