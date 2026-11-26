using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadPetMountComponent : PreloadMountComponent
{
	public override string className => "PreloadPetMountComponent";

	public override async UniTask Preload(int entityID, EntityManager.CreateMountData data, Action onStoreOver, CancellationToken? _token)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = entityID;
			configID = data.configID;
			TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configID);
			if (data2 == null)
			{
				MJLog.LogError("Pet-[{0}] 预加载失败，找不到对应pet的petConfig", data.configID);
				return;
			}
			int id = data2.id;
			int unitId = data2.unitId;
			TDMount data3 = TDBaseTable<TDMountTable, TDMount, int>.GetData(id);
			string mountControlConfig = data3.controlConfig[0];
			string[] defaultSaddle = data3.defaultSaddle;
			List<int> moveType = data3.GetMoveType();
			if (!(await PreloadCommonMountAssets(data, unitId, mountControlConfig, defaultSaddle, moveType, token)))
			{
				return;
			}
		}
		catch (Exception exception)
		{
			LogManager.LogError($"Pet-[{data.configID}] 预加载失败，错误原因见下条");
			Debug.LogException(exception);
			throw;
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}
}
