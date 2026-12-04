using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleTextTipsDragonPanelController : UIMonoBase
{
	public Transform grpDragonIcon;

	public Image imgIcon;

	public UITextMeshPro txtTitle;

	public override void RegisterUI()
	{
		base.RegisterUI();
		grpDragonIcon = GetUIObjectByIndex<Transform>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
