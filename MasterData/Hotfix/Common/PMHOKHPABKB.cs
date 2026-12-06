using System;
using Newtonsoft.Json;

[AKKEFECJKHH]
internal class PMHOKHPABKB : KPPIAHJGENE
{
	private LAEBHMIKPNN ICMHLHAMOJC;

	private PPAEKIPMPFD PDGAPKIHLBD;

	public void GCOIBHGFMOC()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public PMHOKHPABKB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	private void NJLNNKBKNDN(string IHIJNGMLPPK)
	{
		PDGAPKIHLBD.BALPNJPECFE(IHIJNGMLPPK);
	}

	private string MMFPJBALFCK(string CHLOOJCBMLD)
	{
		try
		{
			if (JsonConvert.DeserializeObject<NHCJNNMOKGH>(CHLOOJCBMLD).HGOIHLHHJHO.Equals("AmFatalError"))
			{
				throw new Exception("Test Exception");
			}
		}
		catch (Exception)
		{
			NKPCJIMOOLG.HCACLDKOOCC("【自动化】反序列化表现层数据出错 ： " + CHLOOJCBMLD);
			return string.Empty;
		}
		return string.Empty;
	}

	private void PCIPAEHJPHG(Exception BPNAMLNEDMJ)
	{
		string text = JsonConvert.SerializeObject(new MCJIKBHLHAG
		{
			GDLNKFFCNBG = ICMHLHAMOJC.GDLNKFFCNBG,
			CPKOGBNCJDD = BPNAMLNEDMJ.ToString()
		});
		PDGAPKIHLBD.MFAFCPFMHKB(text);
		PDGAPKIHLBD.BALPNJPECFE(text);
	}

	public void NPDMGKJOMDO(DKEDLAFMGNI HBDENOOILBE, PPAEKIPMPFD NMMOCLDOLIG)
	{
		ICMHLHAMOJC = HBDENOOILBE as LAEBHMIKPNN;
		PDGAPKIHLBD = NMMOCLDOLIG;
		ICMHLHAMOJC.MANOEDCJEEJ(PCIPAEHJPHG);
		ICMHLHAMOJC.HDKNGNJPJEG(NJLNNKBKNDN);
		NMMOCLDOLIG.IJADOOPGBEE += MMFPJBALFCK;
	}
}
