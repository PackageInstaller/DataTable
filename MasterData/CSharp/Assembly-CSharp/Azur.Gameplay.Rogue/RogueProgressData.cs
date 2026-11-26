using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueProgressData : BaseRogueData
{
	public uint rogueId;

	public uint graphId;

	public ERogueProgressStatus status;

	public override void OnReset()
	{
		rogueId = 0u;
		graphId = 0u;
		status = ERogueProgressStatus.None;
	}

	public void PopulateGlobalServerData(SCRogueGraphExtraInfoSync data)
	{
		if (data.ShouldSerializeRogueId())
		{
			rogueId = data.rogueId;
		}
		if (data.ShouldSerializeGraphId())
		{
			graphId = data.graphId;
		}
		if (data.ShouldSerializeState())
		{
			status = (ERogueProgressStatus)data.state;
		}
	}
}
