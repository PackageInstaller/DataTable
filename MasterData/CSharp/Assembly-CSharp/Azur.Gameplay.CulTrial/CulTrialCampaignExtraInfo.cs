namespace Azur.Gameplay.CulTrial;

public struct CulTrialCampaignExtraInfo
{
	public int DungeonId;

	public int ActivityId;

	public int TrialId;

	public int ArchiveId;

	public bool IsValid
	{
		get
		{
			if (DungeonId > 0)
			{
				return TrialId > 0;
			}
			return false;
		}
	}
}
