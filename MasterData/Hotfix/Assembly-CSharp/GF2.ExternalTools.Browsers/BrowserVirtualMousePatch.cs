using UnityEngine;
using ZenFulcrum.EmbeddedBrowser;

namespace GF2.ExternalTools.Browsers;

[RequireComponent(typeof(Browser))]
public class BrowserVirtualMousePatch : MonoBehaviour
{
	private PointerUIBase HKACGHLHIBE;

	private void Start()
	{
		HKACGHLHIBE = ((Component)(object)GetComponent<Browser>())?.GetComponent<PointerUIBase>();
		if ((Object)(object)HKACGHLHIBE == null)
		{
			Debug.LogWarning("[BrowserVirtualMousePatch] No PointerUIBase found on Browser GameObject.", this);
			return;
		}
		HKACGHLHIBE.enableMouseInput = false;
		HKACGHLHIBE.onHandlePointers += JICONODGPAF;
	}

	private void OnDestroy()
	{
		if ((Object)(object)HKACGHLHIBE != null)
		{
			HKACGHLHIBE.onHandlePointers -= JICONODGPAF;
		}
	}

	public BrowserVirtualMousePatch()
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

	private void JICONODGPAF()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		MouseButton val = (MouseButton)0;
		if (GFInput.GetMouseButton(0))
		{
			val = (MouseButton)(val | 1);
		}
		if (GFInput.GetMouseButton(1))
		{
			val = (MouseButton)(val | 4);
		}
		if (GFInput.GetMouseButton(2))
		{
			val = (MouseButton)(val | 2);
		}
		Vector3 mousePosition = GFInput.mousePosition;
		HKACGHLHIBE.FeedPointerState(new PointerState
		{
			id = 1,
			is2D = true,
			position2D = new Vector2(mousePosition.x, mousePosition.y),
			activeButtons = val,
			scrollDelta = GFInput.mouseScrollDelta
		});
	}
}
