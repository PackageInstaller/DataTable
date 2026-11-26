using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("破坏物件HUD显示隐藏", 0)]
[Category("世界/世界物体")]
[Description("发送血量下降广播")]
public class EntityBreakHUDCheck : WorldFlowNode
{
	private ValueInput<int> m_maxHp;

	private ValueInput<int> m_nowHpValue;

	private ValueInput<int> m_reduceNum;

	private ValueInput<int> m_nowStep;

	protected override void RegisterPorts()
	{
		AddFlowInput("Show", OnShowInput);
		AddFlowInput("Hide", OnHideInput);
		m_maxHp = AddValueInput<int>("最大血量");
		m_nowHpValue = AddValueInput<int>("当前血量");
		m_reduceNum = AddValueInput<int>("减少血量");
		m_nowStep = AddValueInput<int>("当前阶段");
	}

	private void OnShowInput(Flow f)
	{
		SendItemBreakAttackEvent(isShow: true);
	}

	private void OnHideInput(Flow f)
	{
		SendItemBreakAttackEvent(isShow: false);
	}

	private void SendItemBreakAttackEvent(bool isShow)
	{
		WorldItemBreakAttackArgs worldItemBreakAttackArgs = ClassManager.Get<WorldItemBreakAttackArgs>();
		worldItemBreakAttackArgs.isShow = isShow;
		worldItemBreakAttackArgs.maxHp = m_maxHp.value;
		worldItemBreakAttackArgs.nowHp = m_nowHpValue.value;
		worldItemBreakAttackArgs.reduceHp = m_reduceNum.value;
		worldItemBreakAttackArgs.step = m_nowStep.value;
		entity.entity.Transmit(ETransmitType.WorldItemBreakAttackEvent, worldItemBreakAttackArgs);
		worldItemBreakAttackArgs.Free();
	}
}
