namespace VGame.YIUI.BattleAgainst
{
	public static class BattleAgainstPanelHelper
	{
		public static Vector2 GetOffsetPos(Vector2 pos, Vector2 offset, int isRight)
		{
			offset.x *= isRight;
			return (pos) + (offset);
		}
	}
}
