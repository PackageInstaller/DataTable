using System;
using System.Collections.Generic;
using System.IO;
using Framework.Runtime;

public class COJIDHABEIF
{
	private EGGNIAMMHCH NFLGABABCKE;

	private IDMGFFMDLMH DPLIHPNOJFO;

	private string JOKIMEMBHFL;

	private void MPPMDBPKEKK(ref Dictionary<string, BINBOHGKFMG> NPECEMPLKLC, ref Dictionary<string, BINBOHGKFMG> HHDOMBCKBOK)
	{
		if (string.IsNullOrEmpty(JOKIMEMBHFL) || !File.Exists(JOKIMEMBHFL))
		{
			return;
		}
		foreach (string item in File.ReadLines(JOKIMEMBHFL))
		{
			string[] array = item.Split('#');
			string text = array[0];
			long ePFEHJOOPNG = long.Parse(array[2]);
			BINBOHGKFMG value = new BINBOHGKFMG
			{
				BPOBEPCMNIC = text,
				EPFEHJOOPNG = ePFEHJOOPNG,
				DHJJFJMHEAJ = array[1]
			};
			if (text.EndsWith("gf", StringComparison.Ordinal))
			{
				HHDOMBCKBOK.Add(text, value);
			}
			else
			{
				NPECEMPLKLC.Add(text, value);
			}
		}
	}

	public void LPGHBBNLIFA(string CHPNDMFJOOB)
	{
		JOKIMEMBHFL = CHPNDMFJOOB;
		FileSystemComponent dJHPIELCLFK = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		NFLGABABCKE = new EGGNIAMMHCH();
		NFLGABABCKE.LPGHBBNLIFA(dJHPIELCLFK);
		DPLIHPNOJFO = new IDMGFFMDLMH();
		DPLIHPNOJFO.LPGHBBNLIFA(dJHPIELCLFK);
	}

	public COJIDHABEIF()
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

	public void GCOIBHGFMOC()
	{
		NFLGABABCKE?.GCOIBHGFMOC();
		DPLIHPNOJFO?.GCOIBHGFMOC();
	}

	public bool EJDNGDNKGOK()
	{
		if (NFLGABABCKE.EJDNGDNKGOK())
		{
			return DPLIHPNOJFO.EJDNGDNKGOK();
		}
		return false;
	}

	public void Start()
	{
		Dictionary<string, BINBOHGKFMG> NPECEMPLKLC = new Dictionary<string, BINBOHGKFMG>();
		Dictionary<string, BINBOHGKFMG> HHDOMBCKBOK = new Dictionary<string, BINBOHGKFMG>();
		MPPMDBPKEKK(ref NPECEMPLKLC, ref HHDOMBCKBOK);
		NFLGABABCKE.Start(NPECEMPLKLC);
		DPLIHPNOJFO.Start(HHDOMBCKBOK);
	}

	public float KIHBECLLEMO()
	{
		if (EJDNGDNKGOK())
		{
			return 1f;
		}
		if (!NFLGABABCKE.JCENEDICKHN() || !DPLIHPNOJFO.JCENEDICKHN())
		{
			return 0f;
		}
		int num = NFLGABABCKE.NAHNMIFFJEH();
		int num2 = NFLGABABCKE.HLODMGCPMIP();
		int num3 = DPLIHPNOJFO.NAHNMIFFJEH();
		int num4 = DPLIHPNOJFO.HLODMGCPMIP();
		if (num2 + num4 == 0)
		{
			return 1f;
		}
		return (float)(num + num3) * 1f / (float)(num2 + num4);
	}
}
