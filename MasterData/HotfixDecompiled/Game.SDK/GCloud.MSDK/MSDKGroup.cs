namespace GCloud.MSDK
{
	public class MSDKGroup
	{
		public static event OnMSDKRetEventHandler<MSDKGroupRet> GroupRetEvent;

		public static event OnMSDKRetEventHandler<MSDKGroupMemberRet> GroupMemberRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void createGroupAdapter([MarshalAs(UnmanagedType.LPStr)] string unionID, [MarshalAs(UnmanagedType.LPStr)] string unionName, [MarshalAs(UnmanagedType.LPStr)] string roleName, [MarshalAs(UnmanagedType.LPStr)] string zoneID, [MarshalAs(UnmanagedType.LPStr)] string roleID, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void bindGroupAdapter([MarshalAs(UnmanagedType.LPStr)] string unionID, [MarshalAs(UnmanagedType.LPStr)] string zoneID, [MarshalAs(UnmanagedType.LPStr)] string roleID, [MarshalAs(UnmanagedType.LPStr)] string groupID, [MarshalAs(UnmanagedType.LPStr)] string groupName, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void unbindGroupAdapter([MarshalAs(UnmanagedType.LPStr)] string unionID, [MarshalAs(UnmanagedType.LPStr)] string unionName, [MarshalAs(UnmanagedType.LPStr)] string zoneID, [MarshalAs(UnmanagedType.LPStr)] string roleID, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void remindToBindGroupAdapter([MarshalAs(UnmanagedType.LPStr)] string unionID, [MarshalAs(UnmanagedType.LPStr)] string zoneID, [MarshalAs(UnmanagedType.LPStr)] string roleID, [MarshalAs(UnmanagedType.LPStr)] string roleName, [MarshalAs(UnmanagedType.LPStr)] string leaderOpenID, [MarshalAs(UnmanagedType.LPStr)] string leaderRoleID, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getGroupListAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getGroupStateAdapter([MarshalAs(UnmanagedType.LPStr)] string unionID, [MarshalAs(UnmanagedType.LPStr)] string zoneID, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getGroupRelationAdapter([MarshalAs(UnmanagedType.LPStr)] string targetID, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void joinGroupAdapter([MarshalAs(UnmanagedType.LPStr)] string unionID, [MarshalAs(UnmanagedType.LPStr)] string zoneID, [MarshalAs(UnmanagedType.LPStr)] string roleID, [MarshalAs(UnmanagedType.LPStr)] string groupID, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void sendGroupMessageAdapter([MarshalAs(UnmanagedType.LPStr)] string groupMessageJson, [MarshalAs(UnmanagedType.LPStr)] string unionID);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void getGroupMemberAdapter([MarshalAs(UnmanagedType.LPStr)] string unionID, [MarshalAs(UnmanagedType.LPStr)] string openIDs, [MarshalAs(UnmanagedType.LPStr)] string extraJson);

		public static void CreateGroup(string unionID, string unionName = "", string roleName = "", string zoneID = "", string roleID = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("CreateGroup  unionID=" + unionID + " unionName=" + unionName + " roleName=" + roleName + " zoneID=" + zoneID + " roleID=" + roleID + " extraJson=" + extraJson);
				createGroupAdapter(unionID, unionName, roleName, zoneID, roleID, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("CreateGroup with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void BindGroup(string unionID, string zoneID, string roleID, string groupID, string groupName, string extraJson = "")
		{
			try
			{
				MSDKLog.Log("BindGroup  unionID=" + unionID + " zoneID=" + zoneID + " roleID=" + roleID + " groupID=" + groupID + " groupName=" + groupName + " extraJson=" + extraJson);
				bindGroupAdapter(unionID, zoneID, roleID, groupID, groupName, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("BindGroup with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void UnbindGroup(string unionID, string unionName = "", string zoneID = "", string roleID = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("UnbindGroup  unionID=" + unionID + " unionName=" + unionName + " zoneID=" + zoneID + " roleID=" + roleID + " extraJson=" + extraJson);
				unbindGroupAdapter(unionID, unionName, zoneID, roleID, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("UnbindGroup with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void RemindToBindGroup(string unionID, string zoneID, string roleID, string roleName, string leaderOpenID, string leaderRoleID, string extraJson = "")
		{
			try
			{
				MSDKLog.Log("RemindToBindGroup  unionID=" + unionID + " zoneID=" + zoneID + " roleID=" + roleID + " roleName=" + roleName + " leaderOpenID=" + leaderOpenID + " leaderRoleID=" + leaderRoleID + " extraJson=" + extraJson);
				remindToBindGroupAdapter(unionID, zoneID, roleID, roleName, leaderOpenID, leaderRoleID, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("RemindToBindGroup with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetGroupList()
		{
			try
			{
				MSDKLog.Log("GetGroupList");
				getGroupListAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetGroupList with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetGroupState(string unionID, string zoneID = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("GetGroupState  unionID=" + unionID + " zoneID=" + zoneID + " extraJson=" + extraJson);
				getGroupStateAdapter(unionID, zoneID, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetGroupState with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetGroupRelation(string targetID, string extraJson = "")
		{
			try
			{
				MSDKLog.Log("GetGroupRelation  targetID=" + targetID + " extraJson=" + extraJson);
				getGroupRelationAdapter(targetID, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetGroupRelation with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void JoinGroup(string unionID, string zoneID = "", string roleID = "", string groupID = "", string extraJson = "")
		{
			try
			{
				MSDKLog.Log("JoinGroup  unionID=" + unionID + " zoneID=" + zoneID + " roleID=" + roleID + " groupID=" + groupID + " extraJson=" + extraJson);
				joinGroupAdapter(unionID, zoneID, roleID, groupID, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("JoinGroup with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SendGroupMessage(MSDKGroupMessage groupMessage, string unionID)
		{
			try
			{
				string text = groupMessage.ToString();
				MSDKLog.Log("SendGroupMessage  groupMessageJson=" + text + " unionID=" + unionID);
				sendGroupMessageAdapter(text, unionID);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SendGroupMessage with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void GetGroupMember(string unionID, string openIDs, string extraJson)
		{
			try
			{
				MSDKLog.Log("GetGroupMember  unionID=" + unionID + " openIDs=" + openIDs + " extraJson=" + extraJson);
				getGroupMemberAdapter(unionID, openIDs, extraJson);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("GetGroupState with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnGroupRet(string json)
		{
			MSDKLog.Log("OnGroupRet json= " + json);
			if (GroupRetEvent != null)
			{
				MSDKGroupRet ret = new MSDKGroupRet(json);
				try
				{
					GroupRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for GroupRet !");
		}

		internal static void OnGroupMemberRet(string json)
		{
			MSDKLog.Log("OnGroupMemberRet json= " + json);
			if (GroupMemberRetEvent != null)
			{
				MSDKGroupMemberRet ret = new MSDKGroupMemberRet(json);
				try
				{
					GroupMemberRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for OnGroupMemberRet !");
		}
	}
}
