using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DBDNMNAFNIL
{
	private RectTransform KMMAIAFDLMB;

	public bool OGNKJJLEODG;

	public float LLKHAPJBHMI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform BHOFJDKIJKE;

	private RectTransform NBNFLIPEBDN;

	private Image NJMEDPLGNPG;

	private Animator KNLOEPNJDIK;

	public void MHEEICBDOEE()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(IIOABMACGMK.gameObject);
	}

	public void EFNODPDPDBH(float DEFOAMHMDLH)
	{
		NJMEDPLGNPG.fillAmount = DEFOAMHMDLH;
	}

	public void EFLPODANGBH()
	{
		int layerIndex = KNLOEPNJDIK.GetLayerIndex("Hit");
		if (!KNLOEPNJDIK.GetCurrentAnimatorStateInfo(layerIndex).IsName("Hit"))
		{
			KNLOEPNJDIK.SetTrigger("Hit");
		}
	}

	public void FBDPGDOINDK(Transform MJKKFAGFKPA)
	{
		if (!(MJKKFAGFKPA == null))
		{
			Vector3 vector = MonoSingleton<TpsShootCamraController>.IMEHFOJFKKB.camera.WorldToScreenPoint(MJKKFAGFKPA.position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(KMMAIAFDLMB, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			IIOABMACGMK.localPosition = localPoint;
		}
	}

	public void OOMCDCDJIBD()
	{
		OGNKJJLEODG = true;
		LLKHAPJBHMI = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
		KNLOEPNJDIK.SetTrigger("FadeOut");
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHOFJDKIJKE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgWeakness");
		NBNFLIPEBDN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgWeaknessMask");
		NJMEDPLGNPG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgProgress");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}

	public DBDNMNAFNIL(Transform IIHMKDNGOAA, RectTransform HFLAIAEIKDJ)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KMMAIAFDLMB = HFLAIAEIKDJ;
		NJMEDPLGNPG.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public void EANFJGHKCNK()
	{
		OGNKJJLEODG = false;
		LLKHAPJBHMI = 0f;
		MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.KPKAJIIDBMD.FOFLDJIGGEI(this);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
