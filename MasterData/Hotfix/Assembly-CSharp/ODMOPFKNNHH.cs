using System;
using System.Runtime.CompilerServices;
using LitJson;

public class ODMOPFKNNHH : CBMJPGFPLMM
{
	public sealed class BKLPHDOKIEC
	{
		[CompilerGenerated]
		private string BPIDOPKGMCK__BackingField = "string";

		[CompilerGenerated]
		private string OKCJANNEIFN__BackingField = string.Empty;

		[CompilerGenerated]
		private string GHGJLHOCCBP__BackingField = string.Empty;

		[CompilerGenerated]
		private string CHLDCHCLPEG__BackingField = string.Empty;

		[CompilerGenerated]
		private JsonData NEEBBMGPBFL__BackingField;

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

		public string GGJPKHGAGKD
		{
			[CompilerGenerated]
			get
			{
				return CHLDCHCLPEG__BackingField;
			}
			[CompilerGenerated]
			set
			{
				CHLDCHCLPEG__BackingField = value;
			}
		}

		public JsonData DNKINNAGKKE
		{
			[CompilerGenerated]
			get
			{
				return NEEBBMGPBFL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				NEEBBMGPBFL__BackingField = value;
			}
		}
	}

	public static readonly string FGKBDPGEDFA = "blackboard_int_value_compare_condition";

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.IIHDKEOFGGI(FGKBDPGEDFA, new ODMOPFKNNHH()) ?? (-1);
	}

	public static int CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ, out BPCEEJMMFJF FJPEDDJOIPP)
	{
		FJPEDDJOIPP = null;
		BKLPHDOKIEC bKLPHDOKIEC = LNOMHKBHGLK(EANBKMBGOBJ);
		if (string.IsNullOrEmpty(bKLPHDOKIEC.OMLJOLDNBOE))
		{
			return -1;
		}
		if (string.IsNullOrEmpty(bKLPHDOKIEC.GGJPKHGAGKD))
		{
			return -5;
		}
		string text = bKLPHDOKIEC.GGJPKHGAGKD.Trim();
		switch (text)
		{
		default:
			return -6;
		case "<":
		case "<=":
		case "==":
		case ">=":
		case ">":
		{
			if (bKLPHDOKIEC.DNKINNAGKKE == null)
			{
				return -5;
			}
			decimal dKHAJKOJBHF;
			try
			{
				dKHAJKOJBHF = decimal.Parse(bKLPHDOKIEC.DNKINNAGKKE.ToString());
			}
			catch
			{
				return -6;
			}
			string text2 = bKLPHDOKIEC.BFPDEPBEOAK?.ToLowerInvariant() ?? "string";
			if (text2 == "string")
			{
				FJPEDDJOIPP = new BPCEEJMMFJF(bKLPHDOKIEC.OMLJOLDNBOE, text, dKHAJKOJBHF);
				return 0;
			}
			if (text2 == "type")
			{
				if (string.IsNullOrEmpty(bKLPHDOKIEC.CMMFBMMHNPD))
				{
					return -3;
				}
				Type type = Type.GetType(bKLPHDOKIEC.CMMFBMMHNPD);
				if (type == null)
				{
					return -4;
				}
				FJPEDDJOIPP = new BPCEEJMMFJF(type, bKLPHDOKIEC.OMLJOLDNBOE, text, dKHAJKOJBHF);
				return 0;
			}
			return -2;
		}
		}
	}

	public ODMOPFKNNHH()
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

	public BPIGECPAGPF CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ)
	{
		if (CPHAJOBJLKL(NAPOICNDPCB, EANBKMBGOBJ, out var FJPEDDJOIPP) != 0)
		{
			return null;
		}
		return FJPEDDJOIPP;
	}

	private static BKLPHDOKIEC LNOMHKBHGLK(JsonData GLMFLEDLPEK)
	{
		BKLPHDOKIEC bKLPHDOKIEC = new BKLPHDOKIEC();
		if (GLMFLEDLPEK == null)
		{
			return bKLPHDOKIEC;
		}
		if (GLMFLEDLPEK.Keys.Contains("mode"))
		{
			bKLPHDOKIEC.BFPDEPBEOAK = GLMFLEDLPEK.get_Item("mode")?.ToString() ?? bKLPHDOKIEC.BFPDEPBEOAK;
		}
		if (GLMFLEDLPEK.Keys.Contains("key"))
		{
			bKLPHDOKIEC.OMLJOLDNBOE = GLMFLEDLPEK.get_Item("key")?.ToString() ?? bKLPHDOKIEC.OMLJOLDNBOE;
		}
		if (GLMFLEDLPEK.Keys.Contains("blackboard_type"))
		{
			bKLPHDOKIEC.CMMFBMMHNPD = GLMFLEDLPEK.get_Item("blackboard_type")?.ToString() ?? bKLPHDOKIEC.CMMFBMMHNPD;
		}
		if (GLMFLEDLPEK.Keys.Contains("operator"))
		{
			bKLPHDOKIEC.GGJPKHGAGKD = GLMFLEDLPEK.get_Item("operator")?.ToString() ?? bKLPHDOKIEC.GGJPKHGAGKD;
		}
		if (GLMFLEDLPEK.Keys.Contains("value"))
		{
			bKLPHDOKIEC.DNKINNAGKKE = GLMFLEDLPEK.get_Item("value");
		}
		return bKLPHDOKIEC;
	}
}
