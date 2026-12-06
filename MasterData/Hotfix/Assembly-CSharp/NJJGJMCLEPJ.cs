using UnityEngine;

public struct NJJGJMCLEPJ(Sprite GNKHAJGJEML, bool FGKEHEMECAP = true, bool CNMPPIAAKKG = false)
{
	public Sprite GNKHAJGJEML = GNKHAJGJEML;

	public bool FGKEHEMECAP = FGKEHEMECAP;

	public static NJJGJMCLEPJ ENGBAPFCJIJ;

	public bool PDFHJFAEDGE = CNMPPIAAKKG;

	public static NJJGJMCLEPJ CFIBICFMHJJ(INLFLGHEAKN NBCAEGJOKDJ, bool FGKEHEMECAP = true, bool CNMPPIAAKKG = false)
	{
		string text = "";
		switch (NBCAEGJOKDJ)
		{
		case INLFLGHEAKN.Attack:
			text = "Icon_ActivityTour_Expression_attack";
			break;
		case INLFLGHEAKN.Hurt:
			text = "Icon_ActivityTour_Expression_hurt";
			break;
		case INLFLGHEAKN.Win:
			text = "Icon_ActivityTour_Expression_win";
			break;
		}
		if (string.IsNullOrEmpty(text))
		{
			Debug.LogError($"EmojiType：{NBCAEGJOKDJ} 找不到对应的表情Icon");
			return ENGBAPFCJIJ;
		}
		return new NJJGJMCLEPJ(APCFNMEIDEM.BLPBBEDOMAL(text), FGKEHEMECAP, CNMPPIAAKKG);
	}
}
