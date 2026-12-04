using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsStrategyUpgradeWindowController : UIMonoBase
{
	public UIButton btnCloseItemTips;

	public ComTitleBar ComTitleBar;

	public Transform transRoleDetailsStrategyInfoItem;

	public UIButton btnSwitch;

	public Transform Root;

	public RawImage rawimgRoleIcon;

	public UITextMeshPro txtName;

	public GameObject goRewardHint;

	public UITextMeshPro txtRewardHint;

	public UITextMeshPro txtRewardHintCount;

	public Image imgRewardHintIcon;

	public GameObject goGradeList;

	public UISelectScrollView scrollGradeList;

	public GameObject goBottom;

	public Transform transGradeInfo;

	public GameObject go3dGradeInfo;

	public Transform transProgress;

	public GameObject goProgress;

	public Image imgProgressBg;

	public Image imgAddExp;

	public Image imgCurExp;

	public Image imgAddGradeExp;

	public Image imgMaxGradeExp;

	public GameObject goProgressLv;

	public UITextMeshPro txtAddExp;

	public UITextMeshPro txtCurExp;

	public UITextMeshPro txtTarExp;

	public Image imgIcon;

	public UITextMeshPro txtLv;

	public Transform transRoleDetailsStrategyProgressItem;

	public GameObject goRewardList;

	public UISelectScrollView scrollRewardList;

	public UIButton btnArrow;

	public GameObject goUpBtn;

	public UIButton btnUpFavorable;

	public UITextMeshPro txtEnterGrade;

	public GameObject goComFrmRedDotItem;

	public UIButton btnUpFavorableNone;

	public UITextMeshPro txtEnter;

	public GameObject goItemTipsPos;

	public GameObject goRoleList;

	public UIButton btnCloseRoleList;

	public UISelectScrollView scrollRoleList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnCloseItemTips = GetUIObjectByIndex<UIButton>(0);
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(1);
		transRoleDetailsStrategyInfoItem = GetUIObjectByIndex<Transform>(12);
		btnSwitch = GetUIObjectByIndex<UIButton>(52);
		Root = GetUIObjectByIndex<Transform>(53);
		rawimgRoleIcon = GetUIObjectByIndex<RawImage>(54);
		txtName = GetUIObjectByIndex<UITextMeshPro>(55);
		goRewardHint = GetUIObjectByIndex<Transform>(56).gameObject;
		txtRewardHint = GetUIObjectByIndex<UITextMeshPro>(57);
		txtRewardHintCount = GetUIObjectByIndex<UITextMeshPro>(58);
		imgRewardHintIcon = GetUIObjectByIndex<Image>(59);
		goGradeList = GetUIObjectByIndex<Transform>(60).gameObject;
		scrollGradeList = GetUIObjectByIndex<UISelectScrollView>(61);
		goBottom = GetUIObjectByIndex<Transform>(62).gameObject;
		transGradeInfo = GetUIObjectByIndex<Transform>(63);
		go3dGradeInfo = GetUIObjectByIndex<Transform>(64).gameObject;
		transProgress = GetUIObjectByIndex<Transform>(65);
		goProgress = GetUIObjectByIndex<Transform>(66).gameObject;
		imgProgressBg = GetUIObjectByIndex<Image>(67);
		imgAddExp = GetUIObjectByIndex<Image>(68);
		imgCurExp = GetUIObjectByIndex<Image>(69);
		imgAddGradeExp = GetUIObjectByIndex<Image>(70);
		imgMaxGradeExp = GetUIObjectByIndex<Image>(71);
		goProgressLv = GetUIObjectByIndex<Transform>(72).gameObject;
		txtAddExp = GetUIObjectByIndex<UITextMeshPro>(73);
		txtCurExp = GetUIObjectByIndex<UITextMeshPro>(74);
		txtTarExp = GetUIObjectByIndex<UITextMeshPro>(75);
		imgIcon = GetUIObjectByIndex<Image>(76);
		txtLv = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/#go_Bottom/#trans_GradeInfo/#go_3dGradeInfo/grp_Lv/#txt_Lv");
		transRoleDetailsStrategyProgressItem = GetUIObjectByIndex<Transform>(77);
		goRewardList = GetUIObjectByIndex<Transform>(78).gameObject;
		scrollRewardList = UIMonoBase.FindUIObjectPath<UISelectScrollView>(transform, "Root/#go_Bottom/#trans_RoleDetailsStrategyProgressItem/#go_RewardList/#scroll_RewardList");
		btnArrow = GetUIObjectByIndex<UIButton>(79);
		goUpBtn = GetUIObjectByIndex<Transform>(80).gameObject;
		btnUpFavorable = GetUIObjectByIndex<UIButton>(81);
		txtEnterGrade = GetUIObjectByIndex<UITextMeshPro>(82);
		goComFrmRedDotItem = GetUIObjectByIndex<Transform>(83).gameObject;
		btnUpFavorableNone = GetUIObjectByIndex<UIButton>(84);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(85);
		goItemTipsPos = GetUIObjectByIndex<Transform>(86).gameObject;
		goRoleList = GetUIObjectByIndex<Transform>(87).gameObject;
		btnCloseRoleList = GetUIObjectByIndex<UIButton>(88);
		scrollRoleList = GetUIObjectByIndex<UISelectScrollView>(89);
	}
}
