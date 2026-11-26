using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity")]
[Name("检查Entity存活状态", 0)]
[Description("检查Entity是否存活，并且根据选项检测额外的状态。任意一项没有通过都会返回失败。")]
public class CheckEntityStatus : ConditionTask
{
	public BBParameter<EntityWrap> target;

	[Header("额外检测")]
	[Name("在场检测", 0)]
	public bool checkActive = true;

	protected override string info
	{
		get
		{
			string text = "Entity存在&存活";
			if (checkActive)
			{
				text += "&在场";
			}
			return text;
		}
	}

	protected override bool OnCheck()
	{
		if (target.value.entity == null || !target.value.entity.IsValid())
		{
			return false;
		}
		if (!(target.value.entity.entity is AliveEntity aliveEntity))
		{
			return false;
		}
		if (aliveEntity.data.aliveState != EEntityAliveState.Alive)
		{
			return false;
		}
		if (checkActive && !aliveEntity.data.active)
		{
			return false;
		}
		return true;
	}
}
