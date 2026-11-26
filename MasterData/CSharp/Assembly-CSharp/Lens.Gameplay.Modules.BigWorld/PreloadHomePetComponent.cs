using System;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadHomePetComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadHomePetComponent";

	public async UniTask Preload(int entityID, EntityManager.CreateHomePetData createData, Action onStoreOverr, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			Priority = AssetLoadPriority.GetPriority("Home_Kibo");
			EntityID = entityID;
			configID = createData.configID;
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configID);
			TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
			TDUnitProperty unitProperty = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.propertyId);
			PreloadFsm(EFsmConfigType.HomePetFsmConfig, data2.fsmconfig);
			PreloadCharacterControlConfig(data2.characterControl[0]);
			PreloadModel(data2.GetModelPath(createData.specialParam, createData.wearPetSkinId));
			if (data2.animBakeConfig.Length != 0)
			{
				PreloadBakeAnimationConfig(data2.animBakeConfig[0]);
			}
			StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
			for (int i = 0; i < data.GetMoveType().Count; i++)
			{
				switch ((ControlProperty.EMoveType)data.GetMoveType().get_Item(i))
				{
				case ControlProperty.EMoveType.Ground:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CGround;
					break;
				case ControlProperty.EMoveType.Air:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CAir;
					break;
				case ControlProperty.EMoveType.WaterSurface:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CWaterSurface;
					break;
				}
			}
			bool flag = true;
			string controllerPath = data2.GetControllerPath(7, createData.wearPetSkinId);
			if (!AzurAssets.CheckLocationValid(controllerPath))
			{
				flag = false;
				controllerPath = data2.GetControllerPath(1, createData.wearPetSkinId);
			}
			string controllerPath2 = data2.GetControllerPath(10, createData.wearPetSkinId);
			if (!AzurAssets.CheckLocationValid(controllerPath2))
			{
				controllerPath2 = data2.GetControllerPath(4, createData.wearPetSkinId);
			}
			if (!AzurAssets.CheckLocationValid(controllerPath2))
			{
				int animatorControllerTypeId = (flag ? 10 : 4);
				controllerPath2 = data2.GetControllerPath(animatorControllerTypeId);
			}
			PreloadAnimatorController(controllerPath, new PriorityData(stateModeTypeMask));
			await PreloadAnimatorTimeline(controllerPath2, token, stateModeTypeMask);
			string path = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(unitProperty.behavior).behaviorTree[0];
			PreloadGraph(path);
			PreloadMediaPackEffect(BattleConfigManager.Data.petSwitchEnterEffectName);
		}
		catch (Exception ex)
		{
			LogManager.LogError($"HomePet-[{createData.configID}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
			throw;
		}
		await Build(() =>
		{
			onStoreOverr?.Invoke();
		}, token);
	}
}
