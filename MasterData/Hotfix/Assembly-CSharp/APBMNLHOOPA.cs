using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class APBMNLHOOPA
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BENCIODCELI;

	private RectTransform BHKOOKHEOHA;

	private RectTransform MHNJAKMHHGE;

	private Animator MOEBLPCFFAM;

	[CompilerGenerated]
	private void PJGBJLJDNAG(object DMLAAAJAFLL)
	{
		MOEBLPCFFAM.SetTrigger("Nor");
	}

	public APBMNLHOOPA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void GBAHAGEINEN(object DMLAAAJAFLL)
	{
		MOEBLPCFFAM.SetTrigger("Win");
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
		BENCIODCELI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe");
		BHKOOKHEOHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormal");
		MHNJAKMHHGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgFinish");
		MOEBLPCFFAM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_CardFlipSettlementTargetItem");
	}

	public void PKBKGFGNFBL(string JNKJGPLPKNN, bool BHEKFOOEJFF)
	{
		BENCIODCELI.text = JNKJGPLPKNN;
		if (BHEKFOOEJFF)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object DMLAAAJAFLL) =>
			{
				MOEBLPCFFAM.SetTrigger("Win");
			});
		}
		else
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object DMLAAAJAFLL) =>
			{
				MOEBLPCFFAM.SetTrigger("Nor");
			});
		}
	}
}
