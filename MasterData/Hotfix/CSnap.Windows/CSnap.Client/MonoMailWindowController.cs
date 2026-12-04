using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoMailWindowController : UIMonoBase
{
	public Transform transGaussianBlur;

	public Transform transMailList;

	public Transform transMailTab;

	public Transform togSystem;

	public Transform togTreasure;

	public UISelectScrollView scrollView;

	public Transform imgBgBottom;

	public UIButton btnOnekeyReceive;

	public UITextMeshPro txtEnter;

	public UIButton btnDeleteRead;

	public Transform imgMailContent;

	public Transform contentMailContentTitle;

	public UITextMeshPro txtMailTitle;

	public UITextMeshPro txtMailType;

	public UITextMeshPro txtMailTime;

	public Transform contentViewItem;

	public ScrollRect scrollViewText;

	public UITextMeshPro txtMail;

	public UIScrollView scrollViewItem;

	public Transform listItembox;

	public GameObject goPicture;

	public Image imgPic;

	public UIButton btnDelete;

	public UIButton btnReceive;

	public UIButton btnNavigate;

	public Transform contentEmptyRightList;

	public GameObject goEmpty;

	public ComTitleBar ComTitleBar;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transGaussianBlur = GetUIObjectByIndex<Transform>(0);
		transMailList = GetUIObjectByIndex<Transform>(1);
		transMailTab = GetUIObjectByIndex<Transform>(2);
		togSystem = GetUIObjectByIndex<Transform>(3);
		togTreasure = GetUIObjectByIndex<Transform>(4);
		scrollView = GetUIObjectByIndex<UISelectScrollView>(5);
		imgBgBottom = GetUIObjectByIndex<Transform>(6);
		btnOnekeyReceive = GetUIObjectByIndex<UIButton>(7);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(8);
		btnDeleteRead = GetUIObjectByIndex<UIButton>(9);
		imgMailContent = GetUIObjectByIndex<Transform>(10);
		contentMailContentTitle = GetUIObjectByIndex<Transform>(11);
		txtMailTitle = GetUIObjectByIndex<UITextMeshPro>(12);
		txtMailType = GetUIObjectByIndex<UITextMeshPro>(13);
		txtMailTime = GetUIObjectByIndex<UITextMeshPro>(14);
		contentViewItem = GetUIObjectByIndex<Transform>(15);
		scrollViewText = GetUIObjectByIndex<ScrollRect>(16);
		txtMail = GetUIObjectByIndex<UITextMeshPro>(17);
		scrollViewItem = GetUIObjectByIndex<UIScrollView>(18);
		listItembox = GetUIObjectByIndex<Transform>(19);
		goPicture = GetUIObjectByIndex<Transform>(20).gameObject;
		imgPic = GetUIObjectByIndex<Image>(21);
		btnDelete = GetUIObjectByIndex<UIButton>(22);
		btnReceive = GetUIObjectByIndex<UIButton>(23);
		btnNavigate = GetUIObjectByIndex<UIButton>(24);
		contentEmptyRightList = GetUIObjectByIndex<Transform>(25);
		goEmpty = GetUIObjectByIndex<Transform>(26).gameObject;
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(27);
	}
}
