using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class HLODJOBEEPK : KNOADMABPCE
{
	private float ALIBAODCNMC;

	private int GCJDAKMOODH;

	protected override void HEDCNIKFCDC()
	{
		ONCCJEMAPMK oNCCJEMAPMK = FGHIOHCPJCF;
		if (oNCCJEMAPMK != null && oNCCJEMAPMK.CBMHAIPELEG && (oNCCJEMAPMK.OBOBKOCLOLG & LJEDEACNLEH.Face) != LJEDEACNLEH.None)
		{
			oNCCJEMAPMK.BDMJIKFEPGI(OEBKNLEAGAB(oNCCJEMAPMK), OLHCEDOOEKK - OLFFCCHBKAN);
		}
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		ALIBAODCNMC = BLBAOLKJKLI.yaw;
		GCJDAKMOODH = BLBAOLKJKLI.targetCastId;
	}

	private Vector3 OEBKNLEAGAB(ONCCJEMAPMK HLENOEFFOKD)
	{
		if (GCJDAKMOODH != 0 && CAPOIBMIJAF != null)
		{
			ONCCJEMAPMK oNCCJEMAPMK = CAPOIBMIJAF.PJOPLFMLOPC(GCJDAKMOODH);
			if (oNCCJEMAPMK != null && oNCCJEMAPMK.CBMHAIPELEG)
			{
				Vector3 vector = oNCCJEMAPMK.BMPKMJAHGJB - HLENOEFFOKD.BMPKMJAHGJB;
				vector.y = 0f;
				if (vector.sqrMagnitude > 0.0001f)
				{
					return vector.normalized;
				}
			}
		}
		return Quaternion.Euler(0f, ALIBAODCNMC, 0f) * Vector3.forward;
	}
}
