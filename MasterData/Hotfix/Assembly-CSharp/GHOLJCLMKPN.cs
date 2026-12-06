using AVG3D.Common;
using AVG3DSystem;

public class GHOLJCLMKPN : MHBKGGJEDMD
{
	private AVG3DCommand_CharacterLookAt DHEOEPLJDHC;

	public string EEOJANDGDGI;

	public string FDPFLMLGKMJ;

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
	}

	public GHOLJCLMKPN(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			DHEOEPLJDHC = KILDIENPFIK as AVG3DCommand_CharacterLookAt;
			EEOJANDGDGI = DHEOEPLJDHC.characterName;
			FDPFLMLGKMJ = DHEOEPLJDHC.targetName;
			if (JGEJNDODHIP.FNGCCMMKDEK(FDPFLMLGKMJ))
			{
				FDPFLMLGKMJ = "";
			}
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

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		AVG3DCharacterManager.DJAKHOIDGCE bLBAOLKJKLI = new AVG3DCharacterManager.DJAKHOIDGCE(EEOJANDGDGI, FDPFLMLGKMJ);
		KABEFJGNOMD.IEMJPCPOJKP.HEGFGEDBGPP(bLBAOLKJKLI);
	}
}
