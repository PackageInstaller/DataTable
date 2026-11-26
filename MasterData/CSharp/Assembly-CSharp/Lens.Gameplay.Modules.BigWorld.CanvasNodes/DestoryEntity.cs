using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Common/Action")]
[Description("销毁Entity")]
[Name("销毁Entity", 0)]
public class DestoryEntity : ActionTask
{
	[Name("EntityId", 0)]
	public BBParameter<int> entityId;

	protected override string info => "销毁Entity";

	protected override void OnExecute()
	{
		if (entityId != null && entityId.value != 0)
		{
			EntityManager.RemoveEntityWithEntityId(entityId.value);
		}
		EndAction();
	}
}
