using System.Collections.Generic;

public class AKJIOJFGFDE
{
	public uint BPLLBFJMJIC;

	public List<GJPCONOGLHH> IBBMHJNHDDI;

	public List<GJPCONOGLHH> IBEILACHEEF;

	public static OBINOKFIDEO JGBNPKLBHKK(string OFCANFNGNME)
	{
		if (!(OFCANFNGNME == "property"))
		{
			if (OFCANFNGNME == "item")
			{
				return OBINOKFIDEO.Item;
			}
			return OBINOKFIDEO.None;
		}
		return OBINOKFIDEO.Property;
	}

	public static AKJIOJFGFDE MBJEKCKOAJM(KHBKEKOODOE OIACPGFHFKJ)
	{
		AKJIOJFGFDE aKJIOJFGFDE = new AKJIOJFGFDE();
		aKJIOJFGFDE.BPLLBFJMJIC = OIACPGFHFKJ.IHCHOJFOAAJ;
		if (OIACPGFHFKJ.EEPMKMCFANM != null && OIACPGFHFKJ.EEPMKMCFANM.Count > 0)
		{
			aKJIOJFGFDE.IBBMHJNHDDI = new List<GJPCONOGLHH>();
			OBINOKFIDEO pAPJDGEPNMB = JGBNPKLBHKK(OIACPGFHFKJ.PLACILCFEGI);
			foreach (KeyValuePair<uint, uint> item in OIACPGFHFKJ.EEPMKMCFANM)
			{
				aKJIOJFGFDE.IBBMHJNHDDI.Add(GJPCONOGLHH.PLNLFKLHGAI(pAPJDGEPNMB, item.Key, item.Value));
			}
		}
		if (OIACPGFHFKJ.EDDHHJDMMAA != null && OIACPGFHFKJ.EDDHHJDMMAA.Count > 0)
		{
			aKJIOJFGFDE.IBEILACHEEF = new List<GJPCONOGLHH>();
			OBINOKFIDEO pAPJDGEPNMB2 = JGBNPKLBHKK(OIACPGFHFKJ.JIMIAKLFLKN);
			foreach (KeyValuePair<uint, uint> item2 in OIACPGFHFKJ.EDDHHJDMMAA)
			{
				aKJIOJFGFDE.IBEILACHEEF.Add(GJPCONOGLHH.PLNLFKLHGAI(pAPJDGEPNMB2, item2.Key, item2.Value));
			}
		}
		return aKJIOJFGFDE;
	}

	public AKJIOJFGFDE()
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
}
