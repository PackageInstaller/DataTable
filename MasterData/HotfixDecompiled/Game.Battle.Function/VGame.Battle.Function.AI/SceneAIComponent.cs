namespace VGame.Battle.Function.AI
{
	[ComponentOf(typeof(Scene))]
	public class SceneAIComponent : Entity, IAwake
	{
		public MarkTracker<Unit> Units = new MarkTracker<Unit>();
	}
}
