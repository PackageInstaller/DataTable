using System;
using System.Threading;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Gameplay.Modules.HomeDorm;

public class PreloadHomeDormObjectComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadHomeDormObjectComponent";

	public async UniTask Preload(int entityID, int homeObjectId, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken value = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = entityID;
			configID = homeObjectId;
			if (homeObjectId > 0)
			{
				TDHomeObject data = TDBaseTable<TDHomeObjectTable, TDHomeObject, int>.GetData(homeObjectId);
				if (data == null)
				{
					LogManager.LogError($"Home_Object，id = [{homeObjectId}] 没有找到对应数据！");
					return;
				}
				PreloadModel(StringTool.Concat(data.objResouce, ".prefab"));
			}
			else
			{
				PreloadModel("FieldItem/World/pre_empty.prefab", 0);
			}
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
