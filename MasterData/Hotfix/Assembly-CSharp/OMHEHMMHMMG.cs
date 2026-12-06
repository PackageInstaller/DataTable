using System;
using UnityEngine;

public class OMHEHMMHMMG : NDJHGLCBJBB
{
	public Action<float> FLCPEOIGPIP;

	public Action<Vector2> HENPIBMDFCH;

	public Action<Vector2> MCFLFAOOPDD;

	public bool JPOHFAICKIG()
	{
		return NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick);
	}

	public override void Init()
	{
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick, BGOGNCDNFDL);
		GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick, FJAEFMEMIPI);
	}

	private void BGOGNCDNFDL(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
	}

	public OMHEHMMHMMG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xA9*/;
	}

	protected override void OnUpdate()
	{
		Vector2 obj = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick);
		HENPIBMDFCH?.Invoke(obj);
		Vector2 obj2 = NDLPBGGFIIO.JKDLLCINJED<Vector2>(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RightStick);
		MCFLFAOOPDD?.Invoke(obj2);
	}

	private void FJAEFMEMIPI(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
	{
	}

	public override void OnSwitchPlatform(NDLPBGGFIIO.FGBGIFJMMGI FOMFAONJJPG)
	{
	}

	public bool DCAGKJFINKG()
	{
		return NDLPBGGFIIO.CAFLFBKFPLM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LeftStick);
	}
}
