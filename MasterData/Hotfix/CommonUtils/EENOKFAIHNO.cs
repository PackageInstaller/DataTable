using System.Collections.Generic;

public class EENOKFAIHNO
{
	public string DHPLDEPBNAE;

	public string EEAABNAGLBH;

	public List<JBNPHEGFHAN> IDIPCHFMLEI = new List<JBNPHEGFHAN>();

	public List<ADCOEKMJPDP> IBFCJAPKHCN = new List<ADCOEKMJPDP>();

	public List<EENOKFAIHNO> KFCLKHLGHGG = new List<EENOKFAIHNO>();

	public bool PMBBFCMEPGL(string HOCBLOOBHNL)
	{
		if (HOCBLOOBHNL.StartsWith("T"))
		{
			int result;
			if (HOCBLOOBHNL.Length > 1)
			{
				return int.TryParse(HOCBLOOBHNL.Substring(1), out result);
			}
			return true;
		}
		return false;
	}

	public void DJDHNIJHHLN(ADCOEKMJPDP GLONLNMLIEB)
	{
		IBFCJAPKHCN.Add(GLONLNMLIEB);
	}

	public void MONLFAGPICP(EENOKFAIHNO BCLCHIKHOBP)
	{
		KFCLKHLGHGG.Add(BCLCHIKHOBP);
	}

	public EENOKFAIHNO(string LBGDGHOBDOB, string HBEPHCOGPGP)
	{
		DHPLDEPBNAE = LBGDGHOBDOB;
		EEAABNAGLBH = HBEPHCOGPGP;
	}

	public void EMJEPGKGGCF(JBNPHEGFHAN CJABPLFGONA)
	{
		IDIPCHFMLEI.Add(CJABPLFGONA);
	}

	public bool OOENJOLOFJC(string HOCBLOOBHNL, out JBNPHEGFHAN CJABPLFGONA)
	{
		CJABPLFGONA = null;
		foreach (JBNPHEGFHAN item in IDIPCHFMLEI)
		{
			if (item.DHPLDEPBNAE == HOCBLOOBHNL)
			{
				CJABPLFGONA = item;
			}
		}
		return CJABPLFGONA != null;
	}

	public bool GLEGHFPHFCM(string HOCBLOOBHNL, out EENOKFAIHNO DDJIDODPBKE)
	{
		DDJIDODPBKE = null;
		foreach (EENOKFAIHNO item in KFCLKHLGHGG)
		{
			if (item.DHPLDEPBNAE == HOCBLOOBHNL)
			{
				DDJIDODPBKE = item;
			}
		}
		return DDJIDODPBKE != null;
	}
}
