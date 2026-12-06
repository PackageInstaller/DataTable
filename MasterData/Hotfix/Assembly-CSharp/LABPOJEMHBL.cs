using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LABPOJEMHBL
{
	public List<JNMJDFHDNAE> FJJGCNECJEI = new List<JNMJDFHDNAE>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text LEFLAAOAJBL;

	private Text JHLCGCEPODD;

	private RectTransform NIDLPPKNIDN;

	private RectTransform CNMEECMFLOP;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	internal void FKHAFFOJGJO(int JOMILCNBNGF)
	{
		AGAKLCLLJEN.MEGBENKDIPG(JHLCGCEPODD, $"/{JOMILCNBNGF}");
	}

	internal void NNNBBAEHFMN(int JFDBEBMJNEE, string LOFOELMBDBM, int IMBDBDFDNLH)
	{
		FJJGCNECJEI.get_Item(JFDBEBMJNEE).CMPGFFFDOFG(LOFOELMBDBM, IMBDBDFDNLH);
	}

	internal void CKBFGMIMCPB(int JFDBEBMJNEE, bool ECACABAAFDJ)
	{
		FJJGCNECJEI.get_Item(JFDBEBMJNEE).AGHHMENBCAK(ECACABAAFDJ);
	}

	public LABPOJEMHBL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LEFLAAOAJBL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cur");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
		NIDLPPKNIDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_ItemRoot");
		CNMEECMFLOP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Item");
	}

	internal void HEGFMAMEIKN(int KAPPDIBFMGN)
	{
		AGAKLCLLJEN.MEGBENKDIPG(LEFLAAOAJBL, KAPPDIBFMGN.ToString());
	}

	public void MECGGNAINEM(int JOMILCNBNGF)
	{
		int childCount = NIDLPPKNIDN.childCount;
		for (int i = 0; i < JOMILCNBNGF; i++)
		{
			Transform transform = null;
			transform = ((i < childCount) ? NIDLPPKNIDN.GetChild(i) : AGAKLCLLJEN.KELFAFLJCMA(CNMEECMFLOP.transform, NIDLPPKNIDN.transform));
			JNMJDFHDNAE item = new JNMJDFHDNAE(transform);
			FJJGCNECJEI.Add(item);
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
