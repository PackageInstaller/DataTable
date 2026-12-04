using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultPVPDataPanelController : UIMonoBase
{
	public GameObject goBg;

	public Transform Root;

	public UISelectScrollView scrollMenuTab;

	public GameObject goBtnTab;

	public UIButton btnThumbsUp;

	public Image imgThumbsUpIcon;

	public UIButton btnAddFriend;

	public Image imgAddFriendIcon;

	public UIButton btnReport;

	public Image imgReport;

	public UITextMeshPro txtBattleResShadow;

	public UITextMeshPro txtBattleRes;

	public UITextMeshPro txtTotalKillOwner;

	public UITextMeshPro txtTotalKillEnemy;

	public GameObject goCoinL;

	public UITextMeshPro txtCoinMine;

	public GameObject goDargonL;

	public UITextMeshPro txtDargonBigL;

	public UITextMeshPro txtDargonLittleL;

	public GameObject goLeftMove;

	public UITextMeshPro txtLeftMoveDis;

	public GameObject goTowerOwner;

	public UITextMeshPro txtKillTurretOwner;

	public GameObject goTowerEnemy;

	public UITextMeshPro txtKillTurretEnemy;

	public GameObject goRightMove;

	public UITextMeshPro txtRightMoveDis;

	public GameObject goDargonR;

	public UITextMeshPro txtDargonBigR;

	public UITextMeshPro txtDargonLittleR;

	public UITextMeshPro txtCoinEnemy;

	public GameObject goNormalTitle;

	public GameObject goTitleTimeLeft;

	public GameObject goTitleCoinLeft;

	public GameObject goRoundScoreLeft;

	public UITextMeshPro txtRoundScoreLeft;

	public GameObject goTitleTimeRight;

	public GameObject goTitleCoinRight;

	public GameObject goRoundScoreRight;

	public UITextMeshPro txtRoundScoreRight;

	public GameObject goBdTitle;

	public GameObject goAdvanceTitle;

	public UIList_New listPlayer;

	public UIList_New listPlayer2;

	public Transform contentBdDetail;

	public UIList_New listBdDetail;

	public UIButton btnCancelBDContent;

	public Transform grpDetailNone;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goBg = GetUIObjectByIndex<Transform>(0).gameObject;
		Root = GetUIObjectByIndex<Transform>(1);
		scrollMenuTab = GetUIObjectByIndex<UISelectScrollView>(2);
		goBtnTab = GetUIObjectByIndex<Transform>(3).gameObject;
		btnThumbsUp = GetUIObjectByIndex<UIButton>(4);
		imgThumbsUpIcon = GetUIObjectByIndex<Image>(5);
		btnAddFriend = GetUIObjectByIndex<UIButton>(6);
		imgAddFriendIcon = GetUIObjectByIndex<Image>(7);
		btnReport = GetUIObjectByIndex<UIButton>(8);
		imgReport = GetUIObjectByIndex<Image>(9);
		txtBattleResShadow = GetUIObjectByIndex<UITextMeshPro>(10);
		txtBattleRes = GetUIObjectByIndex<UITextMeshPro>(11);
		txtTotalKillOwner = GetUIObjectByIndex<UITextMeshPro>(12);
		txtTotalKillEnemy = GetUIObjectByIndex<UITextMeshPro>(13);
		goCoinL = GetUIObjectByIndex<Transform>(14).gameObject;
		txtCoinMine = GetUIObjectByIndex<UITextMeshPro>(15);
		goDargonL = GetUIObjectByIndex<Transform>(16).gameObject;
		txtDargonBigL = GetUIObjectByIndex<UITextMeshPro>(17);
		txtDargonLittleL = GetUIObjectByIndex<UITextMeshPro>(18);
		goLeftMove = GetUIObjectByIndex<Transform>(19).gameObject;
		txtLeftMoveDis = GetUIObjectByIndex<UITextMeshPro>(20);
		goTowerOwner = GetUIObjectByIndex<Transform>(21).gameObject;
		txtKillTurretOwner = GetUIObjectByIndex<UITextMeshPro>(22);
		goTowerEnemy = GetUIObjectByIndex<Transform>(23).gameObject;
		txtKillTurretEnemy = GetUIObjectByIndex<UITextMeshPro>(24);
		goRightMove = GetUIObjectByIndex<Transform>(25).gameObject;
		txtRightMoveDis = GetUIObjectByIndex<UITextMeshPro>(26);
		goDargonR = GetUIObjectByIndex<Transform>(27).gameObject;
		txtDargonBigR = GetUIObjectByIndex<UITextMeshPro>(28);
		txtDargonLittleR = GetUIObjectByIndex<UITextMeshPro>(29);
		txtCoinEnemy = GetUIObjectByIndex<UITextMeshPro>(30);
		goNormalTitle = GetUIObjectByIndex<Transform>(31).gameObject;
		goTitleTimeLeft = GetUIObjectByIndex<Transform>(32).gameObject;
		goTitleCoinLeft = GetUIObjectByIndex<Transform>(33).gameObject;
		goRoundScoreLeft = GetUIObjectByIndex<Transform>(34).gameObject;
		txtRoundScoreLeft = GetUIObjectByIndex<UITextMeshPro>(35);
		goTitleTimeRight = GetUIObjectByIndex<Transform>(36).gameObject;
		goTitleCoinRight = GetUIObjectByIndex<Transform>(37).gameObject;
		goRoundScoreRight = GetUIObjectByIndex<Transform>(38).gameObject;
		txtRoundScoreRight = GetUIObjectByIndex<UITextMeshPro>(39);
		goBdTitle = GetUIObjectByIndex<Transform>(40).gameObject;
		goAdvanceTitle = GetUIObjectByIndex<Transform>(41).gameObject;
		listPlayer = GetUIObjectByIndex<UIList_New>(42);
		listPlayer2 = GetUIObjectByIndex<UIList_New>(95);
		contentBdDetail = GetUIObjectByIndex<Transform>(97);
		listBdDetail = GetUIObjectByIndex<UIList_New>(98);
		btnCancelBDContent = GetUIObjectByIndex<UIButton>(106);
		grpDetailNone = GetUIObjectByIndex<Transform>(107);
	}
}
