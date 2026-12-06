using System.Runtime.CompilerServices;
using CommonFrameWork;

public class JMBDCAFLLIG : global::OPNHILNJIEI<EMHAJIENILF>
{
	private bool DPLDFIOCKPN;

	protected override void HEDCNIKFCDC()
	{
		DPLDFIOCKPN = false;
		AKPKMLFLGDP aKPKMLFLGDP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.BDAKCEJPGGK;
		if (aKPKMLFLGDP != null && aKPKMLFLGDP.FMHDOCKNKHF && !aKPKMLFLGDP.GNGFEBDBAMJ(GFKBKBMMPCO.HOBEMOAPPDO, GFKBKBMMPCO.EGFPHNGPKHJ))
		{
			aKPKMLFLGDP.CCFKEFFCPOA(GFKBKBMMPCO.HOBEMOAPPDO, GFKBKBMMPCO.EGFPHNGPKHJ, (bool NAPOICNDPCB) =>
			{
				DPLDFIOCKPN = true;
			});
		}
		else
		{
			DPLDFIOCKPN = true;
		}
	}

	[CompilerGenerated]
	private void IJFGMIPGEPJ(bool NAPOICNDPCB)
	{
		DPLDFIOCKPN = true;
	}

	protected override void CPBMNOHGBKN()
	{
		GFKBKBMMPCO.JOPPJNIEDBM?.Invoke();
	}

	protected override void HPEMFOAJBLD()
	{
		base.HPEMFOAJBLD();
		if (DPLDFIOCKPN)
		{
			MHIOJJOMPLN();
		}
	}
}
