using System;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.KiBoVersus.Ai;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadKiBoEntityComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadKiBoEntityComponent";

	public async UniTask Preload(int _entityID, EntityManager.CreateRobotKiBoData data, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			LoadPriority loadPriority = AssetLoadPriority.GetPriority("Battle_Monster_Model");
			if (Priority < loadPriority)
			{
				Priority = loadPriority;
			}
			EntityID = _entityID;
			configID = data.petID;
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
			TDBattleBehaviortree data4 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(unitProperty.behavior);
			string text = data4.kiboBehaviorTree[0];
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
			{
				text = data4.kiboArenaBehaviorTree[0];
			}
			if (!string.IsNullOrEmpty(text) && KiboVersusAIUtility.IsKiboPvpPreloadBt())
			{
				PreloadGraph(text);
			}
		}
		catch (Exception ex)
		{
			LogManager.LogError($"奇波-[{data.petID}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
			onStoreOver();
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}

	public async UniTask Preload(int _entityID, EntityManager.CreateKiBoEntityData data, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = _entityID;
			configID = data.configID;
			TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(configID);
			TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
			TDUnitProperty unitProperty = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
			if (unitProperty == null)
			{
				MJLog.LogError("奇波fsm配置为空configId:{0} unitId:{1}", configID, data2.unitId);
			}
			PreloadFsm(data3.fsmconfig[0]);
			PreloadCharacterControlConfig(data3.characterControl[0]);
			PreloadModel(data3.GetModelPath(data.GetSpecialParam(), data.GetWearSkinId()));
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
			bool flag = true;
			string controllerPath = data3.GetControllerPath(7, data.GetWearSkinId());
			if (!AzurAssets.CheckLocationValid(controllerPath))
			{
				flag = false;
				controllerPath = data3.GetControllerPath(1, data.GetWearSkinId());
			}
			string controllerPath2 = data3.GetControllerPath(10, data.GetWearSkinId());
			if (!AzurAssets.CheckLocationValid(controllerPath2))
			{
				controllerPath2 = data3.GetControllerPath(4, data.GetWearSkinId());
			}
			if (!AzurAssets.CheckLocationValid(controllerPath2))
			{
				int animatorControllerTypeId = (flag ? 10 : 4);
				controllerPath2 = data3.GetControllerPath(animatorControllerTypeId);
			}
			PreloadAnimatorController(controllerPath, new PriorityData(modeTypeMask));
			await PreloadAnimatorTimeline(controllerPath2, token, modeTypeMask);
			TDBattleBehaviortree data4 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(unitProperty.behavior);
			string text = data4.kiboBehaviorTree[0];
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
			{
				text = data4.kiboArenaBehaviorTree[0];
			}
			if (!string.IsNullOrEmpty(text) && KiboVersusAIUtility.IsKiboPvpPreloadBt())
			{
				PreloadGraph(text);
			}
		}
		catch (OperationCanceledException)
		{
			cancelPreload = true;
			return;
		}
		catch (Exception ex2)
		{
			LogManager.LogError($"奇波-[{data.configID}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex2.ToString());
			onStoreOver?.Invoke();
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}

	public async UniTask Preload(int _entityID, EntityManager.CreateKiBoPetSummonData data, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = _entityID;
			configID = data.petID;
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
			LogManager.LogError($"奇波-[{data.petID}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
			onStoreOver();
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}

	public async UniTask Preload(int _entityID, int _configID, Action onStoreOver)
	{
		CancellationToken token = PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = _entityID;
			configID = _configID;
			TDPet data = TDBaseTable<TDPetTable, TDPet, int>.GetData(configID);
			TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.unitId);
			TDUnitProperty unitProperty = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data.propertyId);
			PreloadFsm(data2.fsmconfig[0]);
			PreloadCharacterControlConfig(data2.characterControl[0]);
			PreloadModel(data2.model[0]);
			StateModeTypeMask modeTypeMask = StateModeTypeMask.None;
			switch ((ControlProperty.EMoveType)data.defaultMoveType)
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
			if (AzurAssets.CheckLocationValid(data2.animatorConfig[7]))
			{
				PreloadAnimatorController(data2.animatorConfig[7], new PriorityData(modeTypeMask));
			}
			else
			{
				PreloadAnimatorController(data2.animatorConfig[1], new PriorityData(modeTypeMask));
			}
			if (!AzurAssets.CheckLocationValid(data2.animatorConfig[10]))
			{
				await PreloadAnimatorTimeline(data2.animatorConfig[4], token, modeTypeMask);
			}
			else
			{
				await PreloadAnimatorTimeline(data2.animatorConfig[10], token, modeTypeMask);
			}
			TDBattleBehaviortree data3 = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(unitProperty.behavior);
			string text = data3.kiboBehaviorTree[0];
			if (KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVE || KiboDuelAPI.kiboDuelType == ClientKiboDuelType.KiboRing_PVP)
			{
				text = data3.kiboArenaBehaviorTree[0];
			}
			if (!string.IsNullOrEmpty(text) && KiboVersusAIUtility.IsKiboPvpPreloadBt())
			{
				PreloadGraph(text);
			}
		}
		catch (Exception ex)
		{
			LogManager.LogError($"奇波-[{_configID}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
			onStoreOver();
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}
}
