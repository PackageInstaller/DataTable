using GF.DarKov.Cutscene;

internal sealed class BOGIGNOCBGI : KNOADMABPCE
{
	private DarKovCutsceneMarkParam LOCOPFKAMLB;

	private OPJFGALNKKG JJOFEGFJLLF;

	private OPJFGALNKKG.GPGNAEELAJC GFKNMPBPGOM;

	protected override void MHEEICBDOEE()
	{
		JJOFEGFJLLF?.FLKHFKCODLD(GFKNMPBPGOM);
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (GFKNMPBPGOM == null || GFKNMPBPGOM.JKPOJKJHLAM)
		{
			if (GFKNMPBPGOM != null && !string.IsNullOrEmpty(GFKNMPBPGOM.HCACLDKOOCC))
			{
				CAPOIBMIJAF.HKJMBHGKHNA(GFKNMPBPGOM.HCACLDKOOCC);
			}
			else
			{
				HJHNNCMCBGH();
			}
		}
	}

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		LOCOPFKAMLB = BLBAOLKJKLI;
	}

	protected override void HEDCNIKFCDC()
	{
		JJOFEGFJLLF = ((FGHIOHCPJCF != null) ? FGHIOHCPJCF.LLKPMNHPHGD : null);
		ONCCJEMAPMK oNCCJEMAPMK = ((LOCOPFKAMLB.targetCastId != 0) ? CAPOIBMIJAF.PJOPLFMLOPC(LOCOPFKAMLB.targetCastId) : null);
		if (JJOFEGFJLLF == null || (LOCOPFKAMLB.targetCastId != 0 && oNCCJEMAPMK == null))
		{
			CAPOIBMIJAF.HKJMBHGKHNA("Actor.Shoot requires prepared Spawn actors");
		}
		else
		{
			GFKNMPBPGOM = JJOFEGFJLLF.DPKIFEBIKEK(LOCOPFKAMLB, oNCCJEMAPMK, OLHCEDOOEKK - OLFFCCHBKAN);
		}
	}
}
