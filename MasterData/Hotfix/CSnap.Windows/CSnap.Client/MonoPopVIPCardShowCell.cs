using UnityEngine.UI;

namespace CSnap.Client;

public class MonoPopVIPCardShowCell : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtOwnState;

	public Image imgIcon;

	public UITextMeshPro txtNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtOwnState = GetUIObjectByIndex<UITextMeshPro>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
