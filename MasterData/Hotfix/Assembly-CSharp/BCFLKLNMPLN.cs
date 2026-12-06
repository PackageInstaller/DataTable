using AVG3D.Common;
using AVG3DSystem;
using LogEngine;
using UnityEngine;

public class BCFLKLNMPLN : MHBKGGJEDMD
{
	private AVG3DCommand_Camera DOLKFGMGJPG;

	private GameObject NEKGPHCCMAB;

	public string FNKAKKHCMEF;

	public bool IKLPKGJJBGA;

	public string NKCDBDHDKOJ;

	public uint DOEFMCBILJM;

	public OAMNCHAEOIJ ECJCFGGMGGM;

	public float ILMDNPMFELL;

	public bool PFNKCFOPEEI;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		KABEFJGNOMD.GGADMIEBMAC.MFFFJNBFNAH(new AVG3DVirtualCameraManager.DBNMLLOGAML(NEKGPHCCMAB, FNKAKKHCMEF, IKLPKGJJBGA, NKCDBDHDKOJ, DOEFMCBILJM, ECJCFGGMGGM, ILMDNPMFELL));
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

	private void KGNGHEFCHIO(string LJOKKHADJFE, object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			NEKGPHCCMAB = BPNAMLNEDMJ as GameObject;
			if (NEKGPHCCMAB == null)
			{
				LoggerHelper.Error("AVG3D 加载" + LJOKKHADJFE + "失败");
			}
		}
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.MFLGJHLAJEA(this);
	}

	public BCFLKLNMPLN(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			DOLKFGMGJPG = KILDIENPFIK as AVG3DCommand_Camera;
			FNKAKKHCMEF = DOLKFGMGJPG.cameraNodeName;
			IKLPKGJJBGA = DOLKFGMGJPG.enableCameraPostProcessing;
			NKCDBDHDKOJ = DOLKFGMGJPG.trackNodeName;
			DOEFMCBILJM = DOLKFGMGJPG.trackSpeed;
			ECJCFGGMGGM = DOLKFGMGJPG.interpolationType;
			ILMDNPMFELL = ((DOLKFGMGJPG.interpolationDuration == 0f) ? 0.5f : DOLKFGMGJPG.interpolationDuration);
			PFNKCFOPEEI = DOLKFGMGJPG.useRelativeOffset;
		}
	}

	public new bool PIPFPHLHFGG()
	{
		return true;
	}

	public override void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
	}
}
