namespace CustomGamePlay;

public class AISenseHearingConfig : AISenseConfig
{
	public float HearingRange;

	public float LoseHearingRange;

	public bool UseLoseHearing;

	public AISenseHearingConfig()
	{
		SourceType = PerceptionSourceType.kSenseHearing;
		AISenseClass = typeof(AISenseHearing);
		HearingRange = 10f;
		LoseHearingRange = 0f;
		UseLoseHearing = false;
		DetectionByAffiliation = new AISenseAffiliationFilter
		{
			DetectedEnemies = 1,
			DetectedNeutrals = 1,
			DetectedFriendlies = 1
		};
	}

	public override bool CloneTo(AISenseConfig to)
	{
		base.CloneTo(to);
		AISenseHearingConfig aISenseHearingConfig = (AISenseHearingConfig)to;
		if (!aISenseHearingConfig.HearingRange.Equals(HearingRange))
		{
			aISenseHearingConfig.HearingRange = HearingRange;
			aISenseHearingConfig.DigestPropertyDirty = true;
		}
		if (aISenseHearingConfig.UseLoseHearing.Equals(UseLoseHearing))
		{
			aISenseHearingConfig.UseLoseHearing = UseLoseHearing;
			aISenseHearingConfig.DigestPropertyDirty = true;
		}
		if (aISenseHearingConfig.LoseHearingRange.Equals(LoseHearingRange))
		{
			aISenseHearingConfig.LoseHearingRange = LoseHearingRange;
			aISenseHearingConfig.DigestPropertyDirty = true;
		}
		return aISenseHearingConfig.DigestPropertyDirty;
	}
}
