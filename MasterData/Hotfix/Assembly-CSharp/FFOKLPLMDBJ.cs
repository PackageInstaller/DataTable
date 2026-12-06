using System.Collections.Generic;
using CommonFrameWork;

public class FFOKLPLMDBJ
{
	public NKONNFBHNPD EJNJEKKMDMC;

	public uint IDCDOBMGOKG;

	public uint HGDCIDANMCL;

	public uint NDOJOCLFNJM;

	public uint HFECNFHCGGM;

	public uint OEEJMMKLOLE;

	public uint DCLAJKEOCMC;

	public FFOKLPLMDBJ()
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

	public void FOIOJMIOPJE()
	{
		HFECNFHCGGM = Singleton<JAFOLEPKFME>.Instance.DDADDHHOIML(OEEJMMKLOLE)?.GCOIMLPPGIH ?? 0;
		if (NDOJOCLFNJM == 0)
		{
			return;
		}
		HDBDOJNLIMC dataById = LKPKEOCIFAI.OFGCGHJPACJ.GetDataById(NDOJOCLFNJM);
		if (dataById == null)
		{
			return;
		}
		List<AGAHMDALJKE> list = LKPKEOCIFAI.AGKFOALJKCC.GetList();
		bool flag = false;
		foreach (AGAHMDALJKE item in list)
		{
			foreach (uint item2 in item.HGDCIDANMCL)
			{
				LEHLFIHMDPK dataById2 = LKPKEOCIFAI.AKFPNKIJMND.GetDataById(item2);
				if (dataById2.LIHMGAABBDM != dataById.CHFEJNCMAAF)
				{
					continue;
				}
				HGDCIDANMCL = dataById2.HGDCIDANMCL;
				foreach (NGGBAOMODNK item3 in LKPKEOCIFAI.JIBMJKOPLEJ.GetList())
				{
					if (item3.EIOGAFCGGAF == dataById2.EIOGAFCGGAF)
					{
						IDCDOBMGOKG = item3.EJOEJOKBFHH;
						break;
					}
				}
				flag = true;
				break;
			}
			if (flag)
			{
				break;
			}
		}
	}

	public FFOKLPLMDBJ(NKONNFBHNPD MKCJOCBBDMM)
	{
		KADCAENJOCG(MKCJOCBBDMM);
	}

	public NKONNFBHNPD FPLPCCIOLMC()
	{
		EJNJEKKMDMC = new NKONNFBHNPD();
		EJNJEKKMDMC.ACIBPBNJPFD = OEEJMMKLOLE;
		EJNJEKKMDMC.BMPKMJAHGJB |= NDOJOCLFNJM << 7;
		EJNJEKKMDMC.BMPKMJAHGJB |= DCLAJKEOCMC;
		return EJNJEKKMDMC;
	}

	public void KADCAENJOCG(NKONNFBHNPD MKCJOCBBDMM)
	{
		EJNJEKKMDMC = MKCJOCBBDMM;
		OEEJMMKLOLE = MKCJOCBBDMM.ACIBPBNJPFD;
		NDOJOCLFNJM = (MKCJOCBBDMM.BMPKMJAHGJB >> 7) & 0x1FF;
		DCLAJKEOCMC = MKCJOCBBDMM.BMPKMJAHGJB & 0x7F;
		FOIOJMIOPJE();
	}
}
