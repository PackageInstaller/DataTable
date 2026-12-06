using System.Collections.Generic;
using UnityEngine;

public class JICJLMCKKHO
{
	private Dictionary<string, DGAFJNFGKMO> KBDOKKLBPHA = new Dictionary<string, DGAFJNFGKMO>();

	public Dictionary<string, DGAFJNFGKMO> DMKPMBCEMEA => KBDOKKLBPHA;

	internal void CLKDPAKHIJA(JICJLMCKKHO IKFIGPANENK)
	{
		foreach (KeyValuePair<string, DGAFJNFGKMO> item in IKFIGPANENK.DMKPMBCEMEA)
		{
			if (DMKPMBCEMEA.TryGetValue(item.Key, out var value))
			{
				value.CLKDPAKHIJA(item.Value);
			}
			else
			{
				Debug.LogError("Param: " + item.Key + "  is not found in default param");
			}
		}
	}

	internal JICJLMCKKHO MIAONEDPMMA()
	{
		JICJLMCKKHO jICJLMCKKHO = new JICJLMCKKHO();
		foreach (KeyValuePair<string, DGAFJNFGKMO> item in DMKPMBCEMEA)
		{
			jICJLMCKKHO.DMKPMBCEMEA.Add(item.Key, item.Value.MIAONEDPMMA());
		}
		return jICJLMCKKHO;
	}
}
