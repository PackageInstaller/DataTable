using System.Collections.Generic;
using UnityEngine;

public sealed class HMKKEMDMGFI : MDNPIOLJELM
{
	public override uint NLCEOGLCJCH
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	protected override bool BKOOEELFODE(IList<uint> OIPNMIIEPGM, BOHFIBKEJLH BCLHOEEIHEF)
	{
		if (OIPNMIIEPGM == null || OIPNMIIEPGM.Count == 0)
		{
			return false;
		}
		int num = DMAIBPDOCDD.NLLDHFAACJG.AIIEFCPAAPD;
		if (OIPNMIIEPGM.Count >= 2)
		{
			int num2 = Mathf.Clamp((int)OIPNMIIEPGM.get_Item(0), 0, 23);
			int num3 = Mathf.Clamp((int)OIPNMIIEPGM.get_Item(1), 0, 23);
			if (num2 <= num3)
			{
				if (num >= num2)
				{
					return num <= num3;
				}
				return false;
			}
			if (num < num2)
			{
				return num <= num3;
			}
			return true;
		}
		return num == Mathf.Clamp((int)OIPNMIIEPGM.get_Item(0), 0, 23);
	}
}
