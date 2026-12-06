using Framework.Helper;
using Framework.Signal;
using GameLogic;
using Naninovel;

public class cuShowAllCharacter : Command
{
	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		Singleton<SignalManager>.Get().Find<Signal_Scenario__setAllCharacterShow>()?.Invoke(in_show: true);
		return UniTask.CompletedTask;
	}
}
