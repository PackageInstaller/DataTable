using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using FireLineOut.Logic;

public class INHJPGOGOIJ : JMKLFMHKNJN, JGJBDCBPIIK
{
	[CompilerGenerated]
	private readonly string PFEEELPHPCF__BackingField;

	public int HBHJPLPLHCG;

	public int KACNPFLDHPG;

	public int LNIMFGJOOIC;

	public int INJBBFJOPPA;

	public int DBPCLKGEHEA;

	public int LFMOOFKPNOD;

	public int GPIENKFFFGG;

	private Dictionary<uint, float> LHMIBEEEEID = new Dictionary<uint, float>();

	private List<uint> EOOIAEIEKAH = new List<uint>();

	private List<uint> HAIOFCKLGHO = new List<uint>();

	private float KMFNIOKKHED;

	private float DNFPLPJENID;

	private JMKLFMHKNJN DKOGCIMDBBG;

	private CNFAFOMIHDD NDNEJBLIHHK;

	public override JNJPLOALDLK AFBJKPILLPH => JNJPLOALDLK.Area;

	public override string MLKAKGIKFBM
	{
		[CompilerGenerated]
		get
		{
			return PFEEELPHPCF__BackingField;
		}
	}

	public void CIAEDPEJOJI(int DOEGECHIBOO, int ONBEEMHMBPJ, int KAMOPFNIMGA, int OMDFKHNMBJH, int JCDOMPGADEO, int FHODOJOFOEB, int ADPOLKJHDDN, float LECHOOBAHMN, JMKLFMHKNJN EBMBKEMFICN, CNFAFOMIHDD INFBDIHGKEC)
	{
		KMFNIOKKHED = 0f;
		DNFPLPJENID = LECHOOBAHMN;
		DKOGCIMDBBG = EBMBKEMFICN;
		NDNEJBLIHHK = INFBDIHGKEC;
		HBHJPLPLHCG = DOEGECHIBOO;
		KACNPFLDHPG = ONBEEMHMBPJ;
		LNIMFGJOOIC = KAMOPFNIMGA;
		INJBBFJOPPA = OMDFKHNMBJH;
		DBPCLKGEHEA = JCDOMPGADEO;
		LFMOOFKPNOD = FHODOJOFOEB;
		GPIENKFFFGG = ADPOLKJHDDN;
		TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this);
	}

	public void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		KMFNIOKKHED += PBJNMIALFIJ;
		if (KMFNIOKKHED >= DNFPLPJENID)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().GILEEBJBKCJ(HLOFELBABKB.FJBJIMNABMH, NPOBPNMFFBB);
			HHDHEEPJKHB();
			DKOGCIMDBBG.NFGCAEFKAJH(NDNEJBLIHHK);
			Singleton<LLDABKLNGOM>.Instance.CLEIDEGHNLA().NFGCAEFKAJH(NDNEJBLIHHK);
		}
		else if (LFMOOFKPNOD > 0 && GPIENKFFFGG > 0)
		{
			List<uint> list = new List<uint>(LHMIBEEEEID.Keys);
			for (int i = 0; i < list.Count; i++)
			{
				uint key = list.get_Item(i);
				LHMIBEEEEID.get_Item(key) += PBJNMIALFIJ;
			}
		}
	}

	public bool FDKCMJHBONM(JMKLFMHKNJN HLENOEFFOKD, NABMCNJNNHG ADLDMHBDEBF)
	{
		if (HLENOEFFOKD is GBKHJPLILON)
		{
			uint item = (HLENOEFFOKD as GBKHJPLILON).JPHEIIICDCO;
			bool flag = false;
			switch (ADLDMHBDEBF)
			{
			case NABMCNJNNHG.Enter:
				flag = EOOIAEIEKAH.IndexOf(item) > -1;
				break;
			case NABMCNJNNHG.Exit:
				flag = HAIOFCKLGHO.IndexOf(item) > -1;
				break;
			}
			if (!flag)
			{
				switch (ADLDMHBDEBF)
				{
				case NABMCNJNNHG.Enter:
					EOOIAEIEKAH.Add(item);
					break;
				case NABMCNJNNHG.Exit:
					HAIOFCKLGHO.Add(item);
					break;
				}
			}
			return !flag;
		}
		return true;
	}

	public override void GGMBBFPLMHH()
	{
		TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
		base.GGMBBFPLMHH();
		LHMIBEEEEID.Clear();
		HBHJPLPLHCG = 0;
		KACNPFLDHPG = 0;
		LNIMFGJOOIC = 0;
		INJBBFJOPPA = 0;
		DBPCLKGEHEA = 0;
		LFMOOFKPNOD = 0;
		GPIENKFFFGG = 0;
		EOOIAEIEKAH.Clear();
		HAIOFCKLGHO.Clear();
	}

	public void LJGKAEPJENG(JMKLFMHKNJN HLENOEFFOKD)
	{
		if (GPIENKFFFGG > 0)
		{
			uint key = ((HLENOEFFOKD is OCGAJBLMNAC) ? (HLENOEFFOKD as OCGAJBLMNAC).JPHEIIICDCO : (HLENOEFFOKD as GBKHJPLILON).JPHEIIICDCO);
			if (!LHMIBEEEEID.TryGetValue(key, out var value))
			{
				value = 0f;
				LHMIBEEEEID.Add(key, value);
			}
			if (value >= (float)LFMOOFKPNOD)
			{
				Singleton<OPBJLPKHLLO>.Instance.GEJCCALCACH((uint)GPIENKFFFGG, HLENOEFFOKD);
				LHMIBEEEEID.set_Item(key, 0f);
			}
		}
	}
}
