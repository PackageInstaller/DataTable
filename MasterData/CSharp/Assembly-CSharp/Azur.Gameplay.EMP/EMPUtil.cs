using Azur.Gameplay.Core.Misc;

namespace Azur.Gameplay.EMP;

public static class EMPUtil
{
	public static string GetEMPAssetPath(int sceneId, int empId)
	{
		return StringTool.Format("Config/World/EMP/{0}/emp_{1}.asset", sceneId, empId);
	}

	public static string GetEMPAssetFullPath(int sceneId, int empId)
	{
		string eMPAssetPath = GetEMPAssetPath(sceneId, empId);
		return StringTool.Format("{0}{1}", "Assets/ResourcesAssets/", eMPAssetPath);
	}

	public static string GetEMPTemplateAssetPath(string path)
	{
		return StringTool.Format("Config/World/EMP/Template/{0}.asset", path);
	}
}
