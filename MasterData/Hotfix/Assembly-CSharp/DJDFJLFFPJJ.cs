using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DJDFJLFFPJJ : JJJIPEBLKII
{
	public LuaBindingNew GHFOBKDPPNM;

	public Animator IIELBLPBLKC;

	public Text ODBKPPCJABF;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mBind_CarTips", out var LFMBGFBHEBI);
		GameObject jKMODABLHPC = AGAKLCLLJEN.KELFAFLJCMA(LFMBGFBHEBI.childItem.gameObject, LFMBGFBHEBI.transform);
		GHFOBKDPPNM = AGAKLCLLJEN.HFDJAMHIMAA<LuaBindingNew>(jKMODABLHPC);
		GHFOBKDPPNM.DEEGNNPPAOH<Animator>("mAni_Root", out IIELBLPBLKC);
		GHFOBKDPPNM.DEEGNNPPAOH<Text>("mText_Tips", out ODBKPPCJABF);
	}
}
