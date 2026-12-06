using System.Collections.Generic;
using UnityEngine;

public class DGAFJNFGKMO
{
	private Dictionary<string, EKPNAOEFING> KBDOKKLBPHA = new Dictionary<string, EKPNAOEFING>();

	public Dictionary<string, EKPNAOEFING> DMKPMBCEMEA => KBDOKKLBPHA;

	public int ELKNIGNNGCL(EKPNAOEFING.AABMOFGOPFD CJCKPHIPEGA)
	{
		int num = 0;
		foreach (KeyValuePair<string, EKPNAOEFING> item in DMKPMBCEMEA)
		{
			if (item.Value.HBPGGGBHOPK == CJCKPHIPEGA)
			{
				num++;
			}
		}
		return num;
	}

	public List<EKPNAOEFING> LKIKJGNMFMN(EKPNAOEFING.AABMOFGOPFD CJCKPHIPEGA)
	{
		List<EKPNAOEFING> list = new List<EKPNAOEFING>();
		foreach (KeyValuePair<string, EKPNAOEFING> item in DMKPMBCEMEA)
		{
			if (item.Value.HBPGGGBHOPK == CJCKPHIPEGA)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	internal void CLKDPAKHIJA(DGAFJNFGKMO IKFIGPANENK)
	{
		foreach (KeyValuePair<string, EKPNAOEFING> item in IKFIGPANENK.DMKPMBCEMEA)
		{
			if (item.Value.HBPGGGBHOPK != EKPNAOEFING.AABMOFGOPFD.System)
			{
				if (DMKPMBCEMEA.TryGetValue(item.Key, out var value))
				{
					value.CFNAOEAFCEB(item.Value);
				}
				else
				{
					Debug.LogError("Param: " + item.Key + "  is not found in default param");
				}
			}
		}
	}

	internal DGAFJNFGKMO MIAONEDPMMA()
	{
		DGAFJNFGKMO dGAFJNFGKMO = new DGAFJNFGKMO();
		foreach (KeyValuePair<string, EKPNAOEFING> item in DMKPMBCEMEA)
		{
			EKPNAOEFING eKPNAOEFING = new EKPNAOEFING();
			eKPNAOEFING.CFNAOEAFCEB(item.Value);
			dGAFJNFGKMO.DMKPMBCEMEA.Add(item.Key, eKPNAOEFING);
		}
		return dGAFJNFGKMO;
	}
}
