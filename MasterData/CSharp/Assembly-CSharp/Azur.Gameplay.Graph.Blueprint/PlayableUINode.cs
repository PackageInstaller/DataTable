using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("操作玩法UI效果", 0)]
[Category("世界/玩法流程")]
[Description("操作玩法UI效果,目前只支持通用挑战目标UI")]
public class PlayableUINode : BasePlayableFlowNode
{
	[Name("玩法开始动画类型", 0)]
	[GatherPortsCallback]
	public ChallengeConst.EChallengeStartPageType type;

	[Name("玩法结算动画是否成功", 0)]
	private ValueInput<bool> m_Success;

	private ValueInput<string> m_CountdownAudio;

	private ValueInput<string> m_StartAudio;

	private FlowOutput m_OnStartAnimComplete;

	private bool m_WaitingForStartAnimComplete;

	private int m_IsQCountdownMode
	{
		get
		{
			if (type != ChallengeConst.EChallengeStartPageType.StartThreeTwoOne_Q)
			{
				return 0;
			}
			return 1;
		}
	}

	protected override void RegisterPorts()
	{
		AddFlowInput("播放玩法开始", OnPlayStartAnim);
		AddFlowInput("播放玩法结算", OnPlaySettleAnim);
		m_Success = AddValueInput<bool>("成功结算");
		if (m_IsQCountdownMode == 1)
		{
			m_CountdownAudio = AddValueInput<string>("倒计时音效Override");
			m_StartAudio = AddValueInput<string>("开始音效Override");
		}
		m_OnStartAnimComplete = AddFlowOutput("完成");
	}

	private void OnPlayStartAnim(Flow f)
	{
		m_WaitingForStartAnimComplete = m_IsQCountdownMode == 1;
		if (m_WaitingForStartAnimComplete)
		{
			AzurWorld.ChallengeMgr.PlayStartAnim(type, isShowTopTip: false, 0, OnStartAnimComplete, m_CountdownAudio?.value, m_StartAudio?.value);
		}
		else
		{
			AzurWorld.ChallengeMgr.PlayStartAnim(type);
		}
	}

	private void OnStartAnimComplete()
	{
		if (m_WaitingForStartAnimComplete)
		{
			m_WaitingForStartAnimComplete = false;
			m_OnStartAnimComplete?.Call(default);
		}
	}

	private void OnPlaySettleAnim(Flow f)
	{
		AzurWorld.ChallengeMgr.ShowChallengeSettle(m_Success.value);
	}

	protected override void OnStop()
	{
		m_WaitingForStartAnimComplete = false;
		base.OnStop();
		AzurWorld.ChallengeMgr.CloseStartPage(type == ChallengeConst.EChallengeStartPageType.StartThreeTwoOne);
	}
}
