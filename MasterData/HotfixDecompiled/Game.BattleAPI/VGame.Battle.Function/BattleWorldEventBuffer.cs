namespace VGame.Battle.Function
{
	internal abstract class BattleWorldEventBuffer
	{
		public abstract void Publish(Scene scene, int index);

		public abstract void Clear();
	}
}
