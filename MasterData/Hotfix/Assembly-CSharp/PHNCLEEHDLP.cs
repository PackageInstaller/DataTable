using GF.DarKov.Cutscene;

internal sealed class PHNCLEEHDLP : KNOADMABPCE
{
	private bool MDHKHJMLLIM;

	protected override void HEDCNIKFCDC()
	{
		ONCCJEMAPMK oNCCJEMAPMK = FGHIOHCPJCF;
		if (oNCCJEMAPMK != null && oNCCJEMAPMK.CBMHAIPELEG && (oNCCJEMAPMK.OBOBKOCLOLG & LJEDEACNLEH.Visible) != LJEDEACNLEH.None)
		{
			oNCCJEMAPMK.FCHGPGONDMM(MDHKHJMLLIM);
		}
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		MDHKHJMLLIM = BLBAOLKJKLI.visible;
	}
}
