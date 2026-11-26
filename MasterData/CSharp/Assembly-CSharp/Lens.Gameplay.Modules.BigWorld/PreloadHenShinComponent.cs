using System;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadHenShinComponent : PreloadComponent
{
	public override string className => "PreloadHenShinComponent";

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public async UniTask Preload(int _entityID, EntityManager.CreateHenShiData data, EnemyUnit enemyUnit, Action onStoreOver, CancellationToken? _token)
	{
		CancellationToken value = _token ?? PreparePreloadTaskCTS().Token;
		if (!value.IsCancellationRequested)
		{
			string key = "Battle_Monster_Model";
			Priority = AssetLoadPriority.GetPriority(key);
			EntityID = _entityID;
			TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.enemyId).unitId);
			PreloadModel(data2.model[0]);
			PreloadAnimatorController(data2.animatorConfig[1], data.stateNames);
			await Build(() =>
			{
				onStoreOver?.Invoke();
			}, value);
		}
	}
}
