namespace GCloud.LockStep
{
	public interface ILockStep
	{
		bool Write(byte[] data, int len, bool rawUdp, LockStepInputFlag flag);

		bool ReadFrame(FrameInfo frame);
	}
}
