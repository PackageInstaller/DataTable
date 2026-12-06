using Framework.Helper;
using Naninovel;

public class cuEffectClear : Command
{
	public StringParameter effName;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		Singleton<ScenarioManager>.Get().Effect_remove(effName.Value);
		return UniTask.CompletedTask;
	}
}
