namespace CustomGamePlay;

public interface ITeamAgentGetter
{
	uint GetTeamGroupID();

	ECamp GetCampEnum();

	void SetCampEnum(ECamp value);
}
