using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AVG3DSystem;

public class AVG3DUguiBackgroundRaycastReciever : MonoBehaviour
{
	[SerializeField]
	private AVG3DUguiBackgroundRaycaster raycaster;

	[SerializeField]
	protected AVG3DEngine engine;

	[SerializeField]
	private EventTrigger uguiEventTrigger;

	public AVG3DUguiBackgroundRaycaster BPDPADKFOHC
	{
		get
		{
			return JGEJNDODHIP.ENMIJANAJOB(this, ref raycaster);
		}
		set
		{
			raycaster = value;
		}
	}

	public AVG3DEngine AFCNKFAELJK => JGEJNDODHIP.MCJFCCOOKJM(this, ref engine);

	public EventTrigger DOEDLLPJHLC
	{
		get
		{
			return JGEJNDODHIP.ENMIJANAJOB(this, ref uguiEventTrigger);
		}
		set
		{
			uguiEventTrigger = value;
		}
	}

	[CompilerGenerated]
	private void ENPPHCGJIOP(BaseEventData DMLAAAJAFLL)
	{
		engine.CAEHMHJDEHC.JCFOHGPFPIK((PointerEventData)DMLAAAJAFLL);
	}

	private void OnDisable()
	{
		AVG3DUguiBackgroundRaycaster aVG3DUguiBackgroundRaycaster = BPDPADKFOHC;
		if (aVG3DUguiBackgroundRaycaster != null)
		{
			aVG3DUguiBackgroundRaycaster.CICMOFAGFOI(gameObject);
		}
		uguiEventTrigger.triggers.RemoveAll((EventTrigger.Entry t) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xA9*/;
		});
	}

	public AVG3DUguiBackgroundRaycastReciever()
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

	private void OnEnable()
	{
		BPDPADKFOHC.FLDBHGLKPNJ(gameObject);
		uguiEventTrigger.triggers.RemoveAll((EventTrigger.Entry t) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xA9*/;
		});
		EventTrigger.Entry entry = new EventTrigger.Entry();
		entry.eventID = EventTriggerType.PointerClick;
		entry.callback.RemoveAllListeners();
		entry.callback.AddListener((BaseEventData DMLAAAJAFLL) =>
		{
			engine.CAEHMHJDEHC.JCFOHGPFPIK((PointerEventData)DMLAAAJAFLL);
		});
		uguiEventTrigger.triggers.Add(entry);
	}
}
