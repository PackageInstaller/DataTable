namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ConnectServer(Action<bool> resultCallback)
	{
		public Action<bool> resultCallback = resultCallback;
	}
}
