using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGuideTrainingDescItem : UIMonoBase
{
	public RawImage rawimgDesc;

	public UITextMeshPro txtNum;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgDesc = GetUIObjectByIndex<RawImage>(0);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(1);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(2);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
