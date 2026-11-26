using Protocal.Cs;

namespace Azur.Gameplay.CulTrial;

public struct CulTrialLevelData
{
	public int graphOwnerRid;

	public int dungeonId;

	public CampaignStatusType status;

	public int serverLastStar;

	public int score;

	public int battleScore;

	public long totalElapseTime;

	public int waves;

	public CulTrialCampaignExtraInfo campaignExtraInfo;

	public int limitTime;
}
