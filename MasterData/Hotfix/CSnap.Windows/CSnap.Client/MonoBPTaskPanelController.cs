using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBPTaskPanelController : UIMonoBase
{
	public Transform transComLeftBtnGrpItem;

	public UISelectScrollView scrollLeftTab;

	public GameObject goWeekExp;

	public UITextMeshPro txtWeekExp;

	public UITextMeshPro txtLv;

	public UITextMeshPro txtExpNum;

	public UIImageSlider sliderProgress;

	public UIButton btnBuyLv;

	public Image imgIcon;

	public GameObject goDeluxeBtn;

	public UIButton btnDeluxe;

	public UITextMeshPro txtDeluxeBtn;

	public Transform transProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public GameObject goReceiveBtn;

	public UIButton btnReceive;

	public UITextMeshPro txtEnter;

	public UIScrollView scrollRewardList;

	public UIButton btnReciveAll;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transComLeftBtnGrpItem = GetUIObjectByIndex<Transform>(0);
		scrollLeftTab = GetUIObjectByIndex<UISelectScrollView>(1);
		goWeekExp = GetUIObjectByIndex<Transform>(2).gameObject;
		txtWeekExp = GetUIObjectByIndex<UITextMeshPro>(3);
		txtLv = GetUIObjectByIndex<UITextMeshPro>(4);
		txtExpNum = GetUIObjectByIndex<UITextMeshPro>(5);
		sliderProgress = GetUIObjectByIndex<UIImageSlider>(6);
		btnBuyLv = GetUIObjectByIndex<UIButton>(7);
		imgIcon = GetUIObjectByIndex<Image>(8);
		goDeluxeBtn = GetUIObjectByIndex<Transform>(9).gameObject;
		btnDeluxe = GetUIObjectByIndex<UIButton>(10);
		txtDeluxeBtn = GetUIObjectByIndex<UITextMeshPro>(11);
		transProductDiscountItem = GetUIObjectByIndex<Transform>(12);
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(13);
		goReceiveBtn = GetUIObjectByIndex<Transform>(14).gameObject;
		btnReceive = GetUIObjectByIndex<UIButton>(15);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(16);
		scrollRewardList = GetUIObjectByIndex<UIScrollView>(17);
		btnReciveAll = GetUIObjectByIndex<UIButton>(18);
	}
}
