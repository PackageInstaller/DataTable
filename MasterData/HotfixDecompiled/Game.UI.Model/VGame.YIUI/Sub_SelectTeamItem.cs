namespace VGame.YIUI
{
	[EnableMethod]
	public class Sub_SelectTeamItem : Entity, IAwake, IDestroy
	{
		public Toggle W_SelectTeamTglToggle;

		public GameScene data;

		public int idx;

		public Sub_SelectTeamItemViewComponent View => ((Entity)(this)).GetComponent<Sub_SelectTeamItemViewComponent>();
	}
}
