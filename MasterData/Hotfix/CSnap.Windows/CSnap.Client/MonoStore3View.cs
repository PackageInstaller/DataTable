using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStore3View : UIMonoBase
{
	public UISelectScrollView scrollList;

	public Transform transSkinInfo;

	public UIButton btnGotoShow;

	public Image imgIcon;

	public UITextMeshPro txtSkinBeLong;

	public Image imgSkinQuality;

	public UITextMeshPro txtSkinName;

	public UITextMeshPro txtSkinDes;

	public UIButton btnBuy;

	public UITextMeshPro txtEnter;

	public Transform transComStorePriceItem;

	public GameObject goSellOut;

	public Transform AssetShowItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollList = GetUIObjectByIndex<UISelectScrollView>(0);
		transSkinInfo = GetUIObjectByIndex<Transform>(1);
		btnGotoShow = GetUIObjectByIndex<UIButton>(2);
		imgIcon = GetUIObjectByIndex<Image>(3);
		txtSkinBeLong = GetUIObjectByIndex<UITextMeshPro>(4);
		imgSkinQuality = GetUIObjectByIndex<Image>(5);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(6);
		txtSkinDes = GetUIObjectByIndex<UITextMeshPro>(7);
		btnBuy = GetUIObjectByIndex<UIButton>(8);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(9);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(10);
		goSellOut = GetUIObjectByIndex<Transform>(17).gameObject;
		AssetShowItem = GetUIObjectByIndex<Transform>(18);
	}
}
