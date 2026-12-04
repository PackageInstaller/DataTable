using CSnap.Client;
using ProtoObject;

namespace Model;

public struct CUserBase(UserBaseSimpleShow user)
{
	public UserHead head = new UserHead(user.Head);

	public ulong userId = user.UserId;

	public string userName = UIUtils.ClientDisplayUserName(user.UserName);

	public int level = user.Level;
}
