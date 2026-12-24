namespace GCloud.LockStep
{
	public class DefaultBufferStrategy : IBufferStrategy
	{
		private FrameInfo frame = new FrameInfo();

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
				frame.Clear();
				if (Steper.ReadFrame(frame))
				{
					return frame;
				}
			}
			return null;
		}

		public void Update()
		{
		}
	}
}
