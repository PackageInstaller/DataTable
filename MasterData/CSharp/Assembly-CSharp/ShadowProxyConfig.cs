using System.Collections.Generic;

public static class ShadowProxyConfig
{
	public static string AstPath = "Character/ast_shadowProxyRendererCollector.asset";

	public static List<string> AvatarIds = new List<string>
	{
		"pre_2_81_500324", "pre_2_81_500042", "pre_2_81_500026", "pre_1_05_107002", "pre_1_07_101010", "pre_1_03_108002", "pre_1_04_700025", "pre_1_04_700024", "pre_1_04_700286", "pre_1_05_700285",
		"pre_1_04_700283", "pre_1_04_700130"
	};

	public static List<string> GetArtsFbx()
	{
		List<string> list = new List<string>();
		foreach (string avatarId in AvatarIds)
		{
			string[] array = avatarId.Split('_');
			string item = "Assets/Arts/Character/Avatar/" + array[1] + "/Mesh/ShadowProxy/" + array[2] + "/" + array[3] + "/Model/fbx_" + array[2] + "_shadowproxy_" + array[3] + ".fbx";
			list.Add(item);
		}
		return list;
	}
}
