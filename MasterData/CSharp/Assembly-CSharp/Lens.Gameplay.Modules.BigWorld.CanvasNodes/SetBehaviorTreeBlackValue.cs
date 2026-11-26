using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("设置实体行为树黑板值")]
[Name("设置实体行为树黑板值", 0)]
public class SetBehaviorTreeBlackValue : ActionTask
{
	public enum EValueType
	{
		Int,
		Float
	}

	[Name("目标EntityId", 0)]
	public BBParameter<int> entityId;

	[Name("黑板变量名", 0)]
	public string blackBoardName;

	[Name("黑板值类型", 0)]
	public EValueType valueType;

	[ShowIf("valueType", 0, false)]
	public int intValue;

	[ShowIf("valueType", 1, false)]
	public float floatValue;

	protected override void OnExecute()
	{
		base.OnExecute();
		Entity entity = EntityManager.GetEntity(entityId.value)?.entity;
		if (entity == null || !entity.IsValid())
		{
			EndAction();
			return;
		}
		if (entity is AliveEntity aliveEntity)
		{
			if (valueType == EValueType.Float)
			{
				aliveEntity.ai.graph.blackboard.SetVariableValue(blackBoardName, floatValue);
			}
			else if (valueType == EValueType.Int)
			{
				aliveEntity.ai.graph.blackboard.SetVariableValue(blackBoardName, intValue);
			}
		}
		EndAction();
	}
}
