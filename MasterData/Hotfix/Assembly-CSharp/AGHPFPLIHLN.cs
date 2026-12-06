using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;

[DefaultMember("Item")]
public class AGHPFPLIHLN : LBDJCGMCLHL
{
	public Dictionary<MBEJKDHHKPO, uint> OMDCNGBIJJM = new Dictionary<MBEJKDHHKPO, uint>(8);

	[CompilerGenerated]
	private MECPMNFJJNA COKLJFKEEAH__BackingField;

	[CompilerGenerated]
	private bool OBEFEAIGDBM__BackingField;

	[CompilerGenerated]
	private bool JOPEJFIMPLK__BackingField;

	[CompilerGenerated]
	private uint HFPDBJLMMNF__BackingField;

	[CompilerGenerated]
	private uint FLGHAICFPIN__BackingField;

	public global::CPFGEBAMIBM<uint, uint> CMHCIJEOEOO = new global::CPFGEBAMIBM<uint, uint>();

	private global::CPFGEBAMIBM<uint, uint> EBPILJPLLAM;

	public static bool FGHHHIOKMCH;

	public static bool OMDAELMEPPL;

	// C# has no syntax for parameterized property 'BBIPLPPPFFN'.
	public bool JOKJKBCBJAG(MBEJKDHHKPO LIGNEHLDCCF)
	{
		if (OMDCNGBIJJM.TryGetValue(LIGNEHLDCCF, out var value))
		{
			return value != 0;
		}
		OMDCNGBIJJM.Add(LIGNEHLDCCF, 0u);
		return false;
	}

	public MECPMNFJJNA DAOHDLJJHAB
	{
		[CompilerGenerated]
		get
		{
			return COKLJFKEEAH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			COKLJFKEEAH__BackingField = value;
		}
	}

	public bool LADOMFNPHAO
	{
		[CompilerGenerated]
		get
		{
			return OBEFEAIGDBM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OBEFEAIGDBM__BackingField = value;
		}
	}

	public bool ADDGHOKHADA
	{
		[CompilerGenerated]
		get
		{
			return JOPEJFIMPLK__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOPEJFIMPLK__BackingField = value;
		}
	}

	public bool KHPDGHODMFO
	{
		get
		{
			if (!LADOMFNPHAO)
			{
				return ADDGHOKHADA;
			}
			return true;
		}
	}

	public uint CAALNAJGKJO
	{
		[CompilerGenerated]
		get
		{
			return HFPDBJLMMNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HFPDBJLMMNF__BackingField = value;
		}
	}

	public uint FNLEFMLEHNK
	{
		[CompilerGenerated]
		get
		{
			return FLGHAICFPIN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FLGHAICFPIN__BackingField = value;
		}
	}

	public override void NIJCKENBIHJ()
	{
		FNLEFMLEHNK = 0u;
		DENOHHHCDMK();
	}

	public void NMDOPODEDKO(uint DFEOLOMNKLF)
	{
		HPGFOIMBOID(DFEOLOMNKLF, OMDAELMEPPL);
	}

	public void LPPAJJGAGKC(MECPMNFJJNA DCNCKLOKFJM)
	{
		DAOHDLJJHAB = DCNCKLOKFJM;
		switch (DCNCKLOKFJM)
		{
		case MECPMNFJJNA.Dead:
			LADOMFNPHAO = true;
			break;
		case MECPMNFJJNA.Dying:
			ADDGHOKHADA = true;
			break;
		default:
			LADOMFNPHAO = false;
			ADDGHOKHADA = false;
			break;
		}
	}

	public void JPJIHGONFFH(global::EGKIFDODHGM<uint, uint> FGNENDIPBHM)
	{
		EBPILJPLLAM?.MODICEEOPPK(FGNENDIPBHM);
	}

	public override void GGMBBFPLMHH()
	{
		FNLEFMLEHNK = 0u;
	}

	public void HPGFOIMBOID(uint DFEOLOMNKLF, bool FDCNIHBPOAJ = true)
	{
		if (FNLEFMLEHNK != DFEOLOMNKLF)
		{
			uint jLLCLAIJBLO = FNLEFMLEHNK;
			FNLEFMLEHNK = DFEOLOMNKLF;
			EBPILJPLLAM?.KPOBJBNKLJP(jLLCLAIJBLO, DFEOLOMNKLF);
			if (FDCNIHBPOAJ)
			{
				CMHCIJEOEOO.KPOBJBNKLJP(jLLCLAIJBLO, DFEOLOMNKLF);
			}
		}
	}

	public void PAPLDMDILKL(uint DFEOLOMNKLF)
	{
		HPGFOIMBOID(DFEOLOMNKLF, FGHHHIOKMCH);
	}

	public override void DENOHHHCDMK()
	{
		base.DENOHHHCDMK();
		CMHCIJEOEOO.CLKGDNFMIEO();
		EBPILJPLLAM?.CLKGDNFMIEO();
	}

	public void JBHHOIBDGDE(global::EGKIFDODHGM<uint, uint> FGNENDIPBHM)
	{
		if (EBPILJPLLAM == null)
		{
			EBPILJPLLAM = new global::CPFGEBAMIBM<uint, uint>();
		}
		EBPILJPLLAM.BKLNOBHICGJ(FGNENDIPBHM);
	}

	public void KLGHMKENOCC(uint DCNCKLOKFJM)
	{
		CAALNAJGKJO = DCNCKLOKFJM;
	}
}
