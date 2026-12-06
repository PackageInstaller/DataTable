using System.Collections.Generic;

public class GFGamepadUltraSkillMaskTimeline : HIDInputMono
{
	public static HashSet<GFGamepadUltraSkillMaskTimeline> masks = new HashSet<GFGamepadUltraSkillMaskTimeline>();

	protected override void PMMCMFCDMEI()
	{
		base.PMMCMFCDMEI();
		masks.Remove(this);
	}

	public GFGamepadUltraSkillMaskTimeline()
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
