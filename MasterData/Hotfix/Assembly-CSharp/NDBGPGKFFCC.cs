using AVG3D.Common;
using AVG3DSystem;
using Cinemachine;

public class NDBGPGKFFCC : MHBKGGJEDMD
{
	private AVG3DCommand_CameraFOV DOLKFGMGJPG;

	public float LNCKHOIOCCK;

	public override void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
	}

	public new bool PIPFPHLHFGG()
	{
		return true;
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

	public new void OIABGGFHNCL()
	{
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		CinemachineVirtualCamera cinemachineVirtualCamera = KABEFJGNOMD.GGADMIEBMAC.DBENLBAGEDC();
		if (!(cinemachineVirtualCamera == null))
		{
			cinemachineVirtualCamera.m_Lens.FieldOfView = LNCKHOIOCCK;
		}
	}

	public NDBGPGKFFCC(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			DOLKFGMGJPG = KILDIENPFIK as AVG3DCommand_CameraFOV;
			LNCKHOIOCCK = DOLKFGMGJPG.fov;
		}
	}
}
