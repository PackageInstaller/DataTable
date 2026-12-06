using System.Collections.Generic;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class LJDJPNNFFDG : PNIJFNJEHDI
{
	private List<string> BJABCKFCHEJ = new List<string>();

	private List<string> KBILDICFPAN = new List<string>();

	private List<uint> PLGCMGDADMN = new List<uint>();

	private HashSet<GPDCPOHFKPD> JKNIEINEHGE = new HashSet<GPDCPOHFKPD>();

	private HashSet<GPDCPOHFKPD> KAONNCGLGIF = new HashSet<GPDCPOHFKPD>();

	private HashSet<GPDCPOHFKPD> BCALFOKOFBE = new HashSet<GPDCPOHFKPD>();

	private HashSet<GPDCPOHFKPD> JANPEKKHLGG = new HashSet<GPDCPOHFKPD>();

	private bool FJHALFJKMKO;

	private void HHIDIIMFPCA()
	{
		foreach (List<GPDCPOHFKPD> value in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OLAKIHFDNGD().Values)
		{
			foreach (GPDCPOHFKPD item in value)
			{
				item.CANJLDEGNBK();
			}
		}
	}

	public bool ADDFFFDELEC(uint FOOPLJMAJNO, out List<string> ENMJPDMMPNH, out List<uint> EHOPHMNOFJL)
	{
		ENMJPDMMPNH = new List<string>();
		EHOPHMNOFJL = new List<uint>();
		GGPAELDAODB dataById = LKPKEOCIFAI.DENNOMIPEHN.GetDataById(FOOPLJMAJNO, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.LIBMCELJEPO)))
		{
			ENMJPDMMPNH.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.LIBMCELJEPO));
			EHOPHMNOFJL.Add(dataById.MPOHELFDAEN);
		}
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIIPBIAKEJ)))
		{
			ENMJPDMMPNH.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIIPBIAKEJ));
			EHOPHMNOFJL.Add(dataById.OCMNHLFBBPB);
		}
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.EBGDENLIMHJ)))
		{
			ENMJPDMMPNH.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.EBGDENLIMHJ));
			EHOPHMNOFJL.Add(dataById.OCMNHLFBBPB);
		}
		return EHOPHMNOFJL.Count > 0;
	}

	public string IDJMCHEMKHE(uint FOOPLJMAJNO, out uint KANBFHACCCK)
	{
		string result = "";
		KANBFHACCCK = 0u;
		GGPAELDAODB dataById = LKPKEOCIFAI.DENNOMIPEHN.GetDataById(FOOPLJMAJNO, ignoreEmpty: true);
		if (dataById == null)
		{
			return result;
		}
		KBILDICFPAN.Clear();
		PLGCMGDADMN.Clear();
		KANBFHACCCK = dataById.MPOHELFDAEN;
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.LIBMCELJEPO)))
		{
			KBILDICFPAN.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.LIBMCELJEPO));
			PLGCMGDADMN.Add(dataById.MPOHELFDAEN);
		}
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIIPBIAKEJ)))
		{
			KBILDICFPAN.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIIPBIAKEJ));
			PLGCMGDADMN.Add(dataById.OCMNHLFBBPB);
		}
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.EBGDENLIMHJ)))
		{
			KBILDICFPAN.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.EBGDENLIMHJ));
			PLGCMGDADMN.Add(dataById.OCMNHLFBBPB);
		}
		if (KBILDICFPAN.Count > 0)
		{
			int index = Random.Range(0, KBILDICFPAN.Count);
			result = KBILDICFPAN.get_Item(index);
			KANBFHACCCK = PLGCMGDADMN.get_Item(index);
		}
		return result;
	}

	public void ADMIBENODOG(bool NFLFKMMHGFE)
	{
		FJHALFJKMKO = NFLFKMMHGFE;
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		ADIGPDOKFPG();
		HHIDIIMFPCA();
	}

	private void ADIGPDOKFPG()
	{
		uint num = LKPKEOCIFAI.IHMIGPPBMCB.MFOIFLMKOBH;
		if (FJHALFJKMKO)
		{
			num = 0u;
		}
		KAONNCGLGIF.Clear();
		foreach (List<GPDCPOHFKPD> value in MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OLAKIHFDNGD().Values)
		{
			foreach (GPDCPOHFKPD item in value)
			{
				if (item.BBEIOIPNECF())
				{
					KAONNCGLGIF.Add(item);
				}
			}
		}
		if (KAONNCGLGIF.Count <= num)
		{
			JKNIEINEHGE.Clear();
			JKNIEINEHGE.UnionWith(KAONNCGLGIF);
			return;
		}
		BCALFOKOFBE.Clear();
		BCALFOKOFBE.UnionWith(JKNIEINEHGE);
		BCALFOKOFBE.IntersectWith(KAONNCGLGIF);
		JANPEKKHLGG.Clear();
		if (BCALFOKOFBE.Count >= num)
		{
			int num2 = 0;
			foreach (GPDCPOHFKPD item2 in BCALFOKOFBE)
			{
				if (num2++ >= num)
				{
					break;
				}
				JANPEKKHLGG.Add(item2);
			}
		}
		else
		{
			JANPEKKHLGG.UnionWith(BCALFOKOFBE);
			int num3 = (int)(num - BCALFOKOFBE.Count);
			foreach (GPDCPOHFKPD item3 in KAONNCGLGIF)
			{
				if (num3 <= 0)
				{
					break;
				}
				if (!BCALFOKOFBE.Contains(item3))
				{
					JANPEKKHLGG.Add(item3);
					num3--;
				}
			}
		}
		foreach (GPDCPOHFKPD item4 in KAONNCGLGIF)
		{
			if (!JANPEKKHLGG.Contains(item4))
			{
				item4.AJGHEEBAFLP();
			}
		}
		JKNIEINEHGE.Clear();
		JKNIEINEHGE.UnionWith(JANPEKKHLGG);
	}

	public string JGLAILLNFEA(uint FOOPLJMAJNO)
	{
		string result = "";
		GGPAELDAODB dataById = LKPKEOCIFAI.DENNOMIPEHN.GetDataById(FOOPLJMAJNO, ignoreEmpty: true);
		if (dataById == null)
		{
			return result;
		}
		BJABCKFCHEJ.Clear();
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.DIKICFPGOJN)))
		{
			BJABCKFCHEJ.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.DIKICFPGOJN));
		}
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.IFMMAILHMNJ)))
		{
			BJABCKFCHEJ.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.IFMMAILHMNJ));
		}
		if (!string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.KCGFHKGIKLM)))
		{
			BJABCKFCHEJ.Add(JPKBLHJDOAI.MEKONCAOKFG(dataById.KCGFHKGIKLM));
		}
		if (BJABCKFCHEJ.Count > 0)
		{
			int index = Random.Range(0, BJABCKFCHEJ.Count);
			result = BJABCKFCHEJ.get_Item(index);
		}
		return result;
	}
}
