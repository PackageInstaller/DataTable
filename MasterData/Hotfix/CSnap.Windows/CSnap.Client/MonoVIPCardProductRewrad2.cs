using UnityEngine.UI;

namespace CSnap.Client;

public class MonoVIPCardProductRewrad2 : UIMonoBase
{
	public UITextMeshPro txtDesc;

	public Image imgIcon1;

	public UITextMeshPro txtNum1;

	public Image imgIcon2;

	public UITextMeshPro txtNum2;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(0);
		imgIcon1 = GetUIObjectByIndex<Image>(1);
		txtNum1 = GetUIObjectByIndex<UITextMeshPro>(2);
		imgIcon2 = GetUIObjectByIndex<Image>(3);
		txtNum2 = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
