using Framework.Helper;
using Framework.Signal;
using GameLogic;
using Naninovel;

public class cuCommonCmd : Command
{
	public StringParameter msg;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		Singleton<SignalManager>.Get().Find<Signal_Scenario__commonMsg>()?.Invoke(msg);
		return UniTask.CompletedTask;
	}
}
