using Naninovel;

public class cuSetCloseParam : Command
{
	public DecimalParameter delayTime;

	public IntegerParameter msgId;

	public DecimalParameter fakeCloseDelay;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		cuEnd.closeDelay = delayTime;
		cuEnd.closeReceiverId = msgId;
		cuEnd.fakeCloseDelay = fakeCloseDelay;
		return UniTask.CompletedTask;
	}
}
