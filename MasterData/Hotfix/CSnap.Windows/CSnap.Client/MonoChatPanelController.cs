using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoChatPanelController : UIMonoBase
{
	public UIButton btnBg;

	public Transform transTopTab;

	public Transform grpLeft;

	public UITextMeshPro txtOnlineNum;

	public UISelectScrollView scrollPlayer;

	public Transform grpContent;

	public GameObject goChannelSwitch;

	public GameObject goFriendTitle;

	public Transform ComUserNameItem;

	public UIScrollView scrollMsg;

	public UITextMeshPro txtCalcu;

	public UITextMeshPro txtBroadcastCalcu;

	public GameObject goBroadcast;

	public UIButton btnMicphone;

	public UITMP_Input inputTxt;

	public UIButton btnQuick;

	public UIButton btnEmoji;

	public UIButton btnSubmit;

	public UITextMeshPro txtEnter;

	public UIButton btnScrollToEnd;

	public UITextMeshPro txtUnReadNum;

	public UIButton btnBottomMask;

	public UIScrollView scrollEmoji;

	public GameObject goEmojiEmpty;

	public UIButton btnEmojiPreMask;

	public GameObject goEmojiPre;

	public Image imgPreEmoji;

	public UIScrollView scrollQuick;

	public Transform grpNone;

	public UIButton btnAddFriend;

	public Transform grpRight;

	public UIToggleEx toggleWorld;

	public UITextMeshPro txtTogNormalName;

	public Transform transImgLine;

	public UITextMeshPro txtTogOnName;

	public UIToggleEx toggleFriend;

	public UIToggleEx toggleTeam;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		transTopTab = GetUIObjectByIndex<Transform>(1);
		grpLeft = GetUIObjectByIndex<Transform>(3);
		txtOnlineNum = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollPlayer = GetUIObjectByIndex<UISelectScrollView>(5);
		grpContent = GetUIObjectByIndex<Transform>(6);
		goChannelSwitch = GetUIObjectByIndex<Transform>(7).gameObject;
		goFriendTitle = GetUIObjectByIndex<Transform>(13).gameObject;
		ComUserNameItem = GetUIObjectByIndex<Transform>(14);
		scrollMsg = GetUIObjectByIndex<UIScrollView>(18);
		txtCalcu = GetUIObjectByIndex<UITextMeshPro>(19);
		txtBroadcastCalcu = GetUIObjectByIndex<UITextMeshPro>(20);
		goBroadcast = GetUIObjectByIndex<Transform>(21).gameObject;
		btnMicphone = GetUIObjectByIndex<UIButton>(26);
		inputTxt = GetUIObjectByIndex<UITMP_Input>(27);
		btnQuick = GetUIObjectByIndex<UIButton>(28);
		btnEmoji = GetUIObjectByIndex<UIButton>(29);
		btnSubmit = GetUIObjectByIndex<UIButton>(30);
		txtEnter = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_main/#grp_content/grp_bottom/#btn_submit/Root/#txt_Enter");
		btnScrollToEnd = GetUIObjectByIndex<UIButton>(31);
		txtUnReadNum = GetUIObjectByIndex<UITextMeshPro>(32);
		btnBottomMask = GetUIObjectByIndex<UIButton>(33);
		scrollEmoji = GetUIObjectByIndex<UIScrollView>(34);
		goEmojiEmpty = GetUIObjectByIndex<Transform>(35).gameObject;
		btnEmojiPreMask = GetUIObjectByIndex<UIButton>(36);
		goEmojiPre = GetUIObjectByIndex<Transform>(37).gameObject;
		imgPreEmoji = GetUIObjectByIndex<Image>(38);
		scrollQuick = GetUIObjectByIndex<UIScrollView>(39);
		grpNone = GetUIObjectByIndex<Transform>(40);
		btnAddFriend = GetUIObjectByIndex<UIButton>(41);
		grpRight = GetUIObjectByIndex<Transform>(42);
		toggleWorld = GetUIObjectByIndex<UIToggleEx>(43);
		txtTogNormalName = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/Delete/#toggle_world/normalRoot/#txt_togNormalName");
		transImgLine = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/Delete/#toggle_world/normalRoot/#trans_imgLine");
		txtTogOnName = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/Delete/#toggle_world/onRoot/#txt_togOnName");
		toggleFriend = GetUIObjectByIndex<UIToggleEx>(44);
		toggleTeam = GetUIObjectByIndex<UIToggleEx>(45);
	}
}
