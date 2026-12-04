using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoWeaponVariantReplaceWindowController : UIMonoBase
{
	public GameObject goGaussianBlur;

	public Button btnCancel;

	public Button btnConfirm;

	public GameObject goSkinColorBaseItem;

	public Transform skinvariant;

	public UISelectScrollView scrollVariant;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goGaussianBlur = GetUIObjectByIndex<Transform>(0).gameObject;
		btnCancel = GetUIObjectByIndex<Button>(1);
		btnConfirm = GetUIObjectByIndex<Button>(2);
		goSkinColorBaseItem = GetUIObjectByIndex<Transform>(3).gameObject;
		skinvariant = GetUIObjectByIndex<Transform>(8);
		scrollVariant = GetUIObjectByIndex<UISelectScrollView>(9);
	}
}
