namespace VGame.YIUI
{
	[EnableMethod]
	public class Item_BuffView : Entity, IAwake, IDestroy
	{
		public int ownerLogicId;

		public int ownerTeamId;

		public long handler;

		public bool bToken;

		public ETokenType tokenType;

		public bool isCharacterSpecial;

		public bool bInExitAnim;

		public bool bInEnterAnim;

		public Item_HudTeamMember parentUI { get; set; }
	}
}
