using System;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("读取实体行为树黑板值")]
[Name("读取实体行为树黑板值", 0)]
public class ReadBehaviorTreeBlackValue : ActionTask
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
	public BBParameter<int> intValue;

	[ShowIf("valueType", 1, false)]
	public BBParameter<float> floatValue;

	private bool executed;

	protected override void OnExecute()
	{
		base.OnExecute();
		AliveEntity aliveEntity = EntityManager.GetEntity(entityId.value)?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			EndAction();
		}
		executed = true;
	}

	protected override void OnUpdate()
	{
		try
		{
			base.OnUpdate();
			if (executed)
			{
				AliveEntity aliveEntity = EntityManager.GetEntity(entityId.value)?.GetEntity<AliveEntity>();
				if (aliveEntity == null || !aliveEntity.IsValid() || aliveEntity.ai?.graph == null || aliveEntity.ai?.graph?.blackboard == null)
				{
					EndAction();
				}
				else if (valueType == EValueType.Float)
				{
					floatValue.SetValue(aliveEntity.ai.graph.blackboard.GetVariable<float>(blackBoardName).value);
				}
				else if (valueType == EValueType.Int)
				{
					intValue.SetValue(aliveEntity.ai.graph.blackboard.GetVariable<int>(blackBoardName).value);
				}
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
			EndAction();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		executed = false;
	}
}
