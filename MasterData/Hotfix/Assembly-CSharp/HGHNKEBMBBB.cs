using UnityEngine;

internal class HGHNKEBMBBB : FEFMLDCIBJL
{
	public readonly uint OMPKIALFHKL;

	public readonly uint HDCHGNJBKCA;

	public readonly float BHIPHJLACLM;

	public HGHNKEBMBBB(uint BKKFAHBKMGN, uint GLMHFKJLMDP, uint NKDPKJDDACC, float JDDJFLGAFHK, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		OMPKIALFHKL = GLMHFKJLMDP;
		HDCHGNJBKCA = NKDPKJDDACC;
		BHIPHJLACLM = JDDJFLGAFHK;
	}

	public override bool BKOOEELFODE(object LDEKBANOCEF, params uint[] OJNHCEHPAFK)
	{
		MJDBCJAFDFE.CGPPNGDIHIG cGPPNGDIHIG = (MJDBCJAFDFE.CGPPNGDIHIG)LDEKBANOCEF;
		if (OMPKIALFHKL != cGPPNGDIHIG.GLMHFKJLMDP)
		{
			return false;
		}
		int num = cGPPNGDIHIG.DJNFPLOFLIE;
		if (HDCHGNJBKCA != num)
		{
			return false;
		}
		float b = cGPPNGDIHIG.BCFDPBHBALF;
		if (Mathf.Approximately(BHIPHJLACLM, b))
		{
			return base.BKOOEELFODE(LDEKBANOCEF);
		}
		return false;
	}
}
