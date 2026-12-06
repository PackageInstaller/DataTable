using System;
using System.Runtime.CompilerServices;
using LitJson;

public class DKPDNFLBLGI : CBMJPGFPLMM
{
	public sealed class HHIPMDBMGNF
	{
		[CompilerGenerated]
		private string BPIDOPKGMCK__BackingField = "string";

		[CompilerGenerated]
		private string OKCJANNEIFN__BackingField = string.Empty;

		[CompilerGenerated]
		private string GHGJLHOCCBP__BackingField = string.Empty;

		public string BFPDEPBEOAK
		{
			[CompilerGenerated]
			get
			{
				return BPIDOPKGMCK__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BPIDOPKGMCK__BackingField = value;
			}
		}

		public string OMLJOLDNBOE
		{
			[CompilerGenerated]
			get
			{
				return OKCJANNEIFN__BackingField;
			}
			[CompilerGenerated]
			set
			{
				OKCJANNEIFN__BackingField = value;
			}
		}

		public string CMMFBMMHNPD
		{
			[CompilerGenerated]
			get
			{
				return GHGJLHOCCBP__BackingField;
			}
			[CompilerGenerated]
			set
			{
				GHGJLHOCCBP__BackingField = value;
			}
		}
	}

	public static readonly string FGKBDPGEDFA = "blackboard_key_exist_condition";

	public static int CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ, out AJKIMAIGHID FJPEDDJOIPP)
	{
		FJPEDDJOIPP = null;
		HHIPMDBMGNF hHIPMDBMGNF = LNOMHKBHGLK(EANBKMBGOBJ);
		if (string.IsNullOrEmpty(hHIPMDBMGNF.OMLJOLDNBOE))
		{
			return -1;
		}
		string text = hHIPMDBMGNF.BFPDEPBEOAK?.ToLowerInvariant() ?? "string";
		if (text == "string")
		{
			FJPEDDJOIPP = new AJKIMAIGHID(hHIPMDBMGNF.OMLJOLDNBOE);
			return 0;
		}
		if (text == "type")
		{
			if (string.IsNullOrEmpty(hHIPMDBMGNF.CMMFBMMHNPD))
			{
				return -3;
			}
			Type type = Type.GetType(hHIPMDBMGNF.CMMFBMMHNPD);
			if (type == null)
			{
				return -4;
			}
			FJPEDDJOIPP = new AJKIMAIGHID(type, hHIPMDBMGNF.OMLJOLDNBOE);
			return 0;
		}
		return -2;
	}

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.IIHDKEOFGGI(FGKBDPGEDFA, new DKPDNFLBLGI()) ?? (-1);
	}

	public DKPDNFLBLGI()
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

	private static HHIPMDBMGNF LNOMHKBHGLK(JsonData GLMFLEDLPEK)
	{
		HHIPMDBMGNF hHIPMDBMGNF = new HHIPMDBMGNF();
		if (GLMFLEDLPEK == null)
		{
			return hHIPMDBMGNF;
		}
		if (GLMFLEDLPEK.Keys.Contains("mode"))
		{
			hHIPMDBMGNF.BFPDEPBEOAK = GLMFLEDLPEK.get_Item("mode")?.ToString() ?? hHIPMDBMGNF.BFPDEPBEOAK;
		}
		if (GLMFLEDLPEK.Keys.Contains("key"))
		{
			hHIPMDBMGNF.OMLJOLDNBOE = GLMFLEDLPEK.get_Item("key")?.ToString() ?? hHIPMDBMGNF.OMLJOLDNBOE;
		}
		if (GLMFLEDLPEK.Keys.Contains("blackboard_type"))
		{
			hHIPMDBMGNF.CMMFBMMHNPD = GLMFLEDLPEK.get_Item("blackboard_type")?.ToString() ?? hHIPMDBMGNF.CMMFBMMHNPD;
		}
		return hHIPMDBMGNF;
	}

	public BPIGECPAGPF CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ)
	{
		if (CPHAJOBJLKL(NAPOICNDPCB, EANBKMBGOBJ, out var FJPEDDJOIPP) != 0)
		{
			return null;
		}
		return FJPEDDJOIPP;
	}
}
