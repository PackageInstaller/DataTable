public class BattleEditGridArtData
{
	private BattleEditGridArtType type;

	public string id;

	public string title;

	public string path;

	public string subPath;

	public GridVector size;

	public BattleEditGridArtData(BattleEditGridArtType type, string id, string title, string resPath)
	{
		resPath = resPath.Trim();
		this.type = type;
		this.id = id;
		this.title = title;
		path = resPath;
		size = new GridVector(1, 1);
		if (type == BattleEditGridArtType.Card)
		{
			subPath = GetSubPathByResPathForCard(resPath);
		}
		else if (BattleEditScene.inst != null && BattleEditScene.inst.gridSetting.isOld)
		{
			subPath = GetSubPathByResPath(resPath);
		}
		else
		{
			subPath = GetSubPathByResPathV2(resPath);
		}
	}

	public static string GetSubPathByResPath(string resPath)
	{
		if (resPath == string.Empty)
		{
			return resPath;
		}
		resPath = resPath.Replace("\\", "/");
		return resPath.Substring(resPath.IndexOf("/MapGrid/auto/") + "/MapGrid/auto/".Length).Replace(".prefab", string.Empty);
	}

	public static string GetSubPathByResPathV2(string resPath)
	{
		if (resPath == string.Empty)
		{
			return resPath;
		}
		resPath = resPath.Replace("\\", "/");
		return resPath.Substring(resPath.IndexOf("/Scene/Grid/") + "/Scene/Grid/".Length).Replace(".prefab", string.Empty);
	}

	public static string GetSubPathByResPathForCard(string resPath)
	{
		if (resPath == string.Empty)
		{
			return resPath;
		}
		resPath = resPath.Replace("\\", "/");
		return resPath.Substring(resPath.IndexOf("Characters2D/") + "Characters2D/".Length).Replace(".prefab", string.Empty);
	}
}
