namespace CSnap.Setting;

public class SettingConst
{
	public const string WORK_SPACE = "Assets/GameRes/Configs";

	public const string EDITOR_WORK_SPACE = "Assets/Settings";

	public static readonly string EDITOR_SETTINGS_PATH = SettingUtil.PathCombine("Assets/Settings", "EditorSettings");

	public static readonly string RUNTIME_SETTINGS_PATH = SettingUtil.PathCombine("Assets/GameRes/Configs", "RuntimeSettings");
}
