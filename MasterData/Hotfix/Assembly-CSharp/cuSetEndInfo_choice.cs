using Framework.Helper;
using Framework.Signal;
using GameLogic;
using Naninovel;

public class cuSetEndInfo_choice : Command
{
	public IntegerParameter infoId;

	public override async UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		Singleton<SignalManager>.Get().Find<Signal_Scenario__setEndInfo>()?.Invoke(((int)infoId - 1).ToString());
	}
}
