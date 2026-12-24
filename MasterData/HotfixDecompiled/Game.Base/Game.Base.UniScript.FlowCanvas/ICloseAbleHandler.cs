namespace Game.Base.UniScript.FlowCanvas
{
	public interface ICloseAbleHandler
	{
		ETTask OnExec();

		ETTask Close(AGlobalScriptBase caller, int param = 0);
	}
}
