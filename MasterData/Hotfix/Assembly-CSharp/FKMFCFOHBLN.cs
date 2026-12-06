using System.Linq;
using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

public class FKMFCFOHBLN : DCKLMGPOEDG
{
	[CompilerGenerated]
	private sealed class BFFHFBCLMGM
	{
		public string name;

		public BFFHFBCLMGM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal bool HNBBGAJDCFA(Transform t)
		{
			return t.name == name;
		}
	}

	private IKSolverLookAt BIIBCPEAIBB;

	public CFEEJADAFKO ALKKOIJKANA => DCONOFIJECJ as CFEEJADAFKO;

	protected override string ILLBNIMAJIA => "LookAtIKTarget";

	private void BONLBLHNKFM(Transform FPGEFLMBLHH)
	{
		LookAtIK lookAtIK = FPGEFLMBLHH.gameObject.AddComponent<LookAtIK>();
		lookAtIK.enabled = false;
		if (lookAtIK.DHGJKKAFHDN() is IKSolverLookAt iKSolverLookAt)
		{
			Transform[] eNLMGGLOEFO = new Transform[1] { DMMDGGDKEEL(FPGEFLMBLHH, "Neck_M") };
			Transform gNNNDOEBKNB = DMMDGGDKEEL(FPGEFLMBLHH, "Head_M");
			iKSolverLookAt.JJGGDAHJEMD(eNLMGGLOEFO, gNNNDOEBKNB, new Transform[2]
			{
				DMMDGGDKEEL(FPGEFLMBLHH, "Face_Base_Eye_L"),
				DMMDGGDKEEL(FPGEFLMBLHH, "Face_Base_Eye_R")
			}, FPGEFLMBLHH);
		}
	}

	public FKMFCFOHBLN(Transform FPGEFLMBLHH, AnimConfig KJLDMPIDMEC)
		: base(FPGEFLMBLHH, KJLDMPIDMEC)
	{
		if (FPGEFLMBLHH.GetComponentInChildren<LookAtIK>() == null)
		{
			BONLBLHNKFM(FPGEFLMBLHH);
		}
		DCONOFIJECJ = new CFEEJADAFKO(FPGEFLMBLHH);
	}

	public void KMGDJCFOKME()
	{
		if (ALKKOIJKANA != null)
		{
			ALKKOIJKANA.KMGDJCFOKME();
		}
	}

	public void FMGJDAKGKMA(Transform[] FFLKJFAHJBO)
	{
		if (ALKKOIJKANA != null)
		{
			ALKKOIJKANA.FMGJDAKGKMA(FFLKJFAHJBO);
		}
	}

	private Transform DMMDGGDKEEL(Transform NMMILDIJDLE, string LOFOELMBDBM)
	{
		BFFHFBCLMGM CS_0024_003C_003E8__locals2 = new BFFHFBCLMGM();
		CS_0024_003C_003E8__locals2.name = LOFOELMBDBM;
		return NMMILDIJDLE.GetComponentsInChildren<Transform>().FirstOrDefault((Transform t) => t.name == CS_0024_003C_003E8__locals2.name);
	}
}
