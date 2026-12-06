using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OJGDGCOLHKK
{
	private List<BBDIJNJHHNL> JPHHGBOOLBJ = new List<BBDIJNJHHNL>();

	private Animator IOLNINABNNA;

	private uint NBJGHNGLLJI;

	private uint NAKKOAEOGKN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FOIFMLMPOBM;

	private ScrollListChild DGOAJILHBIA;

	private Text DPOJJOHAJHB;

	public void NDGNCCCEJPG(List<uint> BONALHNIIIK)
	{
		if (BONALHNIIIK == null || BONALHNIIIK.Count == 0)
		{
			return;
		}
		ScrollListChild scrollListChild = ((BONALHNIIIK.Count > 1) ? FOIFMLMPOBM : DGOAJILHBIA);
		JPHHGBOOLBJ.Clear();
		foreach (uint item in BONALHNIIIK)
		{
			BBDIJNJHHNL bBDIJNJHHNL = new BBDIJNJHHNL(scrollListChild.GHHMGPGKEBD());
			bBDIJNJHHNL.LCOBBBDGKOL(item);
			JPHHGBOOLBJ.Add(bBDIJNJHHNL);
		}
		NALBCACNOFB();
	}

	public void FMLOJIJGJJI()
	{
		foreach (BBDIJNJHHNL item in JPHHGBOOLBJ)
		{
			item.HANEFCHDJFJ();
		}
		NALBCACNOFB();
	}

	public void CFDBIGKMHIE(uint DAEFBIGCMIH, uint FMAOJIAPFAH)
	{
		NBJGHNGLLJI = DAEFBIGCMIH;
		NAKKOAEOGKN = FMAOJIAPFAH;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FOIFMLMPOBM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSmallList");
		DGOAJILHBIA = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBigList");
		DPOJJOHAJHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WorldLevelNum");
	}

	public void MHEEICBDOEE()
	{
	}

	private void NALBCACNOFB()
	{
		if (!(IOLNINABNNA == null) && NAKKOAEOGKN != 0)
		{
			uint num = Singleton<MHJIIPMGNOD>.Instance.KGAGPANAILB(NBJGHNGLLJI, NAKKOAEOGKN);
			IOLNINABNNA.SetBool("Lock", num > Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP);
			if (DPOJJOHAJHB != null)
			{
				DPOJJOHAJHB.text = HOMJKCMHFCE.OEFJKLGKDEC(2026021, num);
			}
		}
	}

	public OJGDGCOLHKK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		IOLNINABNNA = IIHMKDNGOAA.GetComponent<Animator>();
	}
}
