using AVG3D.Common;
using AVG3DSystem;

public class DIOEGHKJIFN : MHBKGGJEDMD
{
	private AVG3DCommand_GlobalCharacterLookAt KPPNJPLAMCC;

	public KNBFPKMPLLC PFKJHAGIIGK;

	public uint JCJGNCDKBAD;

	public DIOEGHKJIFN(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			KPPNJPLAMCC = KILDIENPFIK as AVG3DCommand_GlobalCharacterLookAt;
			PFKJHAGIIGK = KPPNJPLAMCC.lookAtType;
			JCJGNCDKBAD = KPPNJPLAMCC.lookAtGlobalSpeed;
		}
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.JDINLKAPMLI(this);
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
		KABEFJGNOMD.IEMJPCPOJKP.CNEBJGOLNIA(PFKJHAGIIGK);
	}
}
