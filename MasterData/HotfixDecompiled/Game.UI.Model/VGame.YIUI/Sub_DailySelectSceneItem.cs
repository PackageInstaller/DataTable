namespace VGame.YIUI
{
	[EnableMethod]
	public class Sub_DailySelectSceneItem : Entity, IAwake, IDestroy
	{
		public Toggle W_SelectTeamTglToggle;

		public GameScene data;

		public int idx;

		public Sub_DailySelectSceneItemViewComponent View => ((Entity)(this)).GetComponent<Sub_DailySelectSceneItemViewComponent>();
	}
}
