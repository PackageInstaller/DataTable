namespace VGame.YIUI.DungeonPrep
{
	public sealed class TeamViewOpenArgs
	{
		public Action<List<IPCharacterData>> OnTeamChanged;

		public bool Editable;

		public List<IPCharacterData> Characters;

		public System.Action OnFixedRoleClick;

		public int TeamID;
	}
}
