internal class EEAFIAONFDC : FEFMLDCIBJL
{
	public readonly uint JJNKIGAFCLF;

	public override bool BKOOEELFODE(object LDEKBANOCEF, params uint[] OJNHCEHPAFK)
	{
		if (OJNHCEHPAFK == null || OJNHCEHPAFK.Length == 0)
		{
			return false;
		}
		if ((JJNKIGAFCLF & OJNHCEHPAFK[0]) != 0)
		{
			return base.BKOOEELFODE(LDEKBANOCEF);
		}
		return false;
	}

	public EEAFIAONFDC(uint BKKFAHBKMGN, uint EHFDLFGJPFI, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		JJNKIGAFCLF = EHFDLFGJPFI;
	}
}
