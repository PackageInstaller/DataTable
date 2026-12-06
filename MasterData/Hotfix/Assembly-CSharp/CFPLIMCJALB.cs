using GF.DarKov.Aoi;

public static class CFPLIMCJALB
{
	public static void KHHAIAPMDAF(KLEJAKJNEKA MPAEEPBKAFK, LEECKNPICKI FCILLNLJEMA)
	{
		if (MPAEEPBKAFK != null)
		{
			NOIBENINIII nOIBENINIII = MPAEEPBKAFK.MAOHHLJACDI;
			DarKovAoiRuntimeConfig darKovAoiRuntimeConfig = DarKovAoiRuntimeConfig.JIDMBPOKILI();
			switch (FCILLNLJEMA)
			{
			case LEECKNPICKI.FullActive:
				nOIBENINIII?.JIAFHBKAABK(IMBDBDFDNLH: false);
				nOIBENINIII?.NFIONGDNDEP(1);
				break;
			case LEECKNPICKI.LogicActiveViewLite:
				nOIBENINIII?.JIAFHBKAABK(IMBDBDFDNLH: false);
				nOIBENINIII?.NFIONGDNDEP(darKovAoiRuntimeConfig?.PMBIKCDOLAK ?? 4);
				break;
			case LEECKNPICKI.LogicDormantViewOff:
				nOIBENINIII?.JIAFHBKAABK(IMBDBDFDNLH: true);
				nOIBENINIII?.NFIONGDNDEP(darKovAoiRuntimeConfig?.EFMONLIHFDG ?? 8);
				break;
			case LEECKNPICKI.Unloaded:
				nOIBENINIII?.JIAFHBKAABK(IMBDBDFDNLH: true);
				MPAEEPBKAFK.PCBBFPHFMNJ(HAMJCPFIONN: false);
				break;
			}
		}
	}
}
