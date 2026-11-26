using System;
using System.Threading;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadDefaultAvatarComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadDefaultAvatarComponent";

	public async UniTask PreLoad(int entityId, EntityManager.CreateDefaultAvatarData defaultAvatarData, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken value = _token ?? PreparePreloadTaskCTS().Token;
		entityID = entityId;
		PreloadEffect(BattleConfigManager.Data.dodgeWitchTimeFxPath);
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(defaultAvatarData.heroConfigId).unitId);
		PreloadFsm(data.fsmconfig[0]);
		PreloadCharacterControlConfig(data.characterControl[0]);
		PreloadBakeAnimationConfig(data.animBakeConfig[0]);
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, value);
	}
}
