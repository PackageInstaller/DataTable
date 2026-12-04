using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNewAttributeDetailsCommonPanelController : UIMonoBase
{
	public Button btnBg;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtTitleEn;

	public ScrollRect scrollContent;

	public UIList listContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<Button>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTitleEn = GetUIObjectByIndex<UITextMeshPro>(2);
		scrollContent = GetUIObjectByIndex<ScrollRect>(3);
		listContent = GetUIObjectByIndex<UIList>(4);
	}
}
