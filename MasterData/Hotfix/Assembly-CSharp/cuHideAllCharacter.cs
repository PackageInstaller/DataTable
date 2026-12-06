using Framework.Helper;
using Framework.Signal;
using GameLogic;
using Naninovel;

public class cuHideAllCharacter : Command
{
	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		Singleton<SignalManager>.Get().Find<Signal_Scenario__setAllCharacterShow>()?.Invoke(in_show: false);
		return UniTask.CompletedTask;
	}
}
