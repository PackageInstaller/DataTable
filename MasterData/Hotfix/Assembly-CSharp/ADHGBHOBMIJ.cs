using System.Collections.Generic;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ADHGBHOBMIJ : LCJIEFKDFPH
{
	public Transform DINGIBIDNNF;

	public Transform KMJIHGABOMM;

	private List<IGICLCLOPIO> MJNFINBIEEM = new List<IGICLCLOPIO>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private ScrollListChild FAALMOIFKAC;

	private ScrollListChild JDDFHDLEILD;

	private RectTransform NFKIDPLLFGA;

	private RectTransform GFKAKJMGIHB;

	private RectTransform BFOOKOHMLPL;

	private Text KBPFKMHOBHA;

	public new Transform IHOIBCLNMCD => NFKIDPLLFGA;

	public new Transform HHACCHJFOGN => JDDFHDLEILD.transform;

	public new Transform MNCKFADLBHH => GFKAKJMGIHB;

	public new Transform OEABMBOGEFB => BFOOKOHMLPL;

	public Text NGBOOCLACOF => KBPFKMHOBHA;

	public ADHGBHOBMIJ(Transform NMMILDIJDLE)
	{
		KMJIHGABOMM = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/Settlement/SettlementMythicSeasonInfoItem.prefab").transform;
		KMJIHGABOMM.SetParent(NMMILDIJDLE, worldPositionStays: false);
		DINGIBIDNNF = NMMILDIJDLE;
		CABFAEFNFJI(KMJIHGABOMM);
	}

	public override void PKBKGFGNFBL(HNOIJIAPLAD PLIAKPIMEOB, PCOILLAMMGA OONDKLOOFHB)
	{
		ALECGJNLLNK.text = OONDKLOOFHB.HANLLKICLBO.MythicHard.BMEIDPOBFAE.ToString();
		RepeatedField<uint> repeatedField = OONDKLOOFHB.HANLLKICLBO.MythicHard.FLAMOBEPOGN;
		Transform transform = FAALMOIFKAC.transform;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			MBDIDLLOBNH dataById = LKPKEOCIFAI.JGKICHOOLLD.GetDataById(num);
			if (dataById != null)
			{
				Transform transform2 = null;
				transform2 = ((transform.childCount <= i + 1) ? FAALMOIFKAC.GHHMGPGKEBD() : transform.GetChild(i + 1));
				new IGICLCLOPIO(transform2).LPGHBBNLIFA(dataById);
				transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JDDFHDLEILD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mSListChild_Content");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		GFKAKJMGIHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RewardRoot");
		BFOOKOHMLPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpItem");
		KBPFKMHOBHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_GrpEmpty");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override void MHEEICBDOEE()
	{
	}
}
