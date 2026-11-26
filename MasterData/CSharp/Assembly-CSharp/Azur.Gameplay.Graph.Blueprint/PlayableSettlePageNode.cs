using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【玩法通用UI】通用结算Page（时停）", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("显示时停的通用结算Page，支持成功和失败两种显示流程，可选择默认或写实风格")]
public class PlayableSettlePageNode : BasePlayableFlowNode
{
	private ValueInput<EPlayableSettleStyle> m_Style;

	private ValueInput<bool> m_IsSuccess;

	private ValueInput<bool> m_ShowStar;

	private ValueInput<int> m_StarCount;

	private ValueInput<EPlayableSettleDisplayMode> m_DisplayMode;

	[Name("是否播放结算音效", 0)]
	[SerializeField]
	[ExposeField]
	private bool m_PlaySettleAudio = true;

	private FlowOutput m_OnExit;

	private FlowOutput m_OnRestart;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示结算", OnShowSettle);
		m_IsSuccess = AddValueInput<bool>("是否成功");
		m_Style = AddValueInput<EPlayableSettleStyle>("结算风格").SetDefaultAndSerializedValue(EPlayableSettleStyle.Default);
		m_ShowStar = AddValueInput<bool>("是否显示星级").SetDefaultAndSerializedValue(v: true);
		m_StarCount = AddValueInput<int>("结算星级");
		m_DisplayMode = AddValueInput<EPlayableSettleDisplayMode>("显示模式").SetDefaultAndSerializedValue(EPlayableSettleDisplayMode.ShowButtons);
		m_OnExit = AddFlowOutput("退出回调");
		m_OnRestart = AddFlowOutput("重新开始回调");
	}

	private void OnShowSettle(Flow flow)
	{
		PlayableSettlePageComponent playableSettlePageComponent = Playable.AddComponent<PlayableSettlePageComponent>();
		if (m_IsSuccess.value)
		{
			PlayableCommonSettleSuccessData successData = new PlayableCommonSettleSuccessData(m_StarCount.value, m_ShowStar.value, null, null, null, null, m_PlaySettleAudio);
			UnityAction exitAction = OnExitAction;
			UnityAction restartAction = OnRestartAction;
			UnityAction closeAction = OnExitAction;
			EPlayableSettleStyle value = m_Style.value;
			PlayableSuccessSettlePageOptions options = new PlayableSuccessSettlePageOptions(successData, EPlayableCommonSettleDetailType.None, default, exitAction, restartAction, closeAction, value);
			playableSettlePageComponent.ShowSuccessSettle(options);
		}
		else
		{
			PlayableFailSettlePageOptions options2 = new PlayableFailSettlePageOptions(m_PlaySettleAudio, OnExitAction, OnRestartAction, OnExitAction, m_Style.value);
			playableSettlePageComponent.ShowFailSettle(options2);
		}
	}

	private void OnExitAction()
	{
		m_OnExit?.Call(default);
	}

	private void OnRestartAction()
	{
		m_OnRestart?.Call(default);
	}

	protected override void OnStop()
	{
		Playable?.GetComponent<PlayableSettlePageComponent>()?.CloseSettle();
		base.OnStop();
	}
}
