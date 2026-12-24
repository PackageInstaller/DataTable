namespace VGame.ModelView.Phone
{
	public static class PhoneMessageHelper
	{
		public static T PreviewMessageGroupId<T>(int Id) where T : MessageDataBase
		{
			MessageGroup valueOrDefault = ((TbMessageGroup)(((Tables)(CfgManager.tables)).TbMessageGroup)).DataMap.GetValueOrDefault(Id);
			if (valueOrDefault == null)
			{
				return null;
			}
			if (((MessageGroup)(valueOrDefault)).MessageList.Count <= ExprUtility.Multiply((-1691519837), (0)))
			{
				return null;
			}
			return ((MessageData)(((MessageGroup)(valueOrDefault)).MessageList[ExprUtility.Multiply((-1691519837), (0))])).Value as T;
		}
	}
}
