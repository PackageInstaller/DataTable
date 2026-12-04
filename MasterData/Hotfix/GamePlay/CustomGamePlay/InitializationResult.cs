using CSnap.Core;

namespace CustomGamePlay;

internal struct InitializationResult
{
	public string PlayerName;

	public uint PlayerRoleId;

	public uint PlayerIndex;

	public uint GroupId;

	public int InitRoleIndex;

	public VersionList<RoleInfo> RoleInfos;
}
