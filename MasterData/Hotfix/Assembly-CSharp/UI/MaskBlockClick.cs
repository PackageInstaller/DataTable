using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI;

public class MaskBlockClick : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
{
	private List<RaycastResult> JNPKKNPHAOK = new List<RaycastResult>();

	private List<GameObject> IIMDABNHAKL = new List<GameObject>();

	private GameObject JOCLPKEJGPM;

	private PointerEventData IKDKPBFGCLO;

	public void OnPointerEnter(PointerEventData IKDKPBFGCLO)
	{
		this.IKDKPBFGCLO = IKDKPBFGCLO;
		OOFLHONFNPA(IKDKPBFGCLO, ExecuteEvents.pointerEnterHandler);
	}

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
					IIMDABNHAKL.Add(componentInParent.gameObject);
					break;
				}
			}
			else if (component2 != null)
			{
				Button componentInParent2 = component2.gameObject.GetComponentInParent<Button>();
				if (componentInParent2 != null)
				{
					ExecuteEvents.Execute(componentInParent2.gameObject, DMLAAAJAFLL, EPCOOECJFFH);
					IIMDABNHAKL.Add(componentInParent2.gameObject);
					break;
				}
			}
			else
			{
				ExecuteEvents.Execute(JNPKKNPHAOK.get_Item(i).gameObject, DMLAAAJAFLL, EPCOOECJFFH);
				IIMDABNHAKL.Add(JNPKKNPHAOK.get_Item(i).gameObject);
			}
		}
	}

	public void OOFLHONFNPA<T>(PointerEventData DMLAAAJAFLL, ExecuteEvents.EventFunction<T> EPCOOECJFFH) where T : IEventSystemHandler
	{
		JNPKKNPHAOK.Clear();
		EventSystem.current.RaycastAll(DMLAAAJAFLL, JNPKKNPHAOK);
		JOCLPKEJGPM = DMLAAAJAFLL.pointerCurrentRaycast.gameObject;
		FMHINELLJCH(DMLAAAJAFLL, EPCOOECJFFH);
	}

	public void OnDisable()
	{
		foreach (GameObject item in IIMDABNHAKL)
		{
			ExecuteEvents.Execute(item, IKDKPBFGCLO, ExecuteEvents.pointerExitHandler);
		}
		IIMDABNHAKL.Clear();
	}
}
