using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Core.MMap;
using UnityEngine.Rendering;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadBulletComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadBulletComponent";

	public void PreLoad(int _entityId, ConfigBulletConfig bulletConfig, Action onStoreOver, CancellationToken? _token = null, int extraPreloadCount = 0)
	{
		if (_token.HasValue && _token.Value.IsCancellationRequested)
		{
			return;
		}
		EntityID = _entityId;
		configID = (int)bulletConfig.bulletId;
		if (!string.IsNullOrEmpty(bulletConfig.effectMediaPackName))
		{
			PreloadMediaPackEffect(bulletConfig.effectMediaPackName, hit: false, 0, EStreamLoadPriority.PriorityLow, EStreamLoadSubPriority.Priority0, extraPreloadCount);
		}
		List<string> list = ListPool<string>.Get();
		bulletConfig.GetEffect(list);
		foreach (string item in list)
		{
			PreloadMediaPackEffect(item, hit: false, 0, EStreamLoadPriority.PriorityLow, EStreamLoadSubPriority.Priority0, extraPreloadCount);
		}
		list.Clear();
		ListPool<string>.Release(list);
		Build(() =>
		{
			onStoreOver?.Invoke();
		}, _token);
	}
}
