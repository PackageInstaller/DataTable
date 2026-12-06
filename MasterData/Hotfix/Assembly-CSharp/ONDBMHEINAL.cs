using System;
using System.Runtime.CompilerServices;
using SkillTimeline;

internal sealed class ONDBMHEINAL
{
	private readonly EffectEndAction GFKBKBMMPCO;

	private readonly BOKIHGAIAGG JFBLHAEAFBO;

	private readonly AFLIOCOOMLP CAELGPICPKD;

	private readonly PGFLAAMLIDN FEIMLPHJDFP;

	private JCGPHBLLCNC MFNPFCDMICB;

	private OOLFENKMLPN AMDENPJBNDF;

	private bool MIAKPJICAGJ;

	private bool CBHGJOAANGG;

	private bool AFOLELIKMCF;

	[CompilerGenerated]
	private readonly double DMNMIJOCPNI__BackingField;

	[CompilerGenerated]
	private double JHDPOGABILI__BackingField;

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
		[CompilerGenerated]
		get
		{
			return JHDPOGABILI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHDPOGABILI__BackingField = value;
		}
	}

	public void FANBMNGPLKC()
	{
	}

	public void EKELMLFAEFL()
	{
	}

	public void CAHHANAPPPC(double JNHOOMJCPFB, bool FFLKBJOAALM)
	{
		if (AFOLELIKMCF || AMDENPJBNDF == OOLFENKMLPN.After)
		{
			return;
		}
		if (AMDENPJBNDF == OOLFENKMLPN.Before)
		{
			if (!FFLKBJOAALM || JNHOOMJCPFB < GKAJGGPDEPI)
			{
				return;
			}
			PMJIGBOKIJJ();
		}
		if (AMDENPJBNDF == OOLFENKMLPN.Playing)
		{
			MFNPFCDMICB?.Update();
			MFNPFCDMICB?.CAHHANAPPPC((float)JNHOOMJCPFB);
			if (JNHOOMJCPFB >= CIHOBLAFLGL)
			{
				OFCHJEBIIKP();
			}
		}
	}

	private IKCHAJCEOOO JOIDHDMLHHC()
	{
		if (JFBLHAEAFBO.HMCIPCHCCCH.BOJLBCHGMBD)
		{
			return new IKCHAJCEOOO(JFBLHAEAFBO.ABEJGPBLGOF.EFNOKNLJFLE(JFBLHAEAFBO.HMCIPCHCCCH.ADAMADEHEIE).DNDDFBCEICN);
		}
		return new IKCHAJCEOOO(JFBLHAEAFBO.HMCIPCHCCCH.MEPGNAHLAMK, JFBLHAEAFBO.HMCIPCHCCCH.MFEOIDBFDDN.EKOGLCCPAPK);
	}

	public void GMEIEHPGMKC()
	{
		if (GFKBKBMMPCO.Type == GFHDLMHFPFG.FixedEffect && GFKBKBMMPCO.FixedEffect != null && GFKBKBMMPCO.FixedEffect.InitAtStart)
		{
			DKCLBLOLLNN();
		}
		PIKILKFAJPI();
	}

	public void GCOIBHGFMOC()
	{
		if (!AFOLELIKMCF)
		{
			OFCHJEBIIKP();
			MFNPFCDMICB?.GCOIBHGFMOC();
			MFNPFCDMICB = null;
			AFOLELIKMCF = true;
		}
	}

	private void PIKILKFAJPI()
	{
		if (!CBHGJOAANGG && MFNPFCDMICB != null)
		{
			MFNPFCDMICB.GMEIEHPGMKC();
			CBHGJOAANGG = true;
		}
	}

	private void PMJIGBOKIJJ()
	{
		if (GFKBKBMMPCO.Type == GFHDLMHFPFG.Animation)
		{
			if (GFKBKBMMPCO.Animation != null)
			{
				JFBLHAEAFBO.ABEJGPBLGOF.MKMDECHECKM(GFKBKBMMPCO.Animation);
			}
			AMDENPJBNDF = OOLFENKMLPN.After;
		}
		else if (GFKBKBMMPCO.Type != GFHDLMHFPFG.FixedEffect || GFKBKBMMPCO.FixedEffect == null)
		{
			AMDENPJBNDF = OOLFENKMLPN.After;
		}
		else
		{
			DKCLBLOLLNN();
			PIKILKFAJPI();
			AMDENPJBNDF = OOLFENKMLPN.Playing;
			MFNPFCDMICB?.PADJHECFOCO();
			MFNPFCDMICB?.CAHHANAPPPC((float)GKAJGGPDEPI);
		}
	}

	private void DKCLBLOLLNN()
	{
		if (MIAKPJICAGJ || JFBLHAEAFBO.NPMIOJPAAME)
		{
			return;
		}
		MIAKPJICAGJ = true;
		IKCHAJCEOOO iKCHAJCEOOO = JOIDHDMLHHC();
		if (JFBLHAEAFBO.ABEJGPBLGOF.GPKHBCJMCAF(JFBLHAEAFBO.HMCIPCHCCCH, GFKBKBMMPCO.FixedEffect.BuffTierCondition, iKCHAJCEOOO))
		{
			FixedEffectConfig config = GFKBKBMMPCO.FixedEffect.Config;
			config.IsDamageDivide = false;
			config.IsDamageTextScale = false;
			config.IsPlayHurtAction = false;
			int num = ((config.BirthTiming == JECEHEFJDCF.RandomTime) ? config.RandomBirthTimeCount : 0);
			if (num > 0)
			{
				num = new Random().Next(1, num);
			}
			OODIILLDDNF jMKHLOFFJFJ = new OODIILLDDNF
			{
				DGOPIJBKFHA = false
			};
			if (config.IsManaged)
			{
				MFNPFCDMICB = new DMDMDNIJBOI(JFBLHAEAFBO, CAELGPICPKD, config, (float)GKAJGGPDEPI, iKCHAJCEOOO, jMKHLOFFJFJ, FEIMLPHJDFP, num);
			}
			else
			{
				MFNPFCDMICB = new FENFJNLAJKL(JFBLHAEAFBO, CAELGPICPKD, config, (float)GKAJGGPDEPI, iKCHAJCEOOO, jMKHLOFFJFJ, FEIMLPHJDFP, num);
			}
		}
	}

	public ONDBMHEINAL(EffectEndAction EKKHGACDHMG, BOKIHGAIAGG JOJIMDCBGEK, AFLIOCOOMLP MEEEPLDGHBJ, PGFLAAMLIDN HBCOEHFABJP, double CONEILLICCH, double GAOCHIINDPA)
	{
		GFKBKBMMPCO = EKKHGACDHMG;
		JFBLHAEAFBO = JOJIMDCBGEK;
		CAELGPICPKD = MEEEPLDGHBJ;
		FEIMLPHJDFP = HBCOEHFABJP;
		DMNMIJOCPNI__BackingField = CONEILLICCH;
		CIHOBLAFLGL = CONEILLICCH;
		if (EKKHGACDHMG.Type == GFHDLMHFPFG.FixedEffect && EKKHGACDHMG.FixedEffect != null && GAOCHIINDPA > 0.0)
		{
			CIHOBLAFLGL += (double)Math.Max(0, EKKHGACDHMG.FixedEffect.DurationFrames) / GAOCHIINDPA;
			if (!EKKHGACDHMG.FixedEffect.InitAtStart)
			{
				DKCLBLOLLNN();
			}
		}
	}

	public void IONGNDFFNAH(double JCECOLIPJCB)
	{
		if (JCECOLIPJCB > CIHOBLAFLGL)
		{
			CIHOBLAFLGL = JCECOLIPJCB;
		}
	}

	public void OFCHJEBIIKP()
	{
		if (AMDENPJBNDF != OOLFENKMLPN.After)
		{
			if (AMDENPJBNDF == OOLFENKMLPN.Playing)
			{
				MFNPFCDMICB?.OFCHJEBIIKP();
			}
			AMDENPJBNDF = OOLFENKMLPN.After;
		}
	}
}
