using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BPLNPNPNOOG
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Animator KGOEJABHCID;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, bool CEDIIINDDMP)
	{
		ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(2021037, JFDBEBMJNEE);
		KGOEJABHCID.SetBool("Rewardable", !CEDIIINDDMP);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KGOEJABHCID = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ESSeasonQuestGunTaskProgressItem");
	}

	public void MHEEICBDOEE()
	{
	}

	public BPLNPNPNOOG(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}
}
