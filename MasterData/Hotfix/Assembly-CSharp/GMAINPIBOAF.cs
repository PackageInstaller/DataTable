using System.Collections.Generic;
using LogEngine;

public class GMAINPIBOAF
{
	private struct DHIJGLEFJAE
	{
		public CHFJNEDOHBN FHHHHHIMABG;

		public long BKAHDCCPEHL;

		public long JIOKLLGBMKC;

		public HDPDJDOBKMG.DALJMFMALNK.HBBCNLFPDNJ PKLHLHFFCLD;
	}

	private uint IMMJDDPMPDO;

	private long OCFEEOEPOME;

	private long JIOKLLGBMKC;

	private Dictionary<uint, DHIJGLEFJAE> PIKOGAPGMNE = new Dictionary<uint, DHIJGLEFJAE>();

	public uint EEIHHPDOLBF => IMMJDDPMPDO;

	public long INGKKACELNO => OCFEEOEPOME;

	public long OLHCEDOOEKK => JIOKLLGBMKC;

	public long FPKOPCLJIMD(uint PFNPEEJGDCC)
	{
		if (PIKOGAPGMNE.TryGetValue(PFNPEEJGDCC, out var value))
		{
			return value.BKAHDCCPEHL;
		}
		return 0L;
	}

	public long NKBBKDHHIKK(uint PFNPEEJGDCC)
	{
		return PIKOGAPGMNE.get_Item(PFNPEEJGDCC).JIOKLLGBMKC;
	}

	public void MCJNLPJANPB(HDPDJDOBKMG FGFDEEDIBAO)
	{
		COHMLBBEAAI dataById = LKPKEOCIFAI.AKJMEJBOFGL.GetDataById(FGFDEEDIBAO.GICFPAGICGE);
		if (dataById == null)
		{
			LoggerHelper.Error($"[CyclePlan]给定的stageId({FGFDEEDIBAO.GICFPAGICGE})在配表中不存在，将不处理该stage的数据");
			return;
		}
		if (!PIKOGAPGMNE.TryGetValue(FGFDEEDIBAO.BNFMIPDHKBK, out var value))
		{
			value = default;
		}
		value.FHHHHHIMABG = dataById.BHOIKAIOJIH;
		value.BKAHDCCPEHL = FGFDEEDIBAO.OLFFCCHBKAN;
		value.JIOKLLGBMKC = FGFDEEDIBAO.OLHCEDOOEKK;
		value.PKLHLHFFCLD = FGFDEEDIBAO.OFCHBADIANN;
		PIKOGAPGMNE.set_Item(FGFDEEDIBAO.BNFMIPDHKBK, value);
	}

	public long CDFALAHGAJK(uint PFNPEEJGDCC)
	{
		if (PIKOGAPGMNE.TryGetValue(PFNPEEJGDCC, out var value))
		{
			return value.JIOKLLGBMKC;
		}
		return 0L;
	}

	public long BACEIALPNEC(CHFJNEDOHBN FHHHHHIMABG)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = 0L;
		foreach (KeyValuePair<uint, DHIJGLEFJAE> item in PIKOGAPGMNE)
		{
			DHIJGLEFJAE value = item.Value;
			if (value.FHHHHHIMABG == FHHHHHIMABG && value.JIOKLLGBMKC >= num && (num2 <= 0 || value.JIOKLLGBMKC < num2))
			{
				num2 = value.JIOKLLGBMKC;
			}
		}
		return num2;
	}

	public long OIDKLDBLBPD(uint PFNPEEJGDCC)
	{
		return PIKOGAPGMNE.get_Item(PFNPEEJGDCC).BKAHDCCPEHL;
	}

	public CHFJNEDOHBN AMFMJOJDOMF(uint PFNPEEJGDCC)
	{
		if (PIKOGAPGMNE.TryGetValue(PFNPEEJGDCC, out var value))
		{
			return value.FHHHHHIMABG;
		}
		return CHFJNEDOHBN.None;
	}

	public void DGHOOJPNBPD(JNDFKOPLJAE GLJCEGGBFHC)
	{
		IMMJDDPMPDO = GLJCEGGBFHC.GLKDHFFBLPE;
		OCFEEOEPOME = GLJCEGGBFHC.OLFFCCHBKAN;
		JIOKLLGBMKC = GLJCEGGBFHC.OLHCEDOOEKK;
	}

	public HDPDJDOBKMG.DALJMFMALNK.HBBCNLFPDNJ GPOPFEKPNML(uint PFNPEEJGDCC)
	{
		if (PIKOGAPGMNE.TryGetValue(PFNPEEJGDCC, out var value))
		{
			return value.PKLHLHFFCLD;
		}
		return HDPDJDOBKMG.DALJMFMALNK.HBBCNLFPDNJ.None;
	}
}
