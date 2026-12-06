using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class DragHelper : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IEndDragHandler, IDragHandler, IPointerClickHandler
{
	[GFFHCFGPBIM]
	public delegate void DCHNFNJEBDN(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML);

	private Vector3 FOONMFHPPOA;

	protected RectTransform APGDOBGPBLP;

	private Vector3 FOPHEKJIGBL;

	public bool FreeDrag = true;

	public DCHNFNJEBDN onBeginDrag;

	public DCHNFNJEBDN onDrag;

	public DCHNFNJEBDN onEndDrag;

	public Action onCancelDrag;

	public ButtonEventTriggerListener.KLCLKGNOJHB onClick;

	protected bool IAILPILPLIJ;

	public virtual void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		AJKOOBDCJKK(IKDKPBFGCLO);
		if (onDrag != null)
		{
			onDrag(IKDKPBFGCLO, IKDKPBFGCLO.position);
		}
	}

	public static DragHelper GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		DragHelper dragHelper = PJIBLJBPEAO.GetComponent<DragHelper>();
		if (dragHelper == null)
		{
			dragHelper = PJIBLJBPEAO.AddComponent<DragHelper>();
		}
		return dragHelper;
	}

	public virtual void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (FreeDrag)
		{
			transform.localPosition = FOONMFHPPOA;
		}
		if (onEndDrag != null)
		{
			onEndDrag(IKDKPBFGCLO, IKDKPBFGCLO.position);
		}
		IAILPILPLIJ = false;
	}

	private void AJKOOBDCJKK(PointerEventData IKDKPBFGCLO)
	{
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(APGDOBGPBLP, IKDKPBFGCLO.position, IKDKPBFGCLO.pressEventCamera, out FOPHEKJIGBL) && FreeDrag)
		{
			APGDOBGPBLP.position = FOPHEKJIGBL;
		}
	}

	private void OnDisable()
	{
		if (IAILPILPLIJ)
		{
			CJFFHFJDNJJ();
		}
	}

	protected virtual void Start()
	{
		APGDOBGPBLP = gameObject.GetComponent<RectTransform>();
	}

	public virtual void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		if (!IAILPILPLIJ && onClick != null)
		{
			onClick(gameObject);
		}
	}

	public virtual void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		IAILPILPLIJ = true;
		FOONMFHPPOA = transform.localPosition;
		AJKOOBDCJKK(IKDKPBFGCLO);
		if (onBeginDrag != null)
		{
			onBeginDrag(IKDKPBFGCLO, IKDKPBFGCLO.position);
		}
	}

	public virtual void CJFFHFJDNJJ()
	{
		onCancelDrag?.Invoke();
	}
}
