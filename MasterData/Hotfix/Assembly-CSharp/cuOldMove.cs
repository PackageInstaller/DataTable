using Framework.Helper;
using Naninovel;

public class cuOldMove : Command
{
	public BooleanParameter open;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<NaniCamera>.Valid())
		{
			MonoSingleton<NaniCamera>.Get().SetOldMovie(open);
		}
		return UniTask.CompletedTask;
	}
}
