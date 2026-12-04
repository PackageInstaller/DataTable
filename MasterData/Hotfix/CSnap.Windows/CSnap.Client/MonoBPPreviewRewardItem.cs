using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPPreviewRewardItem : UIMonoBase
{
	public Transform transComItem;

	public Image imgSlc;

	public UITextMeshPro txtLevel;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transComItem = GetUIObjectByIndex<Transform>(0);
		imgSlc = GetUIObjectByIndex<Image>(15);
		txtLevel = GetUIObjectByIndex<UITextMeshPro>(16);
	}
}
