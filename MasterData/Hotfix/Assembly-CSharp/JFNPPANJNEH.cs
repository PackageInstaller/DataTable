using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class JFNPPANJNEH
{
	private class GBMOMBEONHL
	{
		[CompilerGenerated]
		private string JHHEMJFIEMP__BackingField;

		[CompilerGenerated]
		private string KCFHGOJABHK__BackingField;

		[CompilerGenerated]
		private string GDBFFIJNJIF__BackingField;

		private string MJLOJFKOEED
		{
			[CompilerGenerated]
			get
			{
				return JHHEMJFIEMP__BackingField;
			}
			[CompilerGenerated]
			set
			{
				JHHEMJFIEMP__BackingField = value;
			}
		}

		private string ODABMLGKIBL
		{
			[CompilerGenerated]
			get
			{
				return KCFHGOJABHK__BackingField;
			}
			[CompilerGenerated]
			set
			{
				KCFHGOJABHK__BackingField = value;
			}
		}

		private string JEGNINLBILA
		{
			[CompilerGenerated]
			get
			{
				return GDBFFIJNJIF__BackingField;
			}
			[CompilerGenerated]
			set
			{
				GDBFFIJNJIF__BackingField = value;
			}
		}

		public bool BKOOEELFODE(JCIAMGCFHOD LFINFBDFFJP)
		{
			if (!string.IsNullOrEmpty(MJLOJFKOEED) || !string.IsNullOrEmpty(LFINFBDFFJP.MJLOJFKOEED))
			{
				return MJLOJFKOEED == LFINFBDFFJP.MJLOJFKOEED;
			}
			if (ODABMLGKIBL == LFINFBDFFJP.ODABMLGKIBL)
			{
				return JEGNINLBILA == LFINFBDFFJP.JEGNINLBILA;
			}
			return false;
		}

		public GBMOMBEONHL(JCIAMGCFHOD LFINFBDFFJP)
		{
			MJLOJFKOEED = LFINFBDFFJP.MJLOJFKOEED;
			ODABMLGKIBL = LFINFBDFFJP.ODABMLGKIBL;
			JEGNINLBILA = LFINFBDFFJP.JEGNINLBILA;
		}
	}

	[CompilerGenerated]
	private sealed class AIMOFGPCAMF
	{
		public JCIAMGCFHOD selection;

		public AIMOFGPCAMF()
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

		internal bool JDFKKKENBDB(GBMOMBEONHL x)
		{
			return x.BKOOEELFODE(selection);
		}
	}

	private List<GBMOMBEONHL> BBDDJFOGABC = new List<GBMOMBEONHL>();

	private const string NJLBAKKOJDM = "Alaways";

	public string BLFEEBACAFL
	{
		get
		{
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Read out of bounds.*/;
		}
	}

	public bool BKOOEELFODE(JCIAMGCFHOD LFINFBDFFJP)
	{
		AIMOFGPCAMF CS_0024_003C_003E8__locals3 = new AIMOFGPCAMF();
		CS_0024_003C_003E8__locals3.selection = LFINFBDFFJP;
		if (CS_0024_003C_003E8__locals3.selection.MJLOJFKOEED == "Alaways")
		{
			return false;
		}
		return BBDDJFOGABC.Find((GBMOMBEONHL x) => x.BKOOEELFODE(CS_0024_003C_003E8__locals3.selection)) != null;
	}

	public void AKHINCPIMIJ(JCIAMGCFHOD LFINFBDFFJP)
	{
		if (!(LFINFBDFFJP.MJLOJFKOEED == "Alaways") && !BKOOEELFODE(LFINFBDFFJP))
		{
			BBDDJFOGABC.Add(new GBMOMBEONHL(LFINFBDFFJP));
		}
	}
}
