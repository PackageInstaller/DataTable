using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoChoosePoiLevelPanelController : UIMonoBase
{
	public Transform contentLayout;

	public Transform templateMaplevel;

	public Toggle toggleMaplevel;

	public Transform contentEmpty;

	public RawImage rawimgMapEmpty;

	public Transform contentTagSelect;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtAddress;

	public Transform contentTagNormal;

	public Transform contentTagEmpty;

	public Button btnReturn;

	public UITextMeshPro txtTitle;

	public Transform contentRight;

	public RawImage rawimgBg;

	public GameObject goTag;

	public UITextMeshPro txtName;

	public Transform contentModel;

	public GameObject goModel1;

	public Image imgModel1;

	public UITextMeshPro txtModel1;

	public GameObject goModel2;

	public Image imgModel2;

	public UITextMeshPro txtModel2;

	public GameObject goModel3;

	public Image imgModel3;

	public UITextMeshPro txtModel3;

	public Transform groupEnvir;

	public Image imgEnvirIcon;

	public UIScrollView scrollEnemy;

	public UIScrollView scrollDrops;

	public UITextMeshPro txtConfirmGray;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		contentLayout = GetUIObjectByIndex<Transform>(0);
		templateMaplevel = GetUIObjectByIndex<Transform>(1);
		toggleMaplevel = GetUIObjectByIndex<Toggle>(2);
		contentEmpty = GetUIObjectByIndex<Transform>(3);
		rawimgMapEmpty = GetUIObjectByIndex<RawImage>(4);
		contentTagSelect = GetUIObjectByIndex<Transform>(5);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(6);
		txtAddress = GetUIObjectByIndex<UITextMeshPro>(7);
		contentTagNormal = GetUIObjectByIndex<Transform>(8);
		contentTagEmpty = GetUIObjectByIndex<Transform>(9);
		btnReturn = GetUIObjectByIndex<Button>(10);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(11);
		contentRight = GetUIObjectByIndex<Transform>(12);
		rawimgBg = GetUIObjectByIndex<RawImage>(13);
		goTag = GetUIObjectByIndex<Transform>(14).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(15);
		contentModel = GetUIObjectByIndex<Transform>(16);
		goModel1 = GetUIObjectByIndex<Transform>(17).gameObject;
		imgModel1 = GetUIObjectByIndex<Image>(18);
		txtModel1 = GetUIObjectByIndex<UITextMeshPro>(19);
		goModel2 = GetUIObjectByIndex<Transform>(20).gameObject;
		imgModel2 = GetUIObjectByIndex<Image>(21);
		txtModel2 = GetUIObjectByIndex<UITextMeshPro>(22);
		goModel3 = GetUIObjectByIndex<Transform>(23).gameObject;
		imgModel3 = GetUIObjectByIndex<Image>(24);
		txtModel3 = GetUIObjectByIndex<UITextMeshPro>(25);
		groupEnvir = GetUIObjectByIndex<Transform>(26);
		imgEnvirIcon = GetUIObjectByIndex<Image>(27);
		scrollEnemy = GetUIObjectByIndex<UIScrollView>(28);
		scrollDrops = GetUIObjectByIndex<UIScrollView>(29);
		txtConfirmGray = GetUIObjectByIndex<UITextMeshPro>(30);
		btnConfirm = GetUIObjectByIndex<UIButton>(31);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(32);
	}
}
