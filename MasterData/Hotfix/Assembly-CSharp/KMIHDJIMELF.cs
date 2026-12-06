using AVG3D.Common;
using AVG3DSystem;

public class KMIHDJIMELF : MHBKGGJEDMD
{
	private AVG3DCommand_ItemTransform MKKIIJCBDPM;

	private string PJKJJMPGAJL;

	private float FOBCHLIGHGN;

	private float PPPCEEGLPBK;

	private float MGCEJIJFPPP;

	private int LIMOEINBLIB;

	private int IHDPJACOJMO;

	private int HEBMPHIHKBI;

	private float OHCLPPIHFBE = 1f;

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
		DNJMPMJOCIO.LPGDOJELIFL bLBAOLKJKLI = new DNJMPMJOCIO.LPGDOJELIFL(PJKJJMPGAJL, FOBCHLIGHGN, PPPCEEGLPBK, MGCEJIJFPPP, LIMOEINBLIB, IHDPJACOJMO, HEBMPHIHKBI, OHCLPPIHFBE);
		KABEFJGNOMD.BAECKMHJHKB.AHOLKABINKB.ALGGDNHIJGC(bLBAOLKJKLI);
	}

	public KMIHDJIMELF(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			MKKIIJCBDPM = KILDIENPFIK as AVG3DCommand_ItemTransform;
			PJKJJMPGAJL = MKKIIJCBDPM.itemId;
			FOBCHLIGHGN = MKKIIJCBDPM.posX;
			PPPCEEGLPBK = MKKIIJCBDPM.posY;
			MGCEJIJFPPP = MKKIIJCBDPM.posZ;
			LIMOEINBLIB = MKKIIJCBDPM.angleX;
			IHDPJACOJMO = MKKIIJCBDPM.angleY;
			HEBMPHIHKBI = MKKIIJCBDPM.angleZ;
			OHCLPPIHFBE = MKKIIJCBDPM.scale;
			if (OHCLPPIHFBE == 0f)
			{
				OHCLPPIHFBE = 1f;
			}
		}
	}
}
