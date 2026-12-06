using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GAINPDGOPDB : JJJIPEBLKII
{
	public Text MFCKKAOJNPK;

	public RectTransform PAFLMBFNGFC;

	public Image FKICMJHCIJB;

	public Text GBMNKPBIOJC;

	public ScrollListChild OCKPIBKGOKB;

	public RectTransform OPLJHMDBMML;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_Countdown", out MFCKKAOJNPK);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mTran_Invincible", out PAFLMBFNGFC);
		JFECKPKINIC.DEEGNNPPAOH<Image>("mImg_Invincible", out FKICMJHCIJB);
		JFECKPKINIC.DEEGNNPPAOH<Text>("mText_Invincible", out GBMNKPBIOJC);
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mTran_NameRoot", out OCKPIBKGOKB);
		JFECKPKINIC.DEEGNNPPAOH<RectTransform>("mGrassEffect", out OPLJHMDBMML);
	}
}
