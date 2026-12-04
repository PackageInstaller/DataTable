using Model;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPTaskTabItem : UIMonoBase
{
	public UITextMeshPro txtTabName;

	public UITextMeshPro txtTime;

	public Image imgIcon;

	public RedDotItem reddotItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTabName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		reddotItem = GetUIObjectByIndex<RedDotItem>(3);
	}
}
