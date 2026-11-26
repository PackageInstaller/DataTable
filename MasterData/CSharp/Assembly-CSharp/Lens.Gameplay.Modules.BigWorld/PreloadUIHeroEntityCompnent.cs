using System;
using System.Threading;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Cysharp.Threading.Tasks;
using YooAsset;

namespace Lens.Gameplay.Modules.BigWorld;

public class PreloadUIHeroEntityCompnent : PreloadComponent
{
	public AnimatorControllerType animatorControllerType = AnimatorControllerType.World;

	public AnimatorControllerType animatorTimelineType = AnimatorControllerType.AnimatorTimelineWorld;

	protected override int configID { get; set; }

	protected override int entityID { get; set; }

	public override string className => "PreloadUIHeroComponent";

	public async UniTask Preload(int _entityID, EntityManager.CreateUIHeroEntityData data, Action onStoreOver, CancellationToken? _token)
	{
		Priority = LoadPriority.Critical;
		CancellationToken token = _token ?? PreparePreloadTaskCTS().Token;
		if (!token.IsCancellationRequested)
		{
			try
			{
				EntityID = _entityID;
				configID = data.unitId;
				TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(configID);
				PreloadModel(data.modelPath);
				PreloadAnimatorController(data2.animatorConfig[(int)animatorControllerType], new PriorityData(StateModeTypeMask.HeroPhoto));
				animatorTimelineType = animatorControllerType switch
				{
					AnimatorControllerType.AnimatorTimelineWorld => AnimatorControllerType.AnimatorTimelineWorld, 
					AnimatorControllerType.UIPreview => AnimatorControllerType.AnimatorTimelineUIHero, 
					_ => AnimatorControllerType.AnimatorTimelineWorld, 
				};
				await PreloadAnimatorTimeline(data2.animatorConfig[(int)animatorTimelineType], token, StateModeTypeMask.HeroPhoto);
			}
			catch (Exception ex)
			{
				LogManager.LogError($"UIHeroEntity-[{data.unitId}] 预加载失败，错误原因见下条");
				MJLog.LogError(ex.ToString());
				throw;
			}
			await Build(() =>
			{
				onStoreOver?.Invoke();
			}, token);
		}
	}
}
