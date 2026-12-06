using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NBPPALPHLLH
{
	private List<NLPEHPEDIEA> EMAIJHHCIJA = new List<NLPEHPEDIEA>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text CDCGHBEGJLM;

	private RectTransform ACMDEHHIFDI;

	private Text LFCHIOKCEAM;

	private ScrollListChild FAALMOIFKAC;

	public void PKBKGFGNFBL(List<Tuple<LAPEEEBLNEP, Tuple<int, string>>> EBAKLNPAJNK)
	{
		if (EBAKLNPAJNK.Count == 0)
		{
			return;
		}
		if (EBAKLNPAJNK.get_Item(0).Item1 == LAPEEEBLNEP.Round)
		{
			CDCGHBEGJLM.text = EBAKLNPAJNK.get_Item(0).Item2.Item2;
		}
		bool flag = false;
		if (EBAKLNPAJNK.Count >= 2 && EBAKLNPAJNK.get_Item(1).Item1 == LAPEEEBLNEP.PunishScore)
		{
			flag = true;
			LFCHIOKCEAM.text = EBAKLNPAJNK.get_Item(1).Item2.Item2;
		}
		ACMDEHHIFDI.KJKHOEOBEPE(flag);
		foreach (NLPEHPEDIEA item in EMAIJHHCIJA)
		{
			item.AGHHMENBCAK(IDJOLHPECMD: false);
		}
		int num = ((!flag) ? 1 : 2);
		if (num >= EBAKLNPAJNK.Count)
		{
			return;
		}
		for (int i = num; i < EBAKLNPAJNK.Count; i++)
		{
			NLPEHPEDIEA nLPEHPEDIEA;
			if (i - num >= EMAIJHHCIJA.Count)
			{
				nLPEHPEDIEA = new NLPEHPEDIEA(FAALMOIFKAC.GHHMGPGKEBD());
				EMAIJHHCIJA.Add(nLPEHPEDIEA);
			}
			else
			{
				nLPEHPEDIEA = EMAIJHHCIJA.get_Item(i - num);
			}
			nLPEHPEDIEA.PKBKGFGNFBL(EBAKLNPAJNK.get_Item(i).Item2);
			nLPEHPEDIEA.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CDCGHBEGJLM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RoundS");
		ACMDEHHIFDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPunish");
		LFCHIOKCEAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PunishDetail");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	public void MHEEICBDOEE()
	{
		foreach (NLPEHPEDIEA item in EMAIJHHCIJA)
		{
			item.MHEEICBDOEE();
		}
		EMAIJHHCIJA.Clear();
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NBPPALPHLLH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
