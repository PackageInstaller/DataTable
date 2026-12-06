using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class DLJEAGFEIEH : KNOADMABPCE
{
	private Vector3 NOKKGPADENC;

	private float ALIBAODCNMC;

	private string BGACDMALGBP;

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		NOKKGPADENC = BLBAOLKJKLI.position.ToVector3();
		ALIBAODCNMC = BLBAOLKJKLI.yaw;
		BGACDMALGBP = BLBAOLKJKLI.anchorName;
	}

	protected override void HEDCNIKFCDC()
	{
		if (DMAOAHJAFDP.LJOPGANNILO(BGACDMALGBP, GetType().Name, out var HIBJHKBGELE, out var NHLPKFFGLCK))
		{
			NOKKGPADENC = HIBJHKBGELE;
			ALIBAODCNMC = NHLPKFFGLCK.y;
		}
		ONCCJEMAPMK oNCCJEMAPMK = FGHIOHCPJCF;
		if (oNCCJEMAPMK != null && oNCCJEMAPMK.CBMHAIPELEG && (oNCCJEMAPMK.OBOBKOCLOLG & LJEDEACNLEH.Place) != LJEDEACNLEH.None)
		{
			oNCCJEMAPMK.GMJCHGAKBMG(NOKKGPADENC, Quaternion.Euler(0f, ALIBAODCNMC, 0f) * Vector3.forward);
		}
	}
}
