using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadPlaythroughComponent : PreloadComponent
{
	private IEnumerator preloadFunc;

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadPlaythroughComponent";

	public void Preload(string path, Action onStoreOver)
	{
		preloadFunc = EPreload(path, onStoreOver);
		CoroutineManager.Start(preloadFunc);
	}

	public void Preload(List<string> paths, Action onStoreOver)
	{
		preloadFunc = EPreload(paths, onStoreOver);
		CoroutineManager.Start(preloadFunc);
	}

	private IEnumerator EPreload(string path, Action onStoreOver)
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
			PreloadGraph(path);
			Build(() =>
			{
				onStoreOver?.Invoke();
			});
		}
		catch (Exception ex)
		{
			LogManager.LogError("Item [" + path + "] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
		}
	}

	private IEnumerator EPreload(List<string> paths, Action onStoreOver)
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
		int index = 0;
		try
		{
			int i = 0;
			for (int count = paths.Count; i < count; i++)
			{
				string path = paths.get_Item(i);
				PreloadGraph(path);
				index = i;
			}
			Build(() =>
			{
				onStoreOver?.Invoke();
			});
		}
		catch (Exception ex)
		{
			LogManager.LogError("Item [" + paths.get_Item(index) + "] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
		}
	}
}
