using UnityEngine;

namespace CSnap.Setting;

public class LocalizationSetting : RuntimeSetting<LocalizationSetting>
{
	[Header("编辑器语言包路径")]
	public string DynamicLanguagePath = "Assets/GameRes/Configs/Language";

	[Header("当前打包设定默认语言类型")]
	public string languageType = "en";

	[Header("当前玩家选择默认语言类型")]
	public string _languageSelectType = "en";

	[Header("玩家选择的多语言本地缓存key")]
	public string languagePlayerPrefsName = "XGame_PlayerTextLanguage";

	public string languageSelectType
	{
		get
		{
			return _languageSelectType;
		}
		set
		{
			_languageSelectType = value;
			Debug.LogFormat("[ProtoCsmsg.CS_Login] languageSelectType:" + _languageSelectType);
		}
	}
}
