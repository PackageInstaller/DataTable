using System.Runtime.CompilerServices;

public class PCPENOFPLPC : PJCELPHPCIL
{
	[CompilerGenerated]
	private uint LIILAFGFHPO__BackingField;

	[CompilerGenerated]
	private uint HKBEKBJAKKN__BackingField;

	public override bool CCMOBHOJGFE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public uint GIFGMMPAGIO
	{
		[CompilerGenerated]
		get
		{
			return LIILAFGFHPO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LIILAFGFHPO__BackingField = value;
		}
	}

	public uint LFONIKJHNML
	{
		[CompilerGenerated]
		get
		{
			return HKBEKBJAKKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKBEKBJAKKN__BackingField = value;
		}
	}

	public void DNNMFJCEJLK(uint IHCHOJFOAAJ)
	{
		GIFGMMPAGIO = IHCHOJFOAAJ;
		APCNMHNNPCK dataById = LKPKEOCIFAI.CEDDDADLFOO.GetDataById(IHCHOJFOAAJ);
		if (dataById != null)
		{
			LFONIKJHNML = dataById.JBCIIOFOBAC;
		}
	}

	public override void NIJCKENBIHJ()
	{
	}

	public override void LPGHBBNLIFA()
	{
	}
}
