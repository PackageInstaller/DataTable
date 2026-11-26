using Azur.Gameplay.Core.Misc;
using Cysharp.Text;

namespace Azur.Gameplay.STP;

public static class STPUtil
{
	public static string GetSTPAssetPath(int sceneId, int stpId)
	{
		return StringTool.Format("Config/World/STP/{0}/stp_{1}.asset", sceneId, stpId);
	}

	public static string GetSTPAssetFullPath(int sceneId, int stpId)
	{
		string sTPAssetPath = GetSTPAssetPath(sceneId, stpId);
		return StringTool.Format("{0}{1}", "Assets/ResourcesAssets/", sTPAssetPath);
	}

	public static string GetSTPAnimatorExportDataPath(string animatorName)
	{
		string arg = ZString.Format("Config/World/STP/{0}.asset", animatorName);
		return ZString.Format("{0}{1}", "Assets/ResourcesAssets/", arg);
	}

	public static string GetSTPAnimatorExportRuntimeDataPath(string animatorName)
	{
		return ZString.Format("Config/World/STP/{0}.asset", animatorName);
	}
}
