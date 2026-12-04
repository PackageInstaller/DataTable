using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStore1View : UIMonoBase
{
	public UIButton btnBg;

	public RawImage rawimgBg;

	public UITextMeshPro txtTitle;

	public UIButton btnBuy;

	public UITextMeshPro txtEnter;

	public UISelectScrollView scrollList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		rawimgBg = GetUIObjectByIndex<RawImage>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		btnBuy = GetUIObjectByIndex<UIButton>(3);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollList = GetUIObjectByIndex<UISelectScrollView>(5);
	}
}
