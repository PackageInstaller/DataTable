using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityOnlineRewardItem : UIMonoBase
{
	public Image imgSkinBoxBg;

	public GameObject goComItem;

	public GameObject goSkinBox;

	public UITextMeshPro txtSkinBox;

	public GameObject goReceived;

	public UITextMeshPro txtReceived;

	public GameObject goOnlineTime;

	public Image imgCountdown;

	public UITextMeshPro txtTime;

	public GameObject goCanReceive;

	public GameObject goSkinBoxFunc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgSkinBoxBg = GetUIObjectByIndex<Image>(0);
		goComItem = GetUIObjectByIndex<Transform>(1).gameObject;
		goSkinBox = GetUIObjectByIndex<Transform>(17).gameObject;
		txtSkinBox = GetUIObjectByIndex<UITextMeshPro>(18);
		goReceived = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/#go_Received").gameObject;
		txtReceived = GetUIObjectByIndex<UITextMeshPro>(19);
		goOnlineTime = GetUIObjectByIndex<Transform>(20).gameObject;
		imgCountdown = GetUIObjectByIndex<Image>(21);
		txtTime = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/#go_OnlineTime/#txt_Time");
		goCanReceive = GetUIObjectByIndex<Transform>(22).gameObject;
		goSkinBoxFunc = GetUIObjectByIndex<Transform>(23).gameObject;
	}
}
