using GF.DarKov.VolumeTrigger;

internal static class KJCLEAEAODO
{
	private const string OBMPCABEPHF = "[VolumeTrigger]";

	internal static void MMBOMDIKIMK(DarKovVolumeTriggerExportData[] LKBKJBOPILJ)
	{
		for (int i = 1; i < LKBKJBOPILJ.Length; i++)
		{
			uint triggerId = LKBKJBOPILJ[i - 1].triggerId;
			uint triggerId2 = LKBKJBOPILJ[i].triggerId;
			if (triggerId2 == triggerId)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] duplicate triggerId={0} groupA={1} groupB={2}", triggerId2, LKBKJBOPILJ[i - 1].groupId, LKBKJBOPILJ[i].groupId);
			}
			else if (triggerId2 < triggerId)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] triggers not ascending: index={0} prev={1} cur={2}", i, triggerId, triggerId2);
			}
		}
	}

	internal static void DLDGJFIJEBG(ref DarKovVolumeTriggerExportData HBPIDIGCCAA)
	{
		if (HBPIDIGCCAA.initiallyActive > 1)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] initial active out of range, fallback true: id={0} value={1}", HBPIDIGCCAA.triggerId, HBPIDIGCCAA.initiallyActive);
			HBPIDIGCCAA.initiallyActive = 1;
		}
		if (HBPIDIGCCAA.business > 1 || (HBPIDIGCCAA.business == 1 && HBPIDIGCCAA.cutsceneId == 0))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] invalid cutscene binding: id={0}", HBPIDIGCCAA.triggerId);
			HBPIDIGCCAA.business = 0;
			HBPIDIGCCAA.cutsceneId = 0u;
		}
		if (HBPIDIGCCAA.shape != 0 && HBPIDIGCCAA.shape != 1)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] shape out of range, fallback Box: id={0} shape={1}", HBPIDIGCCAA.triggerId, HBPIDIGCCAA.shape);
			HBPIDIGCCAA.shape = 0;
		}
		if (HBPIDIGCCAA.mode != 1 && HBPIDIGCCAA.mode != 2)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] mode out of range, fallback Once: id={0} mode={1}", HBPIDIGCCAA.triggerId, HBPIDIGCCAA.mode);
			HBPIDIGCCAA.mode = 1;
		}
		if (HBPIDIGCCAA.phase == 0 || HBPIDIGCCAA.phase > 3)
		{
			ICGIBJMKKJL.JDBICMFCDPD("[VolumeTrigger] phase out of range, fallback Enter: id={0} phase={1}", HBPIDIGCCAA.triggerId, HBPIDIGCCAA.phase);
			HBPIDIGCCAA.phase = 1;
		}
	}
}
