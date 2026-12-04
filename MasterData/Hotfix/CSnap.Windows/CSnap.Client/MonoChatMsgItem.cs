using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoChatMsgItem : UIMonoBase
{
	public UITextMeshPro txtTime;

	public GameObject goBroadcastGrey;

	public Transform grpMain;

	public Transform grpPlayerData;

	public GameObject goUserHeadItem;

	public Transform ComUserNameItem;

	public Transform grpPlayerDataLocal;

	public GameObject goUserHeadItemLocal;

	public Transform ComUserNameItemLocal;

	public RectTransform rectMsgBox;

	public RectTransform rectEmoji;

	public Image imgEmoji;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTime = GetUIObjectByIndex<UITextMeshPro>(0);
		goBroadcastGrey = GetUIObjectByIndex<Transform>(1).gameObject;
		grpMain = GetUIObjectByIndex<Transform>(6);
		grpPlayerData = GetUIObjectByIndex<Transform>(7);
		goUserHeadItem = GetUIObjectByIndex<Transform>(8).gameObject;
		ComUserNameItem = GetUIObjectByIndex<Transform>(9);
		grpPlayerDataLocal = GetUIObjectByIndex<Transform>(14);
		goUserHeadItemLocal = GetUIObjectByIndex<Transform>(15).gameObject;
		ComUserNameItemLocal = GetUIObjectByIndex<Transform>(16);
		rectMsgBox = GetUIObjectByIndex<RectTransform>(18);
		rectEmoji = GetUIObjectByIndex<RectTransform>(19);
		imgEmoji = GetUIObjectByIndex<Image>(20);
	}
}
