using System;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadKiBoAIFriendComponent : PreloadComponent
{
	public override string className => "PreloadKiBoAIFriendComponent";

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public async UniTask Preload(int _entityID, EntityManager.KiBoAIFriendInfo data, Action onStoreOver, CancellationToken? _token = null)
	{
		string key = "Battle_Hero_Model";
		Priority = AssetLoadPriority.GetPriority(key);
		EntityID = _entityID;
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		if (!token.IsCancellationRequested)
		{
			PreloadEffect(BattleConfigManager.Data.dodgeWitchTimeFxPath, EStreamLoadPriority.PriorityMax);
			PreloadEffect(BattleConfigManager.Data.jointStrikeSkillSlowEffectPath, EStreamLoadPriority.PriorityMax);
			PreloadEffect(BattleConfigManager.Data.jointStrikeSkillCommonEffectPath, EStreamLoadPriority.PriorityMax);
			TDKiboDuelNpc data2 = TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetData(data.configID);
			int key2 = (configID = data2.heroId);
			TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(key2).unitId);
			PreloadGraph(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data2.behaviortree).kiboBehaviorTree[0]);
			PreloadFsm(data3.fsmconfig[0]);
			PreloadCharacterControlConfig(data3.characterControl[0]);
			PreloadModel(data3.model[0]);
			if (AzurAssets.CheckLocationValid(data3.animatorConfig[5]))
			{
				PreloadAnimatorController(data3.animatorConfig[5], new PriorityData(StateModeTypeMask.Hero3C));
			}
			else
			{
				PreloadAnimatorController(data3.animatorConfig[1], new PriorityData(StateModeTypeMask.Hero3C));
			}
			PreloadBakeAnimationConfig(data3.animBakeConfig[0]);
			await PreloadAnimatorTimeline(data3.animatorConfig[10], token, StateModeTypeMask.Hero3C);
			await Build(() =>
			{
				onStoreOver?.Invoke();
			}, token);
		}
	}
}
