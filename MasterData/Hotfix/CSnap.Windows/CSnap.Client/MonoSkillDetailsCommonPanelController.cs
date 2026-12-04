using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSkillDetailsCommonPanelController : UIMonoBase
{
	public Button btnbg;

	public UIList listroleskill;

	public UITextMeshPro txtskillname;

	public UITextMeshPro txtskilllv;

	public ScrollRect scrollskilldes;

	public UITextMeshPro txtskilldes;

	public Image imgunlockprompt;

	public UITextMeshPro txtprompt;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnbg = GetUIObjectByIndex<Button>(0);
		listroleskill = GetUIObjectByIndex<UIList>(1);
		txtskillname = GetUIObjectByIndex<UITextMeshPro>(2);
		txtskilllv = GetUIObjectByIndex<UITextMeshPro>(3);
		scrollskilldes = GetUIObjectByIndex<ScrollRect>(4);
		txtskilldes = GetUIObjectByIndex<UITextMeshPro>(5);
		imgunlockprompt = GetUIObjectByIndex<Image>(6);
		txtprompt = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
