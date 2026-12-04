using UnityEngine.UI;

namespace CSnap.Client;

public class MonoJumpPanelComtroller : UIMonoBase
{
	public UISelectable selectableContent;

	public Image imgIcon;

	public Image imgForbiden;

	public override void RegisterUI()
	{
		base.RegisterUI();
		selectableContent = GetUIObjectByIndex<UISelectable>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		imgForbiden = GetUIObjectByIndex<Image>(2);
	}
}
