using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PLEIEDINPAO
{
	private const string MAKBPEKBKHE = "FadeIn";

	private const float DPODHBNFCOE = 4f;

	private bool FEKGKFDGHOF;

	private float PEAGDDMNMAI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text NNPJPNINPGD;

	private Animator IIELBLPBLKC;

	private Image EFEGNMHMMLE;

	private RectTransform EHFMBNFFIDJ;

	public PLEIEDINPAO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void JIAGOAIIOPK(string MGECHKNIMJO)
	{
		if (IIELBLPBLKC == null || !IIELBLPBLKC.gameObject.activeInHierarchy)
		{
			return;
		}
		AnimatorControllerParameter[] parameters = IIELBLPBLKC.parameters;
		for (int i = 0; i < parameters.Length; i++)
		{
			if (parameters[i].type == AnimatorControllerParameterType.Trigger && parameters[i].name == MGECHKNIMJO)
			{
				IIELBLPBLKC.SetTrigger(MGECHKNIMJO);
				break;
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NNPJPNINPGD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Start");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		EHFMBNFFIDJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Cd");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public float AKPGFBCHOBE()
	{
		if (IIELBLPBLKC == null || !IIELBLPBLKC.gameObject.activeInHierarchy)
		{
			return 0f;
		}
		AnimatorStateInfo currentAnimatorStateInfo = IIELBLPBLKC.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.length <= 0f)
		{
			return 0f;
		}
		IIELBLPBLKC.Play(currentAnimatorStateInfo.fullPathHash, 0, Mathf.Clamp01(4f / currentAnimatorStateInfo.length));
		IIELBLPBLKC.Update(0f);
		return Mathf.Max(0f, currentAnimatorStateInfo.length - 4f);
	}

	private static void MEGBENKDIPG(Text IEELGIJIDAL, string EFAOABPGIJN)
	{
		if (!(IEELGIJIDAL == null))
		{
			IEELGIJIDAL.text = EFAOABPGIJN ?? string.Empty;
			IEELGIJIDAL.gameObject.SetActive(!string.IsNullOrEmpty(EFAOABPGIJN));
		}
	}

	public void CHBLGEFAGEE(bool LFPOKKAEMHH)
	{
		if (!(IIELBLPBLKC == null) && FEKGKFDGHOF != LFPOKKAEMHH)
		{
			if (LFPOKKAEMHH)
			{
				PEAGDDMNMAI = IIELBLPBLKC.speed;
				IIELBLPBLKC.speed = 0f;
			}
			else
			{
				IIELBLPBLKC.speed = PEAGDDMNMAI;
			}
			FEKGKFDGHOF = LFPOKKAEMHH;
		}
	}

	public void MHEEICBDOEE()
	{
		CHBLGEFAGEE(LFPOKKAEMHH: false);
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void PADJHECFOCO(string EFAOABPGIJN, Sprite DAJLMFKMLJK, bool CFKCIDPIEGH)
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		MEGBENKDIPG(NNPJPNINPGD, EFAOABPGIJN);
		AGAKLCLLJEN.JCDBOJLIDBB(EFEGNMHMMLE, DAJLMFKMLJK);
		EHFMBNFFIDJ?.KJKHOEOBEPE(!CFKCIDPIEGH);
		JIAGOAIIOPK("FadeIn");
	}
}
