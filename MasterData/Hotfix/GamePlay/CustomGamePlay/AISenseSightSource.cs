namespace CustomGamePlay;

public struct AISenseSightSource
{
	public GenericTeamId TeamId;

	public uint EntityId { get; set; }

	public AISenseSightSource(uint inEntityId, GenericTeamId teamId)
	{
		EntityId = inEntityId;
		TeamId = teamId;
	}
}
