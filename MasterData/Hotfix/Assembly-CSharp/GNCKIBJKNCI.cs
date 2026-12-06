using System.Runtime.CompilerServices;

public class GNCKIBJKNCI
{
	public enum GJMFPNNMIHJ
	{
		None = -1,
		Thousands,
		Fixed
	}

	public struct GCGLJMLGJKE
	{
		private GJMFPNNMIHJ HMMJBEPLKEG;

		private float IMBDBDFDNLH;

		private float LJDJALFOLAA;

		public GCGLJMLGJKE(GJMFPNNMIHJ HMMJBEPLKEG, float IMBDBDFDNLH)
		{
			this.IMBDBDFDNLH = IMBDBDFDNLH;
			this.HMMJBEPLKEG = HMMJBEPLKEG;
			LJDJALFOLAA = 0f;
			BHJJPNODBKE();
		}

		public GJMFPNNMIHJ MDNICBOJDAL()
		{
			return HMMJBEPLKEG;
		}

		public void HEFNMPNECFI(float IMBDBDFDNLH)
		{
			this.IMBDBDFDNLH = IMBDBDFDNLH;
			BHJJPNODBKE();
		}

		private void BHJJPNODBKE()
		{
			switch (HMMJBEPLKEG)
			{
			case GJMFPNNMIHJ.Fixed:
				LJDJALFOLAA = IMBDBDFDNLH;
				break;
			case GJMFPNNMIHJ.Thousands:
				LJDJALFOLAA = IMBDBDFDNLH * 0.001f;
				break;
			default:
				LJDJALFOLAA = IMBDBDFDNLH;
				NKPCJIMOOLG.HCACLDKOOCC("Default CalcValue");
				break;
			}
		}

		public void BAMMBMIOCGE(GJMFPNNMIHJ HMMJBEPLKEG)
		{
			this.HMMJBEPLKEG = HMMJBEPLKEG;
			BHJJPNODBKE();
		}

		public float PDDBIAKDJGB()
		{
			return LJDJALFOLAA;
		}
	}

	[CompilerGenerated]
	private MAJJKGOBIAC.LCJGKPGCDHA.LBAFIBJLMND.LOCBGPBFGFG.JAGGJCCHBPF EINLMPOKFCF__BackingField;

	private GCGLJMLGJKE FGEPKHPHEIM;

	private GCGLJMLGJKE FNLEFMLEHNK;

	public int MIHBFNAANKJ;

	public MAJJKGOBIAC.LCJGKPGCDHA.LBAFIBJLMND.LOCBGPBFGFG.JAGGJCCHBPF AIHBPPJJGDA
	{
		[CompilerGenerated]
		get
		{
			return EINLMPOKFCF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EINLMPOKFCF__BackingField = value;
		}
	}

	public float JCCNLHJFJGL()
	{
		return FNLEFMLEHNK.PDDBIAKDJGB();
	}

	public GJMFPNNMIHJ IIKKIPNLGCF()
	{
		return FNLEFMLEHNK.MDNICBOJDAL();
	}

	public GNCKIBJKNCI()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public float JPDOPGOLENP()
	{
		return FGEPKHPHEIM.PDDBIAKDJGB();
	}

	public GJMFPNNMIHJ EPAKGNHNFHH()
	{
		return FGEPKHPHEIM.MDNICBOJDAL();
	}

	public static GNCKIBJKNCI MBJEKCKOAJM(JGPJCNIDCEF JCHFKGHKDAF)
	{
		GNCKIBJKNCI gNCKIBJKNCI = new GNCKIBJKNCI();
		gNCKIBJKNCI.MIHBFNAANKJ = JCHFKGHKDAF.MEPIDPKEKLH;
		string[] array = JCHFKGHKDAF.PEMFHGIGLOO.Split(FOLNGIKNDAM.BMJKGGMKMKC);
		int num = array.Length;
		int num2 = 3;
		if (num < num2)
		{
			NKPCJIMOOLG.HCACLDKOOCC($" 综合修复中心,depotID:({JCHFKGHKDAF.CLNHJJCBNHI})数据错误 data = {JCHFKGHKDAF.PEMFHGIGLOO}  OnParseData length = {num} need {num2} ");
			return gNCKIBJKNCI;
		}
		if (int.TryParse(array[0], out var result))
		{
			gNCKIBJKNCI.AIHBPPJJGDA = (MAJJKGOBIAC.LCJGKPGCDHA.LBAFIBJLMND.LOCBGPBFGFG.JAGGJCCHBPF)result;
		}
		else
		{
			NKPCJIMOOLG.HCACLDKOOCC($" 综合修复中心,depotID:({JCHFKGHKDAF.CLNHJJCBNHI})数据错误,第0参数无法转换成治疗类型:{array[0]} ");
		}
		int num3 = 2;
		gNCKIBJKNCI.FGEPKHPHEIM = MICNCDIEKDK(array[num3], num3, JCHFKGHKDAF.CLNHJJCBNHI);
		int num4 = 1;
		gNCKIBJKNCI.FNLEFMLEHNK = MICNCDIEKDK(array[num4], num4, JCHFKGHKDAF.CLNHJJCBNHI);
		return gNCKIBJKNCI;
	}

	private static GCGLJMLGJKE MICNCDIEKDK(string BLBAOLKJKLI, int JFDBEBMJNEE, uint CKNLENFMAJO)
	{
		GJMFPNNMIHJ hMMJBEPLKEG = GJMFPNNMIHJ.None;
		float iMBDBDFDNLH = 0f;
		bool flag = true;
		string[] array = BLBAOLKJKLI.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		if (int.TryParse(array[0], out var result))
		{
			hMMJBEPLKEG = (GJMFPNNMIHJ)result;
		}
		else
		{
			flag = false;
		}
		if (float.TryParse(array[1], out var result2))
		{
			iMBDBDFDNLH = result2;
		}
		else
		{
			flag = false;
		}
		if (!flag)
		{
			NKPCJIMOOLG.HCACLDKOOCC($" 综合修复中心,depotID:({CKNLENFMAJO})数据错误,第{JFDBEBMJNEE}参数无法转换计算数值:{BLBAOLKJKLI} ");
		}
		return new GCGLJMLGJKE(hMMJBEPLKEG, iMBDBDFDNLH);
	}
}
