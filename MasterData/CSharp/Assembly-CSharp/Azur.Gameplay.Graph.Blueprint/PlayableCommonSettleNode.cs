using Azur.Gameplay.CommonSettle;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("【玩法通用UI】通用结算UI（不时停）", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("显示不时停的通用结算UI，支持成功和失败两种显示流程，可选择默认或写实风格")]
public class PlayableCommonSettleNode : BasePlayableFlowNode
{
	private ValueInput<bool> m_IsSuccess;

	private ValueInput<EPlayableSettleStyle> m_Style;

	[Name("是否播放结算音效", 0)]
	[SerializeField]
	[ExposeField]
	private bool m_PlaySettleAudio = true;

	private ValueInput<float> m_CompleteUICloseDelay;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示结算", OnShowSettle);
		m_IsSuccess = AddValueInput<bool>("是否成功");
		m_Style = AddValueInput<EPlayableSettleStyle>("结算风格").SetDefaultAndSerializedValue(EPlayableSettleStyle.Default);
		m_CompleteUICloseDelay = AddValueInput<float>("玩法完成UI关闭延迟时间").SetDefaultAndSerializedValue(0f);
	}

	private void OnShowSettle(Flow f)
	{
		PlayableUnit playable = Playable;
		if (playable.isRunning)
		{
			PlayableCommonSettleUIOptions playableCommonSettleUIOptions = ClassManager.Get<PlayableCommonSettleUIOptions>();
			playableCommonSettleUIOptions.IsSuccess = m_IsSuccess.value;
			playableCommonSettleUIOptions.Style = m_Style.value;
			playableCommonSettleUIOptions.PlaySettleAudio = m_PlaySettleAudio;
			playableCommonSettleUIOptions.CompleteUICloseDelay = Mathf.Clamp(m_CompleteUICloseDelay.value, 0f, 5f);
			playable.AddComponent<PlayableCommonSettleComponent>().ShowCommonSettle(playableCommonSettleUIOptions);
		}
	}
}
