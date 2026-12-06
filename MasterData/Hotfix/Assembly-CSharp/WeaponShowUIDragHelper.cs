using UnityEngine;
using UnityEngine.EventSystems;

public class WeaponShowUIDragHelper : DragHelper
{
	public DCHNFNJEBDN onMouseClick;

	public new static WeaponShowUIDragHelper GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		WeaponShowUIDragHelper weaponShowUIDragHelper = PJIBLJBPEAO.GetComponent<WeaponShowUIDragHelper>();
		if (weaponShowUIDragHelper == null)
		{
			weaponShowUIDragHelper = PJIBLJBPEAO.AddComponent<WeaponShowUIDragHelper>();
		}
		return weaponShowUIDragHelper;
	}

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerClick(IKDKPBFGCLO);
		if (!IAILPILPLIJ && onMouseClick != null)
		{
			onMouseClick(IKDKPBFGCLO, IKDKPBFGCLO.position);
		}
	}
}
