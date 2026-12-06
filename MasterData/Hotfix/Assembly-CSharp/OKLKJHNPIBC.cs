using System.Runtime.CompilerServices;
using CommonFrameWork;

public class OKLKJHNPIBC
{
	private int FJPNFNOFKPF = 3;

	[CompilerGenerated]
	private readonly EBMNGICPMCH.HAMFNPMCOFE AFLCNHBGBCI__BackingField = new EBMNGICPMCH.HAMFNPMCOFE();

	protected EBMNGICPMCH.HAMFNPMCOFE LGPBBBLLCFC
	{
		[CompilerGenerated]
		get
		{
			return AFLCNHBGBCI__BackingField;
		}
	}

	public void GDCNKNLNPAN(EBMNGICPMCH NMMILDIJDLE)
	{
		LGPBBBLLCFC.GDCNKNLNPAN(NMMILDIJDLE);
	}

	public void HEIOIBOCHLK()
	{
		NODFEJPDEFA hOEMBIBGEPF = DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF;
		bool flag = Singleton<MHKKEJFMAOI>.Instance.POBOMDJDPEO(hOEMBIBGEPF);
		LGPBBBLLCFC.JHKBBAOEMDB(flag);
		if (flag)
		{
			uint jIIPEPEMJPO = DMAIBPDOCDD.BNNAOFANOEO.JIIPEPEMJPO;
			for (int i = 0; i < FJPNFNOFKPF; i++)
			{
				int num = i + 1;
				int dFOJMJKMFLP = Singleton<MHKKEJFMAOI>.Instance.LKEHGBEMCPB(jIIPEPEMJPO, (uint)num, hOEMBIBGEPF);
				int dMPMMDJONKM = DMAIBPDOCDD.CNEGNMJOJDI.IKLGCNDLEOE((uint)num);
				LGPBBBLLCFC.MEGBENKDIPG(i, dMPMMDJONKM, dFOJMJKMFLP);
			}
		}
	}
}
