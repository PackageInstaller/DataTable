using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FBLJCOIKKAK : JJJIPEBLKII
{
	public LuaBindingNew MMDELLEKIKD;

	public Button ADAHBCHAPDJ;

	public Button PMEDMMKIGNB;

	public RectTransform FNDGBGAEGLC;

	public Animator NKJMKFPDDPN;

	public Text CGNHOJCHPNN;

	public Text CPONMNKKJMC;

	public RectTransform IJCNEIFELOK;

	protected override void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<LuaBindingNew>("mBind_Event", out MMDELLEKIKD);
		MMDELLEKIKD.DEEGNNPPAOH<Button>("mBtn_Event", out ADAHBCHAPDJ);
		MMDELLEKIKD.DEEGNNPPAOH<Button>("mBtn_EventClose", out PMEDMMKIGNB);
		MMDELLEKIKD.DEEGNNPPAOH<RectTransform>("mTran_EventDes", out FNDGBGAEGLC);
		MMDELLEKIKD.DEEGNNPPAOH<Text>("mText_ShowEventTime", out CGNHOJCHPNN);
		MMDELLEKIKD.DEEGNNPPAOH<Text>("mText_ShowEventCount", out CPONMNKKJMC);
		MMDELLEKIKD.DEEGNNPPAOH<RectTransform>("mTran_DesItem", out IJCNEIFELOK);
		MMDELLEKIKD.DEEGNNPPAOH<Animator>("mAni_Event", out NKJMKFPDDPN);
	}
}
