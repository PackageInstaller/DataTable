using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IGGPMKCCPAA : DCDGFNLILCJ
{
	protected global::GDDADAPKHHF<CCDCOAOOJIJ> CMAPIFBJIEB;

	protected CCDCOAOOJIJ LEBCNGIAOLE;

	protected List<CCDCOAOOJIJ> JGEJMLAMDME;

	private bool GJLKMPPAFMD;

	[CompilerGenerated]
	private BMMAPBPDKFG LFLGCLMEALD__BackingField;

	[CompilerGenerated]
	private FOLIEOFGDCF HOHCOKPHMOF__BackingField;

	[CompilerGenerated]
	private long PIACFMJBPNO__BackingField;

	public BMMAPBPDKFG AGDLCHJMLEI
	{
		[CompilerGenerated]
		get
		{
			return LFLGCLMEALD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LFLGCLMEALD__BackingField = value;
		}
	}

	public virtual bool GHMDAAPAMHM
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public FOLIEOFGDCF FGHIOHCPJCF
	{
		[CompilerGenerated]
		get
		{
			return HOHCOKPHMOF__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HOHCOKPHMOF__BackingField = value;
		}
	}

	public long EKOGLCCPAPK
	{
		[CompilerGenerated]
		get
		{
			return PIACFMJBPNO__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PIACFMJBPNO__BackingField = value;
		}
	}

	public virtual void Update()
	{
		if (EJDNGDNKGOK())
		{
			return;
		}
		EMNJOFGBOFO();
		do
		{
			if (LEBCNGIAOLE == null)
			{
				if (CMAPIFBJIEB.Count <= 0)
				{
					if (JGEJMLAMDME.Count == 0)
					{
						HOBJOPKIAIN(JEOCDBIGPGD: true);
					}
					break;
				}
				LEBCNGIAOLE = CMAPIFBJIEB.Dequeue();
				FGHIOHCPJCF.KOPOLCBDIDH.MDMDDDJGCGH(LEBCNGIAOLE);
			}
			if (LEBCNGIAOLE.OGLKPEKPCIA)
			{
				LEBCNGIAOLE = null;
			}
			else if (LEBCNGIAOLE.NLMNBKMJKAG)
			{
				JGEJMLAMDME.Add(LEBCNGIAOLE);
				NPDAPGIODFL(LEBCNGIAOLE);
				LEBCNGIAOLE = null;
			}
		}
		while (LEBCNGIAOLE == null);
	}

	public long GPBNJHGOAIM()
	{
		return FGHIOHCPJCF.GPNEDNDNELJ;
	}

	public virtual void DGFCIHCNDKP()
	{
		FGHIOHCPJCF.KOPOLCBDIDH.ANOMHBEIMAO(this);
		GJLKMPPAFMD = true;
	}

	public virtual void HOBJOPKIAIN(bool JEOCDBIGPGD)
	{
		if (CMAPIFBJIEB != null)
		{
			CMAPIFBJIEB.Clear();
			global::CBJBMMNFNCJ<global::GDDADAPKHHF<CCDCOAOOJIJ>>.ReleaseGlobal(CMAPIFBJIEB);
			CMAPIFBJIEB = null;
			JGEJMLAMDME.Clear();
			global::CBJBMMNFNCJ<List<CCDCOAOOJIJ>>.ReleaseGlobal(JGEJMLAMDME);
			JGEJMLAMDME = null;
			LEBCNGIAOLE = null;
		}
	}

	protected void EMNJOFGBOFO()
	{
		if (JGEJMLAMDME == null || JGEJMLAMDME.Count <= 0)
		{
			return;
		}
		for (int num = JGEJMLAMDME.Count - 1; num >= 0; num--)
		{
			if (JGEJMLAMDME.get_Item(num).OGLKPEKPCIA)
			{
				JGEJMLAMDME.RemoveAt(num);
			}
		}
	}

	public bool NCHPFOOOJIJ()
	{
		if (FGHIOHCPJCF.GFBBPOKJGNF != GFBBPOKJGNF.kAlive)
		{
			return FGHIOHCPJCF.GFBBPOKJGNF == GFBBPOKJGNF.kDying;
		}
		return true;
	}

	public void BAKFHMJIJCA(CCDCOAOOJIJ EKKHGACDHMG)
	{
		if (EJDNGDNKGOK())
		{
			NKPCJIMOOLG.HCACLDKOOCC("命令已经结束,无效的设置动作行为！");
		}
		else if (CMAPIFBJIEB != null)
		{
			CMAPIFBJIEB.Enqueue(EKKHGACDHMG);
			EKKHGACDHMG.GHLHMEDANLJ = this;
		}
		else
		{
			NKPCJIMOOLG.HCACLDKOOCC("未知错误！");
		}
	}

	public void CMDIPCEEPHO()
	{
		if (JGEJMLAMDME != null && JGEJMLAMDME.Count > 0)
		{
			foreach (CCDCOAOOJIJ item in JGEJMLAMDME)
			{
				item.MHIOJJOMPLN();
				FGHIOHCPJCF.KOPOLCBDIDH.BPNJBPGJIKK(item);
			}
		}
		if (LEBCNGIAOLE != null)
		{
			LEBCNGIAOLE.MHIOJJOMPLN();
			FGHIOHCPJCF.KOPOLCBDIDH.BPNJBPGJIKK(LEBCNGIAOLE);
		}
		HOBJOPKIAIN(JEOCDBIGPGD: false);
	}

	public IGGPMKCCPAA(FOLIEOFGDCF HLENOEFFOKD, long CJJKMPMJOGB = 0L)
	{
		FGHIOHCPJCF = HLENOEFFOKD;
		EKOGLCCPAPK = CJJKMPMJOGB;
		CMAPIFBJIEB = global::CBJBMMNFNCJ<global::GDDADAPKHHF<CCDCOAOOJIJ>>.BPNNBLKPKGL();
		CMAPIFBJIEB.Clear();
		JGEJMLAMDME = global::CBJBMMNFNCJ<List<CCDCOAOOJIJ>>.BPNNBLKPKGL();
		JGEJMLAMDME.Clear();
		GJLKMPPAFMD = false;
	}

	public bool NNIFNFOKFHF()
	{
		return FGHIOHCPJCF.CPBHCKIFHKK;
	}

	protected virtual void NPDAPGIODFL(CCDCOAOOJIJ EKKHGACDHMG)
	{
	}

	public virtual bool EJDNGDNKGOK()
	{
		if (GJLKMPPAFMD && LEBCNGIAOLE == null && (CMAPIFBJIEB == null || CMAPIFBJIEB.Count == 0))
		{
			if (JGEJMLAMDME != null)
			{
				return JGEJMLAMDME.Count == 0;
			}
			return true;
		}
		return false;
	}
}
