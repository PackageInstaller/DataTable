using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreRecommendTabItem : UIMonoBase
{
	public RawImage rawimgTab;

	public UITextMeshPro txtTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgTab = GetUIObjectByIndex<RawImage>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
