using Framework.Helper;
using Framework.Resource;
using UnityEngine;

namespace Naninovel;

public class CustomResources
{
	public static ProjectResources Get()
	{
		if (!Application.isEditor)
		{
			return Singleton<AssetsManager>.Get().Load<ProjectResources>("UnityCommon/ProjectResources");
		}
		return ProjectResources.Get();
	}
}
