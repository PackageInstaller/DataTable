using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

public class GCGMLBBBHIK : NLPBKEDKMMO
{
	[CompilerGenerated]
	private bool EJNMNJBLEBI__BackingField;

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

	public override FHLNDCEFOHF.FGEDBGBBLHL AKAPNCDMPOJ()
	{
		return CBONEFIFGHA(HJKEJOAHJMN);
	}

	public override void LPGHBBNLIFA()
	{
		if (IHFGDHGIMHD)
		{
			OLEKLGOMEEK.Enqueue(new MIEDADLBNNJ(this, HOMJKCMHFCE.OEFJKLGKDEC(104320)));
		}
		OLEKLGOMEEK.Enqueue(new GGDLPHDOJLF(this, IHFGDHGIMHD));
		OLEKLGOMEEK.Enqueue(new LHBLEHIJOPA(this));
		OLEKLGOMEEK.Enqueue(new GOCKJEJKIDO(this));
	}

	protected override void CGCFEGAGNJK()
	{
		base.CGCFEGAGNJK();
	}

	protected override void GMCLLBHDDGA()
	{
		GameSettingConfig.SetInt(ResUtils.KLFAIGOGECA, 1);
		ResUtils.PDMNIFOLHCD(ResUtils.HALJBLCHNNH.Deleted);
		if (IHFGDHGIMHD)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(104322));
		}
		base.GMCLLBHDDGA();
	}

	private FHLNDCEFOHF.FGEDBGBBLHL CBONEFIFGHA(DDDLCOPCDDI OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL == null)
		{
			return null;
		}
		List<string> list = OHOBGIGFMNL.AMKCKOJFGLI();
		string path = FFHMEDHDOCG.AFCJHBHEIOE();
		string mKPLGHLIBOA = FFHMEDHDOCG.MKPLGHLIBOA;
		string[] array = new string[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = Path.Combine(path, mKPLGHLIBOA, list.get_Item(i)).TrimEnd('/');
		}
		return new FHLNDCEFOHF.FGEDBGBBLHL(null, array);
	}

	public override void EALIIENGOPM()
	{
		base.EALIIENGOPM();
		ResUtils.PDMNIFOLHCD(ResUtils.HALJBLCHNNH.Deleting);
	}

	public GCGMLBBBHIK()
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
}
