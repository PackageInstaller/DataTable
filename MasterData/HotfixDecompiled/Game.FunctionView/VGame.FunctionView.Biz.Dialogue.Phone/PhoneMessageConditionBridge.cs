namespace VGame.FunctionView.Biz.Dialogue.Phone
{
	public static class PhoneMessageConditionBridge
	{
		private static IPhoneMessageConditionParser s_parser;

		public static void SetParser(IPhoneMessageConditionParser parser)
		{
			s_parser = parser;
		}

		public static IPhoneMessageConditionParser GetParser()
		{
			return s_parser;
		}

		public static T ParseContentByMessageGroupId<T>(int messageGroupId, int directoryId) where T : MessageDataBase
		{
			if (s_parser != null)
			{
				return s_parser.ParseDataByMessageGroupId<T>(messageGroupId, directoryId);
			}
			return null;
		}
	}
}
