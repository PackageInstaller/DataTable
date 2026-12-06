using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;

public class JCPLOHLCGEC : MHBKGGJEDMD
{
	private AVG3DCommand_ItemVisible HJPDNNLDIMC;

	private List<uint> JILJGEAKOOP = new List<uint>();

	private bool MDHKHJMLLIM;

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.MJIAOLEMCKF(this);
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
	}

	public JCPLOHLCGEC(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			HJPDNNLDIMC = KILDIENPFIK as AVG3DCommand_ItemVisible;
			JILJGEAKOOP = HJPDNNLDIMC.itemIds;
			MDHKHJMLLIM = HJPDNNLDIMC.visible;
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
		foreach (uint item in JILJGEAKOOP)
		{
			KABEFJGNOMD.BAECKMHJHKB.AHOLKABINKB.HICEPLLGGDI(item, MDHKHJMLLIM);
		}
	}
}
