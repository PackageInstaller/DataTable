using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadKiBoMonsterComponent : PreloadComponent
{
	private const string s_class_name = "PreloadKiBoMonsterEntityComponent";

	protected List<string> m_groupTimelines = new List<string>(8);

	protected const string s_breth_effect_path = "pre_common_monster_birth";

	public override string className => "PreloadKiBoMonsterEntityComponent";

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	protected override EntityPreloadManager.EFrameActionTaskGroup frameActionTaskGroup => EntityPreloadManager.EFrameActionTaskGroup.createEntity;

	protected override int frameActionTaskWeight => 3;

	public async UniTask Preload(int _entityID, EntityManager.CreateKiBoMonsterSummonData data, Action onStoreOver, CancellationToken? _token = null)
	{
		LoadPriority loadPriority = AssetLoadPriority.GetPriority("Battle_Monster_Model");
		if (Priority < loadPriority)
		{
			Priority = loadPriority;
		}
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		EntityID = _entityID;
		configID = data.configID;
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(data.configID);
		TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
		TDUnitProperty unitProperty = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
		PreloadFsm(data3.fsmconfig[0]);
		PreloadCharacterControlConfig(data3.characterControl[0]);
		PreloadModel(data3.GetModelPath());
		PreloadDeadEffect(data3.GetDeadEffect());
		StateModeTypeMask modeTypeMask = StateModeTypeMask.None;
		switch ((ControlProperty.EMoveType)data2.defaultMoveType)
		{
		case ControlProperty.EMoveType.Ground:
			modeTypeMask = StateModeTypeMask.Kibo3CGround;
			break;
		case ControlProperty.EMoveType.Air:
			modeTypeMask = StateModeTypeMask.Kibo3CAir;
			break;
		case ControlProperty.EMoveType.WaterSurface:
			modeTypeMask = StateModeTypeMask.Kibo3CWaterSurface;
			break;
		}
		if (AzurAssets.CheckLocationValid(data3.animatorConfig[7]))
		{
			PreloadAnimatorController(data3.animatorConfig[7], new PriorityData(modeTypeMask));
		}
		else
		{
			PreloadAnimatorController(data3.animatorConfig[1], new PriorityData(modeTypeMask));
		}
		await PreloadAnimatorTimeline(data3.animatorConfig[10], token, modeTypeMask);
		TDBattleBehaviortree data4 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(unitProperty.behavior);
		if (data4.kiboBehaviorTree == null || data4.kiboBehaviorTree.Length == 0)
		{
			MJLog.LogError("奇波（monster）行为树配置为空-kiboBehaviorTree:{0}", unitProperty.behavior);
		}
		string path = data4.kiboBehaviorTree[0];
		PreloadGraph(path);
		PreloadMediaPackEffect("pre_common_monster_birth");
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}

	private void PreloadDeadEffect(List<string> deadEffect)
	{
		foreach (string item in deadEffect)
		{
			PreloadMediaPackEffect(item);
		}
	}
}
