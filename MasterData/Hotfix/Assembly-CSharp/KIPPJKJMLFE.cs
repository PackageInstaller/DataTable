using CommonFrameWork;

public class KIPPJKJMLFE
{
	private NDPFEINONAK LIBJHDKCLGM;

	public uint BJHIGAPDGBP => LIBJHDKCLGM.IHCHOJFOAAJ;

	public string JNKJGPLPKNN => LIBJHDKCLGM.JNKJGPLPKNN.EFBNCCHMFCE;

	public uint PAPJDGEPNMB => LIBJHDKCLGM.GEGHENLENEF;

	public uint JFGFCAEPGNK => LIBJHDKCLGM.HBKAGACFDJP;

	public string HDJGHIGNODI => LIBJHDKCLGM.HDJGHIGNODI;

	public JHCFGJPMEPJ MKEOLDGOINF
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	public JHCFGJPMEPJ EMPMEEGDDMO
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	public bool PNPKGJGDIMB => Singleton<GKCDCMLKJON>.Instance.GMFONBFGLAG(this);

	public bool CEBFNMDHFAA => Singleton<GKCDCMLKJON>.Instance.KAIFBANEJLP(this);

	public bool ANIGFJEMAFD => Singleton<GKCDCMLKJON>.Instance.MOJOCPKNKLC(this);

	public float OIKKCBJGPPP()
	{
		uint num = Singleton<GKCDCMLKJON>.Instance.CFGCPCKAMNN(BJHIGAPDGBP);
		if (num > JFGFCAEPGNK)
		{
			num = JFGFCAEPGNK;
		}
		return (float)num / (float)JFGFCAEPGNK;
	}

	public KIPPJKJMLFE(NDPFEINONAK DMLAAAJAFLL)
	{
		LIBJHDKCLGM = DMLAAAJAFLL;
	}

	public int JJJALFFELEN()
	{
		if (PNPKGJGDIMB)
		{
			if (CEBFNMDHFAA)
			{
				return 2;
			}
			return 0;
		}
		return 1;
	}

	public string GFMLNLHILGP()
	{
		uint num = Singleton<GKCDCMLKJON>.Instance.CFGCPCKAMNN(BJHIGAPDGBP);
		if (num > JFGFCAEPGNK)
		{
			num = JFGFCAEPGNK;
		}
		uint num2 = JFGFCAEPGNK;
		string format = "<color=#1A2C33>{0}/{1}</color>";
		if (num >= num2 && JJJALFFELEN() == 0)
		{
			format = "<color=#CCBC90>{0}/{1}</color>";
		}
		string arg = num.ToString();
		string arg2 = JFGFCAEPGNK.ToString();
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
		return string.Format(format, arg, arg2);
	}
}
