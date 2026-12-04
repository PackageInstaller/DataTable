using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLobbyActivityBtnItem : UIMonoBase
{
	public Image imgIcon;

	public GameObject goTime;

	public UITextMeshPro txtTitle;

	public GameObject goBox;

	public UITextMeshPro txtNum;

	public GameObject goCountdown;

	public Image imgEventBg;

	public Image imgRewardBg;

	public UITextMeshPro txtCountdown;

	public GameObject goReddot;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		goTime = GetUIObjectByIndex<Transform>(1).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		goBox = GetUIObjectByIndex<Transform>(3).gameObject;
		txtNum = GetUIObjectByIndex<UITextMeshPro>(4);
		goCountdown = GetUIObjectByIndex<Transform>(5).gameObject;
		imgEventBg = GetUIObjectByIndex<Image>(6);
		imgRewardBg = GetUIObjectByIndex<Image>(7);
		txtCountdown = GetUIObjectByIndex<UITextMeshPro>(8);
		goReddot = GetUIObjectByIndex<Transform>(9).gameObject;
	}
}
