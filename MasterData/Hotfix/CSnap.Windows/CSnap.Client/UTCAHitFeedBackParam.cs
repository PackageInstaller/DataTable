using CustomGamePlay;
using CustomGamePlay.MessageService;

namespace CSnap.Client;

public class UTCAHitFeedBackParam : UTCAParamBase
{
	public enum FeedBackType
	{
		None,
		Hit,
		Kill
	}

	public FeedBackType HitType;

	public FBattleOnDeath deathInfo;

	public FTakeDamageNotify hitInfo;

	public override void Reset()
	{
		HitType = FeedBackType.Hit;
		base.Reset();
	}
}
