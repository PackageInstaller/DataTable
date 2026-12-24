namespace VGame.FunctionView.Biz.Dialogue.Phone
{
	public interface IPhoneMessageConditionParser
	{
		T ParseDataByMessageGroupId<T>(int messageGroupId, int directoryId) where T : MessageDataBase;
	}
}
