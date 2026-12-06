using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class BICEGOBINJA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton LPNAKJEFIHA;

	private Animator BKLEKFNJKPK;

	private Image JOHIBGPDAMP;

	private RectTransform HCCCMKBBEIF;

	private Image PEIJGHAGHEH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LPNAKJEFIHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Overview");
		BKLEKFNJKPK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Overview");
		JOHIBGPDAMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrHead");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		PEIJGHAGHEH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_QualityCor");
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public BICEGOBINJA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP)
	{
		HCCCMKBBEIF.gameObject.SetActive(value: false);
		LPNAKJEFIHA.enabled = false;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		JOHIBGPDAMP.sprite = APCFNMEIDEM.NNFENNMHJME("Avatar", "Head", dataById.IHCHOJFOAAJ, dataById.OKKOOLHAJIJ);
		Color color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
		PEIJGHAGHEH.color = color;
	}
}
