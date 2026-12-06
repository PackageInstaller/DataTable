using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public class PHKCNBPHLFO : CEKPEJLKAPF
{
	private IFHGJGHKHEF GBGLONGIMHL;

	private bool IFIGONONJOG;

	private void ABNOPCPLHKC()
	{
		ALHJGPGADJP aLHJGPGADJP = GBGLONGIMHL.HDNOIJAAHLM();
		uint num = GBGLONGIMHL.ECAAEPFCLHN();
		switch (aLHJGPGADJP)
		{
		case ALHJGPGADJP.Turn:
			if (Singleton<EJNANJKMKOA>.Instance.APNCDJKBCEG(num))
			{
				LPHNCIEGJPH(PLDNADKNAIA: true);
			}
			else
			{
				LPHNCIEGJPH(PLDNADKNAIA: false);
			}
			break;
		case ALHJGPGADJP.Operation:
			if (Singleton<EJNANJKMKOA>.Instance.NDFGBABMCDP(num))
			{
				LPHNCIEGJPH(PLDNADKNAIA: true);
			}
			else
			{
				LPHNCIEGJPH(PLDNADKNAIA: false);
			}
			break;
		default:
			Singleton<EJNANJKMKOA>.Instance.LBBOGJAMCAI();
			DOOKDDOEPED.ABFDBJEKBEH(Singleton<EJNANJKMKOA>.Instance.GHKDLFOIFMM());
			break;
		}
	}

	public override void AJLIMIOCPGD()
	{
		IFIGONONJOG = false;
		Singleton<EJNANJKMKOA>.Instance.LBBOGJAMCAI();
		DOOKDDOEPED.ABFDBJEKBEH(Singleton<EJNANJKMKOA>.Instance.GHKDLFOIFMM());
		DOOKDDOEPED.OJLCLMPJPMH();
		GBGLONGIMHL.AGHHMENBCAK(IDJOLHPECMD: false);
		List<NHBONKELLDN> list = Singleton<EJNANJKMKOA>.Instance.GAMCFBJIDCK();
		for (int i = 0; i < list.Count; i++)
		{
			DOOKDDOEPED.HELKFDBANBP(list.get_Item(i));
		}
	}

	public override void GCOIBHGFMOC()
	{
		GBGLONGIMHL.MHEEICBDOEE();
		GBGLONGIMHL = null;
	}

	private void LPHNCIEGJPH(bool PLDNADKNAIA)
	{
		if (PLDNADKNAIA)
		{
			DOOKDDOEPED.ABFDBJEKBEH(Singleton<EJNANJKMKOA>.Instance.GHKDLFOIFMM());
		}
		else
		{
			LoggerHelper.Error("[GuildWar][Debug]缺少数据，无法回溯");
		}
	}

	private void IENAAJDADEP()
	{
		if (IFIGONONJOG)
		{
			ABNOPCPLHKC();
		}
	}

	private void MPDPMEHMGLL()
	{
		ALHJGPGADJP aLHJGPGADJP = GBGLONGIMHL.HDNOIJAAHLM();
		uint num = GBGLONGIMHL.ECAAEPFCLHN();
		switch (aLHJGPGADJP)
		{
		case ALHJGPGADJP.Turn:
			Singleton<EJNANJKMKOA>.Instance.FGOIKNBPMEI(num, IENAAJDADEP);
			break;
		case ALHJGPGADJP.Operation:
			Singleton<EJNANJKMKOA>.Instance.JPIFDALMENB(num, IENAAJDADEP);
			break;
		default:
			Singleton<EJNANJKMKOA>.Instance.LBBOGJAMCAI();
			DOOKDDOEPED.ABFDBJEKBEH(Singleton<EJNANJKMKOA>.Instance.GHKDLFOIFMM());
			break;
		}
	}

	protected override void OALDFGABMCP()
	{
		DOOKDDOEPED.IKKLFAJJNMB();
		DOOKDDOEPED.NBCFAMHFJIK();
		GBGLONGIMHL.AGHHMENBCAK(IDJOLHPECMD: true);
		DOOKDDOEPED.ALBEMEBGCDE();
		GBGLONGIMHL.BGMKGLLLMML(Singleton<EJNANJKMKOA>.Instance.LEFELKBGFPI());
		MPDPMEHMGLL();
		IFIGONONJOG = true;
	}

	private void BELMFFBCGBO()
	{
		DOOKDDOEPED.GMDBJDJHCEC();
	}

	protected override void FAGHHFMMNLH()
	{
		GBGLONGIMHL = new IFHGJGHKHEF(DOOKDDOEPED.ABFKCFLIHIC());
		GBGLONGIMHL.FGDBPNNCAGK(DHKANLEIBBF);
		GBGLONGIMHL.CEAOGPBKIMD(BELMFFBCGBO);
		GBGLONGIMHL.ELCMNIICBMJ(MPDPMEHMGLL);
	}

	private void DHKANLEIBBF()
	{
		ALHJGPGADJP aLHJGPGADJP = GBGLONGIMHL.HDNOIJAAHLM();
		uint num = GBGLONGIMHL.ECAAEPFCLHN();
		switch (aLHJGPGADJP)
		{
		case ALHJGPGADJP.Turn:
			Singleton<EJNANJKMKOA>.Instance.LMAFJNCEELK(num, IBKMPBHJIEL);
			break;
		case ALHJGPGADJP.Operation:
			Singleton<EJNANJKMKOA>.Instance.EFPCGGMJGGP(num, IBKMPBHJIEL);
			break;
		default:
			DOOKDDOEPED.GMDBJDJHCEC();
			break;
		}
	}

	public override void Update(float PHLIBECGKMO)
	{
	}

	private void IBKMPBHJIEL(bool DMABCFMOFHP)
	{
		if (DMABCFMOFHP)
		{
			DOOKDDOEPED.GMDBJDJHCEC();
		}
	}
}
