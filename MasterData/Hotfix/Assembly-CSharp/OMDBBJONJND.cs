using System;
using System.Collections.Generic;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OMDBBJONJND
{
	private List<OEGCGFIANFC> LMONCBPPNJA = new List<OEGCGFIANFC>();

	private Action<int, uint> GLNKIDPBGHO;

	private int GBFDGLCHEBG;

	private Text OKPJMKFLGAE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private UIRichText AOKPOIPIECP;

	private RectTransform ONAHKCACMHK;

	public OMDBBJONJND(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		if (AOKPOIPIECP == null)
		{
			OKPJMKFLGAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextInfo");
		}
	}

	private void NECGNMNOAGI(uint JDIOPLGDMBD)
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).ABOELDBLCDH(JDIOPLGDMBD);
		}
		GLNKIDPBGHO?.Invoke(GBFDGLCHEBG, JDIOPLGDMBD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		AOKPOIPIECP = EBPOFLJGDIC.GMBACJEEACH<UIRichText>("mTextInfo");
		ONAHKCACMHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Info");
	}

	public void JIMKOMFNGKN(uint JDIOPLGDMBD)
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).ABOELDBLCDH(JDIOPLGDMBD);
		}
	}

	public bool PLCKMMNMOFK(int JFDBEBMJNEE, uint KAPGOLLJCCL, uint JDIOPLGDMBD)
	{
		NMBNLIDCPBE dataById = LKPKEOCIFAI.OBJIMDGIGKH.GetDataById(KAPGOLLJCCL);
		for (int i = 0; i < dataById.OBADNIKPGMD.Count; i++)
		{
			if (JDIOPLGDMBD == dataById.OBADNIKPGMD[i])
			{
				for (int j = 0; j < LMONCBPPNJA.Count; j++)
				{
					LMONCBPPNJA.get_Item(j).ABOELDBLCDH(JDIOPLGDMBD);
				}
				return true;
			}
		}
		return false;
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).MHEEICBDOEE();
		}
		LMONCBPPNJA.Clear();
		if (null != IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void DOBDKAFNMLP(int JFDBEBMJNEE, uint KAPGOLLJCCL)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		NMBNLIDCPBE dataById = LKPKEOCIFAI.OBJIMDGIGKH.GetDataById(KAPGOLLJCCL);
		if (OKPJMKFLGAE != null)
		{
			OKPJMKFLGAE.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.OAHPOCMEFNJ);
		}
		else
		{
			AOKPOIPIECP.text = JPKBLHJDOAI.MEKONCAOKFG(dataById.OAHPOCMEFNJ);
		}
		for (int i = 0; i < dataById.OBADNIKPGMD.Count; i++)
		{
			OEGCGFIANFC oEGCGFIANFC;
			if (i >= LMONCBPPNJA.Count)
			{
				oEGCGFIANFC = new OEGCGFIANFC(FAALMOIFKAC.GHHMGPGKEBD());
				LMONCBPPNJA.Add(oEGCGFIANFC);
			}
			else
			{
				oEGCGFIANFC = LMONCBPPNJA.get_Item(i);
			}
			oEGCGFIANFC.DOBDKAFNMLP(dataById.OBADNIKPGMD[i]);
			oEGCGFIANFC.PPCLPDHBEPJ(NECGNMNOAGI);
		}
	}

	public void PPCLPDHBEPJ(Action<int, uint> HNKHJMHBHPB)
	{
		GLNKIDPBGHO = HNKHJMHBHPB;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint KAPGOLLJCCL)
	{
		GBFDGLCHEBG = JFDBEBMJNEE;
		AGBKCNCFBLL dataById = LKPKEOCIFAI.BGDNBADELOB.GetDataById(KAPGOLLJCCL);
		AOKPOIPIECP.text = FKMFKJHEBJL.HILLBIENGDC(dataById.BJHIGAPDGBP, NBADOACPLGH.BGKJEOKCGDO(dataById.MIHAPKELLIE.EFBNCCHMFCE), dataById.EKLCJLPPFLD);
		AOKPOIPIECP.GetComponent<UIRichText>()?.EDGMLECEGOB(null);
		ONAHKCACMHK.KJKHOEOBEPE(dataById.OBADNIKPGMD.Count > 1);
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		for (int j = 0; j < dataById.OBADNIKPGMD.Count; j++)
		{
			if (j >= LMONCBPPNJA.Count)
			{
				OEGCGFIANFC item = new OEGCGFIANFC(FAALMOIFKAC.GHHMGPGKEBD());
				LMONCBPPNJA.Add(item);
			}
			LMONCBPPNJA.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: true);
			LMONCBPPNJA.get_Item(j).PKBKGFGNFBL(dataById.OBADNIKPGMD[j], dataById.OBADNIKPGMD.Count);
			LMONCBPPNJA.get_Item(j).PPCLPDHBEPJ(NECGNMNOAGI);
		}
	}
}
