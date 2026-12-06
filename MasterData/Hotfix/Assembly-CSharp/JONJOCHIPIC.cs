using AVG3D.Common;
using AVG3DSystem;

public class JONJOCHIPIC : MHBKGGJEDMD
{
	private AVG3DCommand_BlackScreenProgress LICLBLIFMOB;

	public GJKELFNADJN.BFIKAEIDBMH FGHDBFPCJAN;

	public float BPOOOJKFIIG;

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

	public JONJOCHIPIC(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			LICLBLIFMOB = KILDIENPFIK as AVG3DCommand_BlackScreenProgress;
			FGHDBFPCJAN = LICLBLIFMOB.loadingAnimType;
			BPOOOJKFIIG = LICLBLIFMOB.totalDuration;
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		KABEFJGNOMD.CAEHMHJDEHC.NANAJEAKAKP = BPOOOJKFIIG;
		KABEFJGNOMD.CAEHMHJDEHC.NKKFKONBHFF = FGHDBFPCJAN;
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.NFJENPGJEOJ(this);
	}
}
