internal abstract class KGAKIEFJCHM : KNOADMABPCE
{
	private float HLJJNDMAMKN;

	public override bool OMFAIJLCOGE => true;

	public override void KIJGMHHLIDP()
	{
		if (FGODCDDKECC && !CHBHOPHEGHL && CAPOIBMIJAF != null && CAPOIBMIJAF.LBFPCANCNKH >= HLJJNDMAMKN)
		{
			CAPOIBMIJAF.HKJMBHGKHNA("Battle operation timed out: " + PEHDKKBCOOH);
		}
	}

	protected override void HEDCNIKFCDC()
	{
		HLJJNDMAMKN = CAPOIBMIJAF.LBFPCANCNKH + 5f;
		EHGMILFHLOA();
	}

	protected abstract FBEDOLCPBAC DGFCIHCNDKP(out string PGJKIKKCAPJ);

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		EHGMILFHLOA();
	}

	private void EHGMILFHLOA()
	{
		string PGJKIKKCAPJ;
		switch (DGFCIHCNDKP(out PGJKIKKCAPJ))
		{
		case FBEDOLCPBAC.Succeeded:
			HJHNNCMCBGH();
			break;
		case FBEDOLCPBAC.Failed:
			CAPOIBMIJAF.HKJMBHGKHNA(string.IsNullOrEmpty(PGJKIKKCAPJ) ? ("Battle operation failed: " + PEHDKKBCOOH) : PGJKIKKCAPJ);
			break;
		}
	}
}
