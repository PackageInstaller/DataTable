using System;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class PreloadHomeObjectComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadHomeObjectComponent";

	public async UniTask Preload(int entityID, int homeObjectId, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken value = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			Priority = AssetLoadPriority.GetPriority("Home_Facilities");
			EntityID = entityID;
			configID = homeObjectId;
			PreloadModel(StringTool.Concat(TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(homeObjectId).objResouce, ".prefab"));
		}
		catch (Exception exception)
		{
			LogManager.LogError($"HomeObjectEntity-[{homeObjectId}] 预加载失败，错误原因见下条");
			Debug.LogException(exception);
			throw;
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, value);
	}
}
