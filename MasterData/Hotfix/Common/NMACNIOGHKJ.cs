using System.Diagnostics;
using System.Runtime.CompilerServices;

[DebuggerDisplay("Text = {Text}, ID = {ID}, Index = {Index}")]
[DebuggerStepThrough]
public struct NMACNIOGHKJ
{
	public static readonly NMACNIOGHKJ KCACOICILOO;

	private HJAGEPFGBJC IHCHOJFOAAJ;

	private string EFAOABPGIJN;

	private int JFDBEBMJNEE;

	private int? KMIPOIEIBOB;

	public HJAGEPFGBJC GPNEDNDNELJ
	{
		get
		{
			return IHCHOJFOAAJ;
		}
		set
		{
			IHCHOJFOAAJ = value;
			KMIPOIEIBOB = null;
		}
	}

	public string ODABMLGKIBL
	{
		get
		{
			return EFAOABPGIJN;
		}
		set
		{
			EFAOABPGIJN = value;
			KMIPOIEIBOB = null;
		}
	}

	public int JGHOMMNALCB
	{
		get
		{
			return JFDBEBMJNEE;
		}
		set
		{
			JFDBEBMJNEE = value;
			KMIPOIEIBOB = null;
		}
	}

	[SpecialName]
	public static string MEKONCAOKFG(NMACNIOGHKJ IMBDBDFDNLH)
	{
		return IMBDBDFDNLH.EFAOABPGIJN;
	}

	public override int GetHashCode()
	{
		if (!KMIPOIEIBOB.HasValue)
		{
			KMIPOIEIBOB = GPNEDNDNELJ.GetHashCode();
			KMIPOIEIBOB ^= ODABMLGKIBL.GetHashCode();
			KMIPOIEIBOB ^= JGHOMMNALCB.GetHashCode();
		}
		return KMIPOIEIBOB.Value;
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return false;
		}
		if (BPNAMLNEDMJ is NMACNIOGHKJ)
		{
			return AANOMJOAADJ((NMACNIOGHKJ)BPNAMLNEDMJ);
		}
		return false;
	}

	public bool AANOMJOAADJ(NMACNIOGHKJ FLJLLILPOHI)
	{
		if ((object)FLJLLILPOHI == null)
		{
			return false;
		}
		if (GPNEDNDNELJ == FLJLLILPOHI.IHCHOJFOAAJ)
		{
			return ODABMLGKIBL == FLJLLILPOHI.ODABMLGKIBL;
		}
		return false;
	}

	public NMACNIOGHKJ PPCEDADICMA(HJAGEPFGBJC IHCHOJFOAAJ)
	{
		if (GPNEDNDNELJ != IHCHOJFOAAJ)
		{
			throw new FIGDPMNOMJK();
		}
		return this;
	}

	public NMACNIOGHKJ PPCEDADICMA(string EFAOABPGIJN)
	{
		if (ODABMLGKIBL != EFAOABPGIJN)
		{
			throw new FIGDPMNOMJK();
		}
		return this;
	}

	static NMACNIOGHKJ()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public override string ToString()
	{
		return EFAOABPGIJN;
	}
}
