using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("操作战场状态机", 0)]
[Category("世界/通用/战斗")]
[Description("暂停/恢复战场状态机流程，用于播放QTE剧情期间挂起战场")]
public class HandleBattleStateMachineNode : WorldFlowNode
{
	private bool m_IsPaused;

	protected override void RegisterPorts()
	{
		AddFlowInput("暂停", OnPause);
		AddFlowInput("恢复", OnResume);
	}

	protected override void OnStop()
	{
		if (m_IsPaused)
		{
			Resume();
		}
	}

	private void OnPause(Flow f)
	{
		Pause();
	}

	private void OnResume(Flow f)
	{
		Resume();
	}

	private void Pause()
	{
		if (!m_IsPaused)
		{
			m_IsPaused = true;
			BattleManager.battleFieldEntity?.entity?.Transmit(ETransmitType.Pause, null);
		}
	}

	private void Resume()
	{
		if (m_IsPaused)
		{
			m_IsPaused = false;
			BattleManager.battleFieldEntity?.entity?.Transmit(ETransmitType.Resume, null);
		}
	}
}
