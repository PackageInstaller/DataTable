using GameLogic.Helper;
using Naninovel;

public class cuBtParam : Command
{
	public StringParameter btName;

	public IntegerParameter btValue;

	public override UniTask ExecuteAsync(AsyncToken asyncToken = default(AsyncToken))
	{
		DataMisc.Param_set(btName, btValue);
		return UniTask.CompletedTask;
	}
}
