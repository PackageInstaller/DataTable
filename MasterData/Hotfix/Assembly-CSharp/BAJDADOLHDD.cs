using AVG3D.Common;
using AVG3DSystem;

public class BAJDADOLHDD : MHBKGGJEDMD
{
	private AVG3DCommand_ChangeAudioVolume HLDCNLJHIOL;

	public string MHCLLDKNEPE;

	public string HEBLKCKHGKI;

	public float CCKHCDELPPB = 2f;

	public float NGIIIJKBPKB = 1f;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (!string.IsNullOrEmpty(HEBLKCKHGKI))
		{
			KABEFJGNOMD.EEIOAOJHJIA.DEIOFPKNACI(MHCLLDKNEPE, HEBLKCKHGKI, NGIIIJKBPKB, CCKHCDELPPB, 0f);
		}
		else
		{
			KABEFJGNOMD.EEIOAOJHJIA.FLJKKDKPDPB(MHCLLDKNEPE, NGIIIJKBPKB, CCKHCDELPPB, 0f);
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

	public BAJDADOLHDD(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			HLDCNLJHIOL = KILDIENPFIK as AVG3DCommand_ChangeAudioVolume;
			MHCLLDKNEPE = HLDCNLJHIOL.groupName;
			HEBLKCKHGKI = HLDCNLJHIOL.audioName;
			CCKHCDELPPB = HLDCNLJHIOL.fadeTime;
			NGIIIJKBPKB = HLDCNLJHIOL.volume;
		}
	}
}
