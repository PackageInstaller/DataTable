using System;
using System.Collections;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadKiBoPVEFieldComponent : PreloadComponent
{
	private IEnumerator preloadFunc;

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadKiBoPVEFieldComponent";

	public void Preload(EntityManager.CreateKiBoFieldData data, Action onStoreOver)
	{
		preloadFunc = EPreload(data, onStoreOver);
		CoroutineManager.Start(preloadFunc);
	}

	private IEnumerator EPreload(EntityManager.CreateKiBoFieldData data, Action onStoreOver)
	{
		try
		{
			PreloadGraph(data.path);
			Build(() =>
			{
				onStoreOver?.Invoke();
			});
		}
		catch (Exception ex)
		{
			LogManager.LogError(" [" + data.path + "] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
		}
		yield return null;
	}
}
