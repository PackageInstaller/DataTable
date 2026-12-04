using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleTextTipsNormalPanelController : UIMonoBase
{
	public UILayoutGroup layoutTextSpecial;

	public Image imgIcon;

	public UITextMeshPro txtSpecial;

	public override void RegisterUI()
	{
		base.RegisterUI();
		layoutTextSpecial = GetUIObjectByIndex<UILayoutGroup>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtSpecial = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
