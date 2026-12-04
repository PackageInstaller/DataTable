namespace IQIGame.Onigao.GamePlay;

public enum NodeType
{
	Sequence = 0,
	Selector = 1,
	Parallel = 2,
	Repeat = 4,
	MoveToMapPoint = 5,
	InteractAction = 6,
	BornAction = 7,
	Teleport = 8,
	PlayAnimation = 9,
	TimeCondition = 10,
	FavorabilityCondition = 11,
	NpcExistCondition = 12,
	NpcStateCondition = 13,
	WeightedRandomSelector = 14
}
