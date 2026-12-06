using Naninovel;

public class cuQTEMode : Command
{
	public StringParameter type;

	public IntegerParameter posX;

	public IntegerParameter posY;

	public BooleanParameter hideBlackBg;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		IUIManager service = Engine.GetService<IUIManager>();
		CUQTEModeCustom CUQTEModeCustom = service.GetUI<CUQTEModeCustom>();
		if (CUQTEModeCustom != null)
		{
			CUQTEModeCustom.Show();
			CUQTEModeCustom.InitQTE(type, posX, posY, !hideBlackBg);
		}
		return UniTask.WaitUntil(() => !(CUQTEModeCustom != null) || !CUQTEModeCustom.NeedWait);
	}
}
