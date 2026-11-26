using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ActivityParser : IServerParser
{
	private GameEventStore mGameEventStore => StoreManager.GetStore<GameEventStore>();

	private NDaysActivityStore mNDaysActivityStore => StoreManager.GetStore<NDaysActivityStore>();

	private GameActReDungeonStore mGameActReDungeonStore => StoreManager.GetStore<GameActReDungeonStore>();

	public void OnSocket_10400(int errorCode, ActivitySync protoData)
	{
		mGameEventStore.OnSocket_10400(errorCode, protoData);
	}

	public void OnSocket_10772(int errorCode, SCNDayInfoSync info)
	{
		mNDaysActivityStore.OnSocket_10772(errorCode, info);
	}

	public void OnSocket_10442(int errorCode, SCShareFirstRewardSync protoData)
	{
		mGameEventStore.OnSocket_10442(errorCode, protoData);
	}

	public void SyncRepeatEventData(int errorCode, SCRepeatEventSync protoData)
	{
		mGameActReDungeonStore.SyncRepeatEventData(errorCode, protoData);
	}

	public void OnSCRepeatEventLevelModify(int errorCode, SCRepeatEventLevelModify protoData)
	{
		mGameActReDungeonStore.OnSCRepeatEventLevelModify(errorCode, protoData);
	}

	public void Dispose()
	{
	}
}
