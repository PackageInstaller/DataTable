using UnityEngine;
using UnityEngine.EventSystems;

public class KittyCafeStaffUIDragHelper : DragHelper
{
	public DCHNFNJEBDN onMouseClick;

	public new static KittyCafeStaffUIDragHelper GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		KittyCafeStaffUIDragHelper kittyCafeStaffUIDragHelper = PJIBLJBPEAO.GetComponent<KittyCafeStaffUIDragHelper>();
		if (kittyCafeStaffUIDragHelper == null)
		{
			kittyCafeStaffUIDragHelper = PJIBLJBPEAO.AddComponent<KittyCafeStaffUIDragHelper>();
		}
		return kittyCafeStaffUIDragHelper;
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
