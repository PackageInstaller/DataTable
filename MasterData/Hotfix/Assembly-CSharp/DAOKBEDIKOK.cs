using AVG3D.Common;
using AVG3DSystem;

public class DAOKBEDIKOK : MHBKGGJEDMD
{
	private AVG3DCommand_CharacterTransform LEMIPLKBOFF;

	public string EEOJANDGDGI;

	public float PLMGEHDBGHL;

	public float DICDPMKDPDN;

	public float BIHMLNMMIFD;

	public int EGGEFINGMOK;

	public float NLEPJEHDPIN = 1f;

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
	}

	public DAOKBEDIKOK(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			LEMIPLKBOFF = KILDIENPFIK as AVG3DCommand_CharacterTransform;
			EEOJANDGDGI = LEMIPLKBOFF.characterName;
			PLMGEHDBGHL = LEMIPLKBOFF.posX;
			DICDPMKDPDN = LEMIPLKBOFF.posY;
			BIHMLNMMIFD = LEMIPLKBOFF.posZ;
			EGGEFINGMOK = LEMIPLKBOFF.angleY;
			NLEPJEHDPIN = LEMIPLKBOFF.scale;
			if (NLEPJEHDPIN == 0f)
			{
				NLEPJEHDPIN = 1f;
			}
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		AVG3DCharacterManager.NLDJPJDOOFH bLBAOLKJKLI = new AVG3DCharacterManager.NLDJPJDOOFH(EEOJANDGDGI, PLMGEHDBGHL, DICDPMKDPDN, BIHMLNMMIFD, EGGEFINGMOK, NLEPJEHDPIN);
		KABEFJGNOMD.MIAELJHKMCK.CBDBOHBGBKP(EEOJANDGDGI);
		KABEFJGNOMD.IEMJPCPOJKP.MPOIKDBDDDD(bLBAOLKJKLI);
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
