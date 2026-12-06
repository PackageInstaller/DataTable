using System;
using System.Collections.Generic;
using GF2.Data;

public class KJPIAEMBNHH
{
	public KJPIAEMBNHH()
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

	public static int FFIDHACCMIF(PCODPEIDJAH GGFOLDAAPCK, DNBMAADLBOI BOMMCHGBNFA, DevelopProperty PAPJDGEPNMB)
	{
		return FDAKBOHHNLM(GGFOLDAAPCK.FOFDDIEMHCJ, BOMMCHGBNFA.FOFDDIEMHCJ, PAPJDGEPNMB);
	}

	public static int FFIDHACCMIF(int DGPPOOEPCPP, int JJDBINEHHEK, int NNLBDHIEKMO, DevelopProperty PAPJDGEPNMB)
	{
		float num = 0f;
		DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(JJDBINEHHEK);
		float num2 = DHCBOKOAOOE.DBCGCFFKLEO(LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DGPPOOEPCPP).FOFDDIEMHCJ, PAPJDGEPNMB);
		num = DHCBOKOAOOE.DBCGCFFKLEO(dataById.FOFDDIEMHCJ, PAPJDGEPNMB);
		float num3 = num2 * (num * 0.001f) + (float)NNLBDHIEKMO;
		num3 = ((!(Math.Abs(num3 - (float)(int)num3) <= 0.001f)) ? ((float)GFMath.CeilToInt(num3)) : ((float)(int)num3));
		if (Math.Abs(num3 - (float)(int)num3) <= 0.001f)
		{
			return (int)num3;
		}
		return GFMath.CeilToInt(num3);
	}

	public static int FDAKBOHHNLM(uint MOHPEKJPAOP, uint IBEPJNNHFHF, DevelopProperty PAPJDGEPNMB, bool IJHECKOLGMO, List<uint> EMNEKGKIMMK = null)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		num = DHCBOKOAOOE.DBCGCFFKLEO(MOHPEKJPAOP, PAPJDGEPNMB);
		if (!IJHECKOLGMO)
		{
			num2 = DHCBOKOAOOE.DBCGCFFKLEO(IBEPJNNHFHF, PAPJDGEPNMB);
			num3 = num * (num2 * 0.001f);
		}
		else
		{
			num3 = num;
		}
		if (EMNEKGKIMMK != null)
		{
			foreach (uint item in EMNEKGKIMMK)
			{
				num3 += (float)DHCBOKOAOOE.DBCGCFFKLEO(item, PAPJDGEPNMB);
			}
		}
		if (Math.Abs(num3 - (float)(int)num3) <= 0.001f)
		{
			return (int)num3;
		}
		return GFMath.CeilToInt(num3);
	}

	public static int FDAKBOHHNLM(uint MOHPEKJPAOP, uint IBEPJNNHFHF, DevelopProperty PAPJDGEPNMB)
	{
		float num = 0f;
		float num2 = DHCBOKOAOOE.DBCGCFFKLEO(MOHPEKJPAOP, PAPJDGEPNMB);
		num = DHCBOKOAOOE.DBCGCFFKLEO(IBEPJNNHFHF, PAPJDGEPNMB);
		float num3 = num2 * (num * 0.001f);
		if (Math.Abs(num3 - (float)(int)num3) <= 0.001f)
		{
			return (int)num3;
		}
		return GFMath.CeilToInt(num3);
	}

	public static int[] HNPCDGGFGLG(int DGPPOOEPCPP, int JJDBINEHHEK, DevelopProperty[] EFEMECHHBMC)
	{
		DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(JJDBINEHHEK);
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DGPPOOEPCPP);
		int[] array = new int[EFEMECHHBMC.Length];
		for (int i = 0; i < EFEMECHHBMC.Length; i++)
		{
			array[i] = FFIDHACCMIF(dataById2, dataById, EFEMECHHBMC[i]);
		}
		return array;
	}

	public static int FFIDHACCMIF(int DGPPOOEPCPP, int JJDBINEHHEK, DevelopProperty PAPJDGEPNMB)
	{
		DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(JJDBINEHHEK);
		return FFIDHACCMIF(LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(DGPPOOEPCPP), dataById, PAPJDGEPNMB);
	}
}
