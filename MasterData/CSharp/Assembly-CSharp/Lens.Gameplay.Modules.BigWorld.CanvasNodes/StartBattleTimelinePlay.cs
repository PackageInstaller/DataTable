using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("播放进战timeline")]
[Name("进入战斗播放timeline[废弃]", 0)]
[Obsolete("后续废弃，请使用 BattleStartTimelinePlay")]
public class StartBattleTimelinePlay : ActionTask
{
	private EntityHandle m_battleFieldEntity;

	protected override string info => "进入战斗播放timeline";

	protected override void OnExecute()
	{
		EndAction();
	}

	private void OnPerformanceStartCallBack()
	{
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
