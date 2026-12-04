using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreGrowthFundView : UIMonoBase
{
	public Image imgTitleBg;

	public UITextMeshPro txtMainTitle;

	public Image imgDiamond;

	public UIButton btnInfo;

	public UITextMeshPro txtInfoDesc;

	public UITextMeshPro txtFundRate;

	public UITextMeshPro txtSubTitle;

	public UIButton btnBuy;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtDiscount;

	public UIButton btnGetAll;

	public UIScrollView scrollLevelReward;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgTitleBg = GetUIObjectByIndex<Image>(0);
		txtMainTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		imgDiamond = GetUIObjectByIndex<Image>(2);
		btnInfo = GetUIObjectByIndex<UIButton>(3);
		txtInfoDesc = GetUIObjectByIndex<UITextMeshPro>(4);
		txtFundRate = GetUIObjectByIndex<UITextMeshPro>(5);
		txtSubTitle = GetUIObjectByIndex<UITextMeshPro>(6);
		btnBuy = GetUIObjectByIndex<UIButton>(7);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(8);
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(9);
		btnGetAll = GetUIObjectByIndex<UIButton>(10);
		scrollLevelReward = GetUIObjectByIndex<UIScrollView>(11);
	}
}
