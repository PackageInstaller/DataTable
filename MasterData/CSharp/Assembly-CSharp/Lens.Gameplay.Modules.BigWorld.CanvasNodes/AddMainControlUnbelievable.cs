using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/KiBoPVE/Action")]
[Description("设置奇波的主控角色无敌")]
[Name("设置奇波的主控角色无敌", 0)]
public class AddMainControlUnbelievable : ActionTask
{
	public bool isAdd = true;

	protected override string info
	{
		get
		{
			if (!isAdd)
			{
				return "移除无敌元素";
			}
			return "添加无敌元素";
		}
	}

	protected override void OnExecute()
	{
		if (isAdd)
		{
			EntityManager.MainPlayer.entity.AddSystem(ClassManager.Get<UnbelievableSystem>());
		}
		else
		{
			EntityManager.MainPlayer?.entity?.RemoveSystem<UnbelievableSystem>();
		}
		EndAction();
	}
}
