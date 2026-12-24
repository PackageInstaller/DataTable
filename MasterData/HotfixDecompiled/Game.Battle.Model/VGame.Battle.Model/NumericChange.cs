namespace VGame.Battle.Model
{
	public struct NumericChange : IEventDispatcherArg
	{
		public Entity Entity;

		public int NumericType;

		public FP Old;

		public FP New;
	}
}
