using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemBoxTimeDetailsPanelController : UIMonoBase
{
	public Image imgGaussianBlur;

	public UIButton btnBg;

	public Animation animationGrpBg;

	public RawImage rawimgIconBox;

	public UITextMeshPro txtBoxName;

	public UITextMeshPro txtBoxDes;

	public UIScrollView scrollRewardList;

	public GameObject goGrpLock;

	public UITextMeshPro txtTime;

	public GameObject goGrpOpen;

	public UITextMeshPro txtOpen;

	public Slider sliderOpening;

	public GameObject goBuy;

	public UIButton btnBuy;

	public UITextMeshPro txtEnter;

	public Image imgIcon;

	public Transform transItemConsume;

	public GameObject goDel;

	public UIButton btnDel;

	public GameObject goStart;

	public UIButton btnStart;

	public UIButton btnClose;

	public GameObject goTemp;

	public UITextMeshPro txtTempNum;

	public Transform transCarouselIndicatorItem;

	public UIButton btnLeft;

	public UIButton btnRight;

	public Transform transResource;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgGaussianBlur = GetUIObjectByIndex<Image>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		animationGrpBg = GetUIObjectByIndex<Animation>(2);
		rawimgIconBox = GetUIObjectByIndex<RawImage>(3);
		txtBoxName = GetUIObjectByIndex<UITextMeshPro>(4);
		txtBoxDes = GetUIObjectByIndex<UITextMeshPro>(5);
		scrollRewardList = GetUIObjectByIndex<UIScrollView>(6);
		goGrpLock = GetUIObjectByIndex<Transform>(7).gameObject;
		txtTime = GetUIObjectByIndex<UITextMeshPro>(8);
		goGrpOpen = GetUIObjectByIndex<Transform>(9).gameObject;
		txtOpen = GetUIObjectByIndex<UITextMeshPro>(10);
		sliderOpening = GetUIObjectByIndex<Slider>(11);
		goBuy = GetUIObjectByIndex<Transform>(12).gameObject;
		btnBuy = GetUIObjectByIndex<UIButton>(13);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(14);
		imgIcon = GetUIObjectByIndex<Image>(15);
		transItemConsume = GetUIObjectByIndex<Transform>(16);
		goDel = GetUIObjectByIndex<Transform>(20).gameObject;
		btnDel = GetUIObjectByIndex<UIButton>(21);
		goStart = GetUIObjectByIndex<Transform>(22).gameObject;
		btnStart = GetUIObjectByIndex<UIButton>(23);
		btnClose = GetUIObjectByIndex<UIButton>(24);
		goTemp = GetUIObjectByIndex<Transform>(25).gameObject;
		txtTempNum = GetUIObjectByIndex<UITextMeshPro>(26);
		transCarouselIndicatorItem = GetUIObjectByIndex<Transform>(27);
		btnLeft = GetUIObjectByIndex<UIButton>(30);
		btnRight = GetUIObjectByIndex<UIButton>(31);
		transResource = GetUIObjectByIndex<Transform>(32);
	}
}
