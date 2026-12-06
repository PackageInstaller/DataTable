using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/ADV/Internal/AdvClickEvent")]
internal class AdvClickEvent : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IAdvClickEvent
{
	private AdvGraphicBase advGraphic;

	private AdvGraphicBase AdvGraphic => LHNGKALMHLN.MCJFCCOOKJM(this, ref advGraphic);

	private StringGridRow Row { get; set; }

	private UnityAction<BaseEventData> action { get; set; }

	private void Awake()
	{
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (action != null)
		{
			action(eventData);
		}
	}

	public virtual void AddClickEvent(bool isPolygon, StringGridRow row, UnityAction<BaseEventData> action)
	{
		Row = row;
		this.action = action;
		SetEnableCanvasRaycaster(enable: true);
	}

	public virtual void RemoveClickEvent()
	{
		Row = null;
		action = null;
		SetEnableCanvasRaycaster(enable: false);
	}

	private void SetEnableCanvasRaycaster(bool enable)
	{
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (!(componentInParent == null))
		{
			LHNGKALMHLN.FPDNHHIDDEA<GraphicRaycaster>(componentInParent).enabled = enable;
		}
	}

	public AdvClickEvent()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[SpecialName]
	GameObject IAdvClickEvent.get_gameObject()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (long)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
