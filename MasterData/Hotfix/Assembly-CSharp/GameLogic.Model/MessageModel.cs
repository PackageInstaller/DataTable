using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class MessageModel : IDataModel
{
	public MessageData_Dialog Gift { get; set; }

	public MessageData_Dialog Pic { get; set; }

	public void Reset()
	{
		Gift = null;
		Pic = null;
	}

	public void Dispose()
	{
		Gift = null;
		Pic = null;
	}
}
