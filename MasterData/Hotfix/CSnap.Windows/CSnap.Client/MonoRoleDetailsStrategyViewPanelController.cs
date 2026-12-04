using UnityEngine;

namespace CSnap.Client;

public class MonoRoleDetailsStrategyViewPanelController : UIMonoBase
{
	public Transform transRoleDetailsStrategyInfoItem;

	public GameObject goBtn;

	public GameObject goMaxFavorable;

	public GameObject goUpFavorable;

	public UIButton btnRewardShow;

	public UITextMeshPro txtRewardCondition;

	public Transform transComItem;

	public UIButton btnUpFavorable;

	public UITextMeshPro txtEnterGrade;

	public GameObject goComFrmRedDotItem;

	public GameObject goObtainRole;

	public GameObject goTrialCard;

	public Transform transObtainTxt;

	public UITextMeshPro txtExpiredTime;

	public GameObject goObtainImg;

	public UIButton btnGoShopByRole;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transRoleDetailsStrategyInfoItem = GetUIObjectByIndex<Transform>(0);
		goBtn = GetUIObjectByIndex<Transform>(30).gameObject;
		goMaxFavorable = GetUIObjectByIndex<Transform>(31).gameObject;
		goUpFavorable = GetUIObjectByIndex<Transform>(32).gameObject;
		btnRewardShow = GetUIObjectByIndex<UIButton>(33);
		txtRewardCondition = GetUIObjectByIndex<UITextMeshPro>(34);
		transComItem = GetUIObjectByIndex<Transform>(35);
		btnUpFavorable = GetUIObjectByIndex<UIButton>(50);
		txtEnterGrade = GetUIObjectByIndex<UITextMeshPro>(51);
		goComFrmRedDotItem = GetUIObjectByIndex<Transform>(52).gameObject;
		goObtainRole = GetUIObjectByIndex<Transform>(53).gameObject;
		goTrialCard = GetUIObjectByIndex<Transform>(54).gameObject;
		transObtainTxt = GetUIObjectByIndex<Transform>(55);
		txtExpiredTime = GetUIObjectByIndex<UITextMeshPro>(56);
		goObtainImg = GetUIObjectByIndex<Transform>(57).gameObject;
		btnGoShopByRole = GetUIObjectByIndex<UIButton>(58);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(59);
	}
}
