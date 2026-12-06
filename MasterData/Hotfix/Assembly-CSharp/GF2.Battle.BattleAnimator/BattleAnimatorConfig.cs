using System;
using System.Collections.Generic;

namespace GF2.Battle.BattleAnimator;

[Serializable]
public class BattleAnimatorConfig
{
	public string ClipDirectory;

	public Dictionary<BCCDPFLHLLJ, BattleAnimatorClipConfig> ModuleToClipConfig;

	public BattleAnimatorConfig()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public string EFDMGNHFLEP(string AKNDKFHDPIL)
	{
		if (!string.IsNullOrEmpty(ClipDirectory))
		{
			return ClipDirectory + AKNDKFHDPIL;
		}
		return AKNDKFHDPIL;
	}
}
