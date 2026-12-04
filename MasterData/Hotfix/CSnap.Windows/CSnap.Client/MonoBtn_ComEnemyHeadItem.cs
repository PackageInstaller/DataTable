using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBtn_ComEnemyHeadItem : UIMonoBase
{
	public Image imgHead;

	public UITextMeshPro txtTag;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgHead = GetUIObjectByIndex<Image>(0);
		txtTag = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
