using CommonFrameWork;
using UnityEngine;
using XLua.LuaUiBind;

public class PGAMGDIOFFC : LCJIEFKDFPH
{
	public Transform DINGIBIDNNF;

	public Transform KMJIHGABOMM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JDDFHDLEILD;

	private RectTransform NFKIDPLLFGA;

	private RectTransform GFKAKJMGIHB;

	private RectTransform BFOOKOHMLPL;

	private RectTransform NFECINPEELI;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform HHACCHJFOGN => JDDFHDLEILD.transform;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	public new Transform OEABMBOGEFB => BFOOKOHMLPL;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		GFKAKJMGIHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRoot");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		NFECINPEELI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTextGet");
	}

	public PGAMGDIOFFC(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementDormInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		DINGIBIDNNF = NMMILDIJDLE;
		CABFAEFNFJI(KMJIHGABOMM);
	}

	public override void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
		}
	}
}
