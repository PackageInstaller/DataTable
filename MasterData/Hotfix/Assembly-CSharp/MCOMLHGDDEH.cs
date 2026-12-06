using GF.DarKov.Cutscene;

internal sealed class MCOMLHGDDEH : KNOADMABPCE
{
	private bool BNHOEMGIHAK = true;

	protected override void CDONLEGFDCP(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BNHOEMGIHAK = BLBAOLKJKLI.win;
	}

	protected override void HEDCNIKFCDC()
	{
		ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] finish stage from mark, win={BNHOEMGIHAK}");
		BBIDFHMKJJI bBIDFHMKJJI = DMAIBPDOCDD.MHLBKMBMMJI?.OPFIBFMBKAB;
		if (bBIDFHMKJJI == null || !bBIDFHMKJJI.LOICCCNFFCA(BNHOEMGIHAK, "cutscene"))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] finish stage not sent, round unavailable win={BNHOEMGIHAK}");
		}
	}
}
