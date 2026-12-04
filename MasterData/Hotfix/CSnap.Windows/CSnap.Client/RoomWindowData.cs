using CSnap.Core;

namespace CSnap.Client;

public class RoomWindowData : XSingleton<RoomWindowData>
{
	public E_RoomWindow_Refresh_Type refreshType;

	public int launchPos;

	public int targetPos;

	public long timeLimit;

	public RoomWindowData RefreshWindow()
	{
		refreshType = E_RoomWindow_Refresh_Type.RefreshWindow;
		return this;
	}

	public RoomWindowData RefreshUserList()
	{
		refreshType = E_RoomWindow_Refresh_Type.UserList;
		return this;
	}

	public RoomWindowData ExchangePos(int launch, int target, long time)
	{
		refreshType = E_RoomWindow_Refresh_Type.Exchange;
		launchPos = launch;
		targetPos = target;
		timeLimit = time;
		return this;
	}

	protected override void OnDispose()
	{
	}
}
