using System.Runtime.CompilerServices;
using AVG3DSystem;
using CommonFrameWork;
using LogEngine;

public class CECNNCPPNOC
{
	private AVG3DEngine KABEFJGNOMD;

	private string LOCJIFHCAPD = "";

	private bool IGFDKGHPMNP;

	private bool MMAPECEKNPK = true;

	private AJKNCHEJGEA EHGKMIIHGNB;

	private uint FOBKMKEEFOO;

	private uint LJHCPIFKBPF;

	public AVG3DEngine AFCNKFAELJK => KABEFJGNOMD;

	public bool IGBHOCONEEK => IGFDKGHPMNP;

	public uint PDCFPHCGDOI => FOBKMKEEFOO;

	public uint BCEGPOCBEFE => LJHCPIFKBPF;

	private uint DJCJFEGHLGH()
	{
		if (KABEFJGNOMD == null || KABEFJGNOMD.IBLHFEPPAHI == null || KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			return 0u;
		}
		LOAFHNPIJMJ dataById = LKPKEOCIFAI.GOLJKKHFKPG.GetDataById(KABEFJGNOMD.IBLHFEPPAHI.MetaData.BJHIGAPDGBP);
		if (dataById == null)
		{
			return 0u;
		}
		return LKPKEOCIFAI.PKDGJKFCLBO.GetDataById(dataById.GINJEDEPCKP)?.IMCEAAIMCFL ?? 0;
	}

	public CECNNCPPNOC(AVG3DEngine KABEFJGNOMD)
	{
		this.KABEFJGNOMD = KABEFJGNOMD;
	}

	private bool KNEKNLDPAFE()
	{
		return KABEFJGNOMD?.IBLHFEPPAHI?.MetaData?.GKLNJBICKJJ ?? false;
	}

	public void GEMAAPPFMFO(string LOCJIFHCAPD)
	{
		this.LOCJIFHCAPD = LOCJIFHCAPD;
	}

	[CompilerGenerated]
	private unsafe void PCPPNJLGGIM(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xEA*/;
	}

	public bool DGFNHEKFACP()
	{
		if (!KABEFJGNOMD.AKFBPHIKGDJ.NPDAPFPACPI)
		{
			return false;
		}
		if (CDNAPMDGCEO())
		{
			return false;
		}
		if (DJCJFEGHLGH() != 0)
		{
			return true;
		}
		return false;
	}

	public unsafe void OEJCBBMJHLG()
	{
		if (!KABEFJGNOMD.BAECKMHJHKB.GCKEKIHDCJN)
		{
			LoggerHelper.Info("AVG3D [AVG3DSkipManager] MainThread is not playing");
		}
		else if (!KABEFJGNOMD.AKFBPHIKGDJ.NBKJEBIIDAL)
		{
			LoggerHelper.Info("AVG3D [AVG3DSkipManager] 跳过被禁用");
		}
		else
		{
			if (!MMAPECEKNPK)
			{
				return;
			}
			MMAPECEKNPK = false;
			if (EHGKMIIHGNB != null)
			{
				EHGKMIIHGNB.OFCHJEBIIKP();
			}
			EHGKMIIHGNB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xEA*/;
			});
			if (GFDDOPKABIG(KABEFJGNOMD.BAECKMHJHKB.HPLPHLEFEFM) == "")
			{
				return;
			}
			if (AFCNKFAELJK.DKNAPGFFHBI.OADHMKJJIFN())
			{
				IGFDKGHPMNP = true;
				return;
			}
			uint num = DJCJFEGHLGH();
			if (num == 1)
			{
				IGFDKGHPMNP = true;
			}
		}
	}

	private uint NEEHEFCMLPP()
	{
		if (KABEFJGNOMD == null || KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			return 0u;
		}
		LOAFHNPIJMJ dataById = LKPKEOCIFAI.GOLJKKHFKPG.GetDataById(KABEFJGNOMD.IBLHFEPPAHI.MetaData.BJHIGAPDGBP);
		if (dataById == null)
		{
			return 0u;
		}
		return LKPKEOCIFAI.PKDGJKFCLBO.GetDataById(dataById.GINJEDEPCKP)?.ADLFGPNMCDA ?? 0;
	}

	public void NIJCKENBIHJ()
	{
		if (EHGKMIIHGNB != null)
		{
			EHGKMIIHGNB.OFCHJEBIIKP();
		}
		EHGKMIIHGNB = null;
		LOCJIFHCAPD = "";
		IGFDKGHPMNP = false;
		MMAPECEKNPK = true;
		KABEFJGNOMD.AKCBLNDDJFG();
	}

	public bool ICLPPCLADIF()
	{
		if (!KABEFJGNOMD.AKFBPHIKGDJ.HDHJJDOJLOG)
		{
			return false;
		}
		if (KNEKNLDPAFE())
		{
			return false;
		}
		if (NEEHEFCMLPP() != 0)
		{
			return true;
		}
		return false;
	}

	private bool CDNAPMDGCEO()
	{
		return KABEFJGNOMD?.IBLHFEPPAHI?.MetaData?.LCKMGCLKDGK ?? false;
	}

	[CompilerGenerated]
	private unsafe void JOOIPIFCLOG(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xEA*/;
	}

	public unsafe void HMBFGKANKEO()
	{
		if (!MMAPECEKNPK)
		{
			return;
		}
		MMAPECEKNPK = false;
		LJHCPIFKBPF++;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xEA*/;
		});
		uint num = NEEHEFCMLPP();
		if (num == 1)
		{
			KABEFJGNOMD.BAECKMHJHKB.OLBGECEENCE();
		}
	}

	public void PEHPPFLMAMF()
	{
		FOBKMKEEFOO = 0u;
		LJHCPIFKBPF = 0u;
	}

	public void GKAFILOIFGL()
	{
		FOBKMKEEFOO++;
	}

	public string GFDDOPKABIG(DCHOHJHIGOA IMGMGNEHCGF)
	{
		if (IMGMGNEHCGF == null)
		{
			return LOCJIFHCAPD;
		}
		if (IMGMGNEHCGF.JIHMJKMMILL == LOCJIFHCAPD)
		{
			return "";
		}
		if (LOCJIFHCAPD != "")
		{
			return LOCJIFHCAPD;
		}
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData != null && KABEFJGNOMD.IBLHFEPPAHI.MetaData.LGBDOLHEMDN.Count != 0)
		{
			string jIHMJKMMILL = IMGMGNEHCGF.JIHMJKMMILL;
			if (KABEFJGNOMD.IBLHFEPPAHI.MetaData != null && KABEFJGNOMD.IBLHFEPPAHI.MetaData.LBOCHPOOGOP.ContainsKey(jIHMJKMMILL))
			{
				return KABEFJGNOMD.IBLHFEPPAHI.MetaData.LBOCHPOOGOP.get_Item(jIHMJKMMILL);
			}
		}
		return LOCJIFHCAPD;
	}
}
