namespace VGame.Battle.Model.EventDef
{
	public struct Evt_ShowMultiNpcTalk
	{
		public List<int> NpcConfigIdList;

		public ECameraTemplateType Mode;

		public int TalkId;

		public Dictionary<string, Variable> Args;
	}
}
