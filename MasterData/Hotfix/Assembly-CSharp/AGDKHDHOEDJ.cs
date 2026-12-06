using GF.DarKov.Cutscene;

internal static class AGDKHDHOEDJ
{
	public static void OKLKJLAPMGP(ONCCJEMAPMK HLENOEFFOKD, float PHLIBECGKMO)
	{
		if (HLENOEFFOKD is PFDNDEHBKCH pFDNDEHBKCH)
		{
			pFDNDEHBKCH.OKLKJLAPMGP(PHLIBECGKMO);
		}
	}

	public static ONCCJEMAPMK CPHAJOBJLKL(DarKovCutsceneCastData CPKFOMPAIPO)
	{
		if (CPKFOMPAIPO == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[Cutscene] create actor with null cast");
			return null;
		}
		switch ((INAFPMBCJEN)CPKFOMPAIPO.layer)
		{
		case INAFPMBCJEN.Scene:
			return new LNLCCKNODMO(CPKFOMPAIPO.castId);
		case INAFPMBCJEN.Spawn:
			return new LOPOFCPMEJA(CPKFOMPAIPO.castId);
		default:
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] unknown actor layer={CPKFOMPAIPO.layer} castId={CPKFOMPAIPO.castId}");
			return null;
		}
	}
}
