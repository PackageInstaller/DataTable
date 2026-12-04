using UnityEngine;
using UnityEngine.EventSystems;

namespace CSnap.Client;

public class UGUIEventListener : EventTrigger
{
	public delegate void PointerEvetCallBackFunc(GameObject obj, PointerEventData eventData);

	public delegate void BaseEvetCallBackFunc(GameObject obj, BaseEventData eventData);

	public delegate void AxisEvetCallBackFunc(GameObject obj, AxisEventData eventData);

	public PointerEvetCallBackFunc onClick;

	public PointerEvetCallBackFunc onDown;

	public PointerEvetCallBackFunc onEnter;

	public PointerEvetCallBackFunc onExit;

	public PointerEvetCallBackFunc onUp;

	public PointerEvetCallBackFunc onBeginDrag;

	public PointerEvetCallBackFunc onDrag;

	public PointerEvetCallBackFunc onEndDrag;

	public PointerEvetCallBackFunc onScroll;

	public BaseEvetCallBackFunc onSelect;

	public BaseEvetCallBackFunc onUpdateSelect;

	public BaseEvetCallBackFunc onDeselect;

	public AxisEvetCallBackFunc onMove;

	private int index;

	public static UGUIEventListener Get(GameObject obj)
	{
		UGUIEventListener uGUIEventListener = obj.GetComponent<UGUIEventListener>();
		if (uGUIEventListener == null)
		{
			uGUIEventListener = obj.AddComponent<UGUIEventListener>();
		}
		return uGUIEventListener;
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		onClick?.Invoke(gameObject, eventData);
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		onDown?.Invoke(gameObject, eventData);
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		onEnter?.Invoke(gameObject, eventData);
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		onExit?.Invoke(gameObject, eventData);
	}

	public override void OnPointerUp(PointerEventData eventData)
	{
		onUp?.Invoke(gameObject, eventData);
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		onBeginDrag?.Invoke(gameObject, eventData);
	}

	public override void OnDrag(PointerEventData eventData)
	{
		onDrag?.Invoke(gameObject, eventData);
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		onEndDrag?.Invoke(gameObject, eventData);
	}

	public override void OnScroll(PointerEventData eventData)
	{
		onScroll?.Invoke(gameObject, eventData);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		onSelect?.Invoke(gameObject, eventData);
	}

	public override void OnUpdateSelected(BaseEventData eventData)
	{
		onUpdateSelect?.Invoke(gameObject, eventData);
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		onDeselect?.Invoke(gameObject, eventData);
	}

	public override void OnMove(AxisEventData eventData)
	{
		onMove?.Invoke(gameObject, eventData);
	}

	public virtual void RemoveAllHandler()
	{
		onClick = null;
		onDown = null;
		onEnter = null;
		onExit = null;
		onUp = null;
		onBeginDrag = null;
		onDrag = null;
		onEndDrag = null;
		onScroll = null;
		onSelect = null;
		onUpdateSelect = null;
		onDeselect = null;
		onMove = null;
	}

	public int GetIndex()
	{
		return index;
	}

	public void SetIndex(int new_index)
	{
		index = new_index;
	}
}
