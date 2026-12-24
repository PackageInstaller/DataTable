namespace Animancer
{
	public abstract class Updatable : IUpdatable
	{
		int IUpdatable.UpdatableIndex { get; set; } = -1;

		public abstract void Update();
	}
}
