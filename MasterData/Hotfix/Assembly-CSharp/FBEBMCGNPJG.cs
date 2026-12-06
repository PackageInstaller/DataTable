using System;
using System.Runtime.CompilerServices;

public sealed class FBEBMCGNPJG : HIPGANEOFMH
{
	private Action KAJPKKCIMIC;

	[CompilerGenerated]
	private readonly IFFKOMPCMJO CEJAJEOGDAL__BackingField;

	[CompilerGenerated]
	private readonly long BLEGLECINDM__BackingField;

	[CompilerGenerated]
	private readonly int LOCFMJLDOKK__BackingField;

	[CompilerGenerated]
	private readonly bool POGKNHNDNME__BackingField;

	[CompilerGenerated]
	private bool PGJDMOBHPID__BackingField;

	[CompilerGenerated]
	private bool KLNABGPPHFE__BackingField;

	[CompilerGenerated]
	private bool OLFIBGGGIGM__BackingField;

	[CompilerGenerated]
	private bool OHELECOHJPE__BackingField;

	[CompilerGenerated]
	private bool CCPHDGLMNML__BackingField;

	[CompilerGenerated]
	private bool DKMCKFLAKMN__BackingField;

	public IFFKOMPCMJO BJHCINKIEBB
	{
		[CompilerGenerated]
		get
		{
			return CEJAJEOGDAL__BackingField;
		}
	}

	public long IEBJBCIMBDM
	{
		[CompilerGenerated]
		get
		{
			return BLEGLECINDM__BackingField;
		}
	}

	public int OHKADHDDPKK
	{
		[CompilerGenerated]
		get
		{
			return LOCFMJLDOKK__BackingField;
		}
	}

	public bool HCPJAAKAIKI
	{
		[CompilerGenerated]
		get
		{
			return POGKNHNDNME__BackingField;
		}
	}

	public bool BOFJFOOIMGD
	{
		[CompilerGenerated]
		get
		{
			return PGJDMOBHPID__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PGJDMOBHPID__BackingField = value;
		}
	}

	public bool ODGBPKBEIJK
	{
		[CompilerGenerated]
		get
		{
			return KLNABGPPHFE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KLNABGPPHFE__BackingField = value;
		}
	}

	public bool LDLOHDHKIHP
	{
		[CompilerGenerated]
		get
		{
			return OLFIBGGGIGM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLFIBGGGIGM__BackingField = value;
		}
	}

	public bool OMFKCOGDGBA
	{
		[CompilerGenerated]
		get
		{
			return OHELECOHJPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OHELECOHJPE__BackingField = value;
		}
	}

	public bool IMEDLGELFEL
	{
		[CompilerGenerated]
		get
		{
			return CCPHDGLMNML__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CCPHDGLMNML__BackingField = value;
		}
	}

	public bool CCGGAFAJNED
	{
		[CompilerGenerated]
		get
		{
			return DKMCKFLAKMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKMCKFLAKMN__BackingField = value;
		}
	}

	public bool EMDFNCPPNFH => BJHCINKIEBB.EMDFNCPPNFH(this);

	public bool OOHBAJEDGHA
	{
		get
		{
			if (!NBBCEBBBOCP && !IMEDLGELFEL)
			{
				return BJHCINKIEBB.EHFHJAJLJGJ;
			}
			return false;
		}
	}

	public bool GKIOBFHCBPH => BJHCINKIEBB.LDLOHDHKIHP;

	public bool NBBCEBBBOCP
	{
		get
		{
			if (!CCGGAFAJNED && !BJHCINKIEBB.GMKCODKAEKE)
			{
				return BJHCINKIEBB.HAKOBIMMNMC;
			}
			return true;
		}
	}

	private bool JIHFNPMCGDP
	{
		get
		{
			if (BJHCINKIEBB.FKHCDFCGPHF && !NBBCEBBBOCP)
			{
				return !IMEDLGELFEL;
			}
			return false;
		}
	}

	public void GDOPNHCGFLM()
	{
		if (JIHFNPMCGDP && !OMFKCOGDGBA)
		{
			LDLOHDHKIHP = false;
		}
	}

	public void EJBJELPPIMC(bool JEOCDBIGPGD)
	{
		if (IMEDLGELFEL)
		{
			return;
		}
		IMEDLGELFEL = true;
		KAJPKKCIMIC = null;
		if (!JEOCDBIGPGD)
		{
			HDOGNOLFICB();
			if (!HCPJAAKAIKI)
			{
				BJHCINKIEBB.CMDIPCEEPHO("必要技能执行失败");
			}
		}
	}

	internal void DEEGCGFIJFD()
	{
		Action kAJPKKCIMIC = KAJPKKCIMIC;
		KAJPKKCIMIC = null;
		try
		{
			kAJPKKCIMIC?.Invoke();
		}
		finally
		{
			IMEDLGELFEL = true;
		}
	}

	public void MBCFGMIDCNN(Action GOMBPMDDKIN)
	{
		if (GOMBPMDDKIN == null)
		{
			throw new ArgumentNullException("cancelExecution");
		}
		if (BJHCINKIEBB.FKHCDFCGPHF || BJHCINKIEBB.HAKOBIMMNMC || BJHCINKIEBB.GMKCODKAEKE || KAJPKKCIMIC != null)
		{
			throw new InvalidOperationException("参与者只能在组启动前绑定一次执行命令。");
		}
		KAJPKKCIMIC = GOMBPMDDKIN;
	}

	internal void HDOGNOLFICB()
	{
		if (!CCGGAFAJNED)
		{
			CCGGAFAJNED = true;
			LDLOHDHKIHP = false;
		}
	}

	public void GNMPKLNOHBP()
	{
		if (JIHFNPMCGDP && !OMFKCOGDGBA)
		{
			ODGBPKBEIJK = true;
		}
	}

	internal FBEBMCGNPJG(IFFKOMPCMJO NLNIODAMACF, long MGCHOMNCHKJ, int ODMNGJMNOBH, bool PEPENMNKCJB)
	{
		CEJAJEOGDAL__BackingField = NLNIODAMACF;
		BLEGLECINDM__BackingField = MGCHOMNCHKJ;
		LOCFMJLDOKK__BackingField = ODMNGJMNOBH;
		POGKNHNDNME__BackingField = PEPENMNKCJB;
	}

	public void KAPKCHJHFKP()
	{
		if (JIHFNPMCGDP)
		{
			OMFKCOGDGBA = true;
			LDLOHDHKIHP = false;
		}
	}

	public void PHEDOGCMFHH()
	{
		if (JIHFNPMCGDP)
		{
			BOFJFOOIMGD = true;
		}
	}

	public void IILIHPPMOBM()
	{
		if (JIHFNPMCGDP && !OMFKCOGDGBA)
		{
			LDLOHDHKIHP = true;
		}
	}
}
