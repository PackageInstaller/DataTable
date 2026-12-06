using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JAIIDGDGLME
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform DDKJEHBNIIB;

	private Image GCLAMIDCKEG;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DDKJEHBNIIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Root");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	public JAIIDGDGLME(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint IEHCKDJIKOF, Transform CAMDNAAJINH)
	{
		JEDEKMJOHBA dataById = LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(IEHCKDJIKOF);
		if (dataById != null)
		{
			GCLAMIDCKEG.sprite = APCFNMEIDEM.MACCCIEPAOO("Icon_KittyCafePutJob_" + dataById.HLEPGNIEJEC);
		}
		HNPDKPBBNJF.FEKOJFEJNMA(Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, CAMDNAAJINH.position, Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.transform as RectTransform, IIOABMACGMK.AJCPPGBMDJO(), Camera.main);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}
}
