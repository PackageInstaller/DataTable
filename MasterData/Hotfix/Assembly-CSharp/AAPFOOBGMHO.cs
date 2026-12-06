using System.Collections.Generic;
using GF2.SDK;
using MICASDK;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AAPFOOBGMHO : LAFHHMMEIFI
{
	private MJHJCPICCOD IFJPLLKBEAI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button CLGCPGOHAND;

	private Button GFKJCDIECBK;

	private ScrollListChild KOAOKFEEHHA;

	private RectTransform CPGCFLLBDBD;

	private Text NKFLLBODAHL;

	private Text DOAJLEEHMAH;

	private RectTransform OPAAPPKFDBD;

	private Image MKCBKOMFPAI;

	public AAPFOOBGMHO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(GFKJCDIECBK).onClick = NFAMDIMLLCC;
		IFJPLLKBEAI = new MJHJCPICCOD(KOAOKFEEHHA.JBJILGPFMHJ());
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Detail");
		GFKJCDIECBK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStart");
		KOAOKFEEHHA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItem");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		NKFLLBODAHL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleName");
		DOAJLEEHMAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextDes");
		OPAAPPKFDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCode");
		MKCBKOMFPAI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QRCode");
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	public void MHEEICBDOEE()
	{
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public override void GCOIBHGFMOC()
	{
		IFJPLLKBEAI.MHEEICBDOEE();
		base.GCOIBHGFMOC();
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		NKFLLBODAHL.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		DOAJLEEHMAH.text = dataById.CKDEHPPKOEB.EFBNCCHMFCE;
		CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: false);
		GFKJCDIECBK.KJKHOEOBEPE(!EHOHPEIGEMI());
		OPAAPPKFDBD.KJKHOEOBEPE(EHOHPEIGEMI());
		CHHNBGHOLJJ dataById2 = LKPKEOCIFAI.BBNADOBCBGO.GetDataById(FNGJOOCFPDL);
		foreach (KeyValuePair<uint, uint> item in dataById2.NLDIEBOKMDP)
		{
			IFJPLLKBEAI.OEFDOBHINHI(item.Key, (int)item.Value, 0L);
		}
		string dODKGCADFJN = "Assets/_UI/UIRes/Sprites/Activity/WeChat/" + dataById2.GPCAEFFCAME + ".png";
		MKCBKOMFPAI.sprite = APCFNMEIDEM.FMDKIMCMDMB(dODKGCADFJN);
	}

	private bool EHOHPEIGEMI()
	{
		return true;
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		string platformUrl = ClientConfig.GetPlatformUrl("wxg_retention_web_url");
		if (!Singlet<PlatformLoginManager>.Instance.OpenApplicationURL(platformUrl))
		{
			OIIOOCMHDAO.AMFGFCBLEDG(9u, FNGJOOCFPDL);
			HELGKFALMAF.FJCKNDEFDKB(platformUrl, DBCBNIIACHO.OutSourceURL);
		}
	}
}
