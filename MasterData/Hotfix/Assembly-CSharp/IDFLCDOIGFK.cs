using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IDFLCDOIGFK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text BENCIODCELI;

	private RectTransform BHKOOKHEOHA;

	private RectTransform MHNJAKMHHGE;

	private Animator NGHJAELFKFL;

	public void PKBKGFGNFBL(string JNKJGPLPKNN, bool BHEKFOOEJFF)
	{
		BENCIODCELI.text = JNKJGPLPKNN;
		if (BHEKFOOEJFF)
		{
			BHKOOKHEOHA.gameObject.SetActive(value: false);
			MHNJAKMHHGE.gameObject.SetActive(value: true);
			NGHJAELFKFL.SetBool("Win", value: true);
		}
		else
		{
			BHKOOKHEOHA.gameObject.SetActive(value: true);
			MHNJAKMHHGE.gameObject.SetActive(value: false);
			NGHJAELFKFL.SetBool("Win", value: false);
		}
	}

	public IDFLCDOIGFK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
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
		NGHJAELFKFL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_CardFlipMainTargetItem");
	}
}
