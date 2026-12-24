namespace VGame.Battle.Model.EventDef
{
	[ViewScript]
	public struct Evt_ShowFx : IEventDispatcherArg
	{
		public FxInfo FxInfo;

		public bool LoadRes;
	}
}
