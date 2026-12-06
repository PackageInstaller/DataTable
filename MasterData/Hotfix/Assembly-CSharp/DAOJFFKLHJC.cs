using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DAOJFFKLHJC
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private GFButton NNACPNHEHNN;

	private Animator OKPCMOHIGLF;

	private RectTransform BLDJJFDKDJN;

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
			IIOABMACGMK = null;
		}
	}

	public void PKBKGFGNFBL()
	{
		MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(410091);
		NNACPNHEHNN.gameObject.SetActive(value: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		NNACPNHEHNN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ActivityTourMapMarkSelectItem");
		OKPCMOHIGLF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ActivityTourMapMarkSelectItem");
		BLDJJFDKDJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sel");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public DAOJFFKLHJC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		BPEABJHNNOE.JFHELBAHNIM(IIHMKDNGOAA);
	}
}
