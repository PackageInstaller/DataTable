using Azur.Gameplay.Condition;
using Protocal.Cs;

namespace Azur.Gameplay.Rogue;

public class RoomChallengeProgressData : BaseRogueData
{
	public ECondType condType { get; private set; }

	public long value { get; private set; }

	public void Init(ECondType dataType)
	{
		condType = dataType;
	}

	internal void Populate(CampaignChallengeTagsNtf.CTagInfo netInfo)
	{
		if (netInfo != null && netInfo.tagType == (int)condType)
		{
			value = netInfo.tagProgress;
		}
	}

	public override void OnReset()
	{
		condType = ECondType.None;
		value = 0L;
	}
}
