using System.Diagnostics;
using System.Runtime.CompilerServices;

[DebuggerDisplay("{Type.Text}, {Variable.Text}")]
[DebuggerStepThrough]
public class KALLHLOCMJH
{
	[CompilerGenerated]
	private NMACNIOGHKJ GGIBMDEDJKI__BackingField;

	[CompilerGenerated]
	private NMACNIOGHKJ GFHMEJIDFPH__BackingField;

	[CompilerGenerated]
	private bool HDIKLLDDFKA__BackingField;

	public NMACNIOGHKJ NLCEOGLCJCH
	{
		[CompilerGenerated]
		get
		{
			return GGIBMDEDJKI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GGIBMDEDJKI__BackingField = value;
		}
	}

	public NMACNIOGHKJ GCHCBHBKPML
	{
		[CompilerGenerated]
		get
		{
			return GFHMEJIDFPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GFHMEJIDFPH__BackingField = value;
		}
	}

	public bool GHFMPLPDNOL
	{
		[CompilerGenerated]
		get
		{
			return HDIKLLDDFKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HDIKLLDDFKA__BackingField = value;
		}
	}

	public KALLHLOCMJH(NMACNIOGHKJ? PAPJDGEPNMB, NMACNIOGHKJ DCKLJADOBMN)
	{
		GCHCBHBKPML = DCKLJADOBMN;
		GHFMPLPDNOL = PAPJDGEPNMB.HasValue;
		if (PAPJDGEPNMB.HasValue)
		{
			NLCEOGLCJCH = PAPJDGEPNMB.Value;
		}
	}
}
