using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RogueChestData : BaseRogueData
{
	public uint boxId { get; private set; }

	public uint boxLevel { get; private set; }

	public uint eventId { get; private set; }

	internal void Populate(RogueLikeBox boxData)
	{
		boxId = boxData.boxId;
		boxLevel = boxData.boxLv;
		eventId = boxData.eventId;
	}

	public override void OnReset()
	{
		boxId = 0u;
		boxLevel = 0u;
		eventId = 0u;
	}
}
