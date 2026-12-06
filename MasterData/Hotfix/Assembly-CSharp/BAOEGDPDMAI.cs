using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BAOEGDPDMAI
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FKKLHFHLCFH;

	private Text MDNDDKMAPMM;

	private Text GEDMKCDIAID;

	private Text KIFBEPFBJML;

	private Text BHDJDEFNMAL;

	private Text COJHPHBNIFC;

	private Text JBBGBKGHMPL;

	private Text BGMGBCBCJDD;

	private RectTransform GNKBEFFADIE;

	private Text MLHMPKOHMED;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FKKLHFHLCFH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum1_1");
		MDNDDKMAPMM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum1_2");
		GEDMKCDIAID = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum2_1");
		KIFBEPFBJML = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum2_2");
		BHDJDEFNMAL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum3_1");
		COJHPHBNIFC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_RewardNum3_2");
		JBBGBKGHMPL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1_1");
		BGMGBCBCJDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1_2");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		MLHMPKOHMED = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Pro");
	}

	public void MHEEICBDOEE()
	{
	}

	public BAOEGDPDMAI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void LAOHAIGECEA()
	{
		NJCJHFOMOIL.KMNEEFELOLC();
	}

	public void PKBKGFGNFBL()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		Dictionary<uint, (uint, uint)> dictionary = PLFFLBMABNE.NFNJLFLPMKK();
		var (num, num2) = dictionary.get_Item(3u);
		FKKLHFHLCFH.text = num.ToString();
		MDNDDKMAPMM.text = "/" + num2;
		var (num3, num4) = dictionary.get_Item(2u);
		GEDMKCDIAID.text = num3.ToString();
		KIFBEPFBJML.text = "/" + num4;
		var (num5, num6) = dictionary.get_Item(1u);
		BHDJDEFNMAL.text = num5.ToString();
		COJHPHBNIFC.text = "/" + num6;
		List<(string, bool)> list = PLFFLBMABNE.LEALLLBDBLN();
		int num7 = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Item2)
			{
				num7++;
			}
		}
		JBBGBKGHMPL.text = num7.ToString();
		BGMGBCBCJDD.text = "/" + list.Count;
		GNKBEFFADIE.gameObject.SetActive(num7 >= list.Count);
		if (PLFFLBMABNE.LJMPIMCJLJO() == string.Empty)
		{
			MLHMPKOHMED.text = HOMJKCMHFCE.OEFJKLGKDEC(240209);
		}
		else
		{
			MLHMPKOHMED.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(396048), PLFFLBMABNE.LJMPIMCJLJO());
		}
	}
}
