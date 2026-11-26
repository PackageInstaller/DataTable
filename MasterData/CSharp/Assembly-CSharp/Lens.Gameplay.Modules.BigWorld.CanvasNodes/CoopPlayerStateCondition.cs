using Azur.Gameplay.NestCoop;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查流程状态是否满足(KiBo)", 0)]
[Category("Battle/KiBoPVE/Condition")]
public class CoopPlayerStateCondition : ConditionTask
{
	public ENestCoopPhaseType cooplayerType;

	private bool isSuccess;

	protected override string info => "检查流程状态是否满足（coopPlayer）";

	protected override void OnEnable()
	{
		base.OnEnable();
	}

	protected override bool OnCheck()
	{
		if (AzurWorld.NestCoopMgr.CurrentPhaseType == cooplayerType)
		{
			isSuccess = true;
		}
		return isSuccess;
	}

	protected override void OnDisable()
	{
		base.OnDisable();
	}
}
