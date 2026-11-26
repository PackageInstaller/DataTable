using System;
using System.Threading;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.ErrorCode;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadPetComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadPetComponent";

	public async UniTask Preload(int entityID, EntityManager.CreatePetData data, Action onStoreOver, CancellationToken? _token)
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
				ThrowPreloadFailed(EClientErrorCode.PetModelLoadFailed, $"宠物配置缺失 configId:{data.configID} uid:{data.uid}", $"Pet config missing: {data.configID}");
			}
			TDUnit data3 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data2.unitId);
			if (data3 == null)
			{
				MJLog.LogError("Pet{0}- unidId:[{1}] 预加载失败，找不到对应UnitConfig", data.configID, data2.unitId);
				ThrowPreloadFailed(EClientErrorCode.PetModelLoadFailed, $"宠物Unit配置缺失 configId:{data.configID} unitId:{data2.unitId} uid:{data.uid}", $"Pet unit config missing: {data.configID}/{data2.unitId}");
			}
			bool flag = data.playerNetworkState == EPlayerNetworkState.LocalControlled;
			string key = (flag ? "Battle_Pet_Model" : "Battle_OtherPet_Model");
			LoadPriority loadPriority = (flag ? AssetLoadPriority.GetDynamicObjectLoadPriority(key, 0f) : AssetLoadPriority.GetPriority(key));
			if (Priority < loadPriority)
			{
				Priority = loadPriority;
			}
			TDUnitProperty data4 = TDBaseTable<TDUnitPropertyTable, TDUnitProperty, int>.GetData(data2.propertyId);
			PreloadFsm(data3.fsmconfig[data.mounted ? 1 : 0]);
			PreloadCharacterControlConfig(data3.characterControl[0]);
			string modelPath = data3.GetModelPath(data.GetSpecialColorParam(), data.GetWearSkinId());
			if (string.IsNullOrEmpty(modelPath) || !AzurAssets.CheckLocationValid(modelPath))
			{
				ThrowPreloadFailed(EClientErrorCode.PetModelLoadFailed, $"宠物模型路径无效 configId:{data.configID} unitId:{data2.unitId} path:{modelPath}", "Pet model path invalid: " + modelPath);
			}
			PreloadModel(modelPath);
			StateModeTypeMask stateModeTypeMask = StateModeTypeMask.None;
			for (int i = 0; i < data2.GetMoveType().Count; i++)
			{
				switch ((ControlProperty.EMoveType)data2.GetMoveType().get_Item(i))
				{
				case ControlProperty.EMoveType.Ground:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CGround | StateModeTypeMask.KiboBeHitGround;
					break;
				case ControlProperty.EMoveType.Air:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CAir | StateModeTypeMask.KiboBeHitAir;
					break;
				case ControlProperty.EMoveType.WaterSurface:
					stateModeTypeMask |= StateModeTypeMask.Kibo3CWaterSurface | StateModeTypeMask.KiboBeHitWaterSurface;
					break;
				}
			}
			string path = TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetData(data4.behavior).behaviorTree[0];
			PreloadGraph(path);
			PreloadMediaPackEffect(BattleConfigManager.Data.petSwitchEnterEffectName);
			bool flag2 = true;
			string controllerPath = data3.GetControllerPath(7, data.GetWearSkinId());
			if (!AzurAssets.CheckLocationValid(controllerPath))
			{
				flag2 = false;
				controllerPath = data3.GetControllerPath(1, data.GetWearSkinId());
			}
			if (string.IsNullOrEmpty(controllerPath) || !AzurAssets.CheckLocationValid(controllerPath))
			{
				ThrowPreloadFailed(EClientErrorCode.PetAnimationLoadFailed, $"宠物Animator路径无效 configId:{data.configID} unitId:{data2.unitId} path:{controllerPath}", "Pet animator path invalid: " + controllerPath);
			}
			string controllerPath2 = data3.GetControllerPath(10, data.GetWearSkinId());
			if (!AzurAssets.CheckLocationValid(controllerPath2))
			{
				controllerPath2 = data3.GetControllerPath(4, data.GetWearSkinId());
			}
			if (!AzurAssets.CheckLocationValid(controllerPath2))
			{
				int animatorControllerTypeId = (flag2 ? 10 : 4);
				controllerPath2 = data3.GetControllerPath(animatorControllerTypeId);
			}
			if (string.IsNullOrEmpty(controllerPath2) || !AzurAssets.CheckLocationValid(controllerPath2))
			{
				ThrowPreloadFailed(EClientErrorCode.PetAnimationLoadFailed, $"宠物AnimatorTimeline路径无效 configId:{data.configID} unitId:{data2.unitId} path:{controllerPath2}", "Pet animator timeline path invalid: " + controllerPath2);
			}
			PreloadAnimatorController(controllerPath, new PriorityData(stateModeTypeMask));
			await PreloadAnimatorTimeline(controllerPath2, token, stateModeTypeMask);
			PreloadMediaPackEffect(BattleConfigManager.Data.petSwitchEnterEffectNameInBattle);
		}
		catch (OperationCanceledException)
		{
			cancelPreload = true;
			return;
		}
		catch (Exception ex2)
		{
			LogManager.LogError($"Pet-[{data.configID}] 预加载失败，错误原因见下条");
			Debug.LogException(ex2);
			ThrowPreloadFailed(EClientErrorCode.PetAnimationLoadFailed, "PetLoadFailed", ex2.Message);
			throw;
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}

	private static void ThrowPreloadFailed(EClientErrorCode code, string message, string exceptionMessage)
	{
		ClientErrorCodeManager.Throw(code, message, _pasue: true);
	}
}
