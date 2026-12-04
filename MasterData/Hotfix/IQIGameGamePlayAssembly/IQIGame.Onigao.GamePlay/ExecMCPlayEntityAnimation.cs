using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCPlayEntityAnimation : BaseNonLevelExecution
{
	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		int num = cfgExecution.Params.get_Item(0);
		int actionId = cfgExecution.Params.get_Item(1);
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
		EntityAnimationComponent component = tViewEntity.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation);
		if (component == null)
		{
			LogGame.LogError($"主城实体：{num} 不支持播放动作，实体类型 {tViewEntity.GetType().Name}");
		}
		else
		{
			component.StartAnimAction(actionId);
		}
	}

	protected override void OnPoolReset()
	{
	}
}
