using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiBackgroundRaycastReciever")]
public class UguiBackgroundRaycastReciever : MonoBehaviour
{
	[SerializeField]
	private UguiBackgroundRaycaster raycaster;

	public UguiBackgroundRaycaster Raycaster
	{
		get
		{
			return LHNGKALMHLN.ENMIJANAJOB(this, ref raycaster);
		}
		set
		{
			raycaster = value;
		}
	}

	private void OnEnable()
	{
		Raycaster.AddTarget(gameObject);
	}

	private void OnDisable()
	{
		UguiBackgroundRaycaster uguiBackgroundRaycaster = Raycaster;
		if (uguiBackgroundRaycaster != null)
		{
			uguiBackgroundRaycaster.RemoveTarget(gameObject);
		}
	}

	public UguiBackgroundRaycastReciever()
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
}
