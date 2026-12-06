using Naninovel;
using Naninovel.Commands;

[CommandAlias("i")]
public class cuWaitForInput : WaitForInput
{
	public override async UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		while (cuPrint.CustomWait())
		{
			await AsyncUtils.DelayFrameAsync(1);
		}
		IScriptPlayer service = Engine.GetService<IScriptPlayer>();
		if (service != null && !service.AutoPlayActive)
		{
			await new Wait
			{
				PlaybackSpot = PlaybackSpot,
				WaitMode = "i"
			}.ExecuteAsync(asyncToken);
		}
	}
}
