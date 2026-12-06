using System.Collections.Generic;
using UnityEngine;

public sealed class JGJLGHOIAGM : MDNPIOLJELM
{
	public override uint NLCEOGLCJCH => 1u;

	protected override bool BKOOEELFODE(IList<uint> OIPNMIIEPGM, BOHFIBKEJLH BCLHOEEIHEF)
	{
		if (OIPNMIIEPGM == null || OIPNMIIEPGM.Count == 0)
		{
			return false;
		}
		int num = Mathf.Clamp((int)OIPNMIIEPGM.get_Item(0), 0, 100);
		return Random.Range(0, 100) < num;
	}
}
