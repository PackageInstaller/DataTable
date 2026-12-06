using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HOOOPLKAEEA
{
	private readonly List<MOMGDJENKGC> PJEFADPNMBC = new List<MOMGDJENKGC>();

	private readonly List<ScrollListChild> BNNNECNPNHN = new List<ScrollListChild>();

	private readonly Sprite FBLDLBCAAKD;

	private Action<MKGFCAGOKMA> JIDGKJIHOPI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private ScrollListChild KFLCCCANADO;

	private Text JNIFLDMOINM;

	private Image GCLAMIDCKEG;

	private RectTransform LCJBOPKNICI;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KFLCCCANADO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ProtocolRows");
		JNIFLDMOINM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Description");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
	}

	private void CLPKBHEOCDC(ScrollListChild MBGNAOPMGKG, bool IICBGLHGPFA, MKGFCAGOKMA GMIPMGAEFIL)
	{
		MOMGDJENKGC mOMGDJENKGC = new MOMGDJENKGC(MBGNAOPMGKG.DADLGCOOECC());
		mOMGDJENKGC.PKBKGFGNFBL(GMIPMGAEFIL, IICBGLHGPFA, JIDGKJIHOPI);
		mOMGDJENKGC.AGHHMENBCAK(IDJOLHPECMD: true);
		PJEFADPNMBC.Add(mOMGDJENKGC);
	}

	public void PKBKGFGNFBL(NLMBNNKCAJH KMILAJFPNFC, bool JOIOEPNLEOB, Action<MKGFCAGOKMA> OBCBPFPFOEO)
	{
		EIIKFFONCPN();
		JIDGKJIHOPI = OBCBPFPFOEO;
		DCLHIBHKHKB.text = KMILAJFPNFC?.MOLMKCBPIAH ?? string.Empty;
		JNIFLDMOINM.text = KMILAJFPNFC?.CBKAMNBKFLA ?? string.Empty;
		LCJBOPKNICI.KJKHOEOBEPE(JOIOEPNLEOB);
		GCLAMIDCKEG.sprite = FBLDLBCAAKD;
		if (KMILAJFPNFC != null && !string.IsNullOrEmpty(KMILAJFPNFC.GPCAEFFCAME))
		{
			Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(KMILAJFPNFC.GPCAEFFCAME);
			if (sprite != null)
			{
				GCLAMIDCKEG.sprite = sprite;
			}
		}
		if (KMILAJFPNFC == null)
		{
			return;
		}
		if (KMILAJFPNFC.NKFCKCIHLJD == 0)
		{
			ScrollListChild mBGNAOPMGKG = MHHGEBPKBGF();
			{
				foreach (MKGFCAGOKMA item in KMILAJFPNFC.NNJELAHPNIH)
				{
					CLPKBHEOCDC(mBGNAOPMGKG, KMILAJFPNFC.HKAONPKOOLC != 0, item);
				}
				return;
			}
		}
		foreach (MKGFCAGOKMA item2 in KMILAJFPNFC.NNJELAHPNIH)
		{
			CLPKBHEOCDC(MHHGEBPKBGF(), KMILAJFPNFC.HKAONPKOOLC != 0, item2);
		}
	}

	private void EIIKFFONCPN()
	{
		foreach (MOMGDJENKGC item in PJEFADPNMBC)
		{
			item.MHEEICBDOEE();
		}
		PJEFADPNMBC.Clear();
		foreach (ScrollListChild item2 in BNNNECNPNHN)
		{
			item2.PNIJEOPHBEE();
		}
		BNNNECNPNHN.Clear();
		KFLCCCANADO.PNIJEOPHBEE();
		KFLCCCANADO.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private ScrollListChild MHHGEBPKBGF()
	{
		Transform transform = KFLCCCANADO.DADLGCOOECC();
		transform.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ScrollListChild component = transform.GetComponent<ScrollListChild>();
		Transform childItem = component.childItem;
		if (childItem != null && childItem.IsChildOf(component.transform))
		{
			childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		BNNNECNPNHN.Add(component);
		return component;
	}

	public void OCNBCIADBHH(IDictionary<uint, uint> NFLEDIJOBDA)
	{
		foreach (MOMGDJENKGC item in PJEFADPNMBC)
		{
			bool aEGBDPPNNHC = NFLEDIJOBDA.TryGetValue(item.HILHMKMPPIO.IMEGLDFKOOA, out var value) && value == item.HILHMKMPPIO.GIJACPNFDLI;
			item.OCJHPGDFPFE(aEGBDPPNNHC);
		}
	}

	public HOOOPLKAEEA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FBLDLBCAAKD = GCLAMIDCKEG.sprite;
		KFLCCCANADO.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void MHEEICBDOEE()
	{
		EIIKFFONCPN();
		JIDGKJIHOPI = null;
	}
}
