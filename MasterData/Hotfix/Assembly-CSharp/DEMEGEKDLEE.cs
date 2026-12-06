using System;
using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public class DEMEGEKDLEE
{
	private List<DHIKGMEDAIK> OOCBGKIJIFC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform HFGHFMJGDEH;

	private RectTransform ABDAKAGFPMD;

	private RectTransform EHHBDGAEGMA;

	public RectTransform GPLMLFFEAAI => EHHBDGAEGMA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		ABDAKAGFPMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_HyperlinkInfoItem");
		EHHBDGAEGMA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPs_Close");
	}

	public void ELJDKKKMBPP(EEEDIEHKNPC.BuffDetailInfo GIHDGNHMCCC, ref int CCFNJIAIHMB)
	{
		List<EEEDIEHKNPC.BuffDetailInfo> exBuffInfos = GIHDGNHMCCC.ExBuffInfos;
		for (int i = 0; i < exBuffInfos.Count + 1; i++)
		{
			EEEDIEHKNPC.BuffDetailInfo buffDetailInfo;
			if (i == 0 && CCFNJIAIHMB == 0)
			{
				buffDetailInfo = GIHDGNHMCCC;
			}
			else
			{
				if (i == 0)
				{
					continue;
				}
				buffDetailInfo = exBuffInfos.get_Item(i - 1);
			}
			if (!string.IsNullOrEmpty(buffDetailInfo.BuffSimpleDetailDes) && (i == 0 || !buffDetailInfo.IsDuplicate))
			{
				Transform transform = ((HFGHFMJGDEH.childCount <= CCFNJIAIHMB) ? UnityEngine.Object.Instantiate(ABDAKAGFPMD, HFGHFMJGDEH, worldPositionStays: false) : HFGHFMJGDEH.GetChild(CCFNJIAIHMB));
				CCFNJIAIHMB++;
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				DHIKGMEDAIK dHIKGMEDAIK = new DHIKGMEDAIK(transform);
				dHIKGMEDAIK.PKBKGFGNFBL(buffDetailInfo.Name, buffDetailInfo.BuffSimpleDetailDes);
				OOCBGKIJIFC.Add(dHIKGMEDAIK);
				if (buffDetailInfo.ExBuffInfos.Count != 0 && i != 0)
				{
					ELJDKKKMBPP(buffDetailInfo, ref CCFNJIAIHMB);
				}
			}
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public DEMEGEKDLEE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LMJKMHLNMFK(string LOFOELMBDBM, string CKDEHPPKOEB)
	{
		Transform obj = ((HFGHFMJGDEH.childCount > 0) ? HFGHFMJGDEH.GetChild(0) : UnityEngine.Object.Instantiate(ABDAKAGFPMD, HFGHFMJGDEH, worldPositionStays: false));
		obj.KJKHOEOBEPE(JLDANEKNAAH: true);
		new DHIKGMEDAIK(obj).PKBKGFGNFBL(LOFOELMBDBM, CKDEHPPKOEB);
	}

	public void NEPDCPHDPAO(string CADIHAFMLIN)
	{
		HNPDKPBBNJF.ABABFFDGNDJ(HFGHFMJGDEH, ECACABAAFDJ: false);
		if (CADIHAFMLIN.StartsWith("Sp:"))
		{
			NBADOACPLGH.SimpleHyperText simpleHyperText = CIGNDCKJLMF.OOANHDIFNIF<NBADOACPLGH.SimpleHyperText>(Convert.FromBase64String(CADIHAFMLIN.Substring("Sp:".Length)));
			LMJKMHLNMFK(simpleHyperText.Name, simpleHyperText.Desc);
			return;
		}
		EEEDIEHKNPC.BuffDetailInfo gIHDGNHMCCC = CIGNDCKJLMF.OOANHDIFNIF<EEEDIEHKNPC.BuffDetailInfo>(Convert.FromBase64String(CADIHAFMLIN));
		OOCBGKIJIFC = new List<DHIKGMEDAIK>();
		int CCFNJIAIHMB = 0;
		ELJDKKKMBPP(gIHDGNHMCCC, ref CCFNJIAIHMB);
	}
}
