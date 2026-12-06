using System.Collections.Generic;
using UnityEngine;

public class JJDMLNBIMHC
{
	private Dictionary<string, JCDMCOJAJFD> NEOLMGECBGI = new Dictionary<string, JCDMCOJAJFD>();

	private JCDMCOJAJFD PLKJMKPLNAL;

	private HashSet<string> LONGLHIBFNL = new HashSet<string>();

	internal int LHBHOBLJKMP => NEOLMGECBGI.Count;

	internal void DDFCJMCMKCL(List<GGANFELAHIP> EJAPKFKLGAL)
	{
		EJAPKFKLGAL.Clear();
		foreach (KeyValuePair<string, JCDMCOJAJFD> item in NEOLMGECBGI)
		{
			JCDMCOJAJFD value = item.Value;
			if (value != null)
			{
				EJAPKFKLGAL.Add(new GGANFELAHIP
				{
					BELCOBHJFPH = item.Key,
					IGIDACAHJMJ = value.IGIDACAHJMJ,
					IMFMKLGPHBM = value.IMFMKLGPHBM,
					MNMOLEJFLEP = value.MNMOLEJFLEP,
					DELPBENOOPJ = value.AFNBNMOOFDC,
					FINFFHINGIE = value.BOCDIHLNFPN
				});
			}
		}
	}

	public void DLDDHPBMDOA(float EPMKHOCCONG = -1f, int BMHDBLNACME = int.MaxValue)
	{
		LONGLHIBFNL.Clear();
		foreach (KeyValuePair<string, JCDMCOJAJFD> item in NEOLMGECBGI)
		{
			if (LONGLHIBFNL.Count >= BMHDBLNACME)
			{
				break;
			}
			JCDMCOJAJFD value = item.Value;
			if (!value.IGIDACAHJMJ.ICBOMCADPHM && value.MNMOLEJFLEP == 0 && value.IMFMKLGPHBM != 0)
			{
				float num = ((EPMKHOCCONG >= 0f) ? EPMKHOCCONG : value.IGIDACAHJMJ.KJGMJHDHBHJ);
				if (Time.realtimeSinceStartup - value.BOCDIHLNFPN > num)
				{
					LONGLHIBFNL.Add(item.Key);
				}
			}
		}
		foreach (string item2 in LONGLHIBFNL)
		{
			JCDMCOJAJFD jCDMCOJAJFD = NEOLMGECBGI.get_Item(item2);
			if (PLKJMKPLNAL == jCDMCOJAJFD)
			{
				PLKJMKPLNAL = null;
			}
			jCDMCOJAJFD?.GCOIBHGFMOC();
			NEOLMGECBGI.Remove(item2);
		}
	}

	public bool CDCHNFLEAFH(string LJOKKHADJFE, out JCDMCOJAJFD JEKBCECGHJP)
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

	public JCDMCOJAJFD OKDEMNGGCML(string LJOKKHADJFE, EIGMLNFENPE BKBECJGLENL, Transform HIEMEMMPBIM)
	{
		if (NEOLMGECBGI.TryGetValue(LJOKKHADJFE, out var value))
		{
			return value;
		}
		PLKJMKPLNAL = BKBECJGLENL.IFIOFADABNH(LJOKKHADJFE, HIEMEMMPBIM);
		NEOLMGECBGI.Add(LJOKKHADJFE, PLKJMKPLNAL);
		return PLKJMKPLNAL;
	}

	public bool FCPGOMPBDOK(string LJOKKHADJFE)
	{
		if (!NEOLMGECBGI.TryGetValue(LJOKKHADJFE, out var value))
		{
			return false;
		}
		if (PLKJMKPLNAL == value)
		{
			PLKJMKPLNAL = null;
		}
		value?.GCOIBHGFMOC();
		NEOLMGECBGI.Remove(LJOKKHADJFE);
		return true;
	}

	public void OGCKHFKLGGM(HashSet<string> NBNFEANCJNA = null)
	{
		PLKJMKPLNAL = null;
		if (NBNFEANCJNA == null || NBNFEANCJNA.Count == 0)
		{
			foreach (KeyValuePair<string, JCDMCOJAJFD> item in NEOLMGECBGI)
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
		foreach (KeyValuePair<string, JCDMCOJAJFD> item2 in NEOLMGECBGI)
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
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Resource))
				{
					text = text + item2.Key + "\r\n";
					num++;
				}
			}
			else
			{
				item2.Value?.GCOIBHGFMOC();
				hashSet.Add(item2.Key);
			}
		}
		DMAIBPDOCDD.OMONKOHHOCG.DEPNNPANIPE(hashSet2);
		foreach (string item4 in hashSet)
		{
			NEOLMGECBGI.Remove(item4);
		}
	}
}
