using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBossBDItem : UIMonoBase
{
	public UIButton btnBtnBossBDCard;

	public Transform animation;

	public Transform grpItem;

	public Image imgBDCard;

	public UITextMeshPro txtBDName;

	public UITextMeshPro txtBDDes;

	public UIButton btnRefresh;

	public Image imgIcon;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnBtnBossBDCard = GetUIObjectByIndex<UIButton>(0);
		animation = GetUIObjectByIndex<Transform>(1);
		grpItem = GetUIObjectByIndex<Transform>(2);
		imgBDCard = GetUIObjectByIndex<Image>(3);
		txtBDName = GetUIObjectByIndex<UITextMeshPro>(4);
		txtBDDes = GetUIObjectByIndex<UITextMeshPro>(5);
		btnRefresh = GetUIObjectByIndex<UIButton>(6);
		imgIcon = GetUIObjectByIndex<Image>(7);
	}
}
