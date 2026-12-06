using AVG3D.Common;
using AVG3DSystem;

public class KNOANNGMLIC : MHBKGGJEDMD
{
	private AVG3DCommand_SkipControl CEKCGDEBENH;

	public string NBDOBDBICMD = "";

	public KNOANNGMLIC(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			CEKCGDEBENH = KILDIENPFIK as AVG3DCommand_SkipControl;
			NBDOBDBICMD = CEKCGDEBENH.skipToIdWhenSkipped;
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		KABEFJGNOMD.BAECKMHJHKB.FHOINIPDFLF.GEMAAPPFMFO(NBDOBDBICMD);
		KABEFJGNOMD.AKCBLNDDJFG();
	}
}
