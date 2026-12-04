using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class ExecMCStartEntityNavigation : BaseNonLevelExecution
{
	private enum MoveType
	{
		NavigationWaitHero,
		Teleport,
		NavigationNotWaitHero
	}

	private List<Vector3> _navPath = new List<Vector3>();

	protected override void OnExecute(CfgNonLevelExecution cfgExecution)
	{
		cfgExecution.Params.get_Item(0);
		int num = cfgExecution.Params.get_Item(1);
		MoveType moveType = (MoveType)cfgExecution.Params.get_Item(2);
		int num2 = cfgExecution.Params.get_Item(3);
		_navPath.Clear();
		for (int i = 4; i < cfgExecution.Params.Count; i += 3)
		{
			int num3 = cfgExecution.Params.get_Item(i);
			int num4 = cfgExecution.Params.get_Item(i + 1);
			int num5 = cfgExecution.Params.get_Item(i + 2);
			_navPath.Add(GameMathUtil.LogicPos2UnityPos(num3, num4, num5));
		}
		TViewEntity tViewEntity = ((num == 0) ? triggerEntity : Singleton<MainCityModule>.Instance.GetEntityByMcid(num));
		if (tViewEntity == null)
		{
			LogGame.LogError($"主城npc寻路失败，找不到指定实体。cid = {_cfgExecution?.Id}, mcid = {num}, triggerByEntity: {triggerEntity?.mcid}。");
		}
		else if (!(tViewEntity is MainCityNormalEntity mainCityNormalEntity) || mainCityNormalEntity.cfgEntity.IsStationary)
		{
			LogGame.LogError("主城npc寻路失败，仅非静态普通实体支持寻路。");
		}
		else if (moveType == MoveType.Teleport)
		{
			mainCityNormalEntity.Teleport(_navPath.get_Item(_navPath.Count - 1));
			mainCityNormalEntity.SetRotation(num2);
			mainCityNormalEntity.regionCtrl.entityCtrl.OnEntityPosChanged(mainCityNormalEntity);
		}
		else
		{
			MoveAndRotate(mainCityNormalEntity, _navPath, moveType, num2).Forget();
		}
	}

	private async UniTaskVoid MoveAndRotate(MainCityNormalEntity entity, List<Vector3> navPath, MoveType type, int rotYAfterArrive)
	{
		MainCityEntityPathNavigationComponent mainCityEntityPathNavigationComponent = entity.GetComponent<MainCityEntityPathNavigationComponent>(ETComponentType.EntityPathNavigation);
		if (mainCityEntityPathNavigationComponent == null)
		{
			mainCityEntityPathNavigationComponent = entity.AddComponentWithPool<MainCityEntityPathNavigationComponent>(ETComponentType.EntityPathNavigation);
		}
		bool flag = await mainCityEntityPathNavigationComponent.Start(_navPath, type == MoveType.NavigationWaitHero);
		if (entity.dynEntity != null && flag)
		{
			entity.SetRotation(rotYAfterArrive);
		}
	}

	protected override void OnPoolReset()
	{
		_navPath.Clear();
	}
}
