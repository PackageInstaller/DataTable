using System.Runtime.CompilerServices;
using CommonFrameWork;

public class DOJFONFOHCK : ACHBEDHPDHF, PBOANENAIOB
{
	private uint FINPJKIKFBJ;

	private int AGJGCDIDOIH;

	private bool EADFHNGKNIG;

	private AJKNCHEJGEA DAJCDMAMFBD;

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	public DOJFONFOHCK(BDMBBEEBBJP JFBOPDPJMIN)
		: base(JFBOPDPJMIN)
	{
	}

	public void MNAMNMIPEKA(bool DCEJBBHADLK)
	{
		if (EADFHNGKNIG && FINPJKIKFBJ != 0)
		{
			DBNLCBEDHOF(KOIOGLNOFPH: true);
		}
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		PMFMFHHHBGC = JCHFKGHKDAF.OCBMHPLNEGK != 0;
		string[] array = JCHFKGHKDAF.PEMFHGIGLOO.Split(';');
		if (array.Length > 1)
		{
			uint result = 0u;
			if (uint.TryParse(array[1], out result))
			{
				FINPJKIKFBJ = result;
			}
		}
	}

	public override void GEBLNEFJAEG(int DCNCKLOKFJM, KEPKGPJDHAP LIGNEHLDCCF)
	{
		base.GEBLNEFJAEG(DCNCKLOKFJM, LIGNEHLDCCF);
		switch (DCNCKLOKFJM)
		{
		case 1:
			if (FINPJKIKFBJ != 0)
			{
				ALCOOBBNOKH();
			}
			break;
		case 2:
			if (AGJGCDIDOIH == 1 && FINPJKIKFBJ != 0)
			{
				DBNLCBEDHOF();
			}
			else
			{
				MAOHHLJACDI.NKGLAKNLJJM.DIMLPEDMIBI.PCBBFPHFMNJ(HAMJCPFIONN: false);
			}
			break;
		}
		AGJGCDIDOIH = DCNCKLOKFJM;
	}

	private void DBNLCBEDHOF(bool KOIOGLNOFPH = false)
	{
		EADFHNGKNIG = false;
		DMAIBPDOCDD.OAENGIFIFHA.MFGGFIOFNMG(FINPJKIKFBJ, KOIOGLNOFPH);
		if (DAJCDMAMFBD != null)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
		}
		DAJCDMAMFBD = null;
	}

	private void ALCOOBBNOKH()
	{
		EADFHNGKNIG = true;
		DMAIBPDOCDD.OAENGIFIFHA.GPGEDOKFPDC(FINPJKIKFBJ, 1f, MAOHHLJACDI.DIMLPEDMIBI.FMFKPIGFEJD);
		if (DAJCDMAMFBD != null && !DAJCDMAMFBD.LLLONELJNAG)
		{
			DAJCDMAMFBD.OFCHJEBIIKP();
		}
		DAJCDMAMFBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(8f, (object BPHHALPPCME) =>
		{
			EADFHNGKNIG = false;
			DMAIBPDOCDD.OAENGIFIFHA.MFGGFIOFNMG(FINPJKIKFBJ);
		});
	}

	[CompilerGenerated]
	private void FLLMLAKPCHD(object BPHHALPPCME)
	{
		EADFHNGKNIG = false;
		DMAIBPDOCDD.OAENGIFIFHA.MFGGFIOFNMG(FINPJKIKFBJ);
	}
}
