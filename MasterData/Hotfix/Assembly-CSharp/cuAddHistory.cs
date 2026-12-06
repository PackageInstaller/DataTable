using Naninovel;
using Naninovel.UI;

public class cuAddHistory : Command, Command.ILocalizable
{
	public StringParameter content;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		Engine.GetService<IUIManager>()?.GetUI<IBacklogUI>()?.AddMessage(content);
		return UniTask.CompletedTask;
	}
}
