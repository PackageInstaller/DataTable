using System.Collections.Generic;

namespace CustomGamePlay;

public class DSLaunchData
{
	public List<TestRoleData> testRoleList = new List<TestRoleData>();

	public uint GroupID;

	public int NameplateId;

	public string PlayerName;

	public bool MatchGroupEnabled = true;

	public bool IsOBMode;

	public bool AFKCheck;

	public DSLaunchData()
	{
	}

	public DSLaunchData(bool isObMode, List<TestRoleData> roleList, uint groupID, bool matchGroupEnabled = true, string _playerName = null, int _nameplateId = 0)
	{
		IsOBMode = isObMode;
		GroupID = groupID;
		MatchGroupEnabled = matchGroupEnabled;
		PlayerName = _playerName;
		NameplateId = _nameplateId;
		if (roleList != null)
		{
			testRoleList.AddRange(roleList);
		}
	}
}
