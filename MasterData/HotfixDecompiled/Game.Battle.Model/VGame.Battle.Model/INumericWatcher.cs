namespace VGame.Battle.Model
{
	public interface INumericWatcher
	{
		void Run(Entity entity, NumericChange args);
	}
}
