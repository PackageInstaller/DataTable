using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComUserNameItem : UIMonoBase
{
	public UITextMeshPro txtName;

	public Image imgExIcon;

	public Image imgRank;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtName = GetUIObjectByIndex<UITextMeshPro>(0);
		imgExIcon = GetUIObjectByIndex<Image>(1);
		imgRank = GetUIObjectByIndex<Image>(2);
	}
}
