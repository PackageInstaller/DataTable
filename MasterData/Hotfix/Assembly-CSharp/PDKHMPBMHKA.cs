using System;
using UnityEngine;

public class PDKHMPBMHKA : NDJHGLCBJBB
{
	public Action<Vector2> PNDCKMBAFJE;

	public Action<Vector2> AJCAEGPNFKP;

	public override void OnSwitchPlatform(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG)
	{
	}

	public override void Init()
	{
	}

	protected override void OnUpdate()
	{
		Vector2 vector = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick);
		if (vector != Vector2.zero)
		{
			AJCAEGPNFKP?.Invoke(vector);
		}
		Vector2 vector2 = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick);
		if (vector2 != Vector2.zero)
		{
			PNDCKMBAFJE?.Invoke(vector2);
		}
	}

	public PDKHMPBMHKA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA9*/;
	}
}
