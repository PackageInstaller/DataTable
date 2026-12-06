using System.Runtime.CompilerServices;
using GF2.FixedMath;

[AKKEFECJKHH]
public struct PHDNKNBCDJM
{
	[CompilerGenerated]
	private int MJAOBCKMANF__BackingField;

	public StageSide HPMLIOLJFFH;

	public NCNLJOAEJGK OGCNGGFPIIO;

	public fix64 PEOKNHPKIKC;

	public uint AENAHKGIEBP;

	public long GGCNAAFDMME;

	public KKKHLGEPPEJ JJFJOECBHPM;

	public PNPHCOMDJDL MJKKDIJGFNA;

	public bool GHLKIFEODMI;

	public bool HOEKEBDLMBA;

	public PJEKEGFHHOC ILAIDCFCGCI;

	public uint APDJDOLPMLI;

	public BFEBHFECLJD LBHIOOGDMHL;

	public int PPOEOCJPOLC;

	public bool GHPECMOBOAA => (MJKKDIJGFNA & PNPHCOMDJDL.eFly) != 0;

	public bool KKPFJLFJHFN => (MJKKDIJGFNA & PNPHCOMDJDL.eRunOver) != 0;

	public bool PIFKOAJDPDB => (MJKKDIJGFNA & PNPHCOMDJDL.eClimb) != 0;

	public bool GHJAMLFPGLG => (MJKKDIJGFNA & PNPHCOMDJDL.eMove) != 0;

	public bool AINMFNCCFGA => (MJKKDIJGFNA & PNPHCOMDJDL.eJumpDown) != 0;

	public int AHDNEPGHKBH
	{
		[CompilerGenerated]
		get
		{
			return MJAOBCKMANF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MJAOBCKMANF__BackingField = value;
		}
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ is PHDNKNBCDJM pHDNKNBCDJM)
		{
			uint? num = OGCNGGFPIIO?.GPNEDNDNELJ;
			uint? num2 = pHDNKNBCDJM.OGCNGGFPIIO?.GPNEDNDNELJ;
			if (pHDNKNBCDJM.HPMLIOLJFFH == HPMLIOLJFFH && num == num2 && fix64.DPCKPIFHMEG(pHDNKNBCDJM.PEOKNHPKIKC, PEOKNHPKIKC) && pHDNKNBCDJM.AENAHKGIEBP == AENAHKGIEBP && pHDNKNBCDJM.JJFJOECBHPM == JJFJOECBHPM && pHDNKNBCDJM.GGCNAAFDMME == GGCNAAFDMME && pHDNKNBCDJM.MJKKDIJGFNA == MJKKDIJGFNA && pHDNKNBCDJM.PPOEOCJPOLC == PPOEOCJPOLC)
			{
				return pHDNKNBCDJM.APDJDOLPMLI == APDJDOLPMLI;
			}
			return false;
		}
		return false;
	}
}
