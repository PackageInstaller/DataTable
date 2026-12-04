using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoIngameChatPanelController : UIMonoBase
{
	public Transform Root;

	public RectTransform rectPanel;

	public Transform listMenu;

	public UIToggleEx toggleQuick;

	public GameObject goSelect;

	public Image imgIcon;

	public UIToggleEx toggleHistory;

	public UIToggleEx toggleEmoji;

	public UIToggleEx toggleAction;

	public UIToggleEx toggleFriend;

	public Transform grpRight;

	public UIScrollView scrollMsg;

	public UITextMeshPro txtCalcu;

	public UIScrollView scrollQuick;

	public UIScrollView scrollEmoji;

	public UIScrollView scrollAction;

	public Transform grpBottom;

	public UITMP_Input inputTxt;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		rectPanel = GetUIObjectByIndex<RectTransform>(1);
		listMenu = GetUIObjectByIndex<Transform>(2);
		toggleQuick = GetUIObjectByIndex<UIToggleEx>(3);
		goSelect = UIMonoBase.FindUIObjectPath<Transform>(transform, "#Root/#rect_panel/grp_left/#list_menu/#toggle_quick/Root/#go_select").gameObject;
		imgIcon = UIMonoBase.FindUIObjectPath<Image>(transform, "#Root/#rect_panel/grp_left/#list_menu/#toggle_quick/Root/#img_icon");
		toggleHistory = GetUIObjectByIndex<UIToggleEx>(4);
		toggleEmoji = GetUIObjectByIndex<UIToggleEx>(5);
		toggleAction = GetUIObjectByIndex<UIToggleEx>(6);
		toggleFriend = GetUIObjectByIndex<UIToggleEx>(7);
		grpRight = GetUIObjectByIndex<Transform>(8);
		scrollMsg = GetUIObjectByIndex<UIScrollView>(9);
		txtCalcu = GetUIObjectByIndex<UITextMeshPro>(10);
		scrollQuick = GetUIObjectByIndex<UIScrollView>(11);
		scrollEmoji = GetUIObjectByIndex<UIScrollView>(12);
		scrollAction = GetUIObjectByIndex<UIScrollView>(13);
		grpBottom = GetUIObjectByIndex<Transform>(14);
		inputTxt = GetUIObjectByIndex<UITMP_Input>(15);
	}
}
