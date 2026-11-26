using System;
using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Color("87CEEB")]
[Name("【玩法通用UI】播放UI特效", 0)]
[Category("世界/玩法流程/通用UI")]
[Description("播放或停止玩法主页面上的通用UI特效")]
public class PlayableUIEffectNode : BasePlayableFlowNode
{
	[Name("特效类型", 0)]
	public EPlayableUIEffectType effectType = EPlayableUIEffectType.RedScreen;

	[Name("持续时间（秒）", 0)]
	[Description("大于0时到期自动关闭；小于等于0时持续显示，直到停止特效或玩法结束")]
	[MinValue(0)]
	public BBParameter<float> duration = new BBParameter<float>
	{
		value = 1f
	};

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("播放特效", OnPlayEffect);
		AddFlowInput("停止特效", OnStopEffect);
		m_Out = AddFlowOutput("Out");
	}

	private void OnPlayEffect(Flow flow)
	{
		Playable?.AddComponent<PlayableUIEffectComponent>()?.PlayEffect(effectType, duration.value);
		m_Out.Call(flow);
	}

	private void OnStopEffect(Flow flow)
	{
		StopEffect();
		m_Out.Call(flow);
	}

	protected override void OnStop()
	{
		StopEffect();
		base.OnStop();
	}

	private void StopEffect()
	{
		Playable?.GetComponent<PlayableUIEffectComponent>()?.StopEffect(effectType);
	}
}
