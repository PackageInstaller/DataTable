using UnityEngine.UI;

namespace CSnap.Client;

public class MonoAttributeDetailsCommonPanelController : UIMonoBase
{
	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtTitleEn;

	public ScrollRect scrollContent;

	public UIList_New listContent;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTitleEn = GetUIObjectByIndex<UITextMeshPro>(2);
		scrollContent = GetUIObjectByIndex<ScrollRect>(3);
		listContent = GetUIObjectByIndex<UIList_New>(4);
	}
}
