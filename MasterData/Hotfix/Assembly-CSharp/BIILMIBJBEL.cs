using GF.DarKov.Cutscene;

internal sealed class BIILMIBJBEL : KGAKIEFJCHM
{
	private uint FNCGEIDCKCJ;

	private PNFDOFDIPHL CLBLKEGJNCF;

	protected override FBEDOLCPBAC DGFCIHCNDKP(out string PGJKIKKCAPJ)
	{
		return CAPOIBMIJAF.NKECBFFHFDB(this, FNCGEIDCKCJ, CLBLKEGJNCF, out PGJKIKKCAPJ);
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		FNCGEIDCKCJ = BLBAOLKJKLI.encounterId;
		CLBLKEGJNCF = (PNFDOFDIPHL)BLBAOLKJKLI.encounterAction;
	}

	protected override void MHEEICBDOEE()
	{
		if (FGODCDDKECC && !CHBHOPHEGHL && CAPOIBMIJAF != null)
		{
			CAPOIBMIJAF.DLBFDMLBJEC(this);
		}
	}
}
