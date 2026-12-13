using System.Runtime.InteropServices;

namespace gcloud_voice;

public struct RoomMembers
{
	public int memberid;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
	public string openid;
}
