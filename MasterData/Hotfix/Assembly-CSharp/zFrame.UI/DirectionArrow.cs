using System;
using UnityEngine;

namespace zFrame.UI;

public class DirectionArrow : MonoBehaviour
{
	private Joystick LABLEGMFPDM;

	public DirectionArrow()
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

	private void OnDestroy()
	{
		LABLEGMFPDM.OnPointerUp.RemoveListener(NLKENMHHMMI);
		LABLEGMFPDM.OnValueChanged.RemoveListener(NPODBNMKIOL);
	}

	private void Start()
	{
		LABLEGMFPDM = GetComponentInParent<Joystick>();
		if (null == LABLEGMFPDM)
		{
			throw new InvalidOperationException("The directional arrow is an optional part of the joystick and it relies on the instance of the joystick!");
		}
		LABLEGMFPDM.OnPointerUp.AddListener(NLKENMHHMMI);
		LABLEGMFPDM.OnValueChanged.AddListener(NPODBNMKIOL);
		gameObject.SetActive(value: false);
	}

	private unsafe void NLKENMHHMMI(Vector2 HIBJHKBGELE)
	{
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)((short[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void NPODBNMKIOL(Vector2 OPADFCOKLIM)
	{
		if (OPADFCOKLIM.magnitude != 0f)
		{
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			transform.localEulerAngles = new Vector3(0f, 0f, Vector2.Angle(Vector2.right, OPADFCOKLIM) * (float)((OPADFCOKLIM.y > 0f) ? 1 : (-1)));
		}
	}
}
