using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSettingBaseLayoutPanelController : UIMonoBase
{
	public Transform transArrow;

	public Transform transStopAutoRun;

	public Button btnButton;

	public Slider sliderTime;

	public UITextMeshPro txtTime;

	public Animation animationUiFxBtnLight;

	public Transform recttransImage;

	public Animation animationFxBtnLight;

	public Image imgInteractiveIcon;

	public UITextMeshPro txtInteractiveName;

	public Transform imgHpBg;

	public Image imgHpLastHit;

	public Image imgHpTemp;

	public Image imgHpCurrent;

	public Slider sliderHpeffct;

	public Transform transFxLight;

	public Transform imgArmorBg;

	public Image imgArmorLastHit;

	public Image imgArmorValue;

	public Slider sliderArmoreffect;

	public Transform transCanvasgroup;

	public Animation animationHeadhp;

	public Slider sliderHpDelay;

	public Slider sliderHpTrue;

	public Animation animationArmor;

	public Slider sliderArmorDelay;

	public Slider sliderArmorTrue;

	public Button btnSwitchAutoFire;

	public Image imgIcon;

	public Image imgChange;

	public UITextMeshPro txtName;

	public ScrollRect scrollView;

	public UIList listMission;

	public UIList listPrompt;

	public Transform transView;

	public Image imgPoiLight;

	public Transform transMask;

	public Transform transFrame;

	public Transform transBg;

	public Transform transContainer;

	public Transform transElementContainer;

	public Button btnRadar;

	public Button btnSetUp;

	public Button btnSpeech;

	public Button btnAudioFrequency;

	public Button btnBackpack;

	public Transform SliderBD;

	public Image imgSliderBD;

	public Transform panelRotaitionBD;

	public UITextMeshPro txtLevel;

	public Slider sliderLevel;

	public UIList listModule;

	public UIList listModuleR;

	public Transform contentLayout;

	public Button btnMainL;

	public Image imgIconL;

	public UITextMeshPro txtBDNameL;

	public Button btnMainR;

	public Image imgIconR;

	public UITextMeshPro txtBDNameR;

	public UITextMeshPro txtExpendNum;

	public Image imgExpend;

	public Button btnBackpackGray;

	public Slider sliderProgress;

	public UITextMeshPro txtProgressPlayer;

	public Transform contentBossLogo;

	public Transform contentEliteMonsterLogo;

	public Transform contentBDLogo;

	public UIList listOneself;

	public UIList listFriend;

	public UIList listEnemy;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transArrow = GetUIObjectByIndex<Transform>(0);
		transStopAutoRun = GetUIObjectByIndex<Transform>(1);
		btnButton = GetUIObjectByIndex<Button>(2);
		sliderTime = GetUIObjectByIndex<Slider>(3);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(4);
		animationUiFxBtnLight = GetUIObjectByIndex<Animation>(5);
		recttransImage = GetUIObjectByIndex<Transform>(6);
		animationFxBtnLight = GetUIObjectByIndex<Animation>(7);
		imgInteractiveIcon = GetUIObjectByIndex<Image>(8);
		txtInteractiveName = GetUIObjectByIndex<UITextMeshPro>(9);
		imgHpBg = GetUIObjectByIndex<Transform>(10);
		imgHpLastHit = GetUIObjectByIndex<Image>(11);
		imgHpTemp = GetUIObjectByIndex<Image>(12);
		imgHpCurrent = GetUIObjectByIndex<Image>(13);
		sliderHpeffct = GetUIObjectByIndex<Slider>(14);
		transFxLight = GetUIObjectByIndex<Transform>(15);
		imgArmorBg = GetUIObjectByIndex<Transform>(16);
		imgArmorLastHit = GetUIObjectByIndex<Image>(17);
		imgArmorValue = GetUIObjectByIndex<Image>(18);
		sliderArmoreffect = GetUIObjectByIndex<Slider>(19);
		transCanvasgroup = GetUIObjectByIndex<Transform>(20);
		animationHeadhp = GetUIObjectByIndex<Animation>(21);
		sliderHpDelay = GetUIObjectByIndex<Slider>(22);
		sliderHpTrue = GetUIObjectByIndex<Slider>(23);
		animationArmor = GetUIObjectByIndex<Animation>(24);
		sliderArmorDelay = GetUIObjectByIndex<Slider>(25);
		sliderArmorTrue = GetUIObjectByIndex<Slider>(26);
		btnSwitchAutoFire = GetUIObjectByIndex<Button>(27);
		imgIcon = GetUIObjectByIndex<Image>(28);
		imgChange = GetUIObjectByIndex<Image>(29);
		txtName = GetUIObjectByIndex<UITextMeshPro>(30);
		scrollView = GetUIObjectByIndex<ScrollRect>(31);
		listMission = GetUIObjectByIndex<UIList>(32);
		listPrompt = GetUIObjectByIndex<UIList>(33);
		transView = GetUIObjectByIndex<Transform>(34);
		imgPoiLight = GetUIObjectByIndex<Image>(35);
		transMask = GetUIObjectByIndex<Transform>(36);
		transFrame = GetUIObjectByIndex<Transform>(37);
		transBg = GetUIObjectByIndex<Transform>(38);
		transContainer = GetUIObjectByIndex<Transform>(39);
		transElementContainer = GetUIObjectByIndex<Transform>(40);
		btnRadar = GetUIObjectByIndex<Button>(41);
		btnSetUp = GetUIObjectByIndex<Button>(42);
		btnSpeech = GetUIObjectByIndex<Button>(43);
		btnAudioFrequency = GetUIObjectByIndex<Button>(44);
		btnBackpack = GetUIObjectByIndex<Button>(45);
		SliderBD = GetUIObjectByIndex<Transform>(46);
		imgSliderBD = GetUIObjectByIndex<Image>(47);
		panelRotaitionBD = GetUIObjectByIndex<Transform>(48);
		txtLevel = GetUIObjectByIndex<UITextMeshPro>(49);
		sliderLevel = GetUIObjectByIndex<Slider>(50);
		listModule = GetUIObjectByIndex<UIList>(51);
		listModuleR = GetUIObjectByIndex<UIList>(52);
		contentLayout = GetUIObjectByIndex<Transform>(53);
		btnMainL = GetUIObjectByIndex<Button>(54);
		imgIconL = GetUIObjectByIndex<Image>(55);
		txtBDNameL = GetUIObjectByIndex<UITextMeshPro>(56);
		btnMainR = GetUIObjectByIndex<Button>(57);
		imgIconR = GetUIObjectByIndex<Image>(58);
		txtBDNameR = GetUIObjectByIndex<UITextMeshPro>(59);
		txtExpendNum = GetUIObjectByIndex<UITextMeshPro>(60);
		imgExpend = GetUIObjectByIndex<Image>(61);
		btnBackpackGray = GetUIObjectByIndex<Button>(62);
		sliderProgress = GetUIObjectByIndex<Slider>(63);
		txtProgressPlayer = GetUIObjectByIndex<UITextMeshPro>(64);
		contentBossLogo = GetUIObjectByIndex<Transform>(65);
		contentEliteMonsterLogo = GetUIObjectByIndex<Transform>(66);
		contentBDLogo = GetUIObjectByIndex<Transform>(67);
		listOneself = GetUIObjectByIndex<UIList>(68);
		listFriend = GetUIObjectByIndex<UIList>(69);
		listEnemy = GetUIObjectByIndex<UIList>(70);
	}
}
