using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using StaticTable;

public class KKCKODPIGNM
{
	public enum ECHJPHBBCLB
	{
		Offline,
		Connected_NoLogin,
		Connected_Login,
		Connected_Reconnecting,
		Closed
	}

	protected OIDNAEDHHNA ABMCBOLACMJ;

	protected EMPGHOMAFPH OLNNFAHAHMF;

	protected JCKFIGDOFFE CKPOFGGPFPD;

	[CompilerGenerated]
	private ECHJPHBBCLB FAEJJDBBKHC__BackingField;

	private HBBBADBKHDA FLABFMPDCFA = new HBBBADBKHDA();

	public ECHJPHBBCLB OIEEJNMMBEE
	{
		[CompilerGenerated]
		get
		{
			return FAEJJDBBKHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FAEJJDBBKHC__BackingField = value;
		}
	}

	public event Action PGHDJKOIEHN;

	protected virtual void BCMIACGNMLN()
	{
	}

	public virtual void HGEOMLMOCEE()
	{
		OIEEJNMMBEE = ECHJPHBBCLB.Connected_Login;
		CKPOFGGPFPD.DKFKCMCHGEI();
	}

	public void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		ABMCBOLACMJ?.Update(LPEDLCHNPJK, AANEOANGHGB);
		FLABFMPDCFA.Update();
	}

	public void FAHDBEACMNB()
	{
		OIEEJNMMBEE = ECHJPHBBCLB.Connected_NoLogin;
	}

	public virtual void PBDCKMCGLBN()
	{
		if (ABMCBOLACMJ != null)
		{
			ABMCBOLACMJ.GCOIBHGFMOC();
		}
	}

	public void KDJGOAOGOLM()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, GCJMMKHLHPN);
	}

	public void LPBENNCFGON(float MJEPEIGJJEK)
	{
		if (OLNNFAHAHMF != null)
		{
			OLNNFAHAHMF.HLBJPKDFBJB = MJEPEIGJJEK;
		}
	}

	public virtual void FGLHFNNDOOM()
	{
		OIEEJNMMBEE = ECHJPHBBCLB.Offline;
		NBFHDABCPBK(HBBBADBKHDA.FHCAKBGNMBD.OnDialogDisplayOpen);
	}

	public virtual void GOPFNGKPLGN()
	{
		OIEEJNMMBEE = ECHJPHBBCLB.Offline;
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, (object o) =>
		{
		}, null, -100, showCancelButton: false);
	}

	public virtual void NBFHDABCPBK(HBBBADBKHDA.FHCAKBGNMBD DCNCKLOKFJM)
	{
		FLABFMPDCFA.NBFHDABCPBK(DCNCKLOKFJM);
	}

	public EMPGHOMAFPH HKEAMBENCAC()
	{
		return OLNNFAHAHMF;
	}

	protected void GCJMMKHLHPN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ABMCBOLACMJ?.GCJMMKHLHPN((bool)DKMPBDOFJNA.PGLIFEADPLM);
	}

	public virtual void CAALPNDCCMA()
	{
		CKPOFGGPFPD.CFKEEFPCPPE();
	}

	public void NPDMGKJOMDO(EMPGHOMAFPH OLDKECHADPF, JCKFIGDOFFE GLEIAJANBDG)
	{
		OLNNFAHAHMF = OLDKECHADPF;
		CKPOFGGPFPD = GLEIAJANBDG;
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, GCJMMKHLHPN);
	}

	public void DAEJNMHPGPA()
	{
		PGHDJKOIEHN?.Invoke();
	}

	public virtual void CPBHFLMNCNG()
	{
		OIEEJNMMBEE = ECHJPHBBCLB.Connected_Reconnecting;
		BCMIACGNMLN();
	}

	public virtual void COMOOCECGDF()
	{
		OLNNFAHAHMF?.ENGADFKMDHK();
	}

	public virtual void PFJDKMCMFFE()
	{
		OIEEJNMMBEE = ECHJPHBBCLB.Connected_Login;
	}

	public virtual void BNMGLBOBEMG()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ <= -92)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void DKFKCMCHGEI()
	{
		ABMCBOLACMJ?.DKFKCMCHGEI();
	}

	public void NNLNLAGPJEB()
	{
		ABMCBOLACMJ?.KCOJFMBHIJF();
	}

	public void CFKEEFPCPPE()
	{
		ABMCBOLACMJ?.CFKEEFPCPPE();
	}

	public void HKEIIHONCDH()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ <= -92)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void PANJHNFKJCK()
	{
		OIEEJNMMBEE = ECHJPHBBCLB.Closed;
	}
}
