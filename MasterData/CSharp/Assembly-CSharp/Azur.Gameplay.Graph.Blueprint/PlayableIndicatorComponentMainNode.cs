using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("FBFF88")]
[Name("通用玩法 玩法追踪点 工具", 0)]
[Category("世界/玩法")]
[Description("按追踪阶段显示/隐藏配置Tag对象，只出现追踪点，没有挑战目标")]
public class PlayableIndicatorComponentMainNode : BasePlayableFlowNode
{
	[Serializable]
	public class IndicatorTarget
	{
		[Name("玩法指示器数据", 0)]
		public BBParameter<PlayableIndicatorData> indicateData;
	}

	[Name("目标数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public int targetCount = 1;

	[Name("目标配置", 0)]
	public List<IndicatorTarget> targetList = new List<IndicatorTarget>();

	[Name("同时只存在一个目标点", 0)]
	public bool exclusive = true;

	[Name("自动进行下一个目标点", 0)]
	[Description("勾选后完成当前目标点会自动开启下一个目标点，全部完成后触发<全部完成>出口")]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public bool autoNextTarget;

	private PlayableIndicatorComponent m_Component;

	private int m_CurrentIndex = -1;

	private List<FlowOutput> m_TargetCompleteOutputs = new List<FlowOutput>();

	private FlowOutput m_AllCompleteOutput;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		m_TargetCompleteOutputs.Clear();
		for (int i = 0; i < targetCount; i++)
		{
			int index = i;
			AddFlowInput("目标" + (index + 1), (Flow flow) =>
			{
				OnTargetInput(index, flow);
			});
			if (!autoNextTarget)
			{
				m_TargetCompleteOutputs.Add(AddFlowOutput("目标" + (index + 1) + "完成"));
			}
		}
		if (autoNextTarget)
		{
			m_AllCompleteOutput = AddFlowOutput("全部完成");
		}
		AddFlowInput("重置", OnResetInput);
		AddFlowInput("关闭全部目标", OnCloseAllInput);
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_Component = GetOrAddIndicatorComponent();
		if (m_Component == null)
		{
			MJLog.LogError("[玩法追踪点工具] 模块创建失败", ELogModule.Playable);
		}
	}

	protected override void OnStop()
	{
		if (m_Component != null)
		{
			m_Component.OnAllIndicatorsCompleted -= OnIndicatorCompleted;
		}
		m_Component = null;
		m_CurrentIndex = -1;
		base.OnStop();
	}

	private void OnInitInput(Flow flow)
	{
		if (m_Component == null)
		{
			m_Component = GetOrAddIndicatorComponent();
		}
		if (m_Component != null)
		{
			m_Component.HideIndicator();
			m_CurrentIndex = -1;
		}
	}

	private void OnTargetInput(int index, Flow flow)
	{
		if (m_Component == null)
		{
			return;
		}
		EnsureTargetListCount();
		if (index >= 0 && index < targetList.Count)
		{
			m_Component.OnAllIndicatorsCompleted -= OnIndicatorCompleted;
			if (exclusive)
			{
				m_Component.HideIndicator();
			}
			PlayableIndicatorData data = ((targetList.get_Item(index).indicateData != null) ? targetList.get_Item(index).indicateData.value : default(PlayableIndicatorData));
			m_Component.SetData(data);
			m_Component.ShowIndicator();
			m_CurrentIndex = index;
			m_Component.OnAllIndicatorsCompleted += OnIndicatorCompleted;
		}
	}

	private void OnIndicatorCompleted()
	{
		if (m_Component != null)
		{
			m_Component.OnAllIndicatorsCompleted -= OnIndicatorCompleted;
		}
		if (autoNextTarget)
		{
			int num = m_CurrentIndex + 1;
			if (num < targetCount)
			{
				OnTargetInput(num, default);
			}
			else if (m_AllCompleteOutput != null)
			{
				m_AllCompleteOutput.Call(default);
			}
		}
		else if (m_CurrentIndex >= 0 && m_CurrentIndex < m_TargetCompleteOutputs.Count)
		{
			m_TargetCompleteOutputs.get_Item(m_CurrentIndex).Call(default);
		}
	}

	private void OnResetInput(Flow flow)
	{
		if (m_Component != null)
		{
			m_Component.HideIndicator();
			if (targetCount > 0)
			{
				EnsureTargetListCount();
				PlayableIndicatorData data = ((targetList.get_Item(0).indicateData != null) ? targetList.get_Item(0).indicateData.value : default(PlayableIndicatorData));
				m_Component.SetData(data);
				m_Component.ShowIndicator();
				m_CurrentIndex = 0;
			}
			else
			{
				m_CurrentIndex = -1;
			}
		}
	}

	private void OnCloseAllInput(Flow flow)
	{
		if (m_Component != null)
		{
			m_Component.HideIndicator();
		}
		m_CurrentIndex = -1;
	}

	private void EnsureTargetListCount()
	{
		if (targetList == null)
		{
			targetList = new List<IndicatorTarget>();
		}
		while (targetList.Count < targetCount)
		{
			targetList.Add(new IndicatorTarget());
		}
	}

	private PlayableIndicatorComponent GetOrAddIndicatorComponent()
	{
		PlayableUnit playable = Playable;
		if (playable == null)
		{
			MJLog.LogError("[玩法追踪点工具] 获取Playable失败", ELogModule.Playable);
			return null;
		}
		PlayableIndicatorComponent playableIndicatorComponent = playable.GetComponent<PlayableIndicatorComponent>();
		if (playableIndicatorComponent == null)
		{
			playableIndicatorComponent = playable.AddComponent<PlayableIndicatorComponent>();
		}
		return playableIndicatorComponent;
	}
}
