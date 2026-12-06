using CommonFrameWork;
using MiniGames.TpsShoot;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BDMKHNIOJIE
{
	private MILOOLGACKD HCPOADIFHII;

	private float EBJKOGEHFJH;

	private CanvasGroup DOBGCNIGHBB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image BKOIDJAIBMC;

	private Text BDGJGGPDHKM;

	private Animator EOBHELMIIEL;

	private Button LGIJLGKEHGO;

	public void NEKNJFDNGGJ(MILOOLGACKD DAEFNALNLDL)
	{
		HCPOADIFHII = DAEFNALNLDL;
		BKOIDJAIBMC.sprite = LAAOOEIGHKJ.CBCCOEEJCOB(DAEFNALNLDL.EAPDALGAFOH.KOEOHACHIOF);
		DOBGCNIGHBB.alpha = 1f;
	}

	public void Update()
	{
		float num = HCPOADIFHII.DPNHHMCGAOC();
		if (num >= 0f && num <= (float)LKPKEOCIFAI.ANBAOBPFKMD.NKHDMBCPOON * 0.001f && MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime - EBJKOGEHFJH >= (float)LKPKEOCIFAI.ANBAOBPFKMD.EHKCFMDILLO * 0.001f)
		{
			EBJKOGEHFJH = MonoSingleton<TpsShootGameManager>.IMEHFOJFKKB.curGameTime;
			DOBGCNIGHBB.alpha = ((!(DOBGCNIGHBB.alpha > 0f)) ? 1 : 0);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BKOIDJAIBMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImgIcon");
		BDGJGGPDHKM = EBPOFLJGDIC.GMBACJEEACH<Text>("mTransText");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn");
	}

	public BDMKHNIOJIE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DOBGCNIGHBB = IIOABMACGMK.gameObject.GetComponent<CanvasGroup>();
		if (DOBGCNIGHBB == null)
		{
			DOBGCNIGHBB = IIOABMACGMK.gameObject.AddComponent<CanvasGroup>();
		}
	}
}
