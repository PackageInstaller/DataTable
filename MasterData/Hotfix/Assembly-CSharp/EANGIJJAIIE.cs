using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EANGIJJAIIE
{
	private int GBFDGLCHEBG;

	private uint FFEKBIMOLKK;

	private Action<int, uint> OJODIGAOEOA;

	private List<FLDOFCEJCDF> BHKOIAIBCON = new List<FLDOFCEJCDF>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild BAJFJOLFKEA;

	private RectTransform DLKGNKNFGEA;

	private RectTransform OKDDFIBONLK;

	private GFButton IGBMFEGABMM;

	private Image GEJDEBKKECA;

	private RectTransform GMJGMENDLDL;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void FJNHIPFPBME(GameObject PJIBLJBPEAO)
	{
		OJODIGAOEOA?.Invoke(GBFDGLCHEBG, FFEKBIMOLKK);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BAJFJOLFKEA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mGrpChrList");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		IGBMFEGABMM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtnItem");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint IHCHOJFOAAJ, Action<int, uint> NIOBIPNJGOF, string MGGJLFCKDJH)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		FFEKBIMOLKK = IHCHOJFOAAJ;
		OJODIGAOEOA = NIOBIPNJGOF;
		AJACDABMNED dataById = LKPKEOCIFAI.EEPAJDPCLIH.GetDataById(IHCHOJFOAAJ);
		KNJIPKOPCLH dataById2 = LKPKEOCIFAI.KFMKALECNJI.GetDataById(dataById.EAHLKOBOILN);
		IELHAICHKBE iELHAICHKBE = Singleton<ELCLECKEIGP>.Instance.NCLCOOHOLJN(dataById.EAHLKOBOILN);
		GMJGMENDLDL.KJKHOEOBEPE(iELHAICHKBE == IELHAICHKBE.Completed);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(dataById2.LOFOELMBDBM);
		for (int i = 0; i < BHKOIAIBCON.Count; i++)
		{
			BHKOIAIBCON.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < dataById2.AHIMLLJCLLP.Count; j++)
		{
			if (BHKOIAIBCON.Count <= j)
			{
				FLDOFCEJCDF item = new FLDOFCEJCDF(BAJFJOLFKEA.GHHMGPGKEBD());
				BHKOIAIBCON.Add(item);
			}
			BHKOIAIBCON.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: true);
			BHKOIAIBCON.get_Item(j).KPGDDECJGOJ(dataById2.AHIMLLJCLLP[j]);
		}
		for (int k = dataById2.AHIMLLJCLLP.Count; k < dataById2.AHIMLLJCLLP.Count + dataById2.LKLPMOHMOJM.Count; k++)
		{
			if (BHKOIAIBCON.Count <= k)
			{
				FLDOFCEJCDF item2 = new FLDOFCEJCDF(BAJFJOLFKEA.GHHMGPGKEBD());
				BHKOIAIBCON.Add(item2);
			}
			BHKOIAIBCON.get_Item(k).AGHHMENBCAK(IDJOLHPECMD: true);
			BHKOIAIBCON.get_Item(k).APEDNNMBEED(dataById2.LKLPMOHMOJM[k - dataById2.AHIMLLJCLLP.Count]);
		}
		DLKGNKNFGEA.KJKHOEOBEPE(iELHAICHKBE == IELHAICHKBE.Disable);
		if (ColorUtility.TryParseHtmlString(MGGJLFCKDJH, out var color))
		{
			GEJDEBKKECA.color = color;
		}
		CIDLCCCDLBH();
	}

	public EANGIJJAIIE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(IGBMFEGABMM).onClick = FJNHIPFPBME;
	}

	public void CIDLCCCDLBH()
	{
		OKDDFIBONLK.KJKHOEOBEPE(Singleton<ELCLECKEIGP>.Instance.HCHBJEMGAFF.IndexOf(FFEKBIMOLKK) < 0);
	}
}
