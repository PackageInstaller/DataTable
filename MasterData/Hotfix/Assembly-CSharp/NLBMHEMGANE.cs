using UnityEngine;

internal class NLBMHEMGANE : FEFMLDCIBJL
{
	public readonly uint HDCHGNJBKCA;

	public readonly float BHIPHJLACLM;

	public NLBMHEMGANE(uint BKKFAHBKMGN, uint NKDPKJDDACC, float JDDJFLGAFHK, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		HDCHGNJBKCA = NKDPKJDDACC;
		BHIPHJLACLM = JDDJFLGAFHK;
	}

	public override bool BKOOEELFODE(object LDEKBANOCEF, params uint[] OJNHCEHPAFK)
	{
		MJDBCJAFDFE.CGPPNGDIHIG cGPPNGDIHIG = (MJDBCJAFDFE.CGPPNGDIHIG)LDEKBANOCEF;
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
