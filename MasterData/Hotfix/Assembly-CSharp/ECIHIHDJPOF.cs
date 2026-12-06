using System.Collections.Generic;
using CommonFrameWork;

public class ECIHIHDJPOF : LBLOGPKEDLI
{
	public enum HAGKLEKMIOG
	{
		Close,
		Open,
		Wait2,
		Wait3,
		Wait4
	}

	public ONECIMLCLDD MDOEPDEILIN;

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		MDOEPDEILIN = ONECIMLCLDD.MBJEKCKOAJM(JCHFKGHKDAF);
		if (MDOEPDEILIN.DOIGOCDGIPI != 0)
		{
			GGACNNPCFDO = new List<GJPCONOGLHH>();
			GGACNNPCFDO.Add(GJPCONOGLHH.PLNLFKLHGAI(MDOEPDEILIN.IBAFLKEFLEH, MDOEPDEILIN.DOIGOCDGIPI, MDOEPDEILIN.PCLAANFNHBN));
		}
	}

	public override bool AINICGNNCEE()
	{
		if (!AOIJLKPDEMP())
		{
			PDOCNHDPILG.DLPJCGHFIBL(CEPCJPNFBIC.LLGLLCJHIPL(903464));
			return false;
		}
		if (!CMDOJNOGCEO())
		{
			return true;
		}
		if (GGGBDIJMKJM(out var OIAPNLFMIFI))
		{
			return true;
		}
		string text = string.Empty;
		switch (OIAPNLFMIFI.PAPJDGEPNMB)
		{
		case OBINOKFIDEO.Item:
			text = CEPCJPNFBIC.LLGLLCJHIPL(903438);
			text = string.Format(text, OIAPNLFMIFI.OEDJAIAEONJ.MOLMKCBPIAH);
			break;
		case OBINOKFIDEO.Property:
			text = CEPCJPNFBIC.LLGLLCJHIPL(903440);
			text = string.Format(text, OIAPNLFMIFI.OEDJAIAEONJ.MOLMKCBPIAH);
			break;
		}
		if (!string.IsNullOrEmpty(text))
		{
			PDOCNHDPILG.DLPJCGHFIBL(text);
		}
		return false;
	}

	public void JKLGFIHFHBD()
	{
		JCFBEKBMEJI.MJPCBDEJIBN.NIACJDABJMN(MAOHHLJACDI.EJNJEKKMDMC, (int ret) =>
		{
			if (ret != -1000001)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903457));
			}
		});
	}

	public override void PKFNCNHNAEE()
	{
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903457));
		if (MAOHHLJACDI.AIPDJMCNPCP())
		{
			BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
			if (bDMBBEEBBJP != null && bDMBBEEBBJP.KGEIICEKNJL.NLAFLBNELEO())
			{
				bDMBBEEBBJP.KGEIICEKNJL.FIEFAFDEMOK();
				bDMBBEEBBJP.KGEIICEKNJL.PIDHEGPFBLJ();
			}
		}
	}

	public override void GEBLNEFJAEG(int DCNCKLOKFJM, KEPKGPJDHAP LIGNEHLDCCF)
	{
		if (DCNCKLOKFJM != 3)
		{
			return;
		}
		if (MAOHHLJACDI.EECLMFDFDOC.NCKNOAHCJJC)
		{
			DMAIBPDOCDD.CNEGNMJOJDI.AAGPEOAEHHO(MAOHHLJACDI.EECLMFDFDOC.EJKEKIMBJLB);
		}
		if (MAOHHLJACDI.AIPDJMCNPCP())
		{
			if (CMDOJNOGCEO())
			{
				PDOCNHDPILG.DBMKKEFBMDF(CEPCJPNFBIC.LLGLLCJHIPL(903437));
			}
			else
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(903439));
			}
		}
	}

	public override void ABBBNCGFAON()
	{
		if (CMDOJNOGCEO())
		{
			JKLGFIHFHBD();
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(868, this);
		}
	}

	public override void GGHJDMHBNOE()
	{
		if (!CMDOJNOGCEO())
		{
			if (DMAIBPDOCDD.BNNAOFANOEO.HOEMBIBGEPF != NODFEJPDEFA.DzRogue)
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(868, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(868, KOOODOBOGBA.OFPKOLFGBEM.Default, KOIOGLNOFPH: true);
			}
		}
	}

	public ECIHIHDJPOF(BDMBBEEBBJP CLIKMHMGOEF)
		: base(CLIKMHMGOEF)
	{
		BAOIOEDKFEM = true;
	}

	private bool CMDOJNOGCEO()
	{
		if (GGACNNPCFDO == null)
		{
			return true;
		}
		foreach (GJPCONOGLHH item in GGACNNPCFDO)
		{
			if (item.PAPJDGEPNMB == OBINOKFIDEO.Property)
			{
				return false;
			}
		}
		return true;
	}
}
