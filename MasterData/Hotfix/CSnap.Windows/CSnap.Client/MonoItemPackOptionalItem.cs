using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoItemPackOptionalItem : UIMonoBase
{
	public GameObject goSelect;

	public Transform transComItem;

	public UITextMeshPro txtItemName;

	public UITextMeshPro txtItemNum;

	public Image imgComplete;

	public UIButton btnRemove;

	public UITextMeshPro txtSelectNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSelect = GetUIObjectByIndex<Transform>(0).gameObject;
		transComItem = GetUIObjectByIndex<Transform>(1);
		txtItemName = GetUIObjectByIndex<UITextMeshPro>(19);
		txtItemNum = GetUIObjectByIndex<UITextMeshPro>(20);
		imgComplete = GetUIObjectByIndex<Image>(21);
		btnRemove = GetUIObjectByIndex<UIButton>(22);
		txtSelectNum = GetUIObjectByIndex<UITextMeshPro>(23);
	}
}
