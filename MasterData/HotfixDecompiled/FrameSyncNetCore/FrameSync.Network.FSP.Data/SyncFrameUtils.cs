namespace FrameSync.Network.FSP.Data
{
	public class SyncFrameUtils
	{
		public static byte[] EncodeFrames(List<SyncFrame> frames, bool bIncludeFrameCount = true)
		{
			if (frames == null)
			{
				return null;
			}
			int num = (bIncludeFrameCount ? 4 : 0);
			for (int i = 0; i < frames.Count; i++)
			{
				SyncFrame syncFrame = frames[i];
				num += syncFrame.GetMaxSize();
			}
			NetBuffer netBuffer = new NetBuffer(num);
			if (bIncludeFrameCount)
			{
				netBuffer.WriteInt(frames.Count);
			}
			for (int j = 0; j < frames.Count; j++)
			{
				SyncFrame syncFrame2 = frames[j];
				syncFrame2.WriteToBufferS2C(netBuffer);
			}
			return netBuffer.GetBytes();
		}

		public static List<SyncFrame> DecodeFrames(byte[] bytes, bool bIncludeFrameCount = true, int frameCount = 0)
		{
			NetBufferReader netBufferReader = new NetBufferReader(bytes);
			if (bIncludeFrameCount)
			{
				frameCount = netBufferReader.ReadInt();
			}
			List<SyncFrame> list = new List<SyncFrame>(frameCount);
			for (int i = 0; i < frameCount; i++)
			{
				SyncFrame syncFrame = new SyncFrame();
				syncFrame.ReadFromBufferS2C(netBufferReader);
				list.Add(syncFrame);
			}
			return list;
		}
	}
}
