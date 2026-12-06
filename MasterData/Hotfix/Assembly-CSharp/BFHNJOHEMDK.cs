using System.Collections.Generic;
using System.Text;

public static class BFHNJOHEMDK
{
	private static readonly HashSet<uint> BHIHKDCOJBJ = new HashSet<uint>();

	private static readonly HashSet<uint> BAIIIKGEJBN = new HashSet<uint>();

	private static readonly StringBuilder DPAKBFLLFLM = new StringBuilder();

	private static readonly StringBuilder BJEOGFEPMMK = new StringBuilder(96);

	private static JJBIPDIFJAP NDKFGEJIGME;

	public static int NBLCLCCFDGN => BHIHKDCOJBJ.Count;

	public static JJBIPDIFJAP BEPHKBFMLCJ => NDKFGEJIGME;

	public static bool ICJNMJHADKE => (NDKFGEJIGME & JJBIPDIFJAP.Discard) != 0;

	public static void JPDPCHPBBIA(uint[] PHANBIPJLDP)
	{
		BHIHKDCOJBJ.Clear();
		if (PHANBIPJLDP == null)
		{
			return;
		}
		for (int i = 0; i < PHANBIPJLDP.Length; i++)
		{
			if (PHANBIPJLDP[i] != 0)
			{
				BHIHKDCOJBJ.Add(PHANBIPJLDP[i]);
			}
		}
	}

	public static void NIJCKENBIHJ()
	{
		BHIHKDCOJBJ.Clear();
		NDKFGEJIGME = JJBIPDIFJAP.None;
		if (BAIIIKGEJBN.Count > 0)
		{
			BAIIIKGEJBN.Clear();
			AMKGKOGLAGF.OFFNFILLFHB();
		}
	}

	public static void MAAAGKBIEOF(uint[] PHANBIPJLDP)
	{
		BAIIIKGEJBN.Clear();
		if (PHANBIPJLDP != null)
		{
			for (int i = 0; i < PHANBIPJLDP.Length; i++)
			{
				if (PHANBIPJLDP[i] != 0)
				{
					BAIIIKGEJBN.Add(PHANBIPJLDP[i]);
				}
			}
		}
		if (BAIIIKGEJBN.Count > 0 && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide))
		{
			DPAKBFLLFLM.Clear();
			foreach (uint item in BAIIIKGEJBN)
			{
				DPAKBFLLFLM.Append(item).Append(' ');
			}
		}
		AMKGKOGLAGF.OFFNFILLFHB();
	}

	public static string DNPADPBJIKE()
	{
		BJEOGFEPMMK.Clear();
		BJEOGFEPMMK.Append("交互拦截=").Append(BHIHKDCOJBJ.Count).Append(" 条");
		if (BHIHKDCOJBJ.Count > 0)
		{
			BJEOGFEPMMK.Append(" [");
			bool flag = true;
			foreach (uint item in BHIHKDCOJBJ)
			{
				if (!flag)
				{
					BJEOGFEPMMK.Append(' ');
				}
				flag = false;
				BJEOGFEPMMK.Append(item);
			}
			BJEOGFEPMMK.Append(']');
		}
		BJEOGFEPMMK.Append(" 背包动作拦截=").Append((NDKFGEJIGME == JJBIPDIFJAP.None) ? "无" : NDKFGEJIGME.ToString());
		return BJEOGFEPMMK.ToString();
	}

	public static bool GPINJKGCFKN(NOIBENINIII DKCCIKDMMLJ)
	{
		if (BHIHKDCOJBJ.Count == 0 || DKCCIKDMMLJ == null)
		{
			return false;
		}
		CGKHNJMOKCF eECLMFDFDOC = DKCCIKDMMLJ.EECLMFDFDOC;
		if (eECLMFDFDOC != null)
		{
			return BHIHKDCOJBJ.Contains(eECLMFDFDOC.KDILAFCPNBE);
		}
		return false;
	}

	public static void EAHCNBPOBNN(JJBIPDIFJAP BCDLGENOHEG)
	{
		NDKFGEJIGME = BCDLGENOHEG;
	}

	public static bool LHINNHIHNPD(uint OPKGGMEDAML)
	{
		if (OPKGGMEDAML != 0 && BAIIIKGEJBN.Count > 0)
		{
			return BAIIIKGEJBN.Contains(OPKGGMEDAML);
		}
		return false;
	}

	public static bool GCMEBJMCLBO(JJBIPDIFJAP EKKHGACDHMG)
	{
		return (NDKFGEJIGME & EKKHGACDHMG) != 0;
	}
}
