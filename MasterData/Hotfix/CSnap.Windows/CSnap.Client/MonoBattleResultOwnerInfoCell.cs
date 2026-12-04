using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleResultOwnerInfoCell : UIMonoBase
{
	public UIButton btnInfo;

	public UITextMeshPro txtTitle;

	public Transform transTips;

	public UITextMeshPro txtLv;

	public Transform contentReward;

	public UIScrollView scrollReward;

	public Transform contentSlider;

	public UITextMeshPro txtValue;

	public UITextMeshPro txtSliderValue;

	public UITextMeshPro txtSliderMax;

	public Slider sliderItem;

	public GameObject goRole;

	public UITextMeshPro txtRoleName;

	public Image imgRoleIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnInfo = GetUIObjectByIndex<UIButton>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		transTips = GetUIObjectByIndex<Transform>(2);
		txtLv = GetUIObjectByIndex<UITextMeshPro>(3);
		contentReward = GetUIObjectByIndex<Transform>(4);
		scrollReward = GetUIObjectByIndex<UIScrollView>(5);
		contentSlider = GetUIObjectByIndex<Transform>(6);
		txtValue = GetUIObjectByIndex<UITextMeshPro>(7);
		txtSliderValue = GetUIObjectByIndex<UITextMeshPro>(8);
		txtSliderMax = GetUIObjectByIndex<UITextMeshPro>(9);
		sliderItem = GetUIObjectByIndex<Slider>(10);
		goRole = GetUIObjectByIndex<Transform>(11).gameObject;
		txtRoleName = GetUIObjectByIndex<UITextMeshPro>(12);
		imgRoleIcon = GetUIObjectByIndex<Image>(13);
	}
}
