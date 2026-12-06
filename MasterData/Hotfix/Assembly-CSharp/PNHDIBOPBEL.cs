public class PNHDIBOPBEL
{
	public const int MMFDPIFNIEB = 1;

	public static bool KBIEFJDAOAF(HOOKCBGHHLC LKALAAJENMF, out int PLDNADKNAIA)
	{
		PLDNADKNAIA = 0;
		FBFDFGNIIIO fBFDFGNIIIO = LKALAAJENMF?.AJEBCHOEHBH?.IGALNPFNMAD;
		if (fBFDFGNIIIO == null)
		{
			return false;
		}
		uint num = fBFDFGNIIIO.MBEPNKBIGEC;
		if (num != 0)
		{
			PLDNADKNAIA = (int)num;
		}
		return PLDNADKNAIA > 0;
	}

	public static bool AKEHLAPOONJ(HOOKCBGHHLC LKALAAJENMF)
	{
		int PLDNADKNAIA;
		return KBIEFJDAOAF(LKALAAJENMF, out PLDNADKNAIA);
	}

	public static string JIAKDABOCMA(long GFPBNHEEFCP)
	{
		LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6079L);
		if (dataById == null)
		{
			return $"{GFPBNHEEFCP}";
		}
		string arg = MHCKECCEIAH.DGFGJMINGKG(GFPBNHEEFCP);
		return string.Format(JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIJNFCHPLL), arg);
	}

	public static bool NIPCLKLDGOI(uint KKEKLOFIBOE, out HOOKCBGHHLC PLDNADKNAIA)
	{
		PLDNADKNAIA = null;
		INANBOKMMBD dataById = LKPKEOCIFAI.FGIBHMGMGCN.GetDataById(KKEKLOFIBOE);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.LPHICCKHLFC)
		{
			PLDNADKNAIA = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
			if (PLDNADKNAIA != null && PLDNADKNAIA.IJIKJPIEEGG == BNHJPKNHGOC.OTS14NormalCharge)
			{
				return true;
			}
		}
		return false;
	}

	public static bool FBHPJKMJGOC(HOOKCBGHHLC LKALAAJENMF, out string PLDNADKNAIA)
	{
		PLDNADKNAIA = null;
		if (LKALAAJENMF == null)
		{
			return false;
		}
		uint num = LKALAAJENMF.IHCHOJFOAAJ;
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(num);
		if (dataById == null)
		{
			return false;
		}
		PLDNADKNAIA = dataById.HHDFJNIKOAO;
		return !string.IsNullOrEmpty(PLDNADKNAIA);
	}

	public PNHDIBOPBEL()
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
}
