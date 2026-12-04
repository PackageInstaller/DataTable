using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public static class HomeLandBehaviorTreeUtils
{
	public static BehaviorTreeNode BuildBehaviorTreeFromConfig(BehaviorTreeNodeConfig config)
	{
		if (config == null)
		{
			LogGame.LogError("行为树节点配置为空");
			return null;
		}
		BehaviorTreeNode behaviorTreeNode = CreateNodeByType(config);
		if (behaviorTreeNode is CompositeNode compositeNode && config.children != null && config.children.Count > 0)
		{
			foreach (BehaviorTreeNodeConfig child in config.children)
			{
				BehaviorTreeNode behaviorTreeNode2 = BuildBehaviorTreeFromConfig(child);
				if (behaviorTreeNode2 != null)
				{
					compositeNode.AddChild(behaviorTreeNode2);
				}
			}
		}
		return behaviorTreeNode;
	}

	private static BehaviorTreeNode CreateNodeByType(BehaviorTreeNodeConfig config)
	{
		switch (config.nodeType)
		{
		case NodeType.Sequence:
			if (config.customConfig is SequenceConfig sequenceConfig)
			{
				return new SequenceNode(sequenceConfig.childPriorities);
			}
			return new SequenceNode(null);
		case NodeType.Selector:
			if (config.customConfig is SelectorConfig selectorConfig)
			{
				return new SelectorNode(selectorConfig.childPriorities);
			}
			return new SelectorNode(null);
		case NodeType.Parallel:
			return new ParallelNode();
		case NodeType.WeightedRandomSelector:
			if (config.customConfig is WeightedRandomSelectorConfig weightedRandomSelectorConfig)
			{
				return new WeightedRandomSelectorNode(weightedRandomSelectorConfig.childWeights);
			}
			return new WeightedRandomSelectorNode(null);
		case NodeType.Repeat:
			return new RepeatNode();
		case NodeType.MoveToMapPoint:
			if (config.customConfig is MoveToMapPointConfig moveToMapPointConfig)
			{
				return new MoveToMapPointNode(moveToMapPointConfig.randomPosition ? HomelandConstant.CantTriggerPos : moveToMapPointConfig.targetPosition);
			}
			return new MoveToMapPointNode(HomelandConstant.CantTriggerPos);
		case NodeType.InteractAction:
			if (config.customConfig is InteractActionConfig interactActionConfig)
			{
				return new InteractActionNode(interactActionConfig.targetEntityId, (HomeLandInteractType)interactActionConfig.interactType, interactActionConfig.interactDuration);
			}
			return new InteractActionNode(-1, HomeLandInteractType.Interaction);
		case NodeType.BornAction:
			if (config.customConfig is BornConfig bornConfig)
			{
				return new BornActionNode(bornConfig.targetPosition);
			}
			return new BornActionNode(HomelandConstant.MapCenterPos);
		case NodeType.Teleport:
			if (config.customConfig is TeleportConfig teleportConfig)
			{
				return new TeleportNode(teleportConfig.targetPosition, 1);
			}
			return new TeleportNode(HomelandConstant.MapCenterPos, 1);
		case NodeType.PlayAnimation:
			if (config.customConfig is PlayAnimationConfig playAnimationConfig)
			{
				return new PlayAnimationNode(playAnimationConfig.animationName, playAnimationConfig.duration);
			}
			return null;
		case NodeType.TimeCondition:
			if (config.customConfig is TimeConditionConfig timeConditionConfig)
			{
				return new TimeConditionNode(timeConditionConfig.startHour, timeConditionConfig.endHour);
			}
			return null;
		case NodeType.FavorabilityCondition:
			if (config.customConfig is FavorabilityConditionConfig favorabilityConditionConfig)
			{
				return new FavorabilityConditionNode(0, favorabilityConditionConfig.minFavorability, favorabilityConditionConfig.maxFavorability);
			}
			return new FavorabilityConditionNode(0, 0);
		case NodeType.NpcExistCondition:
			if (config.customConfig is NpcExistConditionConfig npcExistConditionConfig)
			{
				return new NpcExistConditionNode(npcExistConditionConfig.npcId);
			}
			return new NpcExistConditionNode(0);
		case NodeType.NpcStateCondition:
			if (config.customConfig is NpcStateConditionConfig npcStateConditionConfig)
			{
				return new NpcStateConditionNode(npcStateConditionConfig.state);
			}
			return new NpcStateConditionNode(HomeLandNpcState.Normal);
		default:
			LogGame.LogError($"未知的行为树节点类型：{config.nodeType}");
			return null;
		}
	}

	public static NodeCustomConfig CreateBehaviorTreeFromNodeType(NodeType nodeType)
	{
		return nodeType switch
		{
			NodeType.Sequence => new SequenceConfig(), 
			NodeType.Selector => new SelectorConfig(), 
			NodeType.BornAction => new BornConfig(), 
			NodeType.WeightedRandomSelector => new WeightedRandomSelectorConfig(), 
			NodeType.MoveToMapPoint => new MoveToMapPointConfig(), 
			NodeType.InteractAction => new InteractActionConfig(), 
			NodeType.Teleport => new TeleportConfig(), 
			NodeType.PlayAnimation => new PlayAnimationConfig(), 
			NodeType.TimeCondition => new TimeConditionConfig(), 
			NodeType.FavorabilityCondition => new FavorabilityConditionConfig(), 
			NodeType.NpcExistCondition => new NpcExistConditionConfig(), 
			NodeType.NpcStateCondition => new NpcStateConditionConfig(), 
			NodeType.Repeat => new RepeatConfig(), 
			_ => new NodeCustomConfig(), 
		};
	}

	public static NodeCustomConfig DeSerializeListConfig(NodeType nodeType, ByteBuf buf)
	{
		NodeCustomConfig rObject = CreateBehaviorTreeFromNodeType(nodeType);
		buf.DeSerializeObject(ref rObject);
		return rObject;
	}
}
