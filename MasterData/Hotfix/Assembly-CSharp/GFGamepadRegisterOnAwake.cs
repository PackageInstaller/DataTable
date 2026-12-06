using System;
using System.Collections.Generic;

public class GFGamepadRegisterOnAwake : HIDInputMono
{
	[NonSerialized]
	[JDIMOFDFJIA]
	private HIDInputBindMainPage JNBHJMMKEAC;

	public List<GFPSHintContainer> containers;

	public HIDInputBindMainPage HPKBAEJLKHJ
	{
		get
		{
			if (JNBHJMMKEAC == null)
			{
				JNBHJMMKEAC = GetComponentInParent<HIDInputBindMainPage>();
			}
			return JNBHJMMKEAC;
		}
	}

	public GFGamepadRegisterOnAwake()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEE*/;
	}

	protected override void AADOHGMEKHM()
	{
		base.AADOHGMEKHM();
		if (!(HPKBAEJLKHJ != null) || containers == null)
		{
			return;
		}
		foreach (GFPSHintContainer container in containers)
		{
			HPKBAEJLKHJ.MGDLDJGOMJM(container.PGJJGGDDLEI, container, KPMCDAFHDMH: true);
		}
	}
}
