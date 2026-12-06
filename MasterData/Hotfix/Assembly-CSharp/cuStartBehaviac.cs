using Framework.Helper;
using Naninovel;

public class cuStartBehaviac : Command
{
	public StringParameter btName;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		MonoSingleton<BehaviacMgr>.Get().CreateDramaAgent(btName);
		return UniTask.CompletedTask;
	}
}
