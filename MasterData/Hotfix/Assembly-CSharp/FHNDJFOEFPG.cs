using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;

public class FHNDJFOEFPG : IEPFKEEGEJL
{
	public AJEBFKPKAJC.CHIFFEONFIL[] NGKDJOAJPGD;

	private uint[] FLGPJONFENF;

	private uint[] BGNNIGDFHIH;

	public KDELHMBLKLJ NLCEOGLCJCH => KDELHMBLKLJ.Option;

	public PLKECIHLBIN.BHAPJBELFAJ KDBFDIGHFGD(int JFDBEBMJNEE)
	{
		if (FLGPJONFENF == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= FLGPJONFENF.Length)
		{
			return null;
		}
		if (FLGPJONFENF[JFDBEBMJNEE] == 0)
		{
			return null;
		}
		PJEOBCOMBGA dataById = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(FLGPJONFENF[JFDBEBMJNEE]);
		if (dataById == null)
		{
			return null;
		}
		if (dataById.JNCBNFNDCDE == 0)
		{
			return null;
		}
		return new PLKECIHLBIN.BHAPJBELFAJ
		{
			NLCEOGLCJCH = 0u,
			AFGJDJJPBKG = true,
			GPCAEFFCAME = Singleton<AccountNetCmdHandler>.Instance.IKBOHPBGJCE(),
			MOLMKCBPIAH = Singleton<AccountNetCmdHandler>.Instance.GetName(),
			NGKDJOAJPGD = MCMDOCNFDEG.OFPLFDOMLNN(dataById.JNCBNFNDCDE)
		};
	}

	public PLICNDBDEPL[] JGMAPEFDFGN(int JFDBEBMJNEE)
	{
		if (FLGPJONFENF == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= FLGPJONFENF.Length)
		{
			return null;
		}
		if (FLGPJONFENF[JFDBEBMJNEE] == 0)
		{
			return null;
		}
		PJEOBCOMBGA dataById = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(FLGPJONFENF[JFDBEBMJNEE]);
		if (dataById.LGIMEGHNOFE == null || dataById.LGIMEGHNOFE.Length == 0)
		{
			return null;
		}
		PLICNDBDEPL[] array = new PLICNDBDEPL[dataById.LGIMEGHNOFE.Length];
		for (int i = 0; i < dataById.LGIMEGHNOFE.Length; i++)
		{
			IHABAGBBKKB dataById2 = LKPKEOCIFAI.PAKMBFKGGIE.GetDataById(dataById.LGIMEGHNOFE[i]);
			if (dataById2 != null)
			{
				array[i] = new PLICNDBDEPL(dataById2);
			}
		}
		return array;
	}

	public uint LFENCDKBIDN(int JFDBEBMJNEE)
	{
		if (BGNNIGDFHIH == null || JFDBEBMJNEE < 0 || JFDBEBMJNEE >= BGNNIGDFHIH.Length)
		{
			return 0u;
		}
		return BGNNIGDFHIH[JFDBEBMJNEE];
	}

	public FHNDJFOEFPG(uint EBIKBKEKOHI, RepeatedField<uint> EGDBNFCGDDA, RepeatedField<uint> CCCJCOGNNGJ)
	{
		IKNJDCOHGPN iKNJDCOHGPN = IKNJDCOHGPN.GMBACJEEACH();
		NGKDJOAJPGD = new AJEBFKPKAJC.CHIFFEONFIL[EGDBNFCGDDA.Count];
		FLGPJONFENF = new uint[EGDBNFCGDDA.Count];
		for (int i = 0; i < NGKDJOAJPGD.Length; i++)
		{
			PJEOBCOMBGA dataById = LKPKEOCIFAI.FKMCHMJMMPJ.GetDataById(EGDBNFCGDDA[i]);
			if (dataById != null)
			{
				FLGPJONFENF[i] = dataById.MCJABGGPMHB;
				AJEBFKPKAJC.CHIFFEONFIL cHIFFEONFIL = new AJEBFKPKAJC.CHIFFEONFIL
				{
					JGHOMMNALCB = i,
					GOLAOIABNFD = MCMDOCNFDEG.FJBCIEPNGJF(dataById),
					NGKDJOAJPGD = MCMDOCNFDEG.OHPFKNONIJL(dataById),
					MIGCHIKPBIL = dataById.FKJOIOICOPO,
					PCPFALMGEFF = iKNJDCOHGPN.KDLMMKDBNIE.JFBBMIBOFBA(EBIKBKEKOHI, dataById.MCJABGGPMHB)
				};
				NGKDJOAJPGD[i] = cHIFFEONFIL;
			}
		}
		if (CCCJCOGNNGJ == null || CCCJCOGNNGJ.Count <= 0)
		{
			return;
		}
		if (CCCJCOGNNGJ.Count == 3)
		{
			BGNNIGDFHIH = new uint[CCCJCOGNNGJ.Count];
			for (int j = 0; j < CCCJCOGNNGJ.Count; j++)
			{
				BGNNIGDFHIH[j] = CCCJCOGNNGJ[j];
			}
		}
		else
		{
			LoggerHelper.Error($"事件{EBIKBKEKOHI}的后续事件配置不正确，请策划检查表格配置！");
		}
	}
}
