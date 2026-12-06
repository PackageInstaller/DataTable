using System.IO;
using CommonFrameWork;

public class EFFONEHGDLG : OLFPBHFIKGB
{
	protected ulong HKOEOANHMCI;

	protected bool NJGKICPJIHN;

	private bool LCPFJDJEFHP;

	public void Start()
	{
		if (!CAOJHKDDDIB())
		{
			NJGKICPJIHN = true;
			HKOEOANHMCI = 0uL;
		}
		else
		{
			CEBHCGJDAHG();
			MMIDJPDOJFF();
		}
	}

	protected virtual bool CAOJHKDDDIB()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void PBJDKGBCKDB(object KLEKEKBHFIK, CMJHCBNFFAF ILCDDLDDHCM)
	{
	}

	protected virtual void AGAPOKPAKLB(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
	{
	}

	public EFFONEHGDLG()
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

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	protected virtual void MMIDJPDOJFF()
	{
	}

	public void DGIHJOCHHPA()
	{
		if (LCPFJDJEFHP)
		{
			IPDGMHEOPHO();
		}
	}

	protected string ACMECEIEBJF()
	{
		string text = FFHMEDHDOCG.AFCJHBHEIOE() + "DownSizeTemp/";
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public ulong PGCMAAPABCK()
	{
		return HKOEOANHMCI;
	}

	private void CEBHCGJDAHG()
	{
		LCPFJDJEFHP = true;
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += PBHBHIMOGBP;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += AGAPOKPAKLB;
		Singleton<ILGCDGNEIGJ>.Instance.DNMJDHLJMCL += PBJDKGBCKDB;
	}

	public virtual void Update()
	{
	}

	protected virtual void PBHBHIMOGBP(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
	{
	}

	private void IPDGMHEOPHO()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= PBHBHIMOGBP;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= AGAPOKPAKLB;
		Singleton<ILGCDGNEIGJ>.Instance.DNMJDHLJMCL -= PBJDKGBCKDB;
	}
}
