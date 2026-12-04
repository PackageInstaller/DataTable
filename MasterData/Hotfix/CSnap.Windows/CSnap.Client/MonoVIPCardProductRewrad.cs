using UnityEngine.UI;

namespace CSnap.Client;

public class MonoVIPCardProductRewrad : UIMonoBase
{
	public UITextMeshPro txtDesc;

	public Image imgIcon;

	public UITextMeshPro txtNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
