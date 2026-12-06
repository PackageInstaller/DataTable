using System;
using Framework.Helper;
using Naninovel;

public class cuBGMOff : Command
{
	public DecimalParameter time;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<WwiseAudioMgr>.Valid())
		{
			int val = (int)((float)time * 1000f);
			val = Math.Max(val, 500);
			MonoSingleton<WwiseAudioMgr>.Get().StopBGM(val);
		}
		return UniTask.CompletedTask;
	}
}
