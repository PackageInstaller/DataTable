using System;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadPhotoEntityComponent : PreloadComponent
{
	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadPhotoEntityComponent";

	public async UniTask Preload(int entityID, EntityManager.CreatePhotoEntityData createData, Action onStoreOver, CancellationToken? _token = null)
	{
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		try
		{
			EntityID = entityID;
			configID = createData.unitId;
			TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(configID);
			PreloadFsm(data.fsmconfig[0]);
			PreloadCharacterControlConfig(data.characterControl[0]);
			PreloadModel(data.GetModelPath(createData.specialParam, createData.skinId));
			string controllerPath = data.GetControllerPath(1, createData.skinId);
			if (createData.isSituation)
			{
				PreloadAnimatorController(controllerPath, new PriorityData(StateModeTypeMask.KiboPhoto));
			}
			else
			{
				PreloadAnimatorController(controllerPath);
			}
			string controllerPath2 = data.GetControllerPath(4, createData.skinId);
			if (!AzurAssets.CheckLocationValid(controllerPath2))
			{
				controllerPath2 = data.GetControllerPath(4);
			}
			await PreloadAnimatorTimeline(controllerPath2, token, StateModeTypeMask.KiboPhoto);
		}
		catch (Exception ex)
		{
			LogManager.LogError($"PhotoEntity-[{createData.unitId}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
			throw;
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}
}
