using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LitJson;

public class FGEICOCPHME : CBMJPGFPLMM
{
	public sealed class NBHGOGNGHKA
	{
		[CompilerGenerated]
		private string JALIADGMGOE__BackingField = string.Empty;

		[CompilerGenerated]
		private JsonData BIJJEAOGPEO__BackingField;

		public string FHPBGECMPLF
		{
			[CompilerGenerated]
			get
			{
				return JALIADGMGOE__BackingField;
			}
			[CompilerGenerated]
			set
			{
				JALIADGMGOE__BackingField = value;
			}
		}

		public JsonData JBPGLKKHFIP
		{
			[CompilerGenerated]
			get
			{
				return BIJJEAOGPEO__BackingField;
			}
			[CompilerGenerated]
			set
			{
				BIJJEAOGPEO__BackingField = value;
			}
		}
	}

	public static readonly string FGKBDPGEDFA = "composite_condition";

	public FGEICOCPHME()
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

	public BPIGECPAGPF CPHAJOBJLKL(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ)
	{
		if (CPHAJOBJLKL(HPAFDLBKJEA, EANBKMBGOBJ, out var FJPEDDJOIPP) != 0)
		{
			return null;
		}
		return FJPEDDJOIPP;
	}

	private static NBHGOGNGHKA LNOMHKBHGLK(JsonData GLMFLEDLPEK)
	{
		NBHGOGNGHKA nBHGOGNGHKA = new NBHGOGNGHKA();
		if (GLMFLEDLPEK == null)
		{
			return nBHGOGNGHKA;
		}
		if (GLMFLEDLPEK.Keys.Contains("composite_condition_type"))
		{
			nBHGOGNGHKA.FHPBGECMPLF = GLMFLEDLPEK.get_Item("composite_condition_type")?.ToString() ?? string.Empty;
		}
		if (GLMFLEDLPEK.Keys.Contains("condition_list"))
		{
			nBHGOGNGHKA.JBPGLKKHFIP = GLMFLEDLPEK.get_Item("condition_list");
		}
		return nBHGOGNGHKA;
	}

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.IIHDKEOFGGI(FGKBDPGEDFA, new FGEICOCPHME()) ?? (-1);
	}

	public static int CPHAJOBJLKL(IServiceProvider HPAFDLBKJEA, JsonData EANBKMBGOBJ, out MNPEGCBCNFM FJPEDDJOIPP)
	{
		FJPEDDJOIPP = null;
		NBHGOGNGHKA nBHGOGNGHKA = LNOMHKBHGLK(EANBKMBGOBJ);
		if (nBHGOGNGHKA.JBPGLKKHFIP == null || !nBHGOGNGHKA.JBPGLKKHFIP.IsArray || nBHGOGNGHKA.JBPGLKKHFIP.Count == 0)
		{
			return -21;
		}
		if (!(HPAFDLBKJEA.GetService(typeof(PHEEPCOGGGB)) is PHEEPCOGGGB pHEEPCOGGGB))
		{
			return -21;
		}
		string text = nBHGOGNGHKA.FHPBGECMPLF?.ToLowerInvariant();
		MNPEGCBCNFM.PCGAPNDNAMA gDOKHMHOCKH;
		if (!(text == "all"))
		{
			if (!(text == "any"))
			{
				return -21;
			}
			gDOKHMHOCKH = MNPEGCBCNFM.PCGAPNDNAMA.Any;
		}
		else
		{
			gDOKHMHOCKH = MNPEGCBCNFM.PCGAPNDNAMA.All;
		}
		List<BPIGECPAGPF> list = new List<BPIGECPAGPF>(nBHGOGNGHKA.JBPGLKKHFIP.Count);
		foreach (JsonData item in (IEnumerable)nBHGOGNGHKA.JBPGLKKHFIP)
		{
			if (item == null || !item.IsObject)
			{
				return -21;
			}
			if (!item.Keys.Contains("condition_type"))
			{
				return -21;
			}
			string lOFOELMBDBM = item.get_Item("condition_type")?.ToString() ?? string.Empty;
			JsonData eANBKMBGOBJ = (item.Keys.Contains("params") ? item.get_Item("params") : new JsonData());
			if (pHEEPCOGGGB.DMIFLEEGBLH(HPAFDLBKJEA, lOFOELMBDBM, eANBKMBGOBJ, out var NBFLHGBNAPM) != 0 || NBFLHGBNAPM == null)
			{
				return -21;
			}
			list.Add(NBFLHGBNAPM);
		}
		FJPEDDJOIPP = new MNPEGCBCNFM(gDOKHMHOCKH, list);
		return 0;
	}
}
