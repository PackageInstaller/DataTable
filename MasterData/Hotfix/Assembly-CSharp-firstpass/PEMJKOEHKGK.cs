using System.Collections.Generic;
using UnityEngine;

public static class PEMJKOEHKGK
{
	public static LayerMask BPAJMGCNGID(this LayerMask PLCBPNIOECB, params string[] FCOMBLHLGKC)
	{
		return ~((int)(LayerMask)(~(int)PLCBPNIOECB) | (int)DDBGGHLGOGE(FCOMBLHLGKC));
	}

	public static string[] POMFDCACCCP(this LayerMask PLCBPNIOECB)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < 32; i++)
		{
			int num = 1 << i;
			if (((int)PLCBPNIOECB & num) == num)
			{
				string text = LayerMask.LayerToName(i);
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(text);
				}
			}
		}
		return list.ToArray();
	}

	public static LayerMask DDBGGHLGOGE(params string[] FCOMBLHLGKC)
	{
		LayerMask layerMask = 0;
		foreach (string layerName in FCOMBLHLGKC)
		{
			layerMask = (int)layerMask | (1 << LayerMask.NameToLayer(layerName));
		}
		return layerMask;
	}

	public static string EBCCPGNFFOP(this LayerMask PLCBPNIOECB)
	{
		return PLCBPNIOECB.EBCCPGNFFOP(", ");
	}

	public static LayerMask AODGOPFOPAA(params int[] MPKAJCILCMD)
	{
		LayerMask layerMask = 0;
		foreach (int num in MPKAJCILCMD)
		{
			layerMask = (int)layerMask | (1 << num);
		}
		return layerMask;
	}

	public static LayerMask DLDMGPDEHPM(this LayerMask PLCBPNIOECB)
	{
		return ~(int)PLCBPNIOECB;
	}

	public static int[] BLFHCMHLIOM(this LayerMask PLCBPNIOECB)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 32; i++)
		{
			int num = 1 << i;
			if (((int)PLCBPNIOECB & num) == num)
			{
				list.Add(i);
			}
		}
		return list.ToArray();
	}

	public static LayerMask KNDJNAKKNOK(this LayerMask PLCBPNIOECB, params string[] FCOMBLHLGKC)
	{
		return (int)PLCBPNIOECB | (int)DDBGGHLGOGE(FCOMBLHLGKC);
	}

	public static bool IFJABGMAMOB(LayerMask BCDLGENOHEG, int MOOIAKONNFG)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public static string EBCCPGNFFOP(this LayerMask PLCBPNIOECB, string ALICHOHGIJI)
	{
		return string.Join(ALICHOHGIJI, PLCBPNIOECB.POMFDCACCCP());
	}

	public static LayerMask CPHAJOBJLKL(params int[] MPKAJCILCMD)
	{
		return AODGOPFOPAA(MPKAJCILCMD);
	}

	public static LayerMask CPHAJOBJLKL(params string[] FCOMBLHLGKC)
	{
		return DDBGGHLGOGE(FCOMBLHLGKC);
	}
}
