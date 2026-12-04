using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoUserInfoPanelController : UIMonoBase
{
	public UIButton btnView;

	public GameObject goGameDan;

	public UITextMeshPro txtGameDan;

	public Image imgGameDan;

	public UITextMeshPro txtHistoryDan;

	public Image imgTopDan;

	public UITextMeshPro txtScore;

	public UITextMeshPro txtWinRate;

	public UITextMeshPro txtSession;

	public UITextMeshPro txtMvp;

	public UITextMeshPro txtExplore;

	public GameObject goComUserInfoItemView;

	public Transform reddot;

	public UIButton btnOption;

	public UIList_New listOption;

	public GameObject goOptionRedDot;

	public GameObject goTitleEmpty;

	public Image imgIconSel;

	public Image imgIconNml;

	public UIButton btnLiked;

	public UITextMeshPro txtNum04;

	public Image imgIcon1;

	public Image imgIconDeco;

	public Image imgRingFill011;

	public UITextMeshPro txtProgress1;

	public UITextMeshPro txtNum011;

	public UITextMeshPro txtTitle1;

	public UITextMeshPro txtName1;

	public Image imgIcon2;

	public Image imgRingFill012;

	public UITextMeshPro txtProgress2;

	public UITextMeshPro txtNum012;

	public UITextMeshPro txtTitle2;

	public UITextMeshPro txtName2;

	public Image imgIcon3;

	public Image imgRingFill013;

	public UITextMeshPro txtProgress3;

	public UITextMeshPro txtNum013;

	public UITextMeshPro txtTitle3;

	public UITextMeshPro txtName3;

	public Transform transRightShow;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnView = GetUIObjectByIndex<UIButton>(0);
		goGameDan = GetUIObjectByIndex<Transform>(1).gameObject;
		txtGameDan = GetUIObjectByIndex<UITextMeshPro>(2);
		imgGameDan = GetUIObjectByIndex<Image>(3);
		txtHistoryDan = GetUIObjectByIndex<UITextMeshPro>(4);
		imgTopDan = GetUIObjectByIndex<Image>(5);
		txtScore = GetUIObjectByIndex<UITextMeshPro>(6);
		txtWinRate = GetUIObjectByIndex<UITextMeshPro>(7);
		txtSession = GetUIObjectByIndex<UITextMeshPro>(8);
		txtMvp = GetUIObjectByIndex<UITextMeshPro>(9);
		txtExplore = GetUIObjectByIndex<UITextMeshPro>(10);
		goComUserInfoItemView = GetUIObjectByIndex<Transform>(11).gameObject;
		reddot = GetUIObjectByIndex<Transform>(29);
		btnOption = GetUIObjectByIndex<UIButton>(30);
		listOption = GetUIObjectByIndex<UIList_New>(31);
		goOptionRedDot = GetUIObjectByIndex<Transform>(34).gameObject;
		goTitleEmpty = GetUIObjectByIndex<Transform>(35).gameObject;
		imgIconSel = GetUIObjectByIndex<Image>(36);
		imgIconNml = GetUIObjectByIndex<Image>(37);
		btnLiked = GetUIObjectByIndex<UIButton>(38);
		txtNum04 = GetUIObjectByIndex<UITextMeshPro>(39);
		imgIcon1 = GetUIObjectByIndex<Image>(40);
		imgIconDeco = GetUIObjectByIndex<Image>(41);
		imgRingFill011 = GetUIObjectByIndex<Image>(42);
		txtProgress1 = GetUIObjectByIndex<UITextMeshPro>(43);
		txtNum011 = GetUIObjectByIndex<UITextMeshPro>(44);
		txtTitle1 = GetUIObjectByIndex<UITextMeshPro>(45);
		txtName1 = GetUIObjectByIndex<UITextMeshPro>(46);
		imgIcon2 = GetUIObjectByIndex<Image>(47);
		imgRingFill012 = GetUIObjectByIndex<Image>(48);
		txtProgress2 = GetUIObjectByIndex<UITextMeshPro>(49);
		txtNum012 = GetUIObjectByIndex<UITextMeshPro>(50);
		txtTitle2 = GetUIObjectByIndex<UITextMeshPro>(51);
		txtName2 = GetUIObjectByIndex<UITextMeshPro>(52);
		imgIcon3 = GetUIObjectByIndex<Image>(53);
		imgRingFill013 = GetUIObjectByIndex<Image>(54);
		txtProgress3 = GetUIObjectByIndex<UITextMeshPro>(55);
		txtNum013 = GetUIObjectByIndex<UITextMeshPro>(56);
		txtTitle3 = GetUIObjectByIndex<UITextMeshPro>(57);
		txtName3 = GetUIObjectByIndex<UITextMeshPro>(58);
		transRightShow = GetUIObjectByIndex<Transform>(59);
	}
}
