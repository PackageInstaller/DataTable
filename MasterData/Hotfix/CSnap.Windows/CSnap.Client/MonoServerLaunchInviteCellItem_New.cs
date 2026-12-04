using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoServerLaunchInviteCellItem_New : UIMonoBase
{
	public GameObject goNormal;

	public GameObject goDone;

	public UITextMeshPro txtTitle;

	public Image imgProgressNormal;

	public Image imgProgress;

	public Image imgProgressDone;

	public UITextMeshPro txtNum;

	public Image imgBg;

	public Transform transSingleComItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		goDone = GetUIObjectByIndex<Transform>(1).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		imgProgressNormal = GetUIObjectByIndex<Image>(3);
		imgProgress = GetUIObjectByIndex<Image>(4);
		imgProgressDone = GetUIObjectByIndex<Image>(5);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(6);
		imgBg = GetUIObjectByIndex<Image>(7);
		transSingleComItem = GetUIObjectByIndex<Transform>(8);
	}
}
