using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("KiBo开始计时")]
[Name("KiBo开始计时", 0)]
public class KiBoTimeStart : ActionTask
{
	private EntityHandle fieldEntity;

	protected override string info => "KiBo开始计时";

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
		fieldEntity = entity;
		fieldEntity.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.EnterBattleSetTime();
		EndAction();
	}
}
