using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCPlayEffect : BaseNonLevelExecution
{
	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		int num = cfgExecution.Params.get_Item(0);
		int resCid = cfgExecution.Params.get_Item(1);
		int bindPointId = cfgExecution.Params.get_Item(2);
		MainCityEntityCtrl entityCtrl = Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl;
		TViewEntity tViewEntity = num switch
		{
			0 => triggerEntity, 
			-1 => entityCtrl.playerAvatarEntity, 
			_ => entityCtrl.GetEntityByMcid(num), 
		};
		if (tViewEntity == null)
		{
			LogGame.LogError($"主城根据mcid：{num} 找不到任何实体");
			return;
		}
		MainCityEffectCtrl effectCtrl = entityCtrl.regionCtrl.effectCtrl;
		if (tViewEntity is MainCityRealityEntity entity)
		{
			effectCtrl.ShowEffectOnPointAutoHide(entity, (EntityBindPointCommonType)bindPointId, resCid);
		}
		else
		{
			effectCtrl.ShowEffectAutoHide(tViewEntity.transform, resCid);
		}
	}

	protected override void OnPoolReset()
	{
	}
}
