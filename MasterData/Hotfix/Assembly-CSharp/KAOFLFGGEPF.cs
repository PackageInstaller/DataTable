using System.IO;

public class KAOFLFGGEPF : OEOEHHODOMN
{
	private static NLHLGOCIKCJ LMGDHNFECMN;

	public static string CKBCALBNKDG(IDOAFPENDPP PLIAKPIMEOB)
	{
		return PLIAKPIMEOB.EMGFJFNMNGB + CJFACLOEAON() + ".unity";
	}

	public KAOFLFGGEPF(HNOIJIAPLAD PLIAKPIMEOB)
		: base(CKBCALBNKDG(PLIAKPIMEOB))
	{
	}

	public static string CJFACLOEAON()
	{
		/*Error: Unknown opcode: 0x24*/;
	}

	public static string GJOCNFJFGFM(IDOAFPENDPP PLIAKPIMEOB)
	{
		string path = PLIAKPIMEOB.JPKIHCJGKFK;
		string text = CJFACLOEAON().ToString();
		if (!string.IsNullOrEmpty(PLIAKPIMEOB.LAKBADFFOKM))
		{
			path = "Assets/ArtsResource/Scene/" + PLIAKPIMEOB.LAKBADFFOKM;
		}
		string text2 = $"_{PLIAKPIMEOB.IPAAIIGIIAF}_{PLIAKPIMEOB.KJBBMPMNNEI}".ToLower();
		string path2 = text + text2 + ".unity";
		return Path.Combine(path, text, text2, path2).Replace("\\", "/");
	}
}
