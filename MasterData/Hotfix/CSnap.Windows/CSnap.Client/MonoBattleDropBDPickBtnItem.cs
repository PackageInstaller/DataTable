using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBattleDropBDPickBtnItem : UIMonoBase
{
	public Image imgBgQuality;

	public Image imgBgQuality2;

	public GameObject goRoleBDCardIconItem;

	public UITextMeshPro txtName;

	public Image imgRole;

	public UIButton btnDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBgQuality = GetUIObjectByIndex<Image>(0);
		imgBgQuality2 = GetUIObjectByIndex<Image>(1);
		goRoleBDCardIconItem = GetUIObjectByIndex<Transform>(2).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(7);
		imgRole = GetUIObjectByIndex<Image>(8);
		btnDesc = GetUIObjectByIndex<UIButton>(9);
	}
}
