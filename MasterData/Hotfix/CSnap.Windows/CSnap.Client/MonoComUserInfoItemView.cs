using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComUserInfoItemView : UIMonoBase
{
	public Transform transUserCard;

	public Transform UserHeadItemView;

	public Transform ComUserNameItemHLayout;

	public Transform ComUserTitleItem;

	public UITextMeshPro txtUseruid;

	public UIButton btnCopyuid;

	public GameObject goExp;

	public Slider sliderExp;

	public UITextMeshPro txtExp;

	public UITextMeshPro txtSignature;

	public UITextMeshPro txtSignatureEmpty;

	public override void RegisterUI()
	{
		base.RegisterUI();
		transUserCard = GetUIObjectByIndex<Transform>(0);
		UserHeadItemView = GetUIObjectByIndex<Transform>(1);
		ComUserNameItemHLayout = GetUIObjectByIndex<Transform>(2);
		ComUserTitleItem = GetUIObjectByIndex<Transform>(5);
		txtUseruid = GetUIObjectByIndex<UITextMeshPro>(9);
		btnCopyuid = GetUIObjectByIndex<UIButton>(10);
		goExp = GetUIObjectByIndex<Transform>(11).gameObject;
		sliderExp = GetUIObjectByIndex<Slider>(12);
		txtExp = GetUIObjectByIndex<UITextMeshPro>(13);
		txtSignature = GetUIObjectByIndex<UITextMeshPro>(14);
		txtSignatureEmpty = GetUIObjectByIndex<UITextMeshPro>(15);
	}
}
