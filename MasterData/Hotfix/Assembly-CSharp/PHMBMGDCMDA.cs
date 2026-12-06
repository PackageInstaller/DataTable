using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PHMBMGDCMDA
{
	public GameObject BPNAMLNEDMJ;

	public bool MDCCLPPELOB;

	public Action<PHMBMGDCMDA> FGDDOKDCDFO;

	public uint DLLNHEHNJLO;

	public GlobalTab GDLKJFPIGPK;

	public Transform IIOABMACGMK;

	public LuaBindingNew EBPOFLJGDIC;

	public GFButton PKGGHELKPNM;

	public Text DCLHIBHKHKB;

	public RectTransform HDNOCBKKKCH;

	public Animator IEJHNPIKDGI;

	public RectTransform HCCCMKBBEIF;

	public RectTransform DLKGNKNFGEA;

	public RectTransform NGAHDLCHJLE;

	public GFButton BHMBNPHKLKN;

	public GFButton NILJJOGEGOD;

	public void LMHPHFOAOAJ(uint FDALOPCPACA)
	{
		GDLKJFPIGPK = IIOABMACGMK.GGIKAPJFCNL<GlobalTab>();
		GDLKJFPIGPK.LMHPHFOAOAJ(FDALOPCPACA);
	}

	public void APHONHMEMJG(bool JJBLGHEKMCD)
	{
		MHCKECCEIAH.NHDIFCICGFB(PKGGHELKPNM.transform, !JJBLGHEKMCD);
	}

	public void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PKGGHELKPNM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComTab1ItemV2");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		IEJHNPIKDGI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_B");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		NGAHDLCHJLE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Locked");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		NILJJOGEGOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Item");
	}

	[CompilerGenerated]
	private void GANEDFLGDCF(GameObject BPHHALPPCME)
	{
		if (FGDDOKDCDFO != null)
		{
			FGDDOKDCDFO(this);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public PHMBMGDCMDA(Transform NMMILDIJDLE, ScrollListChild IIFNEBFEMAN)
	{
		if (IIFNEBFEMAN == null)
		{
			return;
		}
		BPNAMLNEDMJ = UnityEngine.Object.Instantiate(IIFNEBFEMAN.childItem.gameObject, NMMILDIJDLE);
		MDCCLPPELOB = false;
		CABFAEFNFJI(BPNAMLNEDMJ.transform);
		MHCKECCEIAH.DCCGIKDBLPO(PKGGHELKPNM.gameObject).onClick = (GameObject BPHHALPPCME) =>
		{
			if (FGDDOKDCDFO != null)
			{
				FGDDOKDCDFO(this);
			}
		};
	}

	public void MHCBHMHCEJC(uint IHCHOJFOAAJ, string LOFOELMBDBM)
	{
		DLLNHEHNJLO = IHCHOJFOAAJ;
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public void NHICJPKDHFC(Action<PHMBMGDCMDA> LBMGENDDBAI)
	{
		FGDDOKDCDFO = LBMGENDDBAI;
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		DLKGNKNFGEA.gameObject.SetActive(OLNJLCGMCGL);
	}

	public GlobalTab BNMGLCDJFAD()
	{
		return GDLKJFPIGPK;
	}

	public void MHEEICBDOEE()
	{
	}
}
