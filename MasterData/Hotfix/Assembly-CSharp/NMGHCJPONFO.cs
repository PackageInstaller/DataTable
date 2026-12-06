using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NMGHCJPONFO
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BALPIFAECBK;

	private Image GCLAMIDCKEG;

	private Animator OBDDHLCCJHF;

	public void PKBKGFGNFBL(string HJANMMINPGN, string CBJNHMPKKCN)
	{
		BALPIFAECBK.text = CBJNHMPKKCN;
		if (HJANMMINPGN != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.BFKKBFKLAOE(HJANMMINPGN);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public NMGHCJPONFO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		OBDDHLCCJHF = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DarkzoneRecordInfoItem");
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	public void PIMGKIHIJBA(bool KCJNNBOGDOA)
	{
		OBDDHLCCJHF.SetBool("Bool", KCJNNBOGDOA);
	}
}
