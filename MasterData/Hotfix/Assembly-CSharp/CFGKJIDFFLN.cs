using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class CFGKJIDFFLN : EGDFHCLGNNK
{
	[CompilerGenerated]
	private bool IJAGKLIFOAA__BackingField;

	[CompilerGenerated]
	private bool MGIMIHPHOJK__BackingField;

	[CompilerGenerated]
	private bool GKAOELGAIDA__BackingField;

	[CompilerGenerated]
	private string IMKIJABEEPF__BackingField;

	[CompilerGenerated]
	private fix64 PCAMLJAIDFF__BackingField;

	[CompilerGenerated]
	private bool AEHNLNMIIFO__BackingField;

	[CompilerGenerated]
	private bool NPLHFNBHDPH__BackingField;

	[CompilerGenerated]
	private Dictionary<uint, float> HLKEHLGJDKB__BackingField = new Dictionary<uint, float>(8);

	private Queue<JHBBJCFBLBE> FJCIPLOMOHH = new Queue<JHBBJCFBLBE>();

	public bool LHEFHKGNANO
	{
		[CompilerGenerated]
		get
		{
			return IJAGKLIFOAA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IJAGKLIFOAA__BackingField = value;
		}
	}

	public bool FOBPJKHOMBP
	{
		[CompilerGenerated]
		get
		{
			return MGIMIHPHOJK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MGIMIHPHOJK__BackingField = value;
		}
	}

	public bool KPCHBPOKNFE
	{
		[CompilerGenerated]
		get
		{
			return GKAOELGAIDA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GKAOELGAIDA__BackingField = value;
		}
	}

	public string BMJDMJJHGHO
	{
		[CompilerGenerated]
		get
		{
			return IMKIJABEEPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMKIJABEEPF__BackingField = value;
		}
	}

	public fix64 INNDIKKINDJ
	{
		[CompilerGenerated]
		get
		{
			return PCAMLJAIDFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PCAMLJAIDFF__BackingField = value;
		}
	}

	public bool AMOHIFAIJMH
	{
		[CompilerGenerated]
		get
		{
			return AEHNLNMIIFO__BackingField;
		}
		[CompilerGenerated]
		set
		{
			AEHNLNMIIFO__BackingField = value;
		}
	}

	public bool DDIMKKJBNKI
	{
		[CompilerGenerated]
		get
		{
			return NPLHFNBHDPH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NPLHFNBHDPH__BackingField = value;
		}
	}

	public Dictionary<uint, float> LMKDNBJGMKO
	{
		[CompilerGenerated]
		get
		{
			return HLKEHLGJDKB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HLKEHLGJDKB__BackingField = value;
		}
	}

	public void MCPDFPIEPHO(bool OLNJLCGMCGL)
	{
		KPCHBPOKNFE = OLNJLCGMCGL;
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		LHEFHKGNANO = KGLHBNLBMMA;
	}

	public override void GGMBBFPLMHH()
	{
		NIJCKENBIHJ();
		LHEFHKGNANO = true;
		FOBPJKHOMBP = false;
		BMJDMJJHGHO = null;
		KPCHBPOKNFE = false;
	}

	public void FINJDMENKLM(uint DCNCKLOKFJM, float LMPKNNDBFFF)
	{
		LMKDNBJGMKO.set_Item(DCNCKLOKFJM, LMPKNNDBFFF);
	}

	public void PEEIDOMACAJ(fix64 GMLNMKJCLGK)
	{
		INNDIKKINDJ = GMLNMKJCLGK;
	}

	public override void NIJCKENBIHJ()
	{
		FJCIPLOMOHH?.Clear();
	}

	public void GLGDGONNDCH(string LJOKKHADJFE)
	{
		BMJDMJJHGHO = LJOKKHADJFE;
	}

	public void IJIMDHPALKI(JHBBJCFBLBE IPGDKGJKDNO)
	{
		FJCIPLOMOHH.Enqueue(IPGDKGJKDNO);
	}

	public Queue<JHBBJCFBLBE> OMFLKFNKLHD()
	{
		return FJCIPLOMOHH;
	}

	public void EDAPCAOIBNC(bool ACLFMBOGKNM)
	{
		FOBPJKHOMBP = ACLFMBOGKNM;
	}
}
