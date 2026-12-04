using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCShowSpeechBubble : BaseNonLevelExecution
{
	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		int num = cfgExecution.Params.get_Item(0);
		int num2 = cfgExecution.Params.get_Item(1);
		MainCityEntityCtrl entityCtrl = Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl;
		TViewEntity tViewEntity = num switch
		{
			0 => triggerEntity, 
			-1 => entityCtrl.playerAvatarEntity, 
			_ => entityCtrl.GetEntityByMcid(num), 
		};
		if (tViewEntity == null)
		{
			LogGame.LogError($"根据mcid {num} 找不到实体，参数列表：{string.Join(',', cfgExecution.Params)}");
			return;
		}
		CfgEntityBubbleGroup cfgEntityBubbleGroup = TableCenter.entityBubbleGroup.Get(num2);
		List<int> list = ListPool<int>.Get();
		int bubbleLifeTimeMilliSec = GameScenePlayUtil.GetBubbleLifeTimeMilliSec(cfgEntityBubbleGroup, list, triggerEntity);
		if (list.Count == 0)
		{
			LogGame.LogError($"根据BubbleGroupId[{cfgEntityBubbleGroup.Id}]找不到任何满足条件的气泡。");
			ListPool<int>.Put(list);
		}
		else
		{
			Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityViewCtrl.StartEntityBubble(tViewEntity, num2, list).Forget();
			ListPool<int>.Put(list);
			TriggerServiceLater(bubbleLifeTimeMilliSec, tViewEntity, cfgEntityBubbleGroup.Id).Forget();
		}
	}

	private async UniTaskVoid TriggerServiceLater(int lifeTime, TViewEntity bubbleEntity, int bubbleGroupCid)
	{
		if (bubbleEntity.transform == null || bubbleEntity.transform.isValueNull)
		{
			return;
		}
		await ManagerCenter.Timer.StartOneTimer(lifeTime.MillisecToSec()).AwaitTimer();
		if (Singleton<GameplayAreaManager>.Instance.curAreaType != GameplayAreaType.MainCity || Singleton<MainCityModule>.Instance.mainController?.regionCtrl == null || !Singleton<MainCityModule>.Instance.mainController.regionCtrl.isSceneReady || bubbleEntity.transform == null || bubbleEntity.transform.isValueNull)
		{
			return;
		}
		List<MainCityBaseEntity> list = ListPool<MainCityBaseEntity>.Get();
		Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl.QTQueryObjects(list, bubbleEntity.transform.position);
		TrigValueTypeParam dynamicValueTypePram = new TrigValueTypeParam
		{
			param1 = bubbleGroupCid
		};
		foreach (MainCityBaseEntity item in list)
		{
			if (item is MainCityNormalEntity mainCityNormalEntity)
			{
				mainCityNormalEntity.TryTriggerService(MainCityTriggerType.SpeechBubbleEnd, out var _, null, dynamicValueTypePram);
			}
		}
		ListPool<MainCityBaseEntity>.Put(list);
	}

	protected override void OnPoolReset()
	{
	}
}
