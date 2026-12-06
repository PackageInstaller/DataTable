public static class JEMLDJCGGGK
{
	public const int INBNAPPOCHG = 5;

	public static CGNOBJICPKD CLCDOGLOIOB(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			1 => CGNOBJICPKD.Full, 
			2 => CGNOBJICPKD.Lower, 
			3 => CGNOBJICPKD.Upper, 
			4 => CGNOBJICPKD.Arm, 
			_ => CGNOBJICPKD.None, 
		};
	}

	public static EJEFKNGHPKO BONJCGBHFMB(EJEFKNGHPKO ACCGGGPIHAM, EJEFKNGHPKO FMDHHEJLPML)
	{
		if (LJGBNPFFJDM(ACCGGGPIHAM) >= LJGBNPFFJDM(FMDHHEJLPML))
		{
			return BDOIKGFFFLP(ACCGGGPIHAM);
		}
		return BDOIKGFFFLP(FMDHHEJLPML);
	}

	public static EJEFKNGHPKO BDOIKGFFFLP(EJEFKNGHPKO NECKPKCEBJM)
	{
		if (NECKPKCEBJM == EJEFKNGHPKO.Unset)
		{
			return EJEFKNGHPKO.IncumbentWins;
		}
		return NECKPKCEBJM;
	}

	private static int LJGBNPFFJDM(EJEFKNGHPKO NECKPKCEBJM)
	{
		return NECKPKCEBJM switch
		{
			EJEFKNGHPKO.Parallel => 0, 
			EJEFKNGHPKO.ChallengerWins => 1, 
			_ => 2, 
		};
	}

	public static int ECBCFEABELG(CGNOBJICPKD GDOKHMHOCKH)
	{
		return GDOKHMHOCKH switch
		{
			CGNOBJICPKD.Full => 1, 
			CGNOBJICPKD.Lower => 2, 
			CGNOBJICPKD.Upper => 3, 
			CGNOBJICPKD.Arm => 4, 
			_ => 0, 
		};
	}

	public static string HEAKDELLBPK(CGNOBJICPKD GDOKHMHOCKH)
	{
		return GDOKHMHOCKH switch
		{
			CGNOBJICPKD.Full => "全身", 
			CGNOBJICPKD.Lower => "下半身", 
			CGNOBJICPKD.Upper => "上半身", 
			CGNOBJICPKD.Arm => "手臂", 
			_ => "无身位", 
		};
	}
}
