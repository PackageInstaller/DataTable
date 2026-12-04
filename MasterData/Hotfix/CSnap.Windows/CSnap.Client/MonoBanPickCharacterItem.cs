using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBanPickCharacterItem : UIMonoBase
{
	public Image imgIcon;

	public GameObject goUnlock;

	public GameObject goLock;

	public GameObject goAmount;

	public UITextMeshPro txtTeammateSelectAmount;

	public GameObject goSelect;

	public GameObject goTrial;

	public UITextMeshPro txtName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		goUnlock = GetUIObjectByIndex<Transform>(1).gameObject;
		goLock = GetUIObjectByIndex<Transform>(2).gameObject;
		goAmount = GetUIObjectByIndex<Transform>(3).gameObject;
		txtTeammateSelectAmount = GetUIObjectByIndex<UITextMeshPro>(4);
		goSelect = GetUIObjectByIndex<Transform>(5).gameObject;
		goTrial = GetUIObjectByIndex<Transform>(6).gameObject;
		txtName = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
