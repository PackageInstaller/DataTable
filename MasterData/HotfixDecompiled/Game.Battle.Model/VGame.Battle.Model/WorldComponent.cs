namespace VGame.Battle.Model
{
	public class WorldComponent : Entity, IAwake, IFixedUpdate, IDestroy, IUpdate
	{
		public long TickCount;

		public FP PendingWorldFrames;

		public int ShowcaseTickInFrame;

		public FP WorldFrameRemainder => PendingWorldFrames;
	}
}
