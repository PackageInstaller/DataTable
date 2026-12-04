using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLobbyGameModePanelController : UIMonoBase
{
	public Image imgBgFrm;

	public Image imgTilteIcon;

	public UIButton btnBack;

	public UISelectScrollView scrollMode;

	public UIButton btnTraining;

	public GameObject goTrainComDownloadItem;

	public UIButton btnRoom;

	public UITextMeshPro txtTitle;

	public GameObject goFeature;

	public UITextMeshPro txtFeature;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtDesc;

	public GameObject goPVE;

	public GameObject goExploreTargetItemView;

	public GameObject goScore;

	public UITextMeshPro txtScore;

	public Transform togDifficult;

	public UIButton btnDifficult;

	public UITextMeshPro txtCurDifficult;

	public UISelectScrollView scrollDifficulty;

	public Transform togH;

	public UITextMeshPro txtTitleH1;

	public UITextMeshPro txtTitleH2;

	public Transform togNml;

	public UITextMeshPro txtTitleNml;

	public UITextMeshPro txtTitleNm2;

	public GameObject goLobbyRankScoreItem;

	public UIButton btnLevelInfo;

	public UIButton btnIllustrated;

	public UIToggleEx toggleSkipMatch;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public UIButton btnDisable;

	public UIButton btnCurrent;

	public GameObject goSettling;

	public Animation animationCenter;

	public RawImage rawimgMap;

	public GameObject goMapMode;

	public UIButton btnDetail;

	public UITextMeshPro txtMapMode;

	public GameObject goDownload;

	public GameObject goMapSel;

	public UIButton btnArrowLeft;

	public UIButton btnArrowRigth;

	public UITextMeshPro txtMapName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBgFrm = GetUIObjectByIndex<Image>(0);
		imgTilteIcon = GetUIObjectByIndex<Image>(1);
		btnBack = GetUIObjectByIndex<UIButton>(3);
		scrollMode = GetUIObjectByIndex<UISelectScrollView>(4);
		btnTraining = GetUIObjectByIndex<UIButton>(5);
		goTrainComDownloadItem = GetUIObjectByIndex<Transform>(6).gameObject;
		btnRoom = GetUIObjectByIndex<UIButton>(9);
		txtTitle = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Right/grp_Info/grp_Title/#txt_Title");
		goFeature = GetUIObjectByIndex<Transform>(10).gameObject;
		txtFeature = GetUIObjectByIndex<UITextMeshPro>(11);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(12);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(13);
		goPVE = GetUIObjectByIndex<Transform>(14).gameObject;
		goExploreTargetItemView = GetUIObjectByIndex<Transform>(15).gameObject;
		goScore = GetUIObjectByIndex<Transform>(21).gameObject;
		txtScore = GetUIObjectByIndex<UITextMeshPro>(22);
		togDifficult = GetUIObjectByIndex<Transform>(23);
		btnDifficult = GetUIObjectByIndex<UIButton>(24);
		txtCurDifficult = GetUIObjectByIndex<UITextMeshPro>(25);
		scrollDifficulty = GetUIObjectByIndex<UISelectScrollView>(26);
		togH = GetUIObjectByIndex<Transform>(27);
		txtTitleH1 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Right/grp_Info/#go_PVE/#tog_Difficult/#tog_H/normalRoot/#txt_TitleH1");
		txtTitleH2 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Right/grp_Info/#go_PVE/#tog_Difficult/#tog_H/isOnRoot/#txt_TitleH2");
		togNml = GetUIObjectByIndex<Transform>(28);
		txtTitleNml = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Right/grp_Info/#go_PVE/#tog_Difficult/#tog_Nml/normalRoot/#txt_TitleNml");
		txtTitleNm2 = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/grp_Right/grp_Info/#go_PVE/#tog_Difficult/#tog_Nml/isOnRoot/#txt_TitleNm2");
		goLobbyRankScoreItem = GetUIObjectByIndex<Transform>(29).gameObject;
		btnLevelInfo = GetUIObjectByIndex<UIButton>(34);
		btnIllustrated = GetUIObjectByIndex<UIButton>(35);
		toggleSkipMatch = GetUIObjectByIndex<UIToggleEx>(36);
		btnConfirm = GetUIObjectByIndex<UIButton>(37);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(38);
		btnDisable = GetUIObjectByIndex<UIButton>(39);
		btnCurrent = GetUIObjectByIndex<UIButton>(40);
		goSettling = GetUIObjectByIndex<Transform>(41).gameObject;
		animationCenter = GetUIObjectByIndex<Animation>(42);
		rawimgMap = GetUIObjectByIndex<RawImage>(43);
		goMapMode = GetUIObjectByIndex<Transform>(44).gameObject;
		btnDetail = GetUIObjectByIndex<UIButton>(45);
		txtMapMode = GetUIObjectByIndex<UITextMeshPro>(46);
		goDownload = GetUIObjectByIndex<Transform>(47).gameObject;
		goMapSel = GetUIObjectByIndex<Transform>(48).gameObject;
		btnArrowLeft = GetUIObjectByIndex<UIButton>(49);
		btnArrowRigth = GetUIObjectByIndex<UIButton>(50);
		txtMapName = GetUIObjectByIndex<UITextMeshPro>(51);
	}
}
