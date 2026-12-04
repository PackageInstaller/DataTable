using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLoadingPanelController : UIMonoBase
{
	public UIButton btnBg;

	public UIList_New listText;

	public UITextMeshPro txtSlider;

	public Slider sliderValue;

	public UITextMeshPro txtName;

	public UITextMeshPro txtMain;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		listText = GetUIObjectByIndex<UIList_New>(1);
		txtSlider = GetUIObjectByIndex<UITextMeshPro>(5);
		sliderValue = GetUIObjectByIndex<Slider>(6);
		txtName = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "grp_Content/grp_Left/grp_Title/#txt_Name");
		txtMain = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
