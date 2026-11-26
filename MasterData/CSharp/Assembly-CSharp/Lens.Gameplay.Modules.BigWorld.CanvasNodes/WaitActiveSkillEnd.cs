using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/技能")]
[Description("如果当前角色正在施放主动技能，则等待；否则返回成功。")]
[Name("等待主动技能结束", 0)]
[Icon("Skill", false, "")]
public class WaitActiveSkillEnd : ActionTask
{
	private const int TimeoutSeconds = 6;

	[Name("是否为合轴技能", 0)]
	public bool isSweepCancel;

	private MyFloat m_startTime;

	protected override string info => "等待主动技能结束";

	protected override void OnExecute()
	{
		m_startTime = TimeManager.globalTime;
		if (!ShouldWait())
		{
			EndAction();
		}
	}

	protected override void OnUpdate()
	{
		if (TimeManager.globalTime - m_startTime >= 6)
		{
			EndAction();
		}
		else if (!ShouldWait())
		{
			EndAction();
		}
	}

	private bool ShouldWait()
	{
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		SkillSyncInfo skillSyncInfo = aliveEntity.data.skillSyncInfo;
		if (skillSyncInfo.curSkillId <= 0 && skillSyncInfo.nextSkillId <= 0)
		{
			aliveEntity.data.SetCanSwapCancel(canSwapCancel: false);
		}
		if (skillSyncInfo.curSkillId <= 0 && !isSweepCancel)
		{
			return false;
		}
		if (!isSweepCancel || aliveEntity.data.canSwapCancel)
		{
			return true;
		}
		return false;
	}

	private static void StopSkill(AliveEntity aliveEntity)
	{
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		aliveEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		skillStopTransmitArgs.Free();
	}
}
