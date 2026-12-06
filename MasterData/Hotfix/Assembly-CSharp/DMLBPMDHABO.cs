using CommonFrameWork;
using UnityEngine;

public abstract class DMLBPMDHABO
{
	public JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ => MAJIMJMGEIE();

	public uint BJHIGAPDGBP => EIPLMDGPOJH();

	public string LOFOELMBDBM => FKBBDGBBCCD();

	public string JNKJGPLPKNN => FGMAKBHGIJH();

	public uint GPBFNMIBNGM => GOPLKPJNKIK();

	public uint GEHEJEKGCGI => OHCDBKPFEDF();

	public bool PNPKGJGDIMB => Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JDHFDOCGBMJ, BJHIGAPDGBP);

	public bool CEBFNMDHFAA => Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JDHFDOCGBMJ, BJHIGAPDGBP);

	public JHCFGJPMEPJ AGIAEBKPEIM => NMIJFLECIPP();

	public PNJFNFMIEAA DCNCKLOKFJM => JJJALFFELEN();

	public string BPFGNGLHPHH()
	{
		return Mathf.FloorToInt(DIKLJMOJEML() * 100f) + "%";
	}

	protected abstract uint OHCDBKPFEDF();

	public string GFMLNLHILGP(bool JNICACFKOOD = true)
	{
		uint num = GPBFNMIBNGM;
		uint num2 = GEHEJEKGCGI;
		string arg = num.ToString();
		string arg2 = num2.ToString();
		if (JNICACFKOOD)
		{
			if (num >= 1000000)
			{
				arg = ((double)num / 1000000.0).ToString("0.0") + "M";
			}
			else if (num >= 1000)
			{
				arg = ((double)num / 1000.0).ToString("0.0") + "K";
			}
			if (num2 >= 1000000)
			{
				arg2 = ((double)num2 / 1000000.0).ToString("0.0") + "M";
			}
			else if (num2 >= 1000)
			{
				arg2 = ((double)num2 / 1000.0).ToString("0.0") + "K";
			}
		}
		return $"{arg}/{arg2}";
	}

	protected abstract string FGMAKBHGIJH();

	protected abstract string FKBBDGBBCCD();

	public void INIBNMJPIEG(FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JDHFDOCGBMJ, BJHIGAPDGBP, JJKNCOLEFOO);
	}

	protected abstract JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP MAJIMJMGEIE();

	protected abstract uint EIPLMDGPOJH();

	protected DMLBPMDHABO()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected abstract JHCFGJPMEPJ NMIJFLECIPP();

	private uint GOPLKPJNKIK()
	{
		if (PNPKGJGDIMB || CEBFNMDHFAA)
		{
			return GEHEJEKGCGI;
		}
		uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JDHFDOCGBMJ, BJHIGAPDGBP);
		if (num >= GEHEJEKGCGI)
		{
			num = GEHEJEKGCGI;
		}
		return num;
	}

	public float DIKLJMOJEML()
	{
		if (PNPKGJGDIMB)
		{
			return 1f;
		}
		return Mathf.Min((float)GPBFNMIBNGM * 1f / (float)GEHEJEKGCGI, 1f);
	}

	private PNJFNFMIEAA JJJALFFELEN()
	{
		if (PNPKGJGDIMB)
		{
			if (CEBFNMDHFAA)
			{
				return PNJFNFMIEAA.Received;
			}
			return PNJFNFMIEAA.CanReceive;
		}
		return PNJFNFMIEAA.NotComplete;
	}
}
