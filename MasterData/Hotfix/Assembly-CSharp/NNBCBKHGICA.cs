using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NNBCBKHGICA
{
	private static readonly int CJDBGAAANPA = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private Image ILHEMEGJBEA;

	private Text JDHONFBEKIM;

	public NNBCBKHGICA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(OHDGMEALJJP DMLAAAJAFLL)
	{
		ILHEMEGJBEA.sprite = DMLAAAJAFLL.JONHOBCGNJI();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void ABAGOKIGIEJ(uint JJDBINEHHEK)
	{
		JDHONFBEKIM.text = OKIDDACBIPG.PCDDHOILLKH(JJDBINEHHEK, 20);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		ILHEMEGJBEA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Merchant");
		JDHONFBEKIM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Level");
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		KNLOEPNJDIK.SetBool(CJDBGAAANPA, OLNJLCGMCGL);
		if (OLNJLCGMCGL)
		{
			JDHONFBEKIM.text = HOMJKCMHFCE.OEFJKLGKDEC(826114);
		}
	}
}
