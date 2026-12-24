namespace GCloud.LockStep
{
	public interface IBufferStrategy
	{
		ILockStep Steper { get; set; }

		bool OnInput(byte[] data, int len, bool rawUdp, LockStepInputFlag flag);

		FrameInfo OnPopFrame();

		void Update();
	}
}
