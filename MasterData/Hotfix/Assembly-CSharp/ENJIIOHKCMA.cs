using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SkillTimeline;

internal sealed class ENJIIOHKCMA
{
	private readonly BOKIHGAIAGG JFBLHAEAFBO;

	private readonly TimerRootAssets AOPMAEGFMCM;

	private readonly List<ONDBMHEINAL> GACOIKMJKNO = new List<ONDBMHEINAL>();

	[CompilerGenerated]
	private readonly double DMNMIJOCPNI__BackingField;

	public double GKAJGGPDEPI
	{
		[CompilerGenerated]
		get
		{
			return DMNMIJOCPNI__BackingField;
		}
	}

	public double CIHOBLAFLGL
	{
		get
		{
			double num = GKAJGGPDEPI;
			foreach (ONDBMHEINAL item in GACOIKMJKNO)
			{
				num = Math.Max(num, item.CIHOBLAFLGL);
			}
			return num;
		}
	}

	private void PIDBOFDICMI()
	{
		if (!(CIHOBLAFLGL <= AOPMAEGFMCM.Clip.end))
		{
			AOPMAEGFMCM.Clip.duration = CIHOBLAFLGL - AOPMAEGFMCM.Clip.start;
			JFBLHAEAFBO.HBIFOLLIDPO();
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (ONDBMHEINAL item in GACOIKMJKNO)
		{
			item.GCOIBHGFMOC();
		}
		GACOIKMJKNO.Clear();
	}

	public void GMEIEHPGMKC()
	{
		foreach (ONDBMHEINAL item in GACOIKMJKNO)
		{
			item.GMEIEHPGMKC();
		}
	}

	public void OFCHJEBIIKP()
	{
		foreach (ONDBMHEINAL item in GACOIKMJKNO)
		{
			item.OFCHJEBIIKP();
		}
	}

	public void CAHHANAPPPC(double JNHOOMJCPFB, bool FFLKBJOAALM)
	{
		foreach (ONDBMHEINAL item in GACOIKMJKNO)
		{
			item.CAHHANAPPPC(JNHOOMJCPFB, FFLKBJOAALM);
		}
		PIDBOFDICMI();
	}

	public void FANBMNGPLKC()
	{
		foreach (ONDBMHEINAL item in GACOIKMJKNO)
		{
			item.FANBMNGPLKC();
		}
	}

	public void EKELMLFAEFL()
	{
		foreach (ONDBMHEINAL item in GACOIKMJKNO)
		{
			item.EKELMLFAEFL();
		}
	}

	public ENJIIOHKCMA(IReadOnlyList<EffectEndAction> KKFIKCIJABG, BOKIHGAIAGG JOJIMDCBGEK, AFLIOCOOMLP MEEEPLDGHBJ, TimerRootAssets CAMOAKBONNC, double CONEILLICCH, double GAOCHIINDPA)
	{
		JFBLHAEAFBO = JOJIMDCBGEK;
		AOPMAEGFMCM = CAMOAKBONNC;
		DMNMIJOCPNI__BackingField = CONEILLICCH;
		foreach (EffectEndAction item in KKFIKCIJABG)
		{
			if (item != null)
			{
				GACOIKMJKNO.Add(new ONDBMHEINAL(item, JOJIMDCBGEK, MEEEPLDGHBJ, CAMOAKBONNC, CONEILLICCH, GAOCHIINDPA));
			}
		}
		PIDBOFDICMI();
	}
}
