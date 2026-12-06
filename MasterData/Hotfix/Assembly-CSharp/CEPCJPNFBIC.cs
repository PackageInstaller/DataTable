public static class CEPCJPNFBIC
{
	public static string OLJNPGFPNFD(int IHCHOJFOAAJ)
	{
		LJBEOFKBICE dataById = LKPKEOCIFAI.LBHEMIFFIHD.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
		if (dataById == null)
		{
			return $"功能提示信息 id = {IHCHOJFOAAJ} 未在 CodeHint 表格里配置 请找相关负责Hint 策划";
		}
		return dataById.NHIJNFCHPLL;
	}

	public static string LLGLLCJHIPL(int IHCHOJFOAAJ)
	{
		return JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(IHCHOJFOAAJ).NHIJNFCHPLL);
	}
}
