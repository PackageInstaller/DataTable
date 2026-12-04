using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLobbyMainWindowController : UIMonoBase
{
	public Transform FxLine;

	public CanvasGroup canvasGroupHideOnMatching;

	public UIButton btnGameMode;

	public RawImage rawimgTabIcon;

	public UITextMeshPro txtGameMode;

	public UITextMeshPro txtGameModePve;

	public Image imgGameMode;

	public Image imgGameModePvp;

	public UITextMeshPro txtGameMode2;

	public UIButton btnRecruit;

	public UIButton btnTeam;

	public GameObject goLobbyRankScoreItem;

	public GameObject goPVPActiveTargetItemView;

	public GameObject goPVEActiveTargetItemView;

	public CanvasGroup canvasGroupRoot;

	public GameObject goPersistent;

	public UIButton btnStart;

	public Image imgPVEOutCircle;

	public Image imgPVECircleProgress;

	public Image imgPVEDownloadIcon;

	public Image imgPVEPauseIcon;

	public UIButton btnReady;

	public UIButton btnStartDisable;

	public UIButton btnCancelReady;

	public UIButton btnCancelMatch;

	public Animation animationGlow;

	public Transform fxGorupGlowSt;

	public Transform fxGorupGlowSt2;

	public UIButton btnMicrophone;

	public Image imgMicrophoneIcon;

	public UIButton btnEarPhone;

	public Image imgEarPhonIcon;

	public UIButton btnAction;

	public Image imgActionIcon;

	public GameObject goAction;

	public UIScrollView scrollAction;

	public GameObject goEmpty;

	public UIButton btnChannel;

	public GameObject goUid;

	public UITextMeshPro txtInfo;

	public UITextMeshPro txtUid;

	public GameObject goWaitTime;

	public Image imgTimeDeco;

	public UITextMeshPro txtTime;

	public CanvasGroup canvasGroupHideOnTeam;

	public GameObject goLeft;

	public Transform transTaskTipsItem;

	public GameObject goRight;

	public GameObject goLobbyCarouselPictureItem;

	public UIList listArea1Func;

	public GameObject goActivityEntranceLeftTop;

	public UIButton btnLottery;

	public UIButton btnSetting;

	public UIList_New listArea3Func;

	public UIButton btnSubpackage;

	public Image imgDownloadProgress;

	public UITextMeshPro txtDownloadProgressTxt;

	public Image imgOutCircle;

	public Image imgCircleMask;

	public Image imgCircleProgress;

	public Image imgDownloadIcon;

	public Image imgPauseIcon;

	public Transform transComFrmRedDotItem;

	public UIButton btnReward;

	public Image imgRewardIcon;

	public UITextMeshPro txtRewardNum;

	public GameObject goSafeCard;

	public GameObject goMiddle;

	public GameObject goTop;

	public UIList_New listArea2Func;

	public GameObject goAccountMask;

	public Transform transCard;

	public UITextMeshPro txtPlayerlevel2;

	public Transform ComUserNameItem;

	public UIButton btnAccount;

	public Transform accountReddot;

	public GameObject goComFrmRedDotBoxItem;

	public GameObject goResource;

	public Transform transResource;

	public GameObject goUrgentNoticesItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		FxLine = GetUIObjectByIndex<Transform>(0);
		canvasGroupHideOnMatching = GetUIObjectByIndex<CanvasGroup>(1);
		btnGameMode = GetUIObjectByIndex<UIButton>(2);
		rawimgTabIcon = GetUIObjectByIndex<RawImage>(3);
		txtGameMode = GetUIObjectByIndex<UITextMeshPro>(4);
		txtGameModePve = GetUIObjectByIndex<UITextMeshPro>(5);
		imgGameMode = GetUIObjectByIndex<Image>(6);
		imgGameModePvp = GetUIObjectByIndex<Image>(7);
		txtGameMode2 = GetUIObjectByIndex<UITextMeshPro>(8);
		btnRecruit = GetUIObjectByIndex<UIButton>(9);
		btnTeam = GetUIObjectByIndex<UIButton>(10);
		goLobbyRankScoreItem = GetUIObjectByIndex<Transform>(11).gameObject;
		goPVPActiveTargetItemView = GetUIObjectByIndex<Transform>(21).gameObject;
		goPVEActiveTargetItemView = GetUIObjectByIndex<Transform>(22).gameObject;
		canvasGroupRoot = GetUIObjectByIndex<CanvasGroup>(28);
		goPersistent = GetUIObjectByIndex<Transform>(29).gameObject;
		btnStart = GetUIObjectByIndex<UIButton>(30);
		imgPVEOutCircle = GetUIObjectByIndex<Image>(31);
		imgPVECircleProgress = GetUIObjectByIndex<Image>(32);
		imgPVEDownloadIcon = GetUIObjectByIndex<Image>(33);
		imgPVEPauseIcon = GetUIObjectByIndex<Image>(34);
		btnReady = GetUIObjectByIndex<UIButton>(35);
		btnStartDisable = GetUIObjectByIndex<UIButton>(36);
		btnCancelReady = GetUIObjectByIndex<UIButton>(37);
		btnCancelMatch = GetUIObjectByIndex<UIButton>(38);
		animationGlow = GetUIObjectByIndex<Animation>(39);
		fxGorupGlowSt = GetUIObjectByIndex<Transform>(40);
		fxGorupGlowSt2 = GetUIObjectByIndex<Transform>(41);
		btnMicrophone = GetUIObjectByIndex<UIButton>(42);
		imgMicrophoneIcon = GetUIObjectByIndex<Image>(43);
		btnEarPhone = GetUIObjectByIndex<UIButton>(44);
		imgEarPhonIcon = GetUIObjectByIndex<Image>(45);
		btnAction = GetUIObjectByIndex<UIButton>(46);
		imgActionIcon = GetUIObjectByIndex<Image>(47);
		goAction = GetUIObjectByIndex<Transform>(48).gameObject;
		scrollAction = GetUIObjectByIndex<UIScrollView>(49);
		goEmpty = GetUIObjectByIndex<Transform>(50).gameObject;
		btnChannel = GetUIObjectByIndex<UIButton>(51);
		goUid = GetUIObjectByIndex<Transform>(53).gameObject;
		txtInfo = GetUIObjectByIndex<UITextMeshPro>(54);
		txtUid = GetUIObjectByIndex<UITextMeshPro>(55);
		goWaitTime = GetUIObjectByIndex<Transform>(56).gameObject;
		imgTimeDeco = GetUIObjectByIndex<Image>(57);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(58);
		canvasGroupHideOnTeam = GetUIObjectByIndex<CanvasGroup>(59);
		goLeft = GetUIObjectByIndex<Transform>(60).gameObject;
		transTaskTipsItem = GetUIObjectByIndex<Transform>(61);
		goRight = GetUIObjectByIndex<Transform>(82).gameObject;
		goLobbyCarouselPictureItem = GetUIObjectByIndex<Transform>(94).gameObject;
		listArea1Func = GetUIObjectByIndex<UIList>(103);
		goActivityEntranceLeftTop = GetUIObjectByIndex<Transform>(104).gameObject;
		btnLottery = GetUIObjectByIndex<UIButton>(105);
		btnSetting = GetUIObjectByIndex<UIButton>(113);
		listArea3Func = GetUIObjectByIndex<UIList_New>(117);
		btnSubpackage = GetUIObjectByIndex<UIButton>(118);
		imgDownloadProgress = GetUIObjectByIndex<Image>(119);
		txtDownloadProgressTxt = GetUIObjectByIndex<UITextMeshPro>(120);
		imgOutCircle = GetUIObjectByIndex<Image>(121);
		imgCircleMask = GetUIObjectByIndex<Image>(122);
		imgCircleProgress = GetUIObjectByIndex<Image>(123);
		imgDownloadIcon = GetUIObjectByIndex<Image>(124);
		imgPauseIcon = GetUIObjectByIndex<Image>(125);
		transComFrmRedDotItem = GetUIObjectByIndex<Transform>(126);
		btnReward = GetUIObjectByIndex<UIButton>(127);
		imgRewardIcon = GetUIObjectByIndex<Image>(128);
		txtRewardNum = GetUIObjectByIndex<UITextMeshPro>(129);
		goSafeCard = GetUIObjectByIndex<Transform>(130).gameObject;
		goMiddle = GetUIObjectByIndex<Transform>(136).gameObject;
		goTop = GetUIObjectByIndex<Transform>(137).gameObject;
		listArea2Func = GetUIObjectByIndex<UIList_New>(138);
		goAccountMask = GetUIObjectByIndex<Transform>(140).gameObject;
		transCard = GetUIObjectByIndex<Transform>(141);
		txtPlayerlevel2 = GetUIObjectByIndex<UITextMeshPro>(142);
		ComUserNameItem = GetUIObjectByIndex<Transform>(143);
		btnAccount = GetUIObjectByIndex<UIButton>(146);
		accountReddot = GetUIObjectByIndex<Transform>(147);
		goComFrmRedDotBoxItem = GetUIObjectByIndex<Transform>(148).gameObject;
		goResource = GetUIObjectByIndex<Transform>(149).gameObject;
		transResource = GetUIObjectByIndex<Transform>(150);
		goUrgentNoticesItem = GetUIObjectByIndex<Transform>(154).gameObject;
	}
}
