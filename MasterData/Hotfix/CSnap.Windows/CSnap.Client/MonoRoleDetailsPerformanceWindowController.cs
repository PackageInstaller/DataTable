using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsPerformanceWindowController : UIMonoBase
{
	public Transform transComTitleBar;

	public Transform contentRight;

	public UISelectScrollView scrollNormalList;

	public Transform transFloatingTxtBox;

	public UITextMeshPro txtDes;

	public Transform contentStreakKill;

	public GameObject goSkinKillDesc;

	public UITextMeshPro txtKillDesc;

	public Transform contentModel;

	public RawImage rawimgModel;

	public Transform transKillFeedBack;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transComTitleBar = GetUIObjectByIndex<Transform>(0);
		contentRight = GetUIObjectByIndex<Transform>(11);
		scrollNormalList = GetUIObjectByIndex<UISelectScrollView>(12);
		transFloatingTxtBox = GetUIObjectByIndex<Transform>(13);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(14);
		contentStreakKill = GetUIObjectByIndex<Transform>(15);
		goSkinKillDesc = GetUIObjectByIndex<Transform>(16).gameObject;
		txtKillDesc = GetUIObjectByIndex<UITextMeshPro>(17);
		contentModel = GetUIObjectByIndex<Transform>(18);
		rawimgModel = GetUIObjectByIndex<RawImage>(19);
		transKillFeedBack = GetUIObjectByIndex<Transform>(20);
	}
}
