using System.Collections.Generic;
using Azur.Gameplay.UI;
using Azur.Gameplay.UI.RewardPreview;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【玩法通用UI】玩法奖励预览", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("通用玩法奖励预览界面，展示奖励列表及达成状态，支持确认/取消回调")]
public class PlayableRewardPreviewNode : BasePlayableFlowNode
{
	[Name("上次得分", 0)]
	public BBParameter<int> lastScore;

	[Name("标题文本Key", 0)]
	public BBParameter<string> titleWordsKey;

	[Name("描述文本Key", 0)]
	public BBParameter<string> descWordsKey;

	[Name("奖励数量", 0)]
	public BBParameter<int> rewardCount;

	[Name("奖励描述使用模板", 0)]
	public bool rewardDescUseTemplate;

	[Name("奖励描述模板Key)", 0)]
	[ShowIf("rewardDescUseTemplate", 1, false)]
	public BBParameter<string> rewardDescWordsKeyTemplate;

	[Name("奖励描述Keys", 0)]
	[ShowIf("rewardDescUseTemplate", 0, false)]
	public List<BBParameter<string>> rewardDescWordKeys;

	[Name("分数阈值列表", 0)]
	public List<BBParameter<int>> scoreThresholds;

	[Name("奖励图标路径列表('UI/Atlas/……')", 0)]
	public BBParameter<List<string>> rewardIconPaths;

	private FlowOutput m_OnSubmit;

	private FlowOutput m_OnClose;

	private Flow m_Flow;

	private bool m_IsPageOpen;

	private bool m_IsStopping;

	protected override void RegisterPorts()
	{
		AddFlowInput("打开预览", OnOpenFlow);
		AddFlowInput("关闭预览", OnCloseFlow);
		m_OnSubmit = AddFlowOutput("确认开始");
		m_OnClose = AddFlowOutput("取消关闭");
	}

	private void OnOpenFlow(Flow f)
	{
		m_Flow = f;
		if (m_IsPageOpen)
		{
			return;
		}
		PagePlayableRewardPreviewOptions pagePlayableRewardPreviewOptions = ClassManager.Get<PagePlayableRewardPreviewOptions>();
		pagePlayableRewardPreviewOptions.lastScore = (uint)(lastScore?.value ?? 0);
		pagePlayableRewardPreviewOptions.useRewardTierForDoneCheck = true;
		pagePlayableRewardPreviewOptions.completedRewardTier = lastScore?.value ?? 0;
		pagePlayableRewardPreviewOptions.scoreThresholds = scoreThresholds?.ConvertAll((BBParameter<int> x) => x.value);
		pagePlayableRewardPreviewOptions.titleWordsKey = titleWordsKey?.value;
		pagePlayableRewardPreviewOptions.descWordsKey = descWordsKey?.value;
		BBParameter<int> bBParameter = rewardCount;
		pagePlayableRewardPreviewOptions.rewardCount = ((bBParameter != null && bBParameter.value > 0) ? rewardCount.value : 3);
		pagePlayableRewardPreviewOptions.rewardDescWordsKeyTemplate = rewardDescWordsKeyTemplate?.value;
		pagePlayableRewardPreviewOptions.rewardDescWordsKeys = rewardDescWordKeys?.ConvertAll((BBParameter<string> x) => x.value);
		pagePlayableRewardPreviewOptions.rewardIconPaths = rewardIconPaths?.value;
		pagePlayableRewardPreviewOptions.onSubmitCallback = OnSubmitCallback;
		pagePlayableRewardPreviewOptions.onCloseCallback = OnCloseCallback;
		UIManager.Open(UIPageName.pagePlayableRewardPreview, pagePlayableRewardPreviewOptions, (bool flag) =>
		{
			if (flag)
			{
				m_IsPageOpen = true;
			}
		});
	}

	private void OnCloseFlow(Flow f)
	{
		UIManager.Close(UIPageName.pagePlayableRewardPreview);
	}

	private void OnSubmitCallback()
	{
		if (!m_IsStopping)
		{
			m_IsPageOpen = false;
			m_OnSubmit.Call(m_Flow);
		}
	}

	private void OnCloseCallback()
	{
		if (!m_IsStopping)
		{
			m_IsPageOpen = false;
			m_OnClose.Call(m_Flow);
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_IsStopping = true;
		if (m_IsPageOpen)
		{
			UIManager.Close(UIPageName.pagePlayableRewardPreview);
			m_IsPageOpen = false;
		}
	}
}
