public static class MOJAIKNOANM
{
	public const string LIMKABOONDK = "DarKovGuideAuthoring";

	public const string BELCOBHJFPH = "Assets/ConfigPrefab/DarKov/Guide/DarKovGuideAuthoring.asset";

	public const string EKMCFBEOEPA = "DarKovGuideAuthoring.Enabled";

	public const string CPHAABPMEND = "local:";

	public const string EEONDHPKNNN = "本地配置";

	public const string HNMLHJCGJFG = "GuideAuthoringExport";

	public const int LFCAACDEBMK = 1;

	public const int GBMHFAFJJAL = 2;

	public const int KKJIBBDEPIE = 3;

	public const int HOFIBMNIMKO = 7;

	public const string MGGAHHHDNCH = "tutorial_group";

	public const string IFGHDAFBNIE = "tutorial_page";

	public const string PAOBOGMCEFK = "tutorial_ppt";

	public const string LJCOILIDGHB = "tutorial_resource";

	public const string BKLDMPCPOFF = "tutorial_anchor";

	public static readonly string[] PKEKCDGNLBA = new string[5] { "tutorial_group", "tutorial_page", "tutorial_ppt", "tutorial_resource", "tutorial_anchor" };

	public static string EJJHEDLGJAF(string KGAPEANHGBC)
	{
		return KGAPEANHGBC switch
		{
			"tutorial_group" => "引导组", 
			"tutorial_page" => "引导页", 
			"tutorial_ppt" => "图册", 
			"tutorial_resource" => "引导资源", 
			"tutorial_anchor" => "锚点", 
			_ => KGAPEANHGBC, 
		};
	}

	public static int PIHFAHAJGPJ(int KGLFBIJIJMI)
	{
		if (KGLFBIJIJMI <= 7)
		{
			return 0;
		}
		return 7;
	}
}
