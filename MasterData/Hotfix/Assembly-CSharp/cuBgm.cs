using Framework.Helper;
using Naninovel;

public class cuBgm : Command
{
	public StringParameter bgmName;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			MonoSingleton<WwiseAudioMgr>.Get().PlayBGM(bgmName);
		}
		return UniTask.CompletedTask;
	}
}
