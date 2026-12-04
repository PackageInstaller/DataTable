using CSnap.Core;

namespace Model;

public class FriendStateInfo : IRecycle
{
	public long startTime;

	public int memberCount;

	public int maxMemberCount;

	public int modeId;

	public void OnDestroy()
	{
	}

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		memberCount = (maxMemberCount = (modeId = 0));
	}
}
