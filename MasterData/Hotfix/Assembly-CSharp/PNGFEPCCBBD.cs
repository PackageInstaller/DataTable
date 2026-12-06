internal class PNGFEPCCBBD : FEFMLDCIBJL
{
	public readonly uint DLNMMODBIIJ;

	public PNGFEPCCBBD(uint BKKFAHBKMGN, uint INBEPFFJIJG, uint JDCCNFNLBIP)
		: base(BKKFAHBKMGN, JDCCNFNLBIP)
	{
		DLNMMODBIIJ = INBEPFFJIJG;
	}

	public override bool BKOOEELFODE(object LDEKBANOCEF, params uint[] OJNHCEHPAFK)
	{
		if (OJNHCEHPAFK == null || OJNHCEHPAFK.Length == 0)
		{
			return false;
		}
		if (DLNMMODBIIJ == OJNHCEHPAFK[0])
		{
			return base.BKOOEELFODE(LDEKBANOCEF);
		}
		return false;
	}
}
