using Model;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComSubTopTabBtnItem : UIMonoBase
{
	public Image imgIcon;

	public UITextMeshPro txtTabName;

	public RedDotItem reddotItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(1);
		reddotItem = GetUIObjectByIndex<RedDotItem>(2);
	}
}
