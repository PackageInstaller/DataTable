using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJODGIIMAMM
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform OBOEPKHJEBJ;

	public void PKBKGFGNFBL(int INBEPFFJIJG)
	{
		OBOEPKHJEBJ.KJKHOEOBEPE(INBEPFFJIJG == 0);
		ALECGJNLLNK.KJKHOEOBEPE(INBEPFFJIJG != 0);
		if (INBEPFFJIJG != 0)
		{
			ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		}
	}

	public AJODGIIMAMM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
	}
}
