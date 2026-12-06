using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class KBALJNKALIH
{
	private List<ODKMLDBGCGH> OKDIBGAINGJ = new List<ODKMLDBGCGH>(3);

	private uint GGABHNCBJJA;

	private bool KEPKCEMKHEI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild MIFCJIMDADL;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MIFCJIMDADL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_Progress");
	}

	public void IOGCLGKELPJ(uint LCHBIFICKIB)
	{
		GGABHNCBJJA = LCHBIFICKIB;
		for (int i = 0; i < OKDIBGAINGJ.Count; i++)
		{
			OKDIBGAINGJ.get_Item(i).IOGCLGKELPJ(LCHBIFICKIB);
		}
	}

	private void MDADPKMPGDI()
	{
		if (KEPKCEMKHEI)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommanderAchievementDisplayDialog);
		}
	}

	public void MHEEICBDOEE()
	{
		for (int i = 0; i < OKDIBGAINGJ.Count; i++)
		{
			OKDIBGAINGJ.get_Item(i).MHEEICBDOEE();
		}
		OKDIBGAINGJ.Clear();
		MIFCJIMDADL.PNIJEOPHBEE();
	}

	public KBALJNKALIH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(LBOIMNHJOBI DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL == null)
		{
			return;
		}
		GGABHNCBJJA = DMLAAAJAFLL.HLCEPNJOOLH;
		KEPKCEMKHEI = DMLAAAJAFLL.DDNEBKNOAPK;
		int num = LKPKEOCIFAI.EBONOGLMHLD.GMNAABLKBEM;
		for (int i = 0; i < num; i++)
		{
			ODKMLDBGCGH oDKMLDBGCGH = null;
			if (i < OKDIBGAINGJ.Count)
			{
				oDKMLDBGCGH = OKDIBGAINGJ.get_Item(i);
			}
			else
			{
				oDKMLDBGCGH = new ODKMLDBGCGH(MIFCJIMDADL.JBJILGPFMHJ());
				oDKMLDBGCGH.BIAOPJMJOEO(MDADPKMPGDI);
				OKDIBGAINGJ.Add(oDKMLDBGCGH);
			}
			oDKMLDBGCGH.AGHHMENBCAK(IDJOLHPECMD: true);
			oDKMLDBGCGH.IOGCLGKELPJ(GGABHNCBJJA);
			oDKMLDBGCGH.GHFBIPNAGJM(KEPKCEMKHEI);
			if (DMLAAAJAFLL.KJLNPLELJAC(i) != null)
			{
				oDKMLDBGCGH.EJHDHLKKBKD();
				oDKMLDBGCGH.PKBKGFGNFBL(DMLAAAJAFLL.KJLNPLELJAC(i));
			}
			else if (KEPKCEMKHEI)
			{
				oDKMLDBGCGH.FDBBKMDOEHH();
			}
			else
			{
				oDKMLDBGCGH.NPLFIHIFIPI();
			}
		}
	}
}
