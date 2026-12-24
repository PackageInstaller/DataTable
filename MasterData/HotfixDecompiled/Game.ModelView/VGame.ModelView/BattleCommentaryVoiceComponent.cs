namespace VGame.ModelView
{
	[ComponentOf(typeof(ET.Scene))]
	public class BattleCommentaryVoiceComponent : Entity, IAwake, IDestroy
	{
		public int CurrentRound;
	}
}
