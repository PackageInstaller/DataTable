using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoFriendBtnItem : UIMonoBase
{
	public Transform Root;

	public UITextMeshPro txtUserName;

	public GameObject goRank;

	public Image imgRankIcon;

	public UITextMeshPro txtRankName;

	public UITextMeshPro txtState;

	public Transform UserHeadItemView;

	public GameObject goRedDot;

	public UITextMeshPro txtNum;

	public GameObject goSelect;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		txtUserName = GetUIObjectByIndex<UITextMeshPro>(1);
		goRank = GetUIObjectByIndex<Transform>(2).gameObject;
		imgRankIcon = GetUIObjectByIndex<Image>(3);
		txtRankName = GetUIObjectByIndex<UITextMeshPro>(4);
		txtState = GetUIObjectByIndex<UITextMeshPro>(5);
		UserHeadItemView = GetUIObjectByIndex<Transform>(6);
		goRedDot = GetUIObjectByIndex<Transform>(7).gameObject;
		txtNum = GetUIObjectByIndex<UITextMeshPro>(8);
		goSelect = GetUIObjectByIndex<Transform>(9).gameObject;
	}
}
