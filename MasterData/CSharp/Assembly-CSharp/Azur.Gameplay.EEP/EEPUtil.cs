using Azur.Gameplay.Core.Misc;

namespace Azur.Gameplay.EEP;

public static class EEPUtil
{
	public static string GetEEPTemplateFullAssetPath(int templateId)
	{
		string eEPTemplateAssetPath = GetEEPTemplateAssetPath(templateId);
		return StringTool.Format("{0}{1}", "Assets/ResourcesAssets/", eEPTemplateAssetPath);
	}

	public static string GetEEPTemplateAssetPath(int templateId)
	{
		return StringTool.Format("Config/World/EEPTemplate/EEP_{0}.asset", templateId);
	}
}
