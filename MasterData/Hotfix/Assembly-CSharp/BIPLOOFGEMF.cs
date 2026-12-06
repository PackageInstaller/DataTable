using System;
using System.Collections.Generic;
using UnityEngine;
using XLua.LuaUiBind;

public class BIPLOOFGEMF
{
	private List<GKFEILGEJMI> CJLMJOAGPPJ = new List<GKFEILGEJMI>();

	private int PHFOMCBMCHP;

	private uint ENCPFIOCOPG;

	private Action<uint, PNDKIMMLKGH> IBOOHJIGGJC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FBGOBJBJDCN;

	private RectTransform BNCBGNFEELI;

	public GameObject ICNMHJIFCEF()
	{
		if (CJLMJOAGPPJ.Count > 0)
		{
			return CJLMJOAGPPJ.get_Item(0).IIOABMACGMK.gameObject;
		}
		return null;
	}

	public void DLHHHIJCFJD()
	{
		for (int i = 0; i < CJLMJOAGPPJ.Count; i++)
		{
			CJLMJOAGPPJ.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		PHFOMCBMCHP = 0;
		IDMGGALIEJL();
	}

	private void IDMGGALIEJL()
	{
		BNCBGNFEELI.KJKHOEOBEPE(PHFOMCBMCHP > 1);
		if (PHFOMCBMCHP > 0)
		{
			CJLMJOAGPPJ.get_Item(0).KMBFMCACNKP(PHFOMCBMCHP > 1);
		}
	}

	private void CLIHHJPGPAN(PNDKIMMLKGH KKLDDNLAGHN)
	{
		IBOOHJIGGJC?.Invoke(ENCPFIOCOPG, KKLDDNLAGHN);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FBGOBJBJDCN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Interaction");
		BNCBGNFEELI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PluralState");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private bool IAOLKPJJAJM(IReadOnlyList<PNDKIMMLKGH> PMBCKFJJEFL)
	{
		if (PMBCKFJJEFL.Count != PHFOMCBMCHP)
		{
			return false;
		}
		for (int i = 0; i < PHFOMCBMCHP; i++)
		{
			GKFEILGEJMI gKFEILGEJMI = CJLMJOAGPPJ.get_Item(i);
			if (!gKFEILGEJMI.IIOABMACGMK.gameObject.activeSelf)
			{
				return false;
			}
			if (gKFEILGEJMI.GFPMIPKCCDN != PMBCKFJJEFL.get_Item(i))
			{
				return false;
			}
		}
		return true;
	}

	private GKFEILGEJMI NCLJGAMCJOC(int JFDBEBMJNEE)
	{
		while (JFDBEBMJNEE >= CJLMJOAGPPJ.Count)
		{
			GKFEILGEJMI gKFEILGEJMI = new GKFEILGEJMI(FBGOBJBJDCN.JBJILGPFMHJ());
			gKFEILGEJMI.CMMNJGFPGFI(CLIHHJPGPAN);
			CJLMJOAGPPJ.Add(gKFEILGEJMI);
		}
		return CJLMJOAGPPJ.get_Item(JFDBEBMJNEE);
	}

	public void JMIDHKHGANO(Vector3 OPADFCOKLIM)
	{
		IIOABMACGMK.localPosition = OPADFCOKLIM;
	}

	public void PGKKDBIALGB(IReadOnlyList<PNDKIMMLKGH> PMBCKFJJEFL)
	{
		if (PMBCKFJJEFL == null || PMBCKFJJEFL.Count == 0)
		{
			DLHHHIJCFJD();
			return;
		}
		if (IAOLKPJJAJM(PMBCKFJJEFL))
		{
			IDMGGALIEJL();
			return;
		}
		int count = PMBCKFJJEFL.Count;
		for (int i = 0; i < count; i++)
		{
			GKFEILGEJMI gKFEILGEJMI = NCLJGAMCJOC(i);
			bool flag = i < PHFOMCBMCHP && gKFEILGEJMI.IIOABMACGMK.gameObject.activeSelf;
			if (!flag || gKFEILGEJMI.GFPMIPKCCDN != PMBCKFJJEFL.get_Item(i))
			{
				if (flag)
				{
					gKFEILGEJMI.AGHHMENBCAK(IDJOLHPECMD: false);
				}
				gKFEILGEJMI.OHBEONJECFD(PMBCKFJJEFL.get_Item(i));
				gKFEILGEJMI.AGHHMENBCAK(IDJOLHPECMD: true);
				gKFEILGEJMI.KMBFMCACNKP(i > 0);
			}
		}
		for (int j = count; j < PHFOMCBMCHP; j++)
		{
			CJLMJOAGPPJ.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		PHFOMCBMCHP = count;
		IDMGGALIEJL();
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < CJLMJOAGPPJ.Count; i++)
		{
			CJLMJOAGPPJ.get_Item(i).MHEEICBDOEE();
		}
		CJLMJOAGPPJ.Clear();
		FBGOBJBJDCN.PNIJEOPHBEE();
		PHFOMCBMCHP = 0;
		IBOOHJIGGJC = null;
	}

	public BIPLOOFGEMF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void ACLEPJGIBNK(uint ENCPFIOCOPG, Action<uint, PNDKIMMLKGH> JJKNCOLEFOO)
	{
		this.ENCPFIOCOPG = ENCPFIOCOPG;
		IBOOHJIGGJC = JJKNCOLEFOO;
	}
}
