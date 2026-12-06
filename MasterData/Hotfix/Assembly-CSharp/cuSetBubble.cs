using Framework.Helper;
using GameData.Resources.Naninovel.CustomRes;
using Naninovel;

public class cuSetBubble : Command
{
	public IntegerParameter BubbleType;

	public IntegerParameter AnimType = -1;

	public IntegerParameter PosOffsetX;

	public IntegerParameter PosOffsetY;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		if (MonoSingleton<CUDialogCustom>.Valid() && (int)AnimType == -1)
		{
			AnimType = BubbleType;
		}
		return UniTask.CompletedTask;
	}
}
