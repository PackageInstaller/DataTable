using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class IFFKOMPCMJO : IDisposable
{
	private readonly List<FBEBMCGNPJG> PBDKINFDOIB = new List<FBEBMCGNPJG>();

	private readonly Action<Exception> JGCHGMGGEMI;

	private FBEBMCGNPJG PIHEBDJHNIH;

	[CompilerGenerated]
	private bool FAGNHPIFHGB__BackingField;

	[CompilerGenerated]
	private bool NKFMFBNOBDH__BackingField;

	[CompilerGenerated]
	private bool LKAEPFEGHFI__BackingField;

	[CompilerGenerated]
	private bool BPAONLLOADM__BackingField;

	[CompilerGenerated]
	private string IIODPFMCMPE__BackingField;

	public bool LBHJEBLOOKP
	{
		get
		{
			if (FKHCDFCGPHF)
			{
				return PIHEBDJHNIH == null;
			}
			return false;
		}
	}

	public bool FKHCDFCGPHF
	{
		[CompilerGenerated]
		get
		{
			return FAGNHPIFHGB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FAGNHPIFHGB__BackingField = value;
		}
	}

	public bool GMKCODKAEKE
	{
		[CompilerGenerated]
		get
		{
			return NKFMFBNOBDH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NKFMFBNOBDH__BackingField = value;
		}
	}

	public bool HAKOBIMMNMC
	{
		[CompilerGenerated]
		get
		{
			return LKAEPFEGHFI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LKAEPFEGHFI__BackingField = value;
		}
	}

	public bool EHFHJAJLJGJ
	{
		[CompilerGenerated]
		get
		{
			return BPAONLLOADM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BPAONLLOADM__BackingField = value;
		}
	}

	public string GMBEBGHGCAN
	{
		[CompilerGenerated]
		get
		{
			return IIODPFMCMPE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IIODPFMCMPE__BackingField = value;
		}
	}

	public bool LDLOHDHKIHP
	{
		get
		{
			if (!GMKCODKAEKE && !HAKOBIMMNMC && PIHEBDJHNIH != null)
			{
				return PIHEBDJHNIH.LDLOHDHKIHP;
			}
			return false;
		}
	}

	public bool DDMMIDFHMNF => GMODBODOLKL(OPCIJGIEMLN.PrePerform);

	public bool PDAIIINOLGL => GMODBODOLKL(OPCIJGIEMLN.CorePerform);

	public bool CMCPNLKJALB
	{
		get
		{
			if (!FKHCDFCGPHF)
			{
				return false;
			}
			foreach (FBEBMCGNPJG item in PBDKINFDOIB)
			{
				if (!item.IMEDLGELFEL)
				{
					return false;
				}
			}
			return true;
		}
	}

	private bool GMODBODOLKL(OPCIJGIEMLN BKOJLNAADOK)
	{
		if (!FKHCDFCGPHF || GMKCODKAEKE || HAKOBIMMNMC)
		{
			return false;
		}
		foreach (FBEBMCGNPJG item in PBDKINFDOIB)
		{
			if (!MBKGMHBJGMK(item, BKOJLNAADOK))
			{
				return false;
			}
		}
		return true;
	}

	public bool AKGMCHBBNFF(FBEBMCGNPJG AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF == null || AGFOOEIJDHF.BJHCINKIEBB != this || !FKHCDFCGPHF)
		{
			return false;
		}
		foreach (FBEBMCGNPJG item in PBDKINFDOIB)
		{
			if (item != AGFOOEIJDHF && !item.IMEDLGELFEL && !item.CCGGAFAJNED)
			{
				return false;
			}
		}
		return true;
	}

	internal bool EMDFNCPPNFH(FBEBMCGNPJG LOHKCPEOOIB)
	{
		if (LOHKCPEOOIB.BJHCINKIEBB != this || LOHKCPEOOIB.NBBCEBBBOCP || LOHKCPEOOIB.IMEDLGELFEL || !DDMMIDFHMNF)
		{
			return false;
		}
		if (PIHEBDJHNIH != null && LOHKCPEOOIB != PIHEBDJHNIH)
		{
			return PIHEBDJHNIH.ODGBPKBEIJK;
		}
		return true;
	}

	public void EAIMAHBBBMI(OPCIJGIEMLN BKOJLNAADOK)
	{
		if (GMKCODKAEKE || HAKOBIMMNMC)
		{
			return;
		}
		foreach (FBEBMCGNPJG item in PBDKINFDOIB)
		{
			if (item.HCPJAAKAIKI && !MBKGMHBJGMK(item, BKOJLNAADOK))
			{
				item.HDOGNOLFICB();
			}
		}
	}

	public void Dispose()
	{
		if (HAKOBIMMNMC)
		{
			return;
		}
		foreach (FBEBMCGNPJG item in PBDKINFDOIB)
		{
			if (!item.HCPJAAKAIKI && !item.IMEDLGELFEL)
			{
				CMDIPCEEPHO("技能组在必要成员完成前被释放");
				break;
			}
		}
		HAKOBIMMNMC = true;
		GNAFHOICBKK();
	}

	public FBEBMCGNPJG HBADCEFODGB(long MGCHOMNCHKJ, int ODMNGJMNOBH, bool PEPENMNKCJB = false)
	{
		if (FKHCDFCGPHF || HAKOBIMMNMC || GMKCODKAEKE)
		{
			throw new InvalidOperationException("组启动或终止后不能追加参与者。");
		}
		FBEBMCGNPJG fBEBMCGNPJG = new FBEBMCGNPJG(this, MGCHOMNCHKJ, ODMNGJMNOBH, PEPENMNKCJB);
		PBDKINFDOIB.Add(fBEBMCGNPJG);
		return fBEBMCGNPJG;
	}

	public IFFKOMPCMJO(Action<Exception> ILKHFFLGGKK = null)
	{
		JGCHGMGGEMI = ILKHFFLGGKK;
	}

	internal bool ILKFHIFMGAJ(FBEBMCGNPJG LOHKCPEOOIB)
	{
		if (LOHKCPEOOIB != null)
		{
			return LOHKCPEOOIB == PIHEBDJHNIH;
		}
		return false;
	}

	public void CMDIPCEEPHO(string MOCNOCHBIGD)
	{
		if (GMKCODKAEKE || HAKOBIMMNMC)
		{
			return;
		}
		GMKCODKAEKE = true;
		GMBEBGHGCAN = MOCNOCHBIGD;
		foreach (FBEBMCGNPJG item in PBDKINFDOIB)
		{
			if (!item.IMEDLGELFEL)
			{
				item.HDOGNOLFICB();
			}
		}
		GNAFHOICBKK();
	}

	private static bool MBKGMHBJGMK(FBEBMCGNPJG LOHKCPEOOIB, OPCIJGIEMLN BKOJLNAADOK)
	{
		if (LOHKCPEOOIB.CCGGAFAJNED || LOHKCPEOOIB.IMEDLGELFEL)
		{
			return true;
		}
		return BKOJLNAADOK switch
		{
			OPCIJGIEMLN.PrePerform => LOHKCPEOOIB.BOFJFOOIMGD, 
			OPCIJGIEMLN.CorePerform => LOHKCPEOOIB.OMFKCOGDGBA, 
			OPCIJGIEMLN.CommandFinish => false, 
			_ => throw new ArgumentOutOfRangeException("barrier"), 
		};
	}

	public void Start(FBEBMCGNPJG JGLKDGCIIFO = null)
	{
		if (FKHCDFCGPHF || HAKOBIMMNMC || GMKCODKAEKE || PBDKINFDOIB.Count == 0)
		{
			throw new InvalidOperationException("技能组必须有参与者，且只能启动一次。");
		}
		if (JGLKDGCIIFO != null && (!PBDKINFDOIB.Contains(JGLKDGCIIFO) || JGLKDGCIIFO.HCPJAAKAIKI || JGLKDGCIIFO.NBBCEBBBOCP || JGLKDGCIIFO.IMEDLGELFEL))
		{
			throw new InvalidOperationException("跟随模式必须指定本组有效的必要参与者作为核心启动源。");
		}
		PIHEBDJHNIH = JGLKDGCIIFO;
		FKHCDFCGPHF = true;
	}

	public void NOPOJFJGEJO()
	{
		if (!GMKCODKAEKE && !HAKOBIMMNMC && PDAIIINOLGL)
		{
			EHFHJAJLJGJ = true;
		}
	}

	private void GNAFHOICBKK()
	{
		foreach (FBEBMCGNPJG item in PBDKINFDOIB)
		{
			if (!item.IMEDLGELFEL)
			{
				try
				{
					item.DEEGCGFIJFD();
				}
				catch (Exception obj)
				{
					JGCHGMGGEMI?.Invoke(obj);
				}
			}
		}
	}
}
