using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NACMJJJJPLC : LCJIEFKDFPH
{
	public Transform DINGIBIDNNF;

	public Transform KMJIHGABOMM;

	private Dictionary<KCNFHMGJJHM.NNIMKCEIGBM, string> ALELOIICPOG = new Dictionary<KCNFHMGJJHM.NNIMKCEIGBM, string>
	{
		{
			KCNFHMGJJHM.NNIMKCEIGBM.None,
			"Icon_Guild_Rated_1"
		},
		{
			KCNFHMGJJHM.NNIMKCEIGBM.B,
			"Icon_Guild_Rated_2"
		},
		{
			KCNFHMGJJHM.NNIMKCEIGBM.A,
			"Icon_Guild_Rated_3"
		},
		{
			KCNFHMGJJHM.NNIMKCEIGBM.S,
			"Icon_Guild_Rated_4"
		},
		{
			KCNFHMGJJHM.NNIMKCEIGBM.Sp,
			"Icon_Guild_Rated_5"
		}
	};

	private Dictionary<KCNFHMGJJHM.NNIMKCEIGBM, int> GEHLNJIKBFI = new Dictionary<KCNFHMGJJHM.NNIMKCEIGBM, int>
	{
		{
			KCNFHMGJJHM.NNIMKCEIGBM.None,
			390274
		},
		{
			KCNFHMGJJHM.NNIMKCEIGBM.B,
			390273
		},
		{
			KCNFHMGJJHM.NNIMKCEIGBM.A,
			390272
		},
		{
			KCNFHMGJJHM.NNIMKCEIGBM.S,
			390271
		},
		{
			KCNFHMGJJHM.NNIMKCEIGBM.Sp,
			390270
		}
	};

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MJMIPKLNPOA;

	private Text MGPNNPOCFOE;

	private ScrollListChild JDDFHDLEILD;

	private RectTransform NFKIDPLLFGA;

	private RectTransform GFKAKJMGIHB;

	private RectTransform NPALDGJJAIH;

	private Animator KBEOCCMKMHF;

	private RectTransform ECBIGIGMBOI;

	private RectTransform BFOOKOHMLPL;

	private Text LDIMAGLOLCN;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform HHACCHJFOGN => JDDFHDLEILD.transform;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	public new Transform OEABMBOGEFB => BFOOKOHMLPL;

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK != null)
		{
			long num = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.INKNNNMLPBK.EFFKJEBPFLI;
			MJMIPKLNPOA.text = num.ToString();
		}
	}

	public override void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NACMJJJJPLC(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementGuildWarInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		DINGIBIDNNF = NMMILDIJDLE;
		CABFAEFNFJI(KMJIHGABOMM);
		NPALDGJJAIH.KJKHOEOBEPE(JLDANEKNAAH: false);
		ECBIGIGMBOI.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		MGPNNPOCFOE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score1");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		GFKAKJMGIHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRoot");
		NPALDGJJAIH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewRecord");
		KBEOCCMKMHF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_SettlementGoldInfoItem");
		ECBIGIGMBOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMaxScore");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
	}
}
