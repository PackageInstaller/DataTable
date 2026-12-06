using AVG3D.Common;
using AVG3DSystem;

public class EIFCGDNDGAF : MHBKGGJEDMD
{
	private AVG3DCommand_StopAudio GDDAEKMPPHA;

	public string MHCLLDKNEPE;

	public string HEBLKCKHGKI;

	public float MKNABCFNJPM;

	public EIFCGDNDGAF(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			GDDAEKMPPHA = KILDIENPFIK as AVG3DCommand_StopAudio;
			MHCLLDKNEPE = GDDAEKMPPHA.groupName;
			HEBLKCKHGKI = GDDAEKMPPHA.audioName;
			MKNABCFNJPM = GDDAEKMPPHA.fadeOutTime;
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (!string.IsNullOrEmpty(HEBLKCKHGKI))
		{
			KABEFJGNOMD.EEIOAOJHJIA.BEFNMNLMCHN(MHCLLDKNEPE, HEBLKCKHGKI, MKNABCFNJPM, 0f);
		}
		else
		{
			KABEFJGNOMD.EEIOAOJHJIA.KNBHKGAKJKM(MHCLLDKNEPE, MKNABCFNJPM, 0f);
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
}
