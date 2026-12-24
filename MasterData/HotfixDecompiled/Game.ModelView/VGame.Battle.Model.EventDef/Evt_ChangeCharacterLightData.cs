namespace VGame.Battle.Model.EventDef
{
	[ViewScript]
	public struct Evt_ChangeCharacterLightData : IEventDispatcherArg
	{
		public CharMaterialController materialController;

		public CharacterLightData characterLightData;
	}
}
