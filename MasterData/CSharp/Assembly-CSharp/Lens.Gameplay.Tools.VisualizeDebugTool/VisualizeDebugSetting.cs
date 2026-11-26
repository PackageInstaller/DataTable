using Lens.Framework.Utility;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class VisualizeDebugSetting
{
	public void Init()
	{
	}

	public void Load(BaseDebugAction action)
	{
		if (!string.IsNullOrEmpty(action.SaveKey) && PlayerPrefsUtility.HasKey(action.SaveKey))
		{
			action.Active = PlayerPrefsUtility.GetInt(action.SaveKey, 0, forceNoEncrypt: true) == 1;
		}
	}

	public void Save(BaseDebugAction action)
	{
		if (!string.IsNullOrEmpty(action.SaveKey))
		{
			PlayerPrefsUtility.SetInt(action.SaveKey, action.Active ? 1 : 0, forceNoEncrypt: true);
		}
	}
}
