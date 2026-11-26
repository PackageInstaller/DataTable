using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【玩法通用UI】控制分段奖励", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("控制分段奖励UI,初始化最大计数和宝箱阶段,刷新计数")]
public class PlayableSegmentRewardsNode : BasePlayableFlowNode
{
	[GatherPortsCallback]
	[Name("最大计数", 0)]
	public BBParameter<int> maxCount;

	[Name("宝箱阶段值列表", 0)]
	public BBParameter<List<int>> chestCounts;

	[Name("模式(正数/倒数)", 0)]
	public ESegmentRewardsMode mode;

	[Name("刷新计数值", 0)]
	public BBParameter<int> refreshCount;

	private FlowInput m_Init;

	private PlayableSegmentRewardsComponent m_SegmentRewardsComp;

	protected override void RegisterPorts()
	{
		m_Init = AddFlowInput("初始化", OnInitInput);
		AddFlowInput("刷新计数", OnRefreshCountInput);
		AddFlowInput("显示UI", OnShowInput);
		AddFlowInput("隐藏UI", OnHideInput);
	}

	protected override void OnStart()
	{
	}

	protected override void OnStop()
	{
		m_SegmentRewardsComp = null;
	}

	private void OnInitInput(Flow f)
	{
		PlayableUnit playable = Playable;
		if (playable != null)
		{
			m_SegmentRewardsComp = playable.GetComponent<PlayableSegmentRewardsComponent>();
			if (m_SegmentRewardsComp == null)
			{
				m_SegmentRewardsComp = playable.AddComponent<PlayableSegmentRewardsComponent>();
			}
			InitSegmentRewards(m_SegmentRewardsComp);
		}
	}

	private void InitSegmentRewards(PlayableSegmentRewardsComponent comp)
	{
		comp?.InitSegmentRewards(maxCount.value, chestCounts.value, mode);
	}

	private void OnRefreshCountInput(Flow f)
	{
		m_SegmentRewardsComp?.RefreshCount(refreshCount.value);
	}

	private void OnShowInput(Flow f)
	{
		SetUIVisible(visible: true);
	}

	private void OnHideInput(Flow f)
	{
		SetUIVisible(visible: false);
	}

	private void SetUIVisible(bool visible)
	{
		Playable?.GetComponent<PlayableSegmentRewardsComponent>()?.SetVisible(visible);
	}
}
