namespace VGame.YIUI.CharacterCreatTeam
{
	public class CharacterCreatTeamParam
	{
		public List<IPCharacterData> InitialTeam;

		public Action<List<IPCharacterData>> OnComplete;

		public int MaxTeamCount;

		public bool CloseAfterComplete = (byte)(1) != 0;
	}
}
