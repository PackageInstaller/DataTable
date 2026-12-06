using System;

[Serializable]
public class EnvInfo
{
	public enum Type
	{
		Sandbox,
		TW_sh,
		TW_gf,
		CN_cs,
		CN_os,
		CN_sw
	}

	public string dirDomain = string.Empty;

	public string cdnDomain = string.Empty;

	public string urlAgreement = string.Empty;

	public string urlPrivacy = string.Empty;

	public string urlDeactivate = string.Empty;

	public string EnvMacro = string.Empty;

	public static string[] ArrAllMacroInEnv = new string[2] { "CUENV_CN", "CUENV_TW" };
}
