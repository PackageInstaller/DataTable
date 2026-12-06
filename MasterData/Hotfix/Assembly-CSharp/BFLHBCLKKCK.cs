using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BFLHBCLKKCK
{
	private bool PNPKGJGDIMB;

	private uint CDONCPHKPCM;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCMBJCNLOPN;

	private Animator KNLOEPNJDIK;

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCMBJCNLOPN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Desc");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public void GBKMLKLLBGO(uint CFPDINLKEEA)
	{
		CDONCPHKPCM = CFPDINLKEEA;
		PNPKGJGDIMB = Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA > CDONCPHKPCM;
		DCMBJCNLOPN.text = CDONCPHKPCM.ToString();
	}

	public void NDOKCLMGNMH(int DCNCKLOKFJM)
	{
		KNLOEPNJDIK.DLHJPDJKNNG("Switch", DCNCKLOKFJM);
	}

	public void DALBAEIBJGM()
	{
		if (!PNPKGJGDIMB)
		{
			PNPKGJGDIMB = Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA > CDONCPHKPCM;
			if (PNPKGJGDIMB)
			{
				NDOKCLMGNMH(2);
			}
		}
	}

	public void JFDGPGHLCKL()
	{
		PNPKGJGDIMB = Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA > CDONCPHKPCM;
		if (PNPKGJGDIMB)
		{
			NDOKCLMGNMH(5);
		}
		else
		{
			NDOKCLMGNMH(1);
		}
	}

	public void EKPALGJNNIE()
	{
		PNPKGJGDIMB = Singleton<HNODGCDADKL>.Instance.CFPDINLKEEA > CDONCPHKPCM;
		if (PNPKGJGDIMB)
		{
			NDOKCLMGNMH(4);
		}
		else
		{
			NDOKCLMGNMH(0);
		}
	}

	public BFLHBCLKKCK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
