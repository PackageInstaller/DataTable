namespace GCloud.LockStep
{
	public class JitterBufferStrategy : IBufferStrategy
	{
		public ILockStep Steper { get; set; }

		public bool OnInput(byte[] data, int len, bool rawUdp, LockStepInputFlag flag)
		{
			if (Steper != null)
			{
				return Steper.Write(data, len, rawUdp, flag);
			}
			return false;
		}

		public FrameInfo OnPopFrame()
		{
			if (Steper != null)
			{
				FrameInfo frameInfo = new FrameInfo();
				if (Steper.ReadFrame(frameInfo))
				{
					return frameInfo;
				}
			}
			return null;
		}

		public void Update()
		{
		}
	}
}
