using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AJEOHJPDOEO : DBOOHNKJMPC
{
	public Button LGIJLGKEHGO;

	public CanvasGroup KPBFJPDCEGC;

	public SmoothMask ACEALHJNGFB;

	public Animator EOBHELMIIEL;

	public override void GCOIBHGFMOC()
	{
	}

	public AJEOHJPDOEO(GameObject JNGEDDIBDCA)
		: base(JNGEDDIBDCA)
	{
	}

	public override void BECGLGNGOJH()
	{
		LuaBindingNew component = GLBFMEOGCKC.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			LGIJLGKEHGO = component.JOKJKBCBJAG("mBtn_AssistQuestTipItem") as Button;
			KPBFJPDCEGC = GLBFMEOGCKC.GetComponent<CanvasGroup>();
			ACEALHJNGFB = component.JOKJKBCBJAG("mSM_Bar") as SmoothMask;
			EOBHELMIIEL = component.JOKJKBCBJAG("mAni_AssistQuestTipItem") as Animator;
		}
	}
}
