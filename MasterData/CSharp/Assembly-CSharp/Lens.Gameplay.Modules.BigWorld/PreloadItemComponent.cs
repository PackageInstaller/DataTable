using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadItemComponent : PreloadComponent
{
	private IEnumerator preloadFunc;

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadItemComponent";

	public void Preload(int entityId, int itemConfigId, Action onStoreOver)
	{
		EntityID = entityId;
		preloadFunc = EPreload(itemConfigId, onStoreOver);
		CoroutineManager.Start(preloadFunc);
	}

	public async UniTask PreloadItem(int entityId, int itemConfigId, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken value = _token ?? PreparePreloadTaskCTS().Token;
		EntityID = entityId;
		configID = itemConfigId;
		TDBattlefieldItem data = TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(itemConfigId);
		string path = data.path.SafeGetDataSlient(0);
		PreloadGraph(path);
		foreach (KeyValuePair<string, string> item in data.GetModelParam())
		{
			PreloadModel(item.Value);
		}
		foreach (KeyValuePair<string, string> item2 in data.GetFxParam())
		{
			PreloadEffect(item2.Value, EStreamLoadPriority.PriorityMax);
		}
		if (data.stringParam.TryGetValue("MediaPack", out var value2))
		{
			PreloadMediaPackEffect(value2);
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, value);
	}

	private IEnumerator EPreload(int itemConfigId, Action onStoreOver)
	{
		int c = TimeManager.GetPreloadFrame();
		while (c > 0)
		{
			c--;
			if (c <= 0)
			{
				break;
			}
			yield return null;
		}
		try
		{
			configID = itemConfigId;
			TDBattlefieldItem data = TDBaseTable<TDBattlefieldItemTable, TDBattlefieldItem, int>.GetData(itemConfigId);
			string path = data.path.SafeGetDataSlient(0);
			PreloadGraph(path);
			foreach (KeyValuePair<string, string> item in data.GetModelParam())
			{
				PreloadModel(item.Value);
			}
			foreach (KeyValuePair<string, string> item2 in data.GetFxParam())
			{
				string value = item2.Value;
				PreloadEffect(value, EStreamLoadPriority.PriorityMax);
			}
			if (data.stringParam.TryGetValue("MediaPack", out var value2))
			{
				PreloadMediaPackEffect(value2);
			}
			Build(() =>
			{
				onStoreOver?.Invoke();
			});
		}
		catch (Exception ex)
		{
			LogManager.LogError($"Item [{itemConfigId}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
		}
	}
}
