using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("创建波次Item")]
[Name("创建波次Item", 0)]
public class CreateItem : ActionTask
{
	[Name("波次Id", 0)]
	public int waveId;

	private int curCreateCount;

	private int itemCount;

	protected override string info => "创建波次Item";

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
		EndAction();
	}

	protected void CreateDone()
	{
		curCreateCount++;
		if (curCreateCount == itemCount)
		{
			EndAction();
		}
	}

	protected override void OnUpdate()
	{
	}

	protected override void OnStop()
	{
	}
}
