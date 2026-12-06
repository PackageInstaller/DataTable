using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;

public class KCHOONPEFCI : MHBKGGJEDMD
{
	private AVG3DCommand_CharacterVisible MPNKLEBEGAK;

	private List<string> FMJLDDEIGBM = new List<string>();

	public bool BLMAOJBOADE;

	public KCHOONPEFCI(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			MPNKLEBEGAK = KILDIENPFIK as AVG3DCommand_CharacterVisible;
			FMJLDDEIGBM = MPNKLEBEGAK.characterNames;
			BLMAOJBOADE = MPNKLEBEGAK.visible;
		}
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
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
		foreach (string item in FMJLDDEIGBM)
		{
			KABEFJGNOMD.IEMJPCPOJKP.IGADDKADIDP(item, BLMAOJBOADE);
		}
	}
}
