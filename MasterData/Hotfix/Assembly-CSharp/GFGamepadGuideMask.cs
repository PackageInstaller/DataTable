using System.Collections.Generic;

public class GFGamepadGuideMask : HIDInputMono
{
	public bool CustomGamepadMask;

	public KOOODOBOGBA.OFPKOLFGBEM GroupMask;

	public static HashSet<GFGamepadGuideMask> masks = new HashSet<GFGamepadGuideMask>();

	protected override void PMMCMFCDMEI()
	{
		base.PMMCMFCDMEI();
		masks.Remove(this);
	}

	public GFGamepadGuideMask()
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
		masks.Add(this);
	}
}
