using System;
using System.Collections;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadBattleFieldComponent : PreloadComponent
{
	private IEnumerator preloadFunc;

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadBattleFieldComponent";

	public void Preload(string path, Action onStoreOver)
	{
		preloadFunc = EPreload(path, onStoreOver);
		CoroutineManager.Start(preloadFunc);
	}

	private IEnumerator EPreload(string path, Action onStoreOver)
	{
		try
		{
			onStoreOver?.Invoke();
		}
		catch (Exception ex)
		{
			LogManager.LogError("Item [" + path + "] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
		}
		yield return null;
	}
}
