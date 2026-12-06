using UnityEngine;
using UnityEngine.EventSystems;

namespace SuperScrollView;

public class DragEventHelper : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	public delegate void FLBEBKEHEJN(PointerEventData IKDKPBFGCLO);

	public FLBEBKEHEJN mOnBeginDragHandler;

	public FLBEBKEHEJN mOnDragHandler;

	public FLBEBKEHEJN mOnEndDragHandler;

	public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (mOnBeginDragHandler != null)
		{
			mOnBeginDragHandler(IKDKPBFGCLO);
		}
	}

	public void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (mOnDragHandler != null)
		{
			mOnDragHandler(IKDKPBFGCLO);
		}
	}

	public void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (mOnEndDragHandler != null)
		{
			mOnEndDragHandler(IKDKPBFGCLO);
		}
	}
}
