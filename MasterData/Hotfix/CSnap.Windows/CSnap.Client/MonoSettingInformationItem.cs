using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSettingInformationItem : UIMonoBase
{
	public Transform transGroupTitle;

	public UITextMeshPro txtSettingName;

	public Transform transContent;

	public Image imgName;

	public UITextMeshPro txtName;

	public UIButton btnTip;

	public UIDropDown dropdownType;

	public UIButton btnGo;

	public UITextMeshPro txtBtn;

	public Image imgRedPoint;

	public Transform transComFrmRedDotItem;

	public Transform transSliderGroup;

	public Transform slider;

	public Image imgSliderHandle;

	public UIButton btnResetSlider;

	public UITextMeshPro txtSliderNum;

	public Transform transAudioSliderGroup;

	public UIButton btnResetVolume;

	public Transform audioSlider;

	public Image imgAudioSliderHandle;

	public UIToggleEx toggleAudio;

	public UITextMeshPro txtAudioSliderNum;

	public Transform transToggleGroup;

	public UIButton btnResetToggle;

	public UIToggleEx toggleSwitchOff;

	public Transform txtNormal;

	public Transform txtOn;

	public UIToggleEx toggleSwitchOn;

	public UIToggleEx toggleSwitchTmp;

	public Transform transButtonGroup;

	public UIButton btnResetToggles;

	public UIButton btnFirst;

	public UIButton btnSecond;

	public UIButton btnThird;

	public UIButton btnFourth;

	public Transform transTxt;

	public UITextMeshPro txtContent;

	public UITextMeshPro txtEnd;

	public Image imgEnd;

	public GameObject goDisPreset;

	public Transform transGroupLine;

	public Transform transVideo;

	public Image imgVideo;

	public UITextMeshPro txtVideotitle;

	public UITextMeshPro txtVideodescribe;

	public Transform buttonVideo;

	public Transform transHorizontal;

	public Transform transBackup;

	public Transform transCommunityJump;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transGroupTitle = GetUIObjectByIndex<Transform>(0);
		txtSettingName = GetUIObjectByIndex<UITextMeshPro>(1);
		transContent = GetUIObjectByIndex<Transform>(2);
		imgName = GetUIObjectByIndex<Image>(3);
		txtName = GetUIObjectByIndex<UITextMeshPro>(4);
		btnTip = GetUIObjectByIndex<UIButton>(5);
		dropdownType = GetUIObjectByIndex<UIDropDown>(6);
		btnGo = GetUIObjectByIndex<UIButton>(7);
		txtBtn = GetUIObjectByIndex<UITextMeshPro>(8);
		imgRedPoint = GetUIObjectByIndex<Image>(9);
		transComFrmRedDotItem = GetUIObjectByIndex<Transform>(10);
		transSliderGroup = GetUIObjectByIndex<Transform>(11);
		slider = GetUIObjectByIndex<Transform>(12);
		imgSliderHandle = GetUIObjectByIndex<Image>(13);
		btnResetSlider = GetUIObjectByIndex<UIButton>(14);
		txtSliderNum = GetUIObjectByIndex<UITextMeshPro>(15);
		transAudioSliderGroup = GetUIObjectByIndex<Transform>(16);
		btnResetVolume = GetUIObjectByIndex<UIButton>(17);
		audioSlider = GetUIObjectByIndex<Transform>(18);
		imgAudioSliderHandle = GetUIObjectByIndex<Image>(19);
		toggleAudio = GetUIObjectByIndex<UIToggleEx>(20);
		txtAudioSliderNum = GetUIObjectByIndex<UITextMeshPro>(21);
		transToggleGroup = GetUIObjectByIndex<Transform>(22);
		btnResetToggle = GetUIObjectByIndex<UIButton>(23);
		toggleSwitchOff = GetUIObjectByIndex<UIToggleEx>(24);
		txtNormal = UIMonoBase.FindUIObjectPath<Transform>(transform, "#trans_content/groupControl/#trans_toggleGroup/#toggle_switchOff/groupNormal/#txtNormal");
		txtOn = UIMonoBase.FindUIObjectPath<Transform>(transform, "#trans_content/groupControl/#trans_toggleGroup/#toggle_switchOff/groupOn/#txtOn");
		toggleSwitchOn = GetUIObjectByIndex<UIToggleEx>(25);
		toggleSwitchTmp = GetUIObjectByIndex<UIToggleEx>(26);
		transButtonGroup = GetUIObjectByIndex<Transform>(27);
		btnResetToggles = GetUIObjectByIndex<UIButton>(28);
		btnFirst = GetUIObjectByIndex<UIButton>(29);
		btnSecond = GetUIObjectByIndex<UIButton>(32);
		btnThird = GetUIObjectByIndex<UIButton>(33);
		btnFourth = GetUIObjectByIndex<UIButton>(34);
		transTxt = GetUIObjectByIndex<Transform>(35);
		txtContent = GetUIObjectByIndex<UITextMeshPro>(36);
		txtEnd = GetUIObjectByIndex<UITextMeshPro>(37);
		imgEnd = GetUIObjectByIndex<Image>(38);
		goDisPreset = GetUIObjectByIndex<Transform>(39).gameObject;
		transGroupLine = GetUIObjectByIndex<Transform>(40);
		transVideo = GetUIObjectByIndex<Transform>(41);
		imgVideo = GetUIObjectByIndex<Image>(42);
		txtVideotitle = GetUIObjectByIndex<UITextMeshPro>(43);
		txtVideodescribe = GetUIObjectByIndex<UITextMeshPro>(44);
		buttonVideo = GetUIObjectByIndex<Transform>(45);
		transHorizontal = GetUIObjectByIndex<Transform>(46);
		transBackup = GetUIObjectByIndex<Transform>(47);
		transCommunityJump = GetUIObjectByIndex<Transform>(48);
	}
}
