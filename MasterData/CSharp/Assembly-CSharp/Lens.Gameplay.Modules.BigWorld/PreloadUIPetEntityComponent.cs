using System;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadUIPetEntityComponent : PreloadComponent
{
	public AnimatorControllerType animatorControllerType = AnimatorControllerType.World;

	public AnimatorControllerType animatorTimelineType = AnimatorControllerType.AnimatorTimelineWorld;

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadUIPetEntityComponent";

	public async UniTask Preload(int _entityID, EntityManager.CreateUIPetEntityData data, Action onStoreOver, CancellationToken? _token)
	{
		Priority = LoadPriority.Critical;
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		if (token.IsCancellationRequested)
		{
			return;
		}
		try
		{
			EntityID = _entityID;
			configID = data.unitId;
			TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(configID);
			PreloadModel(data.modelPath);
			string controllerPath = data2.GetControllerPath((int)this.animatorControllerType, data.skinId);
			PreloadAnimatorController(controllerPath, new PriorityData(StateModeTypeMask.KiboPhoto));
			AnimatorControllerType animatorControllerType = ((this.animatorControllerType != AnimatorControllerType.UIPreview) ? AnimatorControllerType.AnimatorTimelineWorld : AnimatorControllerType.AnimatorTimelineUIHero);
			animatorTimelineType = animatorControllerType;
			string controllerPath2 = data2.GetControllerPath((int)animatorTimelineType, data.skinId);
			if (!AzurAssets.CheckLocationValid(controllerPath2))
			{
				controllerPath2 = data2.GetControllerPath((int)animatorTimelineType);
			}
			await PreloadAnimatorTimeline(controllerPath2, token, StateModeTypeMask.KiboPhoto);
		}
		catch (Exception ex)
		{
			LogManager.LogError($"UIPetEntity-[{data.unitId}] 预加载失败，错误原因见下条");
			MJLog.LogError(ex.ToString());
			throw;
		}
		await Build(() =>
		{
			onStoreOver?.Invoke();
		}, token);
	}
}
