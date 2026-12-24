namespace VGame.Battle.Model.EventDef
{
	[ViewScript]
	public struct Evt_HideFx : IEventDispatcherArg
	{
		public Transform Target;

		public FxInfo FxInfo;
	}
}
