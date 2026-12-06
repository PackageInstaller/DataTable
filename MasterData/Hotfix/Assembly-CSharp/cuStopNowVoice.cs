using Naninovel;

public class cuStopNowVoice : Command
{
	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		cuWwiseVoice.StopNowVoice();
		return UniTask.CompletedTask;
	}
}
