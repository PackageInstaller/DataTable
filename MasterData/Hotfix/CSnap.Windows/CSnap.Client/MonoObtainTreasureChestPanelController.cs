using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoObtainTreasureChestPanelController : UIMonoBase
{
	public Transform content;

	public UIButton btnBg;

	public Transform transGrpIcon;

	public UITextMeshPro txtNumber;

	public Transform contentBox;

	public Transform imgBox;

	public RawImage rawimgBox2;

	public RawImage rawimgBox1;

	public RawImage rawimgBox3;

	public Transform transItemMove;

	public Animation animationTransFx;

	public Transform transRewardItem;

	public Transform transComItem;

	public UITextMeshPro txtResidue;

	public Transform transPiece;

	public GameObject goAvailable;

	public UITextMeshPro txtRank;

	public Transform transGrpExp;

	public UITextMeshPro txtExp;

	public Slider sliderExp;

	public Transform transImgFill;

	public Transform contentTop;

	public override void RegisterUI()
	{
		base.RegisterUI();
		content = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		transGrpIcon = GetUIObjectByIndex<Transform>(2);
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(3);
		contentBox = GetUIObjectByIndex<Transform>(4);
		imgBox = GetUIObjectByIndex<Transform>(5);
		rawimgBox2 = GetUIObjectByIndex<RawImage>(6);
		rawimgBox1 = GetUIObjectByIndex<RawImage>(7);
		rawimgBox3 = GetUIObjectByIndex<RawImage>(8);
		transItemMove = GetUIObjectByIndex<Transform>(9);
		animationTransFx = GetUIObjectByIndex<Animation>(10);
		transRewardItem = GetUIObjectByIndex<Transform>(11);
		transComItem = GetUIObjectByIndex<Transform>(12);
		txtResidue = GetUIObjectByIndex<UITextMeshPro>(29);
		transPiece = GetUIObjectByIndex<Transform>(30);
		goAvailable = GetUIObjectByIndex<Transform>(31).gameObject;
		txtRank = GetUIObjectByIndex<UITextMeshPro>(32);
		transGrpExp = GetUIObjectByIndex<Transform>(33);
		txtExp = GetUIObjectByIndex<UITextMeshPro>(34);
		sliderExp = GetUIObjectByIndex<Slider>(35);
		transImgFill = GetUIObjectByIndex<Transform>(36);
		contentTop = GetUIObjectByIndex<Transform>(37);
	}
}
