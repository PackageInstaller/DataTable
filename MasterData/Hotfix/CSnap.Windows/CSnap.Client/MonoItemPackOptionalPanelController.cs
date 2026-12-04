using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemPackOptionalPanelController : UIMonoBase
{
	public UIButton btnBg;

	public Transform transResource;

	public Image imgQualityLine;

	public GameObject goGrpBox;

	public RawImage rawimgRawimgBox;

	public Transform contentRefreshTime;

	public Image imgTimeTag;

	public UITextMeshPro txtRefreshTime;

	public GameObject goNum;

	public UITextMeshPro txtOwner;

	public UITextMeshPro txtNumber;

	public UITextMeshPro txtTitle;

	public UIButton btnClose;

	public UITextMeshPro txtItemDes;

	public UISelectScrollView scrollItem;

	public GameObject goBtn;

	public UIButton btnUse;

	public UITextMeshPro txtEnter;

	public RawImage rawimgDeco;

	public Image imgDot1;

	public Image imgDot2;

	public Image imgDot3;

	public Image imgDot4;

	public Image imgIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBg = GetUIObjectByIndex<UIButton>(0);
		transResource = GetUIObjectByIndex<Transform>(1);
		imgQualityLine = GetUIObjectByIndex<Image>(5);
		goGrpBox = GetUIObjectByIndex<Transform>(6).gameObject;
		rawimgRawimgBox = GetUIObjectByIndex<RawImage>(7);
		contentRefreshTime = GetUIObjectByIndex<Transform>(8);
		imgTimeTag = GetUIObjectByIndex<Image>(9);
		txtRefreshTime = GetUIObjectByIndex<UITextMeshPro>(10);
		goNum = GetUIObjectByIndex<Transform>(11).gameObject;
		txtOwner = GetUIObjectByIndex<UITextMeshPro>(12);
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(13);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(14);
		btnClose = GetUIObjectByIndex<UIButton>(15);
		txtItemDes = GetUIObjectByIndex<UITextMeshPro>(16);
		scrollItem = GetUIObjectByIndex<UISelectScrollView>(17);
		goBtn = GetUIObjectByIndex<Transform>(18).gameObject;
		btnUse = GetUIObjectByIndex<UIButton>(19);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(20);
		rawimgDeco = GetUIObjectByIndex<RawImage>(21);
		imgDot1 = GetUIObjectByIndex<Image>(22);
		imgDot2 = GetUIObjectByIndex<Image>(23);
		imgDot3 = GetUIObjectByIndex<Image>(24);
		imgDot4 = GetUIObjectByIndex<Image>(25);
		imgIcon = GetUIObjectByIndex<Image>(26);
	}
}
