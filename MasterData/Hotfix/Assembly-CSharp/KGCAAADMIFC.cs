using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KGCAAADMIFC
{
	private List<MJHJCPICCOD> LMONCBPPNJA = new List<MJHJCPICCOD>();

	private HAJPDBCPEJG AMNLAPCHKLM;

	public Action MJOIPNPBIKH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text GAPBBEOBNKF;

	private Component DCLHIBHKHKB;

	private Component PNKBEIFEHIH;

	private Component HJJAJDEFHFF;

	private Button NMLEDDFACCG;

	private Component HCCCMKBBEIF;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform JDNIKOMNPDF;

	private RectTransform GKDDENBLEGI;

	private RectTransform OLOGEPBAGOD;

	public KGCAAADMIFC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = ABKEHLDNPFD;
	}

	private void ABKEHLDNPFD(GameObject PJIBLJBPEAO)
	{
		MJOIPNPBIKH?.Invoke();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GAPBBEOBNKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lv");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Name");
		PNKBEIFEHIH = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_Text_Time");
		HJJAJDEFHFF = EBPOFLJGDIC.GMBACJEEACH<Component>("mBtn_ComBtn3ItemR");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<Component>("mObj_RedPoint");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JDNIKOMNPDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnComplete");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		OLOGEPBAGOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReceive");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(HAJPDBCPEJG DMLAAAJAFLL)
	{
		AMNLAPCHKLM = DMLAAAJAFLL;
		PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventTask, DMLAAAJAFLL.IHCHOJFOAAJ);
		JDNIKOMNPDF.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.NotComplete);
		NMLEDDFACCG.transform.parent.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.CanReceive);
		GKDDENBLEGI.KJKHOEOBEPE(pNJFNFMIEAA == PNJFNFMIEAA.Received);
		GAPBBEOBNKF.text = DMLAAAJAFLL.BFMLOLHOLPC.EFBNCCHMFCE;
		int num = 0;
		List<uint> list = DMLAAAJAFLL.EMPMEEGDDMO.Keys.ToList();
		list.Sort();
		foreach (uint item in list)
		{
			uint iNBEPFFJIJG = DMLAAAJAFLL.EMPMEEGDDMO[item];
			if (LMONCBPPNJA.Count <= num)
			{
				LMONCBPPNJA.Add(new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(item);
			LMONCBPPNJA.get_Item(num).AGBIEHDPONB(oEDJAIAEONJ, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
			LMONCBPPNJA.get_Item(num).OEHACFHOMIH(pNJFNFMIEAA == PNJFNFMIEAA.Received);
			num++;
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
