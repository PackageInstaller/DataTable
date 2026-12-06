using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class HLDEPIPLHCH
{
	[CompilerGenerated]
	private sealed class PHLGFEINDBL
	{
		public uint collectType;

		public PHLGFEINDBL()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal int NIBIJKONFFG(MFIGHDBBMCJ _)
		{
			return HNHHJAMOCMG(collectType);
		}
	}

	private static AJKNCHEJGEA IGGJIGCDGHA;

	public static int HNHHJAMOCMG(uint JGHNOBAKAKE)
	{
		CHODPMCJLBO dataById = LKPKEOCIFAI.EPGCKDBGPPF.GetDataById(5L);
		if (dataById != null && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(dataById.AKJFLNJEBCF))
		{
			return 0;
		}
		FMBDIDPGHCG dataById2 = LKPKEOCIFAI.AGEIGNIDLLF.GetDataById(JGHNOBAKAKE);
		if (dataById2 != null)
		{
			for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
			{
				uint eKJGADMFLCP = dataById2.BJHIGAPDGBP[i];
				if (LKGFFAKKIEM(eKJGADMFLCP) && Singleton<AccountNetCmdHandler>.Instance.MOLJJPNBNEJ(eKJGADMFLCP))
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public static void MGMEINMJFLM(uint EKJGADMFLCP)
	{
		string jOKMLKMJMFD = JCMFDADMGFG(LKPKEOCIFAI.CDBCLLDBKOA.GetDataById(EKJGADMFLCP).JGHNOBAKAKE);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
	}

	public static void DOHDINJABKO()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1046u, AFGNJCCDKBN);
		List<FMBDIDPGHCG> list = LKPKEOCIFAI.AGEIGNIDLLF.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			string jOKMLKMJMFD = JCMFDADMGFG(list.get_Item(i).BDIADAMEEDL);
			Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ(jOKMLKMJMFD);
		}
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
			IGGJIGCDGHA = null;
		}
	}

	private static void AFGNJCCDKBN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xAE*/;
	}

	private static void PBLCIBDIOBI()
	{
		long count = LKPKEOCIFAI.AGEIGNIDLLF.Count;
		for (int i = 0; i < count; i++)
		{
			string jOKMLKMJMFD = JCMFDADMGFG(LKPKEOCIFAI.AGEIGNIDLLF.GetDataByIndex(i).BDIADAMEEDL);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN(jOKMLKMJMFD);
		}
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		uint num2 = NJLJGIPKOMP.MLKPLLMDONJ() - num;
		if (IGGJIGCDGHA != null)
		{
			IGGJIGCDGHA.OFCHJEBIIKP();
		}
		IGGJIGCDGHA = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num2, (object _) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xAE*/;
		});
	}

	public HLDEPIPLHCH()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static void PMLDIIGMKLI()
	{
		List<FMBDIDPGHCG> list = LKPKEOCIFAI.AGEIGNIDLLF.GetList();
		CHODPMCJLBO dataById = LKPKEOCIFAI.EPGCKDBGPPF.GetDataById(5L);
		for (int i = 0; i < list.Count; i++)
		{
			PHLGFEINDBL CS_0024_003C_003E8__locals3 = new PHLGFEINDBL();
			CS_0024_003C_003E8__locals3.collectType = list.get_Item(i).BDIADAMEEDL;
			string jOKMLKMJMFD = JCMFDADMGFG(CS_0024_003C_003E8__locals3.collectType);
			Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB(jOKMLKMJMFD, (MFIGHDBBMCJ _) => HNHHJAMOCMG(CS_0024_003C_003E8__locals3.collectType), dataById.AKJFLNJEBCF);
		}
		Singleton<MessageSystemEx>.Instance.AddListener(1046u, AFGNJCCDKBN);
		PBLCIBDIOBI();
	}

	public static bool LKGFFAKKIEM(uint EKJGADMFLCP)
	{
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		CELONHEICEF dataById = LKPKEOCIFAI.CDBCLLDBKOA.GetDataById(EKJGADMFLCP);
		DFKIFNDGCDC dataById2 = LKPKEOCIFAI.CPHPFDMEIKK.GetDataById(dataById.EOBBHLLGECD);
		if (dataById2 == null || dataById2.HDFOBDNJFEI != 0)
		{
			return false;
		}
		bool flag = false;
		if (dataById2.PAPJDGEPNMB == 101)
		{
			flag = dataById.KOOEIFPHDED < num;
			if (!flag && dataById.FJFPDMPPPNJ < num)
			{
				uint num2 = Singleton<AccountNetCmdHandler>.Instance.IBNKKCGBOPB();
				uint num3 = num2 / 100;
				uint num4 = num2 - num3 * 100;
				DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(num);
				if (num3 < dateTime.Month)
				{
					flag = true;
				}
				else if (dateTime.Month == num3 && num4 < dateTime.Day)
				{
					flag = true;
				}
			}
		}
		else
		{
			flag = dataById.DPNEGCDHJHI < num;
		}
		return flag;
	}

	public static string JCMFDADMGFG(uint MGNDHCFGNMO)
	{
		return $"Main/Archives/ArchivesCenterAtlas/Archives_FestivalCare/FestivalCareTab{MGNDHCFGNMO}";
	}
}
