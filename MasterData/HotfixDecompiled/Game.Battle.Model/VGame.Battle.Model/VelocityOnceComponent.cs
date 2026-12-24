namespace VGame.Battle.Model
{
	public class VelocityOnceComponent : Entity, IAwake, IUpdate, IFixedUpdate, IBattleLogicComponent
	{
		private const int QueueLength = 10;

		public FixedLengthQueue<VelocityOnce> VelocityOnceQueue = new FixedLengthQueue<VelocityOnce>(10);

		public FixedLengthQueue<VelocityOnce> VelocityQueue => VelocityOnceQueue;
	}
}
