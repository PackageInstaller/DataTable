using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadVehicleMountComponent : PreloadMountComponent
{
	public override string className => "PreloadVehicleMountComponent";

	public override async UniTask Preload(int entityID, EntityManager.CreateMountData data, Action onStoreOver, CancellationToken? _token)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = entityID;
			configID = data.configID;
			TDVehicle data2 = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(configID);
			if (data2 == null)
			{
				MJLog.LogError("Vehicle-[{0}] 预加载失败，找不到对应vehicleConfig", data.configID);
				return;
			}
			int unitId = data2.unitId;
			string mountControlConfig = data2.controlConfig[0];
			List<int> moveType = data2.GetMoveType();
			if (!(await PreloadCommonMountAssets(data, unitId, mountControlConfig, null, moveType, token)))
			{
				return;
			}
		}
		catch (Exception exception)
		{
			LogManager.LogError($"Vehicle-[{data.configID}] 预加载失败，错误原因见下条");
			Debug.LogException(exception);
			throw;
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}
}
