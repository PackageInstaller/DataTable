using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLKKEDCJDCA
{
	private readonly Color JJIFCMNHFKC;

	private readonly Color IMNLPJPNGAE;

	private List<DMMCLNFFEJN> LMONCBPPNJA = new List<DMMCLNFFEJN>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild ILFJMIBAGAF;

	private Image FFDOOFADBAL;

	private Image CKLJFHJLKFB;

	public List<DMMCLNFFEJN> NBGJBKAKGMN => LMONCBPPNJA;

	public PLKKEDCJDCA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		JJIFCMNHFKC = FFDOOFADBAL.color;
		IMNLPJPNGAE = CKLJFHJLKFB.color;
	}

	private void OEPMCEFCPOG()
	{
		FFDOOFADBAL.color = JJIFCMNHFKC;
		CKLJFHJLKFB.color = IMNLPJPNGAE;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ILFJMIBAGAF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentPart");
		FFDOOFADBAL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorBg");
		CKLJFHJLKFB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ColorDot");
	}

	public void MHEEICBDOEE()
	{
		foreach (DMMCLNFFEJN item in LMONCBPPNJA)
		{
			item.MHEEICBDOEE();
		}
		LMONCBPPNJA.Clear();
		OEPMCEFCPOG();
		if (null != IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public DMMCLNFFEJN HOCILCFOJPI()
	{
		if (LMONCBPPNJA.Count <= 0)
		{
			return null;
		}
		return LMONCBPPNJA.get_Item(0);
	}

	public void JFAOJODHNFA(List<CNMMKFNGAMN> JDAEEENFGLH, int BLBAOLKJKLI, string HJCGFDLGNMJ, Action<DMMCLNFFEJN> EKKHGACDHMG, uint HGMBJJFPHNP, Func<int, float, object> HGGEDFJPAPK)
	{
		DCLHIBHKHKB.text = HJCGFDLGNMJ;
		if (HGGEDFJPAPK == null)
		{
			OEPMCEFCPOG();
		}
		else
		{
			FFDOOFADBAL.color = (Color)HGGEDFJPAPK(BLBAOLKJKLI, JJIFCMNHFKC.a);
			CKLJFHJLKFB.color = (Color)HGGEDFJPAPK(BLBAOLKJKLI, IMNLPJPNGAE.a);
		}
		int num = 0;
		foreach (CNMMKFNGAMN item in JDAEEENFGLH)
		{
			DMMCLNFFEJN dMMCLNFFEJN;
			if (num >= LMONCBPPNJA.Count)
			{
				dMMCLNFFEJN = new DMMCLNFFEJN(ILFJMIBAGAF.GHHMGPGKEBD());
				LMONCBPPNJA.Add(dMMCLNFFEJN);
			}
			else
			{
				dMMCLNFFEJN = LMONCBPPNJA.get_Item(num);
			}
			dMMCLNFFEJN.IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: true);
			dMMCLNFFEJN.GCEJBJHKDON(item, EKKHGACDHMG);
			dMMCLNFFEJN.CBIPHMHCHHI(HGMBJJFPHNP == item.IHCHOJFOAAJ);
			num++;
		}
		for (int i = num; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).IGPGPFPFPKL().KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
