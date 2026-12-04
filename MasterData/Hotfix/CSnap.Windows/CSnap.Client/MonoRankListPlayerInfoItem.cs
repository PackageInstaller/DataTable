using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRankListPlayerInfoItem : UIMonoBase
{
	public Transform Root;

	public GameObject goMaskIon;

	public Transform transFriendListCard;

	public Image imgBg;

	public GameObject goIndexImg;

	public Image imgImgDec1;

	public Image imgImgDec2;

	public Image imgIndexTopBg;

	public Image imgIndex;

	public GameObject goIndexBg;

	public Image imgIndexBg;

	public UITextMeshPro txtIndex;

	public UITextMeshPro txtIndexEmpty;

	public Image imgScoreBg;

	public TextMeshProUGUI txtScoreNum;

	public TextMeshProUGUI txtScrollEmpty;

	public Transform UserHeadItemView;

	public Transform ComUserNameItem;

	public Transform ComUserTitleItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		goMaskIon = GetUIObjectByIndex<Transform>(1).gameObject;
		transFriendListCard = GetUIObjectByIndex<Transform>(2);
		imgBg = GetUIObjectByIndex<Image>(3);
		goIndexImg = GetUIObjectByIndex<Transform>(4).gameObject;
		imgImgDec1 = GetUIObjectByIndex<Image>(5);
		imgImgDec2 = GetUIObjectByIndex<Image>(6);
		imgIndexTopBg = GetUIObjectByIndex<Image>(7);
		imgIndex = GetUIObjectByIndex<Image>(8);
		goIndexBg = GetUIObjectByIndex<Transform>(9).gameObject;
		imgIndexBg = GetUIObjectByIndex<Image>(10);
		txtIndex = GetUIObjectByIndex<UITextMeshPro>(11);
		txtIndexEmpty = GetUIObjectByIndex<UITextMeshPro>(12);
		imgScoreBg = GetUIObjectByIndex<Image>(13);
		txtScoreNum = GetUIObjectByIndex<TextMeshProUGUI>(14);
		txtScrollEmpty = GetUIObjectByIndex<TextMeshProUGUI>(15);
		UserHeadItemView = GetUIObjectByIndex<Transform>(16);
		ComUserNameItem = GetUIObjectByIndex<Transform>(17);
		ComUserTitleItem = GetUIObjectByIndex<Transform>(21);
	}
}
