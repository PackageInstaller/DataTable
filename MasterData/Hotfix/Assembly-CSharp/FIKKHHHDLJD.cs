using System.Runtime.CompilerServices;

public sealed class FIKKHHHDLJD
{
	public readonly uint GMMADNELLDI;

	[CompilerGenerated]
	private BMGOOFHMHNJ CDPPPGFMDLI__BackingField;

	public BMGOOFHMHNJ IFOBGBHAOJF
	{
		[CompilerGenerated]
		get
		{
			return CDPPPGFMDLI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CDPPPGFMDLI__BackingField = value;
		}
	}

	private void OOBMAFNFHCM()
	{
		switch (GMMADNELLDI)
		{
		case 2u:
			IFOBGBHAOJF = BMGOOFHMHNJ.DarkEnemySide;
			break;
		case 0u:
			IFOBGBHAOJF = BMGOOFHMHNJ.DarkNeutralitySide;
			break;
		case 1u:
			IFOBGBHAOJF = BMGOOFHMHNJ.DarkOurSide;
			break;
		}
	}

	public FIKKHHHDLJD(uint GMMADNELLDI)
	{
		this.GMMADNELLDI = GMMADNELLDI;
		OOBMAFNFHCM();
	}
}
