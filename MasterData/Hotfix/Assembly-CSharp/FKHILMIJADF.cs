using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKHILMIJADF
{
	private bool KIPFJCDEFME;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform ABDALNLHEPI;

	private RectTransform COJMADMIAJD;

	private Image GNLHDILAJFA;

	public FKHILMIJADF(Transform IIHMKDNGOAA, bool OGNKJJLEODG = false)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KIPFJCDEFME = OGNKJJLEODG;
		GNLHDILAJFA.sprite = APCFNMEIDEM.LACOLGMKKAJ("Avatar_Head_GrozaSR");
	}

	public void EALLLAMAINK(bool JCKLKPMBLED)
	{
		ABDALNLHEPI.KJKHOEOBEPE(JCKLKPMBLED);
		COJMADMIAJD.KJKHOEOBEPE(!JCKLKPMBLED);
	}

	public void MHEEICBDOEE()
	{
		if (KIPFJCDEFME && IIOABMACGMK?.gameObject != null)
		{
			Object.Destroy(IIOABMACGMK?.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ABDALNLHEPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Empty");
		COJMADMIAJD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Head");
		GNLHDILAJFA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgHead");
	}
}
