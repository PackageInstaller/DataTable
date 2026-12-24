namespace VGame.FunctionView.Biz.Dialogue.Phone
{
	public static class PhoneGroupMemberBridge
	{
		private static IPhoneGroupMemberQuerier s_querier;

		public static void SetQuerier(IPhoneGroupMemberQuerier querier)
		{
			s_querier = querier;
		}

		public static IPhoneGroupMemberQuerier GetQuerier()
		{
			return s_querier;
		}

		public static bool IsStaticMemberInGroup(int groupId, int contactDirectoryId)
		{
			return ((s_querier == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => ((IPhoneGroupMemberQuerier)(s_querier)).IsStaticMemberInGroup((groupId), (contactDirectoryId)), 
			};
		}

		public static bool IsDynamicPositionInGroup(int groupId, int position1Based)
		{
			return ((s_querier != null) ? 1 : 0) switch
			{
				0 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => ((IPhoneGroupMemberQuerier)(s_querier)).IsDynamicPositionInGroup((groupId), (position1Based)), 
			};
		}

		public static bool IsContactInGroup(int groupId, int contactDirectoryId)
		{
			return ((s_querier == null) ? 0 : 1) switch
			{
				0 => (byte)(0) != 0, 
				_ => ((IPhoneGroupMemberQuerier)(s_querier)).IsContactInGroup((groupId), (contactDirectoryId)), 
			};
		}
	}
}
