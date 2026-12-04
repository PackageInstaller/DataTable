using UnityEngine;

namespace CSnap.Client;

public class MonoLaunchActivityCardCollectGiveItem : UIMonoBase
{
	public Transform transPlayerCard;

	public Transform transFriendPopCard;

	public GameObject goPlayerCardMask;

	public Transform transCard;

	public Transform UserHeadItemView;

	public Transform ComUserNameItem;

	public Transform transComTitleItem;

	public Transform ComUserTitleItem;

	public UITextMeshPro txtState;

	public UIButton btnChat;

	public GameObject goReceiveHint;

	public UITextMeshPro txtReceive;

	public Transform transList;

	public UIButton btnGive;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtReceiveRecord;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transPlayerCard = GetUIObjectByIndex<Transform>(0);
		transFriendPopCard = GetUIObjectByIndex<Transform>(1);
		goPlayerCardMask = GetUIObjectByIndex<Transform>(2).gameObject;
		transCard = GetUIObjectByIndex<Transform>(3);
		UserHeadItemView = GetUIObjectByIndex<Transform>(4);
		ComUserNameItem = GetUIObjectByIndex<Transform>(5);
		transComTitleItem = GetUIObjectByIndex<Transform>(9);
		ComUserTitleItem = GetUIObjectByIndex<Transform>(10);
		txtState = GetUIObjectByIndex<UITextMeshPro>(14);
		btnChat = GetUIObjectByIndex<UIButton>(15);
		goReceiveHint = GetUIObjectByIndex<Transform>(16).gameObject;
		txtReceive = GetUIObjectByIndex<UITextMeshPro>(17);
		transList = GetUIObjectByIndex<Transform>(18);
		btnGive = GetUIObjectByIndex<UIButton>(22);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(23);
		txtReceiveRecord = GetUIObjectByIndex<UITextMeshPro>(24);
	}
}
