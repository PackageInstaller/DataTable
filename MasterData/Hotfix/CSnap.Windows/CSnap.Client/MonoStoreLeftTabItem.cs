using Model;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreLeftTabItem : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtSelTitle;

	public Image imgSelicon;

	public Image imgIcon;

	public RedDotItem reddotItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtSelTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		imgSelicon = GetUIObjectByIndex<Image>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
		reddotItem = GetUIObjectByIndex<RedDotItem>(4);
	}
}
