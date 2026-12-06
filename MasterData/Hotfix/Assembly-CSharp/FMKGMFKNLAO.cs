using System;
using CommonFrameWork;

internal static class FMKGMFKNLAO
{
	private const string DBJGLBOMDGI = "{}";

	private const string PEEBDMKHHFE = "指挥官";

	public static string JLMICOGNMBA(string CDDHFHBBCMD)
	{
		if (!string.Equals(CDDHFHBBCMD, "{}", StringComparison.Ordinal))
		{
			return CDDHFHBBCMD;
		}
		try
		{
			AccountNetCmdHandler accountNetCmdHandler = Singleton<AccountNetCmdHandler>.Instance;
			if (accountNetCmdHandler != null && accountNetCmdHandler.IsLogin())
			{
				string name = accountNetCmdHandler.GetName();
				if (!string.IsNullOrWhiteSpace(name))
				{
					return name;
				}
			}
		}
		catch
		{
		}
		try
		{
			string text = (LKPKEOCIFAI.GJBEGBIIAGH?.GetDataById(AdvEngineController.CommanderHintID))?.EIMFKKINHMG.EFBNCCHMFCE;
			if (!string.IsNullOrWhiteSpace(text))
			{
				return text;
			}
		}
		catch
		{
		}
		return "指挥官";
	}
}
