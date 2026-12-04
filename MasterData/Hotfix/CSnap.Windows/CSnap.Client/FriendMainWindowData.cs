using CSnap.UIFramework;
using ProtoObject;

namespace CSnap.Client;

public class FriendMainWindowData : IParameterData
{
	public FRIEND_VIEW_TYPE tabType;

	public FriendMainWindowData(FRIEND_VIEW_TYPE tabType)
	{
		this.tabType = tabType;
	}
}
