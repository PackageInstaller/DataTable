using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPlotImageTextPanelController : UIMonoBase
{
	public Image imgLeftCharacterPortrait;

	public UITextMeshPro txtLeftCharacterName;

	public UITextMeshPro txtLeftContent;

	public Image imgRightCharacterPortrait;

	public UITextMeshPro txtRightCharacterName;

	public UITextMeshPro txtRightContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgLeftCharacterPortrait = GetUIObjectByIndex<Image>(0);
		txtLeftCharacterName = GetUIObjectByIndex<UITextMeshPro>(1);
		txtLeftContent = GetUIObjectByIndex<UITextMeshPro>(2);
		imgRightCharacterPortrait = GetUIObjectByIndex<Image>(3);
		txtRightCharacterName = GetUIObjectByIndex<UITextMeshPro>(4);
		txtRightContent = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
