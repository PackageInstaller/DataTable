using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

public class NMMNPLBJIGO : NLPBKEDKMMO
{
	[CompilerGenerated]
	private bool EJNMNJBLEBI__BackingField;

	private List<DMKMMCGGAKC> GJBLJDHAJBE;

	public string LAIPMIPPHJB;

	public bool IHFGDHGIMHD
	{
		[CompilerGenerated]
		get
		{
			return EJNMNJBLEBI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EJNMNJBLEBI__BackingField = value;
		}
	}

	private unsafe string CNLHNBMHPNB(DMKMMCGGAKC IHOFADGHMLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_0005: Stack underflow*/;
			/*Error near IL_0005: Unknown opcode: 0xEE*/;
		}
		if (/*Error near IL_0021: Stack underflow*/ != /*Error near IL_0021: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0022: Stack underflow*/ < /*Error near IL_0022: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0022: Read out of bounds.*/;
	}

	public NMMNPLBJIGO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (int)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Read out of bounds.*/;
		}
	}

	public override void EALIIENGOPM()
	{
		base.EALIIENGOPM();
		foreach (DMKMMCGGAKC item in GJBLJDHAJBE)
		{
			ResUtils.FGEGOENLNND(item, ResUtils.HALJBLCHNNH.Deleting);
		}
	}

	public void LPGHBBNLIFA(List<DMKMMCGGAKC> GGJODPLAGIM)
	{
		GJBLJDHAJBE = GGJODPLAGIM;
		PPICLKAJGIM();
		if (IHFGDHGIMHD)
		{
			OLEKLGOMEEK.Enqueue(new MIEDADLBNNJ(this, HOMJKCMHFCE.OEFJKLGKDEC(104320)));
		}
		OLEKLGOMEEK.Enqueue(new GOCKJEJKIDO(this));
	}

	private void PPICLKAJGIM()
	{
		LAIPMIPPHJB = "Assets/ArtsResource/Audio/CriWare";
	}

	public override FHLNDCEFOHF.FGEDBGBBLHL AKAPNCDMPOJ()
	{
		List<string> list = new List<string>();
		foreach (DMKMMCGGAKC item3 in GJBLJDHAJBE)
		{
			string arg = CNLHNBMHPNB(item3);
			string path = $"{LAIPMIPPHJB}/{arg}";
			string path2 = $"{LAIPMIPPHJB}/Voice/{arg}";
			string path3 = FFHMEDHDOCG.AFCJHBHEIOE();
			string item = Path.Combine(path3, FFHMEDHDOCG.MKPLGHLIBOA, path);
			string item2 = Path.Combine(path3, FFHMEDHDOCG.MKPLGHLIBOA, path2);
			list.Add(item);
			list.Add(item2);
		}
		return new FHLNDCEFOHF.FGEDBGBBLHL(list.ToArray(), null);
	}

	protected override void GMCLLBHDDGA()
	{
		foreach (DMKMMCGGAKC item in GJBLJDHAJBE)
		{
			ResUtils.FGEGOENLNND(item, ResUtils.HALJBLCHNNH.Deleted);
		}
		if (IHFGDHGIMHD)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(104322));
		}
		base.GMCLLBHDDGA();
	}
}
