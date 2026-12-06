using UnityEngine;

public class KIIOOBLCJML : IHAJHKNEJLN.GCEEOBPEALE
{
	private PJOKNCHLJOE FEEFMPNHIOM;

	public static string DAHFGBJIGNM = "Assets/ArtsResource/Scene/Aimo/04Aimo_Special_Void/04Aimo_Special_Void.unity";

	public void GCOIBHGFMOC()
	{
		FEEFMPNHIOM?.GCOIBHGFMOC();
	}

	public void ECOOLLNHIGP(long EFGNEKBGPIA)
	{
		if (FEEFMPNHIOM != null)
		{
			FEEFMPNHIOM.LOGDAMAAPGK = EFGNEKBGPIA;
		}
	}

	protected override bool HPEMFOAJBLD()
	{
		FEEFMPNHIOM = new PJOKNCHLJOE(DAHFGBJIGNM, OHFDBPPNDNM: true);
		FEEFMPNHIOM.IBCFINMOFJL(GMCLLBHDDGA);
		return true;
	}

	protected override bool MLGPBBBLFPD()
	{
		return true;
	}

	public void NPKLPPAPLIH(bool JLDANEKNAAH)
	{
		if (JLDANEKNAAH)
		{
			FEEFMPNHIOM?.HKAHLGJKLJF();
		}
		else
		{
			FEEFMPNHIOM?.JPJHAGAMBLF();
		}
	}

	public void JAOJKHFHAMD(bool LHAKAMMMCHM)
	{
		FEEFMPNHIOM?.MHHAIEKFFEC(LHAKAMMMCHM);
	}

	private void GMCLLBHDDGA()
	{
		FEEFMPNHIOM?.OFFNLDOBFGP(new Vector3(0f, -1000f, 0f));
	}

	public KIIOOBLCJML()
	{
		JFOIFGNFLPH = "大招异空间预加载";
	}

	protected override bool ICAOIJDCJDO()
	{
		if (FEEFMPNHIOM == null)
		{
			return false;
		}
		return FEEFMPNHIOM.EJDNGDNKGOK();
	}
}
