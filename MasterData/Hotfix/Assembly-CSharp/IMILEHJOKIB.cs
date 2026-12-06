using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMILEHJOKIB
{
	private static int BFNMHCFDELN = Animator.StringToHash("State");

	private static int CNMJHIMDGHM = Animator.StringToHash("1_Familiar");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton EDMHIOOICJB;

	private Animator KNLOEPNJDIK;

	public GFButton EFDKONBCKGP => EDMHIOOICJB;

	public Text ODABMLGKIBL => ALECGJNLLNK;

	public Animator BANIDOKJHMI => KNLOEPNJDIK;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EDMHIOOICJB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_KittyCafeOperationsGuideItem_Popular");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public IMILEHJOKIB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void NJLJNFOPLFF(int KKGGKKJLEFG)
	{
		BANIDOKJHMI.SetInteger(BFNMHCFDELN, KKGGKKJLEFG);
	}
}
