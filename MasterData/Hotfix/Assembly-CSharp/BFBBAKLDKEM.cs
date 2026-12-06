using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class BFBBAKLDKEM
{
	private static readonly char[] FLAMIHONOPA = new char[4] { ',', ';', '|', ' ' };

	private readonly Dictionary<string, string> FCBPBFMBPGL = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private readonly List<string> JDLBKDECKCD = new List<string>();

	[CompilerGenerated]
	private readonly NOIBENINIII EBEBFCCPAAI__BackingField;

	[CompilerGenerated]
	private readonly NOIBENINIII EAAKCCPJALE__BackingField;

	[CompilerGenerated]
	private readonly POHFKDOAKPA IEHBDECBLPJ__BackingField;

	[CompilerGenerated]
	private readonly GDAAKJNLGEB IICMKGFFPDK__BackingField;

	[CompilerGenerated]
	private readonly uint COGCIELHMDB__BackingField;

	[CompilerGenerated]
	private readonly uint AILLHONAAEE__BackingField;

	[CompilerGenerated]
	private readonly uint IKDMDDGNALC__BackingField;

	[CompilerGenerated]
	private readonly uint DHAHBAHOFFG__BackingField;

	[CompilerGenerated]
	private readonly uint ENPDAHBEIDE__BackingField;

	[CompilerGenerated]
	private readonly string JMOEHPICPEJ__BackingField;

	[CompilerGenerated]
	private readonly string DOCEIIEKMGH__BackingField;

	public NOIBENINIII KNKKPAIPJGC
	{
		[CompilerGenerated]
		get
		{
			return EBEBFCCPAAI__BackingField;
		}
	}

	public NOIBENINIII DLDBBPBFGFI
	{
		[CompilerGenerated]
		get
		{
			return EAAKCCPJALE__BackingField;
		}
	}

	public POHFKDOAKPA ABFIBOMEJBN
	{
		[CompilerGenerated]
		get
		{
			return IEHBDECBLPJ__BackingField;
		}
	}

	public GDAAKJNLGEB BIJBHFFLLCI
	{
		[CompilerGenerated]
		get
		{
			return IICMKGFFPDK__BackingField;
		}
	}

	public uint FCILFNOMKLC
	{
		[CompilerGenerated]
		get
		{
			return COGCIELHMDB__BackingField;
		}
	}

	public uint PMOCHBFCGAP
	{
		[CompilerGenerated]
		get
		{
			return AILLHONAAEE__BackingField;
		}
	}

	public uint BJJDGJBHGNC
	{
		[CompilerGenerated]
		get
		{
			return IKDMDDGNALC__BackingField;
		}
	}

	public uint EHNCKPDDCGG
	{
		[CompilerGenerated]
		get
		{
			return DHAHBAHOFFG__BackingField;
		}
	}

	public uint OJCCLPHJJGB
	{
		[CompilerGenerated]
		get
		{
			return ENPDAHBEIDE__BackingField;
		}
	}

	public string OCKOGBBIHKM
	{
		[CompilerGenerated]
		get
		{
			return JMOEHPICPEJ__BackingField;
		}
	}

	public string JENGONLLMDN
	{
		[CompilerGenerated]
		get
		{
			return DOCEIIEKMGH__BackingField;
		}
	}

	public BFBBAKLDKEM(NOIBENINIII KECECONMDIC, NOIBENINIII OLIOHPIGCIM, GDAAKJNLGEB PNPEFKDPOMP)
	{
		EBEBFCCPAAI__BackingField = KECECONMDIC;
		EAAKCCPJALE__BackingField = OLIOHPIGCIM;
		IEHBDECBLPJ__BackingField = KECECONMDIC?.ABFIBOMEJBN;
		IICMKGFFPDK__BackingField = PNPEFKDPOMP;
		COGCIELHMDB__BackingField = PNPEFKDPOMP?.FCILFNOMKLC ?? 0;
		AILLHONAAEE__BackingField = PNPEFKDPOMP?.PMOCHBFCGAP ?? 0;
		IKDMDDGNALC__BackingField = PNPEFKDPOMP?.BJJDGJBHGNC ?? 0;
		DHAHBAHOFFG__BackingField = PNPEFKDPOMP?.EHNCKPDDCGG ?? 0;
		string text = CHDKCDBCJMC(PNPEFKDPOMP?.DCGNCDLIACG, PNPEFKDPOMP?.IOGMBOPFLKG, out var OMDPMFDBGBO);
		ENPDAHBEIDE__BackingField = OMDPMFDBGBO;
		JMOEHPICPEJ__BackingField = Enum.GetName(typeof(HLMIIOLGMIA), OMDPMFDBGBO);
		DOCEIIEKMGH__BackingField = text;
		FHKKBFMHHGA(text);
	}

	private static string CHDKCDBCJMC(string HMCKGIABEOB, string MCDKMEHEKGH, out uint OMDPMFDBGBO)
	{
		OMDPMFDBGBO = 0u;
		if (string.IsNullOrWhiteSpace(HMCKGIABEOB))
		{
			return string.Empty;
		}
		string[] array = HMCKGIABEOB.Split(FLAMIHONOPA, StringSplitOptions.RemoveEmptyEntries);
		string[] array2 = (string.IsNullOrEmpty(MCDKMEHEKGH) ? Array.Empty<string>() : MCDKMEHEKGH.Split('|'));
		for (int i = 0; i < array.Length; i++)
		{
			if (uint.TryParse(array[i].Trim(), out OMDPMFDBGBO) && OMDPMFDBGBO != 0)
			{
				if (i >= array2.Length)
				{
					return string.Empty;
				}
				return array2[i].Trim();
			}
		}
		OMDPMFDBGBO = 0u;
		return string.Empty;
	}

	public bool OOODBPBGDHP(string JJHIEGJDPCP, out int IMBDBDFDNLH)
	{
		IMBDBDFDNLH = 0;
		if (HPLEJNFMHJN(JJHIEGJDPCP, out var IMBDBDFDNLH2))
		{
			return int.TryParse(IMBDBDFDNLH2, out IMBDBDFDNLH);
		}
		return false;
	}

	public bool JLLDHKPBOFH(string JJHIEGJDPCP, out uint IMBDBDFDNLH)
	{
		IMBDBDFDNLH = 0u;
		if (HPLEJNFMHJN(JJHIEGJDPCP, out var IMBDBDFDNLH2))
		{
			return uint.TryParse(IMBDBDFDNLH2, out IMBDBDFDNLH);
		}
		return false;
	}

	public bool OPPPJGOIMOO(out uint IMBDBDFDNLH)
	{
		IMBDBDFDNLH = 0u;
		for (int i = 0; i < JDLBKDECKCD.Count; i++)
		{
			if (uint.TryParse(JDLBKDECKCD.get_Item(i), out IMBDBDFDNLH))
			{
				return true;
			}
		}
		return false;
	}

	private void FHKKBFMHHGA(string BLBAOLKJKLI)
	{
		if (string.IsNullOrEmpty(BLBAOLKJKLI))
		{
			return;
		}
		string[] array = BLBAOLKJKLI.Split(new char[2] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (text.Length == 0)
			{
				continue;
			}
			int num = text.IndexOf('=');
			if (num < 0)
			{
				num = text.IndexOf(':');
			}
			if (num > 0)
			{
				string text2 = text.Substring(0, num).Trim();
				string text3 = text.Substring(num + 1).Trim();
				if (text2.Length > 0)
				{
					FCBPBFMBPGL.set_Item(text2, text3);
				}
				if (text3.Length > 0)
				{
					JDLBKDECKCD.Add(text3);
				}
			}
			else
			{
				JDLBKDECKCD.Add(text);
			}
		}
	}

	public bool HPLEJNFMHJN(string JJHIEGJDPCP, out string IMBDBDFDNLH)
	{
		return FCBPBFMBPGL.TryGetValue(JJHIEGJDPCP, out IMBDBDFDNLH);
	}
}
