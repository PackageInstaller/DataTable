namespace Vcm.Protocol
{
	public enum DirClientCmd
	{
		[OriginalName("DIR_CS_INVALID")]
		DirCsInvalid = 0,
		[OriginalName("DIR_CS_CMD_MIN")]
		DirCsCmdMin = 134221824,
		[OriginalName("DIR_CS_GET_ZONE_INFO")]
		DirCsGetZoneInfo = 134221825,
		[OriginalName("DIR_CS_GET_ZONE_LIST")]
		DirCsGetZoneList = 134221826,
		[OriginalName("DIR_CS_ENTER_ZONE")]
		DirCsEnterZone = 134221827,
		[OriginalName("DIR_CS_RECOMMEND_LIST")]
		DirCsRecommendList = 134221841,
		[OriginalName("DIR_CS_GET_ZONE_ROLE_LIST")]
		DirCsGetZoneRoleList = 134221842,
		[OriginalName("DIR_CS_OSS_LOG")]
		DirCsOssLog = 134221843,
		[OriginalName("DIR_CS_FRIEND_LIST")]
		DirCsFriendList = 134221844,
		[OriginalName("DIR_CS_NOAUTH_OPENID_REFRESH")]
		DirCsNoauthOpenidRefresh = 134221845,
		[OriginalName("DIR_CS_CMD_MAX")]
		DirCsCmdMax = 134225919
	}
}
