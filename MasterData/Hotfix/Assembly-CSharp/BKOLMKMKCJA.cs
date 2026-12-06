using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;

public class BKOLMKMKCJA : Singleton<BKOLMKMKCJA>
{
	private Dictionary<int, Dictionary<uint, uint>> KEFBFNNGOAA = new Dictionary<int, Dictionary<uint, uint>>(4);

	private Dictionary<uint, Dictionary<uint, ulong>> IEOKPNCALDK = new Dictionary<uint, Dictionary<uint, ulong>>(20);

	private HashSet<uint> PANJBCOMHBP = new HashSet<uint>();

	public Dictionary<uint, Dictionary<uint, ulong>> DLHOKMEOPLC => IEOKPNCALDK;

	public uint IBHMCIPOBGC(uint AIPHNELEOAM, uint FGBALLEPPIP)
	{
		if (IEOKPNCALDK == null)
		{
			return 0u;
		}
		if (!IEOKPNCALDK.TryGetValue(AIPHNELEOAM, out var value))
		{
			return 0u;
		}
		if (!value.TryGetValue(FGBALLEPPIP, out var value2))
		{
			return 0u;
		}
		return (uint)value2;
	}

	private void OIDFIHGELOG(uint AIPHNELEOAM, uint FGBALLEPPIP)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(6000u, AIPHNELEOAM, FGBALLEPPIP);
	}

	public void HIEEPMPIBJD()
	{
		KEFBFNNGOAA.Clear();
		IEOKPNCALDK.Clear();
	}

	private void NKBFIHAMDFO(OCNBKHKMHJH FJIJPJEHALB)
	{
	}

	private void BCBBFCJDAON(DGPGMFBODPF FJIJPJEHALB)
	{
		foreach (GBBAEOKNILL item in FJIJPJEHALB.JHOGGGKIDGI)
		{
			if (!IEOKPNCALDK.TryGetValue(item.DMIOBCMDCGG, out var value))
			{
				value = new Dictionary<uint, ulong>(10);
				IEOKPNCALDK.set_Item(item.DMIOBCMDCGG, value);
			}
			value.set_Item(item.HCJPPENCLFB, (ulong)FJIJPJEHALB.DLNMMODBIIJ);
			OIDFIHGELOG(item.DMIOBCMDCGG, item.HCJPPENCLFB);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(6012u, null, null);
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IFKKPPAFJBL>(AFKDMDMGOAJ.MsgScPlayerCounterSync, MKNBBKAFKIF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<GKMJMAIFENK>(AFKDMDMGOAJ.MsgScPlayerCounterDel, IONBKMHPMEB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DGPGMFBODPF>(AFKDMDMGOAJ.MsgScPlayerStatusCounterSync, BCBBFCJDAON);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<DPIPHFFNHMM>(AFKDMDMGOAJ.MsgScPlayerStatusCounterDel, KGJECKBDPBE);
	}

	private uint IBHMCIPOBGC(BHFNFDCHJAA.GKKCNDOIEDH.ANIBOMOMAHP INBEPFFJIJG)
	{
		if (INBEPFFJIJG == null)
		{
			return 0u;
		}
		if (INBEPFFJIJG.IBIIBPHPJPB == BHFNFDCHJAA.GKKCNDOIEDH.ANIBOMOMAHP.EAEHMGMLPGI.Summary)
		{
			return INBEPFFJIJG.DJFLDIGDAMB;
		}
		if (INBEPFFJIJG.IBIIBPHPJPB == BHFNFDCHJAA.GKKCNDOIEDH.ANIBOMOMAHP.EAEHMGMLPGI.Continuous)
		{
			return INBEPFFJIJG.LEGEIGPMPAO;
		}
		if (INBEPFFJIJG.IBIIBPHPJPB == BHFNFDCHJAA.GKKCNDOIEDH.ANIBOMOMAHP.EAEHMGMLPGI.Max)
		{
			return INBEPFFJIJG.ECFJNJHLJDG;
		}
		return 0u;
	}

	public void GHNKODOKPCA(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		GMNJEJMNOOF dKMPBDOFJNA = new GMNJEJMNOOF();
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, JJKNCOLEFOO);
	}

	private void MKNBBKAFKIF(IFKKPPAFJBL FJIJPJEHALB)
	{
		if (FJIJPJEHALB.BMFAOGJCOKA == null)
		{
			return;
		}
		foreach (BHFNFDCHJAA item in FJIJPJEHALB.BMFAOGJCOKA)
		{
			PANJBCOMHBP.Clear();
			uint num = IBHMCIPOBGC(item.JHMIBOOBGDB.DLNMMODBIIJ);
			int key = (int)item.BJHIGAPDGBP;
			if (!KEFBFNNGOAA.ContainsKey(key))
			{
				KEFBFNNGOAA.set_Item(key, new Dictionary<uint, uint>(10));
			}
			RepeatedField<BHFNFDCHJAA.GKKCNDOIEDH.JGHCLIGKDCJ> repeatedField = item.JHOGGGKIDGI;
			if (repeatedField != null)
			{
				for (int i = 0; i < repeatedField.Count; i++)
				{
					BHFNFDCHJAA.GKKCNDOIEDH.JGHCLIGKDCJ jGHCLIGKDCJ = repeatedField[i];
					if (jGHCLIGKDCJ != null)
					{
						if (!IEOKPNCALDK.TryGetValue((uint)jGHCLIGKDCJ.DMIOBCMDCGG, out var value))
						{
							value = new Dictionary<uint, ulong>(10);
							IEOKPNCALDK.set_Item((uint)jGHCLIGKDCJ.DMIOBCMDCGG, value);
						}
						KEFBFNNGOAA.get_Item(key).set_Item(jGHCLIGKDCJ.HCJPPENCLFB, (uint)jGHCLIGKDCJ.DMIOBCMDCGG);
						value.set_Item(jGHCLIGKDCJ.HCJPPENCLFB, (ulong)num);
						PANJBCOMHBP.Add(jGHCLIGKDCJ.HCJPPENCLFB);
						OIDFIHGELOG((uint)jGHCLIGKDCJ.DMIOBCMDCGG, jGHCLIGKDCJ.HCJPPENCLFB);
					}
				}
			}
			foreach (uint item2 in KEFBFNNGOAA.get_Item(key).Keys.ToList())
			{
				if (!PANJBCOMHBP.Contains(item2))
				{
					uint num2 = KEFBFNNGOAA.get_Item(key).get_Item(item2);
					uint num3 = item2;
					LoggerHelper.Info("清除计数器" + num2 + " " + item2);
					KEFBFNNGOAA.Remove((int)num3);
					if (IEOKPNCALDK.TryGetValue(num2, out var value2) && value2.ContainsKey(num3))
					{
						value2.Remove(num3);
						OIDFIHGELOG(num2, num3);
					}
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(6012u, null, null);
	}

	private void IONBKMHPMEB(GKMJMAIFENK FJIJPJEHALB)
	{
		if (IEOKPNCALDK.TryGetValue(FJIJPJEHALB.DMIOBCMDCGG, out var value) && value.ContainsKey(FJIJPJEHALB.HCJPPENCLFB))
		{
			value.Remove(FJIJPJEHALB.HCJPPENCLFB);
			OIDFIHGELOG(FJIJPJEHALB.DMIOBCMDCGG, FJIJPJEHALB.HCJPPENCLFB);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(6012u, null, null);
	}

	private void KGJECKBDPBE(DPIPHFFNHMM FJIJPJEHALB)
	{
		if (IEOKPNCALDK.TryGetValue(FJIJPJEHALB.DMIOBCMDCGG, out var value) && value.ContainsKey(FJIJPJEHALB.HCJPPENCLFB))
		{
			value.Remove(FJIJPJEHALB.HCJPPENCLFB);
			OIDFIHGELOG(FJIJPJEHALB.DMIOBCMDCGG, FJIJPJEHALB.HCJPPENCLFB);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(6012u, null, null);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IFKKPPAFJBL>(AFKDMDMGOAJ.MsgScPlayerCounterSync, MKNBBKAFKIF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<GKMJMAIFENK>(AFKDMDMGOAJ.MsgScPlayerCounterDel, IONBKMHPMEB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DGPGMFBODPF>(AFKDMDMGOAJ.MsgScPlayerStatusCounterSync, BCBBFCJDAON);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<DPIPHFFNHMM>(AFKDMDMGOAJ.MsgScPlayerStatusCounterDel, KGJECKBDPBE);
	}

	public uint IBHMCIPOBGC(DHBLIJOFKJI AIPHNELEOAM, uint FGBALLEPPIP)
	{
		return IBHMCIPOBGC((uint)AIPHNELEOAM, FGBALLEPPIP);
	}
}
