using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GPDOLCKBOOJ
{
	private readonly Sprite FBLDLBCAAKD;

	private readonly Color DBBDIODOJMI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image GCLAMIDCKEG;

	private Text MJMIPKLNPOA;

	private Text AMFPGGLMNAH;

	private ScrollListChild FAALMOIFKAC;

	public void PKBKGFGNFBL(MPHIDDEJKGE MOAJIEMGNMA, IIGDHHJMJBH LFGKPEADLAK, bool ONCAPKLOOJL, string KEEFKJOJBNF)
	{
		GCLAMIDCKEG.sprite = FBLDLBCAAKD;
		if (!string.IsNullOrEmpty(MOAJIEMGNMA?.GPCAEFFCAME))
		{
			Sprite sprite = APCFNMEIDEM.CJNGONEAOEM("End", MOAJIEMGNMA.GPCAEFFCAME);
			if (sprite != null)
			{
				GCLAMIDCKEG.sprite = sprite;
			}
		}
		string text = MOAJIEMGNMA?.DDBGCAIMJOJ ?? string.Empty;
		MJMIPKLNPOA.text = KEEFKJOJBNF ?? string.Empty;
		AMFPGGLMNAH.text = text;
		AMFPGGLMNAH.color = (ONCAPKLOOJL ? Color.white : DBBDIODOJMI);
		Dictionary<uint, uint> dictionary = LFGKPEADLAK?.CDLGLPAMBLK;
		if (FAALMOIFKAC == null)
		{
			return;
		}
		FAALMOIFKAC.PNIJEOPHBEE();
		if (dictionary == null)
		{
			return;
		}
		List<uint> list = new List<uint>(dictionary.Keys);
		list.Sort();
		foreach (uint item in list)
		{
			Transform transform = FAALMOIFKAC.JBJILGPFMHJ();
			if (!(transform == null))
			{
				new CBCGPNPIKAL(transform).PKBKGFGNFBL(item, dictionary.get_Item(item));
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		FAALMOIFKAC?.PNIJEOPHBEE();
	}

	public GPDOLCKBOOJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FBLDLBCAAKD = GCLAMIDCKEG.sprite;
		DBBDIODOJMI = AMFPGGLMNAH.color;
	}
}
