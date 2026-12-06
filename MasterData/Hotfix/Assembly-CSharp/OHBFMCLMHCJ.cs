internal class OHBFMCLMHCJ : FEFMLDCIBJL
{
	public readonly uint IOIGEONDIML;

	public OHBFMCLMHCJ(uint BKKFAHBKMGN, uint OJEJCNIBGNC, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		IOIGEONDIML = OJEJCNIBGNC;
	}

	public override bool BKOOEELFODE(object LDEKBANOCEF, params uint[] OJNHCEHPAFK)
	{
		if (OJNHCEHPAFK == null || OJNHCEHPAFK.Length == 0)
		{
			return false;
		}
		if (IOIGEONDIML == OJNHCEHPAFK[0])
		{
			return base.BKOOEELFODE(LDEKBANOCEF);
		}
		return false;
	}
}
