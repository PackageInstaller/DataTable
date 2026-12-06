using System.Collections.Generic;

public static class HJEPBIOCKEG
{
	public static void CGAEKICOKJL(List<LHGNLLPIMOI> OJGIGMPHAON, Dictionary<uint, Dictionary<uint, uint>> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		for (int i = 0; i < OJGIGMPHAON.Count; i++)
		{
			LHGNLLPIMOI lHGNLLPIMOI = OJGIGMPHAON.get_Item(i);
			GPADDNFBDPJ dataById = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(lHGNLLPIMOI.MHLBFDCIHJG);
			if (!PLDNADKNAIA.TryGetValue(dataById.IHCHOJFOAAJ, out var value))
			{
				value = new Dictionary<uint, uint>();
				PLDNADKNAIA.Add(dataById.IHCHOJFOAAJ, value);
			}
			if (value.ContainsKey(dataById.CICBJAGANKJ))
			{
				value.get_Item(dataById.CICBJAGANKJ) += dataById.KPLBBCMGMKJ;
			}
			else
			{
				value.Add(dataById.CICBJAGANKJ, dataById.KPLBBCMGMKJ);
			}
		}
	}

	public static uint NNMKLEOHBHJ(List<uint> JPNKHDOIHPA)
	{
		uint num = 0u;
		for (int i = 0; i < JPNKHDOIHPA.Count; i++)
		{
			IPHGNMLLIOO dataById = LKPKEOCIFAI.PCALIBKFMHA.GetDataById(JPNKHDOIHPA.get_Item(i));
			if (dataById != null && dataById.ONGNCEJOLOF == AHLIHGAKJPJ.ShopGetCoinEvent)
			{
				num += dataById.ILGPMICBHJD;
			}
		}
		return num;
	}

	public static uint HLBBKJLGGBJ(uint HICPEGCMABM, uint OMEGPEHFOKB, uint MPLFCIFJOIB)
	{
		INMIEANCBOC dataById = LKPKEOCIFAI.IPNMHKGEHHO.GetDataById(HICPEGCMABM);
		if (dataById == null)
		{
			return OMEGPEHFOKB;
		}
		if (OMEGPEHFOKB >= dataById.BJHIGAPDGBP.Count)
		{
			return OMEGPEHFOKB;
		}
		for (int i = (int)OMEGPEHFOKB; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			PAANJAKFGPN dataById2 = LKPKEOCIFAI.HDONELDMGAF.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (MPLFCIFJOIB < dataById2.LDKEEPCMIEO)
			{
				return dataById2.LGJIOAFMIFH - 1;
			}
			MPLFCIFJOIB -= dataById2.LDKEEPCMIEO;
		}
		return (uint)dataById.BJHIGAPDGBP.Count;
	}

	public static BCGKPPADEFF HPAMBCHJOGL(uint BBADBPKMNDA, uint OJMENHBDBCD)
	{
		FFCBECIPFNG dataById = LKPKEOCIFAI.MCPMLCHIBPL.GetDataById(BBADBPKMNDA);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			BCGKPPADEFF dataById2 = LKPKEOCIFAI.IMPCBCFLMIB.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2.OLHFFECDNFK == OJMENHBDBCD)
			{
				return dataById2;
			}
		}
		return null;
	}

	public static uint NEABEOBCMGB(List<LHGNLLPIMOI> OJGIGMPHAON)
	{
		uint num = 0u;
		for (int i = 0; i < OJGIGMPHAON.Count; i++)
		{
			LHGNLLPIMOI lHGNLLPIMOI = OJGIGMPHAON.get_Item(i);
			uint num2 = 100u;
			if (lHGNLLPIMOI.OMEBACNCLBF != 0)
			{
				LNBAPPOCIFG dataById = LKPKEOCIFAI.EIAIDILJBDL.GetDataById(lHGNLLPIMOI.OMEBACNCLBF);
				if (dataById != null)
				{
					num2 = 100 - dataById.BDNBLOEGKKA;
				}
			}
			GPADDNFBDPJ dataById2 = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(lHGNLLPIMOI.MHLBFDCIHJG);
			num += dataById2.KLKBGNEDFOE * num2 / 100;
		}
		return num;
	}

	public static void GJLAEHEMBHJ(List<LHGNLLPIMOI> OJGIGMPHAON, Dictionary<uint, uint> FJCKKPPFOEF)
	{
		FJCKKPPFOEF.Clear();
		for (int i = 0; i < OJGIGMPHAON.Count; i++)
		{
			LHGNLLPIMOI lHGNLLPIMOI = OJGIGMPHAON.get_Item(i);
			GPADDNFBDPJ dataById = LKPKEOCIFAI.HINOFCFDEEM.GetDataById(lHGNLLPIMOI.MHLBFDCIHJG);
			if (FJCKKPPFOEF.ContainsKey(dataById.CICBJAGANKJ))
			{
				FJCKKPPFOEF.get_Item(dataById.CICBJAGANKJ) += dataById.KPLBBCMGMKJ;
			}
			else
			{
				FJCKKPPFOEF.Add(dataById.CICBJAGANKJ, dataById.KPLBBCMGMKJ);
			}
		}
	}
}
