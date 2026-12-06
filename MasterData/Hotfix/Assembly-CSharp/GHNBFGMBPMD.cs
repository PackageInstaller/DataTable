using System;
using CommonFrameWork;
using UnityEngine;

public static class GHNBFGMBPMD
{
	public static void LALBOBCLMBE(Action JJKNCOLEFOO)
	{
	}

	public static void MEPKGOLMKKJ(Animator JODIKCJCEIP)
	{
		if (!(JODIKCJCEIP == null))
		{
			JODIKCJCEIP.ResetTrigger("FadeOut");
			JODIKCJCEIP.SetTrigger("FadeIn");
		}
	}

	public static void KKGDMCNGEAL(Animator MAMBHNAGHMB)
	{
		if (!(MAMBHNAGHMB == null))
		{
			MAMBHNAGHMB.ResetTrigger("FadeIn");
			MAMBHNAGHMB.SetTrigger("FadeOut");
		}
	}

	public static void APEOCFHGMOK(Action JJKNCOLEFOO)
	{
		if (!Singleton<KOOODOBOGBA>.Instance.IPKNLKNMNGD(LODPNJFOIBN.UIPostBrowser) && !FMEBAMIBCNF.DNMIHIBDLLH)
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIPostBrowser, JJKNCOLEFOO);
		}
		else
		{
			JJKNCOLEFOO?.Invoke();
		}
	}

	public static void MEHAAEBGLAJ(int KFHKDLHKMLC)
	{
		string text = HOMJKCMHFCE.OEFJKLGKDEC(KFHKDLHKMLC);
		if (text == null)
		{
			text = "";
		}
		PDOCNHDPILG.DBMKKEFBMDF(text);
	}

	public static GameObject IMKLEAPEFAC(string LJOKKHADJFE, MOPLMMDAMPK KGNMBIOBCLO)
	{
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(LJOKKHADJFE, MOAEJIFDJCF: false);
		if (gameObject == null)
		{
			return null;
		}
		KGNMBIOBCLO?.PMOAKGBKGMM(gameObject);
		return gameObject;
	}

	public static void HJMCBAEIACM(DBAKBFIAOEF AFIJILDNLML, MLKDHFOFLBM DMLAAAJAFLL, Action JJKNCOLEFOO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComNewFunctionUnlockPanelV2, new CLKFGDABJLB
		{
			DMLAAAJAFLL = DMLAAAJAFLL,
			JJKNCOLEFOO = JJKNCOLEFOO,
			AFIJILDNLML = AFIJILDNLML
		});
	}
}
