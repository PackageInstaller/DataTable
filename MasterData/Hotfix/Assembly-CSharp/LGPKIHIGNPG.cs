using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LGPKIHIGNPG
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text DCLHIBHKHKB;

	private LuaBindingNew OGCBABPMMJL;

	private RectTransform BNMPJJOHGOG;

	private Button CDMHCAJBMCM;

	private GFButton ABOCKCDHDOM;

	private Image BKIONMAOIGH;

	public RectTransform ANAMNNMPIEE => BNMPJJOHGOG;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public LGPKIHIGNPG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	internal void PKBKGFGNFBL(JCENIBEDNEP DMLAAAJAFLL, bool PCLAMOFNEKH, UnityAction MGBKFLDHEFN, UnityAction HJGJNEEADBD)
	{
		if (DMLAAAJAFLL == null)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		if (MDPHBEDHNFI != null)
		{
			MDPHBEDHNFI.text = AJADJIHCDCN.CDJNNGINEIN(DMLAAAJAFLL.DDFILLABJKL);
		}
		LuaBindingNew oGCBABPMMJL = OGCBABPMMJL;
		if ((object)oGCBABPMMJL != null)
		{
			oGCBABPMMJL.transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		ANAMNNMPIEE.KJKHOEOBEPE(PCLAMOFNEKH);
		GPOAAOKCALH(DMLAAAJAFLL, PCLAMOFNEKH);
		if (BKIONMAOIGH != null)
		{
			BKIONMAOIGH.transform.localEulerAngles = (PCLAMOFNEKH ? new Vector3(0f, 0f, 180f) : Vector3.zero);
		}
		DJICNFPJLOE(MGBKFLDHEFN);
		CDMHCAJBMCM?.ABKMCKCGHPF(HJGJNEEADBD);
	}

	private void GPOAAOKCALH(JCENIBEDNEP DMLAAAJAFLL, bool PCLAMOFNEKH)
	{
		if (ANAMNNMPIEE == null || OGCBABPMMJL == null)
		{
			return;
		}
		Transform transform = OGCBABPMMJL.transform;
		transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (!PCLAMOFNEKH)
		{
			for (int i = 1; i < ANAMNNMPIEE.childCount; i++)
			{
				ANAMNNMPIEE.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			return;
		}
		for (int j = 0; j < DMLAAAJAFLL.LBPOADKAFHA.Count; j++)
		{
			PCLOBKKPDMP mBGNAOPMGKG = DMLAAAJAFLL.LBPOADKAFHA.get_Item(j);
			int num = j + 1;
			Transform transform2 = ((num < ANAMNNMPIEE.childCount) ? ANAMNNMPIEE.GetChild(num) : Object.Instantiate(transform, ANAMNNMPIEE, worldPositionStays: false));
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			new PEOOKMJFABE(transform2).PKBKGFGNFBL(mBGNAOPMGKG);
		}
		for (int k = DMLAAAJAFLL.LBPOADKAFHA.Count + 1; k < ANAMNNMPIEE.childCount; k++)
		{
			ANAMNNMPIEE.GetChild(k).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(ANAMNNMPIEE);
	}

	public void DJICNFPJLOE(UnityAction JJKNCOLEFOO)
	{
		ABOCKCDHDOM?.ABKMCKCGHPF(JJKNCOLEFOO);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BNMPJJOHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AttributeList");
		ABOCKCDHDOM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Arrow");
		OGCBABPMMJL = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Item");
		DCLHIBHKHKB = OGCBABPMMJL?.GMBACJEEACH<Text>("mText_Name");
		CDMHCAJBMCM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Info");
		BKIONMAOIGH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgArrow");
	}
}
