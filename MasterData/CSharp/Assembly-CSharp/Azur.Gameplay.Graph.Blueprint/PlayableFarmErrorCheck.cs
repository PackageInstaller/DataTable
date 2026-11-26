using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("种田一笔画 异常位置检查", 0)]
[Category("世界/玩法")]
[Description("主控玩家未就绪时等待加载，随后根据格子配置和田地静态位置检查一次；可通过停止检测入口取消等待")]
public class PlayableFarmErrorCheck : BasePlayableFlowNode
{
	[Name("格子配置串", 0)]
	[Description("与主模块共用黑板值 cellCfgStr")]
	public BBParameter<string> cellCfgStr;

	[Name("单格宽度X", 0)]
	[Description("以田地配置中心为基准，沿田地本地X轴的判定宽度")]
	public BBParameter<float> cellSizeX = new BBParameter<float>(3f);

	[Name("单格长度Z", 0)]
	[Description("以田地配置中心为基准，沿田地本地Z轴的判定长度")]
	public BBParameter<float> cellSizeZ = new BBParameter<float>(3f);

	private FlowOutput m_True;

	private FlowOutput m_False;

	private FlowOutput m_StopComplete;

	private bool m_CheckPending;

	private Flow m_PendingFlow;

	protected override bool listenPlayableStartEvent => true;

	protected override bool listenPlayableStopEvent => true;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		AddFlowInput("停止检测", OnStopCheckInput);
		m_True = AddFlowOutput("True");
		m_False = AddFlowOutput("False");
		m_StopComplete = AddFlowOutput("停止完成");
	}

	private void OnFlowInput(Flow flow)
	{
		ClearPendingCheck();
		m_PendingFlow = flow;
		m_CheckPending = true;
		TryCompleteCheck();
	}

	private void OnStopCheckInput(Flow flow)
	{
		CancelPendingCheck("外部停止检测");
		m_StopComplete.Call(flow);
	}

	protected override void OnUpdate(float deltaTime)
	{
		TryCompleteCheck();
	}

	protected override void OnPlayableStart(PlayableUnit playable)
	{
		CancelPendingCheck("玩法开始");
	}

	protected override void OnPlayableStop(PlayableUnit playable)
	{
		CancelPendingCheck("玩法结束");
	}

	protected override void OnStop()
	{
		CancelPendingCheck("蓝图停止");
		base.OnStop();
	}

	protected override void OnNodeReset()
	{
		CancelPendingCheck("节点重置");
		base.OnNodeReset();
	}

	private void TryCompleteCheck()
	{
		if (!m_CheckPending)
		{
			return;
		}
		PlayableUnit playable = Playable;
		if (playable != null && playable.useNewPlayableFramework)
		{
			if (AzurWorld.PlayableUnitMgr.IsPlayableRunning(playable.id))
			{
				CancelPendingCheck("玩法已开始");
				return;
			}
			HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
			if (heroEntity == null || !heroEntity.IsValid())
			{
				if (!isRunning)
				{
					StartUpdateRunning();
				}
				return;
			}
		}
		Flow pendingFlow = m_PendingFlow;
		ClearPendingCheck();
		ExecutePositionCheck(pendingFlow);
	}

	private void CancelPendingCheck(string reason)
	{
		_ = m_CheckPending;
		ClearPendingCheck();
	}

	private void ClearPendingCheck()
	{
		m_CheckPending = false;
		m_PendingFlow = default;
		StopUpdateRunning();
	}

	private void ExecutePositionCheck(Flow flow)
	{
		if (IsControllingPlayerOnFarm())
		{
			m_True.Call(flow);
		}
		else
		{
			m_False.Call(flow);
		}
	}

	private bool IsControllingPlayerOnFarm()
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			return false;
		}
		if (!playable.useNewPlayableFramework)
		{
			return false;
		}
		HeroEntity heroEntity = EntityManager.ControllingEntity?.GetEntity<HeroEntity>();
		if (heroEntity == null || !heroEntity.IsValid())
		{
			return false;
		}
		HashSet<string> hashSet = CollectCellTags(cellCfgStr?.value);
		if (hashSet.Count == 0)
		{
			return false;
		}
		float num = cellSizeX?.value ?? 0f;
		float num2 = cellSizeZ?.value ?? 0f;
		if (num <= 0f || num2 <= 0f)
		{
			return false;
		}
		Vector3 vector = heroEntity.transform.position;
		float num3 = num * 0.5f;
		float num4 = num2 * 0.5f;
		int num5 = 0;
		List<PlayableObjectBase> resultList = new List<PlayableObjectBase>();
		foreach (string item in hashSet)
		{
			resultList.Clear();
			if (!playable.TryGetPlayableObjects(item, ref resultList))
			{
				continue;
			}
			foreach (PlayableObjectBase item2 in resultList)
			{
				if (item2 != null)
				{
					num5++;
					Vector3 worldPosition = item2.GetWorldPosition();
					Vector3 vector2 = Quaternion.Inverse(item2.GetWorldRotation()) * (vector - worldPosition);
					if (Mathf.Abs(vector2.x) <= num3 && Mathf.Abs(vector2.z) <= num4)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private static HashSet<string> CollectCellTags(string cfg)
	{
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (string.IsNullOrEmpty(cfg))
		{
			return hashSet;
		}
		string[] array = cfg.Split(';');
		foreach (string text in array)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}
			string[] array2 = text.Split(',');
			if (array2.Length >= 3)
			{
				string text2 = array2[2];
				if (!string.IsNullOrWhiteSpace(text2))
				{
					hashSet.Add(text2);
				}
			}
		}
		return hashSet;
	}
}
