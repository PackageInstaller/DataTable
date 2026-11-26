using System;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadDefenseTowerComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadDefenseTowerComponent";

	public async UniTask Preload(int entityID, EntityManager.CreateDefenseTowerData data, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			string key = "Battle_Monster_Model";
			Priority = AssetLoadPriority.GetPriority(key);
			EntityID = entityID;
			configID = data.configID;
			TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configID);
			TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
			TDUnitProperty unitProperty = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
			PreloadFsm(data3.fsmconfig[0]);
			PreloadCharacterControlConfig(data3.characterControl[0]);
			PreloadModel(data3.model[0]);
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
			if (!AzurAssets.CheckLocationValid(data3.animatorConfig[10]))
			{
				await PreloadAnimatorTimeline(data3.animatorConfig[4], token, modeTypeMask);
			}
			else
			{
				await PreloadAnimatorTimeline(data3.animatorConfig[10], token, modeTypeMask);
			}
			string text = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(unitProperty.behavior).kiboBehaviorTree[0];
			if (!string.IsNullOrEmpty(text))
			{
				PreloadGraph(text);
			}
		}
		catch (Exception ex)
		{
			LogManager.LogError($"BaseTower-[{data.configID}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
			throw;
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}
}
