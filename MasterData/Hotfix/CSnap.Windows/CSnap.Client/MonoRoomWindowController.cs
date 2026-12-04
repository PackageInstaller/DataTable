using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoomWindowController : UIMonoBase
{
	public UIButton btnWatcherMash;

	public ComTitleBar ComTitleBar;

	public UIButton btnRoomName;

	public Image imgSetIcon;

	public UITextMeshPro txtRoomName;

	public UITextMeshPro txtRoomID;

	public UIList_New listA;

	public UIList_New listB;

	public UIList_New listC;

	public UIList_New listD;

	public UIList_New listE;

	public UIList_New listSelf;

	public GameObject goMap;

	public RawImage rawimgMap;

	public UITextMeshPro txtMapTitle;

	public UITextMeshPro txtMapDesc;

	public GameObject goLight;

	public GameObject goComDownloadItem;

	public UIList_New listEnemy;

	public Transform SimpleChatItem;

	public UIButton btnMicrophone;

	public Image imgIconMic;

	public UIButton btnVoice;

	public Image imgIconVoice;

	public Transform transWatch;

	public UITextMeshPro txtWatcher;

	public UITextMeshPro txtWatcherNum;

	public UISelectScrollView scrollWatchList;

	public UIButton btnPrepare;

	public UITextMeshPro txtEnter;

	public UIButton btnCancelPrepare;

	public GameObject goBtnGo;

	public UIDropDown dropdownAddAI;

	public UIButton btnEnter;

	public UIButton btnDisable;

	public Transform grpWatcherMask;

	public Transform grpWatcherMenu;

	public UIButton btnUserInfo;

	public UIButton btnKickOut;

	public UIButton btnChange;

	public Transform transExchange;

	public Transform UserHeadItemView;

	public UITextMeshPro txtExchange;

	public UIButton btnRefuse;

	public UITextMeshPro txtTimeLeft;

	public UIButton btnAgree;

	public UIButton btnPlay;

	public UIButton btnPause;

	public UIButton btnDownload;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnWatcherMash = GetUIObjectByIndex<UIButton>(0);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(1);
		btnRoomName = GetUIObjectByIndex<UIButton>(12);
		imgSetIcon = GetUIObjectByIndex<Image>(13);
		txtRoomName = GetUIObjectByIndex<UITextMeshPro>(14);
		txtRoomID = GetUIObjectByIndex<UITextMeshPro>(15);
		listSelf = GetUIObjectByIndex<UIList_New>(16);
		goMap = GetUIObjectByIndex<Transform>(46).gameObject;
		rawimgMap = GetUIObjectByIndex<RawImage>(47);
		txtMapTitle = GetUIObjectByIndex<UITextMeshPro>(48);
		txtMapDesc = GetUIObjectByIndex<UITextMeshPro>(49);
		goLight = GetUIObjectByIndex<Transform>(50).gameObject;
		goComDownloadItem = GetUIObjectByIndex<Transform>(51).gameObject;
		listEnemy = GetUIObjectByIndex<UIList_New>(54);
		SimpleChatItem = GetUIObjectByIndex<Transform>(55);
		btnMicrophone = GetUIObjectByIndex<UIButton>(57);
		imgIconMic = GetUIObjectByIndex<Image>(58);
		btnVoice = GetUIObjectByIndex<UIButton>(59);
		imgIconVoice = GetUIObjectByIndex<Image>(60);
		transWatch = GetUIObjectByIndex<Transform>(61);
		txtWatcher = GetUIObjectByIndex<UITextMeshPro>(62);
		txtWatcherNum = GetUIObjectByIndex<UITextMeshPro>(63);
		scrollWatchList = GetUIObjectByIndex<UISelectScrollView>(64);
		btnPrepare = GetUIObjectByIndex<UIButton>(66);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(67);
		btnCancelPrepare = GetUIObjectByIndex<UIButton>(68);
		goBtnGo = GetUIObjectByIndex<Transform>(69).gameObject;
		dropdownAddAI = GetUIObjectByIndex<UIDropDown>(70);
		btnEnter = GetUIObjectByIndex<UIButton>(71);
		btnDisable = GetUIObjectByIndex<UIButton>(72);
		grpWatcherMask = GetUIObjectByIndex<Transform>(73);
		grpWatcherMenu = GetUIObjectByIndex<Transform>(74);
		btnUserInfo = GetUIObjectByIndex<UIButton>(75);
		btnKickOut = GetUIObjectByIndex<UIButton>(76);
		btnChange = GetUIObjectByIndex<UIButton>(77);
		transExchange = GetUIObjectByIndex<Transform>(78);
		UserHeadItemView = GetUIObjectByIndex<Transform>(79);
		txtExchange = GetUIObjectByIndex<UITextMeshPro>(80);
		btnRefuse = GetUIObjectByIndex<UIButton>(81);
		txtTimeLeft = GetUIObjectByIndex<UITextMeshPro>(82);
		btnAgree = GetUIObjectByIndex<UIButton>(83);
		btnPlay = GetUIObjectByIndex<UIButton>(84);
		btnPause = GetUIObjectByIndex<UIButton>(85);
		btnDownload = GetUIObjectByIndex<UIButton>(86);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(87);
	}
}
