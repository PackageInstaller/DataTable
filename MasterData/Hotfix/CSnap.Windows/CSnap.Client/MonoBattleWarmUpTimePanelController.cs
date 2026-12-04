using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleWarmUpTimePanelController : UIMonoBase
{
	public Transform transThreeSecRoot;

	public Transform grpStartTitle;

	public UITextMeshPro txtStartTitle;

	public Transform grpTimeHint;

	public UITextMeshPro txtStartTime;

	public Transform transPreparationRoot;

	public UITextMeshPro txtPreparationHint;

	public Image imgPreparationFill;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transThreeSecRoot = GetUIObjectByIndex<Transform>(0);
		grpStartTitle = GetUIObjectByIndex<Transform>(1);
		txtStartTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		grpTimeHint = GetUIObjectByIndex<Transform>(3);
		txtStartTime = GetUIObjectByIndex<UITextMeshPro>(4);
		transPreparationRoot = GetUIObjectByIndex<Transform>(5);
		txtPreparationHint = GetUIObjectByIndex<UITextMeshPro>(6);
		imgPreparationFill = GetUIObjectByIndex<Image>(7);
	}
}
