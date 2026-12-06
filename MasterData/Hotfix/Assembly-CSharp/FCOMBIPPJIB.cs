using GF.DarKov.Cutscene;

internal sealed class FCOMBIPPJIB : KNOADMABPCE
{
	private string GJIMOMNPEFO;

	private int CPODOLACLPH;

	private float DNOBCCBOMME;

	protected override void HEDCNIKFCDC()
	{
		ONCCJEMAPMK oNCCJEMAPMK = FGHIOHCPJCF;
		if (oNCCJEMAPMK != null && oNCCJEMAPMK.CBMHAIPELEG && !string.IsNullOrEmpty(GJIMOMNPEFO) && (oNCCJEMAPMK.OBOBKOCLOLG & LJEDEACNLEH.Anim) != LJEDEACNLEH.None && !oNCCJEMAPMK.JCAGGFOAOOJ(GJIMOMNPEFO, CPODOLACLPH, DNOBCCBOMME, null))
		{
			CAPOIBMIJAF.HKJMBHGKHNA("Required actor animation failed: " + GJIMOMNPEFO);
		}
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		GJIMOMNPEFO = BLBAOLKJKLI.clipName;
		CPODOLACLPH = BLBAOLKJKLI.layerIndex;
		DNOBCCBOMME = BLBAOLKJKLI.fadeSeconds;
	}
}
