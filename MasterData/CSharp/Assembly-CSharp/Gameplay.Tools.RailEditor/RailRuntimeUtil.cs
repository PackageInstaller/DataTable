using Azur.Gameplay.Core.Misc;

namespace Gameplay.Tools.RailEditor;

public class RailRuntimeUtil
{
	public const string ProgramAssetsFolderPath = "Config/World/RailConfig/railGroupEditor_{0}.asset";

	public static string GetRailEditorConfigAssetPath(int id)
	{
		return StringTool.Format("Config/World/RailConfig/railGroupEditor_{0}.asset", id);
	}

	public static string GetRailConfigAssetPath(int id)
	{
		return StringTool.Format("Config/World/RailConfig/railgroup_{0}.asset", id);
	}
}
