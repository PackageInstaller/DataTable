using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POGHDPGDJLA
{
	private const string CHBAPHKCENP = "Switch";

	private const string AINADLKOGBE = "mAnimator_ESMainQuestCompleteItem(Clone)";

	private Animator IOLNINABNNA;

	private readonly bool GAOJHLKOHIL;

	private KLHLNPFLBCH BOBHIIIDPCK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MDPHBEDHNFI;

	private Text BALPIFAECBK;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (IDJOLHPECMD && !(IOLNINABNNA == null))
		{
			IOLNINABNNA.enabled = true;
			GDDKPOLMHKI(BOBHIIIDPCK);
			IOLNINABNNA.Update(0f);
		}
	}

	private void GDDKPOLMHKI(KLHLNPFLBCH JDHFDOCGBMJ)
	{
		if (!(IOLNINABNNA == null) && GAOJHLKOHIL)
		{
			switch (JDHFDOCGBMJ)
			{
			case KLHLNPFLBCH.Side:
				IOLNINABNNA.SetInteger("Switch", 1);
				break;
			case KLHLNPFLBCH.Weekly:
				IOLNINABNNA.SetInteger("Switch", 2);
				break;
			default:
				IOLNINABNNA.SetInteger("Switch", 0);
				break;
			}
		}
	}

	public void PADJHECFOCO()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		if (!(IOLNINABNNA == null))
		{
			IOLNINABNNA.Play("FadeIn.FadeIn", 0, 0f);
			IOLNINABNNA.Update(0f);
		}
	}

	public POGHDPGDJLA(Transform IIHMKDNGOAA)
		: this(IIHMKDNGOAA, BGONJAFJOGK: true)
	{
	}

	public void PKBKGFGNFBL(string EKHANDCOENP, KLHLNPFLBCH JDHFDOCGBMJ = KLHLNPFLBCH.None)
	{
		BOBHIIIDPCK = JDHFDOCGBMJ;
		if (MDPHBEDHNFI != null)
		{
			MDPHBEDHNFI.text = HOMJKCMHFCE.OEFJKLGKDEC(80067);
		}
		if (BALPIFAECBK != null)
		{
			BALPIFAECBK.text = EKHANDCOENP ?? string.Empty;
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
	}

	public POGHDPGDJLA(Transform IIHMKDNGOAA, bool BGONJAFJOGK)
	{
		GAOJHLKOHIL = BGONJAFJOGK;
		CABFAEFNFJI(IIHMKDNGOAA);
		EBPOFLJGDIC.DEEGNNPPAOH<Animator>("mAnimator_ESMainQuestCompleteItem(Clone)", out IOLNINABNNA);
	}

	public void MHEEICBDOEE()
	{
		IOLNINABNNA = null;
	}
}
