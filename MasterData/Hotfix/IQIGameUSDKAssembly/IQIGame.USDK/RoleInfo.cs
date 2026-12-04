using UnityEngine;

namespace IQIGame.USDK;

public class RoleInfo
{
	public string roleId;

	public string roleName;

	public string serverId;

	public string serverName;

	public string roleLevel;

	public string vipLevel;

	public string rolePower;

	public string roleBalance;

	public long roleCreateTime;

	public long timestamp;

	public string partyName;

	public string partyId;

	public string roleGender;

	public string partyRoleName;

	public string professionId;

	public string professionName;

	public string friendList;

	public override string ToString()
	{
		return JsonUtility.ToJson(this);
	}
}
