using System.Collections.Generic;
using UnityEngine;

public class PKGPMIOMOAG
{
	private Dictionary<string, MGNMFJGEPLJ> NEOLMGECBGI = new Dictionary<string, MGNMFJGEPLJ>();

	private MGNMFJGEPLJ PLKJMKPLNAL;

	private HashSet<string> LONGLHIBFNL = new HashSet<string>();

	public bool CDCHNFLEAFH(string LJOKKHADJFE, out MGNMFJGEPLJ JEKBCECGHJP)
	{
		if (PLKJMKPLNAL != null && PLKJMKPLNAL.BELCOBHJFPH == LJOKKHADJFE)
		{
			JEKBCECGHJP = PLKJMKPLNAL;
			return true;
		}
		if (NEOLMGECBGI.TryGetValue(LJOKKHADJFE, out JEKBCECGHJP))
		{
			PLKJMKPLNAL = JEKBCECGHJP;
			return true;
		}
		return false;
	}

	public void DLDDHPBMDOA(float NCDEKPPHLBB = 0f)
	{
		LONGLHIBFNL.Clear();
		foreach (KeyValuePair<string, MGNMFJGEPLJ> item in NEOLMGECBGI)
		{
			if (item.Value.MNMOLEJFLEP == 0 && Time.realtimeSinceStartup - item.Value.BOCDIHLNFPN > NCDEKPPHLBB)
			{
				LONGLHIBFNL.Add(item.Key);
			}
		}
		foreach (string item2 in LONGLHIBFNL)
		{
			NEOLMGECBGI.get_Item(item2)?.GCOIBHGFMOC();
			NEOLMGECBGI.Remove(item2);
		}
	}

	public void OGCKHFKLGGM(HashSet<string> NBNFEANCJNA = null)
	{
		PLKJMKPLNAL = null;
		if (NBNFEANCJNA == null || NBNFEANCJNA.Count == 0)
		{
			foreach (KeyValuePair<string, MGNMFJGEPLJ> item in NEOLMGECBGI)
			{
				item.Value?.GCOIBHGFMOC();
			}
			NEOLMGECBGI.Clear();
			return;
		}
		string text = "";
		int num = 0;
		HashSet<string> hashSet = new HashSet<string>();
		HashSet<Object> hashSet2 = new HashSet<Object>();
		foreach (KeyValuePair<string, MGNMFJGEPLJ> item2 in NEOLMGECBGI)
		{
			if (NBNFEANCJNA.Contains(item2.Key))
			{
				List<Object> list = item2.Value.DMIKPLHCABK();
				if (list != null)
				{
					foreach (Object item3 in list)
					{
						if (!hashSet2.Contains(item3))
						{
							hashSet2.Add(item3);
						}
					}
				}
				text = text + item2.Key + "\r\n";
				num++;
			}
			else
			{
				item2.Value?.GCOIBHGFMOC();
				hashSet.Add(item2.Key);
			}
		}
		DMAIBPDOCDD.GJAFHCNKCGF.DEPNNPANIPE(hashSet2);
		foreach (string item4 in hashSet)
		{
			NEOLMGECBGI.Remove(item4);
		}
	}

	public MGNMFJGEPLJ OKDEMNGGCML(string LJOKKHADJFE, GIDFNBGBEDL BKBECJGLENL, Transform HIEMEMMPBIM)
	{
		if (NEOLMGECBGI.TryGetValue(LJOKKHADJFE, out var value))
		{
			return value;
		}
		PLKJMKPLNAL = BKBECJGLENL.IFIOFADABNH(LJOKKHADJFE, HIEMEMMPBIM);
		NEOLMGECBGI.Add(LJOKKHADJFE, PLKJMKPLNAL);
		return PLKJMKPLNAL;
	}
}
