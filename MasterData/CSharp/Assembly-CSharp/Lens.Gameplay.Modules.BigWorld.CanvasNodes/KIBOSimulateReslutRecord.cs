using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("奇波擂台模拟器结算数据记录")]
[Name("奇波擂台模拟器结算数据记录", 0)]
public class KIBOSimulateReslutRecord : ActionTask
{
	[Name("红方积分", 0)]
	public BBParameter<float> redCount = 0f;

	[Name("蓝方积分", 0)]
	public BBParameter<float> blueCount = 0f;

	private float occupiedTime;

	private const float scoreInterval = 1f;

	private ECampType currentCampType;

	private const string scoreVelocityTableKey = "KIBO_DUEL_ARENA_MODE_SCORE_VELOCITY";

	private const string targetScoreTableKey = "KIBO_DUEL_ARENA_MODE_TARGET_SCORE";

	private int maxScore;

	protected override string info => "奇波擂台模拟器结算数据记录";

	protected override void OnExecute()
	{
		redCount.value = 0f;
		blueCount.value = 0f;
		maxScore = TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_TARGET_SCORE").intVal;
		occupiedTime = 0f;
		currentCampType = ECampType.None;
	}

	private int GetCurrentScoreVelocity()
	{
		int result = 0;
		float battleTimeStamp = entity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.battleTimeStamp;
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDGameExtend.listListVal(TDGameTable.GetData("KIBO_DUEL_ARENA_MODE_SCORE_VELOCITY"));
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			IReadOnlyList<int> readOnlyList2 = readOnlyList.get_Item(i);
			if (!(battleTimeStamp > (float)readOnlyList2.get_Item(0)))
			{
				break;
			}
			result = readOnlyList2.get_Item(1);
		}
		return result;
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		ECampType? eCampType = CheckWinnerCamp();
		if (eCampType.HasValue)
		{
			SetMaxScore(eCampType.Value);
			EndAction(success: true);
			return;
		}
		ECampType? eCampType2 = CheckDominantCamp();
		if (eCampType2.HasValue)
		{
			UpdateOccupationTimer(eCampType2.Value);
			return;
		}
		currentCampType = ECampType.None;
		occupiedTime = 0f;
	}

	private ECampType? CheckDominantCamp()
	{
		List<EntityHandle> kiBoEntityList = EntityManager.GetKiBoEntityList();
		ECampType eCampType = ECampType.None;
		bool flag = false;
		foreach (EntityHandle item in kiBoEntityList)
		{
			KiBoEntity kiBoEntity = item.GetEntity<KiBoEntity>();
			if (kiBoEntity != null && kiBoEntity.data.kiBoCardProperty.state == KiBoCardProperty.State.Battle)
			{
				if (eCampType == ECampType.None)
				{
					eCampType = kiBoEntity.data.campType;
				}
				else if (eCampType != kiBoEntity.data.campType)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			return eCampType;
		}
		return null;
	}

	private ECampType? CheckWinnerCamp()
	{
		List<EntityHandle> kiBoEntityList = EntityManager.GetKiBoEntityList();
		bool flag = false;
		bool flag2 = false;
		foreach (EntityHandle item in kiBoEntityList)
		{
			KiBoEntity kiBoEntity = item.GetEntity<KiBoEntity>();
			if (kiBoEntity != null && kiBoEntity.data.aliveState != EEntityAliveState.Dead)
			{
				if (kiBoEntity.data.campType == ECampType.Red)
				{
					flag = true;
				}
				else if (kiBoEntity.data.campType == ECampType.Blue)
				{
					flag2 = true;
				}
			}
		}
		if (!flag & flag2)
		{
			return ECampType.Blue;
		}
		if (!flag2 & flag)
		{
			return ECampType.Red;
		}
		return null;
	}

	private void SetMaxScore(ECampType camp)
	{
		switch (camp)
		{
		case ECampType.Red:
			redCount.value = maxScore;
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", "我方已无可战斗奇波，敌方积分满了");
			AzurWorld.KiboArenaSystemMgr.DispatchEvent(EKiboArenaSystemEvent.SimulatorPointChange, VarList.Get() < ECampType.Red < redCount.value);
			break;
		case ECampType.Blue:
			blueCount.value = maxScore;
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", "敌方已无可战斗奇波，我方积分满了");
			AzurWorld.KiboArenaSystemMgr.DispatchEvent(EKiboArenaSystemEvent.SimulatorPointChange, VarList.Get() < ECampType.Blue < blueCount.value);
			break;
		}
	}

	private void UpdateOccupationTimer(ECampType camp)
	{
		if (camp != currentCampType)
		{
			currentCampType = camp;
			occupiedTime = 0f;
			ShowStartScoreNotice(camp);
		}
		occupiedTime += Time.deltaTime;
		if (occupiedTime >= 1f)
		{
			occupiedTime--;
			AddScore(camp);
		}
	}

	private void ShowStartScoreNotice(ECampType camp)
	{
		switch (camp)
		{
		case ECampType.None:
			break;
		case ECampType.Red:
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", "我方场上已无可战斗奇波，敌方开始获得积分");
			break;
		default:
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", "敌方场上已无可战斗奇波，我方开始获得积分");
			break;
		}
	}

	private void AddScore(ECampType camp)
	{
		int currentScoreVelocity = GetCurrentScoreVelocity();
		switch (camp)
		{
		case ECampType.Red:
			redCount.value += currentScoreVelocity;
			redCount.value = Mathf.Min(redCount.value, maxScore);
			AzurWorld.KiboArenaSystemMgr.DispatchEvent(EKiboArenaSystemEvent.SimulatorPointChange, VarList.Get() < ECampType.Red < redCount.value);
			break;
		case ECampType.Blue:
			blueCount.value += currentScoreVelocity;
			blueCount.value = Mathf.Min(blueCount.value, maxScore);
			AzurWorld.KiboArenaSystemMgr.DispatchEvent(EKiboArenaSystemEvent.SimulatorPointChange, VarList.Get() < ECampType.Blue < blueCount.value);
			break;
		}
	}
}
