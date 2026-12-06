using UnityEngine;
using UnityEngine.EventSystems;

namespace UI._3DModel.CollectionRoom;

public class CollectionUIDragHelper : DragHelper
{
	public DCHNFNJEBDN onMouseClick;

	public override void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		base.OnPointerClick(IKDKPBFGCLO);
		if (!IAILPILPLIJ && onMouseClick != null)
		{
			onMouseClick(IKDKPBFGCLO, IKDKPBFGCLO.position);
		}
	}

	public new static CollectionUIDragHelper GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		CollectionUIDragHelper collectionUIDragHelper = PJIBLJBPEAO.GetComponent<CollectionUIDragHelper>();
		if (collectionUIDragHelper == null)
		{
			collectionUIDragHelper = PJIBLJBPEAO.AddComponent<CollectionUIDragHelper>();
		}
		return collectionUIDragHelper;
	}
}
