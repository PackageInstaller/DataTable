using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("生成召唤保护区域")]
[Name("生成召唤保护区域", 0)]
public class CreateKiBoBattleBornWall : ActionTask
{
	[Name("是否释放", 0)]
	public bool isRelease;

	protected override string info
	{
		get
		{
			if (!isRelease)
			{
				return "生成召唤保护区域";
			}
			return "释放召唤保护区域";
		}
	}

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
		if (isRelease)
		{
			entity.entity.Transmit(ETransmitType.ReleaseKiBoBattleBornLimitWall, null);
		}
		else
		{
			entity.entity.Transmit(ETransmitType.StartKiBoBattleBornLimitWall, null);
		}
		EndAction(success: true);
	}
}
