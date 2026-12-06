using System.Collections.Generic;

public class JNJGMKLLICE
{
	public uint EJNJEKKMDMC;

	public uint IDCDOBMGOKG;

	public uint HGDCIDANMCL;

	public uint NDOJOCLFNJM;

	public uint HFECNFHCGGM;

	public uint DCLAJKEOCMC;

	public uint FPLPCCIOLMC()
	{
		EJNJEKKMDMC = 0u;
		EJNJEKKMDMC |= HFECNFHCGGM << 16;
		EJNJEKKMDMC |= NDOJOCLFNJM << 7;
		EJNJEKKMDMC |= DCLAJKEOCMC;
		return EJNJEKKMDMC;
	}

	public JNJGMKLLICE(uint MKCJOCBBDMM)
	{
		KADCAENJOCG(MKCJOCBBDMM);
	}

	public JNJGMKLLICE()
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
				if (dataById2 == null || dataById2.LIHMGAABBDM != dataById.CHFEJNCMAAF)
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

	public void KADCAENJOCG(uint MKCJOCBBDMM)
	{
		EJNJEKKMDMC = MKCJOCBBDMM;
		HFECNFHCGGM = MKCJOCBBDMM >> 16;
		NDOJOCLFNJM = (MKCJOCBBDMM >> 7) & 0x1FF;
		DCLAJKEOCMC = MKCJOCBBDMM & 0x7F;
		FOIOJMIOPJE();
	}
}
