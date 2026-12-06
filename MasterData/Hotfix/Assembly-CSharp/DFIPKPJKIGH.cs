using AVG3D.Common;
using AVG3DSystem;
using UnityEngine;

public class DFIPKPJKIGH : MHBKGGJEDMD
{
	private AVG3DCommand_CameraNoise PFMEILLMJGC;

	private GameObject NEKGPHCCMAB;

	public string FNKAKKHCMEF;

	public Vector3 NJGAMFFALEM;

	public float KIGNHLECCPB = 1f;

	public float CKNOEHJLFNG = 1f;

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

	public new bool PIPFPHLHFGG()
	{
		return true;
	}

	public override void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
	}

	public DFIPKPJKIGH(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			PFMEILLMJGC = KILDIENPFIK as AVG3DCommand_CameraNoise;
			FNKAKKHCMEF = PFMEILLMJGC.cameraNodeName;
			NJGAMFFALEM = new Vector3(PFMEILLMJGC.pivotOffsetX, PFMEILLMJGC.pivotOffsetY, PFMEILLMJGC.pivotOffsetZ);
			KIGNHLECCPB = PFMEILLMJGC.frequencyGain;
			CKNOEHJLFNG = PFMEILLMJGC.amplitudeGain;
		}
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		KABEFJGNOMD.GGADMIEBMAC.CEGNNLGAJLK(new AVG3DVirtualCameraManager.JDODJMIDLPG(FNKAKKHCMEF, NJGAMFFALEM, KIGNHLECCPB, CKNOEHJLFNG));
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
	}

	public new void OIABGGFHNCL()
	{
	}
}
