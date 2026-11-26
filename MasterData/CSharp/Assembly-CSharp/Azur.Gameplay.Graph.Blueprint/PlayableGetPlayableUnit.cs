using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 获取玩法主模块", 0)]
[Category("世界/玩法")]
[Description("获取玩法主模块，可以获取其状态数据等")]
public class PlayableGetPlayableUnit : WorldFlowNode
{
	[Name("领取过的分步奖励步数", 0)]
	[BlackboardOnly]
	public BBParameter<List<int>> obtainedStepRewardSteps;

	[Name("指定特定玩法id(不配置取自己)", 0)]
	public BBParameter<int> targetPlayableId;

	private FlowOutput m_Out;

	private PlayableUnit m_PlayableUnit;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		AddValueOutput("DataInt", GetPlayableUnitCustomDataInt);
		AddValueOutput("Step", GetPlayableUnitState);
		AddValueOutput("玩法id", GetPlayableId);
		AddValueOutput("Position", GetPlayableUnitPosition);
		AddValueOutput("本次是否完成", GetPlayableUnitComplete);
		AddValueOutput("是否已结束", GetPlayableUnitHasFinished);
		AddValueOutput("是否已领全部完成奖励", GetPlayableAllRewardClaimed);
		AddValueOutput("是否可领取全部奖励", GetCanClaimAllReward);
		AddValueOutput("玩法是否已经开始", GetPlayableUnitStarted);
		AddValueOutput("玩法是否可重复游玩", GetPlayableUnitCanReset);
		AddValueOutput("玩法是否彻底完成", GetPlayableFinish);
		AddValueOutput("最后得分(未完成会返回0)", GetPlayableLastScore);
	}

	private void OnFlowInput(Flow flow)
	{
		m_PlayableUnit = null;
		GetTargetPlayableUnit();
		m_Out.Call(flow);
	}

	private PlayableUnit GetTargetPlayableUnit()
	{
		if (m_PlayableUnit == null || m_PlayableUnit.id == 0)
		{
			if (targetPlayableId == null || targetPlayableId.value <= 0)
			{
				m_PlayableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
			}
			else
			{
				m_PlayableUnit = AzurWorld.PlayableUnitMgr.GetUnit(targetPlayableId.value);
			}
			if (obtainedStepRewardSteps?.value != null && m_PlayableUnit != null)
			{
				List<int> rewardSteps = obtainedStepRewardSteps.value;
				StoreManager.GetStore<PlayableStore>().CheckStepRewardClaimed((uint)m_PlayableUnit.id, ref rewardSteps);
			}
		}
		return m_PlayableUnit;
	}

	private int GetPlayableUnitCustomDataInt()
	{
		return GetTargetPlayableUnit()?.CustomDataInt ?? 0;
	}

	private bool GetPlayableUnitStarted()
	{
		PlayableUnit targetPlayableUnit = GetTargetPlayableUnit();
		if (targetPlayableUnit == null)
		{
			return false;
		}
		return AzurWorld.PlayableUnitMgr.IsPlayableRunning(targetPlayableUnit.id);
	}

	private bool GetPlayableUnitCanReset()
	{
		PlayableUnit targetPlayableUnit = GetTargetPlayableUnit();
		if (targetPlayableUnit == null || targetPlayableUnit.id == 0)
		{
			return false;
		}
		return PlayableUnitHelper.CheckPlayableCanReset(targetPlayableUnit.id);
	}

	private int GetPlayableUnitState()
	{
		return GetTargetPlayableUnit()?.stateStep ?? 0;
	}

	private int GetPlayableId()
	{
		return GetTargetPlayableUnit()?.id ?? 0;
	}

	private Vector3 GetPlayableUnitPosition()
	{
		return GetTargetPlayableUnit()?.Pos ?? Vector3.zero;
	}

	private bool GetPlayableUnitComplete()
	{
		return GetTargetPlayableUnit()?.stateComplete ?? false;
	}

	private bool GetPlayableUnitHasFinished()
	{
		PlayableUnit targetPlayableUnit = GetTargetPlayableUnit();
		if (targetPlayableUnit != null)
		{
			return StoreManager.GetStore<PlayableStore>().CheckIsFinish((uint)targetPlayableUnit.id);
		}
		return false;
	}

	private bool GetPlayableFinish()
	{
		PlayableUnit targetPlayableUnit = GetTargetPlayableUnit();
		if (targetPlayableUnit != null)
		{
			return PlayableUnitHelper.CheckPlayableFinish(targetPlayableUnit.id);
		}
		return false;
	}

	private bool GetPlayableAllRewardClaimed()
	{
		return GetTargetPlayableUnit()?.IsAllRewardClaimed() ?? false;
	}

	private int GetPlayableLastScore()
	{
		PlayableUnit targetPlayableUnit = GetTargetPlayableUnit();
		if (targetPlayableUnit != null)
		{
			PlayableStore store = StoreManager.GetStore<PlayableStore>();
			if (store == null)
			{
				return 0;
			}
			PlayableFinishInfo finishInfo = store.GetFinishInfo((uint)targetPlayableUnit.id);
			if (finishInfo == null)
			{
				return 0;
			}
			return (int)Math.Min(finishInfo.score, 2147483647u);
		}
		return 0;
	}

	private bool GetCanClaimAllReward()
	{
		PlayableUnit targetPlayableUnit = GetTargetPlayableUnit();
		if (targetPlayableUnit == null)
		{
			return false;
		}
		return StoreManager.GetStore<PlayableStore>()?.CheckCanClaimAllReward(targetPlayableUnit.id) ?? false;
	}
}
