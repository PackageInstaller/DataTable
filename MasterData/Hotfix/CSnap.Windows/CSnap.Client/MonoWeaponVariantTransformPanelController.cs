using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoWeaponVariantTransformPanelController : UIMonoBase
{
	public Button btnCancel;

	public Button btnConfirm;

	public Transform skinvariant;

	public UIScrollView scrollVariant;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnCancel = GetUIObjectByIndex<Button>(0);
		btnConfirm = GetUIObjectByIndex<Button>(1);
		skinvariant = GetUIObjectByIndex<Transform>(2);
		scrollVariant = GetUIObjectByIndex<UIScrollView>(3);
	}
}
