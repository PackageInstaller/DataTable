using Model;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComLeftBtnItem : UIMonoBase
{
	public UITextMeshPro txtTabName;

	public Image imgIcon;

	public RedDotItem reddotItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		reddotItem = GetUIObjectByIndex<RedDotItem>(2);
	}
}
