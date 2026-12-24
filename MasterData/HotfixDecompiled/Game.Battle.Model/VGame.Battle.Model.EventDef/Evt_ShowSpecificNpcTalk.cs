namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ShowSpecificNpcTalk
	{
		public Unit Npc;

		public int TalkId;

		public bool BanPlayerPosChange;
	}
}
