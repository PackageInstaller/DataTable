using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleLvPageListLargeItem : UIMonoBase
{
	public GameObject goSelected;

	public GameObject goHasSkillBDSelect;

	public GameObject goUnLock;

	public UITextMeshPro txtUnlockLv;

	public Image imgHasSkillBD;

	public GameObject goLock;

	public Image imgBg;

	public UITextMeshPro txtLvLock;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goSelected = GetUIObjectByIndex<Transform>(0).gameObject;
		goHasSkillBDSelect = GetUIObjectByIndex<Transform>(1).gameObject;
		goUnLock = GetUIObjectByIndex<Transform>(2).gameObject;
		txtUnlockLv = GetUIObjectByIndex<UITextMeshPro>(3);
		imgHasSkillBD = GetUIObjectByIndex<Image>(4);
		goLock = GetUIObjectByIndex<Transform>(5).gameObject;
		imgBg = GetUIObjectByIndex<Image>(6);
		txtLvLock = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
