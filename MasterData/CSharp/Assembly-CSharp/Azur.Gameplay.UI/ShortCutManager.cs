using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Asset.GO;
using Azur.Gameplay.Core.Play;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class ShortCutManager
{
	private const string LoaderName = "ShortCutKey";

	private const string AssetPath = "UI/Pages/ShortCut/partShortKey.prefab";

	private const int MaxCacheCount = 32;

	private const int MinKeepCount = 12;

	private static GOLoader s_loader;

	private static GOLoader GetLoader()
	{
		if (s_loader != null && !s_loader.isDispose)
		{
			return s_loader;
		}
		s_loader = PrefabManager.Instance.GetLoader("ShortCutKey");
		s_loader.UpdateSetting(GOLoaderSetting.Get(1, 32, 32, 12, 120f, 120f));
		return s_loader;
	}

	public static GameObject Spawn(Transform parent)
	{
		return GetLoader().Spawn("UI/Pages/ShortCut/partShortKey.prefab", parent, defaultActive: true, EAssetOperationModule.UI);
	}

	public static void Recycle(GameObject gameObject)
	{
		if (gameObject == null)
		{
			return;
		}
		TimerMgr.instance.Once((float t) =>
		{
			if (gameObject != null)
			{
				BoundGameObject.Destroy(gameObject);
			}
		}, 0f, "ShortCutKeyRecycle");
	}

	public static void Dispose()
	{
		if (s_loader != null)
		{
			if (!s_loader.isDispose)
			{
				s_loader.Dispose();
			}
			s_loader = null;
		}
	}
}
