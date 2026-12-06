using System.Runtime.CompilerServices;

public class PLEMMPGGDLL : CDOCGMCGJEP
{
	[CompilerGenerated]
	private CEHLJPFLKEE HFAOPKBADHC__BackingField;

	[CompilerGenerated]
	private DKKCLPNLJGG KCPDNMOHDOB__BackingField;

	[CompilerGenerated]
	private StageSide HKJMBPOCFAK__BackingField;

	public CEHLJPFLKEE BHJJHABHLIL
	{
		[CompilerGenerated]
		get
		{
			return HFAOPKBADHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HFAOPKBADHC__BackingField = value;
		}
	}

	public DKKCLPNLJGG AMAINBNGKAK
	{
		[CompilerGenerated]
		get
		{
			return KCPDNMOHDOB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCPDNMOHDOB__BackingField = value;
		}
	}

	public StageSide HPMLIOLJFFH
	{
		[CompilerGenerated]
		get
		{
			return HKJMBPOCFAK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKJMBPOCFAK__BackingField = value;
		}
	}

	public void MHNDHHHNDFB(string[] FCMKJABEDAA, DKKCLPNLJGG FJPEDDJOIPP)
	{
		AMAINBNGKAK = FJPEDDJOIPP;
		BHJJHABHLIL = CEHLJPFLKEE.AnyStageRoundStart;
		if (FCMKJABEDAA.Length > 1 && !string.IsNullOrEmpty(FCMKJABEDAA[1]) && int.TryParse(FCMKJABEDAA[1], out var result))
		{
			HPMLIOLJFFH = (StageSide)result;
		}
	}

	public void GCOIBHGFMOC()
	{
	}
}
