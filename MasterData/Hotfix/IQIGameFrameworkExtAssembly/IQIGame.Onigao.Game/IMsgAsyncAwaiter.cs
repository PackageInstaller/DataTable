namespace IQIGame.Onigao.Game;

public interface IMsgAsyncAwaiter
{
	bool CancelMsgAwait();

	int GetMessageId();
}
