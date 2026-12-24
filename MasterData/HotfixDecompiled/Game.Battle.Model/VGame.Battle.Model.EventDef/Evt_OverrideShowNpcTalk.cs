namespace VGame.Battle.Model.EventDef
{
	public struct Evt_OverrideShowNpcTalk
	{
		public Unit Npc;

		public Unit Furniture;

		public int TalkId;

		public bool NoCameraChange;

		public Dictionary<string, Variable> Args;
	}
}
