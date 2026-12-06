using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ScrollRectWithDragFlag : ScrollRect, IPointerClickHandler, IEventSystemHandler
{
	private List<RaycastResult> JNPKKNPHAOK = new List<RaycastResult>();

	private GameObject JOCLPKEJGPM;

	private PointerEventData IKDKPBFGCLO;

	public bool EnableDrag = true;

	private void FMHINELLJCH<T>(PointerEventData DMLAAAJAFLL, ExecuteEvents.EventFunction<T> EPCOOECJFFH) where T : IEventSystemHandler
	{
		for (int i = 0; i < JNPKKNPHAOK.Count; i++)
		{
			if (!(JOCLPKEJGPM != JNPKKNPHAOK.get_Item(i).gameObject))
			{
				continue;
			}
			if ((object)JNPKKNPHAOK.get_Item(i).gameObject == null || JNPKKNPHAOK.get_Item(i).gameObject.Equals(null))
			{
				break;
			}
			ClickResponseComponent component = JNPKKNPHAOK.get_Item(i).gameObject.GetComponent<ClickResponseComponent>();
			Graphic component2 = JNPKKNPHAOK.get_Item(i).gameObject.GetComponent<Graphic>();
			if (component != null)
			{
				Button componentInParent = component.gameObject.GetComponentInParent<Button>();
				if (componentInParent != null)
				{
					ExecuteEvents.Execute(componentInParent.gameObject, DMLAAAJAFLL, EPCOOECJFFH);
					break;
				}
			}
			else if (component2 != null)
			{
				Button componentInParent2 = component2.gameObject.GetComponentInParent<Button>();
				if (componentInParent2 != null)
				{
					ExecuteEvents.Execute(componentInParent2.gameObject, DMLAAAJAFLL, EPCOOECJFFH);
					break;
				}
			}
			else
			{
				ExecuteEvents.Execute(JNPKKNPHAOK.get_Item(i).gameObject, DMLAAAJAFLL, EPCOOECJFFH);
			}
		}
	}

	public override void OnDrag(PointerEventData IKDKPBFGCLO)
	{
		if (EnableDrag)
		{
			base.OnDrag(IKDKPBFGCLO);
		}
	}

	public override void OnEndDrag(PointerEventData IKDKPBFGCLO)
	{
		if (EnableDrag)
		{
			base.OnEndDrag(IKDKPBFGCLO);
		}
	}

	public override void OnBeginDrag(PointerEventData IKDKPBFGCLO)
	{
		if (EnableDrag)
		{
			base.OnBeginDrag(IKDKPBFGCLO);
		}
	}

	public void OnPointerClick(PointerEventData IKDKPBFGCLO)
	{
		OOFLHONFNPA(IKDKPBFGCLO, ExecuteEvents.pointerClickHandler);
	}

	public void OOFLHONFNPA<T>(PointerEventData DMLAAAJAFLL, ExecuteEvents.EventFunction<T> EPCOOECJFFH) where T : IEventSystemHandler
	{
		JNPKKNPHAOK.Clear();
		EventSystem.current.RaycastAll(DMLAAAJAFLL, JNPKKNPHAOK);
		JOCLPKEJGPM = DMLAAAJAFLL.pointerCurrentRaycast.gameObject;
		FMHINELLJCH(DMLAAAJAFLL, EPCOOECJFFH);
	}
}
