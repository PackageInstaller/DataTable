using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CHMNEDMKALI : LCJIEFKDFPH
{
	public Transform DINGIBIDNNF;

	public Transform KMJIHGABOMM;

	public Image AMPKHCHKIHF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild JDDFHDLEILD;

	private RectTransform NFKIDPLLFGA;

	private RectTransform GFKAKJMGIHB;

	private RectTransform BFOOKOHMLPL;

	private RectTransform NFECINPEELI;

	private Image LMOJAIEHJMC;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
		}
	}

	public CHMNEDMKALI(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementLobbyPartyItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		CABFAEFNFJI(KMJIHGABOMM);
		DINGIBIDNNF = NMMILDIJDLE;
		HHACCHJFOGN = JDDFHDLEILD.transform;
		IHOIBCLNMCD = NFKIDPLLFGA;
		MNCKFADLBHH = GFKAKJMGIHB;
		OEABMBOGEFB = BFOOKOHMLPL;
		AMPKHCHKIHF = LMOJAIEHJMC;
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
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
	}
}
