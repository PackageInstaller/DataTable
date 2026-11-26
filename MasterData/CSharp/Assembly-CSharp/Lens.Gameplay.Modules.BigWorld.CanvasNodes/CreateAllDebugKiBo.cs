using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("生成测试用的KIBO")]
[Name("生成测试用的KIBO", 0)]
public class CreateAllDebugKiBo : ActionTask
{
	private int count;

	private int oldCount;

	private int endCount;

	protected override string info => "生成测试用的KIBO";

	protected override string OnInit()
	{
		return base.OnInit();
	}

	public override void OnCreate(ITaskSystem ownerSystem)
	{
		base.OnCreate(ownerSystem);
	}

	protected override void OnExecute()
	{
		foreach (KiboSimulatorKiboData kiboTeam in KiboDuelSimulatorManager.instance.kiboDuelTeam.enemyData.kiboTeamList)
		{
			count++;
			_ = kiboTeam.kiboId;
			_ = kiboTeam.level;
		}
		foreach (KiboSimulatorKiboData kiboTeam2 in KiboDuelSimulatorManager.instance.kiboDuelTeam.heroData.kiboTeamList)
		{
			_ = kiboTeam2.kiboId;
			_ = kiboTeam2.level;
			count++;
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
	}

	private void OnKiBoShowEnd(EntityHandle obj)
	{
		endCount++;
		if (count <= endCount)
		{
			EndAction();
		}
	}
}
