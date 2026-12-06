using System.Collections.Generic;
using UnityEngine;

public class NBOKHLMCCKM : MDCOPBEKDBP
{
	private readonly uint KMIFDCAHDBN;

	private readonly bool MDKPKCFGIME;

	private readonly bool MAFBFDIAJGA;

	public override bool DMJLOACCBPO(NOIBENINIII DKCCIKDMMLJ)
	{
		if (!MAFBFDIAJGA || DKCCIKDMMLJ == null)
		{
			return false;
		}
		APKDFHKGHHC nPNJFEFMCEN = DKCCIKDMMLJ.NPNJFEFMCEN;
		List<HMNNDEOKFCD> list = nPNJFEFMCEN?.NLDKNOOAPGI(KMIFDCAHDBN);
		bool flag = false;
		if (list != null)
		{
			foreach (HMNNDEOKFCD item in list)
			{
				if (item.PLOJGEPEHHL > 0 && nPNJFEFMCEN.KAMJGIKJPIL(item.MCECGOJNAPA) == item)
				{
					flag = true;
					break;
				}
			}
		}
		return flag == MDKPKCFGIME;
	}

	public NBOKHLMCCKM(IList<int> OIPNMIIEPGM)
		: base(OIPNMIIEPGM)
	{
		MAFBFDIAJGA = OIPNMIIEPGM != null && OIPNMIIEPGM.Count == 2 && OIPNMIIEPGM.get_Item(0) > 0 && (OIPNMIIEPGM.get_Item(1) == 0 || OIPNMIIEPGM.get_Item(1) == 1);
		if (!MAFBFDIAJGA)
		{
			Debug.LogError("[BuffGroupExistsCondition] Invalid parameters. Expected [buffGroupId > 0, 0 or 1].");
			return;
		}
		KMIFDCAHDBN = (uint)OIPNMIIEPGM.get_Item(0);
		MDKPKCFGIME = OIPNMIIEPGM.get_Item(1) == 1;
	}
}
