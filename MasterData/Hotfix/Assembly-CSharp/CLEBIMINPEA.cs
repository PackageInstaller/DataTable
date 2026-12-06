using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CLEBIMINPEA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator IIELBLPBLKC;

	private Text ALECGJNLLNK;

	public CLEBIMINPEA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MEGBENKDIPG(string INBEPFFJIJG)
	{
		AGAKLCLLJEN.MEGBENKDIPG(ALECGJNLLNK, INBEPFFJIJG);
	}

	public void JHCLDGJNNAJ(int JFDBEBMJNEE)
	{
		IIELBLPBLKC.SetInteger("Switch", JFDBEBMJNEE);
	}

	public void MHEEICBDOEE()
	{
	}

	public void NKKEJDKGIKJ(bool KHHPAPPMLHN)
	{
		if (KHHPAPPMLHN)
		{
			JHCLDGJNNAJ(1);
		}
		else
		{
			JHCLDGJNNAJ(0);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
