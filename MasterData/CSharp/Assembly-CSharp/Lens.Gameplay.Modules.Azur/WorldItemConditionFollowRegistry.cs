namespace Lens.Gameplay.Modules.Azur;

public static class WorldItemConditionFollowRegistry
{
	private static WorldItemConditionFollowBehaviour s_CurrentBehaviour;

	public static ulong FollowingWorldUnitId { get; private set; }

	public static void Register(WorldItemConditionFollowBehaviour behaviour, ulong worldUnitId)
	{
		if (behaviour == null)
		{
			return;
		}
		if (s_CurrentBehaviour == behaviour)
		{
			FollowingWorldUnitId = worldUnitId;
			return;
		}
		WorldItemConditionFollowBehaviour worldItemConditionFollowBehaviour = s_CurrentBehaviour;
		s_CurrentBehaviour = behaviour;
		FollowingWorldUnitId = worldUnitId;
		if (worldItemConditionFollowBehaviour != null)
		{
			worldItemConditionFollowBehaviour.ReturnToOriginalPositionAfterReplaced();
		}
	}

	public static void Unregister(WorldItemConditionFollowBehaviour behaviour)
	{
		if (!(s_CurrentBehaviour != behaviour))
		{
			s_CurrentBehaviour = null;
			FollowingWorldUnitId = 0uL;
		}
	}
}
